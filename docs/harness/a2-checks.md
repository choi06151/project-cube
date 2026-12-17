# A2 검사 구현·적용 현황 (A2-1~33)과 이관 항목 추적 (HO-01~33)

정본: `docs/architecture-v2-a1-r2.md` §5.5·§5.6.1·`production/evidence/20261217-130406-A1-r2.3-final/a2-handoff.md`. 이 문서는 **A2 에서 무엇을 구현·검증했고 무엇을 어느 단계로 남겼는지**의 기록이다. 진입점 `tools\check-a2.ps1`, 코어 `tools\a2\`.
용어: **구현 단계** = 도구·판정 코드와 합성 테스트가 완성된 단계. **최초 실제 적용·실증 단계** = 실제 Unity·게임 변경에 처음 쓰이는 단계. 둘을 섞지 않는다(특히 A2-7·8·20·27). 종료 코드 0 통과·1 실패·2 비교 불가/미검증/미발동/원인 미확정·3 표본 없음, 우선순위 1>3>2>0, "미실행"은 집계 제외.

## 1. 검사별 표 (A2-1~33)
상태: **완료** = 구현·합성/실데이터 검증 끝, **부분** = 판정 코드·합성 검증만 끝나고 실제 적용은 뒤 단계, **이관** = A2 범위 밖(구현 안 함).

| ID | 구현 단계 | 최초 실제 적용·실증 | 선행 조건 | 완료 기준(A2 증거) | 미완료 시 차단 | A2 상태 | 테스트·도구 |
|---|---|---|---|---|---|---|---|
| A2-1 허용 참조 | A2 | 전 단계 | asmdef 11개 | 실제 프로젝트 exit 0, 위반 픽스처 1 | T1 | 완료 | `arch.test.js`, `check-a2 -Suite arch` |
| A2-2 역참조·순환 | A2 | 전 단계 | 같음 | 순환·역참조 픽스처 1 | T1 | 완료 | 같음 |
| A2-3 Runtime 엔진 독립 | A2 | T1·T3 | Runtime .cs 255개 | `using UnityEngine*` 0건 | T1 | 완료 | 같음 |
| A2-4 공유 모드 재도입 | A2(휴리스틱) | **T2 이후**(`_collisionMode` 는 T2 에서 제거됨, 2026-12-17) | 단계 게이트 | T2 변경 전: T2 단계 7개 파일 fail(`cmd/pre-check-a2-arch-T2-FAIL.txt`) → 변경 후: T2 단계 pass 6/6(`cmd/post-check-a2-arch-T2.txt`). 기본 단계는 notrun. 이 규칙은 **이름만** 본다 — 같은 의미의 다른 가변 필드는 리뷰 확인 항목 | T2 | 완료(리뷰 후보 성격) | `arch.test.js` |
| A2-5 실행 조건 일치 | A2 | T1~T6 | observation/1 | S3 불일치 2 | T1 | 완료 | `compare-cases`, `compare-ho` |
| A2-6 표본 짝짓기·존재 | A2 | T1~T6 | 같음 | S5 존재 판정 | T1 | 완료 | 같음 |
| A2-7 가시성 7개념 | A2(합성) | **T3**(개념 7 픽셀 연결은 ring↔PNG 연결 후) | G8 필드 | 개념마다 독립 보고, 혼합 금지 | T3 | 부분: 판정·합성 검증 | `overlay-vis.test.js`, `lib/visibility.js` |
| A2-8 실경로 호출 | A2(판정 픽스처) | **T1·T2**(실제 호출 관찰 구현) | 호출 관찰기(미구현) | 미발동 2·필수 호출 없음 1·금지 호출 1 | T1 | 부분: 판정만 | `overlay-vis.test.js`, `lib/callobs.js` |
| A2-9 허용 오차 | A2 | T1~T6 | — | 자동 확대 없음 | T1 | 완료 | `compare-ho` |
| A2-10 T0 기준선 참조 | A2 | T1~T6 | r2 raw 18개 | 해시 18/18 | T1 | 완료 | `convert.test.js`, `check-a2 -Suite t0` |
| A2-11 필수 테스트 판정 보존 | 기존 러너 | A2 | verify.ps1 | `-SelfTest judge` 21/21 + `-Batch` | A2 완료 | 완료(기존 러너, 의미 무변경) | `verify.ps1` |
| A2-12 종료 코드·BOM | A2 | A2 | PS 5.1 | fx 6종 0/1/2/2/3/2, .ps1 BOM 전부 | A2 완료 | 완료 | `check-a2 -SelfTest fixtures` |
| A2-13 어댑터 동치 | — | **T2~T5 선행** | Unity 수집기 v1·v2 | — | T2 | **이관** | — |
| A2-14 강제 단면 3조건 | A2(합성) | **T3**(실제 강제 전환) | tickLiveness 방법(HO-28) | K0~K16 합성 | T3 | 부분 | `physical.test.js`, `lib/cutaway.js` |
| A2-15 소유 면 | A2(순수 판정) | **T3** | 다중 면 재현(HO-30) | 일치 0·불일치 1·미확정 2 | T3 | 부분 | `physical.test.js` |
| A2-16 4종 픽스처 | A2 | A2 | — | 정상·실패·비교불가·미검증 | A2 완료 | 완료 | 각 테스트 + `fx-*` |
| A2-17 좌표 변환 호환 | A2 | A2 | — | display/unityWorld 공간 | A2 완료 | 완료 | `convert.test.js` |
| A2-18 기존 판정 보존 | A2 | A2 | — | judge 21/21 | A2 완료 | 완료 | `verify.ps1 -SelfTest judge` |
| A2-19 상태 의미 키 | A2 | A2 | — | notCollected 임의 채움 없음 | A2 완료 | 완료 | `convert.test.js` |
| A2-20 충돌 메시 형식·P0/P1·C/G 귀속 | A2(합성) | **T1 전**(실제 충돌 수집기, HO-22) | 실수집기(미구현) | CB·CC·F2 20행 모두 기대 | T1 | 부분 | `physical.test.js`, `lib/collision.js` |
| A2-21 해상도·캡처 연결·오버레이 원점 | A2(순수) | 픽셀 비교 시(T3 이후)·HO-31 실증 T3 | ring↔PNG 연결(미확보) | 439/439 재계산, OV1~5, 연결 불명 2 | T3 | 부분 | `overlay-vis.test.js`, `lib/overlay.js` |
| A2-22 검사 A/B 분리 보고 | A2(판정) | **T3** | 검사 B 실증(HO-29) | B 미확보면 자동 승인 금지 | T3 | 부분 | `physical.test.js` |
| A2-23 noFloor 존재 상태 | A2 | A2 | — | 126+X4+AL6 행, 축 42 | A2 완료 | 완료 | `nofloor.test.js` |
| A2-24 면 식별 | A2 | A2 | — | FA·CV, viewUp 복사 거부 | A2 완료 | 완료 | `compare-cases`, `overlay-vis`, `convert` |
| A2-25 화면 메시 해시 반례 | A2 | A2 | — | 35 직접 + 14 의미 | A2 완료 | 완료 | `num-hash.test.js` |
| A2-26 단면 상태 맞춤 | A2(합성) | **T3** | tickLiveness(HO-28) | K0~K16·HO-16~21 | T3 | 부분 | `physical.test.js` |
| A2-27 수집기 결정성 | A2(합성 입력 검증) | **T1 전**(실제 Unity 3회, HO-23) | 실수집기 | B8 반복 기록 없음·<3·회차별 B1~B7 실패 → 2 | T1 | 부분 | `physical.test.js` |
| A2-28 판정 독립성·선행 조건 | A2 | T1~T6 | — | 102 행 + HO-01~06 + 필수 반례 | A2 완료 | 완료 | `compare-cases`, `compare-ho` |
| A2-29 직렬화·정밀도·해시 고정 입력 | A2 | A2 | dotnet(교차 검증만) | 49/49(35 교차 언어 + 14 의미) | A2 완료 | 완료 | `num-hash`, `crosscheck/run.js` |
| A2-30 가시성 스키마 | A2 | A2 | — | V1~V7, viewport 범위 제약 없음 | A2 완료 | 완료 | `compare-cases`, `overlay-vis` |
| A2-31 presence·noFloor 사유 | A2 | A2 | — | 같음 A2-23 | A2 완료 | 완료 | `nofloor.test.js` |
| A2-32 면 범위·복합 키 | A2 | A2(실다중 면 재현은 T3, HO-30·31) | — | FA11, 합성 다중 면 | A2 완료 | 완료(합성) | `compare-cases`, `overlay-vis` |
| A2-33 변환기 T0 15개 | A2 | A2 | r2 9 + r1 6 | 스키마 15/15, 오라클 41, 자기 9, 쌍 9 | A2 완료 | 완료 | `convert`, `t0-compare` |

## 2. 이관 항목 추적 (HO-01~33)
| HO | 대상 | A2 처리 | 증거 |
|---|---|---|---|
| 01~06 | 판정 독립성(표본 1행 누락 2, 누락+NaN 1 …) | **구현·통과** | `compare-ho.test.js` |
| 07 | 반복 수집 기록 없음 → 2 | 구현·통과 | `physical.test.js` |
| 08 | 반복 3회 미만 → 2 | 구현·통과 | 같음 |
| 09 | 반복 중 한 회의 접근·가독성 실패 → 2(해시 동일해도) | 구현·통과 | 같음 |
| 10 | 반복마다 B1~B7 별도 기록 | 구현·통과(`B8.repeat[i]`) | 같음 |
| 11~13 | full/low/undergroundArg 변경 → 1, 수집기 인자 다름 → 2 | 구현·통과 | 같음 |
| 14, 15 | 중복 키만 2, 독립 구획 결함 1 보존 | 구현·통과 | 같음 |
| 16~18, 20 | tickLiveness+빈 추적·30프레임 미만·필드 누락 → 2, 완전한 정체 → 1 | 구현·통과 | 같음 |
| 19 | 환경 오류 시 최종 2 **그리고 R.restore 실행·보고** | **정정 구현**: 참조 엔진은 복원을 실행하지 않았다. 신규 구현은 항상 실행·보고 | 같음(BP13 변형 검사) |
| 21 | 선행 1 뒤 복원 실패가 1 을 덮지 않음 | 구현·통과 | 같음 |
| 22~27 | 실제 수집기·기준선·격리 세션·SHA | **T1 전 단계에서 처리(§6)**: 22 구현 완료·외부 리뷰 대기, 23·24·25·26 완료, 27 부분(변경 전 기록 완료·변경 후 동일성은 T1 이후) | `production/evidence/20261217-1520-T1-pre-baseline/` |
| 28~30 | tickLiveness 실증·검사 B·다중 면 재현 | **이관 T3 전** | — |
| 31 | 다중 면 오버레이 복합 키 | 합성 검증 완료, **실제 확인은 T3 전** | `overlay-vis.test.js` |
| 32, 33 | 성능 기준·D2 결정 | **이관 T4 전**(디렉터 결정) | — |

HO-19 정정 메모: 같은 입력에서 최종 코드 2 와 복원 검사 실행 보고 둘 다 본다. 앞선 실패 1 이 있으면 복원 실패(2)가 덮지 않는다(HO-21).

## 3. r1 외부 구현 검토 수정 (P1-1 ~ P1-4)
반례 51개를 `tools/a2/test/review-r1.test.js` 에 고정했다(수정 전 42 FAIL → 수정 후 51/51). 처리 기록: `production/evidence/20261217-A2-r1-fail-before/disposition.md`.
- **필드 비교(P1-1)**: 정규화 결과의 자료형을 보존한다. float32 필드는 float32, `vhash` 같은 double 은 double 로 비교한다. 고정 조건(S3)만 float32 정규화.
- **청크 준비·서명(P1-2)**: `G2.ready.{base,chg}`(settled 와 구성 필드 대조), `G6.sig.*`(안정화 후 stored==recomputed≥0), 파생 near/passage. 안정화 전이면 S7 값 비교는 2, 독립 검사(소실·중복·비유한)는 계속 실행한다.
- **구조 검사(P1-3)**: scope·face·표 존재를 `validateObservation` 과 `compareObservations` 가 같은 함수(`schema.js` scopeDefects·faceDefects)로 판단한다. 표 배열 없음(2)과 빈 배열(소실 1)을 구분한다.
- **충돌 증거(P1-4)**: P0 는 B0·B6.expectedKeys·B6.duplicateKeys·B7.evidence 와 결정성 게이트, P1 은 C0·C1·C8 과 중복 키(C7). 필수 필드가 양쪽에서 없으면 동일로 보지 않는다.
- 합성 충돌 기록(`helpers/physical.js` `colRun`)에는 G7 필수 필드(full·low·undergroundArg)를 더했다. 기대 종료 코드는 바꾸지 않았다.

## 4. r2 외부 재검토 수정 (P1-A·B·C, P2-A, 그리고 이전 요청에서 잘린 P1-5·P1-6·P2-1~3·P3-1)
반례 97개를 `tools/a2/test/review-r2.test.js` 에 고정했다(수정 전 51 FAIL → 수정 후 97/97, 전체 444). 처리 기록: `production/evidence/20261217-A2-r2-after/disposition.md`.
- **충돌 `low`(P1-A)**: 게임 값은 int. 기준선은 도달성(full→low≥0, !full→-1)까지 검사하고 변경 측은 자료형만 본다(이상 값은 게임 회귀 1 로 잡힌다).
- **증거 결함의 범위(P1-B)**: 수집기 전체 불신(C1~C6)만 `G.*` 를 notrun 으로 한다. 행·필드 결함은 키 단위 2 이며 독립 회귀(1)를 가리지 않는다. 누락·자료형 오류(수집기 결함)와 `notCollected` 마커(필드 한정 비교 불가)와 관찰된 부재(hasCollider=false 등, 게임 회귀 1)를 구분한다.
- **필수 증거·정확 일치(P1-C)**: readable·hasCollider·sharedMesh 필수, vertexCount·indexCount 정확 일치. P0 기준선의 마커는 결함이다.
- **방어(P2-A)**: 판정 함수는 `V.guarded` 로 감싸 예외를 `<이름>.internalError`(2)로 바꾼다. 주 경로는 이에 의존하지 않는다(테스트로 확인).
- **단면(P1-5)**: hold.frames≥60, 엄격 자료형, 순서 O1/O2/C1/C2a/C2b/C3/R. `tickLiveness` 는 proven/notProven(T3 이관 유지).
- **필수 테스트 실행 보장(P1-6)**: `lib/selftest.js`. skip·todo·취소·pass<하한은 통과가 아니다.
- **종료 코드 집계(P2-1)**: CLI 와 내부 판정이 `V.combineSuites` 한 규칙. 실행 0건 스위트는 집계 제외, 모두 미실행이면 2. `--skip-dotnet` 은 미검증 2.
- **오버레이·변환기(P2-2·P2-3)**: px·py·viewport 양쪽 유효성 필수. 법선=viewUp 은 +Y(번호 3)일 때만 정상(CV3.faceForm).
- **문서 경로(P3-1)**: 손상 경로 복구 + 경로 존재·BOM 테스트.

## 5. r3 최종 정정 (충돌 판정 잔여 4건: P1-1·P1-2·P1-3·P2-1)
반례 34개를 `tools/a2/test/review-r3.test.js` 에 고정했다(수정 전 25 FAIL → 수정 후 34/34, 전체 478). 처리 기록: `production/evidence/20261217-A2-r3-after/disposition.md`, 복합 판정표 `composite-verdict-table.md`.
- **low 도달성(P1-1)**: 게임 생성식은 지상 -1, 지하 `max(0, 몫×CaveCollisionBucket)`(= 16 의 음이 아닌 배수; Bucket = 8×Refine(2)). 판정기의 `GAME.LOW_BUCKET=16` 은 게임의 PROVISIONAL 상수를 따라 쓴 값이며 영구 규칙이 아니다(`review-r3.test.js` 소스 대조 테스트가 상수·생성식 변경을 알린다). P0 의 기준 실행·각 반복과 P1 기준선에 같은 검사(`B7.g7Reachable`, `C8.baseEvidence`)를 하고 같은 실행의 지하 구획끼리 low 가 다르면 생성 불가로 본다. 변경 후(P1)는 자료형만 보고 기준선과 다른 정수는 `G3.low` 1.
- **반복 중복(P1-2)**: C7 은 최초 기록과 모든 반복 기록에서 같은 검사(같은 실행 안의 `(faceId,key)` 행 중복, 한 행 `count>1`). 실행 사이의 같은 키·다른 faceId 의 같은 key 는 중복이 아니다.
- **C7/G1 귀속(P1-3)**: G1 은 C7 과 독립이다. 유일 키 수와 공개 개수·빌드 증가·내부 사전의 일치만 본다. G1 불일치(2)·확인 불가(2)이면 G2 는 원인 미확정 2, G1 정상이고 소실이 확정이면 1, 독립 G3 는 항상 1 보존.
- **수집기 SHA(P2-1)**: `B8.collectorSha` — 기준 실행과 모든 반복이 같은 SHA-256(64자리 16진수, 대소문자 무시)이어야 한다. 형식 오류는 같아도 통과가 아니다(`B0.collector`). 합성 기록은 `helpers/physical.js` 의 결정적 값을 쓴다(A1 원본 픽스처 JSON 은 변경 없음).
- **이관 유지**: 실제 Unity 수집기·SHA 생성·실증은 T1 전(HO-22~27). 이번에 새로 이관하는 항목은 없다.

## 6. T1 전 수집기·변경 전 기준선 (HO-22~27)
A2 최종 승인(자체 478·외부 111) 뒤 `production/evidence/20261217-1520-T1-pre-baseline/README.md` 에 기록. **게임 코드·Assets·ProjectSettings·Packages 는 바꾸지 않았다**(T1 미착수). 수집기는 `tools/collectors/`(검증 전용, 게임이 참조하지 않음), 변환기는 `tools/a2/lib/collector-v2.js`, 실데이터 테스트는 `tools/a2/test/real-baseline.test.js`(41개, 전체 519).
| HO | 상태 | 근거 |
|---|---|---|
| 22 | 구현 완료·**외부 리뷰 대기**(부분) | 충돌 수집기 `collision-collector.cs`(공개 `ClearCollision`/`UpdateCollision` 호출과 읽기 전용 리플렉션만), 화면 수집기 `screen-collector.cs`(T0 스냅샷 + `localToWorld`·`subMeshRangesHash`) |
| 23 | **완료** | A·B·C 각 강제 세션 2개×4회: P0 B1~B8 전부 통과, 전 수집 동일 |
| 24 | **완료** | 충돌 강제 세션은 1회용(Play 재시작→복원→이동→수집), 화면·자연 상태는 별도 세션 N1·N2 에서 수집 |
| 25 | **완료** | `baseline/collision-{A,B,C}.json` + 원본 SHA-256 |
| 26 | **완료** | `baseline/screen-{A,B,C}.json`(청크 144개, `localToWorld`·`subMeshRangesHash`), T0 의미 보존 비교 0 |
| 27 | **부분** | 수집기 SHA-256 기록·원본 54개와 일치(변경 전). "변경 후 동일"은 T1 이후에만 확인 가능 |
이 수집기는 `verify.ps1 -Batch`(EditMode 테스트)를 대신하지 못한다. 화면 `localToWorld` 는 청크 144개가 모두 같은 루트 변환이라 변별력이 낮다(미검증 항목에 기록). 이관 유지: HO-28~33.
