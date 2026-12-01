const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict');
for(const file of ['lib/js-yaml.min.js','core.js','play-engine.js'])vm.runInThisContext(fs.readFileSync('public/studio/'+file,'utf8'));
const catalog=JSON.parse(fs.readFileSync('public/studio/catalog.json','utf8'));Core.setCatalog(catalog);
assert.equal(Core.ingredientsForLevel({m_Name:'LevelConfig_31',levelNumber:1},catalog).length,26);
assert(Core.ingredientsForLevel({m_Name:'LevelConfig_30'},catalog).every(i=>!i.name.startsWith('Map2_')));
for(const i of Core.ingredientsForLevel({levelNumber:31},catalog))for(const state of ['ingredient','prepared'])assert(fs.existsSync('public/studio/images/'+state+'-'+i.id+'.png'));
assert(catalog.gameplay.skipPreparation.includes(53));
for(const number of [31,32]){
 const level=Core.parseAsset(catalog.levels.find(l=>l.name==='LevelConfig_'+number).yaml.value);
 assert.equal(Core.analyze(level.data,catalog).issues.length,0);assert(Core.analyze(level.data,catalog).balance.every(b=>!b.delta));
 const text=Core.exportAsset(level);
 for(const c of Core.customerQueue(level.data))for(const group of c.ingredientOrders){const recipe=Core.matchingRecipe(group.ingredients,catalog);assert(recipe?.dish);assert(text.includes('fileID: '+recipe.dish.fileID));assert(text.includes(recipe.dish.guid));}
 const round=Core.parseAsset(text);assert.deepEqual(Core.customerQueue(round.data).map(c=>Core.orderIngredients(c)),Core.customerQueue(level.data).map(c=>Core.orderIngredients(c)));
 const sim=new LevelSimulation(round.data,catalog);
 for(let n=0;n<30000&&!sim.won;n++){if(sim.state==='Playing'){const candidate=sim.dishes.find(d=>!sim.rejection(d)&&sim.target(d.foodType));if(candidate)sim.pick(candidate.id);}sim.update(.1);}
 assert(sim.won,'Level '+number+' simulation failed: '+sim.state+' '+sim.message);
}
for(const picture of catalog.unity.dishes.filter(d=>d.name.startsWith('Juice_')&&d.name.endsWith('_Iced'))){assert.deepEqual(picture.ingredients.slice(-1),[53]);assert.equal(picture.layers.length,1);}
console.log('PASS: Map2-only choices, 52 icon paths, exact prefab file IDs, level31/32 roundtrip and full simulated wins, iced drink rendering metadata.');
