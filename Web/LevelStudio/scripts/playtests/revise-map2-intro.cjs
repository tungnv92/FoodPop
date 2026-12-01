const fs = require('node:fs');
const crypto = require('node:crypto');
const codex = require('./human-bot.cjs');
const claude = require('./claude-independent-bot.cjs');
const root = 'E:/FoodPop';
const output = root + '/output/Map2Playtests';
const specs = {
  32: { links: 0, distant: 0, hidden: 10 },
  33: { links: 2, distant: 1, hidden: 10 },
  34: { links: 3, distant: 1, hidden: 15 },
  35: { links: 8, distant: 0, hidden: 17 }
};

// EN: Produces reproducible layout choices without changing either player model.
// VI: Sinh lựa chọn bố cục tái hiện được, không đổi mô hình người chơi của hai bot.
function randomFor(seed) {
  let state = seed >>> 0;
  return () => ((state = (Math.imul(state, 1664525) + 1013904223) >>> 0) / 4294967296);
}

// EN: Lists real plate anchors, excluding the cell covered by a double plate.
// VI: Liệt kê ô gốc đĩa thật, bỏ ô bị đĩa đôi che.
function anchors(data) {
  const result = [];
  for (let y = 0; y < data.boardRows; y++) {
    for (let x = 0; x < data.boardColumns; x++) {
      const cell = Core.cell(data, x, y);
      if (cell.foodType && !Core.covering(data, x, y)) result.push({ x, y, cell });
    }
  }
  return result;
}

// EN: Combines neighboring singles into a double while preserving portions and any explicitly protected link endpoints.
// VI: Gộp đĩa đơn cạnh nhau thành đĩa đôi, giữ đủ nguyên liệu và các đầu nối cần bảo toàn.
function addDouble(data, shape, random, protectedCells = new Set(), maximumPortions = 4) {
  const candidates = [];
  for (const a of anchors(data)) {
    if (a.y < 3 || a.cell.dishShape || protectedCells.has(a.x + ',' + a.y)) continue;
    const x = a.x + (shape === 2 ? 1 : 0);
    const y = a.y + (shape === 1 ? 1 : 0);
    const b = Core.cell(data, x, y);
    if (!b?.foodType || b.dishShape || Core.covering(data, x, y) || protectedCells.has(x + ',' + y)) continue;
    if (a.cell.foodType === b.foodType || a.cell.requiredCount + b.requiredCount > maximumPortions) continue;
    if (data.difficultyMode !== 1 && !Core.customerQueue(data).some(c => { const types = Core.orderIngredients(c).flat(); return types.includes(a.cell.foodType) && types.includes(b.foodType); })) continue;
    candidates.push({ a, b, x, y });
  }
  if (!candidates.length) return false;
  const chosen = candidates[Math.floor(random() * candidates.length)];
  Object.assign(chosen.a.cell, {
    dishShape: shape, secondFoodType: chosen.b.foodType, secondCount: chosen.b.requiredCount,
    isHidden: chosen.a.cell.isHidden || chosen.b.isHidden ? 1 : 0
  });
  data.ingredientBoard[chosen.x].foods[chosen.y] = Core.emptyCell();
  return true;
}

// EN: Uses singles and eight adjacent pairs, frees the juice pair and postpones the five-topping pot to customer14.
// VI: Hard35 dùng đĩa đơn và tám cặp nối gần, tách cặp nước ép và dời nồi năm topping sang khách14.
function hardCandidate(level, attempt) {
  const data = level.data, random = randomFor(350009 + attempt * 104729);
  data.dishLinks = data.dishLinks.filter(link => !link.dishes.some(p => p.x === 3 && p.y === 5));
  const queue = Core.customerQueue(data);
  const earlier = Core.orderIngredients(queue[12]), later = Core.orderIngredients(queue[13]);
  [earlier[0], later[0]] = [later[0], earlier[0]];
  Core.setOrderGroups(queue[12], earlier, codex.catalog);
  Core.setOrderGroups(queue[13], later, codex.catalog);
  const cells = anchors(data);
  for (const p of cells) p.cell.isHidden = 0;
  const eligible = cells.filter(p => p.y > 0);
  for (let i = eligible.length - 1; i > 0; i--) {
    const j = Math.floor(random() * (i + 1));
    [eligible[i], eligible[j]] = [eligible[j], eligible[i]];
  }
  for (const p of eligible.slice(0, specs[35].hidden)) p.cell.isHidden = 1;
  return level;
}
// EN: Rejects dependency cycles between linked groups and double footprints before any bot playthrough.
// VI: Loại chu kỳ chặn giữa nhóm nối và vùng đĩa đôi trước khi chạy bot.
function canClearBoard(data) {
  const cells = anchors(data);
  const owner = new Map();
  for (const [i, link] of data.dishLinks.entries()) for (const p of link.dishes) owner.set(p.x + ',' + p.y, 'g' + i);
  const key = p => owner.get(p.x + ',' + p.y) || 'p' + p.x + ',' + p.y;
  const dependencies = new Map();
  for (const a of cells) {
    const id = key(a), above = dependencies.get(id) || new Set();
    for (const b of cells) {
      if (b.y >= a.y || key(b) === id) continue;
      const aw = a.cell.dishShape === 2 ? 2 : 1, bw = b.cell.dishShape === 2 ? 2 : 1;
      if (a.x < b.x + bw && b.x < a.x + aw) above.add(key(b));
    }
    dependencies.set(id, above);
  }
  let removed;
  do {
    removed = false;
    for (const [id, above] of dependencies) {
      if (above.size) continue;
      dependencies.delete(id);
      for (const others of dependencies.values()) others.delete(id);
      removed = true;
    }
  } while (removed);
  return dependencies.size === 0;
}

// EN: Adds diagonal links two or three rows apart, including the requested row1/column1 to row3-or4/column2-or3 example.
// VI: Thêm nối chéo lệch hai hoặc ba hàng, có cặp hàng1/cột1 tới hàng3-hoặc4/cột2-hoặc3 như yêu cầu.
function addStaggeredPairs(data, count, random) {
  const earlyNeeds = new Set(Core.customerQueue(data).slice(0, 2).flatMap(c => Core.orderIngredients(c).flat()));
  const firstDual = Core.customerQueue(data).map(c => Core.orderIngredients(c)[0]).find(items => Core.orderBases(items).length === 2) || [];
  for (let index = 0; index < count; index++) {
    const used = new Set(data.dishLinks.flatMap(link => link.dishes.map(p => p.x + ',' + p.y)));
    const cells = anchors(data).filter(p => !used.has(p.x + ',' + p.y));
    const options = [];
    for (const a of cells) {
      for (const b of cells) {
        const dy = b.y - a.y, dx = Math.abs(b.x - a.x);
        if (dy < 2 || dy > 3 || dx < 1 || dx > 2) continue;
        if (data.difficultyMode === 1 && a.y < 3) continue;
        const left = a.x < b.x ? a : b;
        if (dx - (left.cell.dishShape === 2 ? 2 : 1) < 1 && dy - (a.cell.dishShape === 1 ? 2 : 1) < 1) continue;
        if (index === 0 && data.difficultyMode !== 1 && (a.x !== 0 || a.y !== 0 || b.x < 1 || b.x > 2)) continue;
        if (index === 0 && data.difficultyMode !== 1 && (dy !== 2 || !earlyNeeds.has(b.cell.foodType))) continue;
        if (index > 0 && data.difficultyMode === 1 && (!firstDual.includes(a.cell.foodType) || !firstDual.includes(b.cell.foodType))) continue;
        const portions = a.cell.requiredCount + b.cell.requiredCount
          + (a.cell.dishShape ? a.cell.secondCount : 0) + (b.cell.dishShape ? b.cell.secondCount : 0);
        if (portions > (data.difficultyMode === 1 ? 6 : 4)) continue;
        if (data.difficultyMode === 1 && portions > 4) continue;
        if ((index > 0 || data.difficultyMode === 1) && !Core.customerQueue(data).some(c => { const types = Core.orderIngredients(c)[0]; return types.includes(a.cell.foodType) && types.includes(b.cell.foodType); })) continue;
        const pair = { dishes: [{ x: a.x, y: a.y }, { x: b.x, y: b.y }] };
        data.dishLinks.push(pair);
        if (canClearBoard(data)) options.push(pair);
        data.dishLinks.pop();
      }
    }
    if (!options.length) return false;
    data.dishLinks.push(options[Math.floor(random() * options.length)]);
  }
  return true;
}

// EN: Places a needed early food at the lower entrance endpoint so Normal levels teach staggered links without an arbitrary surplus gate.
// VI: Đưa nguyên liệu đang cần xuống đầu nối dưới để màn Normal dạy nối lệch hàng mà không ép lấy đồ dư vô cớ.
function prepareStaggeredEntrance(data, random) {
  const needed = new Set(Core.customerQueue(data).slice(0, 2).flatMap(c => Core.orderIngredients(c).flat()));
  const cells = anchors(data);
  const used = new Set(data.dishLinks.flatMap(link => link.dishes.map(p => p.x + ',' + p.y)));
  const targets = cells.filter(p => p.x >= 1 && p.x <= 2 && p.y === 2 && !p.cell.dishShape && !used.has(p.x + ',' + p.y));
  const sources = cells.filter(p => p.y === 1 && p.x === 0 && !p.cell.dishShape && needed.has(p.cell.foodType) && !used.has(p.x + ',' + p.y));
  if (!targets.length || !sources.length) return null;
  const target = targets[Math.floor(random() * targets.length)], source = sources[Math.floor(random() * sources.length)];
  const first = Core.clone(target.cell), second = Core.clone(source.cell);
  data.ingredientBoard[target.x].foods[target.y] = second;
  data.ingredientBoard[source.x].foods[source.y] = first;
  return target;
}

// EN: Creates touching pairs and staggered distant pairs, reserving a friendly teaching endpoint in Normal levels.
// VI: Tạo cặp cạnh và cặp xa lệch hàng, giữ sẵn đầu nối dễ học ở màn Normal.
function addPairs(data, spec, random) {
  const used = new Set();
  const reserved = spec.distant && data.difficultyMode !== 1 ? prepareStaggeredEntrance(data, random) : null;
  const cells = anchors(data).filter(p => p.y > 0);
  data.dishLinks = [];
  for (let index = 0; index < spec.links - spec.distant; index++) {
    const candidates = [];
    for (let i = 0; i < cells.length; i++) {
      const a = cells[i];
      if (used.has(a) || reserved && a.x === reserved.x && a.y === reserved.y) continue;
      for (const b of cells.slice(i + 1)) {
        if (used.has(b) || reserved && b.x === reserved.x && b.y === reserved.y) continue;
        const dx = Math.abs(a.x - b.x), dy = Math.abs(a.y - b.y);
        if (dx + dy !== 1) continue;
        const portions = a.cell.requiredCount + b.cell.requiredCount
          + (a.cell.dishShape ? a.cell.secondCount : 0) + (b.cell.dishShape ? b.cell.secondCount : 0);
        if (portions > (data.difficultyMode === 1 ? 6 : 4)) continue;
        if (!Core.customerQueue(data).some(c => { const types = Core.orderIngredients(c).flat(); return types.includes(a.cell.foodType) && types.includes(b.cell.foodType); })) continue;
        candidates.push({ a, b });
      }
    }
    if (!candidates.length) throw Error('No legal pair for index ' + index);
    const pair = candidates[Math.floor(random() * candidates.length)];
    data.dishLinks.push({ dishes: [pair.a, pair.b].map(p => ({ x: p.x, y: p.y })) });
    used.add(pair.a);
    used.add(pair.b);
  }
  return addStaggeredPairs(data, spec.distant, random);
}

// EN: Introduces a few two-broth pots from32, then minimally rebalances board portions to their actual recipes.
// VI: Giới thiệu vài nồi hai nước lẩu từ32, rồi chỉnh lượng nguyên liệu trên board theo đúng công thức mới.
function applyDualBroths(level, number, random) {
  const selected = { 32: [1, 8], 33: [8, 11], 34: [1, 5, 9], 35: [] }[number];
  const queue = Core.customerQueue(level.data);
  for (const [index, position] of selected.entries()) {
    const groups = Core.orderIngredients(queue[position]);
    const original = groups[0];
    const pair = number === 32 ? [29, 30] : original[0] === 31 ? [29, 31] : original[0] === 28 ? [28, 29] : [29, 30];
    const toppings = pair.includes(31) ? [39, 45, 44, 41] : [34, 42, 41, 44];
    const preferred = [...original.slice(1).filter(type => toppings.includes(type)), ...toppings];
    groups[0] = [...pair, ...[...new Set(preferred)].slice(0, Math.max(2, original.length - 2))];
    Core.setOrderGroups(queue[position], groups, codex.catalog);
  }
  if (number === 33) {
    for (const position of [5, 7, 9, 10, 12]) {
      const groups = Core.orderIngredients(queue[position]);
      groups[0].pop();
      Core.setOrderGroups(queue[position], groups, codex.catalog);
    }
  }
  const delta = new Map(Core.analyze(level.data, codex.catalog).balance.map(row => [row.id, -row.delta]));
  const cells = anchors(level.data).sort((a, b) => b.y - a.y || b.x - a.x);
  for (const p of cells) {
    while ((delta.get(p.cell.foodType) || 0) < 0) {
      const needed = [...delta].find(([, count]) => count > 0)?.[0];
      if (!needed) {
        delta.set(p.cell.foodType, delta.get(p.cell.foodType) + 1);
        p.cell.requiredCount--;
        if (!p.cell.requiredCount) level.data.ingredientBoard[p.x].foods[p.y] = Core.emptyCell();
        if (!p.cell.requiredCount) break;
        continue;
      }
      if (p.cell.requiredCount === 1) {
        delta.set(p.cell.foodType, delta.get(p.cell.foodType) + 1);
        p.cell.foodType = needed;
        delta.set(needed, delta.get(needed) - 1);
      } else {
        p.cell.requiredCount--;
        delta.set(p.cell.foodType, delta.get(p.cell.foodType) + 1);
        const target = cells.filter(p => p.cell.foodType === needed && p.cell.requiredCount < 3).sort((a, b) => number === 33 || number === 35 ? b.y - a.y || b.x - a.x : a.y - b.y || a.x - b.x)[0];
        if (!target) throw Error('New broth must already be unlocked');
        target.cell.requiredCount++;
        delta.set(needed, delta.get(needed) - 1);
      }
    }
  }
  for (const [type, count] of delta) {
    for (let i = 0; i < count; i++) {
      const target = cells.filter(p => p.cell.foodType === type && p.cell.requiredCount < 3).sort((a, b) => number === 33 || number === 35 ? b.y - a.y || b.x - a.x : a.y - b.y || a.x - b.x)[0];
      if (!target) throw Error('Missing unlocked ingredient ' + type);
      target.cell.requiredCount++;
    }
  }
}

// EN: Builds the revised introduction; Hard35 retains single-broth orders to limit combined mechanic pressure.
// VI: Tạo phần giới thiệu mới; Hard35 giữ nồi một nước lẩu để hạn chế áp lực khi kết hợp cơ chế.
function candidate(number, attempt) {
  if (number === 32) return Core.parseAsset(fs.readFileSync(__dirname + '/data/dual-broth-level32.asset', 'utf8'));
  const baseline = __dirname + '/data/intro-baseline-20261127/LevelConfig_' + number + '.asset';
  const level = Core.parseAsset(fs.readFileSync(baseline, 'utf8'));
  applyDualBroths(level, number, randomFor(number * 330001 + attempt * 104729));
  if (number === 35) return hardCandidate(level, attempt);
  const data = level.data, spec = specs[number], random = randomFor(number * 700001 + attempt * 104729);

  data.dishLinks = [];
  for (const p of anchors(data)) p.cell.isHidden = 0;
  if (!addDouble(data, attempt % 2 ? 1 : 2, random, new Set(), number >= 33 ? 3 : 4)) return null;
  if (!addDouble(data, attempt % 2 ? 2 : 1, random, new Set(), number >= 33 ? 3 : 4)) return null;
  if (!addPairs(data, spec, random)) return null;
  if (!canClearBoard(data)) return null;
  const entrance = data.dishLinks.find(link => link.dishes.some(p => p.x === 0 && p.y === 0));
  const visible = new Set((entrance?.dishes || []).map(p => p.x + ',' + p.y));
  const hidden = anchors(data).filter(p => p.y > 0 && !visible.has(p.x + ',' + p.y));
  for (let i = hidden.length - 1; i > 0; i--) {
    const j = Math.floor(random() * (i + 1));
    [hidden[i], hidden[j]] = [hidden[j], hidden[i]];
  }
  for (const p of hidden.slice(0, spec.hidden)) p.cell.isHidden = 1;
  return level;
}

// EN: Records fixed-policy evaluations; Hard selection uses35–40 wins as a buffer inside the requested30–40 target.
// VI: Ghi đánh giá với chính sách cố định; chọn Hard35–40 lượt thắng để có biên đệm trong mục tiêu30–40.
function revise(number, maximum, firstAttempt = 0) {
  const audit = output + '/dual-staggered-Level' + number + '.jsonl';
  for (let attempt = firstAttempt; attempt < maximum; attempt++) {
    const level = candidate(number, attempt);
    if (!level) continue;
    const analysis = Core.analyze(level.data, codex.catalog);
    if (analysis.issues.length || analysis.balance.some(row => row.delta)) throw Error('Invalid layout ' + number);
    const hard = level.data.difficultyMode === 1;
    const pilotA = codex.evaluate(level.data, 20, 710000);
    const pilotB = claude.evaluate(level.data, 20, 810000);
    const generator = number === 35 ? 'single-plate-hard35-v1' : 'dual-broth-staggered-v4';
    fs.appendFileSync(audit, JSON.stringify({ level: number, attempt, generator, stage: 'pilot20', codex: pilotA.wins, claude: pilotB.wins }) + '\n');
    if (hard ? pilotA.wins < 3 || pilotA.wins > 14 || pilotB.wins < 3 || pilotB.wins > 14
      : pilotA.wins < 19 || pilotB.wins < 19) continue;
    const A = codex.evaluate(level.data, 100, 210000), B = claude.evaluate(level.data, 100, 310000);
    const text = Core.exportAsset(level, codex.catalog);
    const hash = crypto.createHash('sha256').update(text).digest('hex');
    const row = { level: number, attempt, generator, hash, codex: A.wins, claude: B.wins, utc: new Date().toISOString() };
    fs.appendFileSync(audit, JSON.stringify(row) + '\n');
    console.log(JSON.stringify(row));
    if (hard ? A.wins < 35 || A.wins > 40 || B.wins < 35 || B.wins > 40 : A.wins <= 90 || B.wins <= 90) continue;
    fs.writeFileSync(root + '/output/Level' + number + '/web-only/LevelConfig_' + number + '.asset', text);
    for (const [suffix, result] of [['-bot.json', A], ['-claude-bot.json', B]]) {
      fs.writeFileSync(output + '/Level' + number + suffix, JSON.stringify({ ...result, inputHash: hash }, null, 2));
    }
    fs.writeFileSync(output + '/intro-revision-Level' + number + '.json', JSON.stringify({ ...row, spec: specs[number], status: 'local-target-met-awaiting-publication' }, null, 2));
    return row;
  }
  throw Error('No accepted candidate for Level' + number + ' after ' + maximum);
}

module.exports = { candidate, revise, anchors, specs, canClearBoard };
if (require.main === module) {
  for (const number of (process.argv[2] || '32,33,34,35').split(',').map(Number)) revise(number, +(process.argv[3] || 500), +(process.argv[4] || 0));
}

