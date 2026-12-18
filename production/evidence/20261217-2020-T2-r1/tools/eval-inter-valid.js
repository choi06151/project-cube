// R1-1 정정: 끼어들기(④)를 단계별 "유효 표본"으로 센다. 유효 = 전후 양쪽 모두 화면 작업이 끝나기 전에 끼어든 행(stateAtInterject 에 alreadyDone 없음).
// 단계별 유효 건수가 0이면 그 단계는 "미검증"으로 출력하고 종료 코드 2(통과 아님)로 끝낸다.
const fs=require('fs');const L=f=>JSON.parse(fs.readFileSync(f,'utf8').replace(/^﻿/,''));
const pre=process.argv[2]||'baseline-pre/raw',post=process.argv[3]||'after-stage2/raw',sess=process.argv[4]||'S1';
const stages=['voxels','corners','mid','late'];const tot={};stages.forEach(s=>tot[s]={valid:0,same:0,afterDone:0});
let bad=0;
for(const p of ['A','B','C']){
 const a=L(`${pre}/${p}-${sess}-suite-inter.json`).interleave,b=L(`${post}/${p}-${sess}-suite-inter.json`).interleave;
 const key=r=>[r.screenKey,r.collisionKey,r.collisionFull,r.stage].join('|');const mb=new Map(b.map(r=>[key(r),r]));
 const line=[];
 for(const s of stages){let valid=0,same=0,done=0;
  for(const r of a){if(r.stage!==s)continue;const q=mb.get(key(r));if(!q){bad++;continue;}
   if(/alreadyDone/.test(r.stateAtInterject)||/alreadyDone/.test(q.stateAtInterject)){done++;continue;}
   valid++;if(['screenControl','screenInterleaved','collisionSolo','collisionInterleaved'].every(f=>r[f]===q[f])&&q.screenEqual&&q.collisionEqual)same++;}
  tot[s].valid+=valid;tot[s].same+=same;tot[s].afterDone+=done;line.push(`${s}: 유효 ${valid} 일치 ${same} 완료후 ${done}`);}
 console.log(p+'  '+line.join(' | '));}
let unver=[];for(const s of stages){const t=tot[s];const st=t.valid===0?'미검증(유효 0)':(t.valid===t.same?'일치':'불일치');if(t.valid===0)unver.push(s);if(t.valid&&t.valid!==t.same)bad++;console.log(`합계 ${s}: 유효 ${t.valid}쌍, 일치 ${t.same}, 완료 후 호출(제외) ${t.afterDone} => ${st}`);}
console.log(unver.length?`미검증 단계: ${unver.join(',')}`:'모든 단계 유효 표본 있음');
process.exit(bad?1:(unver.length?2:0));
