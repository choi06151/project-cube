const fs=require('fs');const L=f=>JSON.parse(fs.readFileSync(f,'utf8').replace(/^\uFEFF/,''));
const SKIP=new Set(['.collector.file','.collector.sha','.label','.frame','.realtime','.lighting.ambient.1','.lighting.ambient.2','.lighting.sunIntensity']);
function walk(a,b,p,out){ if(typeof a!==typeof b||(a===null)!==(b===null)){out.push(p);return;}
 if(a&&typeof a==='object'){const ks=new Set([...Object.keys(a),...Object.keys(b)]);for(const k of ks)walk(a[k],b[k],p+'.'+k,out);}
 else if(a!==b&&!SKIP.has(p))out.push(p);}
const d=process.argv[2];
for(const p of ['A','B','C']){const base=L(`${d}/${p}-N1-screen-collector-1.json`);
 for(const n of ['screen-collector-2','screen-collector-t2-1','screen-collector-t2-2']){const o=[];walk(base,L(`${d}/${p}-N1-${n}.json`),'',o);console.log(p,'v1#1 vs',n,o.length?o.join(','):'EQUAL(허용 차이 제외)');}}
