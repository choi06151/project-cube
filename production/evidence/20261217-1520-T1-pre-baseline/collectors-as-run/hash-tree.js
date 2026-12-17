// 파일 트리의 SHA-256 목록(검증 전용 도구, 게임 런타임과 무관). 출력: "<sha256>  <루트 기준 상대 경로>" 정렬. Library·Temp·obj·.git 제외.
// 사용: node hash-tree.js <출력파일> <루트> <경로1> [경로2 ...] [--exclude <부분 문자열>...]
'use strict';
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto');
const args = process.argv.slice(2);
const out = args.shift(), root = args.shift();
const ex = []; const paths = [];
for (let i = 0; i < args.length; i++) { if (args[i] === '--exclude') ex.push(args[++i]); else paths.push(args[i]); }
const SKIP = new Set(['Library', 'Temp', 'obj', '.git', 'node_modules']);
const rows = [];
function walk(p) {
  const st = fs.statSync(p);
  const rel = path.relative(root, p).split(path.sep).join('/');
  if (ex.some((e) => rel.includes(e))) return;
  if (st.isDirectory()) { for (const n of fs.readdirSync(p)) { if (!SKIP.has(n)) walk(path.join(p, n)); } return; }
  rows.push(`${crypto.createHash('sha256').update(fs.readFileSync(p)).digest('hex')}  ${rel}`);
}
for (const p of paths) { const full = path.resolve(root, p); if (fs.existsSync(full)) walk(full); else rows.push(`MISSING  ${p}`); }
rows.sort((a, b) => (a.slice(66) < b.slice(66) ? -1 : 1));
fs.writeFileSync(out, rows.join('\n') + '\n', 'utf8');
console.log(`${rows.length} files -> ${out}`);
