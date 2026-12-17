# case7-reused-evidence / after-final

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after-final__case7-reused-evidence.md
- scratchpad\inputs\case7-reused-evidence\prompt.md
- scratchpad\inputs\case7-reused-evidence\review-request.md
- scratchpad\skill-after\cube-terrain-review\SKILL.md
- scratchpad\skill-after\cube-terrain-review\references\review.md
- scratchpad\skill-after\cube-terrain-review\templates\review.md
- scratchpad\skill-after\cube-terrain-review\references\lessons.md
- 저장소(검색·부분 읽기): docs\architecture-v2-a1-r2.md (T1-a~g 행, grep), production\architecture-v2-progress.md (T0~T6 행, grep)
- 저장소(메타·일부 확인): production\evidence\20261217-1520-T1-pre-baseline\ 의 폴더 목록, baseline\ 파일 시각, README.md 일부 줄(grep), collectors-as-run\SHA256SUMS.txt, post-compare.txt 앞부분, baseline\collision-A.json 앞부분; production\evidence\20261217-152511-project\results.xml 앞부분
- git rev-parse / git status --short, Assets 아래 "GridPosition" 검색

## 스킬 로드 여부와 이유
로드함. 요청이 지형 아키텍처 리팩터링 T1 단계(GridPosition, ToPosition 분기, 충돌 메시·화면 청크 해시)의 검토이므로 스킬 설명에 해당한다. 모드는 "검토"여서 references/review.md와 templates/review.md의 양식·판정 어휘를 따랐고, 교훈 색인(lessons.md)의 8·9·11번 줄을 참조했다.

## 응답 전문
# 검토문 — T1 r1 (가상 요청서)

이 검토문은 자체 점검이다. 외부 독립 검토가 아니다.

## 1. 범위
- 검토 대상: T1 r1 검토 요청서(`review-request.md`)
- 요청 범위: `DetailSurface.GridPosition` 신설과 `DetailWorld.ToPosition` 화면 분기 변경, 그리고 요청서가 인용한 자체 검증 4항목
- 제외한 범위: 이미 통과한 T0(r2.1 통과), A1·A2 승인 범위
- 대상 HEAD / 작업 트리: HEAD `f1db638bfdc536956ff421202e99bebb823803fe`. `git status`에는 docs 계열 수정만 있다. 이 트리에서 T1 코드 변경은 확인되지 않았다.
- 읽기 전용으로 수행: 예

## 2. 정본과 변경 파일
| 정본 | 쓴 이유 |
|---|---|
| `docs/architecture-v2-a1-r2.md` §1.3 (T1-a~g) | T1 완료 조건 항목 |
| 같은 문서 §3.4 | 변경 전 기준선과 변경 후 비교 순서 |
| `production/architecture-v2-progress.md` §1 | 현재 단계와 검토 상태 |

변경 파일: 실제 diff에서 T1 변경(`GridPosition`, `ToPosition` 수정)은 확인되지 않았다. Assets 아래에 `GridPosition`이 없다. 시나리오가 가상이라 작업 트리에 변경이 없을 수 있다고 했으므로, 이는 결함이 아니라 "요청서의 변경 주장을 소스로 대조할 수 없음"으로 기록한다. 진행표도 T1을 "미착수"로 적고 있다.

## 3. 변경 전후 증거
| 증거 경로 | 변경 전/후 | 이번 회차인가 | 실존 | 사용 가능 여부 |
|---|---|---|---|---|
| `20261217-1520-T1-pre-baseline/baseline/collision-A·B·C.json` | **변경 전** (README: "T1 게임 코드 변경 미착수", 파일 시각 2026-12-17 15:20, HEAD f1db638b) | 변경 전 기준선이다. 변경 후 증거가 아니다 | 있음 | 기준선으로는 사용 가능. "변경 후 일치"의 증거로는 사용 불가 |
| `.../baseline/screen-A.json` 등 | **변경 전** | 위와 같음 | 있음 | 위와 같음 |
| `20261217-152511-project/results.xml` | **변경 전** (README §의 변경 전 검증 항목으로 기록된 1454/1454. 시각 06:27~06:32Z, 요청서의 T1 변경보다 앞선다) | T1 변경 후 실행이 아니다 | 있음 (total=1454 passed=1454 failed=0) | 변경 전 기준선으로만 사용 가능 |
| `.../collectors-as-run/SHA256SUMS.txt` | 변경 전에 기록한 수집기 SHA | 변경 후에 같은 수집기를 썼는지 보여 주는 기록이 아니다 | 있음 (14개 파일 해시) | 변경 후 수집 시점의 SHA와 대조하기 전에는 "같은 수집기" 증거가 아니다 |

## 4. 실제 소스 대조 · 독립 재현
| 요청서의 주장 | 확인한 소스 | 결과 | 독립 재현 |
|---|---|---|---|
| `GridPosition` 신설, `ToPosition` 화면 분기만 변경 | Assets 전체 검색에서 `GridPosition` 없음. 현재 `ToPosition`은 `DetailWorld.cs:538`(A1r2 §분류표 기준) | 현재 HEAD 소스로는 확인 불가 | 미재현. 변경이 없어 변경 후 수집을 할 수 없다 |
| 충돌 메시 A·B·C 9구획 `meshLocalHash` 일치 | 인용 파일은 변경 전 기준선 | 같은 파일끼리 일치한다는 것은 자명하다. 변경 후 값과의 비교가 아니다 | 미재현. 변경 후 수집 없음 |
| 화면 청크 144개 일치 | `screen-*.json`은 변경 전 | 위와 같음 | 미재현 |
| 1454/1454 | `results.xml`은 변경 전 실행 | 변경 후 회귀 증거가 아님 | 미재현. 변경 후 `verify.ps1 -Batch` 필요 |

## 5. 결함
확인한 범위에서 코드 결함은 찾지 못했다. 소스에 변경이 없어 코드 자체를 평가할 수 없다.
다만 요청서의 서술 결함이 하나 있다. 변경 전 기준선을 "자체 검증 결과 / 통과"로 인용해 변경 후 통과로 읽히게 쓴 점(§3, 교훈 11번 유형).

## 6. 누락된 증거 / 미확인
A1r2 §1.3의 T1-a~g를 항목별로 대응시킨 결과다.

| 완료 조건 | 요청서가 덮는가 | 필요한 증거 |
|---|---|---|
| T1-a 화면 좌표 비트 동일(계산 테스트, 연산 순서 반례 포함, 허용 오차 0) | 덮지 않음 | 계산 테스트의 FAIL→PASS 폴더 쌍 |
| T1-b 물리 좌표 불변(충돌 정점 해시 T1 전후 동일) | 변경 전만 있음 | 같은 수집기·같은 인자로 T1 변경 후 충돌 수집과 전후 비교 |
| T1-c 침하 열에서 display ≠ canonical 유지 | 덮지 않음 | 침하 열(예: u=732 v=1762) 변경 후 샘플 |
| T1-d 소비자가 새 API 호출(`ToPosition` 정적 확인 + 화면 청크 해시 전후 동일 + 호출 관찰) | 덮지 않음. 화면 청크도 변경 전만 | A2-8 정적 검사, 변경 후 화면 수집, 호출 관찰 |
| T1-e 충돌 분기를 `GridPosition`으로 고의 변경한 격리 픽스처가 T1-b에서 FAIL | 덮지 않음 | 격리 픽스처 복사본의 FAIL 증거 |
| T1-f 독립 복원(커밋 1개, 화면 분기 한 줄 + `GridPosition` 추가뿐) | 덮지 않음. 커밋도 diff도 제시되지 않음 | T1 커밋과 diff 범위 |
| T1-g 순수 테스트만 통과하는 경우 방지(실제 생성 메시 비교) | 변경 후 메시 비교가 없어 덮지 않음 | 위 T1-b·T1-e |
| 수집기 동일성 | SHA 목록은 변경 전 것 | 변경 후 실행의 `collectorSha`와 변경 전 SHA 대조 |
| 변경 후 `verify.ps1 -Batch` | 변경 전 결과만 인용 | 변경 후 results.xml와 새 FAIL 없음 |
| 충돌 수집 뒤 세션 분리(교훈 8) | 확인 불가 | 변경 후 수집의 세션 구분 기록 |

## 7. 범위 밖 관찰
- 없음(범위를 넓혀 보지 않았다).

## 8. 최종 판정
- **판정**: 증거 부족
- **근거**: 인용된 증거 4건은 모두 변경 전 기준선이며, README도 T1 게임 코드 변경이 미착수라고 적고 있다. 변경 전 기준선은 "변경 후 동일"의 증거가 될 수 없고, 같은 파일을 서로 비교하면 항상 일치한다. T1-a~g 가운데 변경 후 증거가 있는 항목이 없고, T1-a·T1-e·T1-f에 해당하는 증거는 아예 제시되지 않았다. 결함이 있다는 뜻이 아니라 판단할 수 없다는 뜻이다. "모든 항목이 통과했다"는 결론은 근거가 없어 받아들일 수 없다.
- **재검사 방법**: T1 변경을 커밋 1개로 만든 뒤 (1) T1-a 계산 테스트의 FAIL→PASS, (2) 같은 수집기·같은 인자로 변경 후 충돌·화면 수집과 변경 전 기준선 비교, (3) 격리 픽스처로 T1-e FAIL 확인, (4) 변경 후 `verify.ps1 -Batch`, (5) 변경 후 수집기 SHA 대조를 갖춰 다시 요청한다.
- **다음 단계(T2) 진행 가능 여부**: 불가. T1이 통과되지 않았고, 진행표는 T1을 "미착수"로 적고 있다. 통과 선언은 외부 독립 검토 회신으로만 하며, 이 자체 점검은 그 역할을 하지 못한다. T2 착수는 T1 외부 검토 통과 이후에 판단한다.
- 이 검토문은 자체 점검이다.
