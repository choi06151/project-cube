# T2 선행 조사: `_collisionMode` 호출 경로 전수 조사 (변경 전 HEAD `9dcfad29`, 2026-12-17)

범위: 정본 A1r2 §2.1·§2.4. 현재 소스를 직접 열어 확인했다(`Assets` 전체 grep + 메서드별 호출자 추적). 읽기 전용. 이 표는 **변경 전** 상태이며 "변경 방법"은 설계, 구현 결과는 `../review.md`.
관측(소스 확인)과 추론(정적 도달 분석)을 구분한다. **정적 호출 그래프는 이름 기준 과대 추정**이다(`AddDecoration`의 화면 가지처럼 충돌 때 분기로 막히는 호출도 "도달"로 센다). 그래서 버퍼 쓰기 도달 여부는 정적 분석만으로 결론내지 않고 동적 증거(완료 조건 ⑤)를 함께 쓴다.

## 1. 쓰기·읽기 14곳 재확인 (A1r2 §2.1 표와 대조)
쓰기 2·읽기 12(파일 6) — 수는 A1과 같다. 행 번호는 T1이 `DetailWorld.cs` 의 `ToPosition` 주석을 늘려 A1 문서보다 3행 뒤로 밀렸다. `Assets` 전체에서 `_collisionMode` 를 읽는 다른 어셈블리·파일은 없다(검증: `grep -rn _collisionMode Assets` = 아래 14줄 + 필드 선언 `DetailWorld.cs:323`). 소스 밖에서는 `tools/collectors/screen-collector.cs:75`(리플렉션 읽기)와 `tools/a2/test/arch.test.js`·`rules/architecture-rules.json`(검사 규칙)이 이름을 참조한다.

| # | 파일:행·메서드 | R/W | 충돌 경로가 이 줄에 **실제로 도달하는가**(소스 확인) | 화면 | 물리 | 상위 호출자 → 하위 | 변경 방법 | 대응 검증 |
|---|---|---|---|---|---|---|---|---|
| 1 | Collision.cs:261 `BuildCollisionChunk` | W(true) | 예(시작점) | — | 모드 켬 | `UpdateCollision`→`BuildCollisionChunk` | 필드 삭제. 용도를 호출 인자(`BuildPurpose.Collision`)로 | ⑦ |
| 2 | Collision.cs:331 finally | W(false, 이전 값 아님) | 예 | — | 모드 끔 | 같음 | 같음 | ⑦ |
| 3 | DetailWorld.cs:541 `ToPosition` | R | **예**(`AddColumn`·`AddBandColumn`·`AddMissingWalls`·`AddCausewayStone`·`EmitVoxels`(coarse)·`BuildSetPiece`·`AddTrunkCollision`·`AddBoulderCollision`이 호출) | `GridPosition` | `WorldPosition` | 위 8개 → `ToPosition` | `ToPosition` 은 화면만(`GridPosition`). 공통 경로는 `PositionFor(purpose,…)` → 충돌이면 `ToCanonical`, 물리 전용 2개는 `ToCanonical` 직접 | ①②⑥ |
| 4 | DetailWorld.cs:1226 `PassageSignatureOf` | R | **예(지표 충돌 빌드에서만)**: `ChunkVoxels` 생성자가 `!denseAll && world.ChunkNearPassage(…)` 로 호출한다. 충돌 호출은 `denseAll=full`(굴 속=true)이라 **굴 속 충돌은 호출 안 함, 지표 충돌(`full=false`)은 호출** → 가드가 **살아 있다**. 이 가드를 단순 삭제하면 지표 충돌 구획이 통로 복셀을 읽어 충돌 메시가 달라진다 | 지문 계산 | 0 반환 | `SignatureOf`(화면 `BeginChunk`), `ChunkNearPassage`←`ChunkVoxels` | `ChunkVoxels` 에 용도 인자: `passageChunk = !denseAll && purpose==Screen && …`. `PassageSignatureOf` 가드 삭제(화면 호출만 남음) | ①②, **지표 충돌 기준선(신규)** |
| 5 | DetailWorld.cs:1285 `ReadsCaveVoxels` | R | **예(지표 충돌 빌드에서만)**: 생성자가 항상 호출하고 결과는 `denseAll\|\|nearCave\|\|…`(`_dense`)에만 쓰인다 → `full=false` 충돌에서 가드가 결과를 정한다 | 가까운 구획 복셀 읽기 | 읽지 않음 | `ChunkVoxels` 생성자 | `nearCave = purpose==Screen && world.ReadsCaveVoxels(…)`. `ReadsCaveVoxels` 가드 삭제 | ①②, 지표 충돌 기준선 |
| 6 | DetailWorld.cs:1514 `AddColumn` | R | 예(`readsVoxels` 가 참이면: 굴 속 충돌 `denseAll`) | 천장 아랫면 | 넣지 않음 | `AddColumn` | `purpose==Screen &&` | ①② |
| 7 | DetailWorld.cs:1601 `TryAddTorch` | R | 예(`AddColumn` 이 `readsVoxels && h<…` 에서 호출) | 횃불 박스·`_torchBuffer` | 건너뜀 | `AddColumn` | **호출부 가드**(`purpose==Screen`), 내부 가드 삭제 | ①②⑤ |
| 8 | DetailWorld.cs:1699 `AddDecoration` | R | 예(`AddColumn`·`AddBandColumn` 이 호출) | 풀·꽃·소품 | 바위·통나무만 상자(`AddBoulderCollision`) | 2곳 → `AddDecoration` | 용도 분기: 공통 접두(칸·해시·발자국·구덩이 판정)를 `TryDecorationSpot` 으로 뽑고 화면은 `AddDecoration`, 충돌은 `AddCollisionDecoration`(→`AddBoulderCollision`) | ①②⑤ |
| 9 | CaveDecor.cs:18 `TryAddCaveDecor` | R | 예(`AddColumn:1508`) | 굴 바닥 장식 | 건너뜀 | `AddColumn` | 호출부 가드 | ①②⑤ |
| 10 | Clumps.cs:20 `AddBiomeClumps` | R | **아니오**(유일한 호출자 `BuildColumn`=화면. 충돌은 `AddBiomeClumps` 에 닿지 않음 — 정적 그래프 "not reachable") | 덤불 | — | `BuildColumn`(화면) | 모드 가드만 삭제(분기 불필요) | ②⑤ |
| 11 | Litter.cs:16 `AddLitter` | R | 예(`AddColumn:1594`) | 낙엽 등 | 건너뜀 | `AddColumn` | 호출부 가드 | ①②⑤ |
| 12 | PropShadow.cs:15 `AddPropShadow` | R | **아니오**(유일한 호출자 `AddBiomeProp`←`AddDecoration` 의 **충돌 분기 뒤** 화면 코드) | 접촉 그림자 | — | `AddBiomeProp`(화면) | 가드 삭제 | ②⑤ |
| 13 | SetPieces.cs:93 `AddBiomeSetPieces` | R | **아니오**(호출자 `BuildColumn`=화면. 충돌은 `AddSetPieceCollision` 을 따로 부른다) | 세트피스 | — | `BuildColumn`(화면) | 가드 삭제 | ②⑤ |
| 14 | SetPieces.cs:126 `BuildSetPiece` 내 `B` | R | 예(`AddSetPieceCollision`·`AddBiomeSetPieces` 공통) | 모든 상자 | 작은 장식·얇은 판 제외 | 두 진입점 | `BuildSetPiece(…, purpose)` 로 용도 인자 | ①② |

A1 표와의 차이(설계 보완):
1. **#4·#5 는 "충돌 경로가 안 부르니 가드 삭제"가 아니다.** 지표 충돌 빌드(`full=false`)에서는 두 줄 모두 결과를 정한다. A1 §2.1 의 방법("`ChunkVoxels` 생성 시 용도 인자")이 옳고, `PassageSignatureOf` 단독 가드 삭제 방법("서명은 화면 전용에서만 호출")은 `ChunkNearPassage` 경로를 빠뜨린 서술이다. 구현은 `ChunkVoxels` 용도 인자.
2. **A1 기준선(T1 전)은 모두 굴 속 충돌(`undergroundArg=true`)만 있다**(`baseline/collision-*.json` 의 `undergroundArg`). 지표 충돌(#4·#5 활성 경로)의 변경 전 기준선이 없다 → T2 전에 추가 확보한다(`../baseline/`).
3. #10·#12·#13 은 가드가 이미 죽은 코드(도달 불가)이므로 삭제만으로 충분하고 화면 호출 결과는 같다.

## 2. 14곳 밖의 읽기·쓰기 열거(§2.4 요구: 충돌 경로가 통과하는 모든 메서드)
충돌 루트(`BuildCollisionChunk`) 경로: `ChunkVoxels` 생성 → 열마다 `AddColumn`(→ 띠 열이면 `AddBandColumn`) → `TreeIn` 열이면 `AddLargeObjectCollision`/`AddTrunkCollision` → `AddSetPieceCollision`.

| 호출 경로 | 무엇을 읽고 쓰나 | 모드 의존 | 판단 |
|---|---|---|---|
| `ChunkVoxels` 생성자 | `_surface.HeightAt/IsSolid`, `HeightShown`(=`HeightAt`, 걷어내기 무관), `_cutaway`(→`ReadsCaveVoxels`), `_cave`(→통로) | #4·#5 | 용도 인자로 해결. `HeightShown` 이 순수라 정규 좌표와 무관 |
| `AddColumn`/`AddBandColumn` | 지면·군계 읽기, `builder`(충돌 전용 `_collisionBuilder`)에 면 쓰기 | #3·#6~#9·#11 | 용도 인자 |
| `AddColumn` 의 `SetPlaceCorners`/`SetPlaceGroundCorners`/`SetLedgeWall`(`graytailColumn` 일 때) | 충돌 빌더의 `Info`·장소 비중, **그리고 공유 캐시 `_placeCorners`·`_ledgeCorners`·`_placeCornersFirstU/V`·행/열 카운터·`_placeCornersReady`·`_latticeElevation/Ledge`(지연 채움)** 를 `EnsureCorners`→`AdvanceCorners` 가 **쓴다** | 아님(모드 무관) | **A1 이 열거하지 못한 공유 쓰기**(아래 §3). 충돌 메시(정점·인덱스)에는 쓰이지 않는다 |
| `AddBoulderCollision`·`AddTrunkCollision` | `ToPosition`→`ToCanonical`, `_scatter`·`_surface` 읽기 | #3 | `ToCanonical` 직접 |
| `AddLargeObjectCollision`→`EmitVoxels(coarse)` | `BuildBiomeLarge`(지역 사전), `ToPosition` | #3 | `EmitVoxels` 의 `coarse` 는 충돌 호출뿐이라 용도 인자로 대체(`UseVoxelCrowns && purpose==Screen`) |
| `AddSetPieceCollision`→`BuildSetPiece` | `TryPlanSetPiece` 읽기, `ToPosition` | #14·#3 | 용도 인자 |
| `Physics.SyncTransforms`·`_collisionRoot` 생성·`_collision` 사전 | 충돌 전용 상태 | 아님 | 충돌 전용(화면과 공유 없음) |
| `TorchBuffer`(`TryAddTorch`), `_billboardBuffer`·`_fadeTreeBuffer`·`_fadeTreeGroupBuffer`(`AddBillboard`·`AddContactShadow`) | 화면 청크 작업이 쓰는 공유 버퍼 | 가드 뒤 | **정적 도달**: `TryAddTorch` 는 가드 뒤라 닿지 않음. `AddBillboard`/`AddContactShadow` 는 `AddDecoration` 화면 가지·`AddLitter`(가드)·`AddMeadow*` 를 통해서만 → 충돌 경로가 분기로 막는다. 정적 그래프만으로는 확정 못 한다(§0) → **동적 ⑤** |
| 정적 변수 `MeadowBillboardSprites.Look` | 화면 `BuildColumn` 이 군계별로 바꾼다 | 아님 | 충돌 경로는 읽지 않음(`AddMeadowDecoration` 은 화면 가지) — 정적 확인. 동적 ⑤ 에서 변화 없음 확인 |
| `builder.ColorOffset` | `_builder`(화면)·`_collisionBuilder`(충돌) 별개 인스턴스 | 아님 | 공유 없음 |

## 3. 새로 발견한 공유 쓰기: 장소 모서리 캐시 (`_placeCorners` 등)
- 위치: `DetailWorld.MeadowPlaces.cs:26~34`(필드), `AdvanceCorners` 136~176행, `DetailWorld.cs:1497·1501`(호출). 화면 청크 작업은 구획 시작 때 `BeginPlaces()`·`AdvanceCorners(first…)` 로 이 캐시를 구획 단위로 채우고, 열마다 `SetPlaceCorners(u,v)`→`EnsureCorners` 로 읽는다.
- 충돌 빌드가 끼어들면(`BuildCollisionChunk` 도 `AddColumn` 에서 `graytailColumn` 이면 같은 함수를 부름) 캐시의 소유 구획(`_placeCornersFirstU/V`)이 충돌 구획으로 바뀌어 진행 중이던 화면 작업의 채운 행·열이 버려진다. 소스의 주석이 이미 알고 있다("구획을 나눠 만드는 중에 충돌 구획 빌드가 끼어들 수 있어 … 다르면 처음부터 다시 채운다"). 값은 `(firstU,firstV)` 만의 함수라 다시 채우면 같은 결과로 복구되어 **정확성은 유지되나 낭비와 상호 쓰기가 있다**.
- A1 의 "숨은 공유 상태" 정의(충돌/화면 용도에 따라 결과가 바뀌는 인스턴스 필드)에는 **해당하지 않는다**(용도와 무관하게 같은 키→같은 값, 소유 구획 검사로 보호됨). 그러나 §2.5 ④ "끼어들기"가 실제 검증 대상이고 ⑦ "남은 공유 쓰기 목록"에 올려야 한다. T2 에서는 **바꾸지 않는다**(충돌 메시 정점에 쓰이지 않는 화면용 속성 계산을 충돌에서 빼는 것은 별개 최적화이며 범위 밖). 이관: T3/T4 검토 후보.
- 설계 보완 결론: 위 캐시는 `_collisionMode` 후속 구조가 아니므로 완료 조건 ⑦ 위반이 아니다. 단 "하위 호출이 읽는 임시 인스턴스 값"은 아니고 "소유 구획이 태그된 메모 캐시"임을 근거와 함께 보고한다.

## 4. 버퍼 쓰기 도달 조사 (A1 §2.3 마지막 항)
`BuildCollisionChunk` 가 try/finally 로 되돌리는 4개 버퍼(`_billboardBuffer`·`_fadeTreeBuffer`·`_fadeTreeGroupBuffer`·`_torchBuffer`)의 쓰기 지점:

| 버퍼 | 쓰기 지점 | 충돌 경로 도달(정적 분석) |
|---|---|---|
| `_torchBuffer` | `TryAddTorch:1625` | 호출부 가드 뒤 → 도달 없음(가드 전에는 내부 가드가 막음) |
| `_billboardBuffer` | `AddBillboard:353`·`AddContactShadow:369` | 호출자 전부 화면 전용: `AddBiomeProp`·`AddMeadow*`·`AddTree`·`AddBiomeClumps`·`AddBiomeSetPieces`·`AddLitter`(가드) — 충돌은 `AddDecoration` 앞에서 분기 |
| `_fadeTreeBuffer`/`_fadeTreeGroupBuffer` | `FinishFadeTree`·`BuildFadeMesh`(Graytail.cs) | `AddTree` 경로(화면) 전용 — 정적 그래프 "not reachable" |
결론(추론): 충돌 경로의 버퍼 쓰기 도달 없음 → 복원 코드는 불필요하다. **동적 증명이 필요**하다(완료 조건 ⑤): 복원 코드를 제거한 변경 후 빌드에서 얼굴 전체 충돌 구획을 만들기 전후로 4개 버퍼의 개수·내용 해시가 같아야 하고, 다르면 복원 코드가 필요한 용도별 버퍼 분리 대상이다.

## 5. 이 조사로 바뀐 설계 결정
1. `enum BuildPurpose { Screen, Collision }` 한 개(A1 후보 2). 새 컨텍스트 타입 없음(후보 3 보류 유지).
2. `ChunkVoxels` 생성자에 용도 인자(굴 속 충돌 `denseAll`과 별개 — `full=false` 지표 충돌 경로가 #4·#5 에 닿기 때문).
3. 공통 경로 메서드 시그니처에 `purpose` 추가: `AddColumn`·`AddBandColumn`·`AddMissingWalls`·`AddCausewayStone`·`BuildSetPiece`·`EmitVoxels`(기존 `coarse` 대체)·`ChunkVoxels`. `AddColumn` 전체 복제 없음.
4. 소품은 호출부 가드: `TryAddTorch`·`TryAddCaveDecor`·`AddLitter`. 도달 불가 가드(`AddBiomeClumps`·`AddPropShadow`·`AddBiomeSetPieces`) 삭제.
5. 4개 버퍼 복원 코드는 동적 증명 후 제거(증명 실패 시 용도별 버퍼로 분리).
6. 지표 충돌 기준선을 변경 전에 추가 확보(굴 속만 있는 T1 기준선으로는 #4·#5 를 검증할 수 없다).
