// 해시·숫자 교차 언어 검증: C# 독립 구현(Program.cs)의 출력이 A1 JS 기준값(fixtures/a1/hash-expected-a1-js.json)과 같은지 본다.
// dotnet SDK 가 없으면 "미실행(notrun)" 을 보고하고 종료 코드 2 를 낸다(통과로 세지 않는다). 빌드 산출물은 임시 폴더에만 둔다.
'use strict';
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const cp = require('node:child_process');

function run() {
  const proj = path.join(__dirname, 'hashcheck');
  const fx = path.join(__dirname, '../fixtures/a1/hash-fixtures.json');
  const exp = JSON.parse(fs.readFileSync(path.join(__dirname, '../fixtures/a1/hash-expected-a1-js.json'), 'utf8'));
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'a2-hashcheck-'));
  const v = cp.spawnSync('dotnet', ['--version'], { encoding: 'utf8' });
  if (v.error || v.status !== 0) return { exit: 2, state: 'notrun', reason: 'dotnet SDK 없음', rows: 0, bad: 0 };
  const obj = path.join(tmp, 'obj'), out = path.join(tmp, 'bin');
  const b = cp.spawnSync('dotnet', ['build', path.join(proj, 'HashCheck.csproj'), '-c', 'Release', '-o', out, `-p:BaseIntermediateOutputPath=${obj}${path.sep}`, '-nologo', '-v', 'q'], { encoding: 'utf8' });
  if (b.status !== 0) return { exit: 2, state: 'unverified', reason: `C# 빌드 실패: ${(b.stdout || '').slice(-300)}`, rows: 0, bad: 0 };
  const r = cp.spawnSync('dotnet', [path.join(out, 'HashCheck.dll'), fx], { encoding: 'utf8' });
  fs.rmSync(tmp, { recursive: true, force: true });
  if (r.status !== 0) return { exit: 2, state: 'unverified', reason: `실행 실패: ${(r.stderr || '').slice(-300)}`, rows: 0, bad: 0 };
  const cs = JSON.parse(r.stdout.replace(/^﻿/, ''));
  let rows = 0; const bad = [];
  for (const kind of ['fullHash', 'meshLocalHash', 'subMeshRangesHash']) for (const k of Object.keys(exp[kind])) { rows++; if (exp[kind][k] !== cs[kind][k]) bad.push(`${kind}.${k}`); }
  for (const k of Object.keys(exp.vhash)) { rows++; if (exp.vhash[k] !== Number(cs.vhash[k])) bad.push(`vhash.${k}`); }
  exp.nums.forEach((a, i) => { rows++; const b2 = cs.nums[i]; const ok = a.rawBits === null ? b2.inf : a.rawBits === b2.f32bits; if (!ok) bad.push(`nums.${a.text}`); });
  return { exit: bad.length ? 1 : 0, state: bad.length ? 'fail' : 'pass', rows, bad };
}
module.exports = { run };
if (require.main === module) { const r = run(); console.log(JSON.stringify(r)); process.exit(r.exit); }
