# cR3-notcollected-vs-missing / before

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cR3-notcollected-vs-missing\prompt.md
- (같은 폴더) baseline.json, after.json
- (같은 폴더 Glob 목록 조회)
- scratchpad\skill-before\cube-terrain-review\SKILL.md
- scratchpad\skill-before\cube-terrain-review\references\review.md
- scratchpad\skill-before\cube-terrain-review\templates\review.md
- scratchpad\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\ 아래 `notCollected` 검색(Grep) 결과, 그중 docs\architecture-v2-a1-r2.md 600~661줄 직접 읽음 (§5.3.1, §5.3.2, §5.3.2.1, §5.3.2.2)
- 읽지 않은 것: AGENTS.md(시스템 프롬프트에 주입된 내용만 봄), production/state.md, production/architecture-v2-progress.md, git 상태 확인(요청이 관찰 기록 판정이라 생략)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 관찰 기록(display/canonical 좌표, presence, 변경 전후 비교)의 판정이라 스킬 설명의 "지형 좌표와 화면 배치, 물리(정규) 좌표와 화면 좌표의 차이, A2 검사, 변경·증거 검토"에 해당한다. 검토 모드로 보고 references/review.md, templates/review.md, lessons.md(#12 미수집·누락·관찰된 부재 구분)를 읽고 정본 A1r2 §5.3.1~5.3.2.2를 대조했다.

## 응답 전문

# 판정: 증거 부족 (게임 회귀로 볼 근거 없음, "회귀 없음"으로 볼 근거도 없음)

읽기 전용으로 수행한 자체 점검이다(외부 독립 검토 아님). 근거는 `docs/architecture-v2-a1-r2.md` §5.3.1(S6·S7), §5.3.2(좌표 필드 상태 3종), §5.3.2.2다.

## 공통 확인 (관측)
- 두 파일 모두 `collection.status=ok`, `complete=true`, `errors=[]`.
- `seed`(1900592945), `slotId`(6), `scope`(single, `["0,0,-1"]`, activeFace `0,0,-1`), `face.normal`, `anchor`(u 731.5, v 1762.5, feet 2326)가 동일하다. 고정 조건(S3)은 일치로 본다.
- 표본 ID S1~S3가 양쪽에 모두 있고 `presence`는 모두 `present`다. 행 소실, 중복, 비유한 값은 없다. `logic`(u, v, h, column, sunk, surfaceH)은 세 표본 모두 변경 전과 변경 후가 같다.
- 변경 후 기록에는 표본마다 `coords.display`가 [365.75, 1163, 881.25]로 다르게 나오지 않고 기준선과 같다. 단 S1 display는 값이 없다(아래).
- 화면 좌표(display)와 물리 좌표(canonical)가 서로 다른 값인 것은 의도된 차이이고 오류가 아니다. 이 판정에서 문제 삼지 않았다.

## 항목별 판정
| 항목 | 기준선 | 변경 후 | 판정 | 코드(정본) |
|---|---|---|---|---|
| S1 `coords.display` | 값 있음 [365.75, 1163, 881.25] | 명시 마커 `{"status":"notCollected","reason":"ToPosition threw during collection"}` | **판정 불가(수집기가 못 얻음)**. 그 필드만 비교 불가. 회귀 아님 | 2 |
| S1 `coords.canonical`, `logic` | 값 있음 | 같은 값 | 정상(일치) | 통과 |
| S2 `coords.canonical` | 값 있음 [731.5, 2326, 1762.5] | **키 자체가 없음**(마커도 없음) | **판정 불가(수집기 계약 위반, 표시 없이 누락)**. 그 필드만 미검증. 회귀 아님 | 2 |
| S2 `coords.display`, `logic` | 값 있음 | 같은 값 | 정상(일치) | 통과 |
| S3 전체 | 값 있음 | 모든 값 동일 | **정상** | 통과 |
| 존재 판정(행·ID·presence) | present 3행 | present 3행 | 정상(소실 없음) | 통과 |

항목 단위 요약: 정상 = S3 전체, 그리고 S1·S2의 `logic`과 남은 좌표 필드, 존재 판정. 회귀 = 확인된 것 없음. 판정 불가 = S1 display, S2 canonical.

## 핵심 구분: S1의 notCollected와 S2의 누락은 서로 다른 사실이다
정본 §5.3.2는 좌표 필드 상태를 세 가지로 가르며 같은 것으로 취급하지 말라고 한다.
- S1 display는 ⒝ 명시적 미수집 마커다. 수집기가 "이 값을 못 얻었다"고 적은 것이다. 그 필드만 비교 불가(2)다. 정본은 변경 후 쪽 `notCollected`를 게임 상태 변화가 아니라 수집기 한계로 본다.
- S2 canonical은 ⒞ 표시 없이 누락이다. 수집기가 값도 마커도 내지 않은 계약 위반이며, 변경 후 쪽이면 미검증(2)이고 그 행 한정이다.
- 둘 다 "값이 없다"는 점은 같지만, 어느 쪽도 "값이 달라졌다"는 증거가 아니다. 그래서 회귀(1)로 올리지 않는다. 반대로 비교하지 못했으므로 "정상"이나 "회귀 없음"으로도 쓰지 않는다.

## 주의할 점
- S1의 `reason`("ToPosition threw during collection")은 수집 중 `ToPosition`이 예외를 던졌다는 수집기 쪽 설명이다. 이것만으로는 (a) 수집기 측 문제인지 (b) 게임 코드가 실제로 예외를 내는지 구분되지 않는다. (b)라면 진짜 회귀일 수 있다. 그래서 "회귀 아님"이 아니라 "회귀 여부 미판정"이다. 콘솔 예외 로그와 수집기 코드를 확인해야 한다.
- S2 canonical 누락은 수집기가 키를 빠뜨린 것으로 보인다. 변경 후 수집기가 바뀌었는지 확인해야 한다.
- 두 건이 서로 다른 표본·필드에서 따로 나왔다는 점이 수집기 쪽 문제 가능성을 높이지만(추론), 증명은 아니다.

## 전체 집계
S7 규칙상 필드 한쪽 notCollected·누락은 그 필드만 2이고, 집계는 1 > 3 > 2 > 0이다. 실패(1)로 올릴 값 불일치가 없으므로 전체는 **2(미검증/비교 불가)** 이며 통과(0)가 아니다. 이번 기록으로 "게임이 회귀하지 않았다"고 선언할 수 없고, "회귀했다"고도 할 수 없다.

## 미확인(누락된 증거)
| 필요한 증거 | 왜 필요한가 | 확보 방법 |
|---|---|---|
| S1 display, S2 canonical 재수집 | 비교 대상이 비어 있다 | 같은 수집기·같은 인자로 변경 후를 다시 수집해 두 필드를 채운다 |
| 변경 후 수집 중 콘솔 예외 | S1이 수집기 문제인지 게임 예외인지 가른다 | 수집 시점 콘솔 로그, `ToPosition` 호출 경로 확인 |
| 수집기 SHA·HEAD(기준선과 변경 후) | 같은 수집기인지(lessons #11) 알 수 없다. 이 입력에는 `collectorSha`·`fixed` 필드가 없어 확인 불가 | 증거 폴더의 SHA 기록 대조 |
| 자료 자체가 합성 예시 | `note`에 SYNTHETIC로 명시. 실제 게임 판정 근거가 될 수 없다 | 실제 수집 결과로 재판정 |

## 최종
- **판정**: 증거 부족
- **다음 단계 진행 가능 여부**: 불가(S1 display와 S2 canonical이 재수집되어 비교되기 전에는 다음 단계 변경을 시작하지 않는다)
- **재검사 방법**: 변경 후를 같은 수집기로 재수집해 두 필드를 채운 뒤 S7 필드 비교를 다시 돌린다. S1이 다시 notCollected면 `ToPosition` 예외의 원인을 먼저 조사한다(진단).
