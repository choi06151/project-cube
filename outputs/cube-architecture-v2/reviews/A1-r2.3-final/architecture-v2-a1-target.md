# 지형·탐험 화면 의존 설계 A1 r2.3 — 2부: 목표 구조(TO-BE)·SOLID·전환 계획

> **상태: 설계 후보. 구현된 것이 없다.** 이 문서의 모든 "목표"는 A1 외부 검토 통과 전까지 제안이다. **A1 r2.3 최종 정정(noFloor 판정 순서 §5.3.2.2, 충돌 빌드 증가 0 귀속 §3.4.1, A2 최소 목록 §5.6·§5.6.1)도 3부가 정본이다.** **A1 r1·r2.1 외부 검토(수정 후 재검토)의 지적은 [3부 r2.3 보완](architecture-v2-a1-r2.md)이 정정·우선한다(r2.3: 충돌 수집기 P0/P1·T1 진입 조건 정본 §3.4.3, 면 범위·복합 키 §5.1.2, 독립 검사 판정 §5.3.1, 단면 의존 순서 §3.3.1).** 같은 주제가 이 문서와 3부에 다르게 적혀 있으면 3부가 정본이다(T1/T2 경계 §1~2, 수집기 §3, 동굴 소유권 §4, A2 계약 §5, 결정 §6). 확정된 프로젝트 규칙은 `AGENTS.md`와 계획 원본의 "확정" 항목(공통 격자, 현재 외형 기준, 구조 개선, 재발 방지, 씬 편집성)뿐이다.
> 짝 문서: [1부 현재 구조·상태·좌표](architecture-v2-a1.md), [3부 r2 보완](architecture-v2-a1-r2.md). 공통 진입점: [architecture.md](architecture.md).

## 0. 설계 원칙 (이 프로젝트 규모에 맞춘 판단)
1. **새 어셈블리·새 계층을 만들지 않는다.** 현재 의존 방향(1부 §2.1)은 이미 목표 방향과 같다. 어셈블리 경계는 `CUBE.Runtime`(순수) ↔ `CUBE.WorldSelect`(Unity 화면·엔진 연결) ↔ 상위 뷰 어셈블리로 충분하다.
2. **결합을 하나 지울 수 있는 곳에만 쪼갠다.** 쪼갤 때마다 §8 표에 소비자·변경 이유·제거할 결합·대안·검증·단계를 적는다. 적을 수 없으면 쪼개지 않는다.
3. **한 번에 한 경로.** 각 단계(T1~T5)는 단독으로 검증하고 되돌릴 수 있다. 플래그/호출 순서 변경과 클래스 분리는 서로 다른 단계에서 한다(계획 원본 "화면 조립").
4. **동작은 유지한다.** 현재 외형과 T0 기준선(1부 §0, 계획 원본 §2.2 수치)이 비교 기준이며 게임 규칙·성능 목표가 아니다. 동작 변경이 필요해 보이는 항목은 §10과 [3부 §6](architecture-v2-a1-r2.md)의 "디렉터 결정 항목"으로만 적는다.

## 1. 목표 구조 (TO-BE)

### 1.1 계층별 목표
| 계층 | 위치 | 목표 책임 | 현재에서 유지 | 이동 후보(단계) | 조건 |
|---|---|---|---|---|---|
| Domain(순수 계산·규칙) | `CUBE.Runtime` (기존) | 면 좌표→높이·표면·**화면 배치 좌표**·정규 좌표 정/역 규약, 동굴 판정 규칙 | `DetailSurface`, `FaceFrame`, `RoundedSurface`, `FaceWalker`, `FaceCrossing`, `CaveMap`, `CaveCutaway`, `SlotScale`, `TerrainField` 전부 | ① 화면 배치 산식(`ToPosition`의 `HeightAt − gridReference`)을 `DetailSurface` 메서드로(T1) ② 동굴 진입·이탈 판정의 순수 부분(T3, §3 N3) | UnityEngine 0건 유지, 입력은 값, 시간은 `deltaTime` 인자로 |
| Application(엔진 독립 작업 흐름) | 도입하지 않음 | — | — | — | "복수의 도메인 계산을 조합하는 엔진 독립 흐름"이 분리해 테스트할 가치가 있을 때만. 현재 후보는 §3 N3 하나이며 Domain 안의 한 클래스로 충분하다 |
| Presentation(화면 표현) | `CUBE.WorldSelect` | 입력, 카메라, 동굴 단면 가림, 조명, 화면 상태, 도메인 결과 → `Vector3`·`BlockSize` 변환 | `SlotExplorer`, `WorldSelectCamera`, `WorldSelectView`의 진행 역할 | 동굴 상태 소유를 한 곳으로(T3), 카메라 설정 주입(T5) | 게임 규칙·지형 계산을 직접 소유하지 않는다. 표시 상태가 물리 계산의 숨은 입력이 되지 않는다 |
| Unity 엔진 연결 | `CUBE.WorldSelect` 내부(기존) | 메시 생성/적용, 콜라이더, 청크 작업 스케줄·프레임 예산, 렌더러·재질 | `DetailWorld`의 `Stream`·`BuildCollisionChunk`·재질 생성 | 공유 모드 `_collisionMode` 제거·용도를 호출 경로에서 명시(T2), 서명 입력 정의 분리(T4) | 별도 Infrastructure 어셈블리를 만들지 않는다 |
| 조립(Composition root) | `WorldSelectView.Start` + `SlotExplorer.CreateFaceContext`(기존) | 설정 에셋 연결, 객체 생성, 소유·해제 책임 | 현재 위치 그대로 | 카메라 설정 값 전달 경로(T5) | 서비스 로케이터·매 프레임 `Find*` 금지. 생성한 곳이 해제한다 |
| 시스템 통합 | `CUBE.Integrated`(기존) | `ISlotDetailExtension` 구현으로 전투·탐험 연결 | 인터페이스 정의(WorldSelect)·구현(Integrated)·씬 직렬화 연결 | 없음 | WorldSelect→Integrated/Art/Workshop **구체 타입 참조 금지**(현재 0건) |

### 1.2 목표 어셈블리 의존
**현재와 같다.** 새 asmdef, 새 참조, 참조 삭제 모두 이번 설계에 포함하지 않는다.

```mermaid
flowchart BT
  Runtime["CUBE.Runtime<br/>(+ 화면 배치 산식 T1, 동굴 판정 T3)"]
  WS["CUBE.WorldSelect<br/>Presentation + 엔진 연결 + 조립"]
  UP["CombatView / PlayerView / Integrated / Art / Workshop"]
  WS --> Runtime
  UP --> WS
  UP --> Runtime
```
허용 참조 표는 1부 §2.1의 "목표 허용 참조" 열이 정본이다. 금지 참조: Runtime→(UnityEngine·뷰 어셈블리), WorldSelect→(Integrated·Art·Workshop·CombatView·PlayerView).

### 1.3 목표 타입·책임 관계 (후보 포함)
```mermaid
flowchart LR
  subgraph Domain["CUBE.Runtime (순수)"]
    DS["DetailSurface<br/>+ GridPosition (T1 후보 메서드)"]
    RS["RoundedSurface"]
    CO["CaveTracker (면당 1개)<br/>(T3 후보: 진입·이탈·지도 갱신 판정과 그 상태)"]
    CMAP["CaveMap / CaveCutaway"]
  end
  subgraph Presentation["CUBE.WorldSelect"]
    SE["SlotExplorer<br/>입력·물리 동기·면 전환"]
    DW["DetailWorld<br/>메시·충돌·청크·좌표 호출"]
    CAM["WorldSelectCamera<br/>(+ 설정값 T5)"]
  end
  DS --> RS
  DW -->|"ToPosition(화면) = GridPosition × BlockSize"| DS
  DW -->|"ToCanonical(물리) = WorldPosition × BlockSize"| DS
  SE --> DW
  SE -->|"프레임 값(here, feet, grounded, dt)"| CO
  CO --> CMAP
  CAM -.->|"IDetailCameraTarget(변경 없음)"| SE
```
- 새로 생기는 타입은 **`CaveTracker` 하나(후보, r1의 `CaveObservation`을 역할 명확화로 개명, 3부 §4.3)**, 값 하나(`BuildPurpose`, T2)와 **메서드 하나(`DetailSurface.GridPosition`)** 뿐이다. 나머지는 이름 부여와 책임 이동이다(§8).

### 1.4 목표 상태 소유권
```mermaid
flowchart TB
  subgraph Frame["프레임 관찰값 (값, 읽기 전용)"]
    OBS["프레임 값: here, feet, grounded, dt<br/>(UpdateCave 시작에 한 번 계산)"]
  end
  SE["SlotExplorer (소유: 위치 u,v,feet,shownFeet / 물리 동기)"]
  CO["CaveTracker, 면당 1개 (소유: 굴 지도 기준점, 빌드 중 지도, 이탈 타이머)"]
  DWc["DetailWorld (소유: Cave, Cutaway 한 곳, 청크, 충돌 청크, 조명 블렌드)"]
  ART["Art (읽기 전용: InCave, CaveSeeThrough)"]
  OBS --> CO
  CO -->|"결과: 굴 안/밖, 지도, 단면"| DWc
  SE -->|"충돌 준비 수준(가림과 별개 이름, 정의는 D1 결정 전 현행 유지)"| DWc
  DWc -.읽기.-> ART
```
- **단 하나의 쓰는 주체**: 동굴 상태(`Cave`·`Cutaway`)는 소유 면의 `CaveTracker` 판정 결과를 **그 면의** `DetailWorld`가 한 곳에서 받아 쓴다(3부 §4.2: 빌드 소유 면=적용 대상 면). `SlotExplorer._cutaway` 복제는 없애고 `_world.Cutaway`를 읽는다(T3).
- `_covered`는 세 이름으로 갈라진다: 충돌 준비 수준(`NeedsFullCollision`), 투시 힌트(`SeeThrough`), 로딩 완료 조건(`IsArrivalReady`는 충돌 준비를 본다). **어느 정의(지붕만 vs 지붕+구덩이)를 물리 준비에 쓸지는 동작 판단이라 T3에서 근거를 모아 §10·3부 §6의 D1로 디렉터에게 올린다.**

### 1.5 데이터 흐름 목표 (화면·물리·청크)
```mermaid
flowchart LR
  DS["DetailSurface (Runtime)"] -->|"GridPosition(u,h,v,R)"| P1["화면 좌표(블록)"]
  DS -->|"WorldPosition(u,h,v)"| P2["정규(물리) 좌표(블록)"]
  P1 -->|"× BlockSize (Unity 쪽 한 번)"| MESH["화면 청크 메시"]
  P2 -->|"× BlockSize"| COLL["충돌 청크"]
  COLL --> MOTOR["CapsuleMotor"] --> PROJ["ProjectCanonical (정규→면 좌표, 유지)"] --> POS["u,v,h"]
  POS --> P1
  SIG["청크 서명 입력(T4): 통로 지문 / 근접 / 가림 유무를 분리해 기록"] --> MESH
```
- 화면 배치와 물리 배치는 **서로 다른 의미의 연산**이다(계획 원본 L). 같은 `ToPosition` 이름이 모드로 두 의미를 겸하지 않게 한다(T2).

### 1.6 현재 → 목표 단계 이동
```mermaid
flowchart LR
  A1["현재 (A1 조사)"] --> T1["T1 화면 배치 산식을 Runtime 메서드로<br/>(ToPosition 호출 37곳과 _collisionMode 분기는 그대로)"]
  T1 --> T2["T2 _collisionMode 필드 제거(용도를 호출 경로에서 명시)<br/>정/역변환 쌍 유지"]
  T2 --> T3["T3 _covered 3역할 분리 + 동굴 상태 한 곳 소유"]
  T3 --> T4["T4 청크 서명 입력 분리·동등성 증명된 범위만 최적화"]
  T4 --> T5["T5 카메라 설정 1개 인스펙터 연결"]
  T5 --> T6["T6 T0 대비 최종 회귀"]
```

## 2. SOLID 적용 검토 (현재 코드 대조)

| 원칙 | 현재 코드의 구체적 사례 | 문제 또는 위험 | 개선 후보 | 반례(하지 말아야 할 것) | 검증 방법 |
|---|---|---|---|---|---|
| **S** 단일 책임 | `DetailWorld`(27 partial, 9,265행): 변경 이유 8가지 이상(1부 §2.2). `SlotExplorer`(4파일 1,873행, public 약 60) | partial 분할은 책임 분리가 아니다. `ToPosition`의 규칙 변경이 37곳 호출에 영향을 주나 호출 자체는 한 함수를 거친다. `_covered`·`_collisionMode`가 서로 다른 변경 이유를 한 필드에 묶는다 | `_covered` 3분리(T3), `_collisionMode` 의미 부여(T2), 화면 배치 산식 이동(T1). 클래스를 나누기보다 **상태 소유 한 곳화** | 소품 partial 파일(Meadow·Clumps·Litter…)을 책임 이동 없이 더 쪼개는 것 | 가림만 바꾼 변경에서 H4·H5 유지(계획 원본 S 반례). partial을 더 나눴어도 같은 가변 필드를 함께 쓰면 재검토 |
| **O** 개방 폐쇄 | 새 군계: `BiomeKind` 참조 파일이 Runtime 27·WorldSelect 29·Integrated 9·Art 6·Workshop 2·Combat 2(조사 시점 grep). 날씨: `WeatherKind` 참조 Runtime 6·WorldSelect 6·Integrated 4·Workshop 1. 동굴 표현: `Cave`/`Cutaway` 참조 Runtime 2·WorldSelect 3 | 새 군계는 enum 추가와 분기 갱신이라 **설정만으로 안 된다**(규칙 성격, 이번 범위 밖). 날씨·동굴 표현은 좌표식을 건드리지 않는다(`DetailSurface`·`RoundedSurface`·`FaceFrame`·`ToPosition`이 `Weather`를 읽지 않음, grep 0건 [확인]) | 새 알고리즘이 필요한 지점(예: 날씨별 조명)은 현 구조에서 `Art`(조명)와 `WeatherView`로 닫힌다. 새 선택 지점은 만들지 않는다 | 모든 enum을 전략 객체로 바꾸는 것 | 가상 날씨 1개에 수정 파일을 나열(§9)했을 때 좌표 계산 파일이 없어야 한다 |
| **L** 리스코프 | 화면(④)·물리(③) 좌표는 **같은 산식, 다른 입력**(1부 §5). 구현체가 둘이 아니라 **한 함수가 모드로 갈린다** | 모드 값이 호출자 몰래 계약을 바꾼다(`ToPosition`) | 화면 배치(`GridPosition`)와 물리 배치(`WorldPosition`/`ToCanonical`)를 이름으로 구분. 공통 인터페이스로 묶지 않는다 | 두 좌표를 `ICoordinateSpace` 하나로 묶는 것 | 계약이 같은 구현이 둘 생길 때만 같은 표본 테스트(입력 범위·단위·실패 조건·경계)를 요구. 지금은 구현체 하나 → 상속 금지. H2(화면)·H4(물리) 각각 |
| **I** 인터페이스 분리 | Integrated 12개·Art 5개·Workshop 1개 파일이 `SlotExplorer` 구체 타입을 받아 약 60개 멤버 중 일부만 쓴다 | 소품·적 배치가 `explorer` 전체(카메라 보정·청크 큐 상태 포함)에 닿는다. 다만 Art→WorldSelect는 허용 방향이고 테스트 대역이 없다 | **지금은 인터페이스를 만들지 않는다.** 좁은 읽기 계약은 소비자가 explorer 없이 돌아야 하는 요구(작업장·테스트)가 생길 때 | `IExplorer` 하나에 60개 멤버를 올리는 것 | 소품 계산 하나를 위해 카메라·청크 큐·충돌 객체를 만들어야 하면 의존 범위를 줄인다(계획 원본 I 반례). 현재 `SnapToGround`·`GroundPoint`가 값 입력/반환이라 그 반례에 걸리지 않는다 [확인] |
| **D** 의존성 역전 | `ISlotDetailExtension`(WorldSelect 정의→Integrated 구현), `IDetailCameraTarget`(WorldSelect 정의→SlotExplorer·FlatCameraTarget 구현). Runtime은 Unity를 모른다 | 한 곳의 우회: `WorldSelectCamera.FollowViewRotation`이 `target is not SlotExplorer`로 구체 타입을 확인(165) | 기존 계약을 재사용. 우회는 T5에서 카메라를 만질 때 `ViewVersion`/`ViewRotation`을 계약에 올릴지 판단(현재 `IDetailCameraTarget`에는 없음) | 새 DI 프레임워크, 서비스 로케이터 | `tools/view-compile` + asmdef 검사(A2)로 역참조 0 유지. 순수 계산은 dotnet 테스트 |

## 3. 신규 후보 상세 (설계 후보, 구현 아님)

### N1 — 화면 배치 산식을 `DetailSurface` 메서드로 (T1) ※ 3부 §1이 정본
- 현재: `ToPosition`(DetailWorld.cs 536~548)이 `!_collisionMode`일 때 `h += HeightAt(floor u, floor v) − _gridReference` 후 `WorldPosition`을 호출하고 `BlockSize`를 곱한다. **`_collisionMode`가 true이면 같은 함수가 `WorldPosition`을 그대로 쓰는 물리 좌표를 돌려준다**(충돌 생성이 같은 `AddColumn` 경로를 쓴다). 산식이 Unity 파일에 있어 dotnet 테스트가 불가능하고 `_collisionMode`에 가린다.
- 후보: `DetailSurface`에 `SurfaceVector3 GridPosition(float u, float h, float v, int reference)`(이름은 후보). 정의는 현행 산식 그대로 **`WorldPosition(u, h + (HeightAt(⌊u⌋, ⌊v⌋) − reference), v)`**(재사용, 새 산식 없음). **연산 순서·타입 보존**: 괄호 안은 `int` 뺄셈이며 `(h + HeightAt) − reference`로 바꾸면 float32에서 비트가 달라진다(3부 §1.2, 반례 포함).
- **T1에서 `ToPosition`은 `_collisionMode` 분기를 유지**하고 화면 분기 한 줄만 `GridPosition`으로 바꾼다(의사코드 3부 §1.2). 물리 경로·충돌 생성·`ToCanonical`·`ProjectCanonical`은 변경하지 않는다. 이 분기의 제거는 T2다.
- 계산 테스트(TDD, 계획 원본 H2): 현행 산식 사본(`h += (H − R)` 순서) 대비 동일값(비트 동일, 허용 오차 0), 소수 높이(`_shownFeet`·`h+0.7f`)·연산 순서 반례, 침하≠0 열·6면×모서리×꼭짓점·면 밖 좌표 표본, 화면 ≠ 물리인 기존 사례 유지. FAIL 증거 폴더를 지우지 않는다. 회귀 방어(충돌 정점 해시·잘못 연결 실패 사례·독립 복원)는 3부 §1.3.
- **하지 않는 것**: `TerrainPlacement` 같은 별도 클래스(소비자 1, 상태 없음 → §8 보류), `gridReference` 값을 조정해 오차를 감추는 것, `ToPosition` 본문을 무조건 `GridPosition`으로 바꾸는 것(물리 좌표가 화면 좌표로 바뀜).

### N2 — `_collisionMode` 공유 가변 모드 제거 (T2) ※ 3부 §2가 정본
- 현재 쓰기 2곳(`BuildCollisionChunk` 261·331, `finally`가 이전 값이 아닌 `false` 복원), 읽기 12곳(전수 표 3부 §2.1).
- **최종 목표는 필드 제거**다. 용도(`BuildPurpose`: 화면/충돌)를 공통 경로의 인자로 명시 전달하고, 물리 전용 메서드는 `ToCanonical`을 직접 호출한다. 이름·프로퍼티 변경이나 범위 객체로 감싼 필드 유지는 완료가 아니다.
- r1의 "후보 A(범위 객체)를 먼저"는 **철회**한다. 범위 객체는 예외 시 복원만 개선하고 숨은 입력을 남기므로, 필요하면 단계 중 임시 수단으로만 허용하고 T2 종료 전 제거한다. 후보 비교 5종과 채택 근거는 3부 §2.2.
- 유지할 계약: `ToCanonical`↔`ProjectCanonical` 정/역변환 쌍, `UpdateCollision`·`HasUsableCollision`의 공개 시그니처, 충돌 청크의 정규 좌표 생성.
- 선행: 충돌 용도가 통과하는 메서드를 소스에서 수동 열거(3부 §2.4). 성능(델리게이트·할당)은 측정하지 않았으므로 결론에 쓰지 않는다.

### N3 — 동굴 진입·이탈 판정의 순수 부분 (T3)
- 현재 `SlotExplorer.UpdateCave`(982~1044) = 공중이면 반환(990) + `InCaveSpace` 판정 + 굴 지도 재생성 조건(24칸 이동 또는 바닥 불일치, 1000~1007) + 구덩이/지붕 분기(1010~1015) + 단면 재생성 조건(`DiffersFrom`) + 이탈 0.4초 유지(1036~1043) + `TryShowNearbyCave`. 입력은 `(here, feet, grounded, deltaTime, surface 질의)`와 현재 상태 6필드다. Unity 의존은 `_motor.Grounded`, `Mathf.FloorToInt/Abs`, `ProfilerMarker`, `DetailWorld`(Unity 객체) 쓰기, 활성 `_surface`를 읽는 콜백 `InCaveSpace`이며 하나가 아니다(3부 §7 #4). 순수화하려면 `Mathf`→`Math`, 면 표면·보행기를 생성 시 받고 월드 쓰기·프로파일러는 호출 쪽에 둔다.
- 후보: Runtime에 면당 1개의 `CaveTracker`(r1의 `CaveObservation`에서 개명, 역할 분해 3부 §4.3) — 위 규칙을 값 입력/값 출력(`CaveDecision`: 지도 시작 요청, 단면 새 값/해제, 이탈)으로 옮기고 여러 프레임 상태(`Origin`·`NearProbe`·`OpenSkySeconds`·진행 중 지도)를 면별로 소유한다. 시간은 `deltaTime` 인자. **현행 규칙을 그대로 옮기며 새 규칙을 만들지 않는다.**
- 계산 테스트(TDD): 공중 유지, 지붕/구덩이 판정, 이동거리 임계, 이탈 유지 시간, 입구 근처 미리 열기. 현행 동작을 먼저 "이미 통과하는 현행 기록" 테스트로 고정한 뒤(계획 원본 "이미 통과하는 현행 동작 기록과 새 기능의 실패 증거를 구분") 분리 후 같은 결과를 확인.
- 소비자는 `SlotExplorer` 1곳이므로 N3의 정당화는 **테스트 가능성**(규칙이 시간·프레임에 묶여 지금은 EditMode 테스트가 없다) 하나다. 이 근거가 T3 시작 시 약하면 §8 "보류"로 내린다.

### N4 — `_covered` 분리와 동굴 상태 한 곳 소유 (T3)
- `SlotExplorer._covered`를 `NeedsFullCollision`(물리 준비), `SeeThrough`(Art 힌트), 로딩 판정이 읽는 충돌 준비로 **이름만 먼저 갈라** 호출 7곳을 각각 맞는 이름으로 연결. 정의 불일치(`IsCovered` vs `InCaveSpace`, C2)는 동작 변경이 될 수 있어 이름 분리와 **별도 커밋**으로 다룬다.
- `SlotExplorer._cutaway` 복제를 없애고 `_world.Cutaway`를 읽는다. 면 전환 시 동굴 빌드 소유권은 **3부 §4가 정본**: 빌드·`Origin`·`NearProbe`·`OpenSkySeconds`·단면은 면 컨텍스트가 소유하고, 결과는 소유 면의 월드에만 적용한다(C3 구조적 위험 4건, 재현은 미시도).

### N5 — 청크 서명 입력 정의 분리 (T4)
- `SignatureOf`(1213)의 입력(통로 지문 `passage`, 근접 `near`, 가림 유무)을 **함수 수준에서** 분리해 어느 입력이 어떤 메시 내용을 바꾸는지 기록한다. T0 실측: 원거리 135개가 서명만 바뀌고 메시 내용 변경 0(`near`의 0↔1 전환). 동등성을 증명한 범위만 합친다(계획 원본 T4). `ChunkStreamer` 클래스 추출은 근거가 생길 때까지 보류(§8).

### N6 — 카메라 추적 설정 1개 (T5)
- `LagCatchUpRate`(WorldSelectCamera.cs 24, 사용 156)를 설정 에셋 필드로. 기본값 5f는 `PROVISIONAL(확정 아님)`로 보존. `WorldSelectCamera(Camera)` 생성자를 보존하고 값 전달 경로를 하나 둔다. 소비자 2곳(WorldSelectView, Workshop `CombatWorkshop.cs`). 검증: 동일 시간 간격·목표 궤적에서 기본 응답 대조, 미연결 시 기존 기본값, `check-view-compile`은 Workshop을 포함하지 않으므로 Unity 컴파일·작업장 확인 별도.

## 4. 조립 위치와 설정 전달 (실제 코드 경로 확인)
| 경로 | 지금 | 목표 |
|---|---|---|
| `WorldSelectView.Start` (179) | 카메라·리그·렌더러 `new`, `_detailExtension`을 `as ISlotDetailExtension`으로 캐스트(186) | 유지. T5에서 카메라 설정 에셋을 `[SerializeField] private`로 받아 값 하나를 `WorldSelectCamera`에 전달 |
| `SlotExplorer.CreateFaceContext` (Faces.cs 128) | `new DetailSurface/DetailScatter/DetailWorld/FaceWalker`, 룩은 `SetLookProfile`로 후주입 | 유지. 설정값은 생성자 인자가 아니라 **생성한 뒤 한 번 주입**하는 현재 패턴을 따른다 |
| `DetailWorld` 생성자 사용처 | `new DetailWorld` 호출 1곳(Faces.cs 132) [확인: grep 결과 1건] | 사용처가 하나라 생성자 시그니처 변경 비용이 작다 |
| `ISlotDetailExtension` 등록 | `IntegratedCombatSceneBuilder.cs:74`(에디터 빌더)가 `SetDetailExtension` 호출 → 씬에 직렬화 | 유지. 계약에 멤버를 늘리지 않는다 |
| `IDetailCameraTarget` | `SlotExplorer`·`FlatCameraTarget` 구현 | 유지. T5에서 `ViewVersion`/`ViewRotation`을 올릴지는 별도 판단 |
WorldSelect가 Integrated·Art·Workshop의 구체 타입을 참조하는 방향의 설계는 만들지 않는다.

## 5. 이동하지 않을 코드와 이유
| 코드 | 이유 |
|---|---|
| `DetailSurface`·`FaceFrame`·`RoundedSurface`·`FaceWalker`·`FaceCrossing`·`TerrainField`·`CaveMap`·`CaveCutaway`·`SlotScale` | 이미 Runtime 순수 계산. 1,454건 테스트가 지킨다. T1이 메서드 하나만 **더한다** |
| `ISlotDetailExtension`, `IDetailCameraTarget` | 올바른 의존 역전이며 씬 직렬화·작업장이 의존. 멤버를 늘리지 않는다 |
| `ToCanonical`↔`ProjectCanonical` 정/역 쌍 | T2의 불변 계약(계획 원본). 공식과 접지 로직을 동시에 바꾸지 않는다 |
| `CapsuleMotor` | 물리 구현. 이번 개편은 입력 좌표의 의미만 다룬다 |
| `DetailWorld`의 소품·장식 partial(`BiomeProps`·`Clumps`·`Cover`·`Litter`·`Meadow`·`MeadowPlaces`·`Landmarks`·`Trees`·`SetPieces`·`VoxelCrown`·`FineVoxels` 등) | 변경 이유가 시각 소품이며 좌표 호출(`ToPosition`)은 T1·T2에서 **함수 안쪽만** 바뀐다. 책임 이동 없이 파일만 늘리는 분할은 하지 않는다 |
| `WorldSelectCamera`의 추적 알고리즘(SmoothDamp+지수 상한) | T5 전까지 변경 금지. T0가 이 카메라의 정착 꼬리를 기준선으로 쓴다 |
| `SignatureOf`·`PassageSignatureOf`의 해시 계산 | T4에서 동등성 증명 전까지 유지. T0 서명 144개는 **T4 변경 전 수집기 동치 확인의 기준**이며 변경 후 합격 조건이 아니다(3부 §3.4.2) |
| 새 asmdef, 새 패키지, DI 프레임워크 | 만들지 않는다(§8) |
| 전투·아이템·오디오·`Art` 연출·`Workshop` | 범위 밖. 읽기 소비자로만 영향을 점검 |
| `partial class` 파일 구성 자체 | 책임 이동이 없는 재분할은 하지 않는다 |

## 6. 확장 사례별 변경 영향 (실제 기능 구현 아님)
| 확장 사례 | 현재 예상 수정 파일(grep 근거) | 목표 구조의 예상 수정 파일 | 유지할 계약 | 회귀 위험 | 검증 방법 |
|---|---|---|---|---|---|
| 새 군계 | `BiomeKind` 참조: Runtime 27·WorldSelect 29·Integrated 9·Art 6·Workshop 2·Combat 2 파일 + `DetailWorld.BiomeProps/BiomeBlend/GroundLook/Trees`, `BiomePalette`, `GraytailBiomeLook` | **줄지 않는다**(enum 분기 구조, 규칙 성격이라 디렉터 승인 필요, 이번 범위 밖). 좌표 파일은 변경 대상이 아니어야 한다 | `TerrainField.BiomeAt`, `ToPosition`/`WorldPosition` | 회전 뒤 원본 칸과 표본 대응 | 계획 원본 확장 사례: 색 변형 하나가 `TerrainPlacement`/물리 좌표를 요구하면 변경 이유 조사 |
| 날씨·시간대 표현 | `WeatherView`·Art `TimeOfDayLook`/`GraytailAtmosphereDriver`·`DioramaPreviewController` (좌표 파일 없음) | 동일(이미 화면 계층에 닫혀 있다) | `WeatherMap`(Runtime 데이터), 좌표 계약 | 정점색을 굽는다면 청크 재생성 사유 기록 | 시각만 바뀔 때 물리·배치 표본 불변(H4·H5) |
| 동굴 조명·가림 방식 | `SlotExplorer.UpdateCave`, `DetailWorld.Underground`, Art `DioramaPreviewController`·`HeroDepthOcclusion`·`GraytailMoodLights` | 조명은 `DetailWorld`/Art, 판정은 `CaveTracker`. **가림 변경이 서명(메시)·충돌에 닿지 않아야 한다** | `Cutaway`/`Cave` 읽기, `ReadsCaveVoxels` | `_covered` 분리 전에는 가림 변경이 충돌 준비에 영향(C2) | H4(접지)·H5(OFF-ON-OFF 표본 ID)·H6(왕복) |
| 지형 배치 계산 방식 | `DetailWorld.ToPosition`·`ToCanonical`·`Collision` 3곳·소품 partial 37 호출(함수 내부만) | `DetailSurface.GridPosition` 한 곳 + `WorldPosition` | `ProjectCanonical`, `gridReference` 값 | 침하·경계·곡면 | H2·H3(6면·12모서리·8꼭짓점)·T0 25/51표본 |
| 카메라 추적 설정 | `WorldSelectCamera.cs` 상수 | 설정 에셋 1개 + 값 전달 | `IDetailCameraTarget`, 생성자 | 작업장 경로 | H8(기본·변경·복원, 재진입) |
| 전투·탐험 연결 변경 | `ISlotDetailExtension` 구현(`IntegratedCombatController`), `SlotExplorer` 질의 | 변경 없음(계약 유지). `SlotExplorer` 질의의 의미(화면 좌표)를 바꾸면 안 된다 | `ISlotDetailExtension` 멤버 7개(EnterSlot·IsEntering·PrepareEnter·TickSlot·CameraPlaced·ExitSlot·ChangeFace), `Focus`·`GroundPoint`·`SnapToGround` 의미 | `ProjectCanonical` 입력 공간(C5) | 전투 없는 탐험 vs 있는 탐험 비교 |
| 건축·지형 편집(후보) | **없음**(미구현). 원본 칸 대응은 `DetailSurface.SourceColumn`·`SlotCellMapper` | 구현하지 않는다. 필요한 입력만 기록: 원본 칸에 귀속 vs 월드 위치 귀속은 디렉터 결정 | `SourceColumn` 대응 | 층 회전 시 귀속 | 보고서로만 |

목표 구조가 **변경 범위를 실제로 줄이는 곳**은 "지형 배치 계산 방식"과 "동굴 가림 방식" 두 곳이다(좌표 산식이 한 곳, 가림이 충돌과 분리). 새 군계처럼 enum에 퍼진 변경은 이번 개편으로 줄지 않으며, 줄인다고 주장하지 않는다.

## 7. 단계별 전환·추적표
| 단계 | 주요 작업 | 변경 후보 파일 | 유지할 계약 | 선행 조건 | 관련 H 검사 | 복구 기준 |
|---|---|---|---|---|---|---|
| A2 | 자동 검증 하네스(§9 요구사항) | `tools/check-architecture.ps1`, `tools/check-terrain-placement.ps1`(후보 이름), `docs/harness/verification.md`, 픽스처 | 기존 `verify.ps1` 종료 코드·필수 사례 의미 | A1 r1 외부 검토 통과 | H1·H5·H9(도구 정상/위반/누락) | 도구 파일 삭제로 원복(게임 코드 무변경) |
| A3 | AI 작업 스킬 1개 | `.agents/skills/cube-terrain-review/`(후보) | 기존 `sprite-gen` 보존, 규칙 원본은 `AGENTS.md`·docs | A2 | 스킬 발동/비발동 평가 | 스킬 폴더 삭제 |
| T1 | 화면 배치 순수 계산 분리(N1; **선행: 충돌 수집기와 충돌 기준선 확보, 3부 §3.4**) | `Game/Runtime/World/DetailSurface.cs`(메서드 추가), `DetailWorld.cs`(`ToPosition`의 **화면 분기 한 줄만**, `_collisionMode` 분기 유지), 계산 테스트 파일, 주석 정정(C9) | `WorldPosition`, `ToCanonical`, `gridReference`=Width 값, `BlockSize` | A3, T0 기준점 | H2·H3·H5·H9 + A2 검사 | `ToPosition` 본문을 이전 줄로 되돌림(커밋 1개) |
| T2 | 공유 모드 제거(N2, 용도 인자+진입점 분리) | `DetailWorld.Collision.cs`, `DetailWorld.cs`(읽기 12곳 중 `cs` 6), `SetPieces`·`CaveDecor`·`Clumps`·`Litter`·`PropShadow`, `ChunkVoxels` | `ToCanonical`↔`ProjectCanonical`, `UpdateCollision`/`HasUsableCollision` 시그니처 | T1 통과 | H3·H4·H9 | `_collisionMode` 필드 복원 커밋 |
| T3 | 상태·동굴 표현 책임 분리(N3·N4) | `SlotExplorer.cs`(`UpdateCave`·`_covered`·`_cutaway`), `Faces.cs`(`SetActiveFace`), 신규 `CaveTracker`(Runtime) + 테스트, Art 읽기 지점(`CaveSeeThrough`) | `InCave`·`CaveSeeThrough` 공개 의미, `ISlotDetailExtension` | T2 통과 | H4·H5·H6·H9 | 이름 분리 커밋과 정의 통일(동작 변경) 커밋을 분리해 후자만 되돌림 |
| T4 | 청크 갱신 최적화(N5) | `DetailWorld.cs`(`SignatureOf`·`Stream`), 필요 시 계측 | T0 서명·메시 해시 기준선 | T3 통과 | H5·H6·H7·H9 | `SignatureOf` 이전 정의 복원 |
| T5 | 편집성(N6) | `WorldSelectCamera.cs`, `WorldSelectView.cs`, 설정 에셋 1개, `CombatWorkshop.cs`, 씬 | 기본값 5f, 생성자 | T4 검토 | H6·H8·H9 | 에셋 미연결=기본값 경로 |
| T6 | 전체 회귀 | 코드 변경 없음(문서·증거) | — | T5 | H1~H9, A2 재검사, 배치·콘솔 비교 | — |

## 8. 신규 추상화 검토표

| 제안 | 실제 소비자 | 변경 이유 | 제거할 결합 | 기존 계약 재사용 | 대안 | 검증 방법 | 단계 | 분류 |
|---|---|---|---|---|---|---|---|---|
| `DetailSurface.GridPosition`(메서드) | `DetailWorld.ToPosition` 1곳 + 계산 테스트 | 화면 배치 규칙·격자 기준 변경 | `ToPosition` 산식이 Unity 파일·모드 플래그에 묶여 테스트 불가 | `WorldPosition`·`MapPoint` 재사용 | 별도 `TerrainPlacement` 클래스 | 계산 테스트 FAIL→PASS, 실경로가 새 메서드를 호출하는지 관찰 | T1 | **분리 권장** |
| `TerrainPlacement` 클래스 | `ToPosition` 1곳 | 같음 | 위와 같음(메서드로 충분) | — | 위 메서드 | — | — | **과도한 추상화로 보류**(상태 없음·소비자 1) |
| 충돌 빌드 범위 객체(r1 N2-A) | — | — | 숨은 입력·공유 필드를 **제거하지 못함** | — | 용도 값 전달(채택, 3부 §2.3) | — | T2 | **철회**(임시 수단으로만) |
| `BuildPurpose` 값(enum 1개) | `DetailWorld` 공통 생성 경로 6~8개 메서드 | 화면/충돌 용도 구분 | `_collisionMode` 공유 가변 필드(읽기 12·쓰기 2) | `ToCanonical` | 불변 컨텍스트(값 1개뿐이라 보류), 델리게이트(비용 미측정, 제외) | 충돌·화면 정점 해시, 호출 순서 교환, 끼어들기 | T2 | **분리 권장**(필드 제거가 목표) |
| 충돌 메시 전용 클래스(AddColumn 복제) | `BuildCollisionChunk` | 충돌/화면 분리 | 플래그 분기 12곳 | — | N2-A | — | — | **과도한 추상화로 보류**(복셀 읽기 코드 중복이 더 큰 결합) |
| `CaveTracker`(Runtime 순수 클래스, 면당 1개; r1 이름 `CaveObservation`) | `SlotExplorer` 1곳 + 신규 EditMode 테스트 | 굴 진입·이탈·지도 갱신 규칙 변경 | `UpdateCave`의 시간·프레임·`_motor.Grounded` 결합, 규칙의 테스트 불가 | `CaveMap`·`CaveCutaway`·`FaceWalker` 재사용, 새 인터페이스 없음 | 현 위치에서 필드만 정리 | 현행 기록 테스트→분리 후 동일 결과 | T3 | **분리 권장**(근거 약하면 보류로 하향) |
| `_covered` 3분리 | `SlotExplorer` 내부 + Art 1곳(`CaveSeeThrough`) | 물리 준비·투시·로딩이 각자 바뀜 | 한 필드 3역할(C2) | 기존 공개 `CaveSeeThrough` 의미 유지 | 이름 변경만 | H4·H5·H6 | T3 | **분리 권장** |
| 동굴 상태 한 곳 소유(`_cutaway` 복제 제거) | `SlotExplorer`·`DetailWorld`·Art 읽기 | 단면 규칙 | 이중 보관(C3) | 기존 `Cutaway`/`Cave` setter | 현행 유지 | 면 왕복 캡처 | T3 | **분리 권장**(면 전환 잔류 확인 후) |
| `IExplorer` 류 좁은 읽기 인터페이스 | Integrated 12·Art 5·Workshop 1 파일(전부 구체 `SlotExplorer`) | 탐험 없이 소비자를 돌려야 할 때 | 소비자→explorer 전체 의존(I) | `IDetailCameraTarget`(카메라용만) | 구체 타입 유지 | — | — | **과도한 추상화로 보류**(대체 구현·테스트 대역 요구 없음). 재검토: 작업장이 explorer 없이 같은 소비자를 쓰게 될 때 |
| `ChunkStreamer` 클래스 | `DetailWorld` 1곳 | 서명·스케줄 정책 변경 | 서명 입력에 가림 유무 혼입(C4) | `Stream` 내부 로직 | 함수 수준 분리(N5) | 서명·메시 해시 동등성 | T4 | **추가 조사 필요**(동등성 증명 뒤 결정) |
| `CameraFollowSettings`(ScriptableObject) | `WorldSelectView`·`CombatWorkshop` 2곳 | 디렉터 인스펙터 조정 | `const LagCatchUpRate` 하드코딩 | `WorldSelectCamera(Camera)` 보존 | `[SerializeField] float`만 | H8 | T5 | **분리 권장**(소비자 2) |
| Application 어셈블리/계층 | 없음 | — | — | — | — | — | — | **과도한 추상화로 보류** |
| Infrastructure 어셈블리 | 없음 | — | — | — | — | — | — | **과도한 추상화로 보류** |
| 서비스/Manager/Repository/이벤트 버스/DI 프레임워크 | 없음 | — | — | — | — | — | — | **금지**(실제 필요 없음, 계획 원본 "적용 범위") |
| `ISlotDetailExtension` 확장 | `WorldSelectView`·`IntegratedCombatController` | — | — | **기존 계약으로 해결** | — | — | — | **기존 계약으로 해결**(멤버 추가 없음) |

분류 요약: **분리 권장 6**(GridPosition, `BuildPurpose`, CaveTracker, `_covered` 3분리, 동굴 상태 면별 소유, CameraFollowSettings) · **철회 1**(범위 객체) · **기존 계약으로 해결 1** · **추가 조사 필요 1**(ChunkStreamer) · **과도한 추상화 보류 5** · **금지 1**. **유지**: 이동하지 않을 코드(§5) 전부.

## 9. A2 자동 검사 요구사항 인계
A2는 이 목록을 **입력**으로 한다. 이번 A1에서는 어떤 검사도 구현하지 않았다. **A2-1~A2-33의 확정 표(검사 ID·목적·실제 입력·기대 출력·실패/비교 불가 조건·자동화 범위·단계)와 판정 어휘·판정 순서는 [3부 §5](architecture-v2-a1-r2.md)가 정본**이며 아래 표의 A2-5·6·8·9·10·11은 3부로 정정됐다(A2-6=존재/좌표 분리와 판정 순서 §5.3.1, A2-8=발동 전제 구분, A2-11=`total=0`→NO_TESTS(3) 순서 §5.4). r2.3: 판정은 조기 종료 없는 독립 검사(§5.3.1)이며 "S1 차단 시 종료" 식 서술은 폐기됐다. r2.3 최종 정정: `noFloor` 판정은 §5.3.2.2 의 순서(행 소실→미수집→미확정 사유→지도 상태→바닥 존재→좌표), 충돌 "빌드 증가 0" 은 단독 판정 근거가 아니다(§3.4.1 최종 판정표), A2 최소 구현 목록은 A2-1~12·16~19·21·23~26·28~33(§5.6.1). 2부의 A2 표 문구가 다르면 3부가 우선한다.

| # | 검사 | 자동화 가능 | 근거·입력 | 판정 규칙 | 정상/위반/비교 불가 사례 |
|---|---|---|---|---|---|
| A2-1 | 어셈블리 참조 허용 목록 | 가능 | 1부 §2.1 표, asmdef 11개 + `.meta` GUID(`GUID:` 참조도 이름으로 해석) | 허용 외 참조=위반, 해석 불가 GUID=판정 불가 | 정상: 현행 11개. 위반: WorldSelect→Integrated, Runtime→UnityEngine 허용. 불가: 존재하지 않는 GUID |
| A2-2 | 역참조·순환 | 가능 | 같은 그래프 | 사이클·상위→하위 역방향=위반 | 격리 픽스처로 순환 하나 주입 |
| A2-3 | Runtime Unity 의존 방지 | 가능 | `noEngineReferences`, `Game/Runtime` 소스의 `using UnityEngine*` | 설정 off 또는 사용=위반 | 현재 0건 |
| A2-4 | 공유 모드 쓰기 재도입 | **리뷰 후보만** | `_collisionMode =` 쓰기 지점, 새 배치 코드의 `Cutaway` 참조 | 경고만(계획 원본 "정적 검사"는 오탐 가능, 동작 검증은 H2~H6) | 주석·문자열 오탐 시험 |
| A2-5 | 두 실행의 조건 일치 | 가능 | observation/1 고정 조건(시드·슬롯·면·회전 이력·기준 위치·카메라 행렬·해상도·준비 상태). **HEAD는 식별 정보라 거절 사유 아님**. r2는 카메라 행렬이 `run.json`이 아니라 `raw/*-before.json`에 있다 | 고정 조건 불일치=비교 불가(통과 아님) | T0 r2 `run.json`/`compare.json` 구조 |
| A2-6 | 표본 ID 짝짓기 | 가능 | `id`(실제 키; `sampleId` 아님)+공간+면+기준 위치 | 기대 표본(기준선 ID 전체, `noFloor` 포함) 누락·중복=**실패(1)**, 좌표 비교 대상 0건=표본 없음(3), NaN=통과 아님. 순서는 3부 §5.3.1 | T0 25표본(`sample-*.json`), 51표본(`captures/overlay/*.json`) |
| A2-7 | 표본 존재 vs 화면 가시성 구분 | 가능(분류) | T0 r2.1 H5 7개 개념(`out/h5-visibility-scope.json`) | "표본 있음 ≠ 화면에 보임", 51표본=보임 해석 금지 | r2.1 `tables-h5.md` |
| A2-8 | 실경로 호출 확인(미발동과 실패의 구분은 3부 §5.3) | 부분 가능 | 새 `GridPosition`이 실호출되는지(호출 관찰). 단위 테스트만 통과하고 실경로가 이전 분기로 돌아가는 사례 차단(계획 원본 "회귀 방어") | **정상 발동 조건 충족 후** 실경로 호출 0=실패(1), 발동 입력 미확보=미발동(2) | 실게임에 고의 결함 금지, 픽스처 복사본에서만 |
| A2-9 | 단위·허용 오차 | 가능 | 1칸=0.5 월드 유닛(T0 r2.1), 순수 계산 동일값 | 근거 없는 허용 오차=판정 보류. 실패를 없애려 오차를 자동으로 늘리지 않음 | (r1의 Y 차 2.63e-4는 잘못 통과로 기록된 값이라 근거로 쓰지 않는다. r2 핀+동결 행렬 차 0) |
| A2-10 | T0 기준선 참조 | 가능 | r2 `raw/`·r2.1 `raw-ref/r2-source-hashes.txt`(18개 해시, 조사 시 전부 OK) 상대 경로 | 해시 불일치·파일 부재=비교 불가 | A1 증거 폴더 `git-evidence-status.md` |
| A2-11 | 필수 사례/러너 분리 | 가능 | `tools/required-tests.txt`(유효 목록, 조사 당시 546건·하드코딩 금지)와 `-PlayMode`가 플랫폼을 바꾸는 점 | `total>0`에서 필수 이름 누락=**FAIL(종료 1)**, `total=0`은 필수 목록·Unity 종료 코드와 무관하게 **NO_TESTS(3)**(기존 `Judge-TestResult.ps1` 34행이 42행보다 먼저, 픽스처 `required-missing`·`zero-tests`). 새 검사기의 "판정 불가"는 이를 약화하지 않는다 | `verify.ps1 -SelfTest` 기존 점검 |
| A2-12 | 종료 코드 | 가능 | 새 검사: 0=통과, 1=위반, 2=판정 불가(계획 원본 제안), UTF-8 BOM, PowerShell 5.1 | `verify.ps1` 종료 코드·필수 사례 의미 보존 | — |

**코드 리뷰로만 판정하는 규칙**(자동화 대상 아님): 책임 이동의 타당성, 새 타입의 소비자·제거 결합 서술(§8), partial 분할의 의미, 시각 품질(H5 시각 판독), `ProjectCanonical` 입력 공간(C5)의 의미 검토, 주석의 사실성(C9).

## 10. 미결정 항목과 위험
**디렉터 결정 필요 — 3부 §6이 정본**(결정 주체·필요 시점·결정 전 유지 동작·미결정 상태에서 가능한 작업 표)
- D1. `_covered`의 물리 준비 정의(구덩이 포함 여부): 디렉터. T3의 정의 통일 커밋 직전까지. 이름 분리는 먼저 가능(동작 불변).
- D2. 성능 한도·허용 오차의 합격 수치: 디렉터. 미정이면 A2·T1~T3는 "측정값 보고 + 합격 보류".
- D3. 지붕 반투명·넓은 시야 복원: 이번 개편과 **별도 기능 작업**. 복원·제거 모두 하지 않는다.
- ~~D4. `CaveObservation` 도입~~: **제외**. 게임 규칙·기능·비용을 바꾸지 않는 기술 설계 선택이라 AGENTS §6의 에이전트 영역. 근거가 약하면 T3에서 보류로 하향한다.
A1 완료에 필수인 디렉터 결정은 없다.

**기술 위험(실행으로 확인하지 못함)**
- R1. `ProjectCanonical` 입력 공간(C5): 모서리 둥근 띠에서 `(u,v)` 해 차이 [미확인].
- R2. 면 전환 중 동굴 지도 빌드의 면 혼선(3부 §4.1 a~f): 구조적 위험 6건은 소스로 확인했고 실제 발생·재현은 [미확인].
- R3. Update 순서 미지정으로 Art가 explorer 상태를 1프레임 지연해 읽음(C7) [추정].
- R4. (T2 전까지) `_collisionMode`가 `finally` 밖으로 새면 화면 청크가 정규 좌표로 그려짐 — 현재 `try/finally`로 방어. T2가 필드를 제거하면 사라지는 위험이며, T2 중간 단계에서 범위 객체를 임시로 쓸 때도 이전 값 복원이어야 한다.
- R7. T0 수집기가 비공개 필드 이름에 의존: T2~T5에서 수집기가 깨진다(3부 §3, 어댑터 v2를 게임 변경 전에 검증).
- R5. 4.99칸 초점 점프(과거 관측): 미재현 → T3/H6.
- R6. T0 비차단 후속(1부 §0 계획 원본 §2.3): 마지막 적용 프레임 포함 P95는 T4에 함께 산출, 청크별 비용은 근사, 청크 키 제거 0건과 폐기 직접 측정 불가는 구분, H5 가시성 7개 개념은 A2-7에 반영, `UpdateCave` 마커 지연과 Player/GPU 성능은 미검증.

**미검증(이번 A1에서 하지 않은 것)**: Unity 실행·배치(문서 작업), 화면 캡처, 성능, `Art`·`Workshop`의 컴파일(`check-view-compile` 미포함), 픽셀 패스(좌표계 ⑧).

## 11. 외부 검토 질문(요약, 최종 보고서에 전체 요청문)
소스와 일치하는가 · 의존 방향 준수 · SOLID가 구체 결합을 지우는가 · 불필요 추상화가 있는가 · 상태 소유·수명 책임이 명확한가 · 화면/물리 경계가 안전한가 · 단계별 독립 구현·회귀가 가능한가 · A2로 진행 가능한가.
