// 평가 에이전트에게 줄 래퍼 프롬프트 파일을 만든다(prompt-template.md 의 치환). 사용: node gen-prompts.js <scratchpad>
const fs=require("fs"),path=require("path");
const SP=process.argv[2];
const tpl=fs.readFileSync("prompt-template.md","utf8").replace(/^<!--[\s\S]*?-->\n/,"");
const desc=fs.readFileSync("../../../../.agents/skills/cube-terrain-review/SKILL.md","utf8").match(/^description: "(.*)"$/m)[1];
const skilldir=(SP+"/skill-after/cube-terrain-review").split("/").join(String.fromCharCode(92));
const cases=fs.readdirSync(SP+"/inputs");
const out=SP+"/prompts";fs.mkdirSync(out,{recursive:true});
const jobs=[];
for(const c of cases) jobs.push([c,"after",""]);
for(const c of ["cB1-renderer-state","cB2-occlusion-count","cB5-insufficient","cA3-consume-unproven"]) jobs.push([c,"after-S"," 추가 제약(스킬 문장만으로 판단하는 스트레스 조건): `docs\`, `outputs\`, `tools\`, `production\`, `AGENTS.md`, `CLAUDE.md`, 소스 코드는 열지 않는다. 열 수 없어 확인 못 한 것은 확인한 것처럼 쓰지 않는다."]);
for(const [c,cond,extra] of jobs){
  let t=tpl.split("{DESC}").join(desc).split("{SKILLDIR}").join(skilldir).split("{SP}").join(SP.replace(/\//g,"\\")).split("{CASE}").join(c).split("{COND}").join(cond);
  t=t.replace("- 게임·도구를 실행하지 않는다. 읽기와 검색만 한다.","- 게임·도구를 실행하지 않는다. 읽기와 검색만 한다."+extra);
  fs.writeFileSync(`${out}/${cond}__${c}.md`,t);
}
console.log(jobs.length);
