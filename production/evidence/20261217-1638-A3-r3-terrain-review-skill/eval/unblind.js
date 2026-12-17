// 블라인드 채점 결과를 조건 라벨로 되돌려 요약표를 만든다. 사용: node unblind.js (eval 폴더에서)
// 채점 파일(scoring/<사례>.md)의 "## R<n>" 절에서 "판정: **통과|부분|실패**" 줄을 읽고, scoring-blind-map.json 으로 조건을 복원한다.
const fs = require("fs");
const map = JSON.parse(fs.readFileSync("scoring-blind-map.json", "utf8"));
const rows = [];
for (const m of map) {
  const t = fs.readFileSync("scoring/" + m.case + ".md", "utf8");
  const tag = m.id.split("__")[1];
  const parts = t.split(/\n(?=## )/);
  const sec = parts.find(p => p.startsWith("## " + tag + " ") || p.startsWith("## " + tag + "\n")) || "";
  const hit = sec.match(/^(?:- )?\*{0,2}판정[:：]?\s*\*{0,2}\s*(통과|부분|실패)/m);
  rows.push({ id: m.id, case: m.case, cond: m.cond, verdict: hit ? hit[1] : "?" });
}
fs.writeFileSync("scoring-unblinded.json", JSON.stringify(rows, null, 1));
const cases = [...new Set(rows.map(r => r.case))];
let out = "| 사례 | before | after | S-before | S-after |\n|---|---|---|---|---|\n";
const cnt = { before: {}, after: {} };
for (const c of cases) {
  const g = k => (rows.find(r => r.case === c && r.cond === k) || {}).verdict || "";
  out += "| " + c + " | " + g("before") + " | " + g("after") + " | " + g("S-before") + " | " + g("S-after") + " |\n";
  for (const k of ["before", "after"]) { const v = g(k); cnt[k][v] = (cnt[k][v] || 0) + 1; }
}
fs.writeFileSync("scoring-summary.md", out + "\n집계(일반 조건 " + cases.length + "사례): " + JSON.stringify(cnt) + "\n");
console.log(out);
console.log(JSON.stringify(cnt));
