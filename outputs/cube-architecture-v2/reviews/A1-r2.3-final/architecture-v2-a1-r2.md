# 지형·탐험 화면 의존 설계 A1 r2.3 — 3부: 외부 검토 지적 대응(T1/T2 경계·수집기·동굴 소유권·A2 계약)

> **상태: A1 r2.3 최종 정정 완료, 한정 외부 검토 대기(범위: A1-F1·F2·F3 및 관련 회귀). 설계 후보이며 구현된 것이 없다.** A1 r1·r2·r2.1 외부 검토의 지적을 실제 소스와 T0 원본으로 다시 확인해 보완한다. 이 문서는 **검증 데이터 계약과 판정 규칙**을 완성하는 문서이며 게임 규칙·성능 목표를 정하지 않는다.
> 1부 [현재 구조](architecture-v2-a1.md), 2부 [목표 구조](architecture-v2-a1-target.md)와 짝이다. 2부의 같은 주제 서술은 이 문서가 **우선**한다(2부에는 이 문서로 가는 링크와 정정만 남긴다).
> 공통 진입점: [architecture.md](architecture.md). 증거: `production/evidence/20261217-112328-A1-r2/`(r2), `production/evidence/20261217-114213-A1-r2.1/`(r2.1), `production/evidence/20261217-115540-A1-r2.2/`(r2.2), `production/evidence/20261217-122737-A1-r2.3/`(r2.3).
> **r2.2(A1 r2.1 외부 검토 "수정 후 재검토" 8건 대응)**: §3.2·§5.7(`observation/1` 완전 계약), §3.3.1(단면 3조건), §3.4.1·§3.4.2(충돌 수집기 접근·결정성, T4 대체 증거), §5.1·§5.1.1·§5.1.2(noFloor, 면 식별, 오버레이 원점), §5.3(판정 순서·픽스처), §5.4(`total=0` 순서), §5.5(A2-6·8·11·14·17·20·21 정정, A2-23~29 추가)가 정정·추가됐다. 정정 이력은 §0.2.
> **r2.3(A1 r2.2 외부 독립 검토 11건 대응)**: §3.3.1(단면 의존 순서·소비 누락/시간 초과), §3.4.1·§3.4.3(충돌 수집기 P0/P1·C/G·재귀속, T1 진입 조건 정본), §5.1.2(복합 키·관찰 범위·ApplyNewSeed 정정), §5.3(독립 검사·미실행·presence 3×3·noFloor 사유), §5.5·§5.7(가시성 스키마·해시·직렬화), §8.1(자체 점검 4단계)이 정정·추가됐다. 정정 이력은 §0.3.
> **r2.3 최종 정정(A1 r2.3 외부 독립 검토: 방향 승인·판정 계약 2건 한정 수정)**: §5.3.2·§5.3.2.1·**§5.3.2.2(신설)**(noFloor·지도 상태 최종 판정표, A1-F1), §3.4.1(충돌 "빌드 증가 0" 귀속·최종 판정표, A1-F2), §5.6·**§5.6.1(신설)**(A2 최소 구현 목록 정정·A2 이후 이관 항목, A1-F3)이 정정·추가됐다. 새 설계 라운드(r2.4)가 아니다. 증거: `production/evidence/20261217-130406-A1-r2.3-final/`. 정정 이력은 §0.4.
> 표기: [확인]=이번에 소스·파일에서 직접 확인, [추정]=소스 구조에서 추론했으나 실행 미확인, [미확인]=조사하지 않음, [재계산]=원본 데이터를 읽는 스크립트로 직접 계산(증거 폴더에 스크립트·출력 보존).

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

### 0.2 r2.2 정정 요약 (A1 r2.1 외부 검토 8건)
외부 검토 의견을 그대로 받지 않고 지적마다 소스·원본으로 독립 재검증했다(`production/evidence/20261217-115540-A1-r2.2/r2.1-response.md`). 결과는 **수용 6·부분 수용 2·반박 0**이다.

| # | 지적 | 독립 재검증 결과 | 판정 | 정정 위치 |
|---|---|---|---|---|
| P1-1 | `noFloor` 표본 계약 누락 | 외부 수치가 전부 일치한다 [재계산]: A·B0~B3 각 51개 ID·noFloor 0·좌표 51, C0~C3 각 51개 ID·noFloor 5·좌표 46, 오버레이 좌표 합 439. 근거 `10-snapshot.cs:205`(noFloor 행에 좌표 없음), `images.ps1:65`(오버레이가 noFloor 제외). r2.1의 "모든 표본에 `position[3]`"은 거짓 | 수용 | §5.3.2, §5.7.1, A2-23 |
| P1-2 | `faceUp`과 실제 면 식별자 혼용 | 소스: `FaceUpVector = _view * Up`(SlotExplorer.cs:240), `_view = Inverse(LookRotation(Forward, Up))`(Faces.cs:163)이라 **어느 면이든 (0,1,0)이다**. 원본: r2 스냅샷 28개·r1 6개가 모두 같은 값 [재계산]. 실제 면은 `FaceNormal`(575)·`StandingFace`(393)로만 얻는다. **T0 원본에서 면은 복원 가능**: 입구 입력 `EnterSlot(6,(0,0,-1))`(run.json `entryDirection`, 00-restore.cs:8)과 지형 지문 142/142 일치(§5.1.2) | 수용(강화) | §5.1.2, §5.7.1, A2-24 |
| P1-3 | `observation/1`의 화면 메시 검증 정보 손실 | 3부 r2.1 §3.2의 청크 행 `{key,sig,near,passage,vhash}`는 `fullHash`·`storedSig/recomputedSig`·정점/삼각형 수·재질·서브메시를 잃는다. 원본은 `vhash`=월드 정점 가중 합, `fullHash`=로컬 메시 내용 해시로 **의미가 다르다**(§5.7.2). 추가 발견: `fullHash` 시작 상수가 표준 FNV-1a와 다르고 변환 행렬·서브메시 구간·접선은 포함하지 않는다 | 수용 | §5.7.1, §5.7.2, A2-25 |
| P1-4 | T3 단면의 설정 유지와 실제 발동 증거 혼용 | 소스: `Cutaway` setter는 `_caveChanged`만 올리고(DetailWorld.cs:511) 소비는 `Stream`이 서명 비교로 한다(634~646, 860, 710). 원본: 전환 3쌍에서 `fullHash` 변화 0/144, **`goId`·`meshId` 변화도 0/144**(재빌드는 기존 GameObject·Mesh를 재사용) → 메시나 인스턴스 ID는 소비 증거가 아니고, 소비의 직접 관찰값은 청크 서명의 `near`(OFF 최종 `{0:144}`, ON 최종 `{1:135,2:9}`, 전환 중간 `{0:6,-1:138}`)뿐이다 | 수용 | §3.3.1, A2-26 |
| P2-1 | T1 충돌 수집기 접근 경로·결정성 계약 | `ClearCollision`·`UpdateCollision`·`CollisionBuilds`는 공개이나 `SlotExplorer._world`·`DetailWorld._root`·`_collisionRoot`는 비공개(Collision.cs:40, DetailWorld.cs:183). `ClearCollision`은 `Object.Destroy`(351)라 **같은 프레임에 옛 객체와 새 객체가 함께 보인다**. 서 있는 구획은 예산과 무관하게 빌드(218) | 수용 | §3.4.1, A2-27 |
| P2-2 | A2-6 공통 표본 0건 판정 충돌 | r2.1의 "수집 성공 후 소실=1"과 "공통 표본 0=3"은 **기대 집합을 어느 쪽에서 정하는가**를 안 적어 충돌했다. 판정 순서를 정하고(§5.3.1) 기준선에서 기대 집합을 먼저 정한다. 검토 입력 9행은 그대로 받지 않고 **기준선 쪽 결함(중복·NaN)은 비교 불가 2**로 세분했다(기준선 무효는 게임 회귀가 아님) | 부분 수용 | §5.3, A2-6, A2-28 |
| P2-3 | 기존 테스트 러너 `total=0` 예외 | 사실이다. `Judge-TestResult.ps1:34`의 `total=0`→`NO_TESTS`가 필수 케이스 검사(42)보다 앞이고, Unity 종료 코드 검사(36)보다도 앞이다. 실행 확인: `judge-order-probe.txt`. 기존 도구는 요구대로 동작하며 **r2.1 문서 §5.4 표의 행 순서가 오해를 줬을 뿐**이라 도구는 수정하지 않는다 | 부분 수용(문서만) | §5.4, A2-11 |
| P3-1 | 오버레이 픽셀 원점 근거 | 식 `px=vx*W, py=(1-vy)*H`(images.ps1:66)를 9상태 439개 전부 재계산해 반올림 포함 **불일치 0** [재계산]. 좌측 상단 원점·아래 방향 Y·소수 한 자리. ring↔PNG 연결은 별개라 [미확인] 유지 | 수용 | §5.1.1 |

### 0.3 r2.3 정정 요약 (A1 r2.2 외부 독립 검토 11건)
외부 검토 의견을 그대로 받지 않고 지적마다 소스·T0 원본·실행 스크립트로 독립 재현했다(`production/evidence/20261217-122737-A1-r2.3/r2.2-response.md`). 결과는 **수용 10·부분 수용 1·반박 0**이다(부분 수용: P3-1 은 자체 점검 범위를 4단계로 나눠 표기하는 방식으로 받음). **검증 기준을 낮춘 곳은 없다**: 판정 우선순위(1>3>2>0)·필수 테스트 규칙·T0 기준선은 그대로이고, 오히려 독립 검사화·미실행 상태 추가·픽스처 확대로 엄격해졌다.

| # | 지적 | 독립 재현 | 판정 | 정정 위치 |
|---|---|---|---|---|
| P1-1 | 가시성 스키마(viewport 범위·occluder 센티널) | 외부 수치 일치 [재계산]: 표본 459(좌표 439·noFloor 20) 중 viewport x,y 화면 밖 251·z≤0 9, `geomOccluders=-1` 144(전부 far-terrain, 수집기가 가림 계산 안 함), `inFrustum` 재계산 불일치 0. r2.2 스키마가 251개를 거절함을 재현(`out/p1-1-viewport-occluders.json`). 범위 제약 폐기, `inFrustum` 재계산, 센티널은 `notMeasured` | 수용 | §5.7.1 G5·G8, V1~V7 |
| P1-2 | `notCollected` 판정 충돌 | 구 시뮬레이터에서 종료 1(기대 2)을 재현. presence 3×3 과 필드 3상태로 재정의 | 수용 | §5.3.2, P 19행 |
| P1-3 | S2/S4 조기 종료 | 구 모델에서 2/3(기대 1)을 재현. **조기 종료를 폐기**하고 독립 검사 + 선행 조건(미실행) | 수용 | §5.3.1, I 9행 |
| P1-4 | 면 불일치와 행 소실 혼합 | 복합 키 `(faceId,id\|key)`·`scope`·`activeFace`로 소실 판정을 관찰 범위가 정하게 함 | 수용 | §5.1.2, FA 11행 |
| P1-5 | 충돌 회귀를 수집기 오류로 오분류 | 구 규칙이 빌드 8(기대 9)인 게임 회귀를 수집기 무효로 분류. P0/P1 두 단계, C/G 분리, 재귀속 절차 | 수용 | §3.4.1, CB·CC 38행 |
| P2-1 | 단면 소비 누락 vs 시간 초과 | 겹침을 재현. 의존 순서 O1~R 와 추적 기준(`tickLiveness`) | 수용 | §3.3.1, K 20행 |
| P2-2 | noFloor vs 동굴 지도 부재 | `CaveMap.FloorAt` null 원인 4가지(추가 발견: 지도 전파 중). `noFloorReason` | 수용 | §5.3.2.1 |
| P2-3 | `ApplyNewSeed(false)` 의미 | `false`는 `background`이며 배치를 정하지 않음. 배치는 직렬화 필드 `_startScrambled=0`. 지형 지문 r2 142/142, r1 25/25 | 수용 | §5.1.2 |
| P2-4 | 해시·숫자 직렬화 | 고정 입력 49건을 JS·C#으로 교차 검증(49/49). 구체 규칙은 §5.7.2·§5.7.3 | 수용 | §5.7.2, §5.7.3 |
| P2-5 | 충돌 수집기 문서 불일치 4건 | "두 번/3회", "공개만/리플렉션", "충돌만/화면 포함", "개수만/Full·Low" 모두 사실. 정본 §3.4.3 | 수용 | §3.4.1, §3.4.3 |
| P3-1 | 자체 점검의 실제 범위 | 정적 점검(N7·R6d·N11)이 실행 검증이 아님을 확인. 4단계 구분 | 부분 수용 | §8.1 |

**추가로 찾은 결함**(외부 지적 밖, `observation-contract-check.md`): 재질 URP/Lit 이 818/1296 기록에 존재(r2.2 "모두 같음" 오류) · `3~32` 는 측정 범위이고 유효성 제약은 `subMeshCount==materials.length`(1296/1296) · `Clear→Update`가 살아 있는 충돌 캐시(반경+1 유지, 최대 25키)를 바꿔 수집 세션이 1회용 · S4 가 변경 후 수집 실패에 의존하던 문제 · `vhash` 는 불일치 필드가 아니라 정합 필드.

### 0.4 r2.3 최종 정정 요약 (외부 독립 검토: 판정 계약 2건 + 목록 1건)
외부 검토는 아키텍처 방향을 승인하고 판정 계약 2건의 한정 수정을 요구했다. 외부 반례를 r2.3 참조 엔진에서 **먼저 재현**한 뒤 고쳤다(`production/evidence/20261217-130406-A1-r2.3-final/out/nofloor-final-before-r2.3.json`). **검증 기준을 낮춘 곳은 없다**(우선순위 1>3>2>0 유지, 기존 167행·우선순위 32건 회귀 없음).
| # | 지적 | 재현·판단 | 정정 위치 |
|---|---|---|---|
| A1-F1 | `noFloorReason` 판정 우선순위 충돌(§5.3.2 "present↔noFloor=1"과 §5.3.2.1 "mapIncomplete·unknown=2", G5, A2-23·31, 엔진 148~155행) | 외부 반례 3건 재현: `present→noFloor·mapIncomplete` 1(기대 2), `present→noFloor·unknown` 1(기대 2), `mapAbsent→mapAbsent` 0(계약 부재). **같은 결함이 반대 방향(`mapIncomplete→present`, `unknown→present`)에도 있음**을 추가로 찾음(r2.3 엔진 계약 행 130행 중 13행 불일치). 판정 순서를 "미확정 사유 → 지도 상태 → 바닥 존재 → 좌표"로 통일 | §5.3.2·§5.3.2.1·**§5.3.2.2**, A2-23·31 |
| A1-F2 | 충돌 "빌드 증가 0 = 미발동 2" 서술(§3.4.1 귀속 표, A2-8, A2-20)이 §3.4.1 상세 판정(C5 반환 확인 / G1·G2)과 충돌 | 참조 엔진은 이미 상세 판정대로 동작(CC5·8·9·10, 신규 20행 모두 일치). **엔진 변경 없음, 문서 서술만 통일**. 빌드 증가 0 단독으로는 어떤 판정도 내리지 않는다 | §3.4.1(귀속 표·최종 판정표), A2-8, A2-20 |
| A1-F3 | §5.6 "A2 최소 구현" 목록에 A2-30~33 누락 | 사실. 목록·개별 검사 단계·진행 시트를 일치시킴. T1~T4 단계별 실증 항목은 A2 로 앞당기지 않음 | §5.6, §5.6.1 |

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

공통 관찰 형식 `observation/1`의 **완전한 계약은 §5.7이 정본**이다(필드별 의미·타입·단위·좌표 공간·필수성·원본 출처·변환·미수집/비적용 표현·비교·불일치 판정·최초 사용 단계). 이 절에 있던 요약 표는 삭제했다: 표본 존재 상태(`noFloor`), 실제 면 식별, 청크 `fullHash`·`storedSig/recomputedSig`·정점/삼각형 수·재질·서브메시, 단면 소비 관찰이 빠져 있어 T1~T4 비교에 쓸 수 없었다(r2.1 외부 검토 P1-1~P1-4).


### 3.3 단면 검사의 분리와 강제 전환 계약 (P1-3)
**두 검사는 별개의 계약이며 한쪽 통과가 다른 쪽 통과를 뜻하지 않는다.**

| | 검사 A — 자연 상태 회귀 | 검사 B — 동일 위치 단면 전환 회귀 |
|---|---|---|
| 목적 | 변경 전후 **각 위치의 자연 상태**와 화면 결과 보존 | **같은 위치**에서 OFF→ON→OFF 때 공통 지형 위치 불변·단면 실제 발동 |
| 위치 | 입구 A(u=732.635, v=1762.517, feet=2326, 침하 7), 지붕 아래 B(u=731.5, v=1762.5, feet=2326, 침하 1), 보조 C(u=704.5, feet=2312). **서로 다른 위치·지형** | 한 위치(B 또는 C)에서만 |
| 고정 조건 | 시드·슬롯·면·카메라·준비 상태, 위치별로 변경 전후 동일 | 위 + 같은 위치·높이·카메라 |
| 판정 입력 | `worldCutawayActive`·표본(display/canonical)·서명·메시 해시의 위치별 변경 전후 값 | 강제 OFF/ON/OFF 사이의 표본 불변(최대 차 0, 조건 3), **요청 유지**(조건 1), **청크 처리 소비**(조건 2) — 세 조건을 따로 판정(§3.3.1), **자연 복원** |
| 통과가 뜻하는 것 | 각 위치의 자연 동작 보존 | 단면 전환이 좌표·표본을 바꾸지 않음 |
| 통과가 뜻하지 않는 것 | 동일 위치 전환 회귀 없음 | — |
A와 B는 위치와 침하량이 달라(A 침하 7, B 침하 1) 서로를 대체하지 못한다. 보고서에는 항상 검사 A·B를 **따로 적고**, B가 비교 불가·미검증이면 그렇게 쓴다(A 통과로 덮지 않는다).

**기존 T0 강제 전환의 의존성(소스 확인)**: OFF=`world.Cutaway=null`, `SlotExplorer._cutaway`(explorer 사본)는 유지. 다음 `Tick`의 `UpdateCave`(SlotExplorer.cs:1018)는 `cutaway.DiffersFrom(_cutaway, …)`가 거짓이라 `world.Cutaway`를 다시 쓰지 않는다. 즉 **OFF 유지가 사본에 의존한다**.

**T3에서의 위험**: 사본 제거 후에는 `UpdateCave`가 `world.Cutaway`(null)와 비교해 같은 Tick 안에서 단면을 되살린다. 한 Tick의 순서는 `UpdateCave` → `UpdateUnderground` → `StreamNearbyFaces`(1부 §2.4)이므로, 수집기가 Tick **앞**에서 null을 써도 `UpdateCave`가 먼저 되살린 뒤 `Stream`이 서명을 읽고, **뒤**(`LateUpdate`)에서 써도 그 프레임의 청크 입력은 이미 ON을 본다 [순서 근거 추정, 미실증]. 따라서 **수집기 쪽 사본·쓰기만으로 "게임이 단면을 되살리지 않는다"를 보장한다고 단정하지 않는다**. 사본을 검증용으로 되살리는 것도 하지 않는다(제거 대상 이중 상태 재도입 금지). 런타임 동굴 규칙은 검증 편의로 바꾸지 않는다.

**T3 게이트(검사 B의 실증과 실패 처리)**
1. **T3 코드 변경 전**: 기존 강제 전환 계약의 의존성(위)을 재확인하고, 변경 전 기준선(r2의 B0~B3·C0~C3)을 보존·참조한다.
2. **T3 첫 하위 단계는 사본 제거가 아니라 실증**: 외부 제어 후보(수집기 쓰기 시점, 갱신 순서·상태 소유권에 근거한 평가)가 **사본 없이도** 조건 1(`reverted=false`)·조건 2(소비 관찰)를 만드는지 격리 복사본에서 실증한다. 후보를 순서·소유권 근거 없이 채택하지 않는다.
3. 실증에 **성공**하면 검사 B를 그 방법으로 수행. **실패**(유지 불가)하면: 검사 B는 해당 버전에서 **비교 불가/미검증**으로 기록하고 H5·H7의 해당 비교도 같은 판정이다. 이때 T3는 **기존 경로 유지**(`_cutaway` 사본 제거를 보류)하거나 **별도 판단 요청**(디렉터·외부 검토에 "검사 B 확보 불가, 수용 여부" 요청) 중 하나로 멈춘다.
4. 검사 B가 확보되지 않은 상태에서 **T3 완료와 T4 진입을 자동 승인하지 않는다.** 검사 A만 통과한 T3는 "조건부(검사 B 공백)"로 기록하고 공백을 수용한다는 명시적 결정(별도 판단)이 있어야 T4를 시작한다.
5. 요청이 청크 처리에 소비됐다는 증거(§3.3.1 조건 2)가 없으면 통과하지 않는다: 발동 입력을 확보하지 못함(`E=0`)=미발동(2), 확보했는데 소비가 없음=실패(1). `world.Cutaway` 값 유지만으로 통과시키지 않는다.
복구: 하위 단계 2가 실패하면 T3 변경 커밋을 되돌리고(사본 제거는 아직 안 했으므로 되돌릴 것이 거의 없다) 동굴 소유권 분리(§4)는 검사 B와 무관하게 별도 단계로 진행할 수 있는지 외부 검토에서 정한다.

| 상태 | 정의 | 수집 방법 |
|---|---|---|
| 자연 | 게임 규칙이 정한 상태(입구 A=OFF, 지붕 아래 B=ON) | 위치만 지정, 아무것도 건드리지 않음. **검사 A의 기준선** |
| 강제 OFF/ON | 같은 위치에서 단면만 바꾼 상태 | 검사 B 전용. 설정 후 N프레임 매 프레임 `world.Cutaway`를 기록(조건 1)하고 설정 직후·안정화 후 청크 서명을 기록(조건 2) |
| 종료 후 복원 | 자연 상태로 복귀 | 시작 값과 같은지 확인 |

#### 3.3.1 단면 3조건: 요청 유지 · 소비 · 보존 (P1-4)
`world.Cutaway` 값이 유지된다는 사실은 **실제 청크 처리가 그 값을 사용했다는 증거가 아니다.** 세 조건을 따로 관찰하고 따로 판정한다. 검사 A/B 분리·T3 게이트(§3.3 위 표·아래 게이트)는 그대로 유지한다.

**소스로 확인한 소비 경로** [확인]
| 단계 | 내용 | 근거 |
|---|---|---|
| 설정 | `Cutaway` setter가 `_caveChanged |= (이전 ≠ 새 값)`을 올리고 값을 저장한다. 이 setter는 청크를 건드리지 않는다 | DetailWorld.cs:511 |
| 소비 시작 | 같은 Tick의 `StreamNearbyFaces → Stream`이 `_caveChanged`를 `false`로 내리고, 저장 서명 ≠ `SignatureOf(key)`인 청크의 서명을 `-1`(낡음)로 표시한다. Tick 순서는 `UpdateCave`→`UpdateUnderground`→`StreamNearbyFaces`→`UpdateCollisionStreaming`이다(r2.1의 "[순서 근거 추정]"이 소스로 확인됨) | SlotExplorer.cs:650~653, DetailWorld.cs:634~646 |
| 서명 | `SignatureOf`는 `near = _cutaway==null ? 0 : IsNearChunk ? 2 : 1`과 통로 지문을 섞는다. **서명은 `BeginChunk` 시점에 잡힌다** | DetailWorld.cs:1213~1217, 860 |
| 재빌드 | 낡은 청크는 `pending`에 들어가 시간 예산 안에서 `BeginChunk(key, existing)`로 **기존 GameObject를 재사용해** 다시 만들고, 완료 때 `done.Signature == SignatureOf(key)`이면 그 서명을, 아니면 `-1`을 기록한다 | DetailWorld.cs:695~710 |
| 단면이 메시에 미치는 직접 효과 | 가까운 구획만 `ReadsCaveVoxels`가 굴 복셀을 읽는다. 그러나 지붕을 메시에서 걷어내지 않는다(`HeightShown` 주석, 디렉터 2026-12-16) | DetailWorld.cs:1206~1208, 1288 |

**T0 원본이 보인 것** [재계산: `t0-sample-analysis.json`, `observation-contract-check.md`]
- 강제 OFF→ON→OFF 3쌍(B0→B1, B1→B2, B2→B3)에서 **`fullHash` 변화 0/144, `goId` 변화 0/144, `meshId` 변화 0/144**. 따라서 "메시가 바뀌어야 발동" 또는 "인스턴스가 새로 생겨야 소비"라는 조건은 **잘못된 조건**이며 만들지 않는다.
- 서명 `near` 최종 분포: 자연 입구 A·강제 OFF(B1·B3·C1·C3) `{0:144}`, 지붕 아래 ON(B0·B2·C0·C2) `{1:135, 2:9}`(2인 구획 집합 = `nearByCutaway` 9개). 9상태·144청크 전부 `storedSig == recomputedSig`, `near`·`passage`는 `storedSig`에서 파생(`near=stored&3`, `passage=stored>>2`)된 값과 일치(불일치 0).
- 전환 중간 스냅샷(`-switch.json`): B1 `near={0:6,-1:138}`·`caveChanged=false`·`signatureMinus1=138`·`jobActive=true`, B2 `{2:5,-1:139}`, B3 `{0:6,-1:138}`. 즉 **소비는 서명 `-1` 표시→재빌드→새 서명 기록으로만 관찰된다.** C 상태는 최종 값만 있고 중간 스냅샷이 없다.

**세 조건의 관찰·판정**
| | 조건 1 — 요청 상태가 설정되고 유지됐는가 | 조건 2 — 청크 처리 경로가 그 상태를 소비했는가 | 조건 3 — 처리 완료 뒤 공통 지형 표본이 보존됐는가 |
|---|---|---|---|
| 실제 관찰값 | `world.Cutaway`(공개) null/비null, T3 이전에는 `SlotExplorer._cutaway`(사본)도 | 청크별 `storedSig`·`recomputedSig`·`near`, `ready{caveChanged, jobActive, pendingList, signatureMinus1, streamRemaining}` | 표본 `coords.display`·`coords.canonical`(`presence=present`만) |
| 수집 위치·시점 | 설정 직후 같은 프레임, 이어서 매 프레임(최소 N=60), 종료 직전 | (a) **설정 직후·다음 Tick 이전**: `E`=`storedSig≠recomputedSig` 청크 수, `caveChanged` (b) 소비 중 정보용 스냅샷 (c) 안정화 후 전체 청크 | 안정화 후 1회(`jobActive=false ∧ pendingList=0 ∧ signatureMinus1=0 ∧ streamRemaining=0 ∧ caveChanged=false`가 연속 60프레임) |
| 발동 전제 | 설정 쓰기가 값을 실제로 바꿈(이전 값≠요청) | `E ≥ 1` 그리고 (a)에서 `caveChanged=true` | 조건 1·2 충족 |
| 성공 | 모든 관찰 프레임에서 값=요청 | 안정화 후 모든 청크 `stored==recomputed≥0` ∧ `near`가 요청 상태의 함수와 일치(OFF→전부 0, ON→전부 1 또는 2이며 2인 집합=`nearByCutaway`) ∧ `caveChanged=false` | 요청 상태 간·자연 상태와 표본 최대 차 0 |
| 실패(1) | — | **전제를 충족(E≥1)하고 조건 1도 충족했는데** 안정화 후 하나라도 `stored≠recomputed`이거나 `near`가 요청이 아닌 상태의 값(소비 누락·다른 상태 소비) | 조건 1·2 충족 후 표본 차 > 0 |
| 미발동(2) | 설정 쓰기가 값을 바꾸지 못함 | `E = 0`(서명이 달라질 변화가 없음, 이미 같은 상태), 또는 (a)가 `caveChanged=false`(관찰 시점 오류 — 수집기 결함이라 미검증으로 취급) | 조건 2가 미발동이면 조건 3은 실행하지 않음 |
| 비교 불가(2) | **값이 N프레임 안에 풀림(`reverted`)** — 게임이 단면을 되돌림 | 안정화 시간(수집기가 정한 상한) 안에 도달 못 함 | 안정화 전 |
| 복원 확인 | 종료 후 시작 시 `Cutaway`·사본 값으로 돌아감 | 복원 후 안정화에서 서명이 자연 상태 함수와 일치 | 복원 뒤 표본이 시작 값과 같음 |
- **판정 규칙**: 조건 1이 비교 불가·미발동이면 조건 2·3은 실행하지 않고 "선행 조건 실패"로 적는다(가짜 실패로 집계하지 않는다). 조건 2가 실패(1)면 검사 B는 실패다. 어느 경우에도 **검사 A 통과가 검사 B를 대체하지 않는다**.
- **정상 발동 조건을 확보했지만 소비가 없으면 실패(1), 발동 입력 자체를 확보하지 못하면 미발동(2)**이다. 두 경우를 한 판정으로 합치지 않는다.
- **T0 기준선에 대한 평가**: B1·B2·B3는 중간 스냅샷으로 소비가 직접 관찰됐다(조건 2 근거 있음). C1~C3는 최종 서명 분포만 있으므로 "필요조건 일치"까지만 증거이고 중간 증거는 없다. 설정 직후의 `E`와 `caveChanged`는 T0에 **기록되지 않았다**(미수집). 따라서 T3 이후 비교는 신규 수집기의 조건 2(a)·(c)를 새로 기록해 쓰고, T0의 B/C를 "변경 전 기준"으로는 최종 서명·표본·메시 해시 수준에서만 쓴다.
- **T4 서명 구조 변경 시 대체 증거**(§3.4.2와 연결): 조건 2의 증거는 **"요청 상태가 청크 처리 입력에 들어갔고, 상태 변화로 영향받는 청크 집합이 재처리됐으며, 완료 표지가 있다"**는 의미를 가져야 한다. 서명이 바뀌면 어댑터 v2가 같은 의미를 (i) 설정 직후 영향 청크 수 `E'`, (ii) 안정화 후 모든 청크의 저장 상태 서명이 요청 상태 함수와 일치, (iii) 완료 표지로 다시 낸다. 새 구현이 청크별 상태 서명을 더는 두지 않아 (i)(ii)를 낼 수 없으면 검사 B의 조건 2는 **미확보**이며 §3.3 게이트(T3 완료·T4 진입 자동 승인 금지)를 적용한다. 이때 게임 코드에 검증 전용 훅을 추가하지 않는다.
- **조건 2 의 의존 관계와 귀속 (r2.3, P2-1)**: 조건 1·2·3 은 아래 순서로만 선행 조건을 가진다. 선행이 어긋나면 후속은 **미실행**(코드 없음), 후속이 독립 사실이면 보존한다.
| 순서 | 검사 | 선행 조건 | 어긋남 |
|---|---|---|---|
| O1 | 수집기 관찰값(`E`·`caveChangedAtSet`·`reverted`·복원)이 기록됨 | — | 미기록 → **미검증 2**(수집기 관찰 실패) |
| O2 | **관찰 환경 정상**: `ticksAdvanced ≥ minTicks` ∧ `timeScale>0` ∧ 일시정지 아님 | O1 | **비교 불가 2**, 이후 미실행 |
| C1 | 요청 유지 | O2 | `reverted`=2, 설정이 값을 안 바꿈=미발동 2 |
| C2a | **정상 발동 입력 확보**: `E ≥ 1` ∧ `caveChangedAtSet=true` | C1 | `E=0`=미발동 2, `E≥1`인데 `caveChangedAtSet=false`=미검증 2(관찰 시점 오류=수집기 결함) |
| C2b | **소비·안정화** | C2a | 아래 표 |
| C3 | 표본 보존 | C2b 통과(안정화 완료) | 차>0=1, 미수집=2, 소비가 안 끝났으면 미실행 |
| R | 요청 상태 복원·해제 | (항상 실행) | 복원 실패=2(**그 세션 이후 측정 폐기**), 앞선 1 을 덮지 않음 |
**C2b 상세(소비 누락 1 과 시간 초과 2 가 겹치지 않게 한다)**: 안정화 상한(`deadlineFrames`) 안에 안정화되면 최종 서명이 `stored==recomputed≥0` ∧ `near`가 요청 함수와 일치할 때 통과, 아니면 **1**(다른 상태 소비·소비 누락). 상한까지 안정화되지 않으면 **마지막 30프레임 추적**으로 가른다.
| 추적 관찰 | `tickLiveness` | 판정 |
|---|---|---|
| `caveChanged=true`가 계속 유지(Stream 이 플래그를 내리지 않음) | `proven` | **소비 누락 1**(외부 반례: E≥1·caveChangedAtSet=true·요청 유지 성공·소비 없음) |
| 같음 | `notProven` | **2**(Tick·소비 경로 실행이 입증되지 않아 게임 결함과 관찰 실패를 구분할 수 없음) |
| `caveChanged=false`이고 남은 작업(`pending+signatureMinus1+streamRemaining+jobActive`)이 **줄고 있음** | — | **재빌드 진행 중 시간 초과 2**(상한 확장 후 재측정) |
| `caveChanged=false`이고 남은 작업이 **줄지 않음**(정체) | `proven` | **1**(재빌드 정체) |
| 같음 | `notProven` | 2 |
`tickLiveness=proven`의 입증 방법(후보): 같은 세션에서 요청 전에 `caveChanged`의 true→false 전이를 **관찰한 적이 있음**(자연 단면 전환) ∨ 수집기가 Tick 구동을 증명하는 변수를 읽음. **최종 방법은 T3 착수 전(검사 B 실증 단계)에 확정한다. 확정 전에는 `notProven`이며 소비 누락(1)을 내지 못한다**(2 로만 집계되어 T3 자동 승인이 막힌다). 이는 열려 있는 구현 입력이며 A2-26 은 `tickLiveness`를 입력 필드로 받는 합성 픽스처(K0~K16)로 점검한다.

### 3.4 단계별 회귀 검증 유지 계획 (P1-2)
**충돌 메시 기준선은 기존 T0에 없다**(`10-snapshot.cs`는 화면 `MeshFilter.sharedMesh`만 수집, `MeshCollider` 접근 0건 — 확인). T1-b·T1-e가 의존하므로 순서를 다음처럼 통일한다. **기존 T0 전체를 다시 측정하지 않고, T1 직전에 충돌 기준선과 화면 변환·서브메시 구간 기준선(T0 에 없는 두 필드)만 추가로 확보한다.**

| 시점 | 수행 내용 |
|---|---|
| A2 | 충돌 메시 관찰 형식(§3.4.1), 비교 규칙, 실패 픽스처(충돌 분기 오연결·메시 누락·해시 비결정) 준비. 수집기 자체는 구현하지 않는다 |
| **T1 게임 코드 변경 전** | ① 충돌 정점 수집기를 **기존(변경 전) 게임 코드에서** 준비 ② P0 수집기 자체 검증 B1~B8(같은 HEAD 3회 결정성 포함, §3.4.1) ③ 기준점 A·B·C의 충돌 기준선과 화면 `localToWorld`·`subMeshRangesHash` 기준선 확보(진입 조건 정본: §3.4.3) |
| T1 게임 코드 변경 후 | **같은 수집기**로 전후 충돌 메시 비교(T1-b), 오연결 픽스처로 실패 검출(T1-e) |
| T2 게임 코드 변경 전 | 어댑터 v2가 현행 게임에서 v1과 같은 값(충돌 해시 포함) |
| T2 게임 코드 변경 후 | 공유 모드 제거 결과(호출 순서 교환·끼어들기) + 충돌 메시 비교 |
**T1 시작 조건**: 충돌 수집기가 없거나 기준선이 없으면 **T1 변경을 시작하지 않는다.** 게임 코드에 검증 전용 API를 먼저 추가하지 않는다(수집기 접근은 읽기 전용 리플렉션 허용, 정본 §3.4.1·§3.4.3). 이번 A1에서는 수집기 구현과 Unity 측정을 하지 않는다.

| 단계 | 기존 수집기 유지 | 바꿀 수집 부분 | 호환성 확인 시점 | 실패 시 처리 |
|---|---|---|---|---|
| A2 | v1 보존, 변환기·비교 도구 신규 | 변환기가 r1·r2·r2.1 raw를 observation/1로 읽기(§3.1.1 `미수집` 표기) | A2 픽스처(원본 파일 입력) | 변환 불가 필드 `미수집`, 통과 금지 |
| T1 | v1(화면)+**신규 충돌 수집기** | 충돌 정점 수집 추가 | 변경 **전** 기존 코드에서 수집기 검증·기준선 | 수집기·기준선 없으면 T1 시작 금지 |
| T2 | 어댑터 v2(v1+v2 이름 인식) | `_collisionMode` 읽기 제거(구조적 해당없음) | **게임 변경 전** 같은 HEAD에서 v1=v2 | 불일치면 수집기 수정, 게임 변경 금지 |
| T3 | 어댑터 v2 | `_covered`·`_cutaway`·`_buildingCave`를 §3.1.1 의미 키로 매핑. 검사 B는 §3.3 게이트 | 게임 변경 전 v1=v2(의미 키별) | 검사 B 실증 실패 시 §3.3-3 |
| T4 | 어댑터 v2 | `SignatureOf`·`_job`·`_pending` 의미 매핑 | 변경 전 같은 HEAD 동치 | §3.4.2 |
| T5 | 어댑터 v2 | 카메라 필드 이동 | 변경 전 | 정착 판정 불일치면 중단 |
| T6 | v1·v2 | 전체 비교 | 마지막 | 비교 불가는 사유 기록 |

#### 3.4.1 충돌 수집기 접근 경로·결정성·원인 귀속 계약 (r2.3: P1-5, P2-5)
**설계 가능성과 실증 완료를 구분한다.** 아래는 소스로 확인한 설계 계약이며 **수집기는 구현하지 않았다**(이번 A1 범위 밖). 실증은 T1 직전 단계(§3.4.3)의 몫이다. 기대 판정은 합성 입력 픽스처 38행으로 점검했다(`verdict-matrix.md` CB·CC, **설계 점검이며 실행 검증이 아니다**).

**접근 경로 계약**(r2.2 ①~⑫ 유지·정정)
| # | 계약 항목 | 설계 결정과 소스 근거 [확인] | 상태 |
|---|---|---|---|
| 1 | 대상 월드 식별 | `SlotExplorer._world`(비공개)를 T0 수집기와 같은 읽기 전용 리플렉션으로 얻는다. `SetActiveFace`가 `_world`와 `_faceFrame`을 **함께** 바꾸므로(Faces.cs:153~155) 같은 프레임의 `(_world, FaceNormal)` 쌍은 일관된다. 면 식별자는 공개 `FaceNormal`로 기록한다(`faceUp` 아님, §5.1.2) | 설계, 미실증 |
| 2 | 충돌 루트 접근 | `DetailWorld._collisionRoot`(비공개, 첫 `BuildCollisionChunk`에서 생성, Collision.cs:40·297~304)를 리플렉션으로 읽는다. 객체 이름 `Collision {x},{z}`, 레이어 2 | 설계, 미실증 |
| 3 | **리플렉션 허용 범위(정본, 다른 문서는 이 항을 따른다)** | **읽기 전용 리플렉션을 허용한다**(공개 멤버만 쓴다는 서술은 폐기): `SlotExplorer._world·_u·_v·_feet·_covered`, `DetailWorld._collisionRoot·_root`, **`DetailWorld._collision` 사전 전체와 항목 `CollisionChunk.{Object,Mesh,Collider,Full,Low}`**(개수 교차 검증과 G7 `full/low` 기록에 모두 필요). 쓰기는 리플렉션으로 하지 않는다. 상태를 바꾸는 호출은 **게임의 공개 메서드** `ClearCollision()`·`UpdateCollision(...)`(T3 에서 `Cutaway` setter)뿐이다 | 설계 |
| 4 | 검증 전용 API 금지 | 게임 런타임에 수집 전용 멤버를 **추가하지 않는다**. T1 변경 커밋에 수집기 지원 코드를 섞지 않는다 | 원칙 |
| 5 | `ClearCollision` 후 지연 삭제 | `ClearCollision`은 `_collision.Clear()`로 **공개 개수를 즉시 0 으로** 만들고(Collision.cs:248~255) 객체는 `Object.Destroy`(351)라 프레임 끝까지 계층에 남는다. **규칙**: `Clear` 전에 루트 자식 `GetInstanceID` 집합 `pre`를 기록하고 수집 대상은 `pre`에 없는 자식만으로 한다 | 설계, 미실증 |
| 6 | 생성 예산·시간 | 서 있는 구획은 예산과 무관하게 빌드(Collision.cs:206). 수집기는 게임의 강제 경로와 같은 값 **`budget=64`, `maxMilliseconds=0`**(SlotExplorer.cs:758~759)을 쓴다 | 설계 |
| 7 | 예상 청크 키 집합(산식) | `radius = underground ? 1 : 2`, `center = clamp(⌊u/16⌋, 0, last)`, `last=(Width−1)/16`, 키 = 중심 ±radius 정사각을 `[0,last]`로 자른 집합. A·B·C(`covered=true`)는 9개(B: x 44~46, z 109~111). `ChunkSize=16`은 비공개 상수라 **개수 일치로 검증** | 설계 |
| 8 | 생성 완료 | `UpdateCollision`은 동기 호출(반환=완료) | 설계 |
| 9 | 기준선 수집기 결정성 | **같은 HEAD·같은 A·B·C에서 3회 연속 수집**(각각 `Clear`→`Update`→수집). 키 집합·구획별 `meshLocalHash`·`localToWorld`가 3회 모두 같아야 합격(§3.4 표의 "두 번"은 폐기) | 게이트 |
| 10 | 해시·변환 | `meshLocalHash`(§5.7.2)와 `localToWorld[16]`을 **분리 기록**. `mesh.isReadable=false`면 수집기 무효 | 설계 |
| 11 | **수집 후 게임 상태(정확한 복구 범위)** | `UpdateCollision`은 반경 밖 구획을 **`반경+1`까지 남긴다**(`|key−center|>radius+1`일 때만 삭제, Collision.cs:225). 즉 **살아 있는 게임의 캐시**는 최대 `(2(radius+1)+1)²`(굴 속 25개)이고 `Clear→Update`로 만든 집합은 `(2·radius+1)²`(9개)이다. **`Clear→Update`는 캐시 집합을 바꾸며 복구할 수 없다**(`Full/Low` 플래그, 먼 구획, `CollisionBuilds`·`CollisionBuildMilliseconds` 누적값). 따라서 **충돌 수집 세션은 1회용**이다: 수집 뒤 그 세션에서 다른 기준선(성능 H7·화면·단면)을 측정하지 않는다. 같은 세션의 다른 측정은 **수집 전에** 끝낸다 | 규칙(격리 수집) |
| 12 | 기준선·변경 후 수집기 동일성 | 같은 수집기 스크립트(SHA-256 기록)·같은 인자·같은 A·B·C. 해시가 다르면 비교 불가(2) | 규칙 |

**두 단계 판정**(r2.2 의 "빌드 증가가 기대와 다르면 수집기 무효"는 게임 회귀를 수집기 오류로 오분류해 폐기)
| 단계 | 시점 | 목적 | 결과 |
|---|---|---|---|
| **P0 기준선 수집기 자체 검증** | 게임 변경 **전** HEAD | 수집기가 정상 게임을 정확히 읽는가 | 아래 B1~B8 중 하나라도 어긋나면 **수집기 무효(2), T1 시작 금지**. 이 단계에는 "게임 회귀"라는 판정이 없다(기준이 아직 없다) |
| **P1 변경 후 회귀 검사** | 게임 변경 **후**, 같은 수집기 | 변경이 충돌 메시를 바꿨는가 | 아래 C·G 검사. **수집기 측 사실(C)이 정상일 때만 게임 측 사실(G)을 게임 판정으로 쓴다** |
**P0(B)**: B1 접근 경로 해석(예외·null 없음) / B2 수집 인자 = 게임 강제 경로 인자(`underground=_covered`, `budget=64`, `ms=0`) / B3 대상 월드·면 일치 / B4 **`Clear` 직후 `CollisionChunkCount=0`**(깨끗한 출발) / B5 `UpdateCollision` 예외 없이 반환 / B6 관찰 키 = 산식 키 **그리고** `키 수 = CollisionChunkCount = CollisionBuilds 증가 = 내부 사전 개수` / B7 구획마다 객체 1개·`MeshCollider`·`sharedMesh≠null`·읽기 가능·정점·인덱스>0(인덱스%3=0) / B8 3회 결정성.
**P1 수집기 측(C)**: C1 수집기 파일 해시 = 기준선 / C2 접근 경로 해석 정상 / C3 수집 인자 = 기준선 / C4 대상 월드·면 일치 / C5 `UpdateCollision` 호출·반환 확인(**미확인이면 미발동 2**) / C6 메시 읽기 가능 / C7 지연 파괴 필터 뒤 같은 키 중복(그 키만 **원인 미확정 2**). **C1~C6 중 하나라도 어긋나면 게임 측 검사는 미실행**(관찰을 신뢰할 수 없다), 결과 2.
**P1 게임 측(G)** — C 정상일 때: G0 `ClearCollision` 사후 조건(공개 개수 0) 위반=**1** / G1 개수 일관성(키 수·공개 개수·빌드 증가·내부 사전 개수 모두 일치) / G2 필수 구획 소실(기준선 키 − 관찰 키)=**1**, 추가 구획=**1**(허용 목록 밖) — 단 G1 이 불일치면 소실·추가는 **원인 미확정 2** / G3 구획별: `MeshCollider` 누락=1, `sharedMesh=null`=1, 비정상 빈 메시=1, `meshLocalHash` 불일치=1, **`localToWorld`만 변경**=1(면 회전이 의도인 단계만 허용 목록) — G3 는 G1 불일치여도 **독립 사실로 1 을 보존**한다.

**귀속 표(무엇을 근거로 1·2·3 인가)**
| 상황 | 근거 | 판정 |
|---|---|---|
| 기대 9·유효 8·빌드 증가 8·공개 개수 8·내부 사전 8, 접근·인자 정상(외부 반례) | C 정상 + G1 일관 + 기준선 키 1개 부족 | **실패 1**(CC8) |
| 빌드 증가 9·공개 개수 8·키 8 | G1 불일치(만들었다 사라짐 등) | **원인 미확정 2**(CC9) |
| 수집기 파일 해시 다름 / 접근 경로 실패 / 인자 다름 / 월드 불일치 | C1~C4 | **2**, 게임 판정 미실행(CC1~CC4) |
| `UpdateCollision` 호출·반환 미확인(빌드 증가는 0 이든 9 든 무관) | C5 | **미발동 2**(CC5, F2-2a·2b). 게임 측 검사 미실행 |
| 정상 인자·정상 반환·빌드 증가 0·구획 0(서 있는 구획은 항상 빌드되는 규칙 위반) | C 정상 + G1 일관 + G2 | **실패 1**(CC10, F2-3) |
| 빌드 증가 0이나 반환 확인·공개 개수 9·관찰 9(카운터와 관찰이 모순) | C 정상 + G1 불일치 | **원인 미확정 2**(F2-9a). 미발동이 아님 |
| 지연 파괴 필터 뒤에도 한 키가 두 객체 | C7 | 그 키 **원인 미확정 2**, 다른 키의 G3 불일치는 **1 보존**(CC7·CC7b) |
| `MeshCollider` 누락 / `sharedMesh=null` / 빈 메시 / 해시 불일치 / 행렬만 변경 | G3 | **1**(CC11~CC15) |
| `ClearCollision` 뒤 공개 개수가 0 이 아님 | G0 | **1**(CC17) |
| 수집기 무효(C)와 게임 결함(G)이 동시 | C 가 신뢰 조건 | **2**(게임 판정 미실행, CC19) |
| 기준선 충돌 구획 0(방어적 입력) | — | 표본 없음 3(CC21) |
**충돌 판정 최종표 (r2.3 최종 정정, A1-F2)** — "빌드 증가가 0" 이라는 사실만으로 어떤 판정도 내리지 않는다. 판정은 **C(수집기 측)가 먼저, 그 뒤 G(게임 측)**이며, 빌드 증가는 G1 일관성의 한 항일 뿐이다.
| 상황 | 단계 | 기대 판정 |
|---|---|---:|
| 수집기 접근·인자·대상 월드 오류 | C2·C3·C4 | 2 (게임 판정 미실행) |
| `UpdateCollision` 호출·반환 미확인 | C5 | 2, 미발동 |
| 정상 인자·정상 반환·빌드 0·구획 0 | C 정상 + G2 | 1 |
| 기대 9개·실제 8개·빌드 증가 8·공개 및 내부 개수 8 | C 정상 + G1 일관 + G2 | 1 |
| 빌드 증가 9·공개 개수 8·관찰 키 8 | G1 불일치 | 2, 원인 미확정 |
| 정상 수집 후 필수 충돌 메시 소실 | G3 | 1 |
| 정상 수집 후 메시 해시 또는 물리 배치 변경 | G3 | 1 |
| 기준선 표본 자체가 0인 방어적 입력 | G2 | 3 |
**P0 와 P1 을 섞지 않는다**: P0(변경 전 HEAD, 기준선 수집기 자체 검증)에서는 "게임 회귀"라는 판정이 없다 — 빌드 증가 0·구획 0, 반환 미확인, 개수 불일치는 모두 **수집기 무효 2 → T1 시작 금지**(B5·B6). P1(변경 후)에서는 같은 관찰이 C 정상일 때 게임 측 사실(1 또는 원인 미확정 2)이 된다. 위 8행과 P0 변형은 `production/evidence/20261217-130406-A1-r2.3-final/out/collision-final.json`(20행)로 실행했고 기존 CB·CC 38행은 그대로 통과한다.
**원인 미확정(2)의 처리(재귀속 절차 R-ATTR)**: 통과로 집계하지 않고 단계 승인도 하지 않는다. ① 같은 수집기(해시 동일)를 **기준선 HEAD에서 P0 로 다시 실행**해 B1~B8 합격을 재확인한다 ② 변경 HEAD 에서 **같은 격리 세션 조건으로 2회 더** 수집한다 ③ ①이 합격이고 ②의 3회 모두 같은 불일치면 **게임 회귀로 재분류(1)**, ①이 불합격이면 수집기 결함(2 유지, 수집기 수정 후 P0 부터), 결과가 갈리면 2 유지(비결정). 자동으로 1 로 올리지 않는다.
**게이트 유지**: T1 게임 코드 변경 **전에** 충돌·화면 확장 수집기를 준비하고 P0 로 자체 검증하며 기준선을 확보한다(§3.4.3). 없으면 T1 을 시작하지 않는다.
참고: `SetViewRotation`이 `_collisionRoot.localRotation = Inverse(view)`를 갱신한다(DetailWorld.Graytail.cs:215). `localToWorld`는 수집 시점의 값을 쓴다.

#### 3.4.2 T4 서명 비교의 목적 구분
| 시점 | 목적 | 기준 | 요구 |
|---|---|---|---|
| T4 **변경 전**, 같은 HEAD, 수집기 동치 확인 | 수집기가 기존 의미를 그대로 읽는가 | T0 r2: 서명 144(근접 9·원거리 135·통로 0), 메시 내용 변경 0 | **144개 서명·의미 일치**(이것은 수집기 검증이지 게임 합격 기준이 아니다) |
| T4 **변경 후** | 최적화가 동작을 바꾸지 않았는가 | 같은 키의 화면 메시(`fullHash`)·충돌 메시·가시성 7개 개념 | **서명 144 일치를 요구하지 않는다**(서명이나 갱신 수는 의도적으로 달라질 수 있다). 메시·충돌·가시성 동등 + 불필요한 재생성 감소(수치 목표는 D2 결정 전 "측정 보고 + 합격 보류") |
기존 기준값(144)과 변경 후 합격 조건을 구분하며, 변경 후 144 유지를 강제하는 기준을 만들지 않는다.
**변경 후 서명 구조가 바뀌면**: T4가 `SignatureOf`의 구성(`near`·`passage` 비트)이나 청크별 서명 저장 방식을 바꾸면 위 144 비교와 §3.3.1 조건 2의 서명 증거가 같은 의미로 이어지지 않는다. 필요한 대체 증거는 의미 단위다 — ① 화면 메시 동등: 같은 `(faceId,key)`의 `fullHash`·`localToWorld`·재질·서브메시 해시(§5.7.2) ② 충돌 메시 동등(§3.4.1) ③ 가시성 7개 개념(§5.7.1 G8) ④ 단면 조건 2의 새 구현 대응물(§3.3.1 마지막 항목). 이 중 ④가 없으면 검사 B를 확보하지 못한 것이며 T4 진입은 별도 판단 없이 승인하지 않는다. 변경 전 어댑터 동치(144)와 변경 후 동등성은 계속 별개 계약이다.

#### 3.4.3 T1 진입 조건과 단계별 선행 순서 — 정본 (r2.3, P2-5)
**이 항이 T1 시작 전 필요한 기준선과 진입 조건의 유일한 정본이다.** §3.4 표, §3.4.1, §5.5 A2-20·27, 1·2부, `architecture.md`, 진행 시트는 여기를 **참조**하고 다른 수치·횟수를 쓰지 않는다. 이전 서술의 충돌은 아래처럼 해소했다.
| 충돌했던 서술 | 정본 |
|---|---|
| 같은 HEAD 두 번(§3.4 표) vs 3회(§3.4.1 ⑨, A2-27) | **3회**(B8) |
| 공개 멤버만 사용(§3.4 말미) vs 읽기 전용 리플렉션 허용 | **읽기 전용 리플렉션 허용**(§3.4.1 ③). 쓰기 리플렉션 금지, 상태를 바꾸는 호출은 공개 `ClearCollision`·`UpdateCollision`(T3 `Cutaway`)뿐 |
| 충돌 기준선만 추가(§3.4) vs 화면 변환·서브메시 구간도 새 수집기로 재수집(§5.7.2) | **둘 다** 추가: ⒜ 충돌 기준선 ⒝ 화면 청크의 `localToWorld`·`subMeshRangesHash` 기준선(T0 에 없는 두 필드). **T0 전체 재측정은 아니다**(나머지 필드는 T0 r2 를 기준선으로 유지) |
| `_collision` 개수 확인 전용 vs `full/low` 읽기 | **사전 전체와 항목 필드 읽기**(§3.4.1 ③) |
**T1 게임 코드 변경 전 진입 조건(모두 충족해야 T1 시작)**
1. 충돌 수집기와 화면 확장 수집기(위 ⒝)가 **변경 전 HEAD**에서 준비돼 있고 수집기 파일 해시가 기록됨.
2. **P0 합격**(§3.4.1 B1~B8, 3회 결정성 포함)이 A·B·C 각각에서 기록됨. 불합격 시 수집기를 고치고 P0 를 처음부터 다시 한다(게임 코드 변경 금지).
3. A·B·C 의 **충돌 기준선**과 **화면 `localToWorld`·`subMeshRangesHash` 기준선**이 격리 세션(§3.4.1 ⑪)에서 확보됨. 충돌 수집 세션은 1회용이며 같은 세션에서 다른 기준선을 이어서 측정하지 않는다(다른 기준선은 수집 전에 끝내거나 별도 세션).
4. A2 의 변환기·판정 도구가 T0 원본 15개를 `observation/1` 로 변환해 스키마·오라클 검사를 통과(§5.7.4, 실행 증거: `t0-validate.md`).
5. 위가 하나라도 없으면 **T1 을 시작하지 않는다.** 검증 전용 API 를 게임에 먼저 넣지 않는다.
**단계별 선행 순서(일관 표)**
| 단계 | 변경 전에 준비·통과해야 할 것(선행) | 변경 후 비교 |
|---|---|---|
| A2 | 순수·정적·픽스처 검사기, 변환기(T0 15개), 판정표 픽스처 | — |
| T1 전 | §3.4.3 진입 조건 1~5 | 같은 수집기로 충돌·화면 전후 비교(T1-b·T1-e) |
| T2 전 | 어댑터 v2 가 **변경 전 HEAD**에서 v1 과 같은 값(충돌 해시 포함), `_collisionMode` 읽기 제거는 구조적 해당 없음 | 호출 순서 교환·끼어들기 + 충돌 메시 비교 |
| T3 전 | 검사 B 실증(§3.3 게이트, `tickLiveness` 확정), v2 의미 키 동치, 동굴 소유권(면별 `faceId` 행) 수집기 | 검사 A·B 별도 보고 |
| T4 전 | 서명 대체 증거(§3.4.2), 어댑터 v2 의 144 서명 동치 | 화면·충돌·가시성 동등 |
| T5 전 | 카메라 정착 판정 대체 동치 | — |
| T6 | 전체 비교, 비교 불가는 사유 기록 | — |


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
| 시드·슬롯 | `run.json.seed/slot`, 표본 `seed/slot` | `run.json.seed/slot`, `raw/*-before.json.explorer.seed/slot` | (입력 참조 해시만) | **필수(고정 조건)** | 없으면 비교 불가. `slot`은 소형 큐브 번호 `StandingSlotId`(0~26)이며 **면 번호가 아니다** |
| **실제 면(faceNormal/faceIndex)** | **원본 필드 없음**. 입력 기록만: `review.md` 38행 `EnterSlot(6,(0,0,-1))` | **원본 필드 없음**. 입력 기록: `run.json.entryDirection=[0,0,-1]`, `scripts/00-restore.cs:8` | — | **필수(고정 조건)** | **복원값(derived)으로만 채운다**(§5.1.2). 복원 근거가 없으면 `미수집`, 비교 불가 |
| 화면상 위쪽(`viewUp`) | `run.json.faceUp`, `sample-*.json.faceUp` | `raw/*-before.json.explorer.faceUp` | — | 기록용(비교 안 함) | 면 식별자로 쓰지 않는다(§5.1.2) |
| 기준 위치 | `run.json.foot{u,v,feet}`, 표본 `u,v,feet` | `run.json.points{A,B,C}`, `before.json.explorer{u,v,feet}` | — | 필수 | 비교 불가 |
| 스냅샷 카메라 | `run.json.camera{pos,rot,ortho,fov,screen,viewHalfHeight}`, 표본 `camPos,camRot,camOrtho,camSize` | **`run.json`에는 없음**. `raw/*-before.json.camera{view[16],proj[16],ortho,orthoSize,pixelW,pixelH,screenW,screenH,pinned}` (**1920×1080**) | — | 필수 | r2는 `before.json` 경로로 읽는다. r1은 `view`·`proj`가 없어 행렬 비교 불가 |
| 캡처 렌더 | — | `raw/*-ring.json.entries[]{n,frame,view,proj,pixelW,pixelH,target}` 중 **1280×720** 항목(2개) | — | 픽셀 비교 시 필수 | 연결 불명이면 §5.1.1 |
| 최종 이미지 | PNG(`a-off.png` 등) | `captures/*.png`, `captures/overlay/*-overlay.{json,png}` (**1280×720**, 확인) | — | 픽셀 비교 시 | — |
| 단면 상태 | 표본 `mode`, `worldCutawayNull`, `explorerCutawayNull` | `before.json.explorer.worldCutawayNull/explorerCutawayNull` | (`natural` 레이블) | 필수(의도적 변경 조건) | 비교 불가 |
| 표본 | `sample-*.json.samples[]{id,u,v,h,screen[3],screenH1[3],canonical[3],sunk}` (**25개, 전부 좌표 있음**, `noFloor` 개념 없음) | `before.json.samples[]` **51개 ID**: 바닥 있음 `{id,kind,logic{u,v,h,column,sunk,surfaceH},canonical[3],display[3],displayH1[3],world,worldH1,viewport,inFrustum,meshDist…}`, **바닥 없음(noFloor) `{id,kind,noFloor:true,logic{u,v}}`**(좌표·`canonical`·`display`·`viewport` 없음). A·B0~B3: noFloor 0, C0~C3: noFloor 5(`cave-2_2,cave0_2,cave2_-2,cave2_0,cave2_2`), 오버레이 `projected[]`는 noFloor 제외 | `out/h5-visibility-scope.json.perState[]` | 필수 | **ID 존재·존재 상태·좌표 비교를 구분**(§5.3.2) |
| 청크 서명·메시 | `sample-*.json.signatures`(키→서명 객체), `chunkCount` | `before.json.chunks[144]{key,storedSig,recomputedSig,near,passage,nearByCutaway,goId,meshId,verts,tris,vhash,fullHash,materials,subMeshes,rendererEnabled,active,boundsCenter,boundsSize}` | `out/alignment-*.json`, `h7-r21-*.json` | 필수(T4) | 비교 불가. `localToWorld`·서브메시 구간·접선은 **원본에 없음**(§5.7.2) |
| 준비 상태 | `sample-*.json.chunkCount` | `before.json.ready{jobActive,jobKey,pendingList,signatureMinus1,streamRemaining,buildingCave,caveChanged,chunkCount}` | `sampleCheck.phasesWithAllExpected` | 필수 | 비교 불가 |
| 시간·프레임 | `sample-*.json.frame` | `before.json.{frame,timeScale,deltaTime,fixedTime}` | `lag.{work,dt}` | 필수(perf) | 비교 불가 |
| 가시성 | — | `overlay.projected[].inFrustum`, `before.json.hero.meshNearest`, `samples[].{meshDist,geomOccluders}`, `overlay.sampleColors` | `h5-visibility-scope.json.concepts[7]` | H5만 | §5.3 |
**수정 사실**: ① 표본 식별 키는 `sampleId`가 아니라 **`id`**(r1·r2·overlay 공통). ② 공간은 r1이 `screen`/`canonical`, r2가 `display`/`canonical`로 **이름이 다르다**(같은 의미: 화면 배치 vs 정규). 변환기가 `display ≡ screen`으로 대응시킨다. ③ 단위는 r1·r2 모두 월드 유닛으로 이미 환산된 값이며 논리 좌표 `u,v,h`는 칸 단위, 1칸=0.5 월드 유닛(r2.1). ④ **(r2.2) "모든 표본에 좌표가 있다"는 가정은 거짓이다**: r2 C 상태는 51개 ID 중 5개가 `noFloor`라 좌표 46개다(§5.3.2). ⑤ **(r2.2) `faceUp`은 실제 면이 아니다**: 28+6개 원본이 모두 `(0,1,1.19e-7)` 근방의 같은 값이다(§5.1.2). ⑥ **(r2.2) 숫자 직렬화가 r1·r2에서 다르다**: r1 `1.00000012`·r2 `1.0000001192092896`은 같은 float32다(§5.7.3).

### 5.1.1 해상도와 캡처 연결 계약 (P2-2의 7.2, r2.2 P3-1)
T0 r2 원본 재확인(`camera-resolution-check.txt`): `before.json.camera.pixelW/H`=1920×1080(스냅샷 시점), `ring.json` 항목 중 1280×720이 2개(프레임 5053·5075, 상태 A), 최종 PNG와 오버레이 PNG·JSON은 1280×720. 링 6항목의 `view`·`proj`는 스냅샷 `camera.view/proj`와 **모두 일치**(핀 고정)하므로 행렬은 같고 해상도만 다르다.

| 개념(observation/1) | 의미 | T0 원본 근거 | 비고 |
|---|---|---|---|
| `display.editorScreen` | 에디터·게임 화면 해상도 | `camera.screenW/H` (1920×1080) | 픽셀 환산에 쓰지 않는다 |
| `snapshotCamera` | 관찰 시점 카메라 | `before.json.camera` (1920×1080, view/proj) | 좌표 공간 계산용 행렬 |
| `capture.renderW/H`, `renderFrame`, `view`, `proj` | **실제 캡처가 그려진** 렌더 대상 | `ring.json.entries[]` 중 1280×720 항목 | 어느 항목이 PNG에 대응하는지는 **기록돼 있지 않다**(두 항목 5053·5075) → **ring↔PNG 연결 [미확인]** |
| `imageW/H` | 최종 PNG 크기 | PNG 헤더 1280×720 | 오버레이 JSON `width/height`와 일치 확인 |
| `pixelOrigin`, `yAxis`, `pixelConvention` | 픽셀 좌표 원점·Y 방향·좌표 규약 | **오버레이 생성식에서 확인(r2.2)**: `px=vx*W`, `py=(1−vy)*H`(`images.ps1:66`), `W,H`=PNG 크기 | **좌측 상단 원점, Y 아래로 증가, 가장자리 기준 연속 좌표**(왼쪽 위 모서리가 (0,0), 픽셀 `i`는 `[i,i+1)`). 주의: 같은 스크립트의 `sampleColors`는 `[int]$r.px`(PowerShell 반올림, images.ps1:88)로 픽셀을 골라 규약이 반 픽셀 어긋난다 → `sampleColors`는 ±1픽셀 정보용이며 픽셀 일치 판정 입력으로 쓰지 않는다. 원본 JSON에는 이 값이 **기록돼 있지 않다**: 변환기가 상수로 채우고 `source=images.ps1:66`을 적는다 |

**오버레이 좌표 재계산 결과** [재계산, `t0-sample-analysis.md`]: 9상태 오버레이 좌표 **439개 전부**(A 51, B0~B3 각 51, C0~C3 각 46)에서 `before.json.samples[].viewport`와 PNG 크기(1280×720)로 식을 다시 계산한 값이 JSON의 `px,py`(소수 한 자리 반올림)와 **일치 439/439**, 반올림 전 최대 오차 `dx=0.0498`·`dy=0.0499`(0.05 미만 = 한 자리 반올림 폭), `inFrustum` 재계산 불일치 0, `py`가 하단 원점식(`vy*H`)과 같은 표본 0. 스냅샷 해상도(1920×1080)와 PNG(1280×720)의 종횡비는 같다(16:9). 반올림은 PowerShell 5.1 `[Math]::Round(x,1)`(은행가 반올림)이라 JSON 값과 `round(x*10)/10` 재계산이 439개에서 일치했지만 **0.05 정확히 걸치는 값에서는 구현마다 다를 수 있으므로 비교 허용폭은 ±0.05로 둔다**.
**구분**: "오버레이 좌표 생성식 확인"과 "실제 렌더링 카메라와 PNG의 프레임 연결 확인"은 다른 사실이다. 앞의 것만 확인됐다. 오버레이 JSON이 가진 `image`·`snapshot` 경로는 **도구가 어떤 파일을 쌍으로 썼는가**의 기록일 뿐 PNG가 그 스냅샷 카메라로 그려졌다는 증거가 아니다.
규칙: ① **픽셀 좌표 환산은 `capture.renderW/H`**(없으면 `imageW/H`)로 한다. ② `ring` 항목과 캡처의 연결은 `renderFrame`(또는 동등한 연결 정보)이 기록된 경우만 인정한다. 항목이 여럿이고 연결 정보가 없으면 같은 해상도·같은 행렬이어도 **픽셀 비교는 비교 불가/미검증**으로 처리한다(행렬 동일은 연결의 증거가 아니라 조건). ③ 스냅샷 해상도와 캡처 해상도가 다르다는 사실만으로 정상 실행을 실패 처리하지 않는다. ④ 종횡비가 같고 행렬이 같을 때만 스냅샷 행렬로 캡처 픽셀을 환산하는 것이 허용되며, 그 사실을 기록한다(T0 r2는 둘 다 만족). ⑤ 원점·Y 방향·규약은 변환기가 위 확인값으로 채운 뒤에도 **ring 연결 없이는 실제 캡처 픽셀 비교를 통과시키지 않는다**.

### 5.1.2 면 식별·관찰 범위·복합 키 계약 (r2.3: P1-4, P2-3)
**개념 분리**(서로 대입하지 않는다)
| 개념 | 정의 | 공개 소스 | 값의 성격 |
|---|---|---|---|
| `face.normal` / `face.index` | 실제 큐브 면: 큐브 월드 축 정수 법선 `Int3`와 면 번호 0~5(`FaceSlots.FaceOfNormal`). **면 식별자 문자열은 법선 `"x,y,z"`**(예 `"0,0,-1"`) | `SlotExplorer.FaceNormal`(575), `StandingFace`(393), 면 컨텍스트 `FaceContext.Frame.Up` | 면마다 다름. **면 식별자** |
| `face.viewUp` | 그 면의 위쪽이 **화면 좌표**에서 향하는 방향 | `FaceUpVector = _view * ToVector(_faceFrame.Up)`(SlotExplorer.cs:240) | `_view = Inverse(LookRotation(Forward, Up))`(Faces.cs:163)이라 **어느 면이든 (0,1,0)**. 면 식별 능력 없음 |
| 면 컨텍스트 소유자 | 한 면의 `DetailSurface`·`DetailWorld`·`FaceWalker`를 묶은 `FaceContext`(면당 1) | `_faceContexts`(비공개), `SetActiveFace`가 `_world`·`_faceFrame`을 함께 교체(Faces.cs:153~155) | 청크·충돌 구획·동굴 지도의 소속 단위 |
| **소속 면(행별 `faceId`)** | 각 표본·청크·충돌 구획 행이 어느 `FaceContext`의 월드에서 왔는가 | 수집기가 월드 객체 ↔ 컨텍스트 매핑으로 **행마다** 기록 | 모든 행의 `faceId`(필수) |
| **관찰 범위 `scope`** (r2.3) | 이 수집이 **관찰하려고 계획한 면 집합** `observedFaces` 와 모드 `single`/`multi` | 수집 계획(수집기가 기록) | 기준선·변경 후 각각 기록 |
| **활성 면 `activeFace`** (r2.3) | 수집 시점에 탐험자가 서 있는 면(`FaceNormal`) | 공개 | 고정 조건. **최상위 하나**이며 행별 소유 면과 다른 개념 |
| 회전 이력 vs 현재 표시 회전 | 층 회전 이력(`RunLayout.ScrambleMoves`·`CubePlacement`)은 **어느 지형이 어느 면에 오는가**를 정하고, 표시 회전 `_view`는 활성 면을 화면 위로 돌린다 | `RunLayout.cs`, `UpdateViewRotation` | 둘 다 `faceUp`에서는 보이지 않는다 |
**원본 조사 결과** [재계산]: r2 스냅샷(before/after) 28개와 r1 `sample-*.json` 6개의 `faceUp`이 **모두 같은 한 값**이다. `viewUp`을 `face.normal`/`face.index`에 대입하는 변환은 **금지**이며 A2-24(CV2)가 잡는다.

**수집 계획 두 종류와 복합 키**
- **단일 면 계획**(`mode=single`): `observedFaces=[activeFace]`. T0 원본·T1~T2 의 기본. **다중 면 계획**(`multi`): 동굴 소유권(T3)·면 전환 검사에서 활성 면과 인접 면을 함께 수집. 어느 쪽이든 모든 행에 `faceId`가 있다.
- **비교 키는 `(faceId, id)`(표본), `(faceId, key)`(청크·충돌 구획)**. `id`·`key` 만으로는 비교하지 않는다. 같은 `id`가 서로 다른 면에 있는 것은 중복이 아니다.
- **행 소유 규칙**: 행의 `faceId`가 없으면 `notCollected`(수집기 결함, 변경 후=미검증 2), `faceId ∉ scope.observedFaces`면 **잘못된 소유 면**(미검증 2). 두 경우 그 행은 키 매칭에서 빠지고, 같은 `id`의 기대 키는 **소유 면 미확정(2)**이 된다(소실 1로 단정하지 않는다).

**소실 판정은 관찰 범위가 정한다**(같은 입력의 두 해석을 없앤다)
| 기준선의 (면 F, id) 가… | 변경 후 `scope.observedFaces` 가 F 를 | 변경 후 (F,id) 행 | 판정 |
|---|---|---|---|
| 있다 | **포함** | 있다 | 매칭(값 비교는 고정 조건이 맞을 때) |
| 있다 | **포함** | **없다**, 같은 id 의 소유 미확정 행도 없다 | **실패 1**(면 F 의 필수 행 소실) |
| 있다 | 포함 | 없다, 같은 id 의 소유 미확정 행이 있다 | 비교 불가 2(소유 면 미확정) |
| 있다 | **포함하지 않음** | — | **비교 불가 2**(관찰 범위 밖: 소실이 아니다) |
`activeFace` 불일치나 면 미수집은 **고정 조건(S3)**이며 값 비교(S6·S7)·존재 *상태* 판정만 2로 막는다. **ID 소실(S5.ids)은 고정 조건과 독립**이다. 따라서: ⒜ 단일 면 A → 단일 면 B(활성 면이 바뀜) = 범위 밖+고정 조건 불일치 → **2** ⒝ 다중 면 {A,B} 에서 면 A 행이 모두 사라지고 면 B 의 같은 키만 남음 = 범위 안 소실 → **1** ⒞ 다중 면에서 활성 면만 바뀌고 모든 행이 있음 → 2(고정 조건) ⒟ 다중 면에서 활성 면이 바뀌고 면 A 행 하나가 사라짐 → **1**(소실은 독립, 값 비교는 2) ⒠ 기준선 {A,B} → 변경 후 {B} → 면 A 는 범위 밖 → 2 ⒡ 활성 면 미수집 → 고정 조건 알 수 없음 2. 변환기가 `viewUp`을 `face.normal`로 복사하면 **변환기 불합격**(CV2, 실패 1). 모두 실제 T0 ID·복합 키 픽스처로 검증했다(`verdict-matrix.md` FA1~FA11, CV1~CV2).

**T0 원본에서 실제 면 복원 가능한가 — 가능하다(derived).** 독립된 두 근거가 일치한다.
1. **입력 기록과 배치 선택(P2-3 정정)**: T0 r2 복원 스크립트(`scripts/00-restore.cs`)는 `NewGame(1900592945)` → `ApplyNewSeed(false)` → `EnterSlot(6,(0,0,-1))`, `run.json.entryDirection=[0,0,-1]`. **`ApplyNewSeed(false)`의 `false`는 `background`**(WorldSelectView.cs:1001 `ApplyNewSeed(bool background=false)`)이며 "배경 스레드 대신 끝까지 기다림"이다. **초기 배치와 회전 이력을 정하지 않는다.** 배치는 `BuildTerrain()`→`SeedBuild.Begin(Seed, _startScrambled, …)`(WorldSelectView.cs:880)→`SeedBuild.Compute`의 `scrambledStart ? RunLayout.ForSeed : RunLayout.CompletedForSeed`(SeedBuild.cs:62)로 정해지고, `_startScrambled`는 **직렬화 필드**이며 `Assets/01.Scenes/IntegratedCombatScene.unity:289`에서 `_startScrambled: 0`이다(다른 직렬화 지점 없음). 그래서 T0 에서는 `CompletedForSeed`(`ScrambleMoves=[]`, `Start=CubePlacement.CreateInitial()`)이다. **다른 씬 값·다른 진입 경로(`_startScrambled=1`, 사용자 회전 후 진입)에서는 이 일반화가 성립하지 않는다**: 초기 배치·회전 이력은 항상 위 직렬화 값과 `RunLayout`에서 읽거나 실제 `CubePlacement`로 수집한다. 면 법선 `(0,0,-1)` = `FaceSlots` 면 번호 **4**.
2. **지형 지문(독립 재계산, r2.3 재실행)**: `RunLayout.CompletedForSeed(seed)`·`ForSeed(seed).Start` 두 배치 가정 × 6면을 `TerrainField`·`DetailSurface`로 재계산해 표본 열의 `surfaceH`·`sunk`와 비교했다(`scripts/face-find/`, dotnet만, Unity 불필요). **r2 열 142개: `CompletedForSeed` 면 4 만 높이 142/142·침하 142/142**(다른 11조합은 높이 0~62/142). **r1 열 25개(별도 원본, 표면 격자 표본만): 같은 면 4 가 25/25·25/25**(다른 11조합 0~15/25)(`out/face-find-r2.txt`, `out/face-find-r1.txt`). 배치 가정(`CompletedForSeed` vs 섞인 시작)과 면을 **함께** 식별하므로 1번의 해석 오류가 있어도 결과 자체는 영향받지 않는다.
→ 변환기는 T0 원본의 면을 `{normal:[0,0,-1], index:4, source:"derived", evidence:[…]}`, `scope={mode:"single", observedFaces:["0,0,-1"], activeFace:"0,0,-1"}`, `rotationHistory={status:"derived", value:[]}`로 채운다. **`collected`가 아님을 표시**한다. 새 수집기의 `collected` 값과 비교할 때 `normal`이 같아야 하며 다르면 비교 불가(2)이다.
**가능한 검증 / 불가능한 검증** (기존 T0 전체를 무효화하지 않는다)
| 검증 | T0 원본으로 | 이유 |
|---|---|---|
| 단일 면 안에서의 표본 좌표·서명·메시 해시 회귀(H2·H3·H5·H7, T1·T2) | **가능** | 9상태가 모두 같은 한 면이고 derived `face`가 입력 기록·직렬화 값·지형 지문 두 원본으로 뒷받침됨 |
| 다른 면으로 바뀐 실행을 T0와 비교 | 가능(범위 밖·고정 조건 불일치 → 2) | derived `(0,0,−1)`과 새 `collected` 값이 다르면 |
| 서로 다른 두 면이 같은 `viewUp`·같은 청크 키를 가질 때 구분 | **불가능**(T0 원본 단독) | `faceUp`만으로는 구분 안 됨. 새 수집기의 행별 `faceId` 필요 |
| 면별 동굴 소유권·충돌 구획 소속(T3) | **불가능**(T0 원본 단독) | T0 에는 면 컨텍스트별 행이 없음 → 새 수집기의 행별 `faceId` |
**신규 수집기의 면 식별 방법**: ① 활성 월드는 `(SlotExplorer._world, FaceNormal)` 쌍(같은 프레임에 일관) ② 비활성 면 월드는 `_faceContexts`의 `Frame.Up`을 읽기 전용 리플렉션으로 매핑 ③ 모든 표본·청크·충돌 구획 행에 `faceId`를 쓰고 `scope.observedFaces`·`activeFace`를 기록 ④ 비교 키는 `(faceId, id|key)`.

### 5.2 비교 조건 3분류
| 분류 | 항목 | 규칙 |
|---|---|---|
| **실행 식별** | HEAD, 브랜치, 실행 ID, 날짜, 수집기 버전, 데이터 형식 버전 | 기록·추적. **HEAD가 달라도 비교를 거절하지 않는다**(리팩토링 전후 비교의 정의) |
| **고정 비교 조건** | 시드, 생성 설정, 슬롯·면, 회전 이력, 기준 위치·높이, 카메라(행렬·해상도), 시간·애니메이션 조건, 청크 준비 상태 | 검사마다 필요한 항목과 동일성 기준(정확 일치/허용 오차/해시)을 명시. 불일치=**비교 불가** |
| **의도적 변경 조건** | 단면 OFF/ON, 비교 대상 구현 버전, 그 검증이 명시적으로 바꾸는 입력 | 검사별 허용 차이를 목록으로 명시. 목록 밖의 차이는 허용하지 않는다 |
검사별 고정 조건 예: H2(좌표) = 시드·슬롯·**면(`face.normal`)**·회전 이력·기준 위치 정확 일치, 카메라 불필요. H5(화면 판독) = 위 + 카메라 행렬·해상도 일치. H7(성능) = 위 + 준비 상태·`timeScale`, 비교 값은 분포(중앙값·P95)이며 합격 수치는 D2 결정 전까지 보류(§6). **면이 `derived`(T0)인 쪽과 `collected`(신규 수집기)인 쪽은 `normal`이 같을 때만 비교 가능**하다(§5.1.2). `faceUp`(=`viewUp`)은 면 식별에 쓰지 않는다.

### 5.3 A2 판정표와 판정 어휘 (r2.3 재작성)
판정 어휘와 종료 코드(**새 검사기**, 기존 `verify.ps1`과 같은 우선순위 1 > 3 > 2 > 0):
| 판정 | 뜻 | 종료 코드 |
|---|---|---|
| 통과 | 정상 발동·정상 비교·기대 일치 | 0 |
| 실패 | 회귀·위반·필수 호출 누락(정상 발동 후)·필수 표본(ID) 소실(관찰 범위 안)·존재 상태 변화(허용 밖)·변경 후 쪽 NaN/Infinity·중복 | 1 |
| 표본 없음 | 기준선이 정상 수집됐으나 표본이 처음부터 0이거나, 비교 적용 대상이 0이라 **비교 증거가 없음**(다른 사유 없이) | 3 |
| 비교 불가 | 고정 조건 불일치·미수집·변환 불가·강제 상태 유지 실패·연결 불명·관찰 범위 밖·**기준선 쪽 결함(그 키 한정)** | 2 |
| 미검증 | 수집기·환경 오류, 변경 후 쪽 스키마 위반(수집기 계약 위반)으로 검사를 실행하지 못함 | 2 |
| 미발동 | 필수 경로가 **발동할 입력 조건을 확보하지 못함** | 2 |
| 원인 미확정 | 관찰값끼리 모순이라 게임 결함인지 수집기 결함인지 귀속할 수 없음(§3.4.1 재귀속 절차 필요) | 2 |
| (미실행) | 선행 조건 실패로 **실행할 수 없는** 검사. 코드를 내지 않고 사유만 적는다 | 집계 제외 |
여러 판정이 겹치면 우선순위(1 > 3 > 2 > 0)로 합친다. **한 검사가 다른 검사의 결과를 숨기지 않는다**(아래 의존 표).

#### 5.3.1 검사 구성과 실행 가능 조건 (r2.3, 조기 종료 없음)
r2.2 의 "S1→S8 순서대로 막히면 종료"는 **독립 검사를 덮는 결함**이었다(외부 반례: ID 소실 1이 필드 누락 2에 덮임, 기준선 0 조기 종료 3이 변경 후 중복 1을 덮음). r2.3 은 검사를 **서로 독립인 단위**로 나누고 각 검사의 **실행 가능 조건**만 선행 조건으로 둔다. 실행할 수 없는 검사만 "미실행"이고, 실행 가능한 검사는 항상 실행한다.

| 검사 | 입력 | 실행 가능 조건 | 판정 |
|---|---|---|---|
| S1 수집 성공 | 각 쪽 `collection` | 항상 | 실패한 쪽 → 미검증(2) |
| S2.chg 변경 후 자체 유효성 | 변경 후 관찰 하나 | 변경 후 수집 성공. **기준선과 무관**(기준선 0·실패여도 실행) | 같은 (면,ID) 중복=**1**, 비유한 값=**1**, 그 밖(필드 누락·스키마·소유 면 없음/잘못됨·`noFloor`에 좌표)=미검증 **2**(그 행 한정) |
| S2.base 기준선 자체 유효성 | 기준선 관찰 하나 | 기준선 수집 성공 | 모든 결함=비교 불가 **2**, **결함이 있는 키 한정**(기준선 결함은 게임 회귀가 아님) |
| S3 고정 조건 | 두 관찰의 `fixed`·`scope.activeFace` | 양쪽 수집 성공 | 일치 / 불일치·한쪽 미수집=비교 불가 2 |
| S4 기대 집합 | **기준선만** | 기준선 수집 성공(변경 후 수집 실패와 **독립**) | 기대 집합=기준선 (면,ID) 전체(`noFloor`·`notCollected` 포함). 정상 수집 0개=표본 없음 **3** |
| S5.ids 소실 | 두 관찰 | 양쪽 수집 성공 ∧ S4 비어있지 않음. **고정 조건과 독립** | §5.1.2 표(관찰 범위 안의 키 소실=1, 범위 밖=2, 소유 면 미확정 행이 있는 ID=2) |
| S5.presence 존재 상태 | 매칭된 두 유효 행 | S5.ids 의 매칭 + 양쪽 행이 자체 유효 | §5.3.2 3×3 표 |
| S6 값 비교 대상 | 매칭된 두 `present` 유효 행 | **S3 일치**일 때만 | 대상 0: 선행 실패(1)가 있으면 **미실행**(가짜 3 금지), 비교 불가 사유(2)가 있으면 2, 그 외 **3**. 비교 불가 사유에는 `notCollected`·`mapAbsent` 쌍·`mapIncomplete`·`unknown`·소유 면 미확정·관찰 범위 밖과 **자체 유효성 결함(S2)으로 대상에서 빠진 행**이 포함된다 |
| S7 값 비교 | 대상 행의 필드 | S6 대상>0 | 허용 목록 밖 불일치=1, 필드 한쪽 `notCollected`·누락=그 필드만 2 |
| S8 집계 | 모든 코드 | — | 1 > 3 > 2 > 0. 보고서에는 모든 검사 결과를 적는다 |

**독립성 규칙**: ① 변경 후 자체 유효성(S2.chg)은 기준선 내용·수집 상태와 독립이다. ② ID 소실(S5.ids)은 고정 조건·필드 결함과 독립이다. ③ 기준선 결함은 그 키의 비교만 막는다(다른 키는 계속). ④ **실행할 수 없는 검사만** 미실행이다: S6·S7 은 S3 일치가 선행 조건, S5.presence 의 present↔noFloor 전환 판정(1)은 S3 일치가 선행(불일치면 지형 의존이라 2). ⑤ 선행 조건 실패를 "실패"나 "표본 없음"으로 바꿔 집계하지 않는다.
**추가 ID 정책**: 변경 후에만 있는 키(기준선에 없던 ID)는 **존재·값 판정 대상이 아니다(기록만)**. 그러나 변경 후 관찰의 일부이므로 **자체 유효성(중복·비유한 값·스키마)은 판정한다**(중복·NaN → 1, 필드 누락 → 2). 기준선이 0개여도 같다.
**기준선 결함의 범위**: 기준선 `collection` 실패·스키마 버전 불일치 = 전체 무효(2, 변경 후 자체 유효성 검사는 계속 실행). 기준선의 중복 (면,ID)·비유한 값·필드 누락·`noFloor`+좌표 = **해당 키만** 무효(2), 나머지 키는 정상 판정.

#### 5.3.2 표본 존재 상태와 좌표 적용 대상 (r2.3)
표본 행의 `presence ∈ {present, noFloor, notCollected}`. **존재 비교**(ID·`presence`)와 **좌표 비교**(`present`↔`present`만)를 분리한다. 좌표 필드의 상태는 행 상태와 별개다.
| 상태 | 의미 | 좌표 필드 | 비교 |
|---|---|---|---|
| `present` | 바닥이 있고 좌표를 수집함 | 필수(값 또는 **명시적 `notCollected` 마커**) | 좌표 비교 대상 |
| `noFloor` | 바닥이 없다. **사유는 `noFloorReason` 이 정한다**(§5.3.2.1): `column`=정상(굴 지도 존재·완성, 그 열에 바닥 없음), `mapAbsent`=굴 지도 없음, `mapIncomplete`·`unknown`=원인 미확정 | `logic.u,v` 만. 다른 좌표 필드가 있으면 스키마 위반 | 존재·지도 상태만 비교(§5.3.2.2) |
| `notCollected` | 이 행의 존재 상태를 수집하지 못함(수집기가 분류 불가) | 없음 | 어느 쪽이든 비교 불가(2) |
| (행 없음) | 기대 ID 소실 | — | 관찰 범위 안이면 실패(1) |
**좌표 필드 상태 3종은 서로 다른 사실이다**: ⒜ 값 있음 ⒝ **명시적 미수집 마커** `{"status":"notCollected"}`(수집기가 "이 값을 못 얻었다"고 적음 → 그 필드만 비교 불가 2) ⒞ **표시 없이 누락**(수집기 계약 위반 → 변경 후 쪽=미검증 2, 기준선 쪽=그 키 무효 2). ⒝와 ⒞를 같은 것으로 취급하지 않는다.

**presence 3×3 기대 판정**(고정 조건 일치 / 불일치). 값 비교는 `present→present`만 하며, 표는 **존재 판정**이다. **이 표는 `noFloor`의 사유가 `column` 또는 `mapAbsent`로 확정된 경우의 요약이며, `noFloor` 사유가 `mapIncomplete`·`unknown`이면 상대 상태와 무관하게 2 이다(§5.3.2.2 가 사유까지 펼친 정본).**
| 기준선 \ 변경 후 | present | noFloor(column·mapAbsent 확정) | notCollected |
|---|---|---|---|
| **present** | 통과(좌표 비교로 진행) / 2 | **실패 1** / 2 | **2** / 2 |
| **noFloor**(확정) | **실패 1**(사유가 같은 `column`↔`present`, 지도 생성이면 `mapAbsent`↔`present`) / 2 | 같은 사유 통과 / 사유가 다르면 1 / 2 | **2** / 2 |
| **notCollected** | **2** / 2 | **2** / 2 | **2** / 2 |
행이 **소실**되면 기준선 presence 와 무관하게 관찰 범위 안이면 **1**(`notCollected` 행이어도 ID 소실은 독립 사실). 고정 조건이 맞지 않으면 present↔noFloor 전환은 지형 의존이라 **2**(R6c). 변경 후 쪽 `notCollected`는 **게임 상태 변화가 아니라 수집기 한계**이므로 어느 방향이든 실패(1)가 아니다(r2.2 시뮬레이터는 present→notCollected, notCollected→present 를 1로 잘못 집계했다: `out/repro-r22-sim.md`).
**판정 단계 3개를 각각 낸다**: 존재 판정(행·ID·presence) / 좌표 판정(`present` 쌍의 필드) / 최종 종료 코드(둘과 §5.3.1 의 다른 검사의 우선순위 합). 값 비교 대상이 0이면 이유에 따라 3(전부 `noFloor` 등 정상 사유)·2(`notCollected`·사유 미확정 때문)·미실행(선행 실패) 중 하나다.

##### 5.3.2.1 `noFloor` 사유와 굴 지도 상태 (P2-2)
원본식 `int? fh = cave?.FloorAt(fu, fv)`(`10-snapshot.cs`)는 `fh == null`이면 모두 `noFloor`로 적는다. `fh == null`은 서로 다른 네 사실을 합친다: ① 굴 지도 `_cave` 자체가 null(굴 밖·미생성·덮개 해제) ② 지도가 있으나 **아직 전개 중**(`CaveMap.IsComplete=false`, `ready.buildingCave`: 닿지 않은 열은 `FloorAt`이 null) ③ 지도 범위 밖의 열(`TryIndex` 실패) ④ 지도가 완성됐고 범위 안인데 통로로 이어지지 않은 열(**정상 noFloor**). 소스: `CaveMap.cs:115`(`FloorAt`), `:75`(`IsComplete`), `SlotExplorer.cs:1039·1050·1053·1076`(지도 null·부분 대입).
| `noFloorReason` | 뜻 | 취급 |
|---|---|---|
| `column` | 지도 존재 ∧ 완성 ∧ 그 열에 바닥 없음(③④를 구분하지 못하면 `column`으로 묶되 지도 존재·완성이 증명된 경우만) | 정상 noFloor |
| `mapAbsent` | 지도 null | **지도 존재 상태**가 확정된 사유다. `column`/`present`↔`mapAbsent` 는 지도 소실·생성이라 고정 조건 일치 시 **1**(허용 목록 밖). **양쪽 `mapAbsent`는 지도 상태 판정은 통과(유지)이나 그 열의 바닥을 증명한 적이 없어 바닥 비교는 불가 → 2**(§5.3.2.2) |
| `mapIncomplete` | 전개 중 관찰 | **수집기 결함(안정화 전 관찰) → 2**. 상대 쪽이 `present`·`column`·`mapAbsent` 어느 것이든, 고정 조건과 무관하게 **2**(바닥 변화·지도 변화의 원인을 확인할 수 없다) |
| `unknown` | 지도 존재를 증명할 수 없음 | **2**(정상으로 가정하지 않는다). 상대 상태와 무관(`mapIncomplete` 와 같음) |
**기존 T0 원본에서의 파생(derived, 근거 기록)**: 스냅샷마다 `caveMap.state=present` ⇔ 그 스냅샷의 `cave-floor` 표본 중 바닥 있는 것이 ≥1(지도가 있어야만 값이 나온다는 구성적 증명), `complete=true` ⇔ `ready.buildingCave=false`. **실측**: T0 r2 9상태 전부 cave-floor 표본 9개 중 바닥 있음이 A·B0~B3=9, C0~C3=4(≥1) 이고 `buildingCave=false` 9/9 → C0~C3 의 `noFloor` 5개는 모두 `noFloorReason=column`(정상). 모든 cave-floor 표본이 `noFloor`인 스냅샷이 있다면 `unknown`(2)이다(T0 에는 없음). 신규 수집기는 `caveMap{state,complete}`를 **직접 기록**한다(원본에서 파생하지 않는다). `noFloor`의 정상 해석은 "표본 개수 5"가 아니라 이 증명에 근거한다.

##### 5.3.2.2 noFloor·지도 상태 최종 판정표 (r2.3 최종 정정, A1-F1)
**판정 우선순위의 충돌 해소**: §5.3.2 의 "바닥↔noFloor 전환=1" 과 §5.3.2.1 의 "mapIncomplete·unknown=2" 가 같은 입력에서 다른 값을 냈다. 아래 순서를 정본으로 하고 앞 단계가 판정을 확정하면 뒤 단계는 그 행에 적용하지 않는다(**행 단위**. 다른 행·다른 검사는 계속 실행된다).
| 순서 | 단계 | 조건 | 판정 |
|---|---|---|---|
| 1 | **L 행 소실** | 변경 후 관찰 범위 안에서 행이 없음 | **1**(ID 소실은 지도·좌표와 독립. §5.1.2) |
| 2 | **NC 미수집** | 어느 쪽이든 `presence=notCollected` | **2**(수집기 한계) |
| 3 | **I 미확정 사유** | 어느 쪽이든 `noFloor·mapIncomplete` 또는 `noFloor·unknown`(상대 상태 무관, 고정 조건 무관) | **2**(원인을 확인할 수 없어 실제 바닥 변화 판정보다 먼저 처리) |
| 4 | **M 지도 존재 상태** | 두 쪽 사유가 확정됨. 지도 상태: `present`·`noFloor·column`=**있음**, `noFloor·mapAbsent`=**없음** | 있음↔없음(소실·생성): 고정 조건 일치 시 **1**(단계별 허용 목록에 있으면 통과), 불일치 시 **2**. 없음↔없음: **지도 상태 판정은 통과(유지)** 이되 바닥 비교는 불가라 해당 키 **2**. 있음↔있음: 5로 |
| 5 | **F 바닥 존재** | 지도 있음↔있음 | `present`↔`present`=통과(좌표 비교로), `column`↔`column`=통과(정상 부재, 좌표 대상 아님), `present`↔`column`=고정 조건 일치 시 **1**(허용 목록 있으면 통과)·불일치 시 **2** |
| 6 | **좌표** | `present`↔`present` 쌍만, S3 일치일 때만 | §5.3.1 S6·S7 |
**원칙 대응**: ⑴ 미수집·원인 불명·전개 중은 실제 바닥 변화보다 먼저(순서 2·3) ⑵ mapIncomplete·unknown 이 끼면 그 비교는 2 ⑶ 지도 존재(M)와 열의 바닥 존재(F)를 분리 ⑷ 지도 존재가 확정된 상태의 소실·생성은 고정 조건·허용 목록으로 판정 ⑸ 양쪽 mapAbsent 는 지도 상태 통과·바닥 비교 불가를 **별도로** 적음(`column` 은 "완성된 지도에서 그 열에 바닥 없음"이라는 **확인된 부재**이고 `mapAbsent` 는 지도가 없어 열에 대해 아무것도 모르는 상태이므로 같은 취급을 하지 않는다) ⑹ `column` 은 지도 존재·완성 확인 후의 정상 부재 ⑺ ID 소실·중복·비유한 값 등 독립 실패는 그대로 보존(§5.3.1) ⑻ 집계는 1>3>2>0.
**최종 판정표 — 기준선(행) × 변경 후(열), 고정 조건 일치, 다른 표본은 정상 비교된 관찰 안에서의 종료 코드**
| 기준선 \ 변경 후 | present | noFloor·column | noFloor·mapAbsent | noFloor·mapIncomplete | noFloor·unknown | notCollected | 행 소실 |
|---|---|---|---|---|---|---|---|
| **present** | 0 (좌표 비교) | **1** 바닥 변화 | **1** 지도 소실 | **2** | **2** | **2** | **1** |
| **noFloor·column** | **1** 바닥 변화 | 0 (정상 부재 유지) | **1** 지도 소실 | **2** | **2** | **2** | **1** |
| **noFloor·mapAbsent** | **1** 지도 생성 | **1** 지도 생성 | **2** 지도 유지·바닥 비교 불가 | **2** | **2** | **2** | **1** |
| **noFloor·mapIncomplete** | **2** | **2** | **2** | **2** | **2** | **2** | **1** |
| **noFloor·unknown** | **2** | **2** | **2** | **2** | **2** | **2** | **1** |
| **notCollected** | **2** | **2** | **2** | **2** | **2** | **2** | **1** |
**고정 조건 불일치**: 행 소실만 **1**, 나머지는 전부 **2**(S3 자체가 2 이고 바닥·지도 변화는 지형 의존). **단일 행 관찰**(다른 정상 표본이 없음)에서는 `column`→`column` 만 **3**(비교 대상 0, 정상 사유), 나머지는 위 표와 같다. 한 행의 한 축에서 실패(1)가 나와도 다른 행·검사의 결과는 가려지지 않는다.
**축별 판정 분리 예**(고정 조건 일치): `present`→`noFloor·mapIncomplete` = 지도 상태 *미확정*, ID·존재 *행 있음*, 좌표 *비교 불가*, 미실행 *없음*, 최종 **2**. `mapAbsent`→`mapAbsent` = 지도 상태 *통과*, ID *통과*, 바닥 좌표 *비교 불가*, 최종 **2**. 모든 42 조합(기준선 6 × 변경 후 7)의 지도·ID·좌표 축은 `out/nofloor-final-after.json`의 `axes` 와 `final-verdict-table.md` 에 있다.
**기존 T0 정상 데이터**: C0~C3 의 noFloor 5개는 모두 `column`(§5.3.2.1 실측)이므로 `column`→`column` 은 0, present→present 는 좌표 비교. T0 변환 결과(스키마 15/15·오라클 41/41·자기 비교 9/9·쌍 비교 9/9)와 기존 기대 종료 코드는 그대로다.
**검증**: `out/nofloor-final-after.json`: 종료 코드 136행(6×7 × {일치·불일치·단일 행} 126 + 외부 반례 X 4 + 허용 목록 AL 6)·축 판정 42행 기대 일치 136/136·42/42. 같은 입력을 r2.3 엔진에 넣으면 계약 행 13행 불일치(허용 목록 5행 제외)(`out/nofloor-final-before-r2.3.json`).

#### 5.3.3 판정표(픽스처 기대값)
r2.3 은 모든 행을 **실제 T0 관찰을 변환한 행과 복합 키**로 실행했다(`out/cases-samples-chunks.json`, `verdict-matrix.md`). r2.2 의 R/N 행은 추상 문자열 모델이어서 N7(=N2 와 같은 입력), R6d(`fixed.face` 문자열 하나), N11(양쪽 `notCollected`만)이 이름과 달리 해당 사항을 검사하지 않았다(§8.1).
| # | 기준선 | 변경 후 | 기대 판정 |
|---|---|---|---|
| R1 | 51개 | 정상 수집 0개(수집 `ok`·완료) | 실패 1 |
| R2 | 51개 | 완전히 다른 ID 51개 | 실패 1 |
| R3 | 51개 | 필수 ID 1개 누락 | 실패 1 |
| R4 | 0개(정상 수집) | 0개(정상 수집) | 표본 없음 3 |
| R10 | 0개 | 51개 | 표본 없음 3(기준이 없다. 새 ID는 기록만) |
| R5 | 51개 | 수집기 예외·출력 없음 | 미검증 2 |
| R5b | 수집 실패 | 51개 | 미검증 2 |
| R6 | 동일 ID | 고정 조건 불일치 | 비교 불가 2 |
| R6b | 동일 ID, ID 1개 소실 + 고정 조건 불일치 | | **실패 1** |
| R6c | 고정 조건 불일치 + 바닥→noFloor | | 비교 불가 2 |
| R7·R7b | 변경 후 중복 / 기준선 중복(그 키만) | | 실패 1 / 비교 불가 2 |
| R8·R8b | 변경 후 NaN / 기준선 Infinity | | 실패 1 / 비교 불가 2 |
| R9a·R9b | 허용 목록 안 변경 / 밖 변경 | | 통과 0 / 실패 1 |
| **I1** | ID 1개 소실 + 남은 행 좌표 필드 누락(외부 반례) | | **실패 1**(r2.2: 2) |
| **I2** | 기준선 0개 → 변경 후 같은 ID 2개(외부 반례) | | **실패 1**(r2.2: 3) |
| I3 | 기준선 0개 + 변경 후 수집 실패 | | 표본 없음 3(S4 는 기준선만 필요. 보고서에 S1.chg 미검증도 적는다) |
| I4 | 기준선 수집 실패 + 변경 후 중복 | | 실패 1(변경 후 자체 유효성은 독립) |
| I7 | 소실+NaN+notCollected+필드 누락+값 변경 동시 | | 실패 1, 보고서에 각각 |
| **P** 19행(3×3 + 소실) | presence 3×3 × 고정 조건 일치/불일치 | | §5.3.2 표 |
| **NF** 126행(r2.3 최종) | noFloor 사유 6 × 7 상태 × {고정 조건 일치·불일치·단일 행} | | §5.3.2.2 최종 판정표 |
| **X** 4행·**AL** 6행(r2.3 최종) | 외부 반례, 허용 목록 | | §5.3.2.2 |
| **F2** 20행(r2.3 최종) | 충돌 빌드 증가 0 귀속(P0·P1) | | §3.4.1 최종 판정표 |
| **F** 10행 | 좌표 필드 값/마커/누락 3×3 + 값 다름 | | 값=값만 0, 마커·누락 포함 2, 값 다름 1 |
| **FA** 11행 | 면 계획·복합 키 | | §5.1.2 |
| **V** 7행 | 가시성 스키마 | | §5.7.1 G5·G8 |
| **M** 12행 | 화면 메시 해시 | | §5.5 A2-25 |
| **OV** 5행 | 실제 `overlay.projected[]` | | §5.1.1 |
기타 상황(r2.1 표 보존·정리)
| 상황 | 기대 판정 |
|---|---|
| 동일 조건·동일 필수 표본·정상 좌표 | 통과(0) |
| 동일 조건에서 좌표 변조 | 실패(1) |
| **수집 성공 후** 필수 표본이 일부 또는 **전부** 사라짐(관찰 범위 안) | 실패(1)(표본 없음 3으로 낮추지 않는다) |
| 필수 경로가 **발동할 입력 조건을 확보하지 못함** | 미발동(2) |
| **정상 발동 조건을 충족했는데** 필수 호출·소비가 없음 | 실패(1) |
| 화면 경로가 물리 API를, 물리 경로가 화면 API를 잘못 호출 | 실패(1) |
| 정상 실행 + 예상 경로 호출 확인 | 통과(0) |
| HEAD만 다르고 고정 조건 동일 | 비교 가능 |
| 강제 단면이 N프레임 안에 풀림(`reverted`) | 비교 불가(2), **다른 검사의 통과로 덮지 않음**(§3.3) |
H5는 한 이름 "보임"으로 합치지 않고 7개 개념을 **별도 필드·별도 판정**으로 둔다(§5.7.1 G8). 신규 검사기 판정은 `verify.ps1`의 판정과 **별도**이며 §5.4가 우선한다.

### 5.4 기존 필수 테스트 FAIL 계약(보존) [확인]
출처: `tools/lib/Judge-TestResult.ps1`, `docs/harness/verification.md`, `tools/fixtures/results/expectations.csv`(픽스처 `required-missing`=FAIL/1, `required-skipped`=FAIL/1, `zero-tests`=NO_TESTS/3, `partial-pass`=INCOMPLETE/2). **판정 순서는 아래 위에서 아래다**(`Get-TestVerdict`의 실제 실행 순서, 같은 줄 번호). 각 단계가 참이면 그 판정으로 **바로 끝난다**.

| 순서 | 조건(Judge-TestResult.ps1 행) | 판정 |
|---|---|---|
| 1 | 시간 초과(`$TimedOut`) | FAIL(1) |
| 2 | 결과 XML 경로 없음·파일 없음 | FAIL(1) |
| 3 | XML 파싱 실패 | FAIL(1) |
| 4 | 루트가 `test-run`이 아님 | FAIL(1) |
| 5 | `total/passed/failed/inconclusive/skipped` 속성이 숫자가 아님 | FAIL(1) |
| 6 | 합계 불일치 또는 `test-case` 요소 수 ≠ `total` | FAIL(1) |
| 7 | **`total = 0`(34행)** | **NO_TESTS(3)** — 필수 목록이 비어 있지 않아도, **Unity 종료 코드가 0이 아니어도** 여기서 끝난다 |
| 8 | `failed > 0`(35행) | FAIL(1) |
| 9 | Unity 종료 코드 ≠ 0(36행) | FAIL(1) |
| 10 | 필수 케이스가 XML에 없거나 `Passed`가 아님(Skipped·Inconclusive 포함, 42행) | FAIL(1) |
| 11 | `skipped`·`inconclusive`가 있거나 `passed ≠ total` | INCOMPLETE(2) |
| 12 | 위 모두 아님 | PASS(0) |
실행 확인(`judge-order-probe.txt`, 기존 도구를 그대로 호출): `total=0`+필수 목록 있음 → **NO_TESTS(3)**, `total=0`+필수+Unity 종료 코드 1 → **NO_TESTS(3)**, `total>0`+필수 누락 → **FAIL(1)**, `total>0`+필수 Skipped → **FAIL(1)**, `failed>0`+필수 누락 → FAIL(1)(사유는 실패 수), 시간 초과+`total=0` → FAIL(1). 집계(`Get-VerifyExitCode`): FAIL(1) > NO_TESTS(3) > NOT_CONNECTED·NOT_RUN·INCOMPLETE(2) > 0.
**따라서 구분은 다음과 같다**: ⒜ `total>0`, 필수 케이스 누락 → FAIL(1) ⒝ `total>0`, 필수 케이스 미통과 → FAIL(1) ⒞ `total=0`, 필수 목록 존재 → NO_TESTS(3). "필수 케이스 누락은 항상 FAIL"이라고 쓰지 않는다 — **테스트가 하나도 실행되지 않은 상태는 3**이다(r2.1 본 표의 행 순서가 이 구분을 숨겼다).
대화형 `NOT_RUN`·`NOT_CONNECTED`는 2이고 배치(`-Batch`)에서는 종료 코드에 반영하지 않는 규칙을 그대로 둔다.

| 신규 아키텍처 검사기(A2, 새 `tools/check-*.ps1`) | 판정 |
|---|---|
| 규칙 위반(허용 외 참조·순환·Runtime의 Unity 사용) | 실패(1) |
| 규칙 해석 불가(없는 GUID 등)·조건 불일치 | 비교 불가/판정 불가(2) |
| 검사 대상 0개 | 3 |
| 검사기 자체 오류 | 미검증(2) |
**규칙**: 새 검사기의 2(판정 불가)는 `verify.ps1`의 FAIL을 약화하거나 덮지 않는다. 두 도구는 **별도 종료 코드**를 내고, 통합 보고는 둘 중 큰 우선순위를 그대로 보여 준다(1 > 3 > 2 > 0). EditMode·PlayMode 분리(`-PlayMode`는 플랫폼만 바꿈, verify.ps1:245) 때 필수 케이스가 한쪽에서 누락되는 경우(`total>0`)는 A2 실패 픽스처에 포함한다(기대 FAIL/1). **`total=0`인 러너는 3이다**(기존 동작 보존, 새 검사기가 이를 1로 바꾸지 않는다). **r1의 A2-11 "EditMode 이름 누락=판정 불가"는 삭제하고 위 표로 대체한다.** 필수 테스트 수는 **조사 당시 참고 수치 546건**이다(`verify.ps1:152`와 같은 방식 — UTF-8로 읽고 줄 `Trim` 후 빈 줄·`#` 시작 줄 제외 — 으로 센 값. 전체 548줄, 유효 546, 중복 제거 546; 첫 줄이 BOM이 붙은 주석이라 BOM을 못 벗기는 단순 `grep`·`wc`는 547로 센다). **신규 검사기에 숫자를 하드코딩하지 않고** 파일의 실제 유효 목록을 읽는다. 이번 A1에서도 검증 도구는 수정하지 않았다.

### 5.5 A2 검사 목록(최소 구현 입력)
| 검사 ID | 목적 | 실제 입력 | 기대 출력 | 실패 조건 | 비교 불가 조건 | 자동화 범위 | 적용 단계 |
|---|---|---|---|---|---|---|---|
| A2-1 | 어셈블리 허용 참조 | `*.asmdef` 11개(이름 참조만, GUID 참조 0건 확인) + 1부 §2.1 표 | 허용 목록과 일치 | 허용 외 참조 | 해석 불가 GUID | 전자동 | 전 단계 |
| A2-2 | 역참조·순환 | 같은 그래프 | 사이클 0 | 사이클·상위→하위 역참조 | — | 전자동 | 전 단계 |
| A2-3 | Runtime 엔진 독립 | `CUBE.Runtime.asmdef`(`noEngineReferences`) + `Game/Runtime/**/*.cs` | `using UnityEngine*` 0건 | 사용·설정 해제 | — | 전자동 | T1·T3 |
| A2-4 | 공유 모드 재도입 | `DetailWorld*.cs` 필드 선언·쓰기 | 충돌/화면 용도에 따라 결과가 바뀌는 **인스턴스 필드를 읽는 하위 메서드가 없음** | `_collisionMode` 필드 존재(T2 이후), 같은 의미의 새 불리언 필드 | — | **리뷰 후보**(정적 휴리스틱, 오탐 가능) + 동적 T2-5(끼어들기) | T2 이후 |
| A2-5 | 두 실행 조건 일치 | observation/1 G2 고정 조건(`face.normal`·`rotationHistory` 포함) | 일치 | — | 불일치·한쪽 `미수집`(§5.3.1 S3) | 전자동 | T1~T6 |
| **A2-6** | 표본 짝짓기·존재 비교 | `samples[].(faceId,id)`·`presence`(§5.3.2) | 기대 집합(기준선 ID 전체, `noFloor` 포함)의 모든 ID가 변경 후에 존재·유일, `presence` 동일 | ID 누락·중복·NaN/Infinity·`presence` 변화(허용 밖) | **ID 소실·중복은 고정 조건 불일치로 덮지 않는다**(R6b). 좌표 비교 대상 0개=**표본 없음(3)**이되 선행 실패(1)가 있으면 S6 은 **미실행**(가짜 3 금지, r2.3 §5.3.1). 관찰 범위 밖 키는 소실이 아니라 2(§5.1.2) | 전자동 | T1~T6 |
| A2-7 | 가시성 7개념 분리 | §5.7.1 G8 | 개념별 판정 | 개념 혼합 보고 | 개념 일부 미수집 | 반자동 | T3 |
| **A2-8** | 실경로 호출 확인 | 호출 관찰 + 화면 `fullHash`·충돌 `meshLocalHash` | 정상 발동 조건에서 실경로가 새 API 호출 | **정상 발동 조건 충족 후** 필수 호출 없음(§5.3 실패), 충돌 분기가 화면 API 호출(§1.3 T1-e) | 발동 입력 조건 미확보=**미발동(2)**(충돌 `UpdateCollision` 호출·반환 미확인(C5), 단면 `E=0`, 소유 월드 불일치 등. **`CollisionBuilds` 증가 0 단독으로는 미발동이 아니다**: §3.4.1 최종 판정표). 기준선 자체 결함(중복·NaN)=비교 불가(2) | 부분(픽스처 복사본) | T1·T2 |
| A2-9 | 단위·허용 오차 | 1칸=0.5 월드 유닛, 순수 계산은 동일값 | 근거 있는 오차만 | 실패를 없애려 오차를 자동 확대 | 근거 없는 오차=판정 보류 | 전자동 | T1~T6 |
| A2-10 | T0 기준선 참조 | r2 `raw/` + r2.1 `raw-ref/r2-source-hashes.txt` 18개 | 해시 일치 | — | 해시 불일치·파일 부재 | 전자동 | T1~T6 |
| **A2-11** | 필수 테스트 판정 보존(기존 러너) | `required-tests.txt` 유효 목록(참고: 조사 당시 546건, **하드코딩 금지**) + `-PlayMode` 분리 | §5.4 순서 그대로: `total>0`이고 필수 누락·미통과=**FAIL(1)**, **`total=0`=NO_TESTS(3)**(필수 목록·Unity 종료 코드와 무관) | `total>0`인 러너에서 필수 이름 누락·Skipped | — | 픽스처(`required-missing`·`required-skipped`·`zero-tests`) | A2 |
| A2-12 | 종료 코드·인코딩 | 새 검사기 | 0/1/2/3 규칙(§5.3), UTF-8 BOM, PS 5.1 | 규칙 불일치 | — | 전자동 | A2 |
| A2-13 | 수집기 어댑터 동치 | 같은 HEAD에서 v1·v2 observation/1 | 값 일치 | 불일치 | 수집기 오류=미검증 | 반자동(Unity 필요) | T2~T5 선행 |
| **A2-14** | 강제 단면 3조건(`cutawayCheck`, r2.3: 의존 순서 O1~R 와 C2a/C2b 분리, §3.3.1) | §3.3.1·§5.7.1 G4: `held{frames,reverted}`, `consumed{expectedStale,caveChangedAtSet,staleSeen,settled,sigConsistent,nearMatchesRequested}`, `preserved{maxDiff}` | 조건 1·2·3 모두 성립 | 조건 1 성립 후 **조건 2 누락(E≥1인데 소비 안 됨)** 또는 조건 3 표본 차>0 | `reverted=true`(비교 불가), `E=0`(미발동), 조건 1 실패 시 2·3은 **미실행**. 소비 누락(1)과 시간 초과(2)는 `tickLiveness`·추적으로 가른다(§3.3.1). 검사 A 통과로 덮지 않음(§3.3) | 반자동 | T3 |
| A2-15 | 소유 면 결과 적용 | 동굴 빌드 소유 면 id vs 적용 대상 월드 | 일치 | 불일치 | — | EditMode(순수 클래스) | T3 |
| A2-16 | 정상·실패·비교 불가·미검증 픽스처 | 위 검사마다 4종 | 기대 판정 | — | — | 전자동 | A2 |
| **A2-17** | 좌표 변환 호환 | r1 `screen`·`screenH1`, r2 `display`·`displayH1`·`world`·`viewport`·`canonical` → §5.7.1 G5 | 같은 이름이 같은 **공간**으로 변환(`display`=`ToPosition`, `unityWorld`=`root.TransformPoint(display)`) | 이름만 같고 의미 다른 변환, 공간 혼용 | 미지의 공간 이름 | 전자동 | A2 |
| A2-18 | 기존 판정 보존 | `verify.ps1 -SelfTest judge` 21건 | 변경 없음 | 하나라도 기대와 다름 | — | 전자동 | A2 |
| A2-19 | 상태 의미 키 | §3.1.1 | 기존 원본→observation/1 변환에서 `미수집`을 다른 키로 채우지 않음 | 키 간 값 대입 | 원본에 없음=`미수집` | 전자동 | A2 |
| **A2-20** | 충돌 메시 형식·수집기 P0/P1·C/G 귀속 | §3.4.1 12항목(P0 B1~B8, P1 C1~C7·G0~G3) | 정상 / 해시 변조 / 키 누락 / 해시 비결정 / **지연 파괴 중복** / 예산·키 집합 불일치 / `localToWorld`만 변경 픽스처 | 변조·누락(정상 수집 후), `localToWorld` 변경(T1·T2) | C 정상일 때 G 불일치=게임 회귀(1), C 비정상·G1 불일치=2(원인 미확정, 재귀속 R-ATTR). 반환 미확인(C5)=미발동 2, **정상 반환·빌드 0·구획 0=1**(§3.4.1 최종 판정표, 픽스처 F2 20행) | 전자동(픽스처 CB 14·CC 24) | A2 |
| **A2-21** | 해상도·캡처 연결·오버레이 원점 | §5.1.1 | `capture.renderW/H` 기준 환산, 오버레이 `px=vx·W`, `py=(1−vy)·H`(439/439 재계산 일치), 연결 불명 시 픽셀 비교 비교 불가 | 해상도 혼용 환산, 하단 원점으로 해석 | ring↔PNG 연결 정보 없음 | 전자동 | A2 |
| A2-22 | 검사 A/B 분리 보고 | §3.3 | 검사 A·B가 별도 판정으로 출력 | B 미확보인데 A만으로 통과 보고 | B=비교 불가/미검증 | 전자동 | T3 |
| **A2-23** | `noFloor` 존재 상태 | §5.3.2.2 최종 판정표, C0~C3 정상 픽스처(46+5) | 표의 기대 판정 | `noFloor` 행에 좌표가 있음(스키마 위반=미검증), 바닥↔`noFloor` 전환(실패) | 전체 `noFloor`=표본 없음(3) | 전자동 | A2 |
| **A2-24** | 면 식별 | §5.1.2 | `viewUp`을 `face.normal`로 복사하는 변환 거부, 같은 `viewUp`·같은 `key`의 다른 면 구분 | 면 A 행 소실, 변환기 `viewUp→normal` 대입 | 한쪽 `face` 미수집, 면 불일치 | 전자동 | A2 |
| **A2-25** | 화면 메시 해시 반례 6종 | §5.7.2 | 6종 합성 픽스처의 기대 판정 | `fullHash` 일치·`localToWorld` 변경 등 아래 표 | 입력 필드 미수집 | 전자동(합성) | A2 |
| **A2-26** | 단면 상태 맞춤 | §3.3.1(K0~K16 합성, `tickLiveness` 입력) | 정상 / `E≥1`인데 소비 누락(Tick 입증 시 1, 미입증 시 2) / 재빌드 진행 중 시간 초과 2 / 정체 1 / `E=0` / 요청 상태가 풀림 / 환경 비정상 2 / 복원 실패 2 / 조건 1 실패 시 2·3 미실행 | 같은 위치 비교에서 조건 2 누락 | `reverted`, `E=0` | 전자동(픽스처) | A2 |
| **A2-27** | 수집기 자체 결정성(충돌·화면) | §3.4.1 B8, §3.4.3, §5.7.1 G6·G7 | 같은 HEAD·**격리 세션**에서 3회 수집 해시·`localToWorld` 동일, 지연 파괴 객체 제외 | 3회 불일치(수집기 무효 → T1 시작 금지) | — | 반자동(Unity) | T1 전 |
| **A2-28** | 판정 독립성·선행 조건 | §5.3.1 S1~S8(독립 검사 + 실행 가능 조건), 판정표 R·N·P·F·I·FA 행(실제 T0 ID·복합 키) | 모든 행의 기대 판정, 우선순위 1>3>2>0, **조기 종료 없음**(소실 1이 필드 누락 2에, 기준선 0 의 3 이 변경 후 중복 1에 덮이지 않음) | 독립 사실이 다른 검사에 덮임 | — | 전자동(픽스처) | A2 |
| **A2-29** | 직렬화·정밀도·해시 고정 입력 | §5.7.2·§5.7.3, `fixtures/hash-fixtures.json` 49건 | float32 정규화 후 비교, −0 은 값 비교 같음·해시 비트는 구분, 범위 밖=스키마 위반, `1`·`1.0`·`1E0` 동치, 해시 기대값(JS·C# 49/49) | 원문 문자열·double 직접 비교로 오탐 | 파싱 실패=미검증(2) | 전자동 | A2 |
| **A2-30** | 가시성 스키마 | §5.7.1 G5·G8, V1~V7 | viewport 는 유한 실수면 통과(z≤0 허용), `inFrustum` 재계산 일치, 센티널 −1 은 `notMeasured`로만 | 센티널 −1 이 값으로 유입, 비유한 값 | 미측정 마커 | 전자동 | A2 |
| **A2-31** | presence 3×3·noFloor 사유·지도 상태 | §5.3.2.2(판정 순서 L→NC→I→M→F→좌표, 최종 판정표), P 19행·F 10행·NF 126행·X 4행·AL 6행 | 표의 기대 판정(지도·ID·좌표 축 분리 출력), `noFloorReason` 4종 구분, 양쪽 `mapAbsent`=지도 통과·바닥 비교 불가 2 | `present`·`column`↔`noFloor`(column·mapAbsent) 전환 | `notCollected`·`mapIncomplete`·`unknown`(상대 무관) | 전자동 | A2 |
| **A2-32** | 면 범위·복합 키 | §5.1.2, FA 11행·CV 2행 | 소실은 관찰 범위가 정함, 범위 밖=2, 활성 면 불일치는 값 비교만 2 | 범위 안 소실 1 | 범위 밖·소유 면 미확정 | 전자동 | A2 |
| **A2-33** | 변환기 T0 15개 검증 | §5.7.4, `t0-validate.md` | 스키마 15/15, 오라클 41/41, 자기 비교 9/9, 쌍 비교 9/9 | 스키마 위반, 오라클 불일치 | 원본 파일 부재 | 전자동 | A2 |

A2-1~A2-12는 r1 목록을 유지·보완한 것(A2-8·A2-11은 r2.1 정정, **A2-6·A2-8·A2-11·A2-14·A2-17·A2-20·A2-21은 r2.2에서 다시 고침**), A2-13~A2-18은 r2 추가, A2-19~A2-22는 r2.1 추가, **A2-23~A2-29는 r2.2 추가**, **A2-30~A2-33은 r2.3 추가**(A2-6·14·20·25·26·27·28·29는 r2.3에서 다시 고침, **A2-8·20·23·31은 r2.3 최종 정정에서 다시 고침**)다. 어떤 항목도 약화하지 않았다.

**A2-25 화면 메시 해시 반례(합성 픽스처, r2.3: M0~M11 12행)** — 아래 표는 핵심 6종, M7~M11(`vhash` 정합 모순, T0 호환 필드 집합, 필드 한쪽 미수집 공존)은 `verdict-matrix.md` M 행: 실데이터(§5.7.2)에는 `vhash`·`fullHash`가 갈라지는 사례가 없어 입력을 만들어 시험한다.
| # | 기준선과 변경 후의 차이 | `vhash` | `fullHash` | 다른 필드 | 기대 판정 |
|---|---|---|---|---|---|
| M1 | 정점 하나의 위치가 바뀜(월드 위치 합도 달라짐) | 다름 | 다름 | — | 실패(1) |
| M2 | 월드 위치 합은 같고 정점 순서·위치가 달라 `vhash`만 같음 | 같음 | 다름 | — | 실패(1)(`vhash` 대체 금지) |
| M3 | 로컬 메시 같음, `localToWorld`만 변경(청크 객체가 이동) | 다름 | **같음** | `localToWorld` 다름 | 실패(1)(`fullHash`가 변환을 안 봄) |
| M4 | 메시·변환 같음, **서브메시 구간·순서**만 변경 | 같음 | 같음 | `subMeshRangesHash` 다름 | 실패(1) |
| M5 | 메시·변환 같음, 재질 순서·이름 변경 | 같음 | 같음 | `materials` 다름 | 실패(1) |
| M6 | 같은 키·같은 해시지만 **다른 면**(같은 `viewUp`) | 같음 | 같음 | `faceId` 다름 | 비교 불가(2) |
(M3·M4는 T0 원본이 `localToWorld`·`subMeshRangesHash`를 수집하지 않아 **새 수집기에서만** 판정 가능하다. T0 원본끼리 비교할 때는 두 필드가 `미수집`이라 해당 항목은 비교 불가로 보고하고 통과로 세지 않는다.)

### 5.6 A2 진입 질의응답 색인과 범위 구분
| 질문 | 답이 있는 곳 |
|---|---|
| 어떤 상태를 어떤 의미로 관찰하는가 | §3.1.1(의미 키·계산식·원본 필드) |
| 같은 의미를 제공할 수 없는 필드 | `미수집`(§3.1.1, A2-19), 다른 키로 대입 금지 |
| 관찰 형식의 필드별 의미·타입·출처·미수집 처리 | §5.7.1(필드표), §5.7.3(직렬화), `observation-contract-check.md` |
| 같은 면인지 어떻게 아는가 | §5.1.2, A2-24 |
| 표본이 없을 때·바닥이 없을 때 판정 | §5.3.1~5.3.3, A2-6·23·28 |
| 해시가 무엇을 포함하고 무엇을 포함하지 않는가 | §5.7.2, A2-25 |
| T1 변경 전 물리 기준선 | §3.4, §3.4.1(수집기 접근 경로·결정성 12항목, T1 시작 조건), A2-20·27 |
| T2 이후 회귀 확인 | §2.5, §3.4(어댑터 v2 동치→변경→충돌·화면 해시, 호출 순서 교환·끼어들기) |
| T3 단면: 요청 유지 · 소비 · 보존 | §3.3.1, A2-14·26 |
| T3 단면 강제 전환 불가 시 판정 | §3.3(검사 B 비교 불가/미검증, 자동 승인 금지, 별도 판단) |
| T4 전 수집기 동치 vs 후 동등성, 서명 구조가 바뀔 때 | §3.4.2, §3.3.1 마지막 항목 |
| 화면 비교의 기준 해상도·행렬·픽셀 원점 | §5.1.1, A2-21 |
| 수집 실패 vs 게임 회귀 종료 코드 | §5.3(미검증·미발동 2, 실패 1, 표본 없음 3) |
| 기존 필수 테스트 FAIL 계약과 `total=0` | §5.4(판정 순서 12단계, 실행 확인), A2-11 |
| T0 원본을 고치지 않고 변환 | §3.2 변환기, §5.1 대응표, §5.7, A2-17·19 |

**A2에서 구현하는 최소 검사**: A2-1~A2-12, A2-16~A2-19, A2-21의 순수·정적·픽스처 부분, A2-23~A2-26·28~**33**(합성·원본 픽스처, **A2-30 가시성 스키마·A2-31 presence/noFloor 사유·A2-32 면 관찰 범위·복합 키·A2-33 T0 변환기 검증은 r2.3 최종 정정에서 목록에 반영**), 판정·종료 코드, 변환기·비교 도구 골격, 충돌 메시 형식 픽스처(A2-20). **단계별 검사(해당 단계 직전에 준비)**: 충돌 실수집기와 결정성(A2-27, T1 전; A2 에서는 합성 픽스처 부분만), 어댑터 v2 동치(A2-13, T2~T5 전), 강제 단면 검사 B 실증(A2-14·22, T3), T4 서명 대체 증거. A2는 미래 단계의 실제 Unity 수집기를 완성하지 않는다. **수집기 구현은 이번 라운드에도, A2에서도 하지 않는다**: 설계 가능(소스로 접근 경로 확인)과 실증(실제 Unity에서 3회 결정성)을 구분한다.

#### 5.6.1 A2 최소 구현 목록과 검사별 최초 단계의 일치, A2 이후 이관 항목 (r2.3 최종 정정, A1-F3)
**A2 에서 구현하는 최소 검사의 전체 목록**(§5.5 "적용 단계" 열과 일치): **A2 단독**(순수·정적·픽스처) A2-1~A2-12, A2-16~A2-19, A2-21(순수 부분), A2-23~A2-26, A2-28~A2-33 / **T1 전 실증이 필요한 부분을 가진 A2 항목** A2-20(합성 픽스처만 A2)·A2-27(실수집기는 T1 전) / **T2~T5 선행** A2-13 / **T3** A2-7·14·15·22(실증은 해당 단계) / **T1·T2** A2-8(호출 관찰 픽스처 부분). **T1·T2·T3·T4 단계별 실증 항목을 A2 로 앞당기지 않는다.**
다음 표는 A2 이후 단계로 이관한 항목이다. 이관은 **검증 항목의 삭제나 면제가 아니며** A1 의 추가 차단 사유도 아니다. "참조 엔진 현재" 값과 탐침은 `production/evidence/20261217-130406-A1-r2.3-final/out/b-class-probes.json`, 상세는 같은 폴더 `a2-handoff.md`. B=정본 기대 결과는 명확하고 엔진·구현만 부족, C=Unity 실행·미래 구조가 필요.
| ID | 분류·담당 단계 | 관련 검사 | 재현 입력 | 기대 결과 / 확정할 조건 | 완료 기준 | 미완료 시 차단 |
|---|---|---|---|---|---|---|
| HO-01 | B · A2 | A2-28 (S2.chg, S6) | 표본 1행뿐인 관찰에서 변경 후 그 행의 필수 좌표 필드 누락(BP1) | **2**(S2.chg.fieldMissing 2, S6 대상 0 은 "자체 결함 행"이라는 비교 불가 사유 → 가짜 3 금지). 참조 엔진 현재 3 | 픽스처 추가, A2 검사기가 2 | A2 완료 승인(→T1) |
| HO-02 | B · A2 | A2-28 | 같은 행에 필수 필드 누락 + 다른 필드 NaN(BP2, NaN 이 앞·뒤 두 순서) | **1**(NaN 은 독립 사실, 누락 2 가 덮지 않음). 참조 엔진 현재 3(첫 결함에서 멈춤) | 두 순서 모두 1, 보고서에 두 결함 각각 | A2 완료 승인 |
| HO-03 | B · A2 | A2-28 | NaN 단독(BP3·BP4) | **1**(참조 엔진 현재 일치: 회귀 고정용) | 픽스처 고정 | A2 완료 승인 |
| HO-04 | B · A2 | A2-28 | 한 행에 여러 필드 결함(누락·NaN·스키마 위반·noFloor+좌표) 동시 | 첫 오류에서 중단하지 않고 **결함마다 독립 판정·보고**, 종료 코드는 우선순위 합 | 결함 종류 3개 이상 조합 픽스처 | A2 완료 승인 |
| HO-05 | B · A2 | A2-28 (S6) | 비교 대상 0건이 되는 원인 6종: 전부 column noFloor / notCollected / mapAbsent 쌍·mapIncomplete·unknown / 자체 결함 행 / 소유 면 미확정·관찰 범위 밖 / 기준선 0개 | 각각 **3 / 2 / 2 / 2 / 2 / 3**(선행 실패 1 이 있으면 S6 은 미실행). 정본 §5.3.1 S6, §5.3.2.2 | 원인별 6행 픽스처 | A2 완료 승인 |
| HO-06 | B · A2 | A2-28 (S1) | 스키마 버전이 `observation/1` 이 아님 / `collection.complete=false` 인데 `status=ok` | 기준선 쪽=전체 무효 **2**(변경 후 자체 유효성은 계속 실행), 변경 후 쪽=미검증 **2**. 수집 완료 표지 없으면 정상 수집으로 보지 않음 | 양쪽 각 2행 픽스처 | A2 완료 승인 |
| HO-07 | B · A2→T1 전 | A2-20·27 (B8) | 기준선 수집기 반복 수집 기록이 없음(BP5) | **2**(결정성 증거 없음=수집기 무효). 참조 엔진 현재 0 | 기록 없음→2 픽스처, 검사기 반영 | T1 시작 |
| HO-08 | B · A2→T1 전 | A2-20·27 (B8) | 반복 수집이 3회 미만(2회) | **2**(CB2 로 이미 고정) | 회귀 유지 | T1 시작 |
| HO-09 | B · A2→T1 전 | A2-27 (B1·B7) | 반복 3회 중 한 회의 접근 경로 실패 / 메시 읽기 불가 / 필수 메시 무효 — 키·해시는 동일(BP6·BP7) | **2**. 참조 엔진 현재 0(반복의 해시만 비교) | 반복마다 접근·가독성·필수 메시 검증 | T1 시작 |
| HO-10 | B · A2→T1 전 | A2-27 (B1~B7 반복별) | 반복 3회 각각 B1~B7 을 따로 검증: 한 회의 공개 개수≠빌드 증가(BP8), 한 회의 수집 인자 다름(BP9) | **2**. 참조 엔진 현재 0 | 반복 3회 각각 B1~B7 결과를 보고서에 기록 | T1 시작 |
| HO-11 | B · A2→T1 전 | A2-20 (G7·G3) | 변경 후 구획의 `full` 값이 기준선과 다름 | **1**(G7 "정확 일치"가 정본이며 G3 열거에 포함해 구현. 수집기 인자는 아니므로 C3 아님) | 픽스처 + G3 반영 | T1 시작 |
| HO-12 | B · A2→T1 전 | A2-20 (G7·G3) | 변경 후 구획의 `low` 값이 기준선과 다름 | **1**(HO-11 과 같은 근거) | 같음 | T1 시작 |
| HO-13 | B · A2→T1 전 | A2-20 (G7, C3) | `undergroundArg`: ⒜ 구획 행의 값이 기준선과 다름 ⒝ 수집기 호출 인자(`args.underground`)가 다름 | ⒜ **1**(G7 정확 일치) ⒝ **2**(C3, 게임 판정 미실행) | 두 변형 픽스처 | T1 시작 |
| HO-14 | B · A2→T1 전 | A2-20 (C7) | 지연 파괴 필터 뒤에도 같은 키 중복(반복 수집 중 한 회 포함) | 그 키만 **원인 미확정 2**, 다른 키 G3 불일치는 1 보존(CC7·CC7b 로 단일 수집은 고정됨) | 반복 수집 변형 추가 | T1 시작 |
| HO-15 | B · A2→T1 전 | A2-20 (C·G 독립) | 한 구획 회귀(해시 변경) + 다른 독립 구획의 중복·메시 소실이 동시 | **1**(독립 사실 보존), 보고서에 구획별 각각 | 다중 구획 동시 결함 픽스처 | T1 시작 |
| HO-16 | B · A2→T3 전 | A2-26 (C2b) | `tickLiveness=proven` 인데 `trace=[]`(BP10) | **2**(제안: 관찰 기록 없음은 정체 1 로 단정하지 않음). 참조 엔진 현재 1 | 정본 기대 확정 + 픽스처 | T3 시작 |
| HO-17 | B · A2→T3 전 | A2-26 | 마지막 30프레임 기록이 부족(BP11) | **2**(참조 엔진 현재 일치) | 회귀 고정 | T3 시작 |
| HO-18 | B · A2→T3 전 | A2-26 | 추적 필수 필드(`pending` 등) 누락(BP12) | **2**(제안: 스키마 위반=관찰 실패). 참조 엔진 현재 1 | 확정 + 픽스처 | T3 시작 |
| HO-19 | B · A2→T3 전 | A2-26 (O2·R) | 환경 오류(timeScale≤0)이면서 복원 실패(BP13) | **2**, 환경 오류 시에도 복원 검사(R)는 실행·보고(참조 엔진 현재 일치) | 회귀 고정 | T3 시작 |
| HO-20 | B · A2→T3 전 | A2-26 | 추적 필드 누락(관찰 실패)과 실제 소비 정체의 구분(BP15) | 필드 누락=**2**, 필드 완전·정체·`proven`=**1**. 참조 엔진 현재 1 | 두 변형 픽스처 | T3 시작 |
| HO-21 | B · A2→T3 전 | A2-26 (R) | 선행 실패 1(조건 3 불일치) 뒤 복원 실패(BP14) | **1**(복원 실패 2 가 덮지 않음, 참조 엔진 현재 일치) | 회귀 고정 | T3 시작 |
| HO-22 | C · T1 전 | A2-27 | 실제 충돌 수집기와 화면 확장 수집기(`localToWorld`·`subMeshRangesHash`) 구현 | 변경 전 HEAD 에서 동작, 게임 런타임에 검증 전용 API 를 넣지 않음 | 두 수집기 구현·리뷰 | T1 시작 |
| HO-23 | C · T1 전 | A2-27, B8 | 변경 전 HEAD 의 A·B·C 각각 3회 수집 | 3회 모두 키·`meshLocalHash`·`localToWorld` 동일 | A·B·C 각 P0 합격 기록 | T1 시작 |
| HO-24 | C · T1 전 | §3.4.1 ⑪ | 격리된 1회용 충돌 수집 세션 | 같은 세션에서 다른 기준선(성능·화면·단면)을 수집 뒤 측정하지 않음 | 세션 절차 기록 | T1 시작 |
| HO-25 | C · T1 전 | §3.4.3 진입 조건 3 | A·B·C 충돌 기준선 확보 | 기준선 파일·해시 | 기준선 증거 폴더 | T1 시작 |
| HO-26 | C · T1 전 | §3.4.3 진입 조건 3 | A·B·C 화면 `localToWorld`·`subMeshRangesHash` 기준선 | 같음(T0 전체 재측정은 아님) | 기준선 증거 폴더 | T1 시작 |
| HO-27 | C · T1 전 | A2-20·27 (C1) | 수집기 파일 SHA-256 기록 | 기준선·변경 후 해시 동일(다르면 2) | 해시 기록 | T1 시작 |
| HO-28 | C · T3 전 | A2-14·26 | `tickLiveness` 입증 방법 확정·실증(§3.3.1 후보 ⒜ 자연 전환 관찰 ⒝ Tick 증명 변수) | 확정 전에는 `notProven`(소비 누락 1 을 내지 못함) | 방법 확정 + 실제 Unity 실증 | T3 시작 |
| HO-29 | C · T3 전 | A2-14·22 (검사 B) | 강제 단면 전환 검사 B 실증 | 검사 A·B 별도 보고, B 미확보 시 자동 승인 금지(§3.3) | 실증 기록 | T3 시작 |
| HO-30 | C · T3 전 | A2-15·24·32 | 다중 면 소유권·면 전환 재현(동굴 빌드 면 전환, 면별 `faceId` 행 수집) | 면 A 소유 결과가 면 B 월드에 적용되지 않음 | 재현 기록 | T3 시작 |
| HO-31 | C · T3 전 | A2-21·32 | 다중 면 오버레이의 복합 키 처리 확인(같은 ID 가 두 면에 있을 때 `overlay.projected[]`) | `(faceId,id)` 복합 키로 짝지음 | 확인 기록 | T3 시작 |
| HO-32 | C · T4 전 | §3.4.2, A2-13 | 성능 비교 기준(분포·통계)과 허용 오차 확정 | 합격 수치는 D2 결정 전 "측정 보고 + 합격 보류" | 기준 문서 | T4 시작 |
| HO-33 | C · T4 전 | 디렉터 D2 | 디렉터 결정 D2 를 정본에 반영 | D2 결정문 기록 | 정본 반영 | T4 합격 판정 |

### 5.7 `observation/1` 데이터 계약 (r2.3)
A2 최소 변환기·비교기가 **임의의 의미 결정 없이** 같은 기대 결과를 내도록 필드마다 의미·타입·단위·공간·필수성·출처·변환·미수집·비교·불일치 판정·최초 단계를 적는다. 이름은 계약 후보이며 **게임 런타임에 같은 이름의 필드를 추가하라는 뜻이 아니다**. 표의 "출처" 열은 `observation-contract-check.md`가 r1(6 sample + run.json)·r2(9상태 before.json·run.json·ring·overlay)를 열어 **존재 개수까지 대조**했다. 필수성: **필수**=없으면 해당 검사 불가, **조건부**=명시된 검사에서만, **기록**=비교에 쓰지 않음. 공통 표현(r2.3 필드 3상태): ① **값**(정규화 규칙은 §5.7.3) ② **명시 마커** — 수집 못 함 `{"status":"notCollected","reason":"…"}`, 측정 방식상 값이 없음 `{"status":"notMeasured","reason":"…"}`(센티널 `-1`을 값으로 쓰지 않는다) ③ **조용한 누락**(필드가 없음) = 스키마 위반이며 **마커가 아니다**. 적용하지 않는 경우는 필드 자체를 두지 않고 `presence` 등 상태로 표시한다. **원본에 없는 값을 임의 기본값으로 채우지 않는다.**

#### 5.7.1 필드표
**G0 식별·기록(비교 거절 사유 아님)**
| 필드 | 의미·타입 | 필수성 | 출처 r1 → r2 | 변환·미수집 | 비교·판정 | 최초 |
|---|---|---|---|---|---|---|
| `schema`, `contractRevision` | 문자열 `"observation/1"`, `"r2.3"` | 기록 | 변환기 상수 | — | 스키마 불일치=S2 | A2 |
| `source{kind,files[],sha256[]}` | 입력 원본 파일과 해시(`kind` ∈ t0-r1·t0-r2·collector-v2) | 기록(A2-10에서 필수) | 파일 시스템 | 해시 불일치·부재=비교 불가 | A2-10 | A2 |
| `collectorVersion`, `runId`, `head`, `branch`, `date` | 문자열 | 기록 | r1 `run.json.runId/head/branch` → r2 `run.json.head/date`, `raw/env-*.json.runTag` | 없으면 `미기록` | 비교 안 함(HEAD가 달라도 비교는 가능) | A2 |
| `collection{status,complete,errors[]}` | 수집 성공 여부. `ok`는 원본이 완전한 JSON이고 필수 배열이 있을 때 | 필수 | 변환기 판정 | 실패=`error` | S1: error → 미검증(2) | A2 |
| `rawRef` | 변환 대상이 아닌 원본 필드(`lighting`,`props`,`hero.renderers`,`time/realtime/deltaTime`)에 접근할 원본 경로 | 기록 | 파일 경로 | 변환 목록 밖 필드를 **삭제하지 않고** 원본에서 읽는다(H5·H7이 사용) | — | A2 |
**G2 고정 조건(비교 전 일치 확인, §5.3.1 S3)**
| 필드 | 의미·타입·단위 | 필수성 | 출처 r1 → r2 | 변환·미수집 | 비교·판정 | 최초 |
|---|---|---|---|---|---|---|
| `seed` | int | 필수 | `seed` → `explorer.seed` | — | 정확 일치. 불일치=비교 불가 | A2 |
| `slotId` | int 0~26, **소형 큐브 번호**(`StandingSlotId`). 면이 아님 | 필수 | `slot` → `explorer.slot` | — | 정확 일치 | A2 |
| `scope{mode,observedFaces[],activeFace}` | 관찰 범위(§5.1.2): `mode` ∈ single·multi, `observedFaces` 면 식별자(법선 `"x,y,z"`) 목록, `activeFace` 수집 시점 활성 면 | 필수 | 수집 계획 → T0: `single`·`["0,0,-1"]`(derived) | 없으면 `notCollected`(변경 후=미검증 2) | `activeFace` 는 고정 조건(S3). 소실 판정은 `observedFaces` 가 정함 | A2 |
| `face{normal,index,source,evidence,viewUp}` | `normal` int[3] 축 단위 법선, `index` 0~5(`FaceSlots`), `source` ∈ collected·derived·미수집, `viewUp` float[3](기록) | 필수(T3·충돌·청크 키 비교), 단일 면 회귀(H2)에는 derived 허용 | **원본 필드 없음** → `run.json.entryDirection`(r2)·`review.md` 38행(r1)+지형 지문 | T0: `derived`(§5.1.2). `viewUp` ← `faceUp`을 **`viewUp`에만** 복사 | `normal` 정확 일치. 불일치·한쪽 미수집=비교 불가(2). derived↔collected는 값이 같으면 허용 | A2(T0), T1(collected) |
| `rotationHistory[]` | 층 회전 이력(`LayerMove`) | 필수 | **원본 없음** → T0: `[]` derived(**`_startScrambled=0` 직렬화 값 → `CompletedForSeed`**, `ApplyNewSeed(false)`는 배치를 정하지 않음: §5.1.2) | 새 수집기는 `RunLayout.ScrambleMoves`·현재 `CubePlacement` 서명 또는 미수집 | 정확 일치 | A2 |
| `anchor{u,v,feet}` | `u,v` float(면 좌표 칸, 1칸=0.5 월드 유닛), `feet` int(칸 높이) | 필수 | `u,v,feet` → `explorer.u/v/feet` | 값은 float32 | 정확 일치(float32 정규화) | A2 |
| `generation{gridReference}` | int(칸, `DetailWorld._gridReference`=면 너비) | 필수(좌표 비교) | `gridReference` → `explorer.gridReference` | — | 정확 일치 | A2 |
| `snapshotCamera{view[16],proj[16],ortho,orthoSize,fov,pixelW,pixelH,screenW,screenH,pinned}` | 스냅샷 시점 카메라(**1920×1080**) | H5·픽셀 비교에서 필수 | r1: `camPos,camRot,camOrtho,camSize,screen`(행렬 없음) → r2: `camera.*` | r1은 `view/proj` **미수집** → r1 간 행렬 비교 불가 | 행렬 float32 정확 일치. 해상도만 다른 것은 실패 아님 | A2 |
| `capture{renderFrame,renderW,renderH,view,proj,imageW,imageH,pixelOrigin,yAxis,pixelConvention}` | 캡처 렌더(**1280×720**)와 PNG. `pixelOrigin="top-left"`, `yAxis="down"`, `pixelConvention="edge"` | 픽셀 비교 때만 | ring `entries[]`, overlay `width/height` → 원점은 `images.ps1:66`에서 확인한 상수(§5.1.1) | 연결(`renderFrame`↔PNG) 없으면 `미수집` | 연결 불명=픽셀 비교 불가(2) | A2 |
| `timeScale` | float | 조건부(H7) | — → `timeScale` | r1 미수집 | 정확 일치 | A2 |
| `ready{jobActive,jobKey,pendingList,signatureMinus1,streamRemaining,buildingCave,caveChanged,chunkCount,settled}` | 청크 처리 준비 상태. **`settled`는 파생**(`jobActive=false ∧ pendingList=0 ∧ signatureMinus1=0 ∧ streamRemaining=0 ∧ caveChanged=false`)이며 원본 값이 아니다 | 필수(서명·메시 비교) | r1: `chunkCount`만 → r2: `ready.*` | r1은 나머지 **미수집**. `arrivalReady`와 혼용 금지(§3.1.1) | `settled`가 아니면 서명·메시 비교 불가(2) | A2 |
**G3 상태 의미(§3.1.1)**: `isUnderRoof, isSunk, inCaveSpace, legacyCovered, needsFullCollision, inCave, seeThrough, worldCutawayActive, arrivalReady`. 값은 불리언 또는 `미수집`. 원본에 있는 것은 `legacyCovered`(r1 `covered`·r2 `explorer.covered`), `inCave`, `worldCutawayActive`(=`!worldCutawayNull`)뿐이며 **다른 키로 채우지 않는다**. 비교: 같은 키끼리, 미수집이 한쪽이면 비교 불가. 단계: T3.
**G4 의도적 변경 `cutaway`**(§3.3.1)
| 필드 | 의미 | 필수성 | 출처 | 변환·미수집 | 비교·판정 | 최초 |
|---|---|---|---|---|---|---|
| `cutaway.requested` | `natural`·`forcedOff`·`forcedOn` | 검사 B 필수 | 파일명 레이블(r2 `B1-off`…) | 레이블에서 변환(기록용) | 허용 차이 목록의 키 | A2 |
| `cutaway.held{frames,reverted}` | 조건 1 | 검사 B | r1 `-switch/-settled`, r2 매 프레임 기록 없음 → **원본 미수집**(최종 값만) | 신규 수집기가 기록 | `reverted=true`=비교 불가(2) | T3 |
| `cutaway.consumed{expectedStale,caveChangedAtSet,staleSeen,settled,sigConsistent,nearMatchesRequested}` | 조건 2 | 검사 B | r2 `*-switch.json`(B만, `staleSeen`)·`chunks[]` 최종 서명 | `expectedStale`·`caveChangedAtSet`은 T0 **미수집** | §3.3.1 | T3 |
| `cutaway.preserved{maxDiff}` | 조건 3 | 검사 B | 표본 | — | 최대 차 0 | T3 |
**G5 표본 `samples[]`**
| 필드 | 의미·타입·단위·공간 | 필수성 | 출처 r1 → r2 | 변환·미수집 | 비교·판정 | 최초 |
|---|---|---|---|---|---|---|
| `id` | 문자열(예 `feet`, `cave-2_2`, `c-8_-8`, `far24_3`) | 필수 | `id` → `id` | 중복=S2/S5 | 기대 집합의 키 | A2 |
| `kind` | `feet-logical`·`cave-floor`·`surface-grid`·`far-terrain` | 기록 | — → `kind` | r1 미수집 | 비교 안 함 | A2 |
| `faceId` | 소속 면(행마다) | 필수 | 최상위 `face` 상속 | T0: 최상위 derived 상속 | 같은 `(faceId,id)` | A2 |
| `presence` | `present`·`noFloor`·`notCollected` | 필수 | r1: 항상 `present` → r2: `noFloor:true` 있으면 `noFloor`, `display` 있으면 `present` | 둘 다 없으면 `notCollected` | §5.3.2 3×3 | A2 |
| `noFloorReason` | `column`·`mapAbsent`·`mapIncomplete`·`unknown`(§5.3.2.1) | `noFloor` 일 때 필수 | 원본 없음 → T0 **derived**(굴 지도 존재는 present 굴 바닥 표본 ≥1 ∧ `ready.buildingCave=false`로 도출) | 도출 근거를 기록 | `column` 만 정상 `noFloor`(좌표 비교 대상 아님). `mapAbsent`=지도 존재 상태 판정(소실·생성=1, 양쪽 mapAbsent=지도 통과·바닥 비교 불가 2), `mapIncomplete`·`unknown`=상대 무관 2. 판정 순서 §5.3.2.2 | A2 |
| `logic{u,v,h,column[2],sunk,surfaceH}` | 논리 좌표(칸 단위): `u,v` float, `h` int, `column`=⌊u⌋,⌊v⌋, `sunk`=`SunkDepthAt`(깊이, `IsSunkAt` 아님), `surfaceH`=`HeightAt` | `present` 필수, `noFloor`는 `{u,v}`만 | r1 `u,v,h,sunk` → r2 `logic` | r1은 `column`·`surfaceH` 미수집 | 정확 일치(정수) | A2 |
| `coords.display[3]` | **화면 배치 공간**(`ToPosition`, DetailWorld 로컬, 월드 유닛) | `present` 필수 | r1 `screen` → r2 `display` | 이름만 다르고 같은 의미 | float32 정확 일치(순수 계산 허용 오차 0) | A2 |
| `coords.displayH1[3]` | `h+1`의 display | 조건부 | r1 `screenH1` → r2 `displayH1` | — | 같음 | A2 |
| `coords.canonical[3]` | **정규(물리) 공간**(`ToCanonical`) | `present` 필수 | `canonical` → `canonical` | — | 정확 일치. T1-c: `display ≠ canonical`인 침하 열은 계속 다름 | A2 |
| `coords.unityWorld[3]` | Unity 월드(= `root.TransformPoint(display)`), 월드 유닛 | 조건부(H5) | r1 없음 → r2 `world` | r1 미수집 | 정확 일치 | A2 |
| `coords.viewport[3]` | 카메라 뷰포트(**원점 좌하단**, z=카메라 앞 거리). **값 범위 제약 없음**: 유한한 float32 이면 정상이다(화면 밖 x,y 와 카메라 뒤 z≤0 포함, 실측 459개 중 x,y 화면 밖 251·z≤0 9) | 조건부(H5) | r1 없음 → r2 `viewport` | 픽셀 좌표와 다른 공간. 픽셀로 쓰려면 §5.1.1 | float32 일치 | A2 |
| `inFrustum, meshDist, meshDistH1, geomOccluders` | 가시성 개념(G8). `inFrustum` 은 `viewport.z>0 ∧ x,y∈[0,1]` **재계산 값과 같아야 하는 파생**(실측 불일치 0/459) | H5 | r2 | r1 미수집. **`geomOccluders=-1`(원본 144개 전부 `far-terrain`, 수집기가 가림 계산을 안 함)은 `notMeasured`로 변환**, 센티널 −1 이 observation/1 에 들어오면 스키마 위반(미검증 2). `meshDist` 도 같다(원본 −1 은 0건) | 개념별. `notMeasured` 는 0 과 다르다 | A2 |
**G6 화면 청크 `chunks[]`(r2: 144행)**
| 필드 | 의미·타입 | 필수성 | 출처 | 변환·미수집 | 비교·판정 | 최초 |
|---|---|---|---|---|---|---|
| `faceId`, `key` | 소속 면, 청크 키 `"x,z"`(청크 단위 16칸) | 필수 | r2 `key`, 면은 최상위 상속 | 비교 키는 **`(faceId,key)`** | 기대 키 집합=기준선 | A2 |
| `storedSig`, `recomputedSig` | 저장된 서명, 지금 계산한 서명(`SignatureOf`). `-1`=낡음/미생성 | 필수(T3·T4) | r1 `signatures`(키→서명 맵, 재계산 없음) → r2 `storedSig/recomputedSig` | r1 `recomputedSig` 미수집 | 안정화 후 `stored==recomputed≥0`이어야 함. 위반=실패(1), 안정화 전=비교 불가 | A2 |
| `near`, `passage` | **파생**: `near=stored&3`(−1이면 −1), `passage=stored>>2`. 원본에도 있으며 변환기가 재계산해 **불일치 0**을 검증 | 필수(파생 검증) | r2 `near/passage` | 불일치=입력 결함(미검증 2) | 정확 일치 | A2 |
| `vertexCount`, `triangleCount` | `mesh.vertices.Length`, `mesh.triangles.Length/3` | 필수 | r2 `verts`, `tris` | 이름 변경 | 정확 일치 | A2 |
| `vhash` | **월드 정점 위치 가중 합**(double). `fullHash`와 다른 의미(§5.7.2) | 필수(월드 배치 검증) | r2 `vhash` | double 값으로 파싱(float32 로 줄이지 않음) | **정합 필드**: `fullHash`·`localToWorld`·`subMeshRangesHash`·`materials` 가 같은데 `vhash` 만 다르면 수집기 모순=미검증 2. 새 필드가 없는 T0 비교에서는 `vhash` 불일치=실패 1. `fullHash` 대체 금지 | A2 |
| `fullHash` | **로컬 메시 내용 해시**(§5.7.2) | 필수 | r2 `fullHash` | 16자리 대문자 16진 | 정확 일치 | A2 |
| `materials`, `subMeshCount` | 재질 이름 목록(`\|` 구분, 서브메시 순서), 서브메시 수 | 필수 | r2 `materials`,`subMeshes` | 재질 이름은 **두 종류**(`CUBE/Comparison/VoxelDioramaGraytail`, `Universal Render Pipeline/Lit`; URP/Lit 포함 청크 818/1296). 재질 **인스턴스** 구분 불가. **유효성 제약은 `subMeshCount == materials.length`**(1296/1296 성립). `3~32` 는 측정 범위이며 제약이 아니다(r2.2 오류 정정) | 정확 일치(순서 포함). 길이 불일치=스키마 위반(미검증 2) | A2 |
| `localToWorld[16]`, `subMeshRangesHash` | 청크 객체 변환 행렬, 서브메시별 `[indexStart,indexCount,topology,baseVertex]` 해시 | **신규 수집기에서만** 필수 | **T0 원본 없음(0/9)** → 미수집 | 이 필드를 쓰는 비교의 기준선은 **변경 전 HEAD에서 새 수집기로 재수집** | 정확 일치 | T1(수집기) |
| `nearByCutaway`, `rendererEnabled`, `active`, `boundsCenter/Size` | 근접 판정, 렌더러 상태, 월드 경계 | 조건부(H5·T3) | r2 | r1 미수집 | 정확 일치/float32 | A2 |
| `goId`, `meshId` | 인스턴스 ID(식별 전용) | 기록 | r2 | **비교·비결정**(세션마다 다름). 재빌드 증거가 아니다(§3.3.1) | 비교 금지 | — |
**G7 충돌 구획 `collisionChunks[]`(T0 원본 없음, 신규 수집기·T1 전)**
| 필드 | 의미·타입 | 필수성 | 출처 | 변환·미수집 | 비교·판정 | 최초 |
|---|---|---|---|---|---|---|
| `faceId`, `key` | §3.4.1 ⑴⑺ | 필수 | 신규 수집기 | — | `(faceId,key)` | T1 |
| `full`, `low`, `undergroundArg` | 빌드 인자(깊이 한계 포함) | 필수 | 신규(`CollisionChunk.Full/Low`는 비공개 → 리플렉션 읽기) | — | 정확 일치 | T1 |
| `vertexCount`, `indexCount`, `meshLocalHash` | 로컬 정점·UInt32 인덱스(§5.7.2) | 필수 | 신규 | 로컬 좌표(월드 아님) | 정확 일치 | T1 |
| `localToWorld[16]` | 충돌 객체 변환 | 필수 | 신규 | `meshLocalHash`와 **분리** | 정확 일치(회전이 의도인 단계만 허용 목록) | T1 |
**G8 가시성 7개 개념(한 필드로 합치지 않는다)**
| # | 개념 | 필드 | 출처(r2) | 판정 |
|---|---|---|---|---|
| 1 | 표본 존재 | `samples[].presence` | `noFloor`/`display` | §5.3.2 |
| 2 | 청크 메시 존재 | `samples[].chunkExists` + `chunks[].vertexCount>0` | `chunkExists` | 존재 비교 |
| 3 | 메시 거리 | `samples[].meshDist`, `meshDistH1` | 같음 | float32 일치 |
| 4 | 화면 범위 | `samples[].inFrustum`(= `viewport.z>0 ∧ x,y∈[0,1]`로 **재계산**해 저장값과 대조, 불일치=스키마 위반) | 같음 | 불리언 |
| 5 | 기하학적 가림 | `samples[].geomOccluders`(선분 교차 수, 셰이더 `discard`는 모름). 계산하지 않은 표본은 **`notMeasured`** | 같음 | 정수 또는 `notMeasured`(0 과 구분) |
| 6 | 렌더러 상태 | `chunks[].rendererEnabled/active`, `hero.renderers[].visible` | 같음 | 불리언 |
| 7 | 실제 화면 식별 | 캡처 픽셀(`overlay.sampleColors`는 ±1픽셀 정보용) | overlay | 연결 확인 후만(§5.1.1) |
**변환 중 제거 금지 확인**: 아래 원본 값은 변환 목록 밖이라 `rawRef`로 접근한다(삭제 아님) — `lighting`, `props`, `hero.renderers[]`, `realtime/time/deltaTime/fixedTime`, `propTotal`. 후속 검사(H5 `hero.meshNearest`, H7 시간)가 필요로 하는 값은 위 표에 이미 올렸다.

#### 5.7.2 해시 정의(P1-3) [확인: `10-snapshot.cs` 85~109]
| | `vhash` | `fullHash` | `meshLocalHash`(충돌, 신규) |
|---|---|---|---|
| 알고리즘 | 합산: `Σ wx·1.0 + wy·3.0 + wz·7.0`, double 누적(정점 순서대로) | **FNV-1a 변형 64비트, 워드 단위**: `h = (h xor x) * 1099511628211`(unchecked 64비트) | 같은 FNV 변형 |
| 시작값 | 0 | **`1469598103934665603`**(표준 FNV-1a 오프셋 `14695981039346656037`과 **다르다**. 표준 구현으로 다시 만들면 값이 달라진다) | 같은 시작값 |
| 입력 | 정점마다 `go.transform.TransformPoint(mesh.vertices[i])`(월드 float3) | 순서: 정점 `x,y,z` → 법선 `x,y,z` → `colors32`(`r<<24\|g<<16\|b<<8\|a`) → UV0 `x,y` → UV1 `x,y` → `mesh.triangles`(모든 서브메시 인덱스를 이어 붙인 int 배열). float은 IEEE 비트의 int32를 `(ulong)`로 **부호 확장**해 섞는다 | `vertexCount`, `indexCount`, 정점 `x,y,z`, UInt32 인덱스 |
| 형식 | JSON number(`R`) | 16자리 대문자 16진 문자열 | 같음 |
| **포함하는 정보** | 월드에 놓인 정점 위치(변환 적용 후) | 로컬 정점·법선·`colors32`·UV0·UV1·인덱스 값(순서 포함) | 로컬 정점·인덱스 |
| **포함하지 않는 정보** | 색·UV·법선·인덱스·재질·서브메시, 정점 순서 정보(가중 합) | **변환 행렬·월드 위치**, **서브메시 구간**(`indexStart/Count/baseVertex/topology`), 접선, UV2~7, `mesh.colors`(float), bounds, 재질 인스턴스, 렌더러 상태, 인스턴스 ID. 배열 길이 구분자는 없음 | 변환 행렬(`localToWorld` 따로), 법선·색·UV |
| 용도 | 월드 배치 변화 검출 보조 | 메시 내용 동등성의 **1차 기준** | 충돌 메시 동등성 |
| 금지 | `fullHash`와 같은 의미로 쓰기, 단독으로 메시 동일 판정 | 변환 행렬·서브메시 구간 동등성을 대신하기 | — |
**부속 정의(r2.3 고정)**: `localToWorld[16]` = `transform.localToWorldMatrix` 를 **행 우선(row-major)** 으로 `m00,m01,m02,m03,m10,…,m33` 순서로 쓴 float32 16개. `subMeshRangesHash` = 같은 FNV 변형(시작값 동일)에 `subMeshCount` → 서브메시마다 `indexStart, indexCount, topology(int), baseVertex` 순서로 섞은 값(각각 int32 를 `(ulong)` 부호 확장, 음수 `baseVertex` 포함). `meshLocalHash` 의 인덱스는 **UInt32 영 확장**(음수 불가). `-0` 과 `+0` 은 값 비교에서 같지만 **해시 입력 비트는 다르다**(수집기는 원본 비트를 그대로 섞는다). 해시는 문서 문장이 아니라 고정 입력·기대값으로 고정했다: `fixtures/hash-fixtures.json` 49건을 JS 기준 구현과 독립 C# 구현이 모두 계산해 **49/49 일치**(`out/hash-crosscheck.md`).
**T0 원본 실측** [재계산]: 키가 양쪽에 있는 청크 쌍 4,704개 중 `vhash`·`fullHash`가 모두 같음 4,444, 모두 다름 260, **한쪽만 같음 0**. 같은 상태 안 `vhash` 충돌 0. 따라서 실데이터에는 둘이 갈라지는 사례가 없고, 갈라지는 반례는 **합성 픽스처**(A2-25)로만 시험한다.
**화면 메시 동등성 기준(T1~T4, 변경 후)**: 같은 `(faceId,key)`에서 `fullHash` ∧ `localToWorld` ∧ `subMeshRangesHash` ∧ `materials` 일치. `vhash`는 이 넷이 같을 때 같아야 하는 **정합성 검사**(어긋나면 수집기 모순=미검증 2). **T0 원본을 기준선으로 쓸 때 비교 가능한 집합**은 `fullHash`·`vhash`·`vertexCount/triangleCount`·`materials`·`subMeshCount`·`bounds`이고, `localToWorld`·`subMeshRangesHash`는 **미수집이라 비교 불가**다. 이 둘을 쓰는 검사의 기준선은 변경 전 HEAD에서 새 수집기로 확보한다(충돌 기준선과 같은 원칙).

#### 5.7.3 숫자 직렬화·정밀도·비유한 값
| 항목 | 규칙 | 근거 |
|---|---|---|
| float32 기원 값(좌표·행렬·`faceUp`·`focus`·카메라) | **float32로 정규화한 뒤 정확 비교**(`Math.fround`). 원문 문자열·double 값으로 직접 비교하지 않는다 | r1은 최단 왕복 표기(`1.00000012`), r2는 `double.ToString("R")`(`1.0000001192092896`)로 같은 float32를 다르게 적는다. r1↔r2(B 위치) `faceUp`·`focus` 성분: double 일치 1/3, float32 일치 3/3 [재계산]. 표본 좌표 75성분은 둘 다 일치(1/4 배수라 정확 표현). `camPos`는 두 실행의 **실제 값이 달라**(r1 자연 카메라, r2 핀) 직렬화 문제가 아니다 |
| double 기원 값(`vhash`, `time`, `realtime`) | **double 로 파싱해 값 비교**(float32 로 줄이지 않는다). `-0`=`+0`. 문자열 표기 차이로 판정하지 않는다 | `10-snapshot.cs:92` |
| 정수 필드 | 정수로 파싱: `1`·`1.0`·`1E0` 은 같은 1. 소수(`1.5`)·비수 타입·**int32 범위 밖**=스키마 위반(미검증 2) | `num.js` `normInt` |
| float32 범위 | 유한한 double 이 float32 로 변환될 때 무한대가 되면 **범위 위반=스키마 위반**(비유한 값이 아님) | `num.js` `normF32` |
| `-0` | 값 비교에서 `+0` 과 같다. **해시 입력 비트**는 원본 그대로(구분) | `hash-fixtures` H1_negzero |
| 명시 마커 | `notCollected`·`notMeasured` 는 값이 아니다. 조용한 누락은 마커가 아니다(§5.7 서두) | — |
| 정수·해시 문자열 | 정확 일치 | — |
| 비유한 값 | JSON은 `NaN`/`Infinity`를 표현하지 못한다. T0 수집기는 `ToString("R")`을 그대로 쓰므로 비유한 값이 나오면 **파싱 자체가 실패**한다. 변환기는 raw 파싱 실패를 `collection=error`(미검증 2)로 처리하고, 신규 수집기는 비유한 값을 문자열 `"NaN"`·`"Infinity"`·`"-Infinity"`로 쓴다. 이 값이 변경 후 쪽에 있으면 실패(1), 기준선 쪽이면 기준선 무효(2) | `F(double)`(10-snapshot.cs:17) |
| 반올림 | 관찰값은 반올림하지 않는다. 예외: 오버레이 `px,py`만 소수 한 자리(±0.05 허용, §5.1.1) | images.ps1:68 |
| 변환 순서 | **파싱 → 정규화 → 스키마 검사 → 비교**. 비교 단계에서 문자열 비교를 하지 않는다. 기대 결과는 고정 입력 49건(`fixtures/hash-fixtures.json`)에 있다 | — |

#### 5.7.4 "현재 문서만으로 같은 기대 결과를 낼 수 있는가" 점검
| 구현자가 물을 질문 | 답이 있는 곳 | 상태 |
|---|---|---|
| 원본 필드가 observation/1의 무엇이 되는가 | §5.7.1 출처·변환 열(파일별 존재 개수 `observation-contract-check.md`) | 있음 |
| 원본에 없으면 | `notCollected` 또는 `derived`(근거 기록). 임의 기본값 금지 | 있음 |
| 같은 면인가 | §5.1.2(`face.normal`, derived/collected) | 있음 |
| 표본이 없을 때 판정 | §5.3.1·§5.3.2 | 있음 |
| 해시를 어떻게 계산·비교하는가 | §5.7.2 | 있음 |
| 숫자를 어떻게 비교하는가 | §5.7.3 | 있음 |
| 기대 변환 결과(오라클) | 아래 | 있음 |
| 의도적 변경 허용 목록의 구체 값 | 검사별로 **해당 단계 착수 전에** 정한다(T3 단면: ON/OFF 사이 `fullHash` 변화는 허용, 표본 좌표 변화는 불허 — §3.3.1) | **열려 있음(단계별)** |
| 허용 오차 수치 | 순수 계산 0, 화면 픽셀·H7 분포는 근거 있는 값이 생길 때까지 보류(D2) | **열려 있음(디렉터 D2)** |
**변환기 기대 결과(오라클)**: T0 r2 `r2b-*-before.json` 9개 → 표본 ID 51개씩, `presence`: A·B0~B3는 51 `present`, C0~C3는 46 `present`+5 `noFloor`(`cave-2_2,cave0_2,cave2_-2,cave2_0,cave2_2`), 오버레이 `present` 좌표 합 439; 청크 144개 `stored==recomputed`, `near` 분포 OFF·A `{0:144}`·ON `{1:135,2:9}`; `face={normal:[0,0,−1],index:4,source:"derived"}`; `viewUp≈(0,1,1.19e-7)`; r1 `sample-*.json` 6개 → 표본 25개씩 전부 `present`, `signatures` 144항목. 기계 확인용 수치는 `out/t0-sample-analysis.json`. **r2.3 변환·검증 실행 결과**: T0 원본 15개 → `observation/1` 변환 스키마 15/15, 오라클 41/41, 자기 비교 9/9 통과, 쌍 비교 9/9(`out/t0-validate.md`). 이 문서로 구현자가 정해야 하는 **의미 결정은 위 두 "열려 있음" 항목뿐**이고 둘 다 해당 단계의 입력 조건이다.

---

## 6. 디렉터 결정 항목 재분류
| 항목 | 결정 주체 | 필요한 시점 | 결정 전 유지할 동작 | 미결정 상태에서 가능한 작업 |
|---|---|---|---|---|
| D1 구덩이에서의 물리 준비 정의(`IsCovered` vs `InCaveSpace`) | **디렉터**(동작 변경 가능성) | T3의 정의 통일 커밋 직전 | 현재: `UpdateCave`는 구덩이 포함, `TeleportMotor`는 지붕만(SlotExplorer.cs:789) 그대로 | `_covered` **이름 분리만**(동작 불변), 근거 수집. **정의 통일은 하지 않는다** |
| D2 성능 한도·허용 오차 합격 수치 | **디렉터**(기준 설정) | T4 착수 전(최적화 목표가 필요할 때) | T0 기준선은 비교 기준일 뿐 합격 기준이 아니다. 근거 없는 수치는 정하지 않는다 | A2·T1~T3는 "측정값 보고 + 합격 보류"로 진행 |
| D3 지붕 반투명·넓은 시야 복원 | **디렉터**(기능) | 이번 개편과 **별도 작업**으로 요청될 때 | 의도적 비활성 유지(진행 시트 §3). 리팩토링을 이유로 복원·제거하지 않는다 | 영향 없음 |
| ~~D4 `CaveObservation` 도입 여부~~ | **에이전트(기술 설계)**, AGENTS §6 | T3 착수 시 근거 확인 | 현행 규칙 그대로 | 게임 규칙·기능·범위·비용이 바뀌지 않는 책임 분리이며 테스트 파일 구조 선택에 해당. 디렉터 승인 항목에서 **제외**. 단, 면 전환 시 동작이 달라지는 부분(§4.1의 버그성 경로 수정)이 사용자 눈에 띄면 보고 |
`tickLiveness` 입증 방법(§3.3.1)은 검증 도구 입력이며 게임 규칙·범위가 아니라 에이전트 기술 결정(T3 착수 전 확정)이다. A1 완료에 필수인 결정: **없음**(D1~D3은 T3·T4·별도 작업에서만 필요). 디렉터 결정은 게임 규칙 변경·새 기능·범위/비용 확대가 생길 때만 요청한다.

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
| 11 | r2.1 §5.1 "`faceUp`"을 면 고정 조건으로 쓰는 서술(관찰 형식 표 `faceUp`) | `faceUp`은 모든 면에서 ≈(0,1,0)이다(r2 28개·r1 6개 모두 같은 값). 면을 식별하지 못한다 | §3.2·§5.1.2: `face.normal`/`index`로 분리, `viewUp`은 기록용 |
| 12 | r2.1 §5.3 "필수 표본 id 누락=실패"와 A2-6 "공통 0개=표본 없음(3)"이 겹침 | `noFloor` 표본은 좌표가 없어 좌표 비교 대상이 아니므로 "공통 0개"가 존재 비교와 섞였다 | §5.3.1~5.3.2: 존재 비교와 좌표 비교 분리, 판정 순서 S1~S8 |
| 13 | r2.1 `observation/1` 표 "청크 `{key,sig,near,passage,vhash}`" | `vhash`는 월드 정점 위치 합뿐이고 `fullHash`·저장/재계산 서명·정점/삼각형 수·재질·서브메시를 담지 못한다. `near`·`passage`는 서명에서 파생(불일치 0) | §5.7.1 G6, §5.7.2 |
| 14 | r2.1 §3.3 "강제 단면 `fired`" 하나로 발동을 판정 | 요청 유지·청크 처리 소비·표본 보존은 다른 사실이다. 메시·인스턴스 ID 변화는 소비 증거가 아니다(0/144) | §3.3.1 |
| 15 | r2.1 §3.4.1 "충돌 수집기 공개 멤버만 사용" 한 문장 | 충돌 루트·청크 상태는 비공개이고 `ClearCollision`은 지연 파괴이며, 확인한 12항목 계약이 필요 | §3.4.1(재작성) |
| 16 | r2.1 §5.3 "공통 표본 0=표본 없음(3)"과 A2-6의 순서 모호 | 순서를 명시하지 않아 R1(전체 소실)과 R4(처음부터 없음)가 겹침 | §5.3.1 |
| 17 | r2.1 §5.4 표에서 "필수 케이스가 XML에 없음=FAIL(1)"이 위에 있고 `total=0`=3이 아래에 있음 | 실제 코드 순서는 `total=0`(34행)이 필수 확인(42행)보다 **먼저**다 | §5.4(순서표 + 실행 확인) |
| 18 | r2.1 §5.1.1 "오버레이 `pixelOrigin` [미확인]" | 생성식(`images.ps1:66`)으로 확인: 좌상단 원점, Y 아래, `px=vx·W`·`py=(1−vy)·H`. 439/439 재계산 일치. 단 ring↔PNG 연결은 계속 [미확인] | §5.1.1 |

| 19 | r2.2 §5.1 `viewport` x,y∈[0,1]·z>0 를 스키마 제약으로, 재질 "전부 Graytail", 서브메시 "3~32" 를 유효성으로 | 실측 459개 중 x,y 화면 밖 251·z≤0 9, 재질 두 종류(URP/Lit 818/1296), 3~32 는 측정 범위(제약은 `subMeshCount==materials.length`) | §5.7.1 G5·G6 |
| 20 | r2.2 §5.1.2 "`ApplyNewSeed(false)` 이므로 배치 복원" | `false` 는 `background`. 배치는 `_startScrambled=0`(직렬화)→`CompletedForSeed` | §5.1.2 |
| 21 | r2.2 §3.4 "같은 HEAD 두 번" / "공개 멤버만" / "충돌 기준선만" | 3회 / 읽기 전용 리플렉션 / 충돌 + 화면 `localToWorld`·`subMeshRangesHash` | §3.4.3 정본 |
| 22 | r2.2 §5.3.1 S1→S8 순서 종료 | 독립 검사 + 실행 가능 조건 | §5.3.1 |

### 7.1 시험 목적 구분(P3-6)
| 종류 | 목적 | 증거 | 예 |
|---|---|---|---|
| 특성화 테스트 | **현행 동작을 고정**. 기존 코드에서 이미 통과한다 | 현행 코드에서 PASS(FAIL→PASS 증거 아님) | `UpdateCave` 규칙 6개를 현행 구현 그대로 기록 |
| 신규 순수 로직 FAIL→PASS | 새 로직이 아직 없을 때 실패했다가 구현 후 통과 | 실패 실행 폴더(`results.xml`)를 보존 | `GridPosition`이 없을 때의 컴파일/실패 테스트 |
| 동등성 검사 | 기존 동작과 신규 구현이 같은 입력에서 같은 값 | 두 구현을 같은 표본에 적용한 비교 | T1 `GridPosition` vs 현행 `ToPosition` 산식 사본 |
이미 통과하던 테스트를 신규 구현의 FAIL→PASS 증거로 기록하지 않는다.

---

## 8. 자체 검증 요약
**r2.3 최종 정정 자체 점검은 `production/evidence/20261217-130406-A1-r2.3-final/self-check.md`**(기존 167행·우선순위 32건 회귀 + noFloor 136행·축 42행 + 충돌 20행). r2.3 자체 점검은 `production/evidence/20261217-122737-A1-r2.3/self-check.md`(167 픽스처 + 해시 49 + 우선순위 32 + 면 지문 + T0 변환 검증). 이전: 증거 `production/evidence/20261217-112328-A1-r2/self-check.md`(r2), r2.1 15항목은 `production/evidence/20261217-114213-A1-r2.1/self-check.md`, **r2.2 15항목은 `production/evidence/20261217-115540-A1-r2.2/self-check.md`**에 둔다. 실행하지 못한 것: Unity 실행·재측정, `verify.ps1 -Batch`, `check-view-compile`(게임 코드 무변경이라 생략), 충돌 수집기 구현·3회 결정성 실증, 수집기 쪽 강제 단면 제어 실증, ring↔PNG 연결 확인, 동굴 빌드 면 전환 재현, 정적 도달성 분석의 실제 충돌 경로 확정(§2.4 선행 열거), 성능.

### 8.1 자체 점검의 범위 — 네 단계를 섞지 않는다 (r2.3, P3-1)
| 단계 | 무엇인가 | 이번에 한 것 | 이것이 **증명하지 않는 것** |
|---|---|---|---|
| ① 원본 실측 | T0 r1·r2 JSON 에서 직접 센 수치 | 면 지문 142/142·25/25, 재질·서브메시, 가시성 459개, 오라클 41/41 | 게임의 현재 동작 |
| ② 추상 시뮬레이션 | 판정 규칙을 문자열·숫자로 흉내 낸 r2.2 방식(R·N 행) | 구 규칙의 결함 재현(`out/repro-r22-sim.md`)에만 사용 | **새 계약의 증거가 아니다**(N7·R6d·N11 은 이름과 달리 해당 사항을 검사하지 못했다) |
| ③ 실제 계약 픽스처 | T0 에서 변환한 실제 ID·복합 키·청크 행에 판정 엔진을 돌린 것 | 167행(R18·N16·P19·F10·I9·FA11·V7·M12·OV5·CV2·CB14·CC24·K20) 기대=실제 | **구현 검증이 아니다**: 판정 *설계*가 일관됨을 보인 것이며 엔진은 문서 계약의 참조 구현이다 |
| ④ 미래 수집기·게임 검증 | Unity 에서의 충돌·단면·화면 수집, 게임 코드 변경 후 비교 | **하지 않음** | A1 은 여기까지 가지 않는다(T1 전 §3.4.3 진입 조건) |
**알려진 한계**: ⒜ 검사별 고정 조건 집합(H2·H5·H7)은 참조 엔진에서 코어 집합(시드·슬롯·`activeFace` 등)만 모델링했다. 나머지는 §5.2 서술이며 구현 단계에서 완성한다. ⒝ 충돌·단면 행(CB·CC·K)은 계약 필드를 가진 합성 입력이다. ⒞ `tickLiveness` 입증 방법은 열려 있다(§3.3.1).
설계 검증과 구현 검증을 구분해 보고한다. 이 문서는 ③까지만 주장하며 A1 최종 통과나 A2 시작을 선언하지 않는다.
