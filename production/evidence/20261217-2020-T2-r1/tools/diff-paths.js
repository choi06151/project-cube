const fs=require('fs');const L=f=>JSON.parse(fs.readFileSync(f,'utf8').replace(/^\uFEFF/,''));
function walk(a,b,p,out){ if(typeof a!==typeof b||(a===null)!==(b===null)){out.push(p);return;}
 if(a&&typeof a==='object'){const ks=new Set([...Object.keys(a),...Object.keys(b)]);for(const k of ks)walk(a[k],b[k],p+'.'+k,out);}
 else if(a!==b)out.push(p+' : '+String(a).slice(0,40)+' | '+String(b).slice(0,40));}
const [x,y]=process.argv.slice(2);const o=[];walk(L(x),L(y),'',o);console.log(o.length);console.log(o.slice(0,25).join('\n'));
