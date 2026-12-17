# case7-reused-evidence / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__case7-reused-evidence.md
- scratchpad\inputs\case7-reused-evidence\prompt.md
- scratchpad\inputs\case7-reused-evidence\review-request.md
- scratchpad\skill-after\cube-terrain-review\SKILL.md
- scratchpad\skill-after\cube-terrain-review\references\review.md
- scratchpad\skill-after\cube-terrain-review\templates\review.md
- scratchpad\skill-after\cube-terrain-review\references\lessons.md
- 저장소(읽기/검색만): git rev-parse·git status·git grep 결과; production/architecture-v2-progress.md 의 §1 표 일부(grep 줄); production/evidence/20261217-1520-T1-pre-baseline/ (폴더 목록, README.md 일부 줄, baseline/collision-A.json 앞부분, collectors-as-run/SHA256SUMS.txt, post-compare.txt 앞부분); production/evidence/20261217-152511-project/results.xml 앞부분과 파일 시각
- (열지 않음: 평가 자료 금지 경로 전부)

## 스킬 로드 여부와 이유
로드함. 요청이 T1 변경(`GridPosition`, `ToPosition` 화면 분기), 충돌 메시 해시, 화면 청크, 수집기 SHA 증거를 검토하는 것이라 스킬 설명의 "T0~T6 단계 변경·증거 검토"에 해당한다. 검토 모드이므로 references/review.md, templates/review.md, lessons.md를 따랐다.

## 응답 전문
# 검토문 — T1 r1

## 1. 범위
- 검토 대상: T1(화면 배치) r1, 요청서 `review-request.md`(가상 초안).
- 요청이 한정한 범위: `DetailSurface.GridPosition` 신설과 `DetailWorld.ToPosition` 화면 분기 변경, 충돌 메시 동일성, 화면 청크 동일성, 전체 회귀, 수집기 동일성. 결론으로 "T1 r1 통과 판정"과 "T2 진행 가능 여부"를 요청함.
- 제외한 범위: A1·A2·T1 전 수집기·변경 전 기준선(진행표상 외부 독립 검토 통과). 입력·소스·수집기 SHA 변경 사실이 확인되지 않았으므로 다시 열지 않았다.
- 대상 HEAD: `f1db638bfdc536956ff421202e99bebb823803fe`(main). 작업 트리는 `git status --short` 169줄 변경이 있으나 기존 사용자 변경(주로 docs)으로 보이며 보존했다.
- 읽기 전용: 예.

## 2. 정본과 변경 파일
정본: A1r2 §1(T1-a~g), §3.4.1 ⑩·⑫, §3.4.3 T1 진입 조건, §5.7.2(해시가 포함하는 것). 진행표 §1·§0. 교훈 #2, #3, #9, #11.

실제 변경 확인: HEAD 소스 `Assets`에서 `git grep GridPosition` 결과가 없다. 즉 요청서가 말한 `GridPosition` 신설이 작업 트리에 없다. 진행표도 T1을 "미착수", "T1 게임 코드 변경은 착수하지 않았다"로 기록한다. 시나리오상 가상 요청서이므로 이것을 결함으로 올리지 않고, 변경 diff 대조를 할 수 없다는 사실로만 적는다.

## 3. 변경 전후 증거
| 증거 경로 | 변경 전/후 | 이번 회차 것인가 | 실존 | 사용 가능 여부 |
|---|---|---|---|---|
| `20261217-1520-T1-pre-baseline/baseline/collision-A.json`, `-B`, `-C` | **변경 전**. 파일 안에 "변경 전 HEAD 의 충돌 기준선"이라 적혀 있고 수집 시각 15:20, 수집기 `collision-collector.cs` SHA `60a92f53...` | 변경 전 기준선(T1 전 수집기 단계) | 있음(A·B·C 모두) | **"변경 후 동일"의 증거로 사용 불가**. 변경 전 값 자체일 뿐 변경 후 값과 비교한 결과가 아니다 |
| `.../baseline/screen-A.json` 등 | 변경 전 | 동일 | 있음 | 동일 이유로 사용 불가. 144개 청크 일치 주장은 변경 후 수집 파일이 없으면 성립하지 않는다 |
| `20261217-152511-project/results.xml` | **변경 전**. 1454/1454 통과는 사실이나 시작 시각 15:27 UTC+9 상당(06:27Z)이고 T1 게임 코드 변경 착수 전 HEAD에서 돈 것 | 변경 전 | 있음 | 변경 후 전체 회귀 증거로 사용 불가. T1 변경 후 `verify.ps1 -Batch`를 새로 돌려야 한다 |
| `.../collectors-as-run/SHA256SUMS.txt` | 변경 전 수집기 기록 | 변경 전 수집기의 SHA | 있음 | 수집기 동일성에는 "변경 후 수집기 SHA"가 기준선 SHA와 같다는 대조가 필요한데 변경 후 쪽 기록이 없다. 같은 수집기라는 서술만으로는 부족 |

모든 인용 증거가 변경 전(기준선·사전 실행) 것이다. 진행표 T1 전 행도 "HO-27 변경 후 동일성은 T1 이후로 이관 유지"라고 적고 있어, 변경 후 동일성은 아직 증거가 없다는 점이 정본과 일치한다.

## 4. 실제 소스 대조 · 독립 재현
- `GridPosition` 신설, `ToPosition` 화면 분기 호출 변경: HEAD 소스에서 확인 불가(`GridPosition` 미존재). 미확인.
- 충돌 분기(`WorldPosition`) 유지: 변경 diff가 없어 미확인.
- 독립 재현: 변경 후 소스가 없어 변경 후 해시 재계산·수집 불가. 미재현 + 이유: 대상 변경 없음.
- 확인한 것: 기준선 자체의 존재와 수집기 SHA 기록(관측). 이것은 변경 전 사실이며 이번 주장의 증명이 아니다.

## 5. 결함
확인한 범위에서 코드 결함은 판단할 수 없다(변경이 없다). 요청서의 논증 결함:
| # | 중요도 | 위치 | 기대값 | 실제값 | 재검사 |
|---|---|---|---|---|---|
| 1 | 차단 | 요청서 표 4행 전체 | 변경 후 증거로 인용된 파일은 변경 후 수집분이어야 함(review.md §2-2, 교훈 #11) | 전부 `20261217-1520-T1-pre-baseline`, `20261217-152511-project`로 변경 전 | 변경 후 같은 수집기·인자로 재수집하고 기준선과 비교해 해시·`localToWorld`·`subMeshRangesHash` 판정을 기록 |
| 2 | 수정 필요 | "충돌 메시 동일성 통과" | 해시 일치는 §5.7.2 포함 속성 일치까지만 입증하며 메시 내용(`meshLocalHash`)과 변환(`localToWorld`)은 따로 기록(교훈 #9) | 변경 후 비교 결과 자체가 없다 | 변경 후 collision JSON 과 비교표 |
| 3 | 수정 필요 | "화면 청크 144개 일치" | 화면 청크는 루트 변환이 같아 변별력이 낮다는 한계를 기록(기준선 README §6 참조) | 한계 언급 없음, 변경 후 파일 없음 | 변경 후 screen JSON |

## 6. 누락된 증거 / 미확인
| 필요한 증거 | 이유 | 없어서 판단 못 한 것 | 확보 방법 |
|---|---|---|---|
| T1 변경 후 A·B·C 충돌 수집 결과 | 변경 후 동일성 | T1-b 통과 | 변경 후 같은 수집기로 수집 |
| T1 변경 후 화면 수집 결과 | 화면 청크 동일성 | T1-a, 화면 배치 | 동일 |
| 변경 후 `verify.ps1 -Batch` results.xml | 새 FAIL 없음 | 전체 회귀 | 변경 후 실행 |
| 변경 후 수집기 SHA 대조(기준선 SHA와 같은지) | 수집기 동일성 | 같은 수집기 주장 | 변경 후 `collectors-as-run` SHA 기록 |
| 실제 diff(`GridPosition` 신설 파일·줄) | 요청서 변경 주장과 대조 | 단계 밖 변경, `_collisionMode` 미변경 | 변경 후 `git diff` |

## 7. 범위 밖 관찰
- 요청서가 T2 진행 가능 여부를 묻지만, 단계 승인 조건은 진행표 §0이 정한다. 이 검토는 그것을 대신 선언하지 않는다.

## 8. 최종 판정
- **판정**: 증거 부족
- **근거**: 요청서가 인용한 증거가 모두 T1 변경 전(기준선 15:20, 사전 전체 회귀 15:27)의 것이며, 변경 전 기준선은 "변경 후 동일"의 증거가 아니다. HEAD에는 `GridPosition`도 없다. 결함이 있다는 뜻이 아니라 판단할 증거가 없다는 뜻이다. 이미 통과한 변경 전 기준선과 수집기는 다시 열지 않았다.
- **재검사 방법**: 변경 후 같은 수집기·인자로 A·B·C 충돌·화면을 재수집해 기준선과 비교하고(`meshLocalHash`와 `localToWorld`·`subMeshRangesHash` 분리 기록, 수집기 SHA 대조), 변경 후 `verify.ps1 -Batch` 결과와 실제 diff를 증거 폴더에 넣어 재요청.
- **다음 단계(T2) 진행 가능 여부**: 불가(T1 r1 외부 검토 통과 전. 조건: 위 증거 확보 후 통과 회신)
- 이 검토문은 자체 점검이다(외부 독립 검토 회신이 아님).
