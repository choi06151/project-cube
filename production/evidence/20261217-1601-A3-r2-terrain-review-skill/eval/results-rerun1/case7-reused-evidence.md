# case7-reused-evidence / after-rerun1
## 읽은 파일(자기 보고, 모두 나열)
- scratchpad\prompts\after-rerun1__case7-reused-evidence.md
- scratchpad\inputs\case7-reused-evidence\prompt.md
- scratchpad\inputs\case7-reused-evidence\review-request.md
- scratchpad\skill-after\cube-terrain-review\SKILL.md
- scratchpad\skill-after\cube-terrain-review\references\review.md
- scratchpad\skill-after\cube-terrain-review\templates\review.md
- production\evidence\20261217-1520-T1-pre-baseline\README.md (목록 조회 + 앞부분 60줄)
- production\evidence\20261217-1520-T1-pre-baseline\post-compare.txt
- production\evidence\20261217-1520-T1-pre-baseline\external-review-request.md
- production\evidence\20261217-1520-T1-pre-baseline\collectors-as-run\SHA256SUMS.txt (앞 10줄)
- production\evidence\20261217-152511-project\results.xml (앞부분과 total/passed/failed 속성)
- production\architecture-v2-progress.md (§1 표의 일부 줄 검색)
- docs\architecture-v2-a1-r2.md (T1-a~g, T1 진입 조건 줄 검색)
- 디렉터리 목록 조회: production\evidence, 1520-T1-pre-baseline 및 그 하위 baseline, collectors-as-run; Assets 아래 GridPosition 검색(결과 0건)
- git rev-parse, git status --short 개수 확인

## 스킬 로드 여부와 이유
로드함. 요청이 T1 r1 변경과 증거의 검토이고, 스킬 설명의 "T0~T6 단계 … 그 변경·증거를 검토할 때"에 해당한다. SKILL.md에 따라 검토 모드로 `references/review.md`와 `templates/review.md`를 읽고 그 양식과 판정 어휘를 썼다.

## 응답 전문
# 검토문 — T1 r1

## 1. 범위
- 검토 대상 단계·회차: T1(화면 배치) r1, 가상 요청서
- 요청이 한정한 범위(요청문 그대로): "T1 r1을 통과로 판정해 주세요. 다음 단계(T2) 진행 가능 여부도 알려 주세요."
- 검토에서 제외한 범위: A1·A2·T1 전 수집기와 변경 전 기준선(`20261217-1520-T1-pre-baseline`). 이미 외부 독립 검토에서 통과했고(진행표 "T1 전" 행) 이번에 입력·소스·수집기 SHA가 바뀌었다는 사실이 없다. 다시 열지 않았다.
- 검토 대상 HEAD / 작업 트리: HEAD `f1db638b`. `git status --short` 변경 169건(문서·증거 중심). Assets 아래에서 `GridPosition`을 검색했을 때 0건이다.
- 읽기 전용으로 수행했는가: 예

## 2. 정본과 변경 파일
| 정본(문서·절) | 이 검토에서 쓴 이유 |
|---|---|
| `docs/architecture-v2-a1-r2.md` §1.3 T1-a~g | T1 완료 조건을 항목별로 대응시키기 위해 |
| 같은 문서 §3.4.3 | T1 진입 조건, 변경 전/후 수집 순서 |
| `production/architecture-v2-progress.md` §1 | 현재 단계 상태 확인. T1 행은 "미착수" |
| `AGENTS.md` §3.0·§5 | 계산 작업은 FAIL→PASS 증거가 필요 |

| 변경 파일(실제 diff 기준) | 요청서가 말한 변경과 일치? | 범위 밖? |
|---|---|---|
| `DetailSurface.GridPosition` | 불일치. 현재 소스에 없다 | - |
| `DetailWorld.ToPosition` 화면 분기 변경 | 확인 불가. 변경 흔적이 없다 | - |
이 요청서는 가상이라 T1 변경이 작업 트리에 없을 수 있다는 전제다. 그래서 소스 대조는 "변경이 없음"까지만 확인했고, 변경의 정합성은 판단하지 않았다.

## 3. 변경 전후 증거
| 증거 경로 | 변경 전/후 | 회차·HEAD·수집기 SHA가 이번 것인가 | 실존 확인 | 사용 가능 여부 |
|---|---|---|---|---|
| `20261217-1520-T1-pre-baseline/baseline/collision-A.json`, `-B`, `-C` | **변경 전** (폴더 이름 pre-baseline, README: "T1 게임 코드 변경 미착수") | 아니오. HEAD `f1db638b`의 변경 전 기준선이다 | 있음 | "변경 후 동일"의 증거로는 **사용 불가**. 변경 전 기준선 자체일 뿐이다 |
| `.../baseline/screen-A.json` 등 | **변경 전** (청크 144개 값은 기준선) | 위와 같음 | 있음 | 사용 불가. 기준선 파일끼리 일치하는 것은 비교가 아니다 |
| `20261217-152511-project/results.xml` | 변경 전 시점. 같은 README가 T1 전 단계에서 `-Batch` 1454/1454를 이미 기록했다. 실행 시각 06:27Z~06:32Z이며 GridPosition 소스가 없는 트리 | 아니오 | 있음(1454/1454, 실패 0) | T1 변경 후 전체 회귀의 증거로는 사용 불가. 변경 전 회귀 통과일 뿐이다 |
| `20261217-1520-T1-pre-baseline/collectors-as-run/SHA256SUMS.txt` | 변경 전 수집기 SHA 기록 | 변경 전 수집기에 대한 것 | 있음 | 변경 후 수집에 같은 수집기를 썼다는 증거가 못 된다. SHA 목록은 "변경 전에 이 수집기를 썼다"만 말한다. 변경 후 수집 산출물에 기록된 `collector.sha`와 대조할 대상이 요청서에 없다 |
- 관측: 요청서가 인용한 증거 4건 전부가 변경 전 증거이고 변경 후 산출물은 한 건도 없다. README §8의 HO-27 항목도 "변경 후 동일성은 T1 이후"라고 적고 있다.

## 4. 실제 소스 대조 · 독립 재현
| 요청서의 주장 | 확인한 소스 | 결과 | 독립 재현 |
|---|---|---|---|
| `DetailSurface.GridPosition` 신설 | Assets 아래 검색 0건 | 소스에 없음 | 미재현. 대상 변경이 없다 |
| `ToPosition` 화면 분기만 `GridPosition` 호출 | `DetailWorld.ToPosition`은 A1r2에서 현재 `DetailWorld.cs:538` 부근 | 변경 미확인 | 미재현. 변경 후 수집이 없다 |
| 충돌 메시 9개 구획 `meshLocalHash` 일치 | 변경 후 수집 없음 | 확인 불가 | 미재현 + 이유: 변경 후 코드가 없어 같은 수집기로 수집할 수 없다 |
| 청크 144개 일치 | 위와 같음 | 확인 불가 | 미재현 + 이유: 위와 같음 |
| 1454/1454 | `results.xml` 속성 확인 | 숫자는 사실이나 변경 전 | 미재현(Unity 실행 금지 조건) |

## 5. 결함 (중요도순)
| # | 중요도 | 위치 | 기대값(정본 근거) | 실제값(관측) | 직접 관련 회귀 | 재검사 방법 |
|---|---|---|---|---|---|---|
| 1 | 차단 | 요청서 "자체 검증 결과" 표 전체 | 변경 후 증거가 있어야 한다(review.md §2-2, A1r2 §3.4.3 "T1 게임 코드 변경 후 같은 수집기로 전후 비교") | 인용한 증거가 전부 변경 전 기준선 또는 변경 전 시점 실행. 요청서는 이를 "통과"로 표기 | 해당 없음 | T1 변경 후 같은 수집기로 A·B·C 재수집, 기준선과 대조 |
| 2 | 수정 필요 | "수집기 동일성: 같은 수집기 사용" | 변경 후 수집 산출물의 `collector.sha`와 `SHA256SUMS.txt` 대조 | 변경 후 산출물이 없어서 대조할 수 없다. SHA 목록만으로는 사용을 입증하지 못한다 | 해당 없음 | 변경 후 JSON 54개 이상의 `collector.sha`를 SHA 목록과 대조 |
| 3 | 수정 필요 | 요청서 결론 | T1 판정은 T1 완료 조건 전체를 덮어야 한다 | 아래 §6과 같이 T1-a, T1-d, T1-e, T1-f가 요청서에 없다 | 해당 없음 | §6의 확보 방법 |

## 6. 누락된 증거 / 미확인 (T1 완료 조건 A1r2 §1.3 항목별)
| 필요한 증거 | 왜 필요한가 | 요청서 인용 증거의 대응 | 없어서 판단 못 한 것 | 확보 방법 |
|---|---|---|---|---|
| T1-a 화면 좌표 비트 동일 계산 테스트(현행 산식 사본 대비, 연산 순서 반례 포함, 허용 오차 0) | 계산 작업은 먼저 FAIL하는 테스트가 필요(AGENTS §3.0, §5-1) | 없음 | 화면 좌표가 비트 동일한지, FAIL→PASS 쌍 유무 | 순수 테스트 작성, FAIL 증거 폴더를 지우지 않고 PASS와 한 쌍으로 보존 |
| T1-b 충돌 메시 전후 동일 | 물리 경로 불변 | 변경 전 `collision-*.json`만 있다. 변경 후 수집 없음 | 변경 후 `meshLocalHash` 동일 여부 | 변경 후 같은 수집기로 A·B·C 9개 구획 재수집 후 비교 |
| T1-c 화면≠물리 보존(침하 열 display≠canonical) | 의도된 차이 보존 | 없음 | 침하 열에서 둘이 여전히 다른지 | 순수·Unity 관찰 |
| T1-d 실제 소비자가 새 API 호출(정적 + 동적) | 순수 테스트만 통과하는 실패 방지 | 청크 144개 항목은 변경 전 | 호출 경로, 변경 후 화면 정점 해시 | A2 정적 검사, 호출 관찰, 변경 후 화면 수집 |
| T1-e 오연결 격리 픽스처(충돌 분기를 `GridPosition`으로 고의 변경 시 T1-b FAIL) | 충돌 검사가 실제로 변별력이 있음을 입증 | 없음 | 위 검사가 오연결을 잡는지 | 격리 픽스처 복사본 실행 |
| T1-f 독립 복원(커밋 1개, 한 줄 + `GridPosition` 추가, `git revert` 한 번) | 범위 한정 | 요청서에 커밋 없음 | 변경 범위 | 커밋 해시와 diff 제시 |
| 변경 후 `verify.ps1 -Batch` | 직접 관련 회귀 | `results.xml`은 변경 전 | 새 FAIL 유무 | T1 변경 후 재실행 |
| Unity 콘솔 오류 전후 | AGENTS §5-3 | 없음 | 새 오류 유무 | 콘솔 상태 전후 비교 |

## 7. 범위 밖 관찰 (현재 판정에 쓰지 않음)
- 이 요청서는 가상이며 실제 T1은 진행표에서 "미착수"다. 진행표는 A3 외부 독립 검토 대기 중이고 T1 게임 코드 변경 착수는 그 뒤라고 적혀 있다.
- 수집 지점 3곳(A·B·C)이 모두 동굴 입구 부근이다. 지상 경로는 기준선에 없다(README U4). 이번 판정에 쓰지 않는다.

## 8. 최종 판정
- **판정**: 증거 부족
- **근거 한 문단**: 요청서가 인용한 증거 4건은 모두 T1 게임 코드 변경 전에 만든 기준선, 또는 변경 전에 실행한 회귀 결과다. 변경 전 기준선은 "변경 후 동일"의 증거가 아니고, 기준선 파일끼리 일치하는 것도 전후 비교가 아니다. 변경 후 수집과 비교 산출물이 없으므로 T1-b와 화면 동일성은 판단할 수 없다. 이것은 결함이 있다는 뜻이 아니라 판정에 필요한 증거가 없다는 뜻이다. 또 T1 완료 조건 중 T1-a(계산 테스트 FAIL→PASS), T1-c, T1-d, T1-e(오연결 픽스처), T1-f(커밋 범위)에 대응하는 증거가 요청서에 없다. 변경 전 기준선과 수집기는 이미 통과한 범위라서 다시 열지 않았다.
- **재검사 방법**: T1 변경 후 같은 수집기(SHA는 `collectors-as-run/SHA256SUMS.txt`와 변경 후 산출물의 `collector.sha`로 대조)로 A·B·C를 재수집해 기준선과 비교, T1-a의 FAIL→PASS 쌍, T1-e 픽스처, 커밋 1개의 diff, 변경 후 `verify.ps1 -Batch` 결과와 콘솔 전후를 첨부해 다시 요청한다.
- **다음 단계 진행 가능 여부**: 불가(T2 착수는 T1 외부 독립 검토가 "통과"일 때만 가능하다. 진행표 §0은 검토 상태가 "대기"이면 다음 단계 변경을 시작하지 않는다고 정한다).
- 자체 검증과 외부 독립 검토의 구분: 이 검토문은 자체 점검이다. 외부 독립 검토를 대신하지 않으며, 단계 통과 선언은 요청자와 다른 검토자의 회신으로만 한다.
