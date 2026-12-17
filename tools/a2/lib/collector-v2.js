// 실제 Unity 수집기(tools/collectors)의 원시 출력 → A2 판정기 입력 연결(T1 전, HO-22~27). 게임 런타임과 무관한 검증 도구다.
//  · collision-raw/1 (collision-collector.cs) → judgeCollisionBaseline/judgeCollisionChanged 의 실행 기록(run)
//  · screen-raw/2 (screen-collector.cs, T0 r2 10-snapshot.cs 확장) → observation/1 (source.kind = collector-v2)
// 원본에 없는 값을 임의로 채우지 않는다. 변환기는 입력을 바꾸지 않는다(읽기 전용).
'use strict';
const fs = require('node:fs');
const crypto = require('node:crypto');
const { convertText, FACE } = require('./convert.js');

const readText = (file) => fs.readFileSync(file, 'utf8').replace(/^﻿/, '');
const readJson = (file) => JSON.parse(readText(file));
const sha256File = (file) => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const isObj = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);

/** collision-raw/1(mode=force) → 판정기 실행 기록. 판정기가 읽는 필드만 옮기고 값은 그대로 둔다. */
function collisionRunFromRaw(raw) {
  if (!isObj(raw) || raw.schema !== 'collision-raw/1') throw new Error('collision-raw/1 이 아님');
  if (raw.mode !== 'force') throw new Error(`mode=${raw.mode}: 강제 수집 기록이 아님`);
  const run = {
    collector: { sha: raw.collector && raw.collector.sha },
    access: raw.access, args: raw.args, expected: raw.expected, world: { matchesExpected: raw.world && raw.world.matchesExpected },
    clearPost: { countAfterClear: raw.clearPost && raw.clearPost.countAfterClear }, updateReturned: raw.updateReturned,
    counts: raw.counts, rows: raw.rows,
  };
  return run;
}

const SOURCE_KIND = 'collector-v2';
/** screen-raw/2 → observation/1. T0 r2 변환기를 그대로 쓰고(의미 보존) 새 필드와 수집된 면 정보만 덧붙인다. */
function screenObservationFromRaw(raw, fileName, fileBytes) {
  if (!isObj(raw) || raw.schema !== 'screen-raw/2') throw new Error('screen-raw/2 가 아님');
  const obs = convertText(JSON.stringify(raw), fileName, 't0-r2');
  if (obs.collection.status !== 'ok') return obs;
  obs.source = { kind: SOURCE_KIND, files: [fileName], sha256: [crypto.createHash('sha256').update(fileBytes).digest('hex')] };
  obs.collector = raw.collector;
  const normal = String(raw.explorer.faceNormal).split(',').map(Number);
  if (normal.length !== 3 || normal.some((x) => !Number.isInteger(x))) throw new Error(`faceNormal 형식 오류: ${raw.explorer.faceNormal}`);
  if (normal.join(',') !== FACE) throw new Error(`변환기는 T0 와 같은 면(${FACE})의 FaceSlots 번호만 안다: ${normal.join(',')}`);
  // 법선은 수집(공개 속성 SlotExplorer.FaceNormal), 번호(index)는 T0 변환기와 같은 대응(0,0,-1)→4. viewUp 은 faceUp 복사(기록용)
  obs.face = { normal, index: 4, source: 'collected', evidence: ['SlotExplorer.FaceNormal(공개 속성) 읽기'], viewUp: raw.explorer.faceUp };
  obs.scope = { mode: 'single', observedFaces: [normal.join(',')], activeFace: normal.join(',') };
  const mark = (reason) => ({ status: 'notCollected', reason });
  raw.chunks.forEach((c, i) => {
    const f = obs.chunks[i].f;
    if (obs.chunks[i].id !== c.key) throw new Error(`청크 순서 불일치: ${obs.chunks[i].id} ≠ ${c.key}`);
    f.localToWorld = Array.isArray(c.localToWorld) ? c.localToWorld : mark('청크 오브젝트 없음');
    f.subMeshRangesHash = typeof c.subMeshRangesHash === 'string' ? c.subMeshRangesHash : mark('청크 메시 없음');
  });
  return obs;
}

module.exports = { collisionRunFromRaw, screenObservationFromRaw, readJson, readText, sha256File, SOURCE_KIND };
