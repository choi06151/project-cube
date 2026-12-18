const fs=require('fs'),zlib=require('zlib');
function read(f){const b=fs.readFileSync(f);let p=8,w,h,idat=[];while(p<b.length){const l=b.readUInt32BE(p),t=b.toString('ascii',p+4,p+8);if(t==='IHDR'){w=b.readUInt32BE(p+8);h=b.readUInt32BE(p+12);}if(t==='IDAT')idat.push(b.slice(p+8,p+8+l));p+=12+l;}
const raw=zlib.inflateSync(Buffer.concat(idat)),bpp=4,st=w*bpp,out=Buffer.alloc(h*st);
for(let y=0;y<h;y++){const ft=raw[y*(st+1)];for(let x=0;x<st;x++){const v=raw[y*(st+1)+1+x],a=x>=bpp?out[y*st+x-bpp]:0,u=y?out[(y-1)*st+x]:0,c=(x>=bpp&&y)?out[(y-1)*st+x-bpp]:0;let r;switch(ft){case 0:r=v;break;case 1:r=v+a;break;case 2:r=v+u;break;case 3:r=v+((a+u)>>1);break;default:{const pp=a+u-c,pa=Math.abs(pp-a),pb=Math.abs(pp-u),pc=Math.abs(pp-c);r=v+(pa<=pb&&pa<=pc?a:pb<=pc?u:c);}}out[y*st+x]=r&255;}}return{w,h,d:out};}
const map={'17131f':'0','241e33':'1','352d4b':'2','4d4468':'3','6a6089':'4','8d84ae':'5','f4f0ff':'W','b8a6ff':'V','b4aed0':'m','ddd8ee':'M'};
const {w,h,d}=read(process.argv[2]);
console.log('   '+[...Array(w).keys()].map(x=>x%10).join(''));
for(let y=0;y<h;y++){let s='';for(let x=0;x<w;x++){const i=(y*w+x)*4;if(!d[i+3]){s+='.';continue;}const k=[d[i],d[i+1],d[i+2]].map(v=>v.toString(16).padStart(2,'0')).join('');s+=map[k]||'?';}console.log(String(y).padStart(2)+' '+s);}
