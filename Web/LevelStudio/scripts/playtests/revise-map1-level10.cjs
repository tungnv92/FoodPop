const fs=require('node:fs'),crypto=require('node:crypto');
const A=require('./human-bot.cjs'),B=require('./claude-independent-bot.cjs');
const root='E:/FoodPop',out=root+'/output/Level10/web-only';
// EN: Creates repeatable layout choices without changing player policies.
// VI: Tạo lựa chọn bố cục tái hiện được, không đổi chính sách người chơi.
function randomFor(seed){let state=seed>>>0;return()=>((state=(Math.imul(state,1664525)+1013904223)>>>0)/4294967296);}
// EN: Spreads84 portions into50 plates of at most two; optionally reveals the selected middle Salmon plate for the final layout.
// VI: Dàn84phần thành50đĩa tối đa hai phần; tùy chọn mở ô cá hồi giữa màn đã chọn cho bố cục cuối.
function candidate(attempt, revealMiddleSalmon=false){
  const level=Core.parseAsset(fs.readFileSync(out+'/baseline-web.asset','utf8'));
  const d=level.data,rng=randomFor(200003+attempt*7919),plates=[];
  for(let y=0;y<d.boardRows;y++)for(let x=0;x<d.boardColumns;x++){
    const c=Core.cell(d,x,y);if(!c.foodType)continue;
    let count=c.requiredCount;
    while(count){const portion=Math.min(count,2);plates.push({...c,requiredCount:portion,isHidden:0});count-=portion;}
  }
  while(plates.length>50){
    const pairs=[];
    for(let i=0;i<plates.length;i++)if(plates[i].requiredCount===1)
      for(let j=i+1;j<plates.length;j++)if(plates[j].requiredCount===1&&plates[i].foodType===plates[j].foodType)pairs.push([i,j]);
    pairs.sort((a,b)=>(a[1]-a[0])-(b[1]-b[0]));
    if(!pairs.length)throw Error('Cannot fit portions');
    const[i,j]=pairs[Math.floor(rng()*Math.min(8,pairs.length))];
    plates[i].requiredCount=2;plates.splice(j,1);
  }
  d.boardRows=10;d.boardColumns=5;d.levelNumber=10;d.difficultyMode=1;
  d.ingredientBoard=Array.from({length:5},(_,x)=>({foods:Array.from({length:10},(_,y)=>plates[y*5+x])}));
  const hidden=Array.from({length:40},(_,i)=>i+10);
  for(let i=hidden.length-1;i>0;i--){const j=Math.floor(rng()*(i+1));[hidden[i],hidden[j]]=[hidden[j],hidden[i]];}
  for(const index of hidden.slice(0,6))Core.cell(d,index%5,Math.floor(index/5)).isHidden=1;
  if(revealMiddleSalmon)Core.cell(d,4,5).isHidden=0;
  return level;
}
// EN: Records both fixed-policy scores and saves only a balanced Hard layout meeting29–40% for each bot.
// VI: Ghi điểm hai bot giữ nguyên chính sách và chỉ lưu boardHard cân bằng đạt29–40% ở từng bot.
function search(maximum){for(let attempt=0;attempt<maximum;attempt++){const level=candidate(attempt),d=level.data,analysis=Core.analyze(d,A.catalog);if(analysis.issues.length||analysis.balance.some(r=>r.delta))throw Error('Unbalanced level');const p=A.evaluate(d,20,710000),q=B.evaluate(d,20,810000);if(p.wins<3||p.wins>13||q.wins<3||q.wins>13)continue;const a=A.evaluate(d,100,210000),b=B.evaluate(d,100,310000),row={attempt,codex:a.wins,claude:b.wins};fs.appendFileSync(out+'/calibration.jsonl',JSON.stringify(row)+'\n');console.log(JSON.stringify(row));if(a.wins<29||a.wins>40||b.wins<29||b.wins>40)continue;const text=Core.exportAsset(level,A.catalog),hash=crypto.createHash('sha256').update(text).digest('hex');fs.writeFileSync(out+'/LevelConfig_10.asset',text);fs.writeFileSync(out+'/selection.json',JSON.stringify({...row,hash,parts:analysis.totalHave,status:'local-awaiting-web-save'},null,2));for(const[agent,result]of[['codex',a],['claude',b]])fs.writeFileSync(out+'/'+agent+'-bot.json',JSON.stringify({...result,inputHash:hash},null,2));return; }throw Error('No target layout selected');}
module.exports={candidate};if(require.main===module)search(+(process.argv[2]||100));
