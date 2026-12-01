'use strict';
// Claude independent human-like playtest bot for FoodPop map2 (levels 31–60).
// Bot playtest giống người, do Claude viết độc lập cho map2 FoodPop (màn 31–60).
// Policy: fixed stratified profile mixture (casual/average/skilled) + softmax over visible pick options and a wait option.
// Chính sách: hỗn hợp hồ sơ phân tầng cố định + softmax trên các lựa chọn lấy đĩa nhìn thấy và lựa chọn chờ.
// The policy only reads the masked snapshot from observe(); engine internals are used solely to build it and to log outcomes.
// Chính sách chỉ đọc ảnh chụp đã che từ observe(); trạng thái engine chỉ dùng để tạo ảnh chụp và ghi kết quả.
// 1.0.1 (patch): loader reads lib/js-yaml.min.js; strict observation rebuilds the order card from recipe+arrived+visible flight
// and shows the chef's held plate instead of the engine's hidden direct-serve reservation. Cognitive/scoring/population constants unchanged.
// 1.0.1 (bản vá): nạp lib/js-yaml.min.js; quan sát chặt dựng lại thẻ order từ công thức+đã nhận+chuyến bay nhìn thấy
// và cho thấy món đầu bếp đang cầm thay cho việc giữ chỗ phục vụ thẳng bị ẩn của engine. Hằng số nhận thức/chấm điểm/quần thể giữ nguyên.
// 1.0.2 (mechanic patch): divided two-broth hotpot. Bases come from Core.orderBases(recipe) (both broths 28..33 when the recipe starts
// with a broth, else [recipe[0]]). baseReady = every base is in ARRIVED; base need flag and belt-servable check accept any still-missing base.
// With a single base every result is identical to 1.0.1 and no extra random numbers are drawn. Weights/profiles/timing/population unchanged.
// 1.0.2 (bản vá cơ chế): lẩu hai ngăn hai nước. Đế lấy từ Core.orderBases(recipe) (cả hai nước lẩu 28..33 khi công thức bắt đầu bằng
// nước lẩu, ngược lại [recipe[0]]). baseReady = mọi đế đã có trong ARRIVED; cờ nhu cầu đế và kiểm tra món băng nhận được chấp nhận đế còn thiếu bất kỳ.
// Khi chỉ có một đế, mọi kết quả giống hệt 1.0.1 và không lấy thêm số ngẫu nhiên. Trọng số/hồ sơ/thời gian/quần thể giữ nguyên.
const fs = require('fs');
const path = require('path');
const vm = require('vm');

const MODEL_VERSION = 'claude-hb-1.0.2';
const STUDIO_DIR = 'E:/FoodPop/Web/LevelStudio/public/studio';
const HORIZON_SECONDS = 1800;
const STALL_SECONDS = 90;
const MAX_STEP_SECONDS = 0.25;
const TIER_SHARES = [['casual', 0.50], ['average', 0.35], ['skilled', 0.15]];

// Continuous parameters go from `worst` (q=0) to `best` (q=1) inside a tier; `fixed` applies to the whole tier.
// Tham số liên tục đi từ `worst` (q=0) tới `best` (q=1) trong tầng; `fixed` áp dụng cho cả tầng.
const TIERS = {
  casual: {
    worst: { reactionMedian: 1.7, tau: 1.2, epsilon: 0.07, misread: 0.15, beltRecall: 0.85, tunnel: 0.25, distractProb: 0.07, distractMean: 3.0, shipperFocus: 0.5 },
    best: { reactionMedian: 1.3, tau: 0.9, epsilon: 0.04, misread: 0.08, beltRecall: 0.92, tunnel: 0.15, distractProb: 0.04, distractMean: 2.0, shipperFocus: 0.7 },
    fixed: { reactionSigma: 0.45, visibleRows: 2, digDepth: 0, reserve: 1, capWeight: 0.6 }
  },
  average: {
    worst: { reactionMedian: 1.2, tau: 0.8, epsilon: 0.035, misread: 0.06, beltRecall: 0.93, tunnel: 0.12, distractProb: 0.04, distractMean: 2.0, shipperFocus: 0.8 },
    best: { reactionMedian: 0.9, tau: 0.6, epsilon: 0.02, misread: 0.03, beltRecall: 0.97, tunnel: 0.07, distractProb: 0.025, distractMean: 1.5, shipperFocus: 0.95 },
    fixed: { reactionSigma: 0.35, visibleRows: 3, digDepth: 1, reserve: 2, capWeight: 1.0 }
  },
  skilled: {
    worst: { reactionMedian: 0.8, tau: 0.45, epsilon: 0.015, misread: 0.02, beltRecall: 0.98, tunnel: 0.05, distractProb: 0.02, distractMean: 1.5, shipperFocus: 1.0 },
    best: { reactionMedian: 0.55, tau: 0.3, epsilon: 0.005, misread: 0.0, beltRecall: 1.0, tunnel: 0.02, distractProb: 0.01, distractMean: 1.0, shipperFocus: 1.0 },
    fixed: { reactionSigma: 0.25, visibleRows: 3, digDepth: 2, reserve: 3, capWeight: 1.4 }
  }
};

// Shared scoring and timing weights; identical for every profile and level.
// Trọng số chấm điểm và thời gian dùng chung; giống nhau cho mọi hồ sơ và mọi màn.
const W = {
  need: 3.0, older: 1.0, newer: 0.85, base: 0.4, shipper: 1.5, shipperHorizon: 30,
  surplus: 1.0, surplusFull: 2.0, capacity: 1.5, usefulCapacityShare: 0.3,
  dig: 1.2, digSecond: 0.5, hidden: 0.2,
  waitActive: 1.0, waitIdle: -0.5, idleCost: 0.4, waitRecheck: 0.6,
  hick: 0.15, motor: 0.25, rejectDelay: 0.6, rejectMemory: 3.0, orient: 1.5
};

const CATALOG = loadEngine();

// EN: Loads lib/js-yaml.min.js, core.js and play-engine.js only when missing, sets the shared catalog, and (1.0.2) refuses to run
//     on a Core without orderBases so a stale core.js cannot silently fall back to first-base-only rules.
// VI: Chỉ nạp lib/js-yaml.min.js, core.js và play-engine.js khi chưa có, đặt catalog dùng chung, và (1.0.2) từ chối chạy
//     với Core thiếu orderBases để core.js cũ không âm thầm quay về luật chỉ một đế đầu.
function loadEngine() {
  if (!globalThis.Core) {
    const yamlContext = vm.createContext({});
    vm.runInContext(fs.readFileSync(path.join(STUDIO_DIR, 'lib', 'js-yaml.min.js'), 'utf8'), yamlContext);
    if (!yamlContext.jsyaml) throw new Error('js-yaml did not expose jsyaml in its vm context');
    globalThis.jsyaml = yamlContext.jsyaml;
    vm.runInThisContext(fs.readFileSync(path.join(STUDIO_DIR, 'core.js'), 'utf8'));
  }
  if (typeof globalThis.Core.orderBases !== 'function') throw new Error(MODEL_VERSION + ' requires Core.orderBases (divided hotpot); core.js is out of date');
  if (!globalThis.LevelSimulation) vm.runInThisContext(fs.readFileSync(path.join(STUDIO_DIR, 'play-engine.js'), 'utf8'));
  const catalog = JSON.parse(fs.readFileSync(path.join(STUDIO_DIR, 'catalog.json'), 'utf8'));
  globalThis.Core.setCatalog(catalog);
  return catalog;
}

// EN: Creates a reproducible mulberry32 random generator from a 32-bit seed.
// VI: Tạo bộ sinh ngẫu nhiên mulberry32 tái lập được từ seed 32-bit.
function createRandom(seed) {
  let a = seed >>> 0;
  return () => {
    a = (a + 0x6D2B79F5) >>> 0;
    let t = a;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

// EN: Scrambles the public run seed so consecutive seeds give uncorrelated streams.
// VI: Trộn seed công khai để các seed liên tiếp cho chuỗi ngẫu nhiên không tương quan.
function scramble(seed) {
  return Math.imul((seed >>> 0) ^ 0x9E3779B9, 0x85EBCA6B) >>> 0;
}

// EN: Draws one standard normal sample with Box–Muller.
// VI: Lấy một mẫu phân phối chuẩn tắc bằng Box–Muller.
function normal(random) {
  const u = Math.max(random(), 1e-12), v = random();
  return Math.sqrt(-2 * Math.log(u)) * Math.cos(2 * Math.PI * v);
}

// EN: Maps a population index to its fixed stratified profile; depends only on index and total, never on the level.
// VI: Ánh xạ chỉ số quần thể sang hồ sơ phân tầng cố định; chỉ phụ thuộc chỉ số và tổng, không phụ thuộc màn.
function profileFor(index, total = 100) {
  const fraction = (index + 0.5) / total;
  let start = 0;
  for (const [tier, share] of TIER_SHARES) {
    if (fraction < start + share || tier === 'skilled') {
      const q = Math.min(1, Math.max(0, (fraction - start) / share));
      const table = TIERS[tier], params = {};
      for (const key of Object.keys(table.worst)) params[key] = table.worst[key] + (table.best[key] - table.worst[key]) * q;
      return { model: MODEL_VERSION, index, tier, q: round(q, 4), skill: round(fraction, 4), ...params, ...table.fixed };
    }
    start += share;
  }
}

// EN: Rounds a number for compact records.
// VI: Làm tròn số để bản ghi gọn.
function round(value, digits = 2) {
  const scale = 10 ** digits;
  return Math.round(value * scale) / scale;
}

// EN: Removes one occurrence of each listed type from a recipe copy, keeping recipe order (same order as the engine's splice).
// VI: Bỏ một lần xuất hiện của mỗi loại trong danh sách khỏi bản sao công thức, giữ thứ tự công thức (giống splice của engine).
function subtractTypes(recipe, used) {
  const left = [...recipe];
  for (const type of used) {
    const index = left.indexOf(type);
    if (index >= 0) left.splice(index, 1);
  }
  return left;
}

// EN: (1.0.2) Returns the order's base icons from the shared Core rule: both broths of a divided hotpot, else [recipe[0]].
//     Derived from the visible recipe icons only, so it is not a hidden-state oracle.
// VI: (1.0.2) Trả các icon đế của order theo luật Core dùng chung: hai nước lẩu của nồi chia ngăn, ngược lại [recipe[0]].
//     Chỉ suy từ icon công thức nhìn thấy, nên không phải thông tin ẩn.
function orderBases(recipe) {
  return globalThis.Core.orderBases([...recipe]);
}

// EN: (1.0.2) Lists bases not yet in ARRIVED (multiset); a visible flight does not count, matching the old strict baseReady.
//     One base: [recipe[0]] until it arrives, then [] — the same test as 1.0.1's arrived.includes(recipe[0]).
// VI: (1.0.2) Liệt kê đế chưa có trong ARRIVED (đa tập); chuyến bay nhìn thấy không tính, giống baseReady chặt cũ.
//     Một đế: [recipe[0]] tới khi đến nơi, rồi [] — cùng phép thử arrived.includes(recipe[0]) của 1.0.1.
function pendingBases(bases, arrived) {
  return subtractTypes(bases, arrived);
}

// EN: Rebuilds one order-card dish from what the screen shows: recipe icons, arrived ticks and a visible flight towards it.
//     (1.0.2) Adds `bases` and `pendingBases`; baseReady is true only when every base icon is in ARRIVED.
// VI: Dựng lại một món trên thẻ order từ những gì màn hình hiển thị: icon công thức, dấu đã nhận và chuyến bay nhìn thấy tới món đó.
//     (1.0.2) Thêm `bases` và `pendingBases`; baseReady chỉ đúng khi mọi icon đế đã có trong ARRIVED.
function visibleDish(sim, dish) {
  const flight = dish.incoming && sim.flights.includes(dish.incoming) ? dish.incoming.type : null;
  const used = flight == null ? dish.arrived : [...dish.arrived, flight];
  const bases = orderBases(dish.recipe), pending = pendingBases(bases, dish.arrived);
  return { recipe: [...dish.recipe], missing: subtractTypes(dish.recipe, used), arrived: [...dish.arrived], incoming: flight, bases, pendingBases: pending, baseReady: pending.length === 0 };
}

// EN: Copies the engine's own dish state (1.0.0 behaviour); kept only to reproduce and measure the old observation.
//     (1.0.2) Also attaches bases/pendingBases from the recipe so the shared policy code works; baseReady stays the engine's value.
// VI: Sao chép trạng thái món của engine (hành vi 1.0.0); chỉ giữ lại để tái lập và đo quan sát cũ.
//     (1.0.2) Gắn thêm bases/pendingBases từ công thức để mã chính sách dùng chung chạy được; baseReady vẫn là giá trị của engine.
function engineDish(dish) {
  const bases = orderBases(dish.recipe);
  return { recipe: [...dish.recipe], missing: [...dish.missing], arrived: [...dish.arrived], incoming: dish.incoming ? dish.incoming.type : null, bases, pendingBases: dish.baseReady ? [] : pendingBases(bases, dish.arrived), baseReady: dish.baseReady };
}

// EN: Builds the masked observation: current customers, belt, chef, visible rows and pickable top groups; hidden contents and future customers are excluded.
// VI: Tạo quan sát đã che: khách hiện tại, băng, đầu bếp, các hàng nhìn thấy và nhóm lấy được ở đầu cột; không có nội dung đĩa ẩn và khách tương lai.
function observe(sim, visibleRows, mode = 'strict') {
  const customers = [];
  let transitioning = false;
  for (const lane of [...sim.lanes].sort((a, b) => a.stamp - b.stamp)) {
    const c = sim.customer(lane);
    if (!c) {
      if (lane.departAt != null || sim.time < lane.waitUntil) transitioning = true;
      continue;
    }
    const open = c.dishes.filter(d => !d.done);
    customers.push({ number: c.number, type: c.customerType, timeLeft: c.timeLeft, dishes: open.map(d => mode === 'engine' ? engineDish(d) : visibleDish(sim, d)) });
  }
  const board = sim.dishes.filter(d => d.y < visibleRows).map(maskDish);
  const candidates = [], seen = new Set();
  for (const d of sim.dishes) {
    if (!sim.head(d)) continue;
    const key = d.group == null ? 'd' + d.id : 'g' + d.group;
    if (seen.has(key)) continue;
    seen.add(key);
    const group = sim.members(d);
    if (!sim.exposed(group) || group.some(m => m.isHidden || (m.isFrozen && m.blockValue > 0))) continue;
    candidates.push({ id: d.id, x: d.x, y: d.y, ids: group.map(m => m.id), members: group.map(maskDish) });
  }
  // A plate the chef is holding that has no belt slot behind it is the direct-serve overflow portion; the player sees it in the chef's hands.
  // Đĩa đầu bếp đang cầm mà không có ô băng phía sau là phần dư phục vụ thẳng; người chơi thấy nó trên tay đầu bếp.
  const chefHeld = mode === 'strict' && sim.chefItem && !sim.slots.some(s => s.item === sim.chefItem) ? sim.chefItem.type : null;
  return {
    time: sim.time, free: sim.boardCapacity(), slots: sim.slots.length, chefBusy: !!sim.chefItem, chefHeld,
    flying: sim.flights.length > 0, transitioning, served: sim.served, customers,
    belt: sim.slots.filter(s => s.item).map(s => ({ type: s.item.type, state: s.item.state })), board, candidates
  };
}

// EN: Copies a dish's visible geometry and, only when its lid is open, its portion types including both halves of a double.
// VI: Sao chép hình dạng nhìn thấy của đĩa và, chỉ khi đã mở nắp, loại từng phần gồm cả hai nửa đĩa đôi.
function maskDish(d) {
  const portions = [];
  if (!d.isHidden) {
    for (let i = 0; i < d.requiredCount; i++) portions.push({ type: d.foodType, half: 0 });
    if (d.dishShape) for (let i = 0; i < d.secondCount; i++) portions.push({ type: d.secondFoodType, half: 1 });
  }
  return { id: d.id, x: d.x, y: d.y, w: d.w, h: d.h, group: d.group, double: !!d.dishShape, hidden: !!d.isHidden, frozen: !!(d.isFrozen && d.blockValue > 0), portions: d.isHidden ? null : portions };
}

// EN: Chooses pick or wait from one masked observation using perceived needs, scored options, epsilon slips and softmax.
// VI: Chọn lấy đĩa hoặc chờ từ một quan sát đã che, dùng nhu cầu cảm nhận, điểm lựa chọn, lỗi epsilon và softmax.
function decide(obs, profile, random, memory) {
  noteProgress(obs, memory);
  const needs = perceiveNeeds(obs, profile, random);
  const options = [];
  for (const candidate of obs.candidates) {
    if ((memory.rejectedUntil.get(candidate.id) ?? -1) > obs.time) continue;
    const option = scoreCandidate(candidate, perceivePortions(candidate, profile, random), needs, obs, profile);
    if (option) options.push(option);
  }
  const wait = { kind: 'wait', score: scoreWait(obs, memory), options: options.length };
  if (!options.length) return wait;
  if (random() < profile.epsilon) return { ...options[Math.floor(random() * options.length)], slip: true, options: options.length };
  const chosen = softmaxChoice([...options, wait], profile.tau, random);
  return { ...chosen, options: options.length };
}

// EN: Restarts the policy's idle clock whenever visible serving, belt, chef or customer state changes.
// VI: Đặt lại đồng hồ rảnh của chính sách mỗi khi trạng thái phục vụ, băng, đầu bếp hoặc khách nhìn thấy thay đổi.
function noteProgress(obs, memory) {
  const parts = [obs.served, obs.belt, obs.customers.map(c => [c.number, c.dishes.map(d => [d.arrived.length, d.missing.length, d.incoming])])];
  if (obs.chefHeld != null) parts.push(obs.chefHeld);
  const signature = JSON.stringify(parts);
  if (signature !== memory.signature) {
    memory.signature = signature;
    memory.changedAt = obs.time;
  }
}

// EN: Lists missing ingredients of seated customers oldest-first, optionally only the oldest (tunnel vision), minus belt and chef-held food the player remembers.
//     (1.0.2) A missing item gets the base flag when its type is any base icon not yet arrived (either broth of a divided hotpot).
//     With one base this equals 1.0.1's `type === recipe[0] && !baseReady`.
// VI: Liệt kê nguyên liệu còn thiếu của khách đang ngồi theo thứ tự đến, có thể chỉ khách cũ nhất (nhìn hẹp), trừ món trên băng và trên tay đầu bếp mà người chơi nhớ.
//     (1.0.2) Món thiếu được gắn cờ đế khi loại của nó là icon đế bất kỳ chưa đến (nước lẩu nào của nồi chia ngăn cũng được).
//     Với một đế, điều này bằng `type === recipe[0] && !baseReady` của 1.0.1.
function perceiveNeeds(obs, profile, random) {
  const customers = random() < profile.tunnel ? obs.customers.slice(0, 1) : obs.customers;
  const needs = [];
  customers.forEach((c, order) => {
    for (const dish of c.dishes) for (const type of dish.missing) needs.push({ type, order, timeLeft: c.timeLeft, base: !dish.baseReady && dish.pendingBases.includes(type) });
  });
  const held = obs.chefHeld == null ? obs.belt : [...obs.belt, { type: obs.chefHeld }];
  for (const item of held) {
    if (random() >= profile.beltRecall) continue;
    const index = needs.findIndex(n => n.type === item.type);
    if (index >= 0) needs.splice(index, 1);
  }
  return needs;
}

// EN: Reads a group's portion types; a misread keeps only the clicked dish's first half, ignoring second halves and linked members.
// VI: Đọc loại phần của nhóm; khi đọc sót chỉ giữ nửa đầu của đĩa được bấm, bỏ nửa thứ hai và các đĩa nối.
function perceivePortions(candidate, profile, random) {
  const complex = candidate.members.length > 1 || candidate.members.some(m => m.double);
  if (complex && random() < profile.misread) return candidate.members.find(m => m.id === candidate.id).portions.filter(p => p.half === 0).map(p => p.type);
  return candidate.members.flatMap(m => m.portions.map(p => p.type));
}

// EN: Scores one pick by matched need value, surplus and capacity penalties and visible dig value; returns null when the player sees it cannot fit.
// VI: Chấm điểm một lượt lấy theo giá trị nhu cầu khớp, phạt món thừa và sức chứa, giá trị đào nhìn thấy; trả null khi người chơi thấy không vừa.
function scoreCandidate(candidate, perceived, needs, obs, profile) {
  const count = perceived.length;
  if (count > obs.free + 1) return null;
  const remaining = [...needs];
  let gain = 0, useful = 0;
  for (const type of perceived) {
    const index = remaining.findIndex(n => n.type === type);
    if (index < 0) continue;
    gain += needValue(remaining[index], profile);
    useful++;
    remaining.splice(index, 1);
  }
  if (count === obs.free + 1 && (obs.chefBusy || useful === 0)) return null;
  const surplus = count - useful;
  const freeAfter = Math.max(0, obs.free - count);
  const fullness = 1 - freeAfter / obs.slots;
  const capacityShare = surplus > 0 ? 1 : W.usefulCapacityShare;
  const score = gain
    - surplus * W.surplus * (1 + W.surplusFull * fullness)
    - capacityShare * profile.capWeight * W.capacity * Math.max(0, profile.reserve - freeAfter)
    + digValue(candidate, remaining, obs, profile);
  return { kind: 'pick', id: candidate.id, x: candidate.x, y: candidate.y, perceived: count, useful, surplus, score };
}

// EN: Values one matched need by customer order, base unlocking and visible timer urgency scaled by the profile's shipper focus.
// VI: Định giá một nhu cầu khớp theo thứ tự khách, việc mở đế và độ gấp đồng hồ nhìn thấy, nhân với mức chú ý shipper của hồ sơ.
function needValue(need, profile) {
  let value = W.need * (need.order === 0 ? W.older : W.newer) + (need.base ? W.base : 0);
  if (need.timeLeft != null) value += W.need * W.shipper * profile.shipperFocus * Math.min(1, Math.max(0, (W.shipperHorizon - need.timeLeft) / W.shipperHorizon));
  return value;
}

// EN: Adds value for visible open dishes (or closed lids) that this pick would bring up, limited by the profile's dig depth and visible rows.
// VI: Cộng giá trị cho đĩa mở (hoặc nắp đóng) nhìn thấy sẽ lộ lên sau lượt lấy, giới hạn theo độ sâu đào và số hàng nhìn thấy của hồ sơ.
function digValue(candidate, remaining, obs, profile) {
  if (profile.digDepth < 1) return 0;
  const exclude = new Set(candidate.ids), counted = new Set(), wants = [...remaining];
  let layer = candidate.members, value = 0;
  for (let level = 1; level <= profile.digDepth; level++) {
    const weight = level === 1 ? 1 : W.digSecond, next = [];
    for (const m of layer) for (let x = m.x; x < m.x + m.w; x++) {
      const below = dishBelow(obs.board, x, m.y + m.h, exclude);
      if (!below || counted.has(below.id)) continue;
      counted.add(below.id);
      next.push(below);
      if (below.hidden) { value += W.hidden * weight; continue; }
      for (const p of below.portions) {
        const index = wants.findIndex(n => n.type === p.type);
        if (index >= 0) { value += W.dig * weight; wants.splice(index, 1); }
      }
    }
    layer = next;
  }
  return value;
}

// EN: Finds the nearest visible dish in a column at or below a row, skipping the picked group.
// VI: Tìm đĩa nhìn thấy gần nhất trong cột từ một hàng trở xuống, bỏ qua nhóm đang lấy.
function dishBelow(board, x, fromY, exclude) {
  let best = null;
  for (const d of board) if (!exclude.has(d.id) && x >= d.x && x < d.x + d.w && d.y >= fromY && (!best || d.y < best.y)) best = d;
  return best;
}

// EN: Scores waiting: attractive while visible activity can still progress, decaying linearly with time since the last visible change.
// VI: Chấm điểm chờ: hấp dẫn khi hoạt động nhìn thấy còn tiến triển, giảm tuyến tính theo thời gian từ lần thay đổi gần nhất.
function scoreWait(obs, memory) {
  const active = obs.chefBusy || obs.flying || obs.transitioning || beltServable(obs);
  return (active ? W.waitActive : W.waitIdle) - W.idleCost * (obs.time - memory.changedAt);
}

// EN: Checks whether any visible belt food can be accepted now by a seated customer: one incoming per dish, toppings only after
//     ALL bases arrived, and (1.0.2) any still-missing base accepted first (either broth of a divided hotpot).
//     This is the bot's "can serve visible" check; with one base it equals 1.0.1's `baseReady || type === recipe[0]`.
// VI: Kiểm tra món trên băng nhìn thấy có khách đang ngồi nhận ngay không: mỗi món một chuyến bay, topping chỉ sau khi
//     MỌI đế đã đến, và (1.0.2) đế còn thiếu nào cũng nhận trước được (nước lẩu nào của nồi chia ngăn cũng được).
//     Đây là phép kiểm tra "phục vụ được nhìn thấy" của bot; với một đế nó bằng `baseReady || type === recipe[0]` của 1.0.1.
function beltServable(obs) {
  return obs.belt.some(item => obs.customers.some(c => c.dishes.some(d => d.incoming == null && d.missing.includes(item.type) && (d.baseReady || d.pendingBases.includes(item.type)))));
}

// EN: Samples one option with probability proportional to exp(score / tau).
// VI: Lấy mẫu một lựa chọn với xác suất tỷ lệ exp(điểm / tau).
function softmaxChoice(options, tau, random) {
  const top = Math.max(...options.map(o => o.score));
  const weights = options.map(o => Math.exp((o.score - top) / tau));
  let r = random() * weights.reduce((a, b) => a + b, 0);
  for (let i = 0; i < options.length; i++) {
    r -= weights[i];
    if (r <= 0) return options[i];
  }
  return options[options.length - 1];
}

// EN: Samples a log-normal reaction time plus Hick–Hyman choice cost and an occasional exponential distraction, in x1 game seconds.
// VI: Lấy mẫu thời gian phản ứng log-normal cộng chi phí lựa chọn Hick–Hyman và lúc mất tập trung theo phân phối mũ, tính bằng giây game x1.
function reactionDelay(profile, random, optionCount) {
  let delay = Math.exp(Math.log(profile.reactionMedian) + profile.reactionSigma * normal(random)) + W.hick * Math.log2(1 + optionCount);
  if (random() < profile.distractProb) delay += -Math.log(1 - random()) * profile.distractMean;
  return delay;
}

// EN: Plays one run with a fresh simulation, fixed profile and seed-driven randomness; declines revives and stops at win, loss, stall or horizon.
// VI: Chơi một lượt với mô phỏng mới, hồ sơ cố định và ngẫu nhiên theo seed; từ chối hồi sinh, dừng khi thắng, thua, đứng yên hoặc hết giới hạn.
function play(data, index, total = 100, seedBase = 310000, trace = false, options = {}) {
  const observation = options.observation === 'engine' ? 'engine' : 'strict';
  const profile = profileFor(index, total);
  const seed = seedBase + index;
  const random = createRandom(scramble(seed));
  const sim = new globalThis.LevelSimulation(data, CATALOG);
  const memory = { changedAt: 0, signature: '', rejectedUntil: new Map() };
  const stats = { attempts: 0, rejected: 0, peak: 0, shipperLowest: null, progressAt: 0, progressKey: '', decisions: 0, waits: 0, slips: 0, zeroUsefulPicks: 0, surplusPortions: 0, obsMismatchDecisions: 0, chefDirectDecisions: 0 };
  const actions = trace ? [] : null;
  let nextAt = W.orient * profile.reactionMedian + reactionDelay(profile, random, 0);
  let cause = null;
  while (!cause) {
    trackStats(sim, stats);
    cause = outcome(sim, stats);
    if (cause) break;
    if (sim.time >= nextAt) nextAt = act(sim, profile, random, memory, stats, actions, observation);
    else advance(sim, Math.min(nextAt, sim.time + MAX_STEP_SECONDS));
  }
  const record = buildRecord(sim, profile, seed, cause, stats, observation);
  if (sim.state === 'ReviveOffered') sim.declineRevive();
  if (trace) record.actions = actions;
  return record;
}

// EN: Logs peak belt use, lowest shipper timer and the last real progress time from engine state (logging only, not policy input).
// VI: Ghi mức dùng băng cao nhất, đồng hồ shipper thấp nhất và lần tiến triển thật gần nhất từ engine (chỉ để ghi, không cho chính sách).
function trackStats(sim, stats) {
  const occupied = sim.slots.filter(s => s.item).length;
  stats.peak = Math.max(stats.peak, occupied);
  for (const lane of sim.lanes) {
    const c = sim.customer(lane);
    if (c?.customerType === 2 && c.timeLeft != null) stats.shipperLowest = stats.shipperLowest == null ? c.timeLeft : Math.min(stats.shipperLowest, c.timeLeft);
  }
  const arrived = sim.customers.reduce((sum, c) => sum + c.dishes.reduce((s, d) => s + d.arrived.length + (d.done ? 1 : 0), 0), 0);
  const key = [sim.served, sim.moves, arrived, sim.slots.map(s => s.item ? s.item.state : '-').join('')].join('|');
  if (key !== stats.progressKey) {
    stats.progressKey = key;
    stats.progressAt = sim.time;
  }
}

// EN: Counts (logging only) whether the observed order cards differ from the engine's internal missing lists at this decision.
// VI: Đếm (chỉ để ghi) việc thẻ order quan sát được có khác danh sách thiếu nội bộ của engine ở quyết định này không.
function auditObservation(sim, obs, stats) {
  if (sim.chefItem && !sim.slots.some(s => s.item === sim.chefItem)) stats.chefDirectDecisions++;
  const engine = [];
  for (const lane of [...sim.lanes].sort((a, b) => a.stamp - b.stamp)) {
    const c = sim.customer(lane);
    if (c) engine.push(c.dishes.filter(d => !d.done).map(d => d.missing.join(',')).join(';'));
  }
  const seen = obs.customers.map(c => c.dishes.map(d => d.missing.join(',')).join(';'));
  if (engine.join('|') !== seen.join('|')) stats.obsMismatchDecisions++;
}

// EN: Classifies the run end: win, engine timeout/capacity offer (treated as loss), 1800 s horizon or 90 s without progress.
// VI: Phân loại kết thúc: thắng, engine mời hồi sinh do hết giờ/sức chứa (tính thua), giới hạn 1800 s hoặc 90 s không tiến triển.
function outcome(sim, stats) {
  if (sim.state === 'Won') return 'win';
  if (sim.state === 'ReviveOffered') return sim.failed;
  if (sim.time >= HORIZON_SECONDS) return 'horizon';
  if (sim.time - stats.progressAt >= STALL_SECONDS) return 'stalled';
  return null;
}

// EN: Runs one decision: observes, chooses, attempts the pick and schedules the next decision; rejected taps are remembered briefly.
// VI: Thực hiện một quyết định: quan sát, chọn, thử lấy và hẹn lần quyết định sau; lượt bấm bị từ chối được nhớ trong thời gian ngắn.
function act(sim, profile, random, memory, stats, actions, observation) {
  const obs = observe(sim, profile.visibleRows, observation);
  auditObservation(sim, obs, stats);
  const choice = decide(obs, profile, random, memory);
  stats.decisions++;
  const entry = actions ? { t: round(sim.time), kind: choice.kind, score: round(choice.score, 3), options: choice.options, free: obs.free } : null;
  if (choice.kind === 'wait') {
    stats.waits++;
    actions?.push(entry);
    return sim.time + profile.reactionMedian * W.waitRecheck * (0.75 + 0.5 * random());
  }
  stats.attempts++;
  if (choice.slip) stats.slips++;
  const ok = sim.pick(choice.id);
  if (entry) actions.push({ ...entry, kind: ok ? 'pick' : 'reject', id: choice.id, x: choice.x, y: choice.y, perceived: choice.perceived, useful: choice.useful, surplus: choice.surplus, slip: !!choice.slip, ...(ok ? {} : { reason: sim.message }) });
  if (ok) {
    if (choice.useful === 0) stats.zeroUsefulPicks++;
    stats.surplusPortions += choice.surplus;
    return sim.time + W.motor + reactionDelay(profile, random, choice.options);
  }
  stats.rejected++;
  memory.rejectedUntil.set(choice.id, sim.time + W.rejectMemory);
  return sim.time + W.rejectDelay + reactionDelay(profile, random, choice.options);
}

// EN: Advances the engine to a target game time, compensating the pre-win speed multiplier so bot time stays in game seconds.
// VI: Chạy engine tới thời điểm game mục tiêu, bù hệ số tăng tốc pre-win để thời gian bot vẫn tính bằng giây game.
function advance(sim, target) {
  const speed = sim.preWin ? sim.config.preWin.speedMultiplier : 1;
  sim.update(Math.max(0.025, target - sim.time) / speed);
}

// EN: Builds the run record; failures list both seated customers and the primary one (expired timer, else oldest lane).
// VI: Tạo bản ghi lượt chơi; khi thua ghi cả hai khách đang ngồi và khách chính (hết giờ, nếu không thì làn cũ nhất).
function buildRecord(sim, profile, seed, cause, stats, observation) {
  const won = cause === 'win';
  const seated = [...sim.lanes].sort((a, b) => a.stamp - b.stamp).map(l => l.customers[l.index]).filter(Boolean);
  const expired = seated.find(c => c.timeLeft === 0 && (c.customerType === 2 || sim.unity.failOnTimeout));
  return {
    seed, profile: profile.tier, skill: profile.skill, won, cause, observation,
    gameSeconds: round(sim.time), served: sim.served, moves: sim.moves,
    attempts: stats.attempts, rejected: stats.rejected, peak: stats.peak,
    shipperLowest: stats.shipperLowest == null ? null : round(stats.shipperLowest),
    activeCustomers: won ? [] : seated.map(c => c.number),
    primaryCustomer: won ? null : (cause === 'timeout' && expired ? expired.number : seated[0]?.number ?? null),
    occupiedAtEnd: sim.slots.filter(s => s.item).length,
    remainingPlates: sim.dishes.length,
    decisions: stats.decisions, waits: stats.waits, slips: stats.slips, zeroUsefulPicks: stats.zeroUsefulPicks, surplusPortions: stats.surplusPortions,
    obsMismatchDecisions: stats.obsMismatchDecisions, chefDirectDecisions: stats.chefDirectDecisions
  };
}

// EN: Runs the fixed population on one level and summarizes wins, causes and median winning time; every run is kept.
// VI: Chạy quần thể cố định trên một màn và tổng hợp số thắng, nguyên nhân và trung vị thời gian thắng; giữ mọi lượt chơi.
function evaluate(data, runs = 100, seedBase = 310000, options = {}) {
  const records = [];
  for (let i = 0; i < runs; i++) records.push(play(data, i, runs, seedBase, false, options));
  const wins = records.filter(r => r.won).length;
  const causes = {};
  for (const r of records) causes[r.cause] = (causes[r.cause] || 0) + 1;
  const times = records.filter(r => r.won).map(r => r.gameSeconds).sort((a, b) => a - b);
  const mid = times.length >> 1;
  const medianWinSeconds = !times.length ? null : times.length % 2 ? times[mid] : round((times[mid - 1] + times[mid]) / 2);
  return { model: MODEL_VERSION, observation: options.observation === 'engine' ? 'engine' : 'strict', seedBase, runs, wins, winRate: wins / runs, causes, medianWinSeconds, records };
}

module.exports = { MODEL_VERSION, STUDIO_DIR, evaluate, play, profileFor };
