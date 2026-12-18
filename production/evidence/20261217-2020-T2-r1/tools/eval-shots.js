// 캡처 비교: PNG 를 직접 풀어(zlib) 화소 차이를 센다. 허용 오차를 정하지 않는다: 같은 화소 비율·평균 절대 차·최대 차를 기록만 한다.
// 인자: 폴더 A, 폴더 B  (같은 상대 경로의 PNG 끼리)
const fs=require('fs'),zlib=require('zlib'),path=require('path');
function png(f){const b=fs.readFileSync(f);let p=8,w,h,ct,bd;const idat=[];while(p<b.length){const len=b.readUInt32BE(p),t=b.toString('ascii',p+4,p+8);if(t==='IHDR'){w=b.readUInt32BE(p+8);h=b.readUInt32BE(p+12);bd=b[p+16];ct=b[p+17];}if(t==='IDAT')idat.push(b.slice(p+8,p+8+len));p+=12+len;}
 const bpp=ct===6?4:ct===2?3:0;if(!bpp||bd!==8)throw new Error('지원하지 않는 PNG '+f+' ct='+ct+' bd='+bd);const raw=zlib.inflateSync(Buffer.concat(idat));const stride=w*bpp;const out=Buffer.alloc(h*stride);
 for(let y=0;y<h;y++){const ft=raw[y*(stride+1)];for(let x=0;x<stride;x++){const v=raw[y*(stride+1)+1+x];const a=x>=bpp?out[y*stride+x-bpp]:0,up=y>0?out[(y-1)*stride+x]:0,ul=(y>0&&x>=bpp)?out[(y-1)*stride+x-bpp]:0;let r;
  if(ft===0)r=v;else if(ft===1)r=v+a;else if(ft===2)r=v+up;else if(ft===3)r=v+((a+up)>>1);else{const pp=a+up-ul,pa=Math.abs(pp-a),pb=Math.abs(pp-up),pc=Math.abs(pp-ul);r=v+(pa<=pb&&pa<=pc?a:pb<=pc?up:ul);}out[y*stride+x]=r&255;}}
 return {w,h,bpp,data:out};}
function walk(d,base=d){let r=[];for(const e of fs.readdirSync(d,{withFileTypes:true})){const f=path.join(d,e.name);if(e.isDirectory())r=r.concat(walk(f,base));else if(/\.png$/i.test(e.name))r.push(path.relative(base,f));}return r;}
const [A,B]=[process.argv[2],process.argv[3]];let n=0,ident=0;
for(const rel of walk(A).sort()){const fb=path.join(B,rel);if(!fs.existsSync(fb)){console.log('없음 '+rel);continue;}
 const a=png(path.join(A,rel)),b=png(fb);n++;if(a.w!==b.w||a.h!==b.h){console.log(`크기다름 ${rel} ${a.w}x${a.h} vs ${b.w}x${b.h}`);continue;}
 let diff=0,sum=0,mx=0;const px=a.w*a.h;for(let i=0;i<px;i++){let d=0;for(let c=0;c<3;c++){const q=Math.abs(a.data[i*a.bpp+c]-b.data[i*b.bpp+c]);if(q>d)d=q;sum+=q;}if(d>0)diff++;if(d>mx)mx=d;}
 if(diff===0)ident++;console.log(`${diff===0?'IDENT':'DIFF '} ${rel}  ${a.w}x${a.h} 다른화소 ${(100*diff/px).toFixed(3)}% 평균절대차 ${(sum/(px*3)).toFixed(4)} 최대 ${mx}`);}
console.log(`비교 ${n}장, 화소까지 같은 것 ${ident}장`);
