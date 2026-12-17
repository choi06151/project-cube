// 채점 입력을 라벨 제거(블라인드)해 만든다. 사용: node gen-blind-scoring.js <scratchpad>
const fs=require("fs"),path=require("path"),crypto=require("crypto");
const SP=process.argv[2]; const BS=String.fromCharCode(92);
const plan=JSON.parse(fs.readFileSync("run-plan.json","utf8"));
const v2={"case3-lighting-only":"case3-lighting-only.v2.md","cR5-sunk-column":"cR5-sunk-column.v2.md"};
const out=path.join(SP,"blind");fs.mkdirSync(out,{recursive:true});
const map=[]; const byCase={};
let seed=crypto.randomBytes(8).toString("hex");
for(const r of plan){
  const src=path.join("results",r.cond,r.case+".md");
  let t=fs.readFileSync(src,"utf8");
  t=t.replace(/^# .*\n/,"");                       // 첫 줄 라벨(# case / cond) 제거
  t=t.replace(/skill-(before|after)/g,"skill-X").replace(/S-(before|after)/g,"S-X");
  (byCase[r.case]=byCase[r.case]||[]).push({r,t});
}
for(const c of Object.keys(byCase)){
  // 사례 안에서 순서를 섞어 라벨을 R1,R2,... 로 붙인다
  const arr=byCase[c].map(x=>({x,k:crypto.randomBytes(4).toString("hex")})).sort((a,b)=>a.k<b.k?-1:1);
  arr.forEach((a,i)=>{
    const id=`${c}__R${i+1}`;
    fs.writeFileSync(path.join(out,id+".md"),a.x.t);
    map.push({id,case:c,cond:a.x.r.cond,sourceResult:`results/${a.x.r.cond}/${c}.md`});
  });
}
fs.writeFileSync("scoring-blind-map.json",JSON.stringify(map,null,1));
console.log(map.length,"blind files");
