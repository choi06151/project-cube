// 팔레트·크기 검사: node check.js <폴더>. 외부 의존 없이 PNG(8bit RGBA)를 직접 해석한다.
const fs=require('fs'),zlib=require('zlib'),path=require('path');
const dir=process.argv[2];
const allowed=new Set(JSON.parse(fs.readFileSync(path.join(dir,'palette.json'))).all.map(s=>s.toLowerCase()));
function read(f){const b=fs.readFileSync(f);let p=8,w,h,idat=[];while(p<b.length){const l=b.readUInt32BE(p),t=b.toString('ascii',p+4,p+8);if(t==='IHDR'){w=b.readUInt32BE(p+8);h=b.readUInt32BE(p+12);}if(t==='IDAT')idat.push(b.slice(p+8,p+8+l));p+=12+l;}
const raw=zlib.inflateSync(Buffer.concat(idat)),bpp=4,st=w*bpp,out=Buffer.alloc(h*st);
for(let y=0;y<h;y++){const ft=raw[y*(st+1)];for(let x=0;x<st;x++){const v=raw[y*(st+1)+1+x],a=x>=bpp?out[y*st+x-bpp]:0,u=y?out[(y-1)*st+x]:0,c=(x>=bpp&&y)?out[(y-1)*st+x-bpp]:0;let r;switch(ft){case 0:r=v;break;case 1:r=v+a;break;case 2:r=v+u;break;case 3:r=v+((a+u)>>1);break;default:{const pp=a+u-c,pa=Math.abs(pp-a),pb=Math.abs(pp-u),pc=Math.abs(pp-c);r=v+(pa<=pb&&pa<=pc?a:pb<=pc?u:c);}}out[y*st+x]=r&255;}}return{w,h,d:out};}
for(const n of ['body','sword','core','shadow']){const {w,h,d}=read(path.join(dir,n+'.png'));const cols=new Map();let semi=0,minY=h,maxY=-1,minX=w,maxX=-1;
for(let y=0;y<h;y++)for(let x=0;x<w;x++){const i=(y*w+x)*4,a=d[i+3];if(!a)continue;if(a<255)semi++;const k=[d[i],d[i+1],d[i+2]].map(v=>v.toString(16).padStart(2,'0')).join('');cols.set(k,(cols.get(k)||0)+1);minY=Math.min(minY,y);maxY=Math.max(maxY,y);minX=Math.min(minX,x);maxX=Math.max(maxX,x);}
const bad=[...cols.keys()].filter(k=>!allowed.has(k));
console.log(`${n}: ${w}x${h} 가시색 ${cols.size} 반투명 ${semi} 높이 ${maxY-minY+1}(y${minY}-${maxY}) 너비 ${maxX-minX+1}(x${minX}-${maxX}) 팔레트밖 ${bad.length?bad.join(','):'없음'}`);}
