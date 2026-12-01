const fs = require('node:fs');
const assert = require('node:assert/strict');
const codex = require('./human-bot.cjs');
const root = 'E:/FoodPop';

// EN: Measures footprint separation so a wide double touching a neighbor is not mislabeled as a distant link.
// VI: Đo khoảng cách vùng chiếm chỗ để đĩa đôi ngang chạm đĩa cạnh không bị tính nhầm là nối xa.
function distantPair(data, link) {
  const [a, b] = link.dishes;
  const ca = Core.cell(data, a.x, a.y), cb = Core.cell(data, b.x, b.y);
  const aw = ca.dishShape === 2 ? 2 : 1, ah = ca.dishShape === 1 ? 2 : 1;
  const bw = cb.dishShape === 2 ? 2 : 1, bh = cb.dishShape === 1 ? 2 : 1;
  return Math.max(a.x - b.x - bw, b.x - a.x - aw, a.y - b.y - bh, b.y - a.y - ah) >= 1;
}

// EN: Verifies the introduction, staggered Normal pairs and both double orientations; Hard35 uses single plates only.
// VI: Kiểm tra phần giới thiệu, nối lệch hàng ở Normal và hai hướng đĩa đôi; Hard35 chỉ dùng đĩa đơn.
function verifyLayouts() {
  const rows = [];
  const expected = { 31: [0, 0, 0, 0], 32: [0, 0, 10, 2], 33: [2, 1, 10, 2], 34: [3, 1, 15, 3], 35: [8, 0, 17, 0] };
  for (let number = 31; number <= 35; number++) {
    const data = Core.parseAsset(fs.readFileSync(root + '/output/Level' + number + '/web-only/LevelConfig_' + number + '.asset', 'utf8')).data;
    const previous = Core.parseAsset(fs.readFileSync(__dirname + '/data/intro-baseline-20261127/LevelConfig_' + number + '.asset', 'utf8')).data;
    const analysis = Core.analyze(data, codex.catalog);
    const queue = Core.customerQueue(data), previousQueue = Core.customerQueue(previous);
    assert.equal(queue.length, previousQueue.length);
    let dualPots = 0;
    for (const [index, customer] of queue.entries()) {
      const groups = Core.orderIngredients(customer);
      const previousGroups = Core.orderIngredients(previousQueue[index]);
      assert.equal(customer.customerType, previousQueue[index].customerType);
      assert.equal(customer.timeServe, previousQueue[index].timeServe);
      assert.equal(groups.length, previousGroups.length);
      assert.deepEqual(groups[1], previousGroups[1]);
      const bases = Core.orderBases(groups[0]);
      assert.ok(bases.length === 1 || bases.length === 2);
      assert.ok(groups[0].length - bases.length >= 2);
      assert.ok(groups[0].length <= 6);
      if (bases.length === 2) dualPots++;
    }
    assert.equal(dualPots, expected[number][3]);
    assert.equal(data.boardRows, previous.boardRows);
    assert.equal(data.boardColumns, previous.boardColumns);
    assert.equal(analysis.issues.length, 0);
    assert.ok(analysis.balance.every(row => row.delta === 0));
    assert.ok(data.dishLinks.every(link => link.dishes.length === 2));
    const cells = data.ingredientBoard.flatMap(column => column.foods);
    const vertical = cells.filter(cell => cell.foodType && cell.dishShape === 1).length;
    const horizontal = cells.filter(cell => cell.foodType && cell.dishShape === 2).length;
    const distant = data.dishLinks.filter(link => distantPair(data, link)).length;
    assert.equal(data.dishLinks.length, expected[number][0]);
    assert.equal(distant, expected[number][1]);
    assert.equal(cells.filter(cell => cell.foodType && cell.isHidden).length, expected[number][2]);
    const staggered = data.dishLinks.filter(link => distantPair(data, link));
    for (const link of staggered) {
      const [a, b] = link.dishes;
      assert.ok(Math.abs(a.y - b.y) >= 2 && Math.abs(a.y - b.y) <= 3);
      assert.ok(Math.abs(a.x - b.x) >= 1 && Math.abs(a.x - b.x) <= 2);
    }
    if (number === 33 || number === 34) assert.ok(staggered.some(link => link.dishes.some(p => p.x === 0 && p.y === 0) && link.dishes.some(p => p.x >= 1 && p.x <= 2 && p.y >= 2 && p.y <= 3)));
    assert.equal(require('./revise-map2-intro.cjs').canClearBoard(data), true);
    if (number === 31) {
      assert.equal(vertical + horizontal, 0);
      assert.deepEqual(fs.readFileSync(root + '/output/Level31/web-only/LevelConfig_31.asset'), fs.readFileSync(__dirname + '/data/intro-baseline-20261127/LevelConfig_31.asset'));
    }
    if (number >= 32 && number <= 34) { assert.equal(vertical, 1); assert.equal(horizontal, 1); }
    if (number === 35) { assert.equal(vertical, 0); assert.equal(horizontal, 0); }
    if (number === 33 || number === 34) { assert.ok(distant >= 1); assert.ok(distant < data.dishLinks.length); }
    rows.push({ number, vertical, horizontal, distant, adjacent: data.dishLinks.length - distant, dualPots, portions: analysis.totalHave });
  }
  return rows;
}

// EN: Checks that picking a distant exposed pair takes both endpoints and leaves the intervening plate alone.
// VI: Kiểm tra lấy cặp xa đã lộ sẽ lấy cả hai đầu và giữ nguyên đĩa nằm giữa.
function verifyDistantPick() {
  const template = Core.parseAsset(fs.readFileSync(root + '/output/Level33/web-only/LevelConfig_33.asset', 'utf8')).data;
  const data = Core.clone(template);
  data.boardColumns = 3;
  data.boardRows = 2;
  data.ingredientBoard = Array.from({ length: 3 }, () => ({ foods: [Core.emptyCell(), Core.emptyCell()] }));
  for (const [x, type] of [[0, 29], [1, 35], [2, 34]]) data.ingredientBoard[x].foods[0] = { ...Core.emptyCell(), foodType: type, requiredCount: 1 };
  data.dishLinks = [{ dishes: [{ x: 0, y: 0 }, { x: 2, y: 0 }] }];
  const sim = new LevelSimulation(data, codex.catalog);
  assert.equal(sim.pick(sim.dishes.find(dish => dish.x === 0).id), true);
  assert.equal(sim.dishes.length, 1);
  assert.equal(sim.dishes[0].foodType, 35);
  assert.equal(sim.dishes[0].x, 1);
  assert.equal(sim.dishes[0].y, 0);
  assert.equal(sim.dishes[0].requiredCount, 1);
  assert.equal(sim.dishes[0].isHidden, 0);
  assert.equal(sim.moves, 1);
}

module.exports = { distantPair, verifyLayouts, verifyDistantPick };
if (require.main === module) {
  console.log(JSON.stringify(verifyLayouts()));
  verifyDistantPick();
  console.log('PASS: board sizes, balanced revised menus, pairs only, staggered Normal links, simplified Hard35, both double orientations and atomic distant pick.');
}
