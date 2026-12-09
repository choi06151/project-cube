# 둥근 모서리 연속 이동 구현 계획

> **작업 방식:** 현재 세션에서 순서대로 구현한다. 각 단계는 독립 검증 후 다음 단계로 진행한다.

**목표:** 확대 화면에서 모서리를 언덕처럼 걸어 내려가고, 팟 하는 면 교체 없이 인접 면으로 이어서 걷는다.

**구조:** 현재 `CrossEdge`가 면 가장자리에서 별도의 `SlotExplorer`를 만들고 이전 화면을 폐기하므로 순간이동한다. 둥근 깊이 데이터만으로는 확대 화면이 둥글어지지 않는다. 먼저 모서리 양쪽 면을 연속 표면 좌표로 샘플링하고, 같은 표면에서 걷기와 메시를 생성한다. 이어 플레이어와 카메라의 기준 방향을 곡면 법선에 따라 보간하고, 완료된 모서리에서는 `CrossEdge` 경로를 제거한다.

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

### Task 2: 연결된 표면 지면 메시와 걷기

**파일:** 수정 `DetailSurface.cs`, `DetailWorld.cs`, `FaceWalker.cs`, `SlotExplorer.cs`; 필요하면 새 `RoundedSurfaceView.cs`와 해당 메타.

**인터페이스:** 렌더·충돌은 같은 `RoundedSurface.Sample` 및 표면 높이 조회를 사용한다. 걷기 위치는 면 하나의 `_u/_v` 대신 면 정규화 위치와 현재 모서리 호 진행도를 가진다.

- [x] 메시·플레이어가 같은 `RoundedSurface` 위치를 사용하도록 연결.
- [x] 경계의 같은 좌표가 두 면에서 같은 둥근 점을 샘플하도록 로직 검사.
- [x] 발 반경이 모서리를 걸쳐도 경계까지 걸을 수 있도록 보행 판정 추가.
- [x] 모서리 좌표 전환이 남은 모서리 거리를 보존하며 큰 위치 검색을 하지 않도록 수정.
- [ ] Unity 게임 캡처를 열어 2면 전환을 확인하고 문제가 있으면 수정한다.

### Task 3: 플레이어/카메라 방향 연속화 및 구 경로 제거

**파일:** 수정 `WorldSelectView.cs`, `WorldSelectCamera.cs`, `SlotExplorer.cs`, `IntegratedCombatController.cs`.

- [ ] 기존 `TryTakeEdgeRequest`→`CrossEdge` 경로는 남아 있지만 경계에서 같은 표면 좌표로 인계하도록 고쳤다. explorer 생성/교체 제거는 시각 확인 후 다음 구조 단계로 남긴다.
- [x] 플레이어 위쪽과 카메라 up 축을 표면 법선에 맞춰 프레임 단위로 갱신한다.
- [ ] 체력·무기·적 배치가 경사 이동 중 유지되는지 통합 장면에서 확인한다.
- [ ] Unity 화면에서 모서리를 내려가는 동안 좌표, 지형, 카메라가 연속인지 캡처로 확인한다.

### Task 4: 회귀 검사와 문서 갱신

**파일:** `production/state.md`, `tools/required-tests.txt` (핵심 계산 케이스 누락 시).

- [x] `check-view-compile.ps1` 실행.
- [x] `verify.ps1 -Batch` 실행, 결과 XML과 exit code 기록. exit=0, 239/239 PASS, `production/evidence/20261209-182139-project/results.xml`.
- [ ] Unity 콘솔 오류 전후 비교 및 실제 화면 증거 열어 확인.
- [x] 제한(꼭짓점, 동굴, 아랫면 등)을 미검증으로 명시하고 Notion 현황 갱신: https://app.notion.com/p/431e0826c84c812db9d3f6da5403e456?pvs=204.

**Ruling:** 현 구조의 면별 지형 메시를 유지한다. 정확한 둥근 경계에서 같은 월드 위치로 면 차트를 넘기고 카메라를 보간하면 튀는 위치 변경을 제거하면서 기존 스트리밍·전투 연결을 보존할 수 있다. explorer 자체 교체는 남아 있어 화면에서 잔여 튐이 보이면 단일 explorer + 이웃 면 동시 렌더 구조로 확장한다. 비용: 메쉬 교체나 방향 회전이 화면에서 끊겨 보이면 이 판단을 재검토한다.

