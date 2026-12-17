// review.template.md 의 자리표시를 out/ 의 생성 표로 채워 증거 폴더 루트에 review.md 를 만든다.
'use strict';
const fs = require('fs'), path = require('path');
const EV = path.join(__dirname, '..'), OUT = path.join(EV, 'out');
let s = fs.readFileSync(path.join(__dirname, 'review.template.md'), 'utf8');
const J = f => JSON.parse(fs.readFileSync(path.join(OUT, f), 'utf8'));
const mf = tag => { const r = J(`h7-r21-${tag}.json`); const m = r.phases.filter(p => /^m\d+-/.test(p.phase)); const sum = k => m.reduce((x, p) => x + p[k], 0); return { act: sum('activityFrames'), multi: sum('multiKeyFrames'), multiApply: sum('multiApplyFrames') }; };
const a = mf('r2p1'), b = mf('r2p2');
const mis = tag => { const p = J(`compare-stats-${tag}.json`).preserveSummary; return (100 * p.legacyMisattributedMsApprox / p.legacyAllocatableMs).toFixed(0) + '%'; };
s = s.replace('{{MULTI_FRAMES}}', `${a.act}개 중 2개 이상 청크를 만진 프레임 ${a.multi}개(r2p1), ${b.act}개 중 ${b.multi}개(r2p2); 한 프레임에 2개 이상 적용된 프레임 ${a.multiApply}개/${b.multiApply}개`);
s = s.replace('{{MISATTR_PCT}}', `r2p1 ${mis('r2p1')}, r2p2 ${mis('r2p2')}`);
s = s.replace('{{ALIGN}}', fs.readFileSync(path.join(OUT, 'tables-align.md'), 'utf8')).replace('{{TABLES}}', fs.readFileSync(path.join(OUT, 'tables.md'), 'utf8')).replace('{{H5}}', fs.readFileSync(path.join(OUT, 'tables-h5.md'), 'utf8'));
if (/\{\{[A-Z0-9_]+\}\}/.test(s)) throw new Error('채워지지 않은 자리표시: ' + s.match(/\{\{[A-Z0-9_]+\}\}/)[0]);
fs.writeFileSync(path.join(EV, 'review.md'), s);
console.log('review.md', s.length, 'chars');
