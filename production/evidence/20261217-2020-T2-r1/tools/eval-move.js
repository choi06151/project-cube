// R1 ⑥ 보강: 같은 시나리오의 변경 전/후 프레임별 기록을 비교한다. 허용 오차를 정하지 않고 열별 최대 차이만 기록한다.
// 인자: pre raw 폴더, post raw 폴더, 파일 이름 접미(예: M1)  종료 코드: 0 = 모든 열 완전 일치, 3 = 차이 있음(수치를 읽고 판단), 1 = 비교 불가
const fs=require('fs');const L=f=>JSON.parse(fs.readFileSync(f,'utf8').replace(/^﻿/,''));
const [pre,post,sess]=[process.argv[2],process.argv[3],process.argv[4]||'M1'];
const cols='i,frame,u,v,feet,shownFeet,mx,my,mz,grounded,groundDist,px,py,pz,cx,cy,cz,face,hasCollision'.split(',');
const names=fs.readdirSync(pre).filter(f=>new RegExp(`-${sess}-(walk|edge)-.*\.json$`).test(f)).sort();
let incomparable=0,differ=0,exact=0;const report=[];
for(const n of names){
 if(!fs.existsSync(`${post}/${n}`)){console.log('비교 불가(사후 없음): '+n);incomparable++;continue;}
 const a=L(`${pre}/${n}`),b=L(`${post}/${n}`);
 if(a.rows.length!==b.rows.length){console.log(`DIFF ${n} 행 수 pre=${a.rows.length} post=${b.rows.length}`);differ++;}
 const m=Math.min(a.rows.length,b.rows.length);const mx={},first={};
 for(let r=0;r<m;r++)for(let c=0;c<cols.length;c++){if(cols[c]==='frame')continue;const x=a.rows[r][c],y=b.rows[r][c];
  const d=typeof x==='number'?Math.abs(x-y):(x===y?0:1);if(d>(mx[cols[c]]||0)){mx[cols[c]]=d;}if(d>0&&first[cols[c]]===undefined)first[cols[c]]=r;}
 const nz=Object.keys(mx);
 const faceA=JSON.stringify(a.events.map(e=>e.replace(/frame=\d+/,''))),faceB=JSON.stringify(b.events.map(e=>e.replace(/frame=\d+/,'')));
 const same=nz.length===0&&a.rows.length===b.rows.length&&faceA===faceB&&a.faceChangedAtIndex===b.faceChangedAtIndex;
 if(same)exact++;else differ++;
 const stat=a.rows.reduce((s,r)=>({g:s.g+(r[9]?1:0),nc:s.nc+(r[18]?0:1)}),{g:0,nc:0});
 console.log(`${same?'SAME':'DIFF'} ${n}  rows=${m} 접지프레임 ${stat.g}/${a.rows.length} 충돌없음프레임 ${stat.nc} 걸음 ${a.walkedBlocks}/${b.walkedBlocks} 최대모터단차 ${(+a.maxMotorStep).toFixed(3)}/${(+b.maxMotorStep).toFixed(3)} 면전환 i=${a.faceChangedAtIndex}/${b.faceChangedAtIndex}${same?'':'  최대차 '+nz.map(k=>k+'='+(+mx[k]).toExponential(2)+'@'+first[k]).join(' ')}${faceA!==faceB?'  이벤트 pre='+faceA+' post='+faceB:''}`);
}
console.log(`\n시나리오 ${names.length}: 완전 일치 ${exact}, 차이 ${differ}, 비교 불가 ${incomparable}`);
process.exit(incomparable?1:(differ?3:0));
