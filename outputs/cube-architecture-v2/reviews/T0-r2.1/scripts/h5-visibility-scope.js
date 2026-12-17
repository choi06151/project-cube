// T0 r2.1 P2: H5 가시성 판정 범위(7개 개념 분리)와 월드 단위 교차 검증. r2 원본 스냅샷을 읽기만 한다.
'use strict';
const fs = require('fs'), path = require('path');
const R2 = path.join(__dirname, '..', '..', '20261217-094105-T0-r2', 'raw');
const OUT = path.join(__dirname, '..', 'out'); fs.mkdirSync(OUT, { recursive: true });
const load = f => JSON.parse(fs.readFileSync(path.join(R2, f), 'utf8').replace(/^﻿/, ''));
const r3 = x => Math.round(x * 1000) / 1000;
const states = fs.readdirSync(R2).filter(f => /^r2b-.*-(before|after)\.json$/.test(f)).sort();
const rows = [];
let unit = { samples: 0, stepYMin: Infinity, stepYMax: -Infinity, meshDistH1Mismatch: 0, gridSpacing: [] };
for (const f of states) {
  const j = load(f);
  const S = j.samples; const n = S.length;
  const c = { file: f, label: j.label, samples: n };
  c.logicalSamples = S.filter(s => s.logic).length;
  c.chunkMeshExists = S.filter(s => s.chunkExists).length;
  c.onMesh_dist0 = S.filter(s => s.meshDist === 0).length;
  c.nearMesh_dist_le_0p5 = S.filter(s => s.meshDist <= 0.5).length;
  c.maxMeshDist = r3(Math.max(...S.map(s => s.meshDist)));
  c.inFrustum = S.filter(s => s.inFrustum).length;
  c.geomUnoccluded_all = S.filter(s => s.geomOccluders === 0).length;
  c.geomUnoccluded_andInFrustum = S.filter(s => s.inFrustum && s.geomOccluders === 0).length;
  c.geomOccludedBut_inFrustum = S.filter(s => s.inFrustum && s.geomOccluders > 0).length;
  const P = j.props || [];
  c.props = P.length; c.propsActive = P.filter(p => p.active).length; c.propsRendererEnabled = P.filter(p => p.rendererEnabled).length; c.propsIsVisible = P.filter(p => p.visible).length;
  const feet = S.find(s => s.id === 'feet'); c.feet = feet ? { meshDist: feet.meshDist, geomOccluders: feet.geomOccluders, inFrustum: feet.inFrustum } : null;
  c.heroRenderers = (j.hero && j.hero.renderers || []).map(r => ({ name: r.name, enabled: r.enabled, isVisible: r.visible }));
  rows.push(c);
  for (const s of S) { if (!s.world || !s.worldH1) continue; unit.samples++; const dy = s.worldH1[1] - s.world[1]; unit.stepYMin = Math.min(unit.stepYMin, dy); unit.stepYMax = Math.max(unit.stepYMax, dy); if (Math.abs(Math.abs(s.meshDistH1 - s.meshDist) - 0.5) > 1e-3 && s.meshDist === 0 && s.meshDistH1 !== 0.5) unit.meshDistH1Mismatch++; }
}
// 표면 격자 인접 간격(월드 단위 / 논리 u·v 단위): B0 자연 ON
const b0 = load('r2b-B0-natural-on-before.json'); const grid = b0.samples.filter(s => /^g/i.test(s.id) || s.kind === 'surface-grid' || /surface/i.test(s.kind));
const kinds = [...new Set(b0.samples.map(s => s.kind))];
const pairs = []; const by = new Map(grid.map(s => [s.id, s]));
for (const a of grid) for (const b of grid) if (a !== b && Math.abs(a.logic.u - b.logic.u) > 0 && a.logic.v === b.logic.v && Math.abs(a.logic.u - b.logic.u) <= 4) pairs.push({ du: Math.abs(a.logic.u - b.logic.u), dWorldX: Math.abs(a.world[0] - b.world[0]) });
const ratio = [...new Set(pairs.map(p => r3(p.dWorldX / p.du)))];
// 소스 상수 대조
const slot = fs.readFileSync(path.join(__dirname, '..', '..', '..', '..', 'Assets', 'Game', 'Runtime', 'World', 'SlotScale.cs'), 'utf8');
const refine = +/DetailRefine\s*=\s*(\d+)/.exec(slot)[1], blockExpr = /BlockSize\s*=\s*([^;]+);/.exec(slot)[1];
const out = {
  concepts: ['1 논리 표본 존재(logic 필드)', '2 실제 청크 메시 존재(chunkExists)', '3 메시-표본 거리(meshDist, 월드 유닛)', '4 카메라 화면 범위(inFrustum, WorldToViewportPoint 기준)', '5 기하학적 가림 수(geomOccluders, 카메라→표본 선분과 청크 메시 삼각형 교차; 셰이더 가림 제거·투명·다른 카메라는 반영하지 않음)', '6 렌더러 활성·isVisible(소품·영웅만; isVisible 은 에디터 Scene 뷰 등 어떤 카메라에서든 보이면 true)', '7 최종 게임 화면에서 식별(자동 측정 없음; 캡처를 사람이 열어 확인한 범위만)'],
  note: '이 표의 어떤 개수도 "최종 화면에서 보이는 표본 수"가 아니다. 4·5·6 은 서로 다른 질문이며 AND 로 합쳐도 7 의 대용이 되지 않는다(셰이더 가림 제거·반투명·다른 카메라 때문).',
  perState: rows,
  unitCheck: { sourceConstants: { DetailRefine: refine, BlockSize: blockExpr.trim(), blockSizeWorldUnits: 1 / refine }, samplesChecked: unit.samples, worldYStepBetween_h_and_hPlus1: { min: r3(unit.stepYMin), max: r3(unit.stepYMax) }, kindsInB0: kinds, horizontalWorldPerLogicalU: ratio, interpretation: '논리 h 한 칸 = 월드 Y 0.5, 논리 u/v 한 칸 = 월드 X/Z 0.5. 1 월드 유닛 = 2 칸.' },
};
fs.writeFileSync(path.join(OUT, 'h5-visibility-scope.json'), JSON.stringify(out, null, 1));
console.log(JSON.stringify(out.unitCheck, null, 1));
for (const r of rows.filter(r => /B0|B1|A-|C0/.test(r.file) && /before/.test(r.file))) console.log(r.file, JSON.stringify({ samples: r.samples, onMesh: r.onMesh_dist0, maxMeshDist: r.maxMeshDist, inFrustum: r.inFrustum, unocc_all: r.geomUnoccluded_all, unocc_inFrustum: r.geomUnoccluded_andInFrustum, props: r.props, propsIsVisible: r.propsIsVisible, feet: r.feet }));
