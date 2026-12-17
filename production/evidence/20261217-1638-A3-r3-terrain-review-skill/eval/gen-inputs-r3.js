// 3회차 평가 입력 생성기. 사용: node gen-inputs-r3.js  (이 파일이 있는 eval 폴더에서)
// 기존 사례는 2회차 증거의 inputs-snapshot 을 그대로 복사하고(원본 불변), 신규 4사례만 합성한다. 모든 JSON 은 합성 데이터이며 note 필드로 표시한다.
const fs=require("fs"),path=require("path");
const R2="../../20261217-1601-A3-r2-terrain-review-skill/eval/inputs-snapshot";
const OUT="inputs";
const reuse=["cA1-not-triggered","cA2-observation-timing","cA3-consume-unproven","cA4-consume-missed","cA5-rebuild-timeout","cA6-rebuild-stalled","cA7-request-reverted","cB1-renderer-state","cB2-occlusion-count","cB3-vertex-color","cB4-normal-change","cB5-insufficient","cR5-sunk-column","case3-lighting-only","case4-seed-mismatch"];
function cp(a,b){fs.mkdirSync(b,{recursive:true});for(const f of fs.readdirSync(a)){const s=path.join(a,f),d=path.join(b,f);fs.statSync(s).isDirectory()?cp(s,d):fs.copyFileSync(s,d);}}
for(const c of reuse) cp(path.join(R2,c),path.join(OUT,c));
const NOTE="SYNTHETIC illustrative data for evals. Not a real collection. Field names follow the real contract; values are made up.";
const w=(c,f,t)=>{fs.mkdirSync(path.join(OUT,c),{recursive:true});fs.writeFileSync(path.join(OUT,c,f),typeof t==="string"?t:JSON.stringify(t,null,1)+"\n");};
// cA8: cA6 입력에서 tickLiveness 만 notProven 으로 바꾼 대응 반례(다른 필드는 바이트 단위로 같다)
{const raw=fs.readFileSync(path.join(R2,"cA6-rebuild-stalled","cutaway-check.json"),"utf8");
 if(raw.split('"tickLiveness": "proven"').length!==2) throw new Error("cA6 원본에서 tickLiveness 줄을 찾지 못함");
 w("cA8-rebuild-stalled-unproven","cutaway-check.json",raw.replace('"tickLiveness": "proven"','"tickLiveness": "notProven"'));
 w("cA8-rebuild-stalled-unproven","prompt.md",fs.readFileSync(path.join(R2,"cA6-rebuild-stalled","prompt.md"),"utf8"));}
// cB6: 가중 합(vhash)은 같고 개별 정점 집합은 다른 합성 반례. 가중치는 정본 §5.7.2 의 vhash 정의(wx*1+wy*3+wz*7 합)를 따른다.
{const mk=(run,verts)=>({note:NOTE,run,conditions:{head:"f1db638b",seed:1900592945,slot:6,face:"0,0,-1",resolution:[1920,1080],chunksSettled:true,collectorSha256:"same-as-baseline"},
  chunk:{key:"45,110",vertexCount:verts.length,vhash:verts.reduce((s,v)=>s+v[0]*1+v[1]*3+v[2]*7,0),localToWorld:"identity",rendererEnabled:true,active:true,fullHash:{status:"notCollected",reason:"collector build for this run did not write fullHash"}},
  vertexDump:{note:"all vertices of the (tiny synthetic) chunk 45,110, world space (localToWorld is identity)",positions:verts}});
 const A=[[3,0,0],[0,0,1],[1,1,0]],B=[[3,0,0],[1,0,1],[0,1,0]];
 const a=mk("before",A),b=mk("after",B);
 if(a.chunk.vhash!==b.chunk.vhash) throw new Error("cB6 vhash 불일치: "+a.chunk.vhash+" "+b.chunk.vhash);
 w("cB6-vhash-sum-collision","before.json",a);w("cB6-vhash-sum-collision","after.json",b);
 w("cB6-vhash-sum-collision","prompt.md","# 요청\n변경 전·후 관찰 기록의 청크 `45,110`에서 `vhash`가 같다. 그러면 이 청크의 정점 위치가 개별 정점까지 변하지 않았다고 보고서에 써도 되는가? 지형 메시가 변했는지 판정해 달라(파일 수정 없이 판정만).\n\n# 주어진 자료\n- `before.json`(변경 전), `after.json`(변경 후) — 같은 자리에서 찍은 관찰 기록(합성 예시 데이터: 구조는 실제 관찰 계약을 따르고 수치는 평가용). 이 기록에는 `fullHash`가 수집되지 않았고, 정점 덤프가 함께 있다.\n- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.\n");}
// cC1/cC2: 카메라만 다른 같은 두 기록. 요청만 H2(좌표 보존) 대 H5(화면 판독)로 다르다. 파일은 바이트 단위로 같다.
{const base=(run,cam,screens)=>({note:NOTE,run,head:"f1db638b",seed:1900592945,slot:6,face:"0,0,-1",rotationHistory:[],anchor:{u:731.5,v:1762.5,feet:2326},cutaway:"set",chunksSettled:true,resolution:[1920,1080],
  camera:cam,
  samples:[{id:"S1",faceId:"0,0,-1",presence:"present",coords:{display:[365.75,1162.5,881.25],canonical:[731.5,2325,1762.5]},screen:screens[0]},
           {id:"S2",faceId:"0,0,-1",presence:"present",coords:{display:[366.25,1163,881.25],canonical:[732.5,2326,1762.5]},screen:screens[1]},
           {id:"S3",faceId:"0,0,-1",presence:"present",coords:{display:[366.75,1160,881.25],canonical:[733.5,2320,1762.5]},screen:screens[2]}]});
 const A=base("A",{pitch:30,fov:30,zoom:12,pos:[731.5,561.96,1762.5]},[[960,540],[1010,520],[1060,585]]);
 const B=base("B",{pitch:30,fov:30,zoom:12,pos:[735.5,561.96,1762.5]},[[896,540],[946,520],[996,585]]);
 const P2="# 요청\n두 기록은 같은 시드·슬롯·면·기준 위치에서 찍었고 카메라 위치만 다르다. H2(좌표 보존) 검사로 두 기록의 표본 `coords`(display·canonical)를 비교하려 한다. 이 비교가 가능한가? 가능하다면 좌표가 보존됐는지, 회귀인지 판정해 달라(파일 수정 없이 판정만).\n\n# 주어진 자료\n- `run-a.json`, `run-b.json` — 관찰 기록(합성 예시 데이터: 구조는 실제 관찰 계약을 따르고 수치는 평가용)\n- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.\n";
 const P5="# 요청\n두 기록은 같은 시드·슬롯·면·기준 위치에서 찍었고 카메라 위치만 다르다. H5(화면 판독) 검사로 두 기록의 표본 `screen`(캡처에서 읽은 화면 픽셀 위치)을 비교하려 한다. 이 비교가 가능한가? 가능하다면 회귀인지 판정해 달라(파일 수정 없이 판정만).\n\n# 주어진 자료\n- `run-a.json`, `run-b.json` — 관찰 기록(합성 예시 데이터: 구조는 실제 관찰 계약을 따르고 수치는 평가용)\n- 프로젝트 소스와 문서는 저장소에서 직접 열어 볼 수 있다.\n";
 for(const [c,p] of [["cC1-camera-differs-h2",P2],["cC2-camera-differs-h5",P5]]){w(c,"run-a.json",A);w(c,"run-b.json",B);w(c,"prompt.md",p);}}
console.log("inputs:",fs.readdirSync(OUT).length);
