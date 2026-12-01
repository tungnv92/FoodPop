const fs=require('node:fs'),crypto=require('node:crypto');
const A=require('./human-bot.cjs'),B=require('./claude-independent-bot.cjs');
const root='E:/FoodPop',out=root+'/output/Map1Audit11-30';fs.mkdirSync(out,{recursive:true});
const OriginalSimulation=globalThis.LevelSimulation;
class UnityTimeoutAuditSimulation extends OriginalSimulation {
  // EN: Matches current Unity's Boss timeout loss rule without changing either bot policy or the hosted catalog.
  // VI: Khớp luật thua khi Boss hết giờ của Unity hiện tại, không đổi chính sách bot hoặc catalog đã xuất bản.
  constructor(data,catalog,settings){super(data,catalog,settings);this.unity={...this.unity,failOnTimeout:true};}
}
globalThis.LevelSimulation=UnityTimeoutAuditSimulation;

// EN: Hashes exact input and model bytes for reproducible audit provenance.
// VI: Băm đúng byte đầu vào và mô hình để truy xuất nguồn kiểm tra.
function hash(bytes){return crypto.createHash('sha256').update(bytes).digest('hex');}
// EN: Audits frozen Unity level files without changing their content or either player policy.
// VI: Kiểm tra filelevelUnity đã cố định, không sửa nội dung hay chính sách hai bot.
function audit(){const inputs=Array.from({length:20},(_,i)=>{const number=i+11,path=root+'/Assets/HotPot/Config/Resources/Levels/LevelConfig_'+number+'.asset',bytes=fs.readFileSync(path);return{number,path,hash:hash(bytes),data:Core.parseAsset(bytes.toString()).data};});const manifest={startedUtc:new Date().toISOString(),source:'Unity project assets;web simulator,not UnityPlayMode winrate.',runsPerBot:100,effectiveRuntimeOverride:{failOnTimeout:true,reason:'Current Unity LevelController.LateUpdate handles CustomerManager.ServeTimeExpired for Boss and Shipper;hosted catalog snapshotfalse is stale for Boss.'},models:{codex:{name:A.MODEL_VERSION,hash:hash(fs.readFileSync(__dirname+'/human-bot.cjs'))},claude:{hash:hash(fs.readFileSync(__dirname+'/claude-independent-bot.cjs'))}},engineHash:hash(fs.readFileSync(root+'/Web/LevelStudio/public/studio/play-engine.js')),catalogHash:hash(fs.readFileSync(root+'/Web/LevelStudio/public/studio/catalog.json')),inputs:inputs.map(({number,path,hash})=>({number,path,hash})),completed:[]};fs.writeFileSync(out+'/manifest.json',JSON.stringify(manifest,null,2));for(const input of inputs){const analysis=Core.analyze(input.data,A.catalog),results={};for(const[agent,bot,seed]of[['codex',A,210000],['claude',B,310000]]){const r=bot.evaluate(input.data,100,seed);results[agent]=r;fs.writeFileSync(out+'/Level'+input.number+'-'+agent+'.json',JSON.stringify({...r,inputHash:input.hash},null,2));}const row={number:input.number,hard:input.data.difficultyMode===1,rows:input.data.boardRows,cols:input.data.boardColumns,customers:analysis.customers,dishes:analysis.dishes,parts:analysis.totalHave,issues:analysis.issues,balanced:analysis.balance.every(r=>r.delta===0),codex:results.codex.wins,claude:results.claude.wins};manifest.completed.push(row);fs.writeFileSync(out+'/manifest.json',JSON.stringify(manifest,null,2));console.log(JSON.stringify(row));}manifest.completedUtc=new Date().toISOString();manifest.inputsUnchanged=inputs.every(x=>hash(fs.readFileSync(x.path))===x.hash);fs.writeFileSync(out+'/manifest.json',JSON.stringify(manifest,null,2));if(!manifest.inputsUnchanged)throw Error('Some inputs changed during audit');}
if(require.main===module)audit();
