// 재실행용 래퍼 프롬프트 1건. 사용: node gen-prompt-rerun.js <scratchpad> <case> <cond>
const fs=require("fs");const [SP,c,cond]=process.argv.slice(2);
const tpl=fs.readFileSync("prompt-template.md","utf8").replace(/^<!--[\s\S]*?-->\n/,"");
const desc=fs.readFileSync("../../../../.agents/skills/cube-terrain-review/SKILL.md","utf8").match(/^description: "(.*)"$/m)[1];
const bs=String.fromCharCode(92);
const skilldir=(SP+"/skill-after/cube-terrain-review").split("/").join(bs);
const t=tpl.split("{DESC}").join(desc).split("{SKILLDIR}").join(skilldir).split("{SP}").join(SP.split("/").join(bs)).split("{CASE}").join(c).split("{COND}").join(cond);
fs.writeFileSync(SP+"/prompts/"+cond+"__"+c+".md",t);
