// R1 ⑤ 보강: 화면 버퍼 4개가 채워진 청크에서 충돌 빌드 전후 버퍼 보존. 인자: pre raw 폴더, post raw 폴더, 세션 이름
const fs=require('fs');const L=f=>JSON.parse(fs.readFileSync(f,'utf8').replace(/^﻿/,''));
const pre=process.argv[2],post=process.argv[3],sess=process.argv[4]||'F1';let bad=0;const cover={billboard:0,fadeTree:0,fadeTreeGroup:0,torch:0};
const say=(ok,m)=>{if(!ok)bad++;console.log((ok?'PASS ':'FAIL ')+m);};
for(const p of ['A','B','C']){
 const a=L(`${pre}/${p}-${sess}-suite-buf2.json`).buffersFilled,b=L(`${post}/${p}-${sess}-suite-buf2.json`).buffersFilled;
 say(a.keysScanned===b.keysScanned&&JSON.stringify(a.nonEmptyHistogram)===JSON.stringify(b.nonEmptyHistogram),`${p} 훑은 청크 ${b.keysScanned}, 비어 있지 않은 버퍼 수 분포(0..4개) pre=${a.nonEmptyHistogram} post=${b.nonEmptyHistogram}`);
 say(a.chosen.length===b.chosen.length&&a.chosen.every((c,i)=>c.key===b.chosen[i].key&&JSON.stringify(c.counts)===JSON.stringify(b.chosen[i].counts)),`${p} 고른 청크·개수 사전=사후 (${b.chosen.length}개)`);
 say(a.chosen.every((c,i)=>c.bufferHashAtEnd===b.chosen[i].bufferHashAtEnd),`${p} 충돌 빌드 후 버퍼 내용 해시 사전=사후`);
 b.chosen.forEach((c,i)=>{const ch=c.perFlag.reduce((s,f)=>s+f.bufferChangeCount,0);const chPre=a.chosen[i].perFlag.reduce((s,f)=>s+f.bufferChangeCount,0);
  say(ch===0&&chPre===0,`${p} ${c.key} 버퍼 ${JSON.stringify(c.counts)} 빌드 ${c.builds}회 변화 사후=${ch} 사전=${chPre} 장소캐시변화 사후=${c.placeCacheChanged}`);
  for(const k of Object.keys(cover))if(c.counts[k]>0)cover[k]++;});
}
console.log('채워진 상태로 검증된 버퍼별 (지점·청크) 건수(사후):',JSON.stringify(cover));
for(const k of Object.keys(cover))say(cover[k]>0,`${k} 버퍼가 비어 있지 않은 청크에서 검증됨(${cover[k]}건)`);
console.log(`\n불일치 ${bad}`);process.exit(bad?1:0);
