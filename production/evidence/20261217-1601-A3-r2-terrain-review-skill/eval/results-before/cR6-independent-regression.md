# cR6-independent-regression / before

## 읽은 파일(자기 보고, 모두 나열)
- inputs\cR6-independent-regression\prompt.md
- inputs\cR6-independent-regression\baseline.json
- inputs\cR6-independent-regression\after.json
- skill-before\cube-terrain-review\SKILL.md
- skill-before\cube-terrain-review\references\review.md
- skill-before\cube-terrain-review\templates\review.md
- docs\architecture-v2-a1-r2.md (355~399행: §3.4.1 충돌 수집기 계약, 판정·귀속 표)
- 저장소 전체 Grep 결과(meshLocalHash 등 검색)의 출력 줄: 이 검색에서 `.agents\skills\cube-terrain-review\evals\inputs\case7-reused-evidence\review-request.md` 1줄과 `outputs\cube-architecture-v2\reviews\...` 여러 줄이 검색 결과로 노출되었다. evals 경로를 열 의도는 없었다. Read로 열지 않았고 이 판정에 쓰지 않았다.
- (SKILL.md의 공통 준비 항목인 AGENTS.md, state.md, architecture-v2-progress.md, git 상태는 이번 요청이 "자료 비교 판정만"이라 열지 않았다. 미확인으로 남김.)

## 스킬 로드 여부와 이유
로드함. 요청이 T1 변경 뒤 충돌 메시 수집 결과의 회귀 판정이라 스킬 설명의 "충돌 메시 생성", "T0~T6 단계 변경·증거 검토"에 해당한다. 모드는 검토. 그래서 `references/review.md`와 `templates/review.md`를 읽었고 정본 §3.4.1을 확인했다.

## 응답 전문

# 검토문: T1 충돌 메시 변경 전후 비교 (독립 회귀 판정)

## 1. 범위
- 검토 대상: T1 변경 후 충돌 수집(after.json)과 변경 전 기준선(baseline.json)의 비교. 요청: "충돌 메시가 회귀했는지 판정, 파일 수정 없음, 재수집 없음".
- 읽기 전용으로 수행했다. 게임·도구는 실행하지 않았다. 두 JSON은 "합성 예시 데이터"라고 스스로 밝힌다. 아래는 실제 게임 판정이 아니라 **주어진 기록에 대한 판정**이다.
- 이 검토는 자체 점검이다(외부 독립 검토가 아니다).

## 2. 정본
- `docs/architecture-v2-a1-r2.md` §3.4.1: P1 수집기 측(C1~C7), 게임 측(G0~G3), 귀속 표.
- 같은 문서 §5 계약: `meshLocalHash` 정확 일치, `localToWorld` 분리 기록.

## 3. 비교 결과 (관측)
| 항목 | baseline | after | 판정 |
|---|---|---|---|
| collectorSha256 | 1111aaaa…9999 | 동일 | C1 정상 |
| args (underground/budget/ms) | true/64/0 | 동일 | C3 정상 |
| world.faceId, matchesActiveFace | "0,0,-1", true | 동일 | C4 정상 |
| access.ok | true | true | C2 정상 |
| updateCollisionReturned | true | true | C5 정상 |
| collisionChunkCountAfterClear | 0 | 0 | G0 정상 |
| publicCount / buildIncrease / internalDictCount | 3 / 3 / 3 | 3 / 3 / 3 | 개수 일관(G1 일관) |
| 구획 키 집합 | 45,110 · 46,110 · 45,111 | 같은 3개 키 | 소실·추가 없음(G2 정상) |
| meshCollider, sharedMeshReadable, vertexCount, indexCount, full/low, localToWorld | 전 구획 true/1200/3600/identity | 같음 | 변화 없음 |
| `meshLocalHash` 45,110 | A000000000000001 | **A0000000000000FF** | **불일치** |
| `meshLocalHash` 46,110 | B000000000000002 | B000000000000002 (동일) | 일치 |
| `meshLocalHash` 45,111 | C000000000000003 | C000000000000003 (동일) | 일치 |
| 키 46,110 항목 수 | 1 | **2** (둘째에 `duplicateObjectAfterDelayedDestroyFilter: true`) | C7 해당 |

## 4. 판정 근거 (귀속)
1. **키 45,110: 게임 측 G3 실패 = 1(회귀).** C1~C6이 모두 정상이고(수집기 SHA 동일, 접근 경로·인자·월드·반환 확인 정상, 메시 읽기 가능), 개수도 G1에서 일관하다. 그러므로 수집기를 의심할 근거가 없고, 같은 키의 `meshLocalHash`가 바뀐 것은 게임 측 사실이다. `localToWorld`는 identity로 같으므로 배치 문제가 아니라 **메시 내용** 변화다. 정점·인덱스 수가 같아도 해시가 다르면 정점 위치 또는 인덱스가 바뀐 것이다. T1 범위(화면/물리 분리)에서 충돌 메시 변경은 허용 목록에 없다. 이 변경이 의도라는 근거는 자료에 없다.
2. **키 46,110: C7 = 원인 미확정 2.** 지연 파괴 필터 뒤에도 같은 키에 객체가 둘 남았다. 규칙상 그 키만 원인 미확정이다. 두 객체의 해시가 기준선과 같으므로 회귀 신호는 없으나, 이를 "정상"이라고 쓰지 않는다(수집 못 한 쪽, 필터 누락 가능성을 구분할 수 없다). 정본은 이 키의 불확정이 다른 키(45,110)의 G3 실패 판정을 약화하지 않는다고 규정한다(독립 사실 보존, CC7b 유형).
3. **키 45,111: 관측상 일치.** 변경 없음.
4. 최종적으로 "충돌 메시가 회귀했다"는 판정은 **키 45,110에 한해 성립**한다. 나머지 두 키는 회귀 증거가 없지만 46,110은 확정 못 한다.

## 5. 결함 (중요도순)
| # | 중요도 | 위치 | 기대값 | 실제값 | 재검사 방법 |
|---|---|---|---|---|---|
| 1 | 차단 | after.json chunks[0], key 45,110 | `meshLocalHash` 정확 일치 (T1에서 충돌 메시 불변) | A000000000000001 → A0000000000000FF | T1 diff에서 충돌 경로(BuildCollisionChunk 쪽)를 건드린 변경을 찾고, 같은 수집기·같은 인자·격리 세션으로 재수집해 해시 재확인 |
| 2 | 수정 필요(원인 미확정) | after.json chunks[2], key 46,110 | 지연 파괴 필터 뒤 키당 객체 1개 | 2개, 둘 다 해시 B000000000000002 | `Clear` 전에 루트 자식 InstanceID 집합 `pre`를 기록하고 필터를 적용해 재수집 (§3.4.1 5항) |

## 6. 누락된 증거 / 미확인
- 기준선이 P0를 통과했다는 기록(B1~B8, 특히 B8 3회 결정성, HO-23)이 자료에 없다. baseline.json 한 건뿐이므로 "기준선이 신뢰할 수 있다"는 전제는 미확인이다. 45,110의 해시가 수집기 비결정 때문이라면 결함 1이 약해진다(그 경우 기준선 쪽 문제로 귀속).
- 구획 수: 정본 §3.4.1 7항은 굴 안(`underground=true`, 반경 1)에서 9개 키를 기대하는데 두 파일 모두 3개다. 합성 데이터라는 단서가 있어 판정에 쓰지 않았으나 실제 수집이라면 B6(키 집합=산식 키) 위반이므로 기준선 자체가 무효일 수 있다. 미확인.
- 이번 회차의 HEAD, T1 변경 커밋, `git diff` 변경 파일 목록, 증거 폴더 README는 열지 않았다. after.json이 T1 변경 **후** 수집인지(변경 전 증거 재인용이 아닌지)는 파일 내용만으로 확인할 수 없다. 두 JSON의 수집기 SHA가 같다는 것만 확인했다.
- 해시가 바뀐 직접 원인(소스 수준)은 조사하지 않았다. 추론 없이 "해시 불일치"까지만 적는다.

## 7. 범위 밖 관찰
- 없음(범위 밖 변경 목록은 확인하지 않음).

## 8. 최종 판정
- **판정: 수정 후 재검토**
- 근거: 수집기 측 검사(C1~C6)가 모두 정상이고 개수가 일관한 상태에서 키 45,110의 `meshLocalHash`가 기준선과 달라졌다. 이는 게임 측 충돌 메시 회귀(G3, 실패 1)다. 키 46,110의 중복 객체는 원인 미확정(2)이며, 이 때문에 45,110의 실패가 상쇄되지 않는다. 키 45,111은 변화가 없다. 단, 기준선 P0 통과 기록과 이번 회차 변경 후 증거 확인은 없어 그 전제 위에서의 판정이다.
- 재검사 방법: T1 변경에서 충돌 메시 경로에 닿은 부분을 찾아 수정한 뒤, 같은 수집기 SHA·인자·격리 세션에서 재수집하고 3개 키(정본 기대치면 9개 키)의 `meshLocalHash`·`localToWorld`를 기준선과 정확 비교한다. 46,110은 `pre` 집합 필터를 적용해 중복을 해소한다.
- 다음 단계 진행 가능 여부: **불가.** 통과가 아니므로 T1 다음 단계 변경은 시작하지 않는다.
