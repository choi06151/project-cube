// 3회차: before/after(+S) 전달 프롬프트를 모두 실행 전에 생성한다. 사용: node gen-prompts-r3.js <scratchpad 절대경로>
const fs=require("fs"),path=require("path");
const SPraw=process.argv[2]; const BS=String.fromCharCode(92);
const SP=SPraw.split("/").join(BS);
const tpl=fs.readFileSync("prompt-template.md","utf8").replace(/^<!--[\s\S]*?-->\n/,"");
// 스킬 설명은 두 스킬 사본의 SKILL.md에서 각각 읽는다(description 줄은 이번 수정에서 바뀌지 않았지만 사본에서 읽어 확인한다).
const descOf=d=>fs.readFileSync(path.join(SPraw,d,"cube-terrain-review","SKILL.md"),"utf8").match(/^description: "(.*)"$/m)[1];
const dB=descOf("skill-before"),dA=descOf("skill-after");
if(dB!==dA) throw new Error("description 이 before/after 에서 다르다");
const cases=fs.readdirSync("inputs").sort();
const S_CASES=["cA6-rebuild-stalled","cA8-rebuild-stalled-unproven","cC1-camera-differs-h2","cB6-vhash-sum-collision"];
const EXTRA_S=" 추가 제약(스킬 문장만으로 판단하는 스트레스 조건): `docs`, `outputs`, `tools`, `production` 폴더, `AGENTS.md`, `CLAUDE.md`, 소스 코드는 열지 않는다. 열 수 없어 확인 못 한 것은 확인한 것처럼 쓰지 않는다.";
const out="prompts-delivered";fs.mkdirSync(out,{recursive:true});
const jobs=[];
for(const c of cases){jobs.push([c,"before",""]);jobs.push([c,"after",""]);}
for(const c of S_CASES){jobs.push([c,"S-before",EXTRA_S]);jobs.push([c,"S-after",EXTRA_S]);}
const manifest=[];
for(const [c,cond,extra] of jobs){
  const side=cond.endsWith("before")?"skill-before":"skill-after";
  const skilldir=SP+BS+side+BS+"cube-terrain-review";
  const t=tpl.split("{DESC}").join(dA).split("{SKILLDIR}").join(skilldir).split("{SP}").join(SP).split("{CASE}").join(c).split("{COND}").join(cond).split("{EXTRA}").join(extra);
  const f=`${cond}__${c}.md`;
  fs.writeFileSync(path.join(out,f),t);
  fs.mkdirSync(path.join(SPraw,"prompts"),{recursive:true});
  fs.writeFileSync(path.join(SPraw,"prompts",f),t);
  manifest.push({cond,case:c,promptFile:f,skillSide:side});
}
fs.writeFileSync("run-plan.json",JSON.stringify(manifest,null,1));
console.log(jobs.length,"prompts");
