// ToPosition 호출 메서드를 충돌 진입점에서의 정적 도달 가능성으로 분류(과대 근사). 읽기 전용 도구.
const fs=require('fs'),path=require('path');
const dir='Assets/02.Scripts/WorldSelect';
const files=fs.readdirSync(dir).filter(f=>/^DetailWorld.*\.cs$/.test(f));
const methods={}; // name -> {file, body}
const declRe=/^        (?:public |private |internal |protected )?(?:static )?(?:[\w<>\[\],\.\?]+ )+(\w+)\(([^;{]*)$/;
for(const f of files){ const lines=fs.readFileSync(path.join(dir,f),'utf8').split(/\r?\n/);
  let cur=null; for(let i=0;i<lines.length;i++){ const L=lines[i]; const m=declRe.exec(L);
    if(m && !/^\s+(return|new|else|if|for|while|foreach|using|var)\b/.test(L) && /\)\s*$|,\s*$|\(\s*$/.test(L)){ cur={name:m[1],file:f,start:i+1,body:[]}; (methods[m[1]]=methods[m[1]]||[]).push(cur); }
    if(cur) cur.body.push(L); } }
const names=Object.keys(methods);
function calls(body){ const s=new Set(); const t=body.join('\n'); for(const n of names){ if(new RegExp(String.raw`(?<![\w.])`+n+String.raw`\(`).test(t)) s.add(n);} return s; }
const roots=['AddColumn','AddLargeObjectCollision','AddTrunkCollision','AddSetPieceCollision','TreeIn'];
const seen=new Set(roots), q=[...roots];
while(q.length){ const n=q.shift(); for(const m of methods[n]||[]){ for(const c of calls(m.body)){ if(!seen.has(c)){seen.add(c);q.push(c);} } } }
const out=[];
for(const n of names){ for(const m of methods[n]){ const t=m.body.join('\n'); const tp=(t.match(/(?<![\w.])ToPosition\(/g)||[]).length; if(!tp||n==='ToPosition') continue;
  const guard=/_collisionMode/.test(t); out.push({method:n,file:m.file,line:m.start,toPositionCalls:tp,reachableFromCollisionRoots:seen.has(n),readsCollisionMode:guard}); } }
out.sort((a,b)=>a.file.localeCompare(b.file)||a.line-b.line);
console.log(JSON.stringify(out,null,0).replace(/\},\{/g,'},\n{'));
console.log('total ToPosition calls inside DetailWorld*:',out.reduce((s,o)=>s+o.toPositionCalls,0));
