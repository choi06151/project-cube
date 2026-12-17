// 종료 코드 집계 우선순위(1>3>2>0) 전수 점검: 4 코드의 모든 부분집합(15개 + 빈 집합)과 순서 무관성.
const { agg } = require('./lib/engine.js');
const codes = [0, 1, 2, 3]; let bad = 0, n = 0;
const want = s => s.includes(1) ? 1 : s.includes(3) ? 3 : s.includes(2) ? 2 : 0;
for (let m = 0; m < 16; m++) { const s = codes.filter((c, i) => m & (1 << i)); for (const perm of [s, [...s].reverse()]) { n++; if (agg(perm) !== want(s)) bad++; } }
console.log(`우선순위 점검 ${n}건, 위반 ${bad}건`); process.exit(bad ? 1 : 0);
