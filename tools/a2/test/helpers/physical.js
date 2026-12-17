// 테스트 보조: 충돌·단면 합성 입력(실제 Unity 수집이 아님). 기본 실행 기록은 픽스처의 collisionBaseRun·cutawayBaseRun.
'use strict';
const fs = require('node:fs');
const path = require('node:path');
const crypto = require('node:crypto');
const FX = JSON.parse(fs.readFileSync(path.join(__dirname, '../../fixtures/a1/collision-cutaway-fixtures.json'), 'utf8'));
const FINAL = JSON.parse(fs.readFileSync(path.join(__dirname, '../../fixtures/a1/collision-final-a1.json'), 'utf8'));
const clone = (o) => JSON.parse(JSON.stringify(o));
const trace = (n, f) => Array.from({ length: n }, (_, i) => f(i));
const stuck = (i) => ({ frame: i, caveChanged: true, jobActive: false, pending: 0, sigMinus1: 0, streamRemaining: 0 });
// r1: G7 빌드 인자(full·low·undergroundArg)는 수집 행의 필수 필드다(정본 §5.7.1 G7). 픽스처 JSON 은 보존하고 기본 실행 기록에만 더한다.
// r2(P1-A): 게임의 CollisionChunk.Full 은 bool, Low 는 int 다(DetailWorld.Collision.cs). 지하 경로(UpdateCollision underground=true)는 full=true, low=max(0, ...)>=0 이고
// 지상 경로(underground=false)는 full=false, low=-1 이다. 픽스처 기본(args.underground=true)은 지하 경로이므로 low=0 을 쓴다(유효한 다른 지하 값 예: 16 = 8*Refine(2)).
const CAVE_LOW = 0, CAVE_LOW_OTHER = 16, SURFACE_LOW = -1;
// r3(P2-1): 수집기 파일 SHA-256 은 64자리 16진수다. 픽스처 JSON(A1 원본)의 'sha-A' 는 보존하고 합성 실행 기록에서만 결정적인 유효 값으로 바꾼다.
const SHA_A = crypto.createHash('sha256').update('cube-a2-synthetic-collector-A').digest('hex');
const SHA_B = crypto.createHash('sha256').update('cube-a2-synthetic-collector-B').digest('hex');
const colRun = (mut) => { const r = clone(FX.collisionBaseRun); r.collector = { sha: SHA_A }; r.rows.forEach((x) => { x.full = true; x.low = CAVE_LOW; x.undergroundArg = true; }); if (mut) mut(r); return r; };
/** 지상 경로 합성 기록: args.underground=false, full=false, low=-1, undergroundArg=false. 키는 지상 반경 2(5x5) 중 일부를 예상 키 집합으로 쓴다. */
const surfRun = (mut) => {
  const r = colRun(); r.args.underground = false; r.expected.underground = false;
  r.rows.forEach((x) => { x.full = false; x.low = SURFACE_LOW; x.undergroundArg = false; });
  if (mut) mut(r); return r;
};
const cutRun = (mut) => { const r = clone(FX.cutawayBaseRun); if (mut) mut(r); return r; };
const reps = (n, mutLast) => Array.from({ length: n }, (_, i) => colRun(i === n - 1 && mutLast ? mutLast : null));
/** 픽스처에 문자열로 저장된 변이를 함수로 되살린다. 저장소의 검토된 테스트 데이터만 평가한다. */
const fromSrc = (src) => (src ? new Function('clone', 'trace', 'stuck', `return (${src});`)(clone, trace, stuck) : null);
// 기준선 P0 케이스(A1 픽스처 JSON 은 CB 변이를 보존하지 않아 정본 §3.4.1 P0 B1~B8 에서 다시 정의한다. 기대값은 JSON 의 expectExit·mustHave)
const CB_MUT = {
  CB0: [null, null], CB1: [null, (r) => { r.rows[2].meshLocalHash = 'DEADBEEFDEADBEEF'; }], CB2: [null, null, 2],
  CB3: [(r) => { r.args.underground = false; }, null], CB4: [(r) => { r.access = { ok: false, errors: ['_collisionRoot null'] }; }, null],
  CB5: [(r) => { r.clearPost.countAfterClear = 4; }, null], CB6: [(r) => { r.updateReturned = false; }, null],
  CB7: [(r) => { r.rows.pop(); r.counts = { chunkCount: 8, buildsDelta: 8, registryCount: 8 }; }, null], CB8: [(r) => { r.counts.chunkCount = 8; }, null],
  CB9: [(r) => { r.rows[0].count = 2; }, null], CB10: [(r) => { r.rows[1].hasCollider = false; }, null], CB11: [(r) => { r.rows[1].sharedMesh = 'null'; }, null],
  CB12: [(r) => { r.rows[1].vertexCount = 0; r.rows[1].indexCount = 0; }, null], CB13: [(r) => { r.rows[1].readable = false; }, null],
};
module.exports = { SHA_A, SHA_B, FX, FINAL, clone, trace, stuck, CAVE_LOW, CAVE_LOW_OTHER, SURFACE_LOW, surfRun, colRun, cutRun, reps, fromSrc, CB_MUT };
