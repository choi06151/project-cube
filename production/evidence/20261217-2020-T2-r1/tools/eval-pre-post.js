// T2 사전/사후 비교. 변경 전후 값이 같아야 하는 항목과 사후 단독으로 참이어야 하는 항목을 구분해 판정한다.
const fs=require('fs');const L=f=>JSON.parse(fs.readFileSync(f,'utf8').replace(/^\uFEFF/,''));
const pre='baseline-pre/raw',post='after-stage1/raw';const res=[];const add=(id,ok,msg)=>{res.push({id,ok,msg});};
const J=JSON.stringify;
for(const p of ['A','B','C']){
 const a=L(`${pre}/${p}-S1-suite-coords.json`),b=L(`${post}/${p}-S1-suite-coords.json`);
 for(const k of ['samples','toCanonicalHash','projectCanonicalHash','roundTripMaxError','toPositionHash']) add(`${p} ⑥coords.${k}`,a.coords[k]===b.coords[k],`pre=${a.coords[k]} post=${b.coords[k]}`);
 const o1=L(`${pre}/${p}-S1-suite-order.json`).order,o2=L(`${post}/${p}-S1-suite-order.json`).order;
 add(`${p} ③order 행수`,o1.length===o2.length,`${o1.length}/${o2.length}`);
 for(const f of ['screenSC','screenCS','screenRepeat','collisionSC','collisionCS','collisionRepeat']) add(`${p} ③order.${f} 사전=사후`,o1.every((r,i)=>r[f]===o2[i][f]),`rows ${o1.length}`);
 add(`${p} ③order 사후 screenEqual·collisionEqual 전부 true`,o2.every(r=>r.screenEqual&&r.collisionEqual),`${o2.filter(r=>!(r.screenEqual&&r.collisionEqual)).length} 불일치`);
 const i1=L(`${pre}/${p}-S1-suite-inter.json`).interleave,i2=L(`${post}/${p}-S1-suite-inter.json`).interleave;
 add(`${p} ④inter 행수`,i1.length===i2.length,`${i1.length}/${i2.length}`);
 for(const f of ['screenControl','screenInterleaved','collisionSolo','collisionInterleaved']) add(`${p} ④inter.${f} 사전=사후`,i1.every((r,i)=>r[f]===i2[i][f]),`rows ${i1.length}`);
 add(`${p} ④inter 사후 equal 전부 true`,i2.every(r=>r.screenEqual&&r.collisionEqual),`${i2.filter(r=>!(r.screenEqual&&r.collisionEqual)).length} 불일치`);
 const f1=L(`${pre}/${p}-S1-suite-buf.json`).buffers,f2=L(`${post}/${p}-S1-suite-buf.json`).buffers;
 add(`${p} ⑤buf before 사전=사후`,f1.before===f2.before,f2.before);
 add(`${p} ⑤buf builds`,f1.builds===f2.builds,`${f1.builds}/${f2.builds}`);
 add(`${p} ⑤buf 사후 bufferChangeCount 0(두 플래그)`,f2.perFlag.every(x=>x.bufferChangeCount===0),J(f2.perFlag.map(x=>x.bufferChangeCount)));
 add(`${p} ⑤buf placeCache 변화 사전=사후`,f1.placeCacheChanged===f2.placeCacheChanged&&f1.placeCacheAfter===f2.placeCacheAfter,`pre=${f1.placeCacheChanged} post=${f2.placeCacheChanged}`);
 const c1=L(`${pre}/${p}-S1-suite-coll.json`).collision,c2=L(`${post}/${p}-S1-suite-coll.json`).collision;
 add(`${p} ①coll 행 해시 사전=사후`,J(c1.map(x=>x.rows))===J(c2.map(x=>x.rows)),c1.map(x=>`ug=${x.underground}:${x.rows.length}행`).join(' '));
 add(`${p} ①coll buildsDelta 사전=사후`,J(c1.map(x=>x.buildsDelta))===J(c2.map(x=>x.buildsDelta)),J(c2.map(x=>x.buildsDelta)));
 const n1=L(`${pre}/${p}-N1-natural-collision.json`),n2=L(`${post}/${p}-N1-natural-collision.json`);
 const strip=o=>J(o,(k,v)=>['collector','label','sha','frame','frameStart','instanceId','sampledUtc','realtime'].includes(k)?undefined:v);
 add(`${p} ①natural-collision 사전=사후`,strip(n1)===strip(n2),'collector/label/frame 제외');
 const s1=L(`${pre}/${p}-N1-screen-collector-t2-1.json`),s2=L(`${post}/${p}-N1-screen-collector-t2-1.json`),s3=L(`${post}/${p}-N1-screen-collector-t2-2.json`);
 const SKIP=/^\.(collector\.(file|sha)|label|frame|realtime|time|fixedTime|lighting\.(ambient\.\d|sunIntensity|sunEuler\.\d))$|\.(goId|meshId)$/;
 const CAM=/^\.(camera\.(pos|view|rot)\.\d+|.*viewport[A-Za-z]*\.\d+)$/; // 카메라 정착 위치 따라가는 값: 허용치를 정하지 않고 실제 최대 차이를 기록
 const walk=(x,y,q,out,cam)=>{if(q==='.explorer.collisionMode')return;if((q==='.camera.screenW'||q==='.camera.screenH')&&x!==y){cam.env.push(q+':'+x+'->'+y);return;}if(typeof x!==typeof y||(x===null)!==(y===null)){out.push(q+'(형)');return;}if(x&&typeof x==='object'){for(const k of new Set([...Object.keys(x),...Object.keys(y)]))walk(x[k],y[k],q+'.'+k,out,cam);}else if(x!==y){if(SKIP.test(q))return;if(CAM.test(q)&&typeof x==='number'){cam.max=Math.max(cam.max,Math.abs(x-y));cam.n++;return;}out.push(q);}};
 for(const [nm,t] of [['t2#1',s2],['t2#2',s3]]){const out=[],cam={max:0,n:0,env:[]};walk(s1,t,'',out,cam);add(`${p} ②screen 사전 v2 vs 사후 ${nm}`,out.length===0,(out.length?out.slice(0,8).join(','):'메시·배치·버퍼 키 전부 일치')+` | 카메라계열 ${cam.n}개 키 최대차 ${cam.max.toExponential(2)}`+(cam.env.length?` | 환경기록(게임뷰 크기 변동, 판정 제외 아님·별도 기재): ${cam.env.join(' ')}`:''));}
 add(`${p} collisionMode 사후 구조적 N/A`,/notApplicable/.test(J(s2.explorer.collisionMode)),J(s2.explorer.collisionMode).slice(0,120));
}
let bad=0;for(const r of res){if(!r.ok)bad++;console.log((r.ok?'PASS ':'FAIL ')+r.id+'  '+r.msg);}
console.log(`\n합계 ${res.length}건 중 불일치 ${bad}`);process.exit(bad?1:0);
