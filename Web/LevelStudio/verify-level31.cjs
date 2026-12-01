const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
for(const file of ['lib/js-yaml.min.js','core.js','play-engine.js'])vm.runInThisContext(fs.readFileSync('public/studio/'+file,'utf8'));
const catalog=JSON.parse(fs.readFileSync('public/studio/catalog.json','utf8'));Core.setCatalog(catalog);
const level=Core.parseAsset(catalog.levels.find(l=>l.name==='LevelConfig_31').yaml.value),data=level.data;
assert.equal(data.difficultyMode,0);assert.equal(data.boardColumns,3);assert.equal(data.boardRows,8);
const customers=Core.customerQueue(data);assert.equal(customers.length,10);
assert.deepEqual(customers.map(c=>c.ingredientOrders.length),[2,1,1,2,2,2,2,1,2,1]);
assert.deepEqual(customers.map(c=>c.ingredientOrders[0].ingredients.length-1),[2,2,2,3,2,3,2,4,3,3]);
assert(customers.every(c=>c.customerType===0));
assert.deepEqual([...new Set(customers.map(c=>c.ingredientOrders[0].ingredients[0]))].sort((a,b)=>a-b),[29,31,32]);
const report=Core.analyze(data,catalog);assert.equal(report.totalNeed,44);assert.equal(report.totalHave,44);assert.equal(report.dishes,16);assert(report.balance.every(r=>r.delta===0));
const cells=data.ingredientBoard.flatMap(c=>c.foods);assert.equal(cells.length,24);assert(cells.every(c=>!c.isHidden&&!c.isFrozen&&!c.dishShape));assert.equal(data.dishLinks.length,0);
const outcomes=[];
for(let seed=0;seed<30;seed++){
 const sim=new LevelSimulation(data,catalog);let random=seed+1,peak=0;
 for(let n=0;n<12000&&!sim.won&&!sim.failed;n++){
  const choices=sim.dishes.filter(d=>!sim.rejection(d)&&sim.target(d.foodType)&&sim.needed().includes(d.foodType));
  if(choices.length){random=(Math.imul(random,1664525)+1013904223)>>>0;sim.pick(choices[seed===0?0:random%choices.length].id);}
  peak=Math.max(peak,sim.slots.filter(s=>s.item).length);sim.update(.1);
 }
 assert(sim.won,'Level31 demand-aware policy failed at seed '+seed);outcomes.push({seed,time:sim.time,peak});
}
console.log('PASS Level31: Normal, 10 approved customer groups, 3 broths, 44 portions in 3x8 cells; 30/30 demand-aware simulated wins. Human difficulty and Unity Play Mode not measured.');
