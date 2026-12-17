// 스킬 파일의 백틱 경로와 정본 § 번호가 실제로 있는지 대조한다. 사용: node ref-check.js <스킬폴더> (저장소 루트에서 실행)
const fs=require("fs"),path=require("path");
const dir=process.argv[2];
const files=[];(function w(d){for(const f of fs.readdirSync(d)){const p=path.join(d,f);fs.statSync(p).isDirectory()?(f==="evals"||w(p)):p.endsWith(".md")&&files.push(p);}})(dir);
const a1=fs.readFileSync("docs/architecture-v2-a1-r2.md","utf8");
const heads=new Set([...a1.matchAll(/^#+ (\d+(?:\.\d+)*)/gm)].map(m=>m[1]));
let bad=0,okp=0,oks=0;
for(const f of files){const t=fs.readFileSync(f,"utf8");
 for(const m of t.matchAll(/`([A-Za-z0-9_.\/-]+\.(?:md|ps1|js|json|txt|cs|asmdef))`/g)){
  const p=m[1];
  if(/^(references|templates|evals)\//.test(p)){ if(fs.existsSync(path.join(dir,p))){okp++}else{bad++;console.log("MISSING-SKILL-PATH",f,p)} continue;}
  if(/^[A-Za-z0-9_.\-]+\.(md|js|json)$/.test(p)&&!p.includes("/")) continue; // 파일명만(예: SKILL.md)
  if(/<|\*/.test(p)) continue;
  if(fs.existsSync(p)){okp++}else{bad++;console.log("MISSING-PATH",f,p)}
 }
 // A1r2 §n 참조: "§3.3.1" 형태. 같은 문서가 A1r2 외 절(AGENTS §, 진행표 §)일 수 있어 문맥 앞 12자에 A1r2/정본/같은 문서가 있을 때만 대조
 for(const m of t.matchAll(/(A1r2|architecture-v2-a1-r2\.md|같은 문서|정본)[^§\n]{0,12}§(\d+(?:\.\d+)*)/g)){
  if(heads.has(m[2])){oks++}else{bad++;console.log("MISSING-SECTION",f,"§"+m[2],"("+m[1]+")")}
 }
}
console.log(`files=${files.length} pathOK=${okp} sectionOK=${oks} problems=${bad}`);
