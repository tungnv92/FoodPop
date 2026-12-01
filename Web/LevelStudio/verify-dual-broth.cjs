const fs = require('node:fs');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const path = require('node:path');
const studio = path.join(__dirname, 'public/studio');
const yaml = {};
vm.runInNewContext(fs.readFileSync(path.join(studio, 'lib/js-yaml.min.js'), 'utf8'), yaml);
globalThis.jsyaml = yaml.jsyaml;
for (const file of ['core.js', 'play-engine.js']) vm.runInThisContext(fs.readFileSync(path.join(studio, file), 'utf8'));
const catalog = JSON.parse(fs.readFileSync(path.join(studio, 'catalog.json')));
Core.setCatalog(catalog);

// EN: Builds a minimal divided-pot fixture using real ingredient metadata and one customer.
// VI: Tạo fixture nồi chia ngăn nhỏ nhất với metadata nguyên liệu thật và một khách.
function fixture() {
  const data = Core.parseAsset(fs.readFileSync(path.join(__dirname, 'scripts/playtests/data/intro-baseline-20261127/LevelConfig_31.asset'), 'utf8')).data;
  data.boardRows = 2;
  data.boardColumns = 3;
  data.ingredientBoard = Array.from({ length: 3 }, () => ({ foods: [Core.emptyCell(), Core.emptyCell()] }));
  for (const [x, y, type] of [[0, 0, 29], [1, 0, 30], [2, 0, 34], [0, 1, 42]]) {
    data.ingredientBoard[x].foods[y] = { ...Core.emptyCell(), foodType: type, requiredCount: 1 };
  }
  data.dishLinks = [];
  const customer = { customerType: 0, timeServe: 30 };
  Core.setOrderGroups(customer, [[29, 30, 34, 42]], catalog);
  data.customerQueue = [customer];
  data.useUnifiedCustomerQueue = true;
  return data;
}

// EN: Lands one reserved fixture portion through the real customer update, retaining one incoming per dish.
// VI: Cho một phần đã giữ chỗ đáp bằng cập nhật khách thật, giữ giới hạn một chuyến bay mỗi món.
function land(sim, type) {
  const target = sim.target(type);
  assert.ok(target, 'Expected accepting order for ' + type);
  const flight = sim.reserve(type, target, null);
  assert.equal(sim.target(type), null);
  flight.end = sim.time;
  sim.updateCustomers();
}

// EN: Checks both broth arrival orders, topping gating, exactly one pot, recipe validation and booster completion.
// VI: Kiểm tra hai thứ tự nhận nước lẩu, chặn topping, đúng một nồi, kiểm tra công thức và hoàn thành bằng booster.
function verify() {
  assert.deepEqual(Core.orderBases([29, 30, 34]), [29, 30]);
  assert.deepEqual(Core.orderBases([1, 4]), [1]);
  for (const first of [29, 30]) {
    const sim = new LevelSimulation(fixture(), catalog);
    const dish = sim.customers[0].dishes[0];
    assert.equal(sim.customers[0].dishes.length, 1);
    assert.ok(sim.target(29));
    assert.ok(sim.target(30));
    assert.equal(sim.target(34), null);
    land(sim, first);
    assert.equal(dish.baseReady, false);
    assert.equal(sim.target(34), null);
    land(sim, first === 29 ? 30 : 29);
    assert.equal(dish.baseReady, true);
    assert.ok(sim.target(34));
    land(sim, 34);
    land(sim, 42);
    sim.time += 20;
    sim.updateCustomers();
    assert.equal(dish.done, true);
  }
  const data = fixture();
  Core.setOrderGroups(data.customerQueue[0], [[29, 30, 31, 34]], catalog);
  assert.ok(Core.analyze(data, catalog).issues.some(issue => issue.includes('hai loại')));
  Core.setOrderGroups(data.customerQueue[0], [[29, 29, 34]], catalog);
  assert.ok(Core.analyze(data, catalog).issues.some(issue => issue.includes('hai loại')));
  const sim = new LevelSimulation(fixture(), catalog);
  assert.equal(sim.autoComplete(), true);
  sim.time = sim.boost.ends;
  sim.updateBooster();
  assert.equal(sim.customers[0].dishes[0].baseReady, true);
  console.log('PASS: two broth bases in either order; all bases before toppings; one pot; validation; AutoComplete.');
}

verify();
