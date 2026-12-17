# R2-1 — 실제 생성 소품의 접지 측정(변경 전 ↔ 변경 후)

## 이 폴더가 말하는 것과 말하지 않는 것
- **2회차 864행(`production/evidence/20261217-1900-T1-r2/r1-2-h2h3/`, `Probe.cs` 159~168행)은 "합성 높이 오프셋 검증"이다.** 테스트 코드가 e=0·0.12·0.3·0.7 오프셋을 `GridPosition`/`WorldPosition`에 넣어 본 **계산 검증**이며, 게임이 실제로 만든 소품 메시를 본 것이 아니다. 이 결과(수용됨)는 그대로 둔다.
- **이 폴더(3회차)는 "실제 생성 소품 측정"이다.** 게임의 실제 `DetailWorld.AddDecoration`을 호출해 생성된 **실제 정점**을 읽었다. 둘은 서로의 대체 증거가 아니다.

## 실제 배치 경로(현재 소스 확인, 목표 구조 아님)
| 항목 | 현재 구현(파일:행) |
|---|---|
| 소품 생성 | `DetailWorld.AddDecoration`(`DetailWorld.cs:1679`). 호출: 일반 열 `AddColumn`(:1589), 면 가장자리 곡면 띠 `AddBandColumn`(:1366). 소품은 **구획 메시의 일부로 구워진다**(별도 Transform·GameObject 없음) |
| 기준 열 높이 | `TryFootprintGround`(:1787): 발자국 5점(PropScale 범위)의 **가장 낮은 지면**에 놓고, 최고−최저가 `Refine`(=2) 초과면 소품을 놓지 않는다(주석: 높은 쪽에 살짝 묻힘은 의도) |
| 좌표 변환 | 상자 중심 = `ToPosition(u+du·PropScale, ground+up·PropScale, v+dv·PropScale)`, 기저 `BasisAt`(곡면 법선). `AddBox`는 **아랫면을 만들지 않는다**(`MeshBuilder.AddBox`) → 실제 밑면은 옆면 아래 가장자리 |
| 침하 열 | `AddDecoration`은 `IsSunkAt(u,v)`면 즉시 반환(입구 구덩이에 소품 금지). 그래서 `sunk≠0`이어도 `IsSunkAt`이 거짓인 열(침하량 1 등)만 소품을 갖는다 |
| 경계 밖 | 열 순회는 [0,W) 안. 소품이 PropScale만큼 퍼져 `u+PropScale>W`인 소품만 경계 너머로 걸친다(경계 밖에서 시작하는 소품은 없음) |
| 화면/물리 | 화면 청크는 `_collisionMode=false` → `GridPosition`(T1 변경 지점). 충돌 모드 빌드는 소품 빌보드를 넣지 않고 Boulder 상자만 `WorldPosition`으로 넣는다(`AddBoulderCollision`) — 이번 측정은 **화면 경로** |

## 방법 (`scripts/prop-probe.cs`, 읽기 전용, 게임 코드·훅 무변경)
- 격리 복사본(`%LOCALAPPDATA%\cube-t1r3\UnityPluginTest-T1r3`): T1 직전 `DetailSurface.cs`/`DetailWorld.cs`(SHA `57157282…`/`f6ee6460…`, T1 r1 `pre/*.orig`) ↔ 현재 T1(`6ad9833d…`/`78552940…`). 같은 복사본에서 두 파일만 바꾸고 재컴파일(콘솔 오류 0). 나머지 Assets·ProjectSettings·`tools/collectors`는 본 프로젝트와 바이트 동일(복사 전 `robocopy /L` 차이 목록으로 확인). 고의 오연결·호출 계수 계측이 남은 기존 `cube-t1fx` 복사본은 **쓰지 않았다**(그 복사본의 두 런타임 파일은 T1 직전도 T1 후도 아님: `b35a16f6…`/`c45dad81…`).
- 같은 시드 1900592945·슬롯 6·면 법선 (0,0,−1)·초기 배치(회전 없음)에서 Play 재시작 → 복원 → 안정(`stable && grounded`) 후 **얼굴 전체 열(W=2376, Refine=2 간격, 1,411,344열)** 에 대해 `AddBandColumn`/`AddColumn`의 AddDecoration 호출 전 조건(바위 높이·나무 둥치·바닥 한계·수심)을 복제해 `AddDecoration`을 리플렉션 호출, **새 `MeshBuilder`**(게임의 `_builder`와 별개)에 쌓인 정점을 읽었다. 복제한 조건과 실제 `AddColumn`의 차이는 "어느 열을 고르느냐"에만 영향을 주며, 고른 열에서 만들어지는 정점은 실제 함수의 출력이다.
- 안정적 키: `(면 법선, u, v)`. 런타임 인스턴스 ID는 쓰지 않았다. 대응 38,392 / 38,392, 한쪽에만 있는 소품 0.
- 간격 정의: 소품 발자국 중심 `(u+PS/2, v+PS/2)`의 지면 기준점 `T=ToPosition(·, ground, ·)`, 법선 `n=BasisAt(·).Up`; 소품 정점마다 `dot(p−T, n)/BlockSize`(블록 단위), **최소값 = 실제 밑면 간격 `minGap`**, 최대값 `maxGap`. 곡면 띠에서는 단일 평면 근사라 작은 오차가 섞일 수 있다(전/후 비교는 같은 정의라 영향 없음). 정점 전체의 FNV-1a 비트 해시 `vhash`.

## 결과 (`props-analysis.md`, 원본 `props-before.jsonl`·`props-after.jsonl`)
- **전/후 `vhash` 불일치 0 / 38,392, 정점 수·재질 구성·기준점 T·`minGap` 불일치 0, 최대 |Δ minGap| = 0.** 저장 필드와 정점 해시(`vhash`, 순차 FNV) 일치, ΔminGap=0. **원시 정점 배열은 저장하지 않아(verts 0건) 개별 정점의 비트 동일성은 직접 입증하지 않았다**(3회차 외부 검토 R3-2).
- 조건별 확보(관찰된 부재는 명시): 안쪽 일반 38,321 · 경계 인접(PropScale 이내) 48 · 경계 걸침 40 · 침하량≠0 열 16 · 침하 인접(발자국 끝 열 침하≠0) 17 · 발자국 높이차>0 11,177 · 곡면 띠 2,682 · 소품 종류 시그니처 24종(상위 15종 표). **표본 범위(3회차 외부 검토 R3-1 정정)**: 프로브는 H=0을 띠 판별 전에 제외한다(`scripts/prop-probe.cs` 59~61행). 실제 `DetailWorld`(1372~1382행)는 띠를 먼저 처리하고 띠 경로(1290~1366행)에는 같은 H=0 조기 반환이 없다. 따라서 이 결과는 **"선택 조건을 통과한 출력 38,392건, 최저 H=152, H=0 띠는 미측정"** 이며 저지대 소품 부재를 전수 확인했다는 주장은 **철회**한다. 게임 회귀가 있다는 뜻은 아니다.
- **절대 간격(참고, 판정 아님)**: `minGap` 중앙값 0.0000, |minGap|<0.01 30,346개(79%), |minGap|≤0.5 36,019개(94%). 극단: 최소 −4.10(u=598 v=1350), 최대 +2.17(u=1416 v=1954). >1 블록 뜸 16개, <−1 블록 묻힘 557개. 이 값은 **여러 상자로 이루어진 소품의 종류별 의도된 오프셋(가지·줄기·갓 등)을 분리하지 않은** 절대값이고, 정본에 H3 허용 오차는 없다(§0 "미정이면 수치만 보고하고 합격 보류"). 종류별 의도 오프셋은 `AddDecoration`의 단순 상자 종류(Flower·TallGrass·Mushroom·Boulder·Bush·Log: 밑면 오프셋 0, SmallStone −0.055·PropScale)만 소스에서 읽어 확인했고, Meadow/Graytail/BiomeProp 계열은 도출하지 않았다.
- **귀속**: 절대 간격의 뜸/묻힘은 **전/후 동일**이라 T1에서 생긴 변화가 아니다. 극단 사례는 기존 현상으로 별도 이관(아래 `review.md` §이관).

## 대표 소품 전/후 캡처 (`captures/`, 같은 절차로 6곳×2상태, 열어서 확인)
`captures/compare/<이름>-camera-sidebyside.png` = [변경 전 | 변경 후 | 차이(빨강)]. 수집기 관찰 비교: `captures/compare/observation-compare.md`(청크 해시 전/후 불일치 0, 6곳 모두).

| 이름 | 위치 | 목적 | 육안 확인 |
|---|---|---|---|
| propNormal | u=704 v=1704 H=2336 | 일반(연못 갈대·수련, minGap≈0) | 갈대·수련·거북 모양 위치 동일. 차이 이미지가 전체 빨강인 이유는 **물 반짝임·조명 위상**(기하 아님, 아래 한계) |
| propEdgeOver | u=126 v=2374 | 경계 걸침 | 전후 동일, 어긋남 없음 |
| propEdgeAdj | u=2 v=888 | 경계 인접·minGap −0.55 | 전후 동일 |
| propSunk | u=258 v=302 | 침하 열 소품(minGap −2.0), 표시−물리 접지 차 존재 | 전후 동일. 구덩이 벽·나무·꽃 위치 동일 |
| propFloat | u=1416 v=1954 | 최대 뜸(+2.17) | 노란 상자 소품이 주변 블록보다 높이 떠 있는 모습이 **전후 동일** |
| propBuried | u=598 v=1350 | 최대 묻힘(−4.10) | 전후 동일 |
- 한계: 같은 코드 두 세션 사이에도 물·안개·입자가 다르다(픽셀 차이는 기하 판정 근거로 쓰지 않았다). 기하의 근거는 `vhash` 38,392/38,392와 청크 `fullHash` 불일치 0이다.
