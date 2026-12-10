# 둥근 모서리 연속 이동 구현 계획

> **작업 방식:** 현재 세션에서 순서대로 구현한다. 각 단계는 독립 검증 후 다음 단계로 진행한다.

**목표:** 확대 화면에서 모서리를 언덕처럼 걸어 내려가고, 팟 하는 면 교체 없이 인접 면으로 이어서 걷는다.

**구조:** 기존 `CrossEdge`는 넓은 모서리 띠 안에서 막히기만 하면 다른 면용 `SlotExplorer`를 만들고 기존 것을 폐기한다. 좌표를 이어도 이 교체가 남아 있어 사용자가 팟 하는 전환을 본다. 모서리 띠는 이웃 면을 미리 만드는 데만 쓰고, 실제 면 좌표 전환은 경계에 닿았을 때 같은 `SlotExplorer` 안에서 한다. 현재 면과 인접 면의 상세 메시를 동시에 띄워 동일한 `RoundedSurface` 좌표를 공유하며, 플레이어와 카메라는 그 법선을 따라간다.

**기술:** Unity C#, URP 메시, 기존 `TerrainField`·`DetailSurface`·`FaceWalker`·`SlotExplorer`·`WorldSelectCamera`.

**기준:** 기존 감독 승인(2026-12-09) — 둥근 월드/실제 둥근 모서리, 동물의 숲처럼 내리막으로 인접 면 연결. `production/state.md` §27.

## 공통 제약

- `AGENTS.md` 규칙을 따른다. 시각 동작은 실제 게임 캡처를 열어 확인한다.
- Unity 장면과 에디터는 한 번에 한 작업만 사용한다.
- 숫자로 판정되는 모서리 좌표/높이 매핑은 테스트 우선. 시각 연출은 플레이 화면 확인 우선.
- 기존 낙하 입력 잠금은 낙하 중 이동을 막되, 연결된 둥근 표면의 정상적인 하강 이동을 막지 않도록 조정한다.
- `verify.ps1 -Batch`가 PASS가 아니면 전체 완료로 보고하지 않는다.

## 검토할 입력 및 고장 조건

1. 각 12개 모서리 방향, 특히 윗면→옆면 및 아랫면→옆면의 좌표 연속성 — 표면 샘플러 테스트.
2. 둥근 띠에서 높이 차가 큰 시드/배치 — 표면 연속성 및 실제 걷기 재현.
3. 모서리 근처 꼭짓점에서 두 축을 동시에 이동 — 꼭짓점 단계에서 별도 검증하고 미지원이면 제한을 기록.
4. Q/E 카메라 공전 중 모서리 접근 — Unity 플레이 확인.
5. 동굴/나무/전투 오브젝트의 모서리 띠 교차 — 기존 세부 월드 기능의 영향 확인.

---

### Task 1: 인접 면 연속 표면 샘플러

**파일:** 새 `Assets/Game/Runtime/World/RoundedSurface.cs`; 수정 `FaceFrame.cs`가 필요할 때만; 새 `RoundedSurfaceTests.cs`.

**인터페이스:** `RoundedSurface(TerrainField terrain, CubePlacement placement, int refine)`; `Sample(Int3 faceNormal, float u, float v) -> RoundedSurfacePoint`, 여기서 점은 월드 위치와 단위 표면 법선을 제공한다. 엣지로부터의 둥근 거리와 두 면 사이 호 좌표는 `TerrainField.EdgeRadius`를 기준으로 정한다.

- [x] 양쪽 면의 엣지 호 좌표가 같은 월드 위치를 내는 실패 테스트 작성.
- [x] 12개 모서리 방향의 법선/위치 연속성 기대값을 고정한다.
- [x] 로직 dotnet 테스트로 컴파일 실패를 확인한다: `production/evidence/20261209-173344-logic-rounded-surface-red`.
- [x] 면 좌표를 둥근 큐브 표면 좌표로 바꾸는 샘플러 구현.
- [x] FAIL→PASS를 확인: dotnet 235/235, `production/evidence/20261209-173432-logic-rounded-surface-green`.

### Task 2: 경계에서만 면 좌표를 넘기는 보행 판정

**파일:** 수정 `FaceCrossing.cs`, `SlotExplorer.cs`, `FaceCrossingTests.cs`, `tools/required-tests.txt`.

**인터페이스:** 렌더·충돌은 같은 `RoundedSurface.Sample` 및 표면 높이 조회를 사용한다. 걷기 위치는 면 하나의 `_u/_v` 대신 면 정규화 위치와 현재 모서리 호 진행도를 가진다.

- [x] `FaceCrossingTests.FaceCrossing_OnlyChangesFaceWithinOneBlockOfTheBoundary` 추가. 경계 120칸 전은 false, 1칸 이내는 true.
- [x] 빨강 확인: `production/evidence/20261210-093618-logic-rounded-edge-boundary-red` (정의되지 않은 `IsAtBoundary`, 3 컴파일 오류).
- [x] `FaceCrossing.IsAtBoundary(FaceFrame, Int3, float, float, float, float)`를 추가하고 `SlotExplorer.DetectEdgePush`가 사용하도록 했다. 120칸 띠는 선행 로딩에만 사용한다.
- [x] logic PASS 240/240, `production/evidence/20261210-093643-logic-rounded-edge-boundary-green`.
- [x] 경계에서 같은 좌표를 샘플하는 `RoundedSurfaceTests.FaceCrossing_MapsPlayerToTheSameRoundedEdgePoint` 검사.
- [x] 발 반경이 모서리에 걸쳐도 경계까지 설 수 있는 `FaceWalker.TryStandAtFaceBoundary` 판정.

### Task 3: 인접 면 미리 렌더링 및 동일 탐험자 유지

**파일:** 수정 `SlotExplorer.cs`, `WorldSelectView.cs`, `IntegratedCombatController.cs`.

- [x] 현재 면과 이동 방향의 이웃 면을 한 `SlotExplorer`의 `FaceContext`로 보유한다. 120칸 선행 띠에서 생성하고 주변 청크를 미리 만든다.
- [x] 활성 면과 인접한 면의 상세 지면을 동시에 보인다. 같은 `RoundedSurface` 변환으로 경계 지점이 이어진다.
- [x] `SlotExplorer.TryChangeFace`가 새 탐험자를 만들지 않고 활성 face context·좌표만 바꾼다. 도착 지면에 설 수 없으면 기존 면에 남는다.
- [x] `WorldSelectView`에서 explorer 생성·교체·성공 후 1.5초 대기를 제거했다. 전투 확장은 동일 explorer일 때 캐릭터를 재생성하지 않는다.
- [x] 통합 전투 입력을 현재 면 접선 좌표(u,v)에 투영하도록 수정했다. 이전 x/z 투영은 윗면에서만 맞았다.
- [ ] 카메라 yaw·표면 법선·플레이어 위치 및 미리 렌더된 이웃 메시가 실제 플레이에서 연속인지 확인한다.
- [ ] 체력·무기·적 상호작용이 경사 이동 중 유지되는지 통합 장면에서 확인한다.

### Task 4: 회귀 검사와 문서 갱신

**파일:** `production/state.md`, `tools/required-tests.txt`.

- [x] `check-view-compile.ps1` 실행.
- [ ] 이 수정 뒤 `verify.ps1 -Batch` 실행, 결과 XML과 종료 코드를 기록한다.
- [ ] Unity 콘솔 오류 전후 비교 및 실제 화면 증거 열어 확인.
- [x] 제한(꼭짓점, 동굴, 아랫면 등)을 미검증으로 명시하고 Notion 현황 갱신: https://app.notion.com/p/431e0826c84c812db9d3f6da5403e456?pvs=204.

**Ruling (2026-12-10):** `CrossEdge`가 explorer를 바꿔 끼우는 경로를 제거한다. 현재 face와 인접 face를 같은 탐험자 안에서 관리하고, 캐릭터 중심이 경계 1 상세 블록 안에 온 뒤에만 좌표계를 넘긴다. 120 상세 블록은 이웃 지형 선행 로딩에만 사용한다. 꼭짓점의 두 축 동시 교차와 동굴 뒷면은 이 작업의 검증 범위 밖이다.

### Reopened after director feedback (2026-12-10)

- The same-explorer face handoff still does not satisfy the goal: the director reports a pop to another point instead of walking downhill.
- A temporary boundary-support probe found no standable handoff points on the sampled top-to-east edge using the current face height columns. A rounded-coordinate voxel resampling experiment restored candidates, but broke 27 existing logic tests; that experiment and its temporary test were reverted.
- A follow-up probe found up to 6 detailed blocks of ground-height difference at otherwise standable handoffs. This can still look like a snap/drop.
- Reopened requirement: build a curved surface support sampler that preserves the canonical voxel/rotation/mountain/cave contracts, then move over the seam by continuous surface coordinates. Do not mark Tasks 2–4 complete until this passes existing tests and a Unity Play capture visibly shows a walk across the curve.
- Evidence for the stopped investigation is recorded in `production/state.md` §34. Unity MCP was disconnected (0 instances), so the current Play behavior and console are unverified.


### Resolution (2026-12-10)

- Root cause: face voxel column heights are a flat projection of the rounded body and collapse inside the edge band (radius `EdgeRadius`×refine); the rendered mesh already shares `GroundPoint` across faces. Walk rules (max drop 6) judged the projected columns.
- Fix: inside the band, walk on the rendered surface (feet = column height, offset 0) without step rules; hand off via `EdgeHandoff.TryResolve` onto the same ground point. Details and evidence: `production/state.md` §34 "해결".
- Remaining: band-entry can be blocked by rock cliffs; vertex, bottom face, Q/E during crossing, combat in band unverified.
