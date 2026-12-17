// A2-B 정적 아키텍처 검사 테스트(A2-1·2·3·4). 기대값은 정본 §5.4 신규 검사기 표와 A1 1부 §2.1 표에서 정했다.
'use strict';
const test = require('node:test');
const assert = require('node:assert');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const V = require('../lib/verdict.js');
const A = require('../lib/arch.js');

// 작은 합성 프로젝트: Runtime(엔진 독립) ← Shared 는 독립, View 는 Runtime·Shared 참조
const RULES = {
  layers: ['CUBE.Runtime', 'CUBE.Shared', 'CUBE.View'],
  assemblies: {
    'CUBE.Runtime': { allowedRefs: [], engineFree: true, sourceRoot: 'Assets/Game/Runtime' },
    'CUBE.Shared': { allowedRefs: [] },
    'CUBE.View': { allowedRefs: ['CUBE.Runtime', 'CUBE.Shared', 'Unity.InputSystem'] },
  },
  externalAllowed: ['Unity.InputSystem'],
  stageRules: [{ id: 'A2-4.collisionMode', pattern: '_collisionMode', paths: ['Assets/Game/Runtime'], activeFrom: 'T2', note: '제거 예정' }],
  stageOrder: ['A2', 'T1', 'T2', 'T3', 'T4', 'T5', 'T6'],
};
function mk(files) {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), 'a2arch-'));
  for (const [rel, content] of Object.entries(files)) {
    const p = path.join(root, rel); fs.mkdirSync(path.dirname(p), { recursive: true }); fs.writeFileSync(p, content);
  }
  return root;
}
const asm = (name, refs = [], extra = {}) => JSON.stringify({ name, references: refs, noEngineReferences: false, ...extra });
const GOOD = () => ({
  'Assets/Game/Runtime/CUBE.Runtime.asmdef': asm('CUBE.Runtime', [], { noEngineReferences: true }),
  'Assets/Game/Runtime/Core.cs': 'namespace CUBE { public class Core {} }',
  'Assets/02.Scripts/Shared/CUBE.Shared.asmdef': asm('CUBE.Shared'),
  'Assets/02.Scripts/View/CUBE.View.asmdef': asm('CUBE.View', ['CUBE.Runtime', 'CUBE.Shared', 'Unity.InputSystem']),
});
const run = (files, opts = {}) => A.checkArchitecture({ root: mk(files), rules: RULES, stage: 'A2', ...opts });

test('정상 프로젝트: 통과(0), 허용 참조·순환·Runtime 엔진 독립 모두 pass', () => {
  const r = run(GOOD());
  assert.strictEqual(r.exit, 0, JSON.stringify(r.checks));
  for (const id of ['ARCH-1.allowedRefs:pass', 'ARCH-2.cycle:pass', 'ARCH-2.reverse:pass', 'ARCH-3.runtimeEngineFree:pass']) assert.ok(V.has(r, id), id);
});

test('A2-1 허용 외 참조 → 실패(1)', () => {
  const f = GOOD(); f['Assets/02.Scripts/Shared/CUBE.Shared.asmdef'] = asm('CUBE.Shared', ['CUBE.View']);
  const r = run(f);
  assert.strictEqual(r.exit, 1);
  assert.ok(V.has(r, 'ARCH-1.allowedRefs:fail'));
});

test('A2-2 순환 참조 → 실패(1), 상위→하위 역참조(Runtime→View) 도 별도 보고', () => {
  const f = GOOD(); f['Assets/Game/Runtime/CUBE.Runtime.asmdef'] = asm('CUBE.Runtime', ['CUBE.View'], { noEngineReferences: true });
  const r = run(f);
  assert.strictEqual(r.exit, 1);
  assert.ok(V.has(r, 'ARCH-2.cycle:fail'));
  assert.ok(V.has(r, 'ARCH-2.reverse:fail'));
});

test('A2-1 해석 불가 GUID 참조 → 비교 불가(2), 위반(1)이 아니다', () => {
  const f = GOOD(); f['Assets/02.Scripts/View/CUBE.View.asmdef'] = asm('CUBE.View', ['CUBE.Runtime', 'GUID:0123456789abcdef0123456789abcdef']);
  const r = run(f);
  assert.strictEqual(r.exit, 2);
  assert.ok(V.has(r, 'ARCH-1.unresolved:incomparable'));
});

test('GUID 참조는 .asmdef.meta 로 이름을 해석해 이름 참조와 같게 검사한다', () => {
  const f = GOOD();
  f['Assets/Game/Runtime/CUBE.Runtime.asmdef.meta'] = 'fileFormatVersion: 2\nguid: aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\n';
  f['Assets/02.Scripts/View/CUBE.View.asmdef'] = asm('CUBE.View', ['GUID:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa', 'CUBE.Shared']);
  assert.strictEqual(run(f).exit, 0);
  // 해석된 GUID 가 허용 밖이면 실패
  f['Assets/02.Scripts/Shared/CUBE.Shared.asmdef'] = asm('CUBE.Shared', ['GUID:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa']);
  const r = run(f); assert.strictEqual(r.exit, 1); assert.ok(V.has(r, 'ARCH-1.allowedRefs:fail'));
});

test('이름으로 해석되지 않는 참조(프로젝트·외부 허용 목록 밖) → 비교 불가(2)', () => {
  const f = GOOD(); f['Assets/02.Scripts/View/CUBE.View.asmdef'] = asm('CUBE.View', ['CUBE.Runtime', 'Some.Unknown.Assembly']);
  const r = run(f); assert.strictEqual(r.exit, 2); assert.ok(V.has(r, 'ARCH-1.unresolved:incomparable'));
});

test('규칙에 없는 프로젝트 어셈블리 → 비교 불가(2)(규칙 미정의를 통과로 보지 않는다)', () => {
  const f = GOOD(); f['Assets/Extra/Extra.Asm.asmdef'] = asm('Extra.Asm');
  const r = run(f); assert.strictEqual(r.exit, 2); assert.ok(V.has(r, 'ARCH-1.noRule:incomparable'));
});

test('A2-3 Runtime 에서 UnityEngine 사용 → 실패(1)', () => {
  const f = GOOD(); f['Assets/Game/Runtime/Bad.cs'] = 'using UnityEngine;\nnamespace CUBE { class Bad {} }';
  const r = run(f); assert.strictEqual(r.exit, 1); assert.ok(V.has(r, 'ARCH-3.runtimeEngineFree:fail'));
});

test('A2-3 주석·문자열 안의 UnityEngine 은 사용으로 세지 않는다', () => {
  const f = GOOD(); f['Assets/Game/Runtime/Ok.cs'] = '// using UnityEngine;\n/* using UnityEditor; */\nnamespace CUBE { class Ok { string s = "using UnityEngine;"; } }';
  assert.strictEqual(run(f).exit, 0);
});

test('A2-3 noEngineReferences 해제 → 실패(1)', () => {
  const f = GOOD(); f['Assets/Game/Runtime/CUBE.Runtime.asmdef'] = asm('CUBE.Runtime', [], { noEngineReferences: false });
  const r = run(f); assert.strictEqual(r.exit, 1); assert.ok(V.has(r, 'ARCH-3.runtimeEngineFree:fail'));
});

test('검사 대상 0건(asmdef 없음) → 표본 없음(3)', () => {
  const r = run({ 'Assets/readme.txt': 'x' });
  assert.strictEqual(r.exit, 3); assert.ok(V.has(r, 'ARCH-0.targets:nosample'));
});

test('Runtime 소스 0개이면 엔진 독립 검사는 표본 없음(3)이며 통과가 아니다', () => {
  const f = GOOD(); delete f['Assets/Game/Runtime/Core.cs'];
  const r = run(f); assert.strictEqual(r.exit, 3); assert.ok(V.has(r, 'ARCH-3.runtimeEngineFree:nosample'));
});

test('JSON 이 깨진 asmdef → 미검증(2)(검사기·입력 오류)', () => {
  const f = GOOD(); f['Assets/02.Scripts/Shared/CUBE.Shared.asmdef'] = '{ not json';
  const r = run(f); assert.strictEqual(r.exit, 2); assert.ok(V.has(r, 'ARCH-0.parse:unverified'));
});

test('단계별 금지 규칙(A2-4): 제거 예정 구조는 해당 단계 이전에 회귀로 판정하지 않는다', () => {
  const f = GOOD(); f['Assets/Game/Runtime/DetailWorld.cs'] = 'namespace CUBE { class D { bool _collisionMode; } }';
  const a2 = run(f, { stage: 'A2' });
  assert.strictEqual(a2.exit, 0, JSON.stringify(a2.checks));
  assert.ok(V.has(a2, 'A2-4.collisionMode:notrun'));
  const t1 = run(f, { stage: 'T1' }); assert.strictEqual(t1.exit, 0);
  const t2 = run(f, { stage: 'T2' }); assert.strictEqual(t2.exit, 1); assert.ok(V.has(t2, 'A2-4.collisionMode:fail'));
  const clean = run(GOOD(), { stage: 'T2' }); assert.strictEqual(clean.exit, 0); assert.ok(V.has(clean, 'A2-4.collisionMode:pass'));
});

test('알 수 없는 stage → 미검증(2)', () => {
  const r = run(GOOD(), { stage: 'T9' }); assert.strictEqual(r.exit, 2); assert.ok(V.has(r, 'ARCH-0.stage:unverified'));
});

test('독립 실패 보존: 허용 외 참조(1)와 해석 불가 참조(2)가 동시에 있어도 1, 두 사실 모두 보고', () => {
  const f = GOOD();
  f['Assets/02.Scripts/Shared/CUBE.Shared.asmdef'] = asm('CUBE.Shared', ['CUBE.View']);
  f['Assets/02.Scripts/View/CUBE.View.asmdef'] = asm('CUBE.View', ['CUBE.Runtime', 'Nope.Nope']);
  const r = run(f); assert.strictEqual(r.exit, 1);
  assert.ok(V.has(r, 'ARCH-1.allowedRefs:fail')); assert.ok(V.has(r, 'ARCH-1.unresolved:incomparable'));
});
