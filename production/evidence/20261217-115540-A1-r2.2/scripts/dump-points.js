// 읽기 전용: T0 r2 raw의 표본에서 (열 u,v → surfaceH, sunk) 점을 모아 면 복원 시험(face-find)의 입력으로 쓴다.
const fs=require('fs'),path=require('path');
const root=process.argv[2], out=process.argv[3];
const pts=new Map();
for(const f of fs.readdirSync(path.join(root,'raw')).filter(n=>/^r2b-.*-before\.json$/.test(n))){
  const j=JSON.parse(fs.readFileSync(path.join(root,'raw',f),'utf8').replace(/^\uFEFF/,''));
  for(const s of j.samples){ if(s.noFloor||!s.logic) continue;
    const k=s.logic.column.join(','); pts.set(k,{u:s.logic.column[0],v:s.logic.column[1],surfaceH:s.logic.surfaceH,sunk:s.logic.sunk}); }
}
fs.writeFileSync(out,JSON.stringify([...pts.values()]));
console.log('points',pts.size);
