// A1 r2.3 판정 픽스처 실행기. 실제 T0 원본을 변환한 관찰(복합 키·행 단위)에 선언형 변이를 적용해 기대 종료 코드와 대조한다.
// 기대값은 계약(3부 r2.3)에서 손으로 정했고, 엔진 출력에서 복사하지 않았다. 사용: node run-cases.js <evidence 루트> <r2.3 폴더>
'use strict';
const fs = require('fs'), path = require('path');
const E = require('./lib/engine.js');
const H = require('./lib/hash.js');
const { convertR2, convertR1, rd, MARK } = require('./lib/convert-t0.js');
const [ev, outRoot] = process.argv.slice(2);
const R2 = path.join(ev, '20261217-094105-T0-r2');
const clone = o => JSON.parse(JSON.stringify(o));
const load = s => convertR2(rd(path.join(R2, 'raw', `r2b-${s}-before.json`)), null, s);
const REFS = { B0: load('B0-natural-on'), C0: load('C0-natural-on'), A: load('A-entrance-natural') };
const FA = '0,0,-1', FB = '0,0,1'; // 면 A = T0 면(법선 (0,0,-1)), 면 B = 반대 면(법선 (0,0,1))

// ---- 선언형 변이 ----
function rowsOf(o, t) { return o[t || 'samples']; }
function find(o, op) { return rowsOf(o, op.table).filter(r => r.id === op.id && (op.face === undefined || r.faceId === op.face)); }
function apply(o, ops) {
  for (const op of ops || []) {
    const t = op.table || 'samples';
    switch (op.op) {
      case 'drop': o[t] = o[t].filter(r => !(op.ids.includes(r.id) && (op.face === undefined || r.faceId === op.face))); break;
      case 'dropAll': o[t] = []; break;
      case 'presence': for (const r of find(o, op)) {
        if (op.to === 'noFloor') { r.presence = 'noFloor'; r.noFloorReason = op.reason || 'column'; r.f = { 'logic.u': r.f['logic.u'], 'logic.v': r.f['logic.v'] }; delete r.vis; }
        else if (op.to === 'notCollected') { r.presence = 'notCollected'; r.f = {}; delete r.vis; }
        else if (op.to === 'present') { const d = REFS.B0.samples.find(x => x.id === 'feet'); r.presence = 'present'; delete r.noFloorReason; r.f = clone(d.f); r.f['logic.u'] = r.f['logic.u'] ?? 0; r.vis = clone(d.vis); }
      } break;
      case 'setField': for (const r of find(o, op)) r.f[op.name] = op.value; break;
      case 'delField': for (const r of find(o, op)) delete r.f[op.name]; break;
      case 'markField': for (const r of find(o, op)) r.f[op.name] = MARK('픽스처'); break;
      case 'vis': for (const r of find(o, op)) { r.vis = r.vis || {}; r.vis[op.name] = op.value; } break;
      case 'dup': for (const r of find(o, op)) o[t].push(clone(r)); break;
      case 'add': o[t].push(clone(op.row)); break;
      case 'face': for (const r of o[t]) if (op.id === '*' || r.id === op.id) { if (op.faceId === null) delete r.faceId; else r.faceId = op.faceId; } break;
      case 'scope': o.scope = { ...o.scope, observedFaces: op.observedFaces, activeFace: op.activeFace, mode: op.observedFaces.length > 1 ? 'multi' : 'single' }; break;
      case 'fixed': o.fixed[op.key] = op.value; break;
      case 'collection': o.collection = { status: op.status, complete: op.status === 'ok', errors: op.status === 'ok' ? [] : ['픽스처'] }; break;
      case 'cloneFace': o[t] = o[t].concat(o[t].filter(r => r.faceId === op.from).map(r => ({ ...clone(r), faceId: op.to }))); break;
      case 'dropFace': o[t] = o[t].filter(r => r.faceId !== op.face); break;
      case 'allFaceTo': for (const r of o[t]) r.faceId = op.faceId; break;
      case 'setFields': for (const r of find(o, op)) Object.assign(r.f, op.fields); break;
      default: throw new Error('unknown op ' + op.op);
    }
  }
  return o;
}
const build = (side, spec) => apply(clone(REFS[side.ref]), side.ops);
const multi = (ref) => ({ ref, ops: [{ op: 'cloneFace', from: FA, to: FB }, { op: 'scope', observedFaces: [FA, FB], activeFace: FA }] });

// ---- 표본/청크 케이스(실제 ID·복합 키) ----
const C = []; const add = (id, group, desc, spec, base, chg, expectExit, has = [], hasNot = [], note = '') => C.push({ id, group, desc, spec, base, chg, expectExit, has, hasNot, note });
const B0 = ops => ({ ref: 'B0', ops: ops || [] }), C0 = ops => ({ ref: 'C0', ops: ops || [] });
const ID1 = 'cave0_0', ID2 = 'c0_0', ID3 = 'far24_3';

// R 계열(r2.2 판정표 재작성: 실제 51개 ID)
add('R1', 'R', '51 → 정상 수집 0개(완료 표지 있음)', 'samples', B0(), B0([{ op: 'dropAll' }]), 1, ['S5.lost:fail']);
add('R2', 'R', '51 → 완전히 다른 ID 51개', 'samples', B0(), B0([{ op: 'setFields', id: 'feet', fields: {} }].concat([])), 0, [], [], '아래 R2x 로 대체');
C.pop(); // R2 는 변이 연산 한계로 아래 직접 구성
{ const chg = clone(REFS.B0); chg.samples.forEach(r => r.id = 'x' + r.id); C.push({ id: 'R2', group: 'R', desc: '51 → 완전히 다른 ID 51개', spec: 'samples', base: B0(), chgObs: chg, expectExit: 1, has: ['S5.lost:fail'], hasNot: [] }); }
add('R3', 'R', '51 → 필수 ID 1개 누락', 'samples', B0(), B0([{ op: 'drop', ids: [ID1] }]), 1, ['S5.lost:fail']);
add('R4', 'R', '기준선 0 → 변경 후 0(정상 수집)', 'samples', B0([{ op: 'dropAll' }]), B0([{ op: 'dropAll' }]), 3, ['S4.expected:nosample']);
add('R10', 'R', '기준선 0 → 변경 후 51(새 ID 는 비교 대상 아님)', 'samples', B0([{ op: 'dropAll' }]), B0(), 3, ['S4.expected:nosample']);
add('R5', 'R', '51 → 변경 후 수집기 예외·출력 없음', 'samples', B0(), B0([{ op: 'collection', status: 'error' }]), 2, ['S1.chg:unverified']);
add('R5b', 'R', '기준선 수집 실패 → 51', 'samples', B0([{ op: 'collection', status: 'error' }]), B0(), 2, ['S1.base:unverified']);
add('R6', 'R', '동일 ID → 고정 조건 불일치(seed)', 'samples', B0(), B0([{ op: 'fixed', key: 'seed', value: 2 }]), 2, ['S3.fixed:incomparable', 'S7.values:notrun']);
add('R6b', 'R', '고정 조건 불일치 + ID 1개 소실(독립 실패는 덮이지 않음)', 'samples', B0(), B0([{ op: 'fixed', key: 'seed', value: 2 }, { op: 'drop', ids: [ID1] }]), 1, ['S5.lost:fail', 'S3.fixed:incomparable']);
add('R6c', 'R', '고정 조건 불일치 + 바닥→noFloor(존재 *상태*는 지형 의존)', 'samples', B0(), B0([{ op: 'fixed', key: 'seed', value: 2 }, { op: 'presence', id: ID1, to: 'noFloor' }]), 2, ['S5.presence.fixedMismatch:incomparable'], ['S5.presence.change:fail']);
add('R7', 'R', '동일 ID → 변경 후 같은 (면,ID) 중복', 'samples', B0(), B0([{ op: 'dup', id: ID2 }]), 1, ['S2.chg.dup:fail']);
add('R7b', 'R', '기준선 쪽 중복 ID(기준선 무효, 그 키만)', 'samples', B0([{ op: 'dup', id: ID2 }]), B0(), 2, ['S2.base.dup:incomparable']);
add('R8', 'R', '변경 후 NaN 좌표', 'samples', B0(), B0([{ op: 'setField', id: ID2, name: 'coords.display', value: ['NaN', 0, 0] }]), 1, ['S2.chg.nonFinite:fail']);
add('R8b', 'R', '기준선 Infinity 좌표(기준선 무효)', 'samples', B0([{ op: 'setField', id: ID2, name: 'coords.display', value: ['Infinity', 0, 0] }]), B0(), 2, ['S2.base.nonFinite:incomparable']);
add('R9a', 'R', '허용된 의도적 변경(허용 키·필드만)', 'samples', B0(), B0([{ op: 'setField', id: ID2, name: 'coords.display', value: [99, 0, 0] }]), 0, [], [], 'allow: 키 ·c0_0 의 coords.display');
add('R9b', 'R', '허용 목록 밖 변경', 'samples', B0(), B0([{ op: 'setField', id: ID1, name: 'coords.display', value: [99, 0, 0] }]), 1, ['S7.values.mismatch:fail']);
add('R0', 'R', '정상: 동일 51 → 51', 'samples', B0(), B0(), 0, ['S5.lost:pass', 'S7.values.mismatch:pass']);
add('R0b', 'R', '좌표 변조(값 하나)', 'samples', B0(), B0([{ op: 'setField', id: ID1, name: 'logic.h', value: 1 }]), 1, ['S7.values.mismatch:fail']);

// N 계열(noFloor 8경우 + 추가)
add('N1', 'N', '정상 바닥 → 정상 바닥, 좌표 동일(A·B 51)', 'samples', B0(), B0(), 0);
add('N2', 'N', 'noFloor → noFloor(C0: 46+5)', 'samples', C0(), C0(), 0, ['S5.presence.change:pass']);
add('N3', 'N', '정상 바닥 → noFloor', 'samples', C0(), C0([{ op: 'presence', id: ID1, to: 'noFloor' }]), 1, ['S5.presence.change:fail']);
add('N4', 'N', 'noFloor → 정상 바닥', 'samples', C0(), C0([{ op: 'presence', id: 'cave0_2', to: 'present' }]), 1, ['S5.presence.change:fail']);
add('N5', 'N', 'noFloor 필수 ID 자체 소실', 'samples', C0(), C0([{ op: 'drop', ids: ['cave2_2'] }]), 1, ['S5.lost:fail']);
add('N6', 'N', '수집기 오류: present 행의 좌표 필드 누락(표시 없음)', 'samples', B0(), B0([{ op: 'delField', id: ID2, name: 'coords.display' }]), 2, ['S2.chg.fieldMissing:unverified']);
add('N8', 'N', '전체 표본이 noFloor(값 비교 대상 0)', 'samples', C0([{ op: 'dropAll' }, { op: 'add', row: { faceId: FA, id: 'n1', presence: 'noFloor', noFloorReason: 'column', f: { 'logic.u': 1, 'logic.v': 1 } } }]), C0([{ op: 'dropAll' }, { op: 'add', row: { faceId: FA, id: 'n1', presence: 'noFloor', noFloorReason: 'column', f: { 'logic.u': 1, 'logic.v': 1 } } }]), 3, ['S6.target:nosample']);
add('N9a', 'N', 'noFloor 행이 좌표를 가짐(변경 후)', 'samples', C0(), C0([{ op: 'setField', id: 'cave0_2', name: 'coords.display', value: [0, 0, 0] }]), 2, ['S2.chg.noFloorHasCoords:unverified']);
add('N9b', 'N', 'noFloor 행이 좌표를 가짐(기준선)', 'samples', C0([{ op: 'setField', id: 'cave0_2', name: 'coords.display', value: [0, 0, 0] }]), C0(), 2, ['S2.base.noFloorHasCoords:incomparable']);
add('N10', 'N', '추가 ID(기준선에 없던 정상 행)는 기록만', 'samples', B0(), B0([{ op: 'add', row: { ...clone(REFS.B0.samples[0]), id: 'extra1' } }]), 0, ['S5.extras:pass']);
add('N10b', 'N', '추가 ID 에 NaN(자체 유효성은 판정)', 'samples', B0(), B0([{ op: 'add', row: { ...clone(REFS.B0.samples[0]), id: 'extra1', f: { ...clone(REFS.B0.samples[0].f), 'coords.display': ['NaN', 0, 0] } } }]), 1, ['S2.chg.nonFinite:fail']);
add('N10c', 'N', '추가 ID 가 중복', 'samples', B0(), B0([{ op: 'add', row: { ...clone(REFS.B0.samples[0]), id: 'extra1' } }, { op: 'add', row: { ...clone(REFS.B0.samples[0]), id: 'extra1' } }]), 1, ['S2.chg.dup:fail']);
add('N10d', 'N', '추가 ID 의 필드 누락(수집기 결함)', 'samples', B0(), B0([{ op: 'add', row: { ...clone(REFS.B0.samples[0]), id: 'extra1', f: {} } }]), 2, ['S2.chg.fieldMissing:unverified']);
add('N12', 'N', 'noFloor 사유가 column → mapAbsent(굴 지도 소실, 고정 조건 일치)', 'samples', C0(), C0([{ op: 'setFields', id: 'cave0_2', fields: {} }, { op: 'presence', id: 'cave0_2', to: 'noFloor', reason: 'mapAbsent' }]), 1, ['S5.noFloorReason:fail']);
add('N13', 'N', 'noFloor 사유 unknown(기존 원본에서 지도 존재 입증 불가)', 'samples', C0([{ op: 'presence', id: 'cave0_2', to: 'noFloor', reason: 'unknown' }]), C0(), 2, ['S5.noFloorReason.unconfirmed:incomparable']);
add('N14', 'N', 'noFloor 사유 mapIncomplete(지도 전개 중 관찰)', 'samples', C0(), C0([{ op: 'presence', id: 'cave0_2', to: 'noFloor', reason: 'mapIncomplete' }]), 2, ['S5.noFloorReason.unconfirmed:incomparable']);

// P 계열: presence 3×3 (고정 조건 일치 / 불일치)
const PS = ['present', 'noFloor', 'notCollected'];
const pexp = (pb, pc, fixedOk) => { if (!fixedOk) return 2; if (pb === 'notCollected' || pc === 'notCollected') return 2; if (pb === pc) return 0; return 1; };
for (const pb of PS) for (const pc of PS) for (const fixedOk of [true, false]) {
  const bo = pb === 'present' ? [] : [{ op: 'presence', id: ID1, to: pb }], co = (pc === 'present' ? [] : [{ op: 'presence', id: ID1, to: pc }]).concat(fixedOk ? [] : [{ op: 'fixed', key: 'seed', value: 9 }]);
  add(`P_${pb[0]}${pc[0]}_${fixedOk ? 'fix' : 'mis'}`, 'P', `presence ${pb} → ${pc} (고정 조건 ${fixedOk ? '일치' : '불일치'})`, 'samples', B0(bo), B0(co), pexp(pb, pc, fixedOk));
}
// 존재 상태 변화 + 행 소실의 독립 보존
add('P_lost', 'P', 'notCollected 행이 변경 후 소실(ID 소실은 presence 와 독립)', 'samples', B0([{ op: 'presence', id: ID1, to: 'notCollected' }]), B0([{ op: 'drop', ids: [ID1] }]), 1, ['S5.lost:fail']);

// F 계열: 좌표 필드 상태 3×3 (값 / 명시적 notCollected / 필드 누락)
const FS = ['value', 'marker', 'missing'];
for (const fb of FS) for (const fc of FS) {
  const mut = s => s === 'value' ? [] : s === 'marker' ? [{ op: 'markField', id: ID2, name: 'coords.display' }] : [{ op: 'delField', id: ID2, name: 'coords.display' }];
  const exp = (fb === 'value' && fc === 'value') ? 0 : 2;
  const has = fc === 'missing' ? ['S2.chg.fieldMissing:unverified'] : fb === 'missing' ? ['S2.base.fieldMissing:incomparable'] : (fb === 'marker' || fc === 'marker') ? ['S7.values.fieldIncomparable:incomparable'] : [];
  // 명시적 마커는 값 필드의 미수집(비교 불가)이고 존재 상태는 present 로 유지. 마커 위치가 필수 필드인 기준선은 스키마상 허용(마커는 값 자리 표현).
  add(`F_${fb}_${fc}`, 'F', `좌표 필드 ${fb} → ${fc}`, 'samples', B0(mut(fb)), B0(mut(fc)), exp, has);
}
add('F_diff', 'F', '좌표 필드 값이 다름(허용 밖)', 'samples', B0(), B0([{ op: 'setField', id: ID2, name: 'coords.canonical', value: [1, 2, 3] }]), 1, ['S7.values.mismatch:fail']);

// I 계열: 독립성(P1-3 외부 반례 + 복합 결함)
add('I1', 'I', '외부 반례 1: ID 1개 소실 + 남은 행의 좌표 필드 누락(기존 2 → 1)', 'samples', B0(), B0([{ op: 'drop', ids: [ID1] }, { op: 'delField', id: ID2, name: 'coords.display' }]), 1, ['S5.lost:fail', 'S2.chg.fieldMissing:unverified']);
add('I2', 'I', '외부 반례 2: 기준선 0개 → 변경 후 같은 ID 2개(기존 3 → 1)', 'samples', B0([{ op: 'dropAll' }]), B0([{ op: 'dropAll' }, { op: 'add', row: clone(REFS.B0.samples[0]) }, { op: 'add', row: clone(REFS.B0.samples[0]) }]), 1, ['S4.expected:nosample', 'S2.chg.dup:fail']);
add('I3', 'I', '기준선 0개 + 변경 후 수집 실패(3 > 2, 둘 다 보고)', 'samples', B0([{ op: 'dropAll' }]), B0([{ op: 'collection', status: 'error' }]), 3, ['S1.chg:unverified']);
add('I4', 'I', '기준선 수집 실패 + 변경 후 자체 중복(변경 후 쪽 독립 검사는 실행)', 'samples', B0([{ op: 'collection', status: 'error' }]), B0([{ op: 'dup', id: ID2 }]), 1, ['S1.base:unverified', 'S2.chg.dup:fail']);
add('I5', 'I', '기준선 중복 + 변경 후 그 외 ID 소실', 'samples', B0([{ op: 'dup', id: ID2 }]), B0([{ op: 'drop', ids: [ID1] }]), 1, ['S5.lost:fail', 'S2.base.dup:incomparable']);
add('I6', 'I', '기준선 NaN + 변경 후 소실', 'samples', B0([{ op: 'setField', id: ID2, name: 'coords.display', value: ['NaN', 0, 0] }]), B0([{ op: 'drop', ids: [ID1] }]), 1, ['S5.lost:fail']);
add('I7', 'I', '복합 결함: 소실 + 변경 후 NaN + notCollected + 필드 누락 + 값 변경 + 고정 조건 일치', 'samples', B0(), B0([{ op: 'drop', ids: [ID1] }, { op: 'setField', id: ID2, name: 'coords.display', value: ['NaN', 0, 0] }, { op: 'presence', id: 'cave2_2', to: 'notCollected' }, { op: 'delField', id: 'cave-2_-2', name: 'coords.canonical' }, { op: 'setField', id: 'feet', name: 'logic.h', value: 1 }]), 1, ['S5.lost:fail', 'S2.chg.nonFinite:fail', 'S5.presence.notCollected:incomparable', 'S2.chg.fieldMissing:unverified', 'S7.values.mismatch:fail']);
add('I8', 'I', '복합 결함이지만 실패가 없으면 2: notCollected + 필드 누락 + 고정 조건 일치', 'samples', B0(), B0([{ op: 'presence', id: 'cave2_2', to: 'notCollected' }, { op: 'delField', id: 'cave-2_-2', name: 'coords.canonical' }]), 2, ['S5.presence.notCollected:incomparable', 'S2.chg.fieldMissing:unverified'], ['S5.lost:fail']);
add('I9', 'I', '모두 단일 결함이 서로 덮지 않음: 소실 1 + 기준선 오염(중복) 2 + 변경 후 필드 누락 2', 'samples', B0([{ op: 'dup', id: ID2 }]), B0([{ op: 'drop', ids: [ID1] }, { op: 'delField', id: 'feet', name: 'coords.display' }]), 1, ['S5.lost:fail', 'S2.base.dup:incomparable', 'S2.chg.fieldMissing:unverified']);

// A 계열: 면(복합 키) 실제 구조
add('FA1', 'FA', '단일 면 계획 A → 단일 면 계획 B(활성 면이 바뀜, 같은 ID·viewUp)', 'samples', B0(), B0([{ op: 'allFaceTo', faceId: FB }, { op: 'scope', observedFaces: [FB], activeFace: FB }]), 2, ['S5.scope:incomparable', 'S3.fixed:incomparable'], ['S5.lost:fail']);
add('FA2', 'FA', '다중 면 계획 {A,B}: 면 A 행이 모두 소실, 면 B 의 같은 키만 남음', 'samples', multi('B0'), { ref: 'B0', ops: [{ op: 'cloneFace', from: FA, to: FB }, { op: 'dropFace', face: FA }, { op: 'scope', observedFaces: [FA, FB], activeFace: FA }] }, 1, ['S5.lost:fail']);
add('FA3', 'FA', '다중 면 계획 {A,B}: 활성 면만 A→B, 모든 행 존재', 'samples', multi('B0'), { ref: 'B0', ops: [{ op: 'cloneFace', from: FA, to: FB }, { op: 'scope', observedFaces: [FA, FB], activeFace: FB }] }, 2, ['S3.fixed:incomparable'], ['S5.lost:fail']);
add('FA4', 'FA', '다중 면 {A,B} → 활성 면 A 의 행 1개만 소실 + 활성 면 변경(독립 실패 보존)', 'samples', multi('B0'), { ref: 'B0', ops: [{ op: 'cloneFace', from: FA, to: FB }, { op: 'drop', ids: [ID1], face: FA }, { op: 'scope', observedFaces: [FA, FB], activeFace: FB }] }, 1, ['S5.lost:fail', 'S3.fixed:incomparable']);
add('FA5', 'FA', '다중 면 기준선 {A,B} → 단일 면 {B}(면 A 는 관찰 범위 밖)', 'samples', multi('B0'), { ref: 'B0', ops: [{ op: 'allFaceTo', faceId: FB }, { op: 'scope', observedFaces: [FB], activeFace: FA === FB ? FA : FB }] }, 2, ['S5.scope:incomparable'], ['S5.lost:fail']);
add('FA6', 'FA', '같은 ID 가 서로 다른 면에 있어도 복합 키라 중복이 아님', 'samples', multi('B0'), multi('B0'), 0, [], ['S2.chg.dup:fail']);
add('FA7', 'FA', '변경 후 일부 행의 faceId 미수집(소유 면 미확정): 그 ID 의 소실 판단 불가', 'samples', B0(), B0([{ op: 'face', id: ID1, faceId: null }]), 2, ['S2.chg.faceMissing:unverified', 'S5.unresolved:incomparable'], ['S5.lost:fail']);
add('FA8', 'FA', '변경 후 일부 행이 관찰 범위에 없는 면 소유(잘못된 소유 면)', 'samples', B0(), B0([{ op: 'face', id: ID1, faceId: '1,0,0' }]), 2, ['S2.chg.wrongOwner:unverified', 'S5.unresolved:incomparable'], ['S5.lost:fail']);
add('FA9', 'FA', '면 소유가 미확정이어도 다른 ID 의 실제 소실은 보존', 'samples', B0(), B0([{ op: 'face', id: ID1, faceId: null }, { op: 'drop', ids: [ID2] }]), 1, ['S5.lost:fail', 'S5.unresolved:incomparable']);
add('FA10', 'FA', '한쪽 활성 면 미수집(face notCollected)', 'samples', B0(), (() => { return B0([]); })(), 0);
C.pop();
{ const chg = clone(REFS.B0); chg.scope.activeFace = MARK('수집 실패'); C.push({ id: 'FA10', group: 'FA', desc: '변경 후 활성 면 미수집(면 동일성 확인 불가)', spec: 'samples', base: B0(), chgObs: chg, expectExit: 2, has: ['S3.fixed:incomparable'], hasNot: [] }); }
add('FA11', 'FA', '복합 키 + noFloor: 면 B 에서만 바닥→noFloor(다면 계획)', 'samples', { ref: 'C0', ops: [{ op: 'cloneFace', from: FA, to: FB }, { op: 'scope', observedFaces: [FA, FB], activeFace: FA }] }, { ref: 'C0', ops: [{ op: 'cloneFace', from: FA, to: FB }, { op: 'scope', observedFaces: [FA, FB], activeFace: FA }, { op: 'presence', id: ID1, face: FB, to: 'noFloor' }] }, 1, ['S5.presence.change:fail']);

// V 계열: 가시성 스키마(P1-1) — 실제 viewport 범위 밖 표본 포함
const outRow = REFS.C0.samples.find(r => r.presence === 'present' && r.vis && r.vis.inFrustum === false && r.vis.viewport[2] > 0);
const behind = (() => { for (const k of Object.keys(REFS)) { const r = REFS[k].samples.find(x => x.presence === 'present' && x.vis && x.vis.viewport[2] <= 0); if (r) return { ref: k, id: r.id }; } return null; })();
add('V1', 'V', '정상: 실제 T0 에서 viewport 가 [0,1] 밖인 표본(C0 다수)이 스키마를 통과', 'samples', C0(), C0(), 0, [], ['S2.chg.schema:unverified']);
if (behind) add('V2', 'V', `카메라 뒤(z≤0) 실제 표본 ${behind.ref}/${behind.id}가 정상`, 'samples', { ref: behind.ref }, { ref: behind.ref }, 0);
add('V3', 'V', 'geomOccluders 원본 센티널 −1 이 observation/1 에 그대로 들어옴', 'samples', B0(), B0([{ op: 'vis', id: ID2, name: 'geomOccluders', value: -1 }]), 2, ['S2.chg.schema:unverified']);
add('V4', 'V', 'geomOccluders 미측정 마커 vs 실제 0(구분)', 'samples', B0([{ op: 'vis', id: ID2, name: 'geomOccluders', value: { status: 'notMeasured', reason: 'x' } }]), B0([{ op: 'vis', id: ID2, name: 'geomOccluders', value: 0 }]), 0, [], [], '값 필드가 아니라 가시성 스키마만 검사: 둘 다 유효');
add('V5', 'V', 'inFrustum 이 viewport 재계산과 불일치', 'samples', B0(), B0([{ op: 'vis', id: ID2, name: 'inFrustum', value: false }]), 2, ['S2.chg.schema:unverified']);
add('V6', 'V', 'viewport 에 NaN', 'samples', B0(), B0([{ op: 'vis', id: ID2, name: 'viewport', value: ['NaN', 0.5, 1] }]), 1, ['S2.chg.nonFinite:fail']);
add('V7', 'V', 'meshDist 센티널 −1', 'samples', B0(), B0([{ op: 'vis', id: ID2, name: 'meshDist', value: -1 }]), 2, ['S2.chg.schema:unverified']);

// M 계열: 화면 메시 해시(A2-25). 합성 필드(localToWorld·subMeshRangesHash)는 계약 시험용 합성값이며 T0 증거가 아니다.
const ident = (tx) => [1, 0, 0, tx, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];
const SYN = (o, mut) => { const x = clone(o); x.chunks.forEach((c, i) => { c.f.localToWorld = ident(i); c.f.subMeshRangesHash = H.subMeshRangesHash([{ indexStart: 0, indexCount: 6, topology: 0, baseVertex: 0 }]); }); if (mut) mut(x); return x; };
const chunkCase = (id, desc, mutB, mutC, exp, has = [], spec = 'chunksNew') => C.push({ id, group: 'M', desc, spec, baseObs: SYN(REFS.B0, mutB), chgObs: SYN(REFS.B0, mutC), expectExit: exp, has, hasNot: [] });
const K0 = c => c.chunks[0];
chunkCase('M0', '정상: 합성 4필드 포함 같은 청크 144', null, null, 0);
chunkCase('M1', '정점 하나 변경(fullHash·vhash 다름)', null, x => { K0(x).f.fullHash = 'AAAAAAAAAAAAAAAA'; K0(x).f.vhash += 1; }, 1, ['S7.values.mismatch:fail']);
chunkCase('M2', 'vhash 만 같고 fullHash 다름(vhash 대체 금지)', null, x => { K0(x).f.fullHash = 'BBBBBBBBBBBBBBBB'; }, 1, ['S7.values.mismatch:fail']);
chunkCase('M3', '로컬 메시 같음, localToWorld 만 변경(fullHash 는 변환을 못 봄, vhash 다름)', null, x => { K0(x).f.localToWorld = ident(99); K0(x).f.vhash += 5; }, 1, ['S7.values.mismatch:fail']);
chunkCase('M4', '서브메시 구간만 변경', null, x => { K0(x).f.subMeshRangesHash = H.subMeshRangesHash([{ indexStart: 0, indexCount: 3, topology: 0, baseVertex: 0 }]); }, 1, ['S7.values.mismatch:fail']);
chunkCase('M5', '재질 순서·이름만 변경', null, x => { K0(x).f.materials = [...K0(x).f.materials].reverse().concat(['extra']); }, 1, ['S7.values.mismatch:fail']);
chunkCase('M6', '같은 키·같은 해시지만 다른 면(단일 면 계획)', null, x => { x.chunks.forEach(c => c.faceId = FB); x.scope = { ...x.scope, observedFaces: [FB], activeFace: FB }; }, 2, ['S5.scope:incomparable']);
chunkCase('M7', 'vhash 정합성 모순(네 요소 같은데 vhash 다름)', null, x => { K0(x).f.vhash += 1; }, 2, ['S7.vhashContradiction:unverified']);
chunkCase('M8', 'T0 기준선(localToWorld·subMeshRangesHash 미수집) vs 새 수집기: 새 필드는 비교 불가', x => { x.chunks.forEach(c => { c.f.localToWorld = MARK('T0'); c.f.subMeshRangesHash = MARK('T0'); }); }, null, 2, ['S7.values.fieldIncomparable:incomparable']);
chunkCase('M9', 'T0 기준선과 비교하되 T0 호환 필드 집합만 사용', x => { x.chunks.forEach(c => { c.f.localToWorld = MARK('T0'); c.f.subMeshRangesHash = MARK('T0'); }); }, null, 0, [], 'chunksT0');
chunkCase('M10', '청크 키 하나 소실', null, x => { x.chunks.shift(); }, 1, ['S5.lost:fail']);
chunkCase('M11', '미수집 vs 실패 공존: M8 형 + fullHash 변경', x => { x.chunks.forEach(c => { c.f.localToWorld = MARK('T0'); c.f.subMeshRangesHash = MARK('T0'); }); }, x => { K0(x).f.fullHash = 'CCCCCCCCCCCCCCCC'; }, 1, ['S7.values.mismatch:fail', 'S7.values.fieldIncomparable:incomparable']);

// ---- 실행 ----
function allow(caseId) { return caseId === 'R9a' ? (k, f) => k.endsWith('|c0_0') && f === 'coords.display' : null; }
const results = [];
for (const c of C) {
  const b = c.baseObs || build(c.base), g = c.chgObs || build(c.chg);
  const spec = E.SPEC[c.spec] || E.SPEC.samples;
  const r = E.compareTable(spec, b, g, { allow: allow(c.id) });
  const have = new Set(r.checks.map(x => `${x.id}:${x.status}`));
  const missingHas = c.has.filter(h => !have.has(h)), presentNot = c.hasNot.filter(h => have.has(h));
  results.push({ id: c.id, group: c.group, desc: c.desc, expect: c.expectExit, got: r.exit, ok: r.exit === c.expectExit && !missingHas.length && !presentNot.length, missingHas, presentNot, checks: r.checks.filter(x => x.status !== 'pass' && x.status !== 'notrun' || x.status === 'notrun').map(x => `${x.id}:${x.status}${x.n != null ? '(' + x.n + ')' : ''}`), note: c.note || '' });
}
// ---- 오버레이(실제 overlay.projected[]) ----
const ovRaw = s => rd(path.join(R2, 'captures', 'overlay', `r2b-${s}-overlay.json`));
for (const [id, state, mut, exp, desc] of [
  ['OV1', 'C0-natural-on', null, 0, '실제 C0 오버레이 46개 = present ID 46개'],
  ['OV2', 'C0-natural-on', o => { o.projected.push({ id: 'cave0_2', kind: 'cave-floor', px: 0, py: 0, inFrustum: false }); }, 2, 'C0 오버레이가 noFloor ID 를 포함(도구 오류)'],
  ['OV3', 'C0-natural-on', o => { o.projected = o.projected.slice(1); }, 2, 'C0 오버레이가 present ID 를 빠뜨림'],
  ['OV4', 'A-entrance-natural', null, 0, '실제 A 오버레이 51개'],
  ['OV5', 'B0-natural-on', o => { o.projected[3].py = o.height - o.projected[3].py; }, 2, '하단 원점으로 뒤집힌 py'],
]) {
  const obs = state === 'C0-natural-on' ? REFS.C0 : state === 'A-entrance-natural' ? REFS.A : REFS.B0; const ov = clone(ovRaw(state)); if (mut) mut(ov);
  const r = E.checkOverlay(obs, ov); results.push({ id, group: 'OV', desc, expect: exp, got: r.exit, ok: r.exit === exp, missingHas: [], presentNot: [], checks: r.checks.map(x => `${x.id}:${x.status}`), note: '' });
}
// ---- 변환기 적합성(A2-24 ⒟) ----
{ const good = E.checkConverterFace(REFS.B0); results.push({ id: 'CV1', group: 'CV', desc: '변환기가 T0 면을 법선 (0,0,−1)로 채움(viewUp 아님)', expect: 0, got: good.exit, ok: good.exit === 0, missingHas: [], presentNot: [], checks: [], note: '' });
  const bad = clone(REFS.B0); bad.scope.activeFace = '0,1,0'; bad.scope.observedFaces = ['0,1,0']; const rb = E.checkConverterFace(bad); results.push({ id: 'CV2', group: 'CV', desc: '변환기가 viewUp(0,1,0)을 face 로 복사', expect: 1, got: rb.exit, ok: rb.exit === 1, missingHas: [], presentNot: [], checks: rb.checks.map(x => `${x.id}:${x.status}`), note: '' }); }
module.exports = { results, REFS, C, build, clone, FA, FB };
if (require.main === module) {
  const bad = results.filter(r => !r.ok);
  fs.mkdirSync(path.join(outRoot, 'out'), { recursive: true }); fs.mkdirSync(path.join(outRoot, 'fixtures'), { recursive: true });
  fs.writeFileSync(path.join(outRoot, 'out', 'cases-samples-chunks.json'), JSON.stringify(results, null, 1));
  // 선언형 픽스처(변이 목록)를 보존: baseObs/chgObs 로 직접 만든 합성 케이스는 변이 요약만 기록
  fs.writeFileSync(path.join(outRoot, 'fixtures', 'cases-samples-chunks.json'), JSON.stringify(C.map(c => ({ id: c.id, group: c.group, desc: c.desc, spec: c.spec, base: c.base || '(합성: scripts/run-cases.js)', chg: c.chg || '(합성: scripts/run-cases.js)', expectExit: c.expectExit, mustHave: c.has, mustNotHave: c.hasNot })), null, 1));
  console.log(`표본·청크 케이스 ${results.length}개, 기대 불일치 ${bad.length}개`);
  for (const r of bad) console.log(`❌ ${r.id} ${r.desc}: 기대 ${r.expect} 실제 ${r.got} 누락[${r.missingHas}] 금지[${r.presentNot}] checks=${r.checks.join(' ')}`);
  process.exit(bad.length ? 1 : 0);
}
