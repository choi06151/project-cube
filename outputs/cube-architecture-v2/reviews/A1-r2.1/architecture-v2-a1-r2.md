# 지형·탐험 화면 의존 설계 A1 r2.1 — 3부: 외부 검토 지적 대응(T1/T2 경계·수집기·동굴 소유권·A2 계약)

> **상태: 설계 후보. 구현된 것이 없다.** A1 r1(외부 검토: 수정 후 재검토)의 P1 4건·P2 2건·P3를 실제 소스로 다시 확인해 보완한다.
> 1부 [현재 구조](architecture-v2-a1.md), 2부 [목표 구조](architecture-v2-a1-target.md)와 짝이다. 2부의 같은 주제 서술은 이 문서가 **우선**한다(2부에는 이 문서로 가는 링크와 정정만 남긴다).
> 공통 진입점: [architecture.md](architecture.md). 증거: `production/evidence/20261217-112328-A1-r2/`(r2), `production/evidence/20261217-114213-A1-r2.1/`(r2.1).
> **r2.1(A1 r2 외부 검토 "수정 후 재검토" 7건 대응)**: §1.2·§1.3(부동소수점 연산 순서, 충돌 기준선 선행), §3.1·§3.1.1(`_covered` 관찰 의미), §3.3·§3.4(단면 검사 A/B 분리, 충돌 수집기 순서, T4 서명 목적), §5.1~5.5(해상도·판정·필수 테스트 546건)가 정정됐다. 정정 이력은 §0.1.
> 표기: [확인]=이번에 소스·파일에서 직접 확인, [추정]=소스 구조에서 추론했으나 실행 미확인, [미확인]=조사하지 않음.

## 0. 지적사항 → 처리 요약
| 지적 | 소스 대조 결과 | 처리 위치 |
|---|---|---|
| P1-1 T1이 물리 좌표를 화면 좌표로 바꿀 위험 | **사실**. `ToPosition`(DetailWorld.cs:536)은 `_collisionMode`로 두 의미를 겸하고 충돌 생성이 같은 `AddColumn` 경로를 쓴다 [확인] | §1 |
| P1-2 T2에서 공유 가변 모드 제거 목표 약화 | **사실**. r1의 "A를 먼저"는 모드를 남긴다. 최종 목표를 "필드 제거 + 용도를 호출 경로에서 명시"로 복원 | §2 |
| P1-3 T0 수집기가 private 필드에 의존 | **사실**. r2 수집기가 `_collisionMode`·`_covered`·`_cutaway`·`_gridReference` 등 23개 이상 필드와 비공개 메서드 `SignatureOf`를 리플렉션으로 읽는다 [확인] | §3 |
| P1-4 동굴 지도 빌드의 면 소유권 | **구조적 위험은 사실**(§4.1 4건). 실제 재현은 하지 않았다 [추정] | §4 |
| P2-1 A2 데이터 계약 | `sampleId`는 실제 키가 `id`, r2 `run.json`엔 카메라 행렬이 없다 [확인] | §5.1~5.3 |
| P2-2 필수 테스트 FAIL 계약 | **사실**. 기존은 누락=FAIL(종료 1). r1의 "판정 불가"는 오기 [확인] | §5.4 |
| P3 문서 오류 | 6건 모두 사실 | §7 |

### 0.1 r2.1 정정 요약
| # | A1 r2 서술 | 소스·원본 대조 | 정정 위치 |
|---|---|---|---|
| 1 | `_covered`가 없으면 `InCave`·`IsArrivalReady`로 대체, "두 이름 값 동치" | **틀림**. T0 원본 반례: 입구 A는 covered=true·inCave=false, 강제 OFF(B1·B3)는 covered=true·inCave=true·world 단면 없음 | §3.1·§3.1.1 |
| 2 | T1-b가 충돌 정점 해시 전후 동일성을 요구하나 수집은 T2부터 | T0 수집기에 `MeshCollider` 접근 0건(`10-snapshot.cs`) → 기준선이 없다 | §1.3, §3.4 |
| 3 | 단면 강제 OFF는 어댑터가 사본을 두면 유지, 안 되면 "자연 상태 쌍"으로 축소 | A(침하 7)와 B(침하 1)는 위치·지형이 달라 동일 위치 OFF→ON→OFF의 대체가 아니다 | §3.3 |
| 4 | `GridPosition` 식 표기 `h + HeightAt − reference` | 현행은 `h += (HeightAt − reference)`이며 float32에서 `(h+H)−R`과 비트가 다르다 | §1.2, §1.3 |
| 5 | 필수 테스트 547건 | `verify.ps1`과 같은 방식으로 읽으면 **546건**(BOM 붙은 주석 줄을 grep이 세었음) | §5.4, A2-11 |
| 6 | 카메라 해상도 1개 | 스냅샷 카메라 1920×1080, 캡처 렌더·PNG 1280×720 | §5.1, §3.2 |
| 7 | 미발동 = "검증 실패로 취급"(§5.3)과 A2-8 "실경로 미호출=위반"이 상충 | 정상 발동 조건 충족 여부로 갈라 통일 | §5.3, A2-8 |

---

## 1. T1 — 화면 배치 분리와 물리 좌표 보존 (P1-1)

### 1.1 `ToPosition` 호출의 실제 분류
`ToPosition` 호출은 정의 1 + 호출 37(DetailWorld*.cs 33 + SlotExplorer 4)이다 [확인: grep]. 충돌 생성 진입점(`AddColumn`·`AddLargeObjectCollision`·`AddTrunkCollision`·`AddSetPieceCollision`)에서의 정적 도달성(`callgraph.js`, 과대 근사)과 `_collisionMode` 가드를 합쳐 분류했다. 호출 수는 스크립트가 선언을 못 읽은 2곳(`CaveDecor.HasHeadroom`)을 수동으로 더해 33이다.

| 분류 | 메서드(호출 수) | 근거 |
|---|---|---|
| **물리 전용** | `AddTrunkCollision`(1), `AddBoulderCollision`(2) | 이름·`BuildCollisionChunk`/`AddDecoration`(DetailWorld.cs:1705)에서만 호출. 충돌 모드에서만 실행 |
| **화면·물리 공통** | `AddColumn`(5), `AddBandColumn`(1), `AddMissingWalls`(1), `AddCausewayStone`(1), `EmitVoxels`(1), `BuildSetPiece`(1) | 같은 열 생성 경로를 화면 청크와 충돌 청크가 함께 지난다(`BuildCollisionChunk`가 `AddColumn` 호출, Collision.cs:279). `EmitVoxels`는 `Trees`(화면)와 `AddLargeObjectCollision`(충돌) 양쪽, `BuildSetPiece`는 `AddBiomeSetPieces`(화면)와 `AddSetPieceCollision`(충돌) 양쪽이 호출 |
| **화면 전용(충돌 모드에서는 가드로 진입 전 반환)** | `TryAddTorch`(3), `AddLitter`(1), `AddDecoration` 화면 분기(1), `AddBiomeProp`·`AddCoverProp`·`EmitFineCells`·`MeadowBox`·`AddBillboard`·`AddContactShadow`·`FinishFadeTree`(4)·`BuildClump`·`AddVoxelMeadowCrown`·`EmitCrownVoxels`·`HasHeadroom`(2) | 위 메서드들은 정적으로는 도달 가능하나 진입 가드(`_collisionMode` 읽기 §2.1)가 충돌 모드를 걸러낸다. **가드로 도달이 막혔다는 확인은 읽기 12곳 각각 소스를 열어 했다.** 가드가 없는 메서드(`MeadowBox` 등)는 가드 있는 호출자 아래에서만 불린다는 점이 근거라서 [추정] — T2 착수 전 수동 열거(§2.4)가 확정한다 |
| **화면 전용(탐험자 질의)** | `SlotExplorer.LocalFocus`(222), `GroundPoint`(Ground.cs:189), `TrySurfaceGroundPoint`(219), 적·제단 지면(276) | 메시 생성 밖에서 한 프레임에 한 번 호출. 이때 `_collisionMode`는 항상 false(`BuildCollisionChunk`의 동기 `try/finally`가 한 호출 안에서만 켠다, Collision.cs:261·331) [확인] |
| **추가 조사 필요** | 위 "화면 전용" 중 충돌 모드에서 `_billboardBuffer`·`_fadeTreeBuffer`·`_torchBuffer`에 쓰는 경로 | `BuildCollisionChunk`는 이 세 버퍼의 개수를 저장했다가 `finally`에서 되돌린다(Collision.cs:263~268, 333~337). 충돌 모드에서 쓰는 경로가 실제로 있는지는 소스상 못 찾았다(쓰기 지점 5곳(Graytail.cs:353·369·554·555, DetailWorld.cs:1628)의 호출자는 확인한 범위에서 모두 가드 아래이나 전수 확인은 T2 선행 열거 몫). 방어적 복원인지 실제 필요인지 [미확인] |

결론: **같은 `ToPosition`이 화면 경로(㉮)와 물리 경로(㉯)의 어느 쪽 값을 돌려줄지를 호출자가 아닌 필드가 정한다.** T1이 `ToPosition` 본문을 무조건 `GridPosition`으로 바꾸면 ㉯가 깨진다.

### 1.2 세 단계의 중간 상태
| 단계 | 화면 경로 | 물리 경로 | 공유 모드 | 구체 |
|---|---|---|---|---|
| 현재 | `ToPosition`의 `!_collisionMode` 분기가 `h += HeightAt(floor u, floor v) − _gridReference` 후 `WorldPosition` | 같은 `ToPosition`의 `_collisionMode` 분기 = `WorldPosition` 그대로(= `ToCanonical`) | `_collisionMode` 필드 | DetailWorld.cs:536~548 |
| **T1 완료** | 신규 Runtime 순수 연산 `DetailSurface.GridPosition(u,h,v,reference)` | **변경 없음**: `_collisionMode`가 true면 기존 `WorldPosition` | **그대로 유지**(제거는 T2) | 아래 의사코드 |
| T2 완료 | 호출 경로가 용도를 명시해 `ToPosition`(화면) 또는 `ToCanonical`(물리) 호출 | `ToCanonical` 직접 호출 | **필드 제거** | §2 |

T1 의사코드(변경 줄은 화면 분기 하나뿐):
```csharp
public Vector3 ToPosition(float u, float h, float v)
{
    SurfaceVector3 position = _collisionMode
        ? _surface.WorldPosition(u, h, v)                       // 물리 경로: 현행 그대로, T1이 건드리지 않는다
        : _surface.GridPosition(u, h, v, _gridReference);       // 화면 경로: 같은 산식을 Runtime으로 옮긴 것
    return new Vector3(position.X * BlockSize, position.Y * BlockSize, position.Z * BlockSize);
}
```
`GridPosition`의 정의는 현행 산식 그대로이며 **연산 순서와 타입을 보존한다**: `WorldPosition(u, h + (HeightAt(⌊u⌋, ⌊v⌋) − reference), v)`. 현행 코드는 `h += _surface.HeightAt(FloorToInt(u), FloorToInt(v)) - _gridReference;`(DetailWorld.cs:543)이며 `HeightAt`·`reference`가 `int`라 괄호 안은 **정수 뺄셈**이고 그 결과를 `float h`에 더한다. `(h + HeightAt) − reference`로 쓰면 수학적으로 같아도 float32에서 달라진다(예: h=2326.3f, HeightAt=2338, reference=2376 → 현행 순서 2288.300048828125, 바뀐 순서 2288.2998046875, 차 0.000244140625; `evidence/…-A1-r2.1/float-order-check.txt`). `Floor`·`Clamp`·침하량·정수↔실수 변환 순서도 그대로 둔다. 간소화를 이유로 순서를 바꾸지 않는다. 새 계산을 만들지 않으므로 면 밖(`u<0`, `u≥Width`)·모서리·침하 열에서 현행과 같은 값이어야 하고, 테스트가 현행 `ToPosition`(참조 구현을 테스트 안에 복사)과 **같은 입력에서 비트 동일**을 요구한다. 이전 r1의 "`MapPoint(…−SunkDepth×refine…)`로 직접 계산" 표현은 같은 침하·경계 처리를 다시 쓰는 것이라 중복 구현 위험이 있어 **폐기한다**(`WorldPosition`을 재사용하는 형태가 정본).

T2 호출 구조(참고, 상세 §2.3):
```csharp
// 화면 청크 생성: 용도를 인자로 전달 → 화면은 ToPosition, 물리 전용 메서드는 ToCanonical을 직접 호출
AddColumn(builder, voxels, u, v, BuildPurpose.Screen);
AddColumn(builder, voxels, u, v, BuildPurpose.Collision);   // 내부에서 Place(purpose, ...) 선택
```

### 1.3 T1 완료 조건(r1 H2·H3·H5·H9에 추가하는 회귀 방어)
| # | 항목 | 방법 | 판정 대상 |
|---|---|---|---|
| T1-a | 화면 좌표 **비트 동일** | 계산 테스트: 현행 산식 사본(`h += (H − R)` 순서) 대비 같은 입력 동일값. 입력: 정수 높이, 소수 높이(`_shownFeet`, 소품 `h+0.7f`), 음수 오프셋, 침하≠0 열, 면 밖·경계, 6면·12모서리·8꼭짓점, **연산 순서 반례**(위 2326.3f 사례: 바뀐 순서로 구현하면 이 테스트가 FAIL해야 한다). 허용 오차 0(정확 동등). 실제 화면 비교의 투영 허용 오차(별도)와 구분한다 | 순수 |
| T1-b | 물리 좌표 불변 | 같은 입력에서 `ToCanonical`·충돌 모드 `ToPosition`이 T1 전후 동일값. 충돌 청크 정점 해시(§3.4.1)가 T1 전후 동일. **기준선은 기존 T0에 없다**: T1 게임 코드 변경 **전에** 충돌 수집기를 준비·자체 검증하고 기준선을 확보한 뒤에만 T1을 시작한다(§3.4) | Unity 관찰(신규 충돌 수집기) |
| T1-c | 화면 ≠ 물리인 기존 사례 보존 | 침하 열(예: 입구 u=732 v=1762, sunk=7)에서 `display`와 `canonical`이 **여전히 다르다**(T0 r2 `samples`의 `display`/`canonical` 쌍) | 순수·Unity |
| T1-d | 실제 소비자가 새 API를 부른다 | 정적: `ToPosition` 본문에서 `!_collisionMode` 분기만 `GridPosition`을 호출하고 충돌 분기는 `WorldPosition`(A2 검사, 리뷰 후보). 동적: 화면 청크 정점 해시 T1 전후 동일 + 호출 관찰 | A2 + Unity |
| T1-e | **충돌 경로가 화면 API로 잘못 연결되는 실패 사례** | 격리 픽스처 복사본에서 충돌 분기를 `GridPosition`으로 고의 변경 → T1-b(충돌 정점 해시)가 **FAIL**해야 한다. 게임 본 폴더에는 만들지 않는다 | 픽스처 |
| T1-f | 독립 복원 | T1 커밋 1개가 `ToPosition` 화면 분기 한 줄과 `DetailSurface.GridPosition` 추가뿐. `git revert` 한 번으로 화면 경로만 원복되고 물리 경로는 변경이 없었으므로 영향 없음 | 리뷰 |
| T1-g | 순수 테스트만 통과하고 실제 소비자가 다른 함수를 부르는 경우 | T1-b·T1-e가 순수 로직 값과 별개로 **실제 생성된 메시**를 비교하므로 잡는다. 순수 테스트 통과만으로 T1 완료를 선언하지 않는다 | 규칙 |

---

## 2. T2 — 공유 가변 모드 제거 (P1-2)

### 2.1 `_collisionMode` 전수 조사 [확인]
쓰기 2, 읽기 12(파일 6). 모든 호출 지점을 열어 확인했다(`production/evidence/20261217-112328-A1-r2/collisionmode-usages.txt`).

| # | 파일:행·메서드 | R/W | 영향 | 화면에서의 의미 | 물리에서의 의미 | 제거 방법 후보 | 관련 검증 |
|---|---|---|---|---|---|---|---|
| 1 | Collision.cs:261 `BuildCollisionChunk` | W(true) | 모드 켬 | — | 충돌 빌드 시작 | 필드 삭제, 용도를 호출 인자로 | T2 완료 조건 |
| 2 | Collision.cs:331 `BuildCollisionChunk`(finally) | W(false, **이전 값이 아님**) | 모드 끔 | — | 충돌 빌드 종료 | 위와 같음 | 같음 |
| 3 | DetailWorld.cs:538 `ToPosition` | R | **좌표 변환** | 화면 배치(공통 격자) | 정규 좌표 | 호출 경로가 `ToPosition`/`ToCanonical` 선택(§2.3) | H2·H3·H4, T1-b |
| 4 | DetailWorld.cs:1229 `PassageSignatureOf` | R | **청크 서명** | 통로 지문 계산 | 0 반환 | 서명은 화면 전용(`Stream`/`SignatureOf`)에서만 호출 → 가드 삭제, 충돌 경로가 이 함수를 부르지 않게 | H5·H7(서명 144) |
| 5 | DetailWorld.cs:1288 `ReadsCaveVoxels` | R | **복셀·동굴/단면 데이터 선택** | 가까운 구획만 굴 복셀을 읽음 | 읽지 않음 | `ChunkVoxels` 생성 시 용도 인자(화면만 `_cutaway` 조회) | H4·H5, 충돌 청크 `Full/Low` |
| 6 | DetailWorld.cs:1517 `AddColumn` | R | **동굴 천장 아랫면** | 천장 면 그림 | 넣지 않음(주석: 머리 여유) | 용도 인자로 분기 | 충돌 정점 해시 |
| 7 | DetailWorld.cs:1604 `TryAddTorch` | R | **횃불/소품 생성 여부** | 횃불 박스·빛 | 건너뜀 | 호출 쪽(`AddColumn`)에서 화면 용도일 때만 호출 | 청크 횃불 수 |
| 8 | DetailWorld.cs:1702 `AddDecoration` | R | **소품 생성 여부** | 풀·꽃·소품 빌보드 | 바위만 상자(`AddBoulderCollision`) | 두 진입점으로 분리(`AddDecoration`은 화면, 충돌은 `AddBoulderCollision` 직접) | 빌보드 수·충돌 정점 |
| 9 | CaveDecor.cs:18 `TryAddCaveDecor` | R | **장식** | 굴 바닥 장식 | 건너뜀 | 호출 쪽 가드 | 화면 해시 |
| 10 | Clumps.cs:20 | R | **나무·대형 오브젝트 덤불** | 덤불 | 건너뜀 | 호출 쪽 가드 | 화면 해시 |
| 11 | Litter.cs:16 | R | **장식(자잘한 조각)** | 낙엽 등 | 건너뜀 | 호출 쪽 가드 | 화면 해시 |
| 12 | PropShadow.cs:15 | R | **그림자 장식** | 접촉 그림자(`AddContactShadow` 경유 빌보드) | 건너뜀 | 호출 쪽 가드 | 빌보드 수 |
| 13 | SetPieces.cs:93 `AddBiomeSetPieces` | R | **소품·대형 오브젝트** | 군계 세트피스 | 건너뜀(충돌은 `AddSetPieceCollision`) | 이미 진입점이 분리돼 있어 가드 삭제 가능 | 세트피스 수 |
| 14 | SetPieces.cs:126 `BuildSetPiece` 지역함수 `B` | R | **대형 오브젝트 충돌 필터** | 모든 상자 | 작은 장식·얇은 판 제외(`CollisionMinHeight/Width`) | 용도 인자(`BuildSetPiece`가 화면·충돌 공통) | 충돌 정점 해시 |
해당 없음으로 확인한 항목: **빌보드와 임시 버퍼 쓰기 지점 자체**는 모드를 읽지 않고(§1.1 마지막 줄) 위 가드의 하류에 있다. **청크 서명** 입력은 #4 한 곳. 읽기 12줄 중 #3·#5·#6이 데이터·좌표, #7~#13이 소품 생략, #14가 충돌 필터다. 쓰기(#1·#2) 외에 `_collisionMode`를 읽는 **다른 어셈블리·파일은 없다**(`Assets` 전체 grep, T0 수집기 제외).

(r1의 "쓰기 2곳·읽기 12곳"과 같은 수다. 아래 표는 행 번호 #1~#2가 쓰기, #3~#14가 읽기다.)

### 2.2 후보 비교
평가는 소스 구조에 근거한 정성 평가다. **성능은 측정하지 않았다**: 델리게이트·구조체 전달의 힙 할당·핫패스 비용은 [미확인]이며 결론에 쓰지 않는다.

| 후보 | 숨은 입력 제거 | 공유 상태 제거 | 호출부에서 용도 확인 | 화면·물리 독립 | 변경 범위 | 코드 중복 | 테스트 | 단계적 전환·복구 | 결론 |
|---|---|---|---|---|---|---|---|---|---|
| 1 범위 객체(using, 이전 값 복원) | 아니오(여전히 필드가 결과를 정함) | **아니오**(필드 유지) | 아니오 | 아니오 | 작음 | 없음 | 가능 | 쉬움 | **최종 해법 아님.** 예외 복원 문제만 해결. 단계 중 임시 수단으로만 허용, T2 종료 전 제거 |
| 2 용도 값(enum) 전달 | **예** | **예**(필드 삭제) | **예**(시그니처에 보임) | 부분(분기는 남되 입력이 보임) | 중간(공통 경로 6~8개 메서드 시그니처) | 없음 | 쉬움(두 값으로 같은 입력 비교) | 메서드 단위로 가능 | **채택** |
| 3 불변 빌드 컨텍스트 전달 | 예 | 예 | 예 | 부분 | 2와 같으나 새 타입 | 없음 | 쉬움 | 같음 | 현재 필요한 값이 용도 1개뿐이라 **새 타입 정당화 불가 → 보류**. 용도 외 값(예: 가림 수준)이 둘 이상 필요해질 때 재검토 |
| 4 좌표 연산을 인자(델리게이트)로 | 예 | 예 | 예 | 예 | 큼 | 없음 | 쉬움 | 어려움 | 델리게이트 할당·호출 비용 [미확인], 호출 이해가 어려워짐 → **제외**(근거: 열 단위 핫패스에서 비용 미측정 + 용도가 좌표뿐 아니라 소품 생략·복셀 선택도 정함) |
| 5 진입점 분리 + 공통 순수 계산 재사용 | 예 | 예 | 예 | **예** | 중간 | 중복 가능 | 쉬움 | 쉬움 | **물리 전용 메서드(`AddTrunkCollision`·`AddBoulderCollision`)에는 이미 적용 가능**(`ToCanonical` 직접 호출). `AddColumn` 전체 복제는 복셀 읽기 중복이 커서 **제외**(2부 §8과 같은 판단) |

### 2.3 T2 최종 목표(설계 후보)
- **공유 가변 모드(`_collisionMode`)를 필드째 제거**한다. 이름·프로퍼티 변경, 범위 객체로 감싼 필드 유지는 완료가 아니다.
- 공통 경로(`AddColumn`·`AddBandColumn`·`AddMissingWalls`·`AddCausewayStone`·`EmitVoxels`·`BuildSetPiece`·`ChunkVoxels`)는 **용도 값을 인자로 받는다**(후보 2). 값은 `enum BuildPurpose { Screen, Collision }` 정도의 값 하나(이름은 후보).
- 물리 전용 메서드(`AddTrunkCollision`·`AddBoulderCollision`)는 `ToCanonical`을 직접 부른다(후보 5). 화면 전용 소품은 호출 쪽에서 용도가 화면일 때만 부른다(#7·#9~#13 가드를 호출 쪽 한 곳으로 옮긴다).
- `ToPosition`은 화면 의미만 남기고(`GridPosition`), 물리 의미는 `ToCanonical`만 갖는다. 공개 `ToCanonical`↔`ProjectCanonical` 정/역변환 계약은 그대로다.
- 화면 청크 작업(`_job`)이 여러 프레임에 걸치는 동안 충돌 빌드가 끼어들어도(Collision.cs:262 주석) **공유하는 가변 필드가 없으므로** 결과가 오염되지 않는다.
- 공유 모드를 남겨야 하는 이유는 현재 소스에서 발견하지 못했다. 발견되면: 예외 범위·근거·위험·검증·제거 계획을 문서화한 뒤에만 허용한다.
- 버퍼 되돌림(`_billboardBuffer` 등)은 충돌 용도에서 쓰기 도달이 없음을 T2 전 수동 열거로 확인한 뒤, 도달이 없으면 제거하고 있으면 용도별 버퍼로 분리한다.

### 2.4 T2 착수 전 읽기 전용 열거(선행 조건)
충돌 용도(`Collision`)가 통과하는 모든 메서드를 소스에서 손으로 열거한다(이 문서의 §1.1 표가 초안). 열거 결과가 §2.1의 14행 외의 새 읽기·버퍼 쓰기를 보여 주면 설계를 먼저 고친다.

### 2.5 T2 완료 조건
1. 충돌 청크 정점 해시가 T2 전후 같다(정규 좌표 경로 유지).
2. 화면 청크 정점 해시가 T2 전후 같다(화면 경로 유지).
3. **호출 순서 교환**: 화면 청크 하나를 만든 뒤 충돌 청크, 반대 순서 두 경우의 결과가 같다(공유 필드가 없으므로 같아야 한다).
4. **끼어들기**: 화면 `_job` 진행 중 `BuildCollisionChunk`를 호출한 뒤 `_job`을 끝낸 결과가 끼어들기 없는 결과와 같다.
5. 버퍼(`_billboardBuffer` 등)의 개수·내용이 충돌 빌드 전후 같다.
6. `ToCanonical`↔`ProjectCanonical`과 접지 상태(H4)가 유지된다. 면 전환·경계 이동(H3·H6)을 수행할 수 있다.
7. 신규 코드에 `DetailWorld`의 인스턴스 필드를 임시 값으로 바꿔 두고 하위 호출이 읽는 구조가 없다(A2-4 리뷰 후보 검사).
이번 A1에서는 구현하지 않는다.

---

## 3. T0 수집기와 향후 구조의 호환성 (P1-3)

### 3.1 수집기 의존성 [확인: 스크립트 열람]
r1·r2 수집기는 리플렉션(`BindingFlags.NonPublic | Public | Instance`)으로 게임 비공개 멤버에 접근한다. 아래는 `production/evidence/20261217-094105-T0-r2/scripts/`와 r1 `probe.cs`의 실제 접근이다.

| 수집기 | 실제 접근(비공개 필드/메서드) | 관찰하려는 의미 | 영향 단계 | 변경 후 수집 방법 후보 | 호환성 검증 |
|---|---|---|---|---|---|
| 10-snapshot.cs, r1 probe.cs | `DetailWorld._collisionMode` | 관찰 시점에 충돌 빌드가 새어 나갔는가(항상 false여야 정상) | **T2(필드 삭제)** | 구조적으로 불가능해지므로 `collisionLeak: 해당없음(구조적)`. 대체 증거: 충돌 정점 해시·`CollisionBuilds` 증가량 | v1·v2 수집기를 같은 HEAD(T2 전)에서 비교 |
| 10-snapshot.cs, r1 probe.cs | `DetailWorld._gridReference` | 공통 격자 기준(=면 너비) | T1·T2에서 위치 이동 가능 | `_surface.Width`(공개)로 대체 가능. 값이 같은지 확인 | 값 일치 |
| 10-snapshot.cs, 15-ready.cs | `SlotExplorer._covered` | `_covered`가 담은 값 그대로(`legacyCovered`). **지붕 아래와 같지 않다**: 두 곳에서 서로 다른 식으로 쓴다(§3.1.1) | **T3** | 어댑터가 §3.1.1의 의미 키별로 읽는다. **`_covered`가 없어졌다고 `InCave`·`IsArrivalReady`로 대체하지 않는다**(의미가 다르다). 기존 원본에서 못 얻는 의미는 `미수집` | 같은 HEAD에서 의미 키별 값 비교(§3.1.1 동치 조건). 동치가 아닌 쌍은 비교 대상이 아니다 |
| 10-snapshot.cs, 15-ready.cs, 20-set.cs, r1 probe.cs | `SlotExplorer._cutaway`(explorer 쪽 사본), `world.Cutaway`(공개) | 실제 월드에 적용된 단면, OFF 강제의 복원 대상 | **T3(사본 제거)** | §3.3 |
| 10-snapshot.cs, 15-ready.cs, 40-h7-run.cs | `SlotExplorer._buildingCave` | 동굴 지도 빌드 중인가(안정화 판정) | **T3**(소유자 이동) | 어댑터가 소유자(면 컨텍스트)를 따라 읽음. 의미 "빌드 중" 유지 | 같은 HEAD 동치 |
| 10-snapshot.cs, 15-ready.cs, 40-h7-run.cs | `SlotExplorer._streamRemaining` | 청크 큐 남은 수(안정화) | T4(변경 시) | 공개 `CountUnbuiltChunks` 후보 | 값 일치 |
| 10-snapshot.cs, 15-ready.cs, 40-h7-run.cs | `DetailWorld._job`, `_pending`, `_signatures`, `_chunks`, `_caveChanged` | 청크 작업 진행·서명·청크 목록 | **T4** | 어댑터가 필드 이름이 아닌 의미("작업 중", "서명 맵", "청크 키")로 매핑 | 서명 144개 일치 |
| 10-snapshot.cs | `DetailWorld.SignatureOf`(비공개 메서드) | 청크별 서명 값 | **T4**(정의 분리 시 시그니처 변경) | 어댑터가 이름 변경을 흡수. 의미는 `(stored, recomputed, near, passage)` 4값 | r2 `chunks[].storedSig/recomputedSig` 일치 |
| 15-ready.cs, 20-set.cs, _q1.cs | `SlotExplorer._u,_v,_feet,_shownFeet,_motor,_world,_surface`, 메서드 `TeleportMotor`·`Place` | 위치 지정·접지 | T3(면 단위 상태 이동) | 어댑터가 활성 면 컨텍스트를 거쳐 읽음 | 같은 위치 재현 |
| 00-restore.cs | `WorldSelectView.EnterSlot`·`ApplyNewSeed`(비공개) | 시드·슬롯 복원 | 거의 없음 | 유지 | 복원 값 일치 |
| 50-camtrace.cs | `WorldSelectView._cameraRig`, `_followFocus`, `_followVelocity`, `_cameraLift` | 카메라 정착 상태 | **T5**(설정 주입 시 필드 위치) | 정착 판정은 `Camera.main` 행렬 + 값 변화 없음으로 대체 | r2 6.5~12.3초 정착과 비교 |
| 10-snapshot.cs, _q2.cs | `_undergroundBlend`, `_torches`, `_torchLights`, `_lantern`, `_cave` | 조명·횃불·굴 지도 | T3 | 의미 매핑 | 값 일치 |

변경으로 깨지는 방식: 필드가 사라지면 `GetField`가 null → 수집기가 NullReference로 **실패한다(조용히 틀린 값을 쓰지는 않는다)**. 이름이 같고 의미가 바뀐 경우(예: `_covered`가 `NeedsFullCollision` 의미로 줄어듦)가 더 위험하므로 어댑터는 이름이 아닌 의미 계약을 쓴다.

### 3.1.1 상태 관찰 의미 대응표 (P1-1)
의미 키는 **검증 데이터 계약 후보**이며 게임 런타임에 같은 이름의 필드를 추가하라는 뜻이 아니다. 아래 "기존 실제 계산식"은 소스에서 직접 확인했다.

| 관찰 의미 키 | 기존 실제 계산식 | 갱신 시점 | 기존 T0 원본 필드 | 신규 수집 방법 | 동치 조건 | 미수집 처리 |
|---|---|---|---|---|---|---|
| `isUnderRoof` | `_surface.IsCovered(u,feet,v)` | 계산 시점마다(저장 안 함) | **없음** | 어댑터가 `DetailSurface.IsCovered`를 같은 `(u,feet,v)`로 직접 호출(Runtime 공개) | 같은 면·같은 정수 칸 | 원본에는 `미수집` |
| `isSunk` | `_surface.IsSunkAt(u,v)` | 계산 시점마다 | **없음**(`samples.logic.sunk`는 `SunkDepthAt` 깊이이며 `IsSunkAt`이 아니다) | 어댑터가 `IsSunkAt` 직접 호출 | 같은 칸 | `미수집`. 깊이 값으로 대신 채우지 않는다 |
| `inCaveSpace` | `IsCovered(...) \|\| IsSunkAt(u,v)` (SlotExplorer.cs:974) | `UpdateCave`의 `InCaveSpace` 호출 시 | **없음** | `isUnderRoof ∨ isSunk` 계산 | 두 입력이 있을 때만 | `미수집` |
| `legacyCovered` | 필드 `_covered`. **쓰기 두 곳**: `UpdateCave`(996) = `InCaveSpace`(**땅에 서 있을 때만**, 공중이면 갱신 안 함, 990), `TeleportMotor`(789) = `_surface.IsCovered`(구덩이 미포함) | 프레임·텔레포트마다 | `explorer.covered`(r1·r2 전 상태) ✅ | 같은 필드(어댑터 v1) 또는 신규 소유자의 같은 값 | 같은 HEAD·같은 상태 | T3 이후 필드가 없으면 `미수집`(다른 키로 대입 금지) |
| `needsFullCollision` | 현재는 `_covered`가 `underground` 인자로 `UpdateCollision`·`HasUsableCollision`에 전달(SlotExplorer.cs:760·792, 69) | 같음 | **없음**(입력인 `legacyCovered`는 있음) | 이름 분리 후 새 소유자의 값 | T3 이름 분리 직후(동작 불변)에만 `legacyCovered`와 동치 | D1 결정 전 `legacyCovered`와의 동치 가정 금지 |
| `inCave` | `_cutaway != null` (SlotExplorer.cs:529, **explorer 사본**) | `UpdateCave`가 `_cutaway`를 쓸 때 | `explorer.inCave` ✅ | T3에서 사본이 사라지면 정의가 `world.Cutaway`로 바뀔 수 있음 → **정의 변경으로 기록** | 강제 OFF 상태(B1·B3·C1·C3)에서는 구/신 값이 다를 수 있다 | 강제 OFF의 `inCave`는 구·신 비교 불가 |
| `seeThrough` | `_covered \|\| _cutaway != null` (SlotExplorer.cs:535) | 읽을 때 | **없음**(두 입력은 있음) | 두 입력으로 계산 | 입력 동치 | `미수집` |
| `worldCutawayActive` | `world.Cutaway != null` | 단면 setter 시 | `explorer.worldCutawayNull` ✅(부정) | 공개 `world.Cutaway` | 같음 | — |
| `arrivalReady` | `IsArrivalReady` = 근접 구획 미생성 0 ∧ `HasUsableCollision(_u,_v,_covered)` (SlotExplorer.cs:69) | 읽을 때 | **없음**(`15-ready.cs`는 `stable`을 따로 계산) | 공개 `IsArrivalReady` | 같은 반경·상태 | `미수집` |

상황별 값(소스 규칙과 T0 원본 관찰을 구분):
| 상황 | `legacyCovered` | `inCave` | `worldCutawayActive` | 근거 |
|---|---|---|---|---|
| 일반 지표(서 있음) | false | false | false | `UpdateCave`가 `InCaveSpace`=false 기록(소스, 원본 없음) |
| 실제 입구 구덩이 A | **true** | **false** | false | **원본**: `r2b-A-entrance-natural`: covered=true, inCave=false, worldCutawayNull=true |
| 지붕 아래 B 자연 ON(B0) | true | true | true | **원본** |
| 단면 강제 OFF(B1·B3, C1·C3) | true | **true**(explorer 사본 유지) | **false** | **원본**. `inCave`≠`worldCutawayActive` |
| 단면 강제 ON(B2·C2) | true | true | true | **원본** |
| 텔레포트 직후 | `IsCovered` 값(구덩이면 **false**, 다음 접지 프레임까지) | 이전 값 | 이전 값 | 소스(Teleport 789 vs UpdateCave 996), 원본에는 텔레포트 직후 프레임 별도 기록 없음 |
| 공중 | **직전 값 유지** | 직전 값 | 직전 값 | 소스(`UpdateCave` 990 반환) |
| 도착 로딩 중 | 위 규칙대로 | — | — | `arrivalReady`는 원본에 **미수집** |
**반례 요약**: `legacyCovered == inCave`는 A에서 거짓, `inCave == worldCutawayActive`는 B1·B3에서 거짓, `legacyCovered == isUnderRoof`는 구덩이(A)에서 거짓(입구는 `IsCovered`=false일 수 있음 [소스 추정], `isUnderRoof` 원본 미수집). 리팩토링 후 관찰 의미가 바뀌면(예: `inCave` 정의 이동) **기존 정의 유지 여부**와 **신규 동작 판단**(D1)을 구분해 기록하며, D1은 이번에도 확정하지 않는다.

### 3.2 검증 구조의 책임 분리
```
[기존 T0 수집기 (원본 보존)]            [변경 이후 수집기(어댑터 v2)]
  r1 probe.cs, r2 scripts/*              버전별 어댑터: v1(현행 필드) / v2(현행+신규 이름 둘 다 인식)
        │ raw JSON(원본 그대로)                │ raw JSON(수집기 버전·데이터 형식 버전 표기)
        └──────────┬───────────────────────────┘
          [변환기: raw → 공통 관찰 형식 observation/1]   ← 원본을 덮어쓰지 않고 읽어서 변환
                     │
          [공통 비교 도구] 조건 일치 판정 → 값 비교 → 판정 6종(§5.3)
```
- 공통 관찰 형식에는 **게임 private 필드명이 들어가지 않는다**. 필드명 대신 의미 키를 쓴다.
- 게임 코드는 `tools/`·수집기·AI 도구에 의존하지 않는다. 검증용 런타임 인터페이스를 추가하지 않는다(리플렉션 어댑터가 수집기 쪽에 있다).
- **수집기 수정과 게임 동작 변경을 같은 단계에서 하지 않는다.** 순서: ① 어댑터 v2를 현행(변경 전) 게임에서 v1과 같은 값을 내는지 같은 HEAD에서 확인 → ② 게임 변경 → ③ 같은 어댑터 v2로 측정.

공통 관찰 형식 `observation/1`(후보):
| 영역 | 필드 | 설명 |
|---|---|---|
| 식별(비교 거절에 쓰지 않음) | `schema`, `collectorVersion`, `runId`, `head`, `branch`, `date` | 기록·추적용 |
| 고정 조건 | `seed`, `slot`, `faceUp`, `rotationHistory`, `anchor{u,v,feet}`, `camera{view[16],proj[16],ortho,orthoSize,pixelW,pixelH}`(스냅샷 시점 카메라, §5.1.1), `capture{renderFrame,renderW,renderH,view[16],proj[16],imageW,imageH,pixelOrigin,yAxis}`(캡처가 있을 때만), `timeScale`, `chunkReady{job,pending,streamRemaining,buildingCave}` | 비교 전에 일치를 확인 |
| 상태 의미(§3.1.1) | `isUnderRoof, isSunk, inCaveSpace, legacyCovered, needsFullCollision, inCave, seeThrough, worldCutawayActive, arrivalReady` 각각 `값` 또는 `미수집` | 의미 키별 비교. 미수집을 다른 키로 채우지 않는다 |
| 의도적 변경 | `cutaway: natural \| forcedOff \| forcedOn`, `cutawayHeld{frames,reverted,fired}` | 검사별 허용 차이 |
| 표본 | `samples[]{id, space, face, position[3], unit}`, `space ∈ {logical, faceLocal, canonical, display, unityWorld, viewport, pixel}` | 1부 §5의 좌표 공간과 일치 |
| 청크 | `chunks[]{key, sig, near, passage, vhash}`, `collisionChunks[]{key, face, vcount, icount, vhash, localToWorld[16]}` | 서명·메시 해시 |

### 3.3 단면 검사의 분리와 강제 전환 계약 (P1-3)
**두 검사는 별개의 계약이며 한쪽 통과가 다른 쪽 통과를 뜻하지 않는다.**

| | 검사 A — 자연 상태 회귀 | 검사 B — 동일 위치 단면 전환 회귀 |
|---|---|---|
| 목적 | 변경 전후 **각 위치의 자연 상태**와 화면 결과 보존 | **같은 위치**에서 OFF→ON→OFF 때 공통 지형 위치 불변·단면 실제 발동 |
| 위치 | 입구 A(u=732.635, v=1762.517, feet=2326, 침하 7), 지붕 아래 B(u=731.5, v=1762.5, feet=2326, 침하 1), 보조 C(u=704.5, feet=2312). **서로 다른 위치·지형** | 한 위치(B 또는 C)에서만 |
| 고정 조건 | 시드·슬롯·면·카메라·준비 상태, 위치별로 변경 전후 동일 | 위 + 같은 위치·높이·카메라 |
| 판정 입력 | `worldCutawayActive`·표본(display/canonical)·서명·메시 해시의 위치별 변경 전후 값 | 강제 OFF/ON/OFF 사이의 표본 불변(최대 차 0), **발동 확인**, **유지 확인**, **자연 복원** |
| 통과가 뜻하는 것 | 각 위치의 자연 동작 보존 | 단면 전환이 좌표·표본을 바꾸지 않음 |
| 통과가 뜻하지 않는 것 | 동일 위치 전환 회귀 없음 | — |
A와 B는 위치와 침하량이 달라(A 침하 7, B 침하 1) 서로를 대체하지 못한다. 보고서에는 항상 검사 A·B를 **따로 적고**, B가 비교 불가·미검증이면 그렇게 쓴다(A 통과로 덮지 않는다).

**기존 T0 강제 전환의 의존성(소스 확인)**: OFF=`world.Cutaway=null`, `SlotExplorer._cutaway`(explorer 사본)는 유지. 다음 `Tick`의 `UpdateCave`(SlotExplorer.cs:1018)는 `cutaway.DiffersFrom(_cutaway, …)`가 거짓이라 `world.Cutaway`를 다시 쓰지 않는다. 즉 **OFF 유지가 사본에 의존한다**.

**T3에서의 위험**: 사본 제거 후에는 `UpdateCave`가 `world.Cutaway`(null)와 비교해 같은 Tick 안에서 단면을 되살린다. 한 Tick의 순서는 `UpdateCave` → `UpdateUnderground` → `StreamNearbyFaces`(1부 §2.4)이므로, 수집기가 Tick **앞**에서 null을 써도 `UpdateCave`가 먼저 되살린 뒤 `Stream`이 서명을 읽고, **뒤**(`LateUpdate`)에서 써도 그 프레임의 청크 입력은 이미 ON을 본다 [순서 근거 추정, 미실증]. 따라서 **수집기 쪽 사본·쓰기만으로 "게임이 단면을 되살리지 않는다"를 보장한다고 단정하지 않는다**. 사본을 검증용으로 되살리는 것도 하지 않는다(제거 대상 이중 상태 재도입 금지). 런타임 동굴 규칙은 검증 편의로 바꾸지 않는다.

**T3 게이트(검사 B의 실증과 실패 처리)**
1. **T3 코드 변경 전**: 기존 강제 전환 계약의 의존성(위)을 재확인하고, 변경 전 기준선(r2의 B0~B3·C0~C3)을 보존·참조한다.
2. **T3 첫 하위 단계는 사본 제거가 아니라 실증**: 외부 제어 후보(수집기 쓰기 시점, 갱신 순서·상태 소유권에 근거한 평가)가 **사본 없이도** `reverted=false`·`fired=true`를 만드는지 격리 복사본에서 실증한다. 후보를 순서·소유권 근거 없이 채택하지 않는다.
3. 실증에 **성공**하면 검사 B를 그 방법으로 수행. **실패**(유지 불가)하면: 검사 B는 해당 버전에서 **비교 불가/미검증**으로 기록하고 H5·H7의 해당 비교도 같은 판정이다. 이때 T3는 **기존 경로 유지**(`_cutaway` 사본 제거를 보류)하거나 **별도 판단 요청**(디렉터·외부 검토에 "검사 B 확보 불가, 수용 여부" 요청) 중 하나로 멈춘다.
4. 검사 B가 확보되지 않은 상태에서 **T3 완료와 T4 진입을 자동 승인하지 않는다.** 검사 A만 통과한 T3는 "조건부(검사 B 공백)"로 기록하고 공백을 수용한다는 명시적 결정(별도 판단)이 있어야 T4를 시작한다.
5. 실제 단면 발동이 확인되지 않으면(`fired=false`) 통과하지 않는다(미발동, §5.3).
복구: 하위 단계 2가 실패하면 T3 변경 커밋을 되돌리고(사본 제거는 아직 안 했으므로 되돌릴 것이 거의 없다) 동굴 소유권 분리(§4)는 검사 B와 무관하게 별도 단계로 진행할 수 있는지 외부 검토에서 정한다.

| 상태 | 정의 | 수집 방법 |
|---|---|---|
| 자연 | 게임 규칙이 정한 상태(입구 A=OFF, 지붕 아래 B=ON) | 위치만 지정, 아무것도 건드리지 않음. **검사 A의 기준선** |
| 강제 OFF/ON | 같은 위치에서 단면만 바꾼 상태 | 검사 B 전용. 설정 후 N프레임 매 프레임 `world.Cutaway`를 기록해 `reverted`·`fired` 판정 |
| 종료 후 복원 | 자연 상태로 복귀 | 시작 값과 같은지 확인 |

### 3.4 단계별 회귀 검증 유지 계획 (P1-2)
**충돌 메시 기준선은 기존 T0에 없다**(`10-snapshot.cs`는 화면 `MeshFilter.sharedMesh`만 수집, `MeshCollider` 접근 0건 — 확인). T1-b·T1-e가 의존하므로 순서를 다음처럼 통일한다. **기존 T0 전체를 다시 측정하지 않고, T1 직전에 충돌 기준선만 추가로 확보한다.**

| 시점 | 수행 내용 |
|---|---|
| A2 | 충돌 메시 관찰 형식(§3.4.1), 비교 규칙, 실패 픽스처(충돌 분기 오연결·메시 누락·해시 비결정) 준비. 수집기 자체는 구현하지 않는다 |
| **T1 게임 코드 변경 전** | ① 충돌 정점 수집기를 **기존(변경 전) 게임 코드에서** 준비 ② 수집기 자체 검증: 같은 HEAD에서 두 번 수집해 해시 동일(결정성), 충돌 빌드가 실제 실행됨(`CollisionBuilds` 증가), 예상 청크 키 존재 ③ 기준점 A·B·C의 충돌 기준선 확보(화면 T0 기준선과 별개 증거) |
| T1 게임 코드 변경 후 | **같은 수집기**로 전후 충돌 메시 비교(T1-b), 오연결 픽스처로 실패 검출(T1-e) |
| T2 게임 코드 변경 전 | 어댑터 v2가 현행 게임에서 v1과 같은 값(충돌 해시 포함) |
| T2 게임 코드 변경 후 | 공유 모드 제거 결과(호출 순서 교환·끼어들기) + 충돌 메시 비교 |
**T1 시작 조건**: 충돌 수집기가 없거나 기준선이 없으면 **T1 변경을 시작하지 않는다.** 게임 코드에 검증 전용 API를 먼저 추가하지 않는다(공개 멤버만 사용: §3.4.1). 이번 A1에서는 수집기 구현과 Unity 측정을 하지 않는다.

| 단계 | 기존 수집기 유지 | 바꿀 수집 부분 | 호환성 확인 시점 | 실패 시 처리 |
|---|---|---|---|---|
| A2 | v1 보존, 변환기·비교 도구 신규 | 변환기가 r1·r2·r2.1 raw를 observation/1로 읽기(§3.1.1 `미수집` 표기) | A2 픽스처(원본 파일 입력) | 변환 불가 필드 `미수집`, 통과 금지 |
| T1 | v1(화면)+**신규 충돌 수집기** | 충돌 정점 수집 추가 | 변경 **전** 기존 코드에서 수집기 검증·기준선 | 수집기·기준선 없으면 T1 시작 금지 |
| T2 | 어댑터 v2(v1+v2 이름 인식) | `_collisionMode` 읽기 제거(구조적 해당없음) | **게임 변경 전** 같은 HEAD에서 v1=v2 | 불일치면 수집기 수정, 게임 변경 금지 |
| T3 | 어댑터 v2 | `_covered`·`_cutaway`·`_buildingCave`를 §3.1.1 의미 키로 매핑. 검사 B는 §3.3 게이트 | 게임 변경 전 v1=v2(의미 키별) | 검사 B 실증 실패 시 §3.3-3 |
| T4 | 어댑터 v2 | `SignatureOf`·`_job`·`_pending` 의미 매핑 | 변경 전 같은 HEAD 동치 | §3.4.2 |
| T5 | 어댑터 v2 | 카메라 필드 이동 | 변경 전 | 정착 판정 불일치면 중단 |
| T6 | v1·v2 | 전체 비교 | 마지막 | 비교 불가는 사유 기록 |

#### 3.4.1 충돌 메시 관찰 형식(후보)
| 항목 | 규칙 |
|---|---|
| 화면/충돌 구분 | 화면: `MeshFilter.sharedMesh`(청크 GameObject). 충돌: 월드 하위 `Collision` 루트의 `Collision {x},{y}` 자식(레이어 `DetailWorld.CollisionLayer`=2)의 `MeshCollider.sharedMesh`(Collision.cs:16·308~310) |
| 정점·인덱스 | `Mesh.vertices`(float3 배열)와 `Mesh.triangles`/인덱스(UInt32 포맷, `indexFormat`) 그대로 |
| 청크 키·면 | 키=이름의 `{x},{y}`(=`BuildCollisionChunk`의 `key`), 면=그 월드의 `faceUp`. 화면 청크 키와 같은 규칙 |
| 좌표계 | 정점은 **충돌 루트의 로컬 좌표**. 루트에 `localRotation = Inverse(_viewRotation)`(Collision.cs 주석)이 있어 월드 좌표와 다르다 → `vertices`는 로컬로, `localToWorld[16]`을 따로 기록. 비교는 로컬 정점 해시(전후 같은 회전이면 월드와 동치) |
| 해시 입력 범위 | 정점 float을 IEEE 비트로, 인덱스 UInt32 그대로, 개수 포함. 반올림 없음. 결정성은 같은 HEAD 두 번 수집 해시 동일로 **수집기 검증 단계에서 확인**(미실증) |
| 존재·누락 | 기준선에 있던 키가 전에 없으면 **실패**(필수 표본 누락). 기준선 자체에 충돌 청크가 0개면 `표본 없음`(3) |
| 충돌 빌드 실행 확인 | 수집 직전 `ClearCollision()`(공개) 후 `UpdateCollision(...)`(공개)으로 새로 빌드하고 `CollisionBuilds`(공개) 증가를 확인. 증가 0이면 **미발동**(2) |
| 기준점 | A·B·C와 같은 `(u,v,feet)`·`underground` 인자·예산. 값 불일치는 비교 불가 |

#### 3.4.2 T4 서명 비교의 목적 구분
| 시점 | 목적 | 기준 | 요구 |
|---|---|---|---|
| T4 **변경 전**, 같은 HEAD, 수집기 동치 확인 | 수집기가 기존 의미를 그대로 읽는가 | T0 r2: 서명 144(근접 9·원거리 135·통로 0), 메시 내용 변경 0 | **144개 서명·의미 일치**(이것은 수집기 검증이지 게임 합격 기준이 아니다) |
| T4 **변경 후** | 최적화가 동작을 바꾸지 않았는가 | 같은 키의 화면 메시(`fullHash`)·충돌 메시·가시성 7개 개념 | **서명 144 일치를 요구하지 않는다**(서명이나 갱신 수는 의도적으로 달라질 수 있다). 메시·충돌·가시성 동등 + 불필요한 재생성 감소(수치 목표는 D2 결정 전 "측정 보고 + 합격 보류") |
기존 기준값(144)과 변경 후 합격 조건을 구분하며, 변경 후 144 유지를 강제하는 기준을 만들지 않는다.

---

## 4. 동굴 지도 빌드의 면별 소유권과 수명 (P1-4)

### 4.1 소스 추적 [확인], 재현 여부는 [추정]
| # | 사실 | 근거 |
|---|---|---|
| a | `BeginCaveBuild`가 `new CaveMap(_walker, InCaveSpace, …)`로 **그 순간의 활성 면 `_walker`**를 `CaveMap._walker`에 보관한다 | SlotExplorer.cs:1047~1050, CaveMap.cs:45·62 |
| b | `InCaveSpace`는 **인스턴스 메서드**이고 본문이 필드 `_surface`(활성 면)를 읽는다. 이를 델리게이트로 `CaveMap._isCovered`에 넘기므로 지도 확장 중 `_surface`가 바뀌면 **다른 면 표면**으로 판정한다 | SlotExplorer.cs:974~977, CaveMap.cs:38 |
| c | `SetActiveFace`는 `_surface/_world/_walker/_faceFrame`만 교체한다. `_buildingCave`·`_caveOrigin`·`_nearCaveProbe`·`_openSkySeconds`·`_cutaway`·`_covered`는 **초기화하지 않는다** | SlotExplorer.Faces.cs:150~158 |
| d | `AdvanceCaveBuild` 완료 시 `_world.Cave = _buildingCave`를 쓰는데 `_world`는 **그 시점 활성 면 월드**다 | SlotExplorer.cs:1074~1078 |
| e | `UpdateCave`의 재빌드 조건이 `_buildingCave == null`이라, 이전 면 빌드가 끝나기 전에는 새 면이 자기 지도를 시작하지 못한다. 거리 비교(`_caveOrigin`)는 **면이 바뀐 뒤에도 이전 면 좌표와** 한다 | SlotExplorer.cs:1000~1006 |
| f | 단면 `_cutaway`가 면마다가 아니라 explorer에 하나라, 새 면에서 `cutaway.DiffersFrom(_cutaway)`가 거짓이면(같은 청크·같은 층) **새 면 월드에 단면이 적용되지 않는다** | SlotExplorer.cs:1018~1023, CaveCutaway.cs:43 |

위험 경로: 면 A에서 지도 빌드 시작 → 빌드 중 `TryChangeFace`로 면 B 활성 → 이후 `AdvanceCaveBuild`가 (b)의 B 표면으로 A의 지도를 확장 → 완료 시 (d)로 **A의 지도가 B 월드에 적용**될 수 있다. 실제 게임에서 이 경로가 발생했다는 관측은 없다. 지도 한 번의 빌드는 프레임당 예산(`CaveBuildMillisecondsPerFrame`)으로 여러 프레임에 걸치므로 **발생 조건은 "굴 지도 빌드 중 면 모서리를 넘는 순간"**이고, 재현은 미시도다. 구조적 위험으로 기록하며 **재현된 결함으로 단정하지 않는다**. T3가 이 구조를 만지기 전에 격리 장면에서 재현 시도 후 수정 여부를 정한다.

### 4.2 소유권 설계(후보)
| 항목 | 설계 |
|---|---|
| 생성 요청의 소유 면 | **면 컨텍스트**(`FaceContext`, 이미 면별로 생성·소유됨, Faces.cs:128). 빌드는 소유 면의 표면·보행기·월드만 사용 |
| 시작 시점의 표면과 이동 규칙 | 빌드가 시작되는 면의 `DetailSurface`·`FaceWalker`를 **생성 시 고정**하고 `InCaveSpace`를 활성 면 필드가 아닌 소유 표면에 묶는다(델리게이트가 필드를 읽지 않게) |
| 입력 데이터 수명 | 표면·보행기는 면 컨텍스트와 같은 수명(슬롯 종료·시드 변경 시 컨텍스트와 함께 폐기, WorldSelectView.cs:746) |
| 생성 중 상태의 소유자 | 같은 면 컨텍스트: `Building`(진행 중 지도), `Origin`, `NearProbe`, `OpenSkySeconds` |
| 완료 결과의 대상 월드 | **소유 면의 월드**(활성 면이 아니어도). 지도는 소유 면 좌표 기준이므로 그 면에서만 유효 |
| 적용 유효성 | 소유 면 컨텍스트가 살아 있고 해당 `Building` 참조가 그대로일 때만 적용 |
| 면 변경 시 | 빌드는 **중단하지 않고 소유 면에 남긴다**. 진행(`Advance`)은 활성 면 것만 한다 → 비활성 면의 빌드는 일시 정지(비용 없음). 다시 활성이 되면 이어서 진행 |
| 이전 면 재진입 | 그 면의 `Cave`·`Cutaway`·`Building` 상태가 그대로 있어 자연히 복원 |
| 오래된 결과의 적용 방지 | 결과는 소유 면에만 쓰므로 다른 면에 쓸 수 없다. 시드 변경·슬롯 이탈은 컨텍스트 폐기로 `Building`이 함께 사라진다 |
| 취소·폐기 책임 | `FaceContext.Dispose`(이미 면 월드를 정리하는 곳). 별도 취소 토큰·스레드 불필요 |
**비교한 대안**: (1) 면 전환 시 기존 빌드를 취소·재생성 — 면 왕복마다 재빌드 비용(약 49ms 분량, CaveMap.cs 주석)이 반복돼 동작이 달라짐. (2) 요청에 소유 면 id·버전을 담고 완료 시 불일치면 폐기 — 폐기된 빌드의 비용이 낭비되고 면 컨텍스트가 이미 소유 구조라 중복. (3) 채택: 면 컨텍스트가 소유. 멀티스레드·비동기 프레임워크·작업 관리자는 도입하지 않는다.

### 4.3 `CaveObservation`의 역할 분해
r1의 이름 `CaveObservation`은 "관찰 입력"과 "상태 기계"를 한 이름에 담아 혼동을 낳았다. 역할을 나눠 재정의한다.

| 역할 | 담당 | 새 타입? |
|---|---|---|
| 프레임 관찰 입력값 | 메서드 인자 `(here, feet, grounded, deltaTime)` | 아니오(값 4개) |
| 순수 상태 전환 규칙 | Runtime 클래스 한 개(후보명 `CaveTracker`): 입력 → 결정(지도 시작/단면 값/해제/유지) | **예, 1개** |
| 여러 프레임에 걸치는 상태 | 같은 클래스(면 하나당 인스턴스 하나, `Origin`·`NearProbe`·`OpenSkySeconds`·진행 중 `CaveMap`) | 위와 같음 |
| 지도 생성 작업 | **기존 `CaveMap`**(`Advance`) 그대로. 프레임당 시간 예산 루프(Stopwatch)는 SlotExplorer에 남긴다 | 아니오 |
| Unity 객체 적용 | SlotExplorer가 결정을 소유 면 월드의 `Cave`/`Cutaway`/`NotifyCaveGrown`에 반영 | 아니오 |
순수 클래스 조건: UnityEngine 의존 없음. 표면(`DetailSurface`)·보행기(`FaceWalker`)는 이미 Runtime이라 생성 시 **자기 면 것을 받는다**(활성 면을 숨은 입력으로 읽지 않음). 시간은 `deltaTime` 인자. 동일 입력 재현 가능. **현행 규칙을 그대로 옮기며 새 규칙을 만들지 않는다**(24칸 이동·바닥 불일치·구덩이 분기·0.4초 유지·입구 근처 미리 열기). 이름은 후보이며 책임 하나(굴 상태 전환)를 가진다. 계획 원본이 말한 "프레임 값 읽기"와 "상태 전이"를 분리한다.

### 4.4 T3 후속 검증(구현 시)
면 전환 중 빌드 / A→B→A 빠른 왕복 / 완료 직전 슬롯 이탈 / 시드 변경·폐기 / 이전 면 지도·단면 복원 / **다른 면 결과가 현재 면에 적용되지 않음**(소유 면 id 비교) / 구덩이와 지붕 아래의 기존 동작 차이 보존(D1은 별도). 순수 규칙은 EditMode 테스트(현행 기록 테스트 → 분리 후 동일 결과, §6.5 구분).

---

## 5. A2 데이터 계약과 판정 (P2-1·P2-2)

### 5.1 실제 입력 구조 대응표 [확인: JSON 열람]
| 공통 의미 | r1 원본 경로 | r2 원본 경로 | r2.1 분석 필드 | 필수 | 누락 처리 |
|---|---|---|---|---|---|
| 실행 식별(HEAD) | `run.json.head`, `branch`, `runId` | `run.json.head`, `raw/env-*.json.head`, `gameCodeBaseline` | `run.json.head`, `gameCodeBaseline`, `r1EvidenceCommit` | 기록용 | 없으면 `미기록`(거절 사유 아님) |
| 시드·슬롯 | `run.json.seed/slot`, 표본 `seed/slot` | `run.json.seed/slot`, `raw/*-before.json.explorer.seed/slot` | (입력 참조 해시만) | **필수(고정 조건)** | 없으면 비교 불가 |
| 면(faceUp) | `run.json.faceUp`, `sample-*.json.faceUp` | `raw/*-before.json.explorer.faceUp` | — | 필수 | 비교 불가 |
| 기준 위치 | `run.json.foot{u,v,feet}`, 표본 `u,v,feet` | `run.json.points{A,B,C}`, `before.json.explorer{u,v,feet}` | — | 필수 | 비교 불가 |
| 스냅샷 카메라 | `run.json.camera{pos,rot,ortho,fov,screen,viewHalfHeight}`, 표본 `camPos,camRot,camOrtho,camSize` | **`run.json`에는 없음**. `raw/*-before.json.camera{view[16],proj[16],ortho,orthoSize,pixelW,pixelH,screenW,screenH,pinned}` (**1920×1080**) | — | 필수 | r2는 `before.json` 경로로 읽는다 |
| 캡처 렌더 | — | `raw/*-ring.json.entries[]{n,frame,view,proj,pixelW,pixelH,target}` 중 **1280×720** 항목(2개) | — | 픽셀 비교 시 필수 | 연결 불명이면 §5.1.1 |
| 최종 이미지 | PNG(`a-off.png` 등) | `captures/*.png`, `captures/overlay/*-overlay.{json,png}` (**1280×720**, 확인) | — | 픽셀 비교 시 | — |
| 단면 상태 | 표본 `mode`, `worldCutawayNull`, `explorerCutawayNull` | `before.json.explorer.worldCutawayNull/explorerCutawayNull` | (`natural` 레이블) | 필수(의도적 변경 조건) | 비교 불가 |
| 표본 | `sample-*.json.samples[]{id,u,v,h,screen[3],screenH1[3],canonical[3],sunk}` (25개, 공간 2개) | `before.json.samples[]{id,kind,logic{u,v,h,column,sunk,surfaceH},canonical[3],display[3],displayH1[3]}` (51개), `captures/overlay/*.json.projected[]{id,kind,px,py,inFrustum}` | `out/h5-visibility-scope.json.perState[]` | 필수 | id 누락·중복=§5.3 |
| 청크 서명·메시 | `sample-*.json.signatures`, `chunkCount` | `before.json.chunks[144]{key,storedSig,recomputedSig,near,passage,vhash,fullHash,verts,tris}` | `out/alignment-*.json`, `h7-r21-*.json` | 필수(T4) | 비교 불가 |
| 준비 상태 | `sample-*.json.chunkCount` | `before.json.ready{jobActive,pendingList,streamRemaining,buildingCave,caveChanged}` | `sampleCheck.phasesWithAllExpected` | 필수 | 비교 불가 |
| 시간·프레임 | `sample-*.json.frame` | `before.json.{frame,timeScale,deltaTime,fixedTime}` | `lag.{work,dt}` | 필수(perf) | 비교 불가 |
| 가시성 | — | `overlay.projected[].inFrustum`, `before.json.hero.meshNearest` | `h5-visibility-scope.json.concepts[7]` | H5만 | §5.3 |
**수정 사실**: ① 표본 식별 키는 `sampleId`가 아니라 **`id`**(r1·r2·overlay 공통). ② 공간은 r1이 `screen`/`canonical`, r2가 `display`/`canonical`로 **이름이 다르다**(같은 의미: 화면 배치 vs 정규). 변환기가 `display ≡ screen`으로 대응시킨다. ③ 단위는 r1·r2 모두 "블록×0.5=월드 유닛"이 아니라 **월드 유닛으로 이미 환산된 값**(`screen`/`canonical` 예: -232.25)이며 논리 좌표 `u,v,h`는 칸 단위, 1칸=0.5 월드 유닛(r2.1). A2는 각 필드의 단위를 `unit`으로 명시해 변환한다.

### 5.1.1 해상도와 캡처 연결 계약 (P2-2의 7.2)
T0 r2 원본 재확인(`camera-resolution-check.txt`): `before.json.camera.pixelW/H`=1920×1080(스냅샷 시점), `ring.json` 항목 중 1280×720이 2개(프레임 5053·5075, 상태 A), 최종 PNG와 오버레이 PNG·JSON은 1280×720. 링 6항목의 `view`·`proj`는 스냅샷 `camera.view/proj`와 **모두 일치**(핀 고정)하므로 행렬은 같고 해상도만 다르다.

| 개념(observation/1) | 의미 | T0 원본 근거 | 비고 |
|---|---|---|---|
| `display.editorScreen` | 에디터·게임 화면 해상도 | `camera.screenW/H` (1920×1080) | 픽셀 환산에 쓰지 않는다 |
| `snapshotCamera` | 관찰 시점 카메라 | `before.json.camera` (1920×1080, view/proj) | 좌표 공간 계산용 행렬 |
| `capture.renderW/H`, `renderFrame`, `view`, `proj` | **실제 캡처가 그려진** 렌더 대상 | `ring.json.entries[]` 중 1280×720 항목 | 어느 항목이 PNG에 대응하는지는 **기록돼 있지 않다**(두 항목 5053·5075) → 연결 [미확인] |
| `imageW/H` | 최종 PNG 크기 | PNG 헤더 1280×720 | 오버레이 JSON `width/height`와 일치 확인 |
| `pixelOrigin`, `yAxis` | 픽셀 좌표 원점·Y 방향 | 오버레이 `px,py`만 있고 원점·방향 기록 없음 | **[미확인]**. 좌표 비교 전 변환기가 명시해야 하며 모르면 픽셀 비교는 비교 불가 |
규칙: ① **픽셀 좌표 환산은 `capture.renderW/H`**(없으면 `imageW/H`)로 한다. ② `ring` 항목과 캡처의 연결은 `renderFrame`(또는 동등한 연결 정보)이 기록된 경우만 인정한다. 항목이 여럿이고 연결 정보가 없으면 같은 해상도·같은 행렬이어도 **픽셀 비교는 비교 불가/미검증**으로 처리한다(행렬 동일은 연결의 증거가 아니라 조건). ③ 스냅샷 해상도와 캡처 해상도가 다르다는 사실만으로 정상 실행을 실패 처리하지 않는다. ④ 종횡비가 같고 행렬이 같을 때만 스냅샷 행렬로 캡처 픽셀을 환산하는 것이 허용되며, 그 사실을 기록한다(T0 r2는 둘 다 만족).

### 5.2 비교 조건 3분류
| 분류 | 항목 | 규칙 |
|---|---|---|
| **실행 식별** | HEAD, 브랜치, 실행 ID, 날짜, 수집기 버전, 데이터 형식 버전 | 기록·추적. **HEAD가 달라도 비교를 거절하지 않는다**(리팩토링 전후 비교의 정의) |
| **고정 비교 조건** | 시드, 생성 설정, 슬롯·면, 회전 이력, 기준 위치·높이, 카메라(행렬·해상도), 시간·애니메이션 조건, 청크 준비 상태 | 검사마다 필요한 항목과 동일성 기준(정확 일치/허용 오차/해시)을 명시. 불일치=**비교 불가** |
| **의도적 변경 조건** | 단면 OFF/ON, 비교 대상 구현 버전, 그 검증이 명시적으로 바꾸는 입력 | 검사별 허용 차이를 목록으로 명시. 목록 밖의 차이는 허용하지 않는다 |
검사별 고정 조건 예: H2(좌표) = 시드·슬롯·면·기준 위치 정확 일치, 카메라 불필요. H5(화면 판독) = 위 + 카메라 행렬·해상도 일치. H7(성능) = 위 + 준비 상태·`timeScale`, 비교 값은 분포(중앙값·P95)이며 합격 수치는 D2 결정 전까지 보류(§6).

### 5.3 A2 판정표와 판정 어휘
판정 어휘와 종료 코드(**새 검사기**, 기존 `verify.ps1`과 같은 우선순위 1 > 3 > 2 > 0):
| 판정 | 뜻 | 종료 코드 |
|---|---|---|
| 통과 | 정상 발동·정상 비교·기대 일치 | 0 |
| 실패 | 회귀·위반·필수 호출 누락(정상 발동 후)·필수 표본 소실·NaN/Infinity·중복 | 1 |
| 표본 없음 | **애초에** 비교 가능한 공통 표본을 수집하지 못함 | 3 |
| 비교 불가 | 고정 조건 불일치·변환 불가·강제 상태 유지 실패·연결 불명 | 2 |
| 미검증 | 수집기·환경 오류로 검사를 실행하지 못함 | 2 |
| 미발동 | 필수 경로가 **발동할 입력 조건을 확보하지 못함** | 2 |
여러 판정이 겹치면 우선순위(1 > 3 > 2 > 0)로 합친다.

| 상황 | 기대 판정 |
|---|---|
| 동일 조건·동일 필수 표본·정상 좌표 | 통과(0) |
| 동일 조건에서 좌표 변조 | 실패(1) |
| **수집 성공 후** 필수 표본이 일부 또는 **전부** 사라짐 | **실패(1)** (표본 없음 3으로 낮추지 않는다) |
| 처음부터 비교 가능한 표본을 수집하지 못함(기준선·변경 후 모두 0) | 표본 없음(3) |
| 기준(고정) 조건 불일치 | 비교 불가(2) |
| 수집기 오류(예외·빈 출력)·환경 문제로 실행 못 함 | 미검증(2) |
| NaN·Infinity 포함 | 실패(1) |
| 필수 표본 id 중복 | 실패(1) |
| 필수 경로가 발동할 입력 조건을 확보하지 못함(예: 충돌 빌드 증가 0, 단면 `fired=false`) | **미발동(2)** |
| **정상 발동 조건을 충족했는데** 필수 호출이 없음 | **실패(1)** |
| 화면 경로가 물리 API를, 물리 경로가 화면 API를 잘못 호출 | 실패(1) |
| 정상 실행 + 예상 경로 호출 확인 | 통과(0) |
| 의도적으로 다른 단면 상태 | 해당 검사의 허용 차이면 통과, 아니면 실패 |
| HEAD만 다르고 고정 조건 동일 | 비교 가능 |
| 강제 단면이 N프레임 안에 풀림(`reverted`) 또는 `fired=false` | 비교 불가/미발동(2), **다른 검사의 통과로 덮지 않음** |
H5는 한 이름 "보임"으로 합치지 않고 7개 개념(표본 존재, 청크 메시 존재, 메시 거리, 화면 범위 `inFrustum`, 기하학적 가림, 렌더러 상태, 실제 화면 식별)을 **별도 필드·별도 판정**으로 둔다(`h5-visibility-scope.json.concepts`). 한 개념의 통과가 다른 개념의 통과를 뜻하지 않는다. 신규 검사기 판정은 `verify.ps1`의 판정과 **별도**이며 §5.4가 우선한다.

### 5.4 기존 필수 테스트 FAIL 계약(보존) [확인]
출처: `tools/lib/Judge-TestResult.ps1`, `docs/harness/verification.md`, `tools/fixtures/results/expectations.csv`(픽스처 `required-missing`=FAIL/1, `required-skipped`=FAIL/1, `zero-tests`=NO_TESTS/3, `partial-pass`=INCOMPLETE/2).

| 기존 게임 테스트 러너(`verify.ps1`, 변경하지 않음) | 판정 |
|---|---|
| 필수 케이스(`tools/required-tests.txt`의 **유효 목록**)가 XML에 없음 | **FAIL(1)** |
| 필수 케이스가 Passed 아님(Skipped/Inconclusive 포함) | **FAIL(1)** |
| failed>0, 타임아웃, XML 없음·깨짐·수치 불일치, Unity 종료코드≠0 | **FAIL(1)** |
| total=0 | NO_TESTS(3) |
| 필수 아닌 skipped/inconclusive 존재 | INCOMPLETE(2) |
| 대화형 NOT_RUN / NOT_CONNECTED | 2(배치에서는 종료 코드 무관 규칙 유지) |
| 신규 아키텍처 검사기(A2, 새 `tools/check-*.ps1`) | 판정 |
|---|---|
| 규칙 위반(허용 외 참조·순환·Runtime의 Unity 사용) | 실패(1) |
| 규칙 해석 불가(없는 GUID 등)·조건 불일치 | 비교 불가/판정 불가(2) |
| 검사 대상 0개 | 3 |
| 검사기 자체 오류 | 미검증(2) |
**규칙**: 새 검사기의 2(판정 불가)는 `verify.ps1`의 FAIL을 약화하거나 덮지 않는다. 두 도구는 **별도 종료 코드**를 내고, 통합 보고는 둘 중 큰 우선순위를 그대로 보여 준다(1 > 3 > 2 > 0). EditMode·PlayMode 분리(`-PlayMode`는 플랫폼만 바꿈, verify.ps1:245) 때 필수 케이스가 한쪽에서 누락되는 경우를 A2 실패 픽스처에 포함한다(기대 FAIL/1). **r1의 A2-11 "EditMode 이름 누락=판정 불가"는 삭제하고 위 표로 대체한다.** 필수 테스트 수는 **조사 당시 참고 수치 546건**이다(`verify.ps1:152`와 같은 방식 — UTF-8로 읽고 줄 `Trim` 후 빈 줄·`#` 시작 줄 제외 — 으로 센 값. 전체 548줄, 유효 546, 중복 제거 546; 첫 줄이 BOM이 붙은 주석이라 BOM을 못 벗기는 단순 `grep`·`wc`는 547로 센다. r2의 547은 이 오류). **신규 검사기에 숫자를 하드코딩하지 않고** 파일의 실제 유효 목록을 읽는다. 이번 A1에서 검증 도구는 수정하지 않았다.

### 5.5 A2 검사 목록(최소 구현 입력)
| 검사 ID | 목적 | 실제 입력 | 기대 출력 | 실패 조건 | 비교 불가 조건 | 자동화 범위 | 적용 단계 |
|---|---|---|---|---|---|---|---|
| A2-1 | 어셈블리 허용 참조 | `*.asmdef` 11개(이름 참조만, GUID 참조 0건 확인) + 1부 §2.1 표 | 허용 목록과 일치 | 허용 외 참조 | 해석 불가 GUID | 전자동 | 전 단계 |
| A2-2 | 역참조·순환 | 같은 그래프 | 사이클 0 | 사이클·상위→하위 역참조 | — | 전자동 | 전 단계 |
| A2-3 | Runtime 엔진 독립 | `CUBE.Runtime.asmdef`(`noEngineReferences`) + `Game/Runtime/**/*.cs` | `using UnityEngine*` 0건 | 사용·설정 해제 | — | 전자동 | T1·T3 |
| A2-4 | 공유 모드 재도입 | `DetailWorld*.cs` 필드 선언·쓰기 | 충돌/화면 용도에 따라 결과가 바뀌는 **인스턴스 필드를 읽는 하위 메서드가 없음** | `_collisionMode` 필드 존재(T2 이후), 같은 의미의 새 불리언 필드 | — | **리뷰 후보**(정적 휴리스틱, 오탐 가능) + 동적 T2-5(끼어들기) | T2 이후 |
| A2-5 | 두 실행 조건 일치 | observation/1 고정 조건 | 일치 | — | 불일치 | 전자동 | T1~T6 |
| A2-6 | 표본 짝짓기 | `samples[].id`+`space`+`face`+`anchor` | 필수 id 전부 존재·유일 | 누락·중복·NaN·Infinity | 공통 0개=표본 없음(3) | 전자동 | T1~T6 |
| A2-7 | 가시성 7개념 분리 | `h5-visibility-scope.json` 형식 | 개념별 판정 | 개념 혼합 보고 | 개념 일부 미수집 | 반자동 | T3 |
| A2-8 | 실경로 호출 확인 | 호출 관찰 + 정점 해시 | 정상 발동 조건에서 실경로가 새 API 호출 | **정상 발동 조건 충족 후** 필수 호출 없음(§5.3 실패), 충돌 분기가 화면 API 호출(§1.3 T1-e) | 발동 입력 조건 미확보=**미발동(2)** | 부분(픽스처 복사본) | T1·T2 |
| A2-9 | 단위·허용 오차 | 1칸=0.5 월드 유닛, 순수 계산은 동일값 | 근거 있는 오차만 | 실패를 없애려 오차를 자동 확대 | 근거 없는 오차=판정 보류 | 전자동 | T1~T6 |
| A2-10 | T0 기준선 참조 | r2 `raw/` + r2.1 `raw-ref/r2-source-hashes.txt` 18개 | 해시 일치 | — | 해시 불일치·파일 부재 | 전자동 | T1~T6 |
| A2-11 | 필수 테스트 판정 보존 | `required-tests.txt` 유효 목록(참고: 조사 당시 546건, 하드코딩 금지) + `-PlayMode` 분리 | 누락=**FAIL(1)** | 한 러너에서 필수 이름 누락 | — | 픽스처(`required-missing` 계열) | A2 |
| A2-12 | 종료 코드·인코딩 | 새 검사기 | 0/1/2/3 규칙(§5.3), UTF-8 BOM, PS 5.1 | 규칙 불일치 | — | 전자동 | A2 |
| A2-13 | 수집기 어댑터 동치 | 같은 HEAD에서 v1·v2 observation/1 | 값 일치 | 불일치 | 수집기 오류=미검증 | 반자동(Unity 필요) | T2~T5 선행 |
| A2-14 | 강제 단면 유지·발동 | `cutawayHeld{frames,reverted,fired}` | `reverted=false ∧ fired=true` | — | `reverted=true`(비교 불가) / `fired=false`(미발동). 검사 A 통과로 덮지 않음(§3.3) | 반자동 | T3 |
| A2-15 | 소유 면 결과 적용 | 동굴 빌드 소유 면 id vs 적용 대상 월드 | 일치 | 불일치 | — | EditMode(순수 클래스) | T3 |
| A2-16 | 정상·실패·비교 불가·미검증 픽스처 | 위 검사마다 4종 | 기대 판정 | — | — | 전자동 | A2 |
| A2-17 | 좌표 변환 호환 | 변환기가 r1(`screen`)·r2(`display`) 이름을 같은 공간으로 읽음 | 동일 의미 | 이름만 같고 의미 다른 변환 | 미지의 공간 이름 | 전자동 | A2 |
| A2-18 | 기존 판정 보존 | `verify.ps1 -SelfTest judge` 21건 | 변경 없음 | 하나라도 기대와 다름 | — | 전자동 | A2 |
| A2-19 | 상태 의미 키 | §3.1.1 | 기존 원본→observation/1 변환에서 `미수집`을 다른 키로 채우지 않음 | 키 간 값 대입 | 원본에 없음=`미수집` | 전자동 | A2 |
| A2-20 | 충돌 메시 형식·비교 | §3.4.1 | 정상/해시 변조/키 누락/해시 비결정 픽스처 | 변조·누락(정상 수집 후) | 충돌 빌드 증가 0=미발동 | 전자동(픽스처) | A2 |
| A2-21 | 해상도·캡처 연결 | §5.1.1 | `capture.renderW/H` 기준 환산, 연결 불명 시 픽셀 비교 비교 불가 | 해상도 혼용 환산 | 연결 정보 없음·원점 불명 | 전자동 | A2 |
| A2-22 | 검사 A/B 분리 보고 | §3.3 | 검사 A·B가 별도 판정으로 출력 | B 미확보인데 A만으로 통과 보고 | B=비교 불가/미검증 | 전자동 | T3 |

A2-1~A2-12는 r1 목록을 유지·보완한 것(A2-8·A2-11은 r2.1 정정), A2-13~A2-18은 추가, **A2-19~A2-22는 r2.1 추가**. 어떤 항목도 약화하지 않았다.

### 5.6 A2 진입 질의응답 색인과 범위 구분
| 질문 | 답이 있는 곳 |
|---|---|
| 어떤 상태를 어떤 의미로 관찰하는가 | §3.1.1(의미 키·계산식·원본 필드) |
| 같은 의미를 제공할 수 없는 필드 | `미수집`(§3.1.1, A2-19), 다른 키로 대입 금지 |
| T1 변경 전 물리 기준선 | §3.4, §3.4.1(충돌 수집기+기준선, T1 시작 조건) |
| T2 이후 회귀 확인 | §2.5, §3.4(어댑터 v2 동치→변경→충돌·화면 해시, 호출 순서 교환·끼어들기) |
| T3 단면 강제 전환 불가 시 판정 | §3.3(검사 B 비교 불가/미검증, 자동 승인 금지, 별도 판단) |
| T4 전 수집기 동치 vs 후 동등성 | §3.4.2 |
| 화면 비교의 기준 해상도·행렬 | §5.1.1 |
| 수집 실패 vs 게임 회귀 종료 코드 | §5.3(미검증·미발동 2, 실패 1, 표본 없음 3) |
| 기존 필수 테스트 FAIL 계약 | §5.4(누락·미통과 FAIL 1, 유효 목록 기준) |
| T0 원본을 고치지 않고 변환 | §3.2 변환기, §5.1 대응표, A2-17·19 |

**A2에서 구현하는 최소 검사**: A2-1~A2-12, A2-16~A2-19, A2-21의 순수·정적·픽스처 부분, 판정·종료 코드, 변환기·비교 도구 골격, 충돌 메시 형식 픽스처(A2-20). **단계별 검사(해당 단계 직전에 준비)**: 충돌 실수집기(T1 전), 어댑터 v2 동치(A2-13, T2~T5 전), 강제 단면 검사 B 실증(A2-14·22, T3), T4 서명 동등성. A2는 미래 단계의 실제 Unity 수집기를 완성하지 않는다.

---

## 6. 디렉터 결정 항목 재분류
| 항목 | 결정 주체 | 필요한 시점 | 결정 전 유지할 동작 | 미결정 상태에서 가능한 작업 |
|---|---|---|---|---|
| D1 구덩이에서의 물리 준비 정의(`IsCovered` vs `InCaveSpace`) | **디렉터**(동작 변경 가능성) | T3의 정의 통일 커밋 직전 | 현재: `UpdateCave`는 구덩이 포함, `TeleportMotor`는 지붕만(SlotExplorer.cs:789) 그대로 | `_covered` **이름 분리만**(동작 불변), 근거 수집. **정의 통일은 하지 않는다** |
| D2 성능 한도·허용 오차 합격 수치 | **디렉터**(기준 설정) | T4 착수 전(최적화 목표가 필요할 때) | T0 기준선은 비교 기준일 뿐 합격 기준이 아니다. 근거 없는 수치는 정하지 않는다 | A2·T1~T3는 "측정값 보고 + 합격 보류"로 진행 |
| D3 지붕 반투명·넓은 시야 복원 | **디렉터**(기능) | 이번 개편과 **별도 작업**으로 요청될 때 | 의도적 비활성 유지(진행 시트 §3). 리팩토링을 이유로 복원·제거하지 않는다 | 영향 없음 |
| ~~D4 `CaveObservation` 도입 여부~~ | **에이전트(기술 설계)**, AGENTS §6 | T3 착수 시 근거 확인 | 현행 규칙 그대로 | 게임 규칙·기능·범위·비용이 바뀌지 않는 책임 분리이며 테스트 파일 구조 선택에 해당. 디렉터 승인 항목에서 **제외**. 단, 면 전환 시 동작이 달라지는 부분(§4.1의 버그성 경로 수정)이 사용자 눈에 띄면 보고 |
A1 완료에 필수인 결정: **없음**(D1~D3은 T3·T4·별도 작업에서만 필요). 디렉터 결정은 게임 규칙 변경·새 기능·범위/비용 확대가 생길 때만 요청한다.

---

## 7. 문서 사실관계 정정(P3)
| # | r1의 서술 | 사실 | 정정 |
|---|---|---|---|
| 1 | "T0 r2 compare.json의 A·C 카메라 Y 차이 약 0.000263을 허용 오차 근거로" | 0.000263(2.63e-4)은 **r1이 잘못 통과로 기록한 값**이다(r2 review §P1-1: ≤1e-4로 기록했으나 실제 1.41e-4/1.22e-4/2.63e-4). r2의 **핀+동결 렌더 행렬 차는 0**, 자연 정착 후 변동 0 | 1부 §5·2부 A2-9에서 삭제. 허용 오차는 r2의 0과 자연 정착 조건에서 정한다 |
| 2 | "`PixelPipeline.Runtime/Editor` — 서로만 참조" | `PixelPipeline.Editor`→`PixelPipeline.Runtime` **단방향**, Runtime은 참조 없음(Assets/Assets/PixelPipeline/…asmdef) | 1부 §2.1 정정 |
| 3 | 2부 §1.4 다이어그램 "충돌 준비 수준 = IsUnderRoof" | 확정이 아님. 현재 `_covered`는 `TeleportMotor`에서는 `IsCovered`, `UpdateCave`에서는 `InCaveSpace`(지붕+구덩이)로 **다르게 설정**된다. 구덩이 포함 여부는 D1 미결정 | 다이어그램을 "충돌 준비 수준(정의는 D1 결정 전 현행 유지)"로 수정 |
| 4 | "`UpdateCave` Unity API는 `_motor.Grounded` 하나뿐" | `_motor.Grounded`, `Mathf.FloorToInt`·`Mathf.Abs`, `Unity.Profiling.ProfilerMarker`, `DetailWorld`(Unity 객체) 쓰기(`Cave`/`Cutaway`), 콜백 `InCaveSpace`가 `_surface`를 읽는 간접 의존이 있다. `System.Diagnostics.Stopwatch`는 `AdvanceCaveBuild` | 2부 N3 정정. 순수화 시 `Mathf`→`System.Math`, 프로파일러·월드 쓰기는 호출 쪽에 남김 |
| 5 | 2부 §0 "§12의 '별도 판단 항목'" | 2부는 §11까지만 있다. 올바른 위치는 §10(미결정 항목)이며 이 문서 §6 | 정정 |
| 6 | 2부 A2-5 입력 `sampleId`, `run.json`에 카메라 행렬 | 실제 키 `id`, r2 `run.json`에 행렬 없음 | §5.1 |
| 7 | "N1이 `MapPoint(…−SunkDepth×refine…)`로 직접 계산" | `WorldPosition` 재사용이 정본(§1.2) | 2부 N1 정정 |
| 8 | 2부 N2 "A를 먼저" | 최종 목표는 필드 제거(§2.3) | 2부 N2 정정 |
| 9 | 2부 §1.6 "T2: 읽기 12곳에 의미 부여·쓰기 격리" | **제거**가 목표 | 정정 |
| 10 | 2부 N3 이름 `CaveObservation` | 입력/상태 혼동(§4.3). 후보명 `CaveTracker`, 면당 1개 | 정정 |

### 7.1 시험 목적 구분(P3-6)
| 종류 | 목적 | 증거 | 예 |
|---|---|---|---|
| 특성화 테스트 | **현행 동작을 고정**. 기존 코드에서 이미 통과한다 | 현행 코드에서 PASS(FAIL→PASS 증거 아님) | `UpdateCave` 규칙 6개를 현행 구현 그대로 기록 |
| 신규 순수 로직 FAIL→PASS | 새 로직이 아직 없을 때 실패했다가 구현 후 통과 | 실패 실행 폴더(`results.xml`)를 보존 | `GridPosition`이 없을 때의 컴파일/실패 테스트 |
| 동등성 검사 | 기존 동작과 신규 구현이 같은 입력에서 같은 값 | 두 구현을 같은 표본에 적용한 비교 | T1 `GridPosition` vs 현행 `ToPosition` 산식 사본 |
이미 통과하던 테스트를 신규 구현의 FAIL→PASS 증거로 기록하지 않는다.

---

## 8. 자체 검증 요약
증거 `production/evidence/20261217-112328-A1-r2/self-check.md`(r2), r2.1 15항목은 `production/evidence/20261217-114213-A1-r2.1/self-check.md`에 둔다. 실행하지 못한 것: Unity 실행·재측정, `verify.ps1 -Batch`, `check-view-compile`(게임 코드 무변경이라 생략), 동굴 빌드 면 전환 재현, 정적 도달성 분석의 실제 충돌 경로 확정(§2.4 선행 열거).
