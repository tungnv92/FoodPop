const fs=require('node:fs'),path=require('node:path');
const unityRoot=path.resolve(process.argv[2]||'../../..');
const web=path.resolve(__dirname,'..'),studio=path.join(web,'public/studio');
const exported=JSON.parse(fs.readFileSync(path.join(__dirname,'data/map2-export.json'),'utf8').replace(/"fileID":\s*(-?\d+)/g,'"fileID":"$1"'));
const catalog=JSON.parse(fs.readFileSync(path.join(studio,'catalog.json'),'utf8'));
for(const sprite of exported.sprites){const destination=path.join(studio,'unity/sprites',sprite.key+'.png');fs.copyFileSync(path.join(unityRoot,sprite.path),destination);}
catalog.ingredients=catalog.ingredients.filter(i=>!i.name.startsWith('Map2_')).concat(exported.icons.map(i=>({id:i.id,name:i.name,path:exported.sprites.find(s=>s.key===i.raw).path}))).sort((a,b)=>a.id-b.id);
catalog.unity.icons=catalog.unity.icons.filter(i=>i.id<28).concat(exported.icons.map(({id,raw,prepared,skipPreparation})=>({id,raw,prepared,skipPreparation})));
const map2Guids=new Set(exported.dishes.map(d=>d.guid));
catalog.unity.dishes=catalog.unity.dishes.filter(d=>!map2Guids.has(d.guid)).concat(exported.dishes);
// EN: Keeps recipe IDs stable across prefab renames and inserts, assigning only new GUIDs a new ID.
// VI: Giữ ID công thức khi đổi tên hoặc thêm prefab, chỉ cấp ID mới cho GUID chưa có.
const existingRecipeIds=new Map(catalog.recipes.filter(r=>r.dish?.guid).map(r=>[r.dish.guid,r.finalFood]));
let nextRecipeId=Math.max(19999,...catalog.recipes.map(r=>r.finalFood))+1;
catalog.recipes=catalog.recipes.filter(r=>!r.ingredients.some(id=>id>=28));
for(const dish of [...exported.dishes].sort((a,b)=>a.name.localeCompare(b.name)))catalog.recipes.push({finalFood:existingRecipeIds.get(dish.guid)??nextRecipeId++,displayName:dish.name,ingredients:dish.ingredients,dish:{fileID:dish.fileID,guid:dish.guid,type:3}});
for(const icon of exported.icons){for(const [state,key]of [['ingredient',icon.raw],['prepared',icon.prepared]])fs.copyFileSync(path.join(studio,'unity/sprites',key+'.png'),path.join(studio,'images',state+'-'+icon.id+'.png'));}
for(const action of exported.actions)catalog.gameplay.actions[action.id]={name:action.name,duration:action.duration};
catalog.gameplay.skipPreparation=[19,21,...exported.icons.filter(i=>i.skipPreparation).map(i=>i.id)];
for(const number of [31,32]){const name='LevelConfig_'+number;const entry={name,yaml:{value:fs.readFileSync(path.join(unityRoot,'Assets/HotPot/Config/Resources/Levels',name+'.asset'),'utf8')}};const index=catalog.levels.findIndex(l=>l.name===name);if(index<0)catalog.levels.push(entry);else catalog.levels[index]=entry;catalog.unity.levelModes[name]=0;}
fs.writeFileSync(path.join(studio,'catalog.json'),JSON.stringify(catalog));
fs.writeFileSync(path.join(studio,'unity/icons.json'),JSON.stringify(catalog.unity.icons));
fs.writeFileSync(path.join(studio,'unity/dishes.json'),JSON.stringify(catalog.unity.dishes));
const manifestPath=path.join(studio,'unity/manifest.json'),manifest=JSON.parse(fs.readFileSync(manifestPath));
for(const sprite of exported.sprites){if(!manifest.sprites.some(s=>s.key===sprite.key))manifest.sprites.push({key:sprite.key,name:sprite.name,url:'unity/sprites/'+sprite.key+'.png',width:sprite.width,height:sprite.height});}
fs.writeFileSync(manifestPath,JSON.stringify(manifest));
console.log('Map2 synced:',exported.icons.length,'ingredients,',exported.sprites.length,'sprites,',exported.dishes.length,'dishes; level31/32 samples.');
