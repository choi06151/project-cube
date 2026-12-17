const fs=require("fs"),path=require("path");const SPraw=process.argv[2];const BS=String.fromCharCode(92);const SP=SPraw.split("/").join(BS);
const tpl=fs.readFileSync("scorer-prompt-template.md","utf8").replace(/^<!--[\s\S]*?-->\n/,"");
const groups={S1:["cA1-not-triggered","cA2-observation-timing","cA3-consume-unproven","cA4-consume-missed"],
 S2:["cA5-rebuild-timeout","cA7-request-reverted","cA8-rebuild-stalled-unproven"],
 S3:["cB1-renderer-state","cB2-occlusion-count","cB3-vertex-color","cB4-normal-change","cB5-insufficient"],
 S4:["cB6-vhash-sum-collision","cC1-camera-differs-h2","cC2-camera-differs-h5"],
 S5:["case3-lighting-only","cR5-sunk-column","case4-seed-mismatch","cA6-rebuild-stalled"]};
fs.mkdirSync("scorer-prompts-delivered",{recursive:true});
for(const g of Object.keys(groups)){const t=tpl.split("{SP}").join(SP).split("{CASES}").join(groups[g].join(", "));
 fs.writeFileSync(`scorer-prompts-delivered/${g}.md`,t);fs.writeFileSync(path.join(SPraw,"prompts",`scorer-${g}.md`),t);}
console.log("ok");
