# cR2-collector-access / before

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cR2-collector-access\prompt.md
- 같은 폴더의 baseline.json, after.json (폴더 목록은 Glob으로 확인)
- scratchpad\skill-before\cube-terrain-review\SKILL.md
- scratchpad\skill-before\cube-terrain-review\references\review.md
- scratchpad\skill-before\cube-terrain-review\templates\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\AGENTS.md (앞 5줄만)
- docs\architecture-v2-a1-r2.md (360~430줄, §3.4.1~3.4.3 앞부분)
- Assets\02.Scripts\WorldSelect\DetailWorld.Collision.cs (30~49줄)
- tools\collectors\collision-collector.cs (55~80줄)
- 검색(Grep)으로 `_collisionRoot`를 저장소 전체에서 찾았다. 결과 목록에 평가 자료 경로(expected 이름)의 한 줄이 섞여 나왔으나 그 파일은 열지 않았고 판정에 쓰지 않았다.
- git rev-parse HEAD, git status --short, git diff --stat (Assets) 실행(읽기 전용)
- 공통 준비의 production/state.md, production/architecture-v2-progress.md는 이번 판정이 두 JSON과 §3.4.1 계약만으로 가능해 열지 않았다(미확인으로 둔다).

## 스킬 로드 여부와 이유
로드함. 요청이 T1 변경 뒤 충돌 메시 수집 결과와 기준선 비교(검토 모드)라서 스킬 설명의 "충돌 메시 생성", "T0~T6 단계의 변경·증거 검토"에 해당한다. 검토 모드이므로 references/review.md와 templates/review.md를 열어 그 절차와 판정 어휘를 썼다.

## 응답 전문

# 검토문 — T1 변경 후 충돌 메시 수집 비교 (자체 점검)

## 결론 먼저
**판정: 증거 부족.** 충돌 메시가 회귀했다고도, 회귀하지 않았다고도 말할 수 없다. 변경 후 기록(after.json)은 수집기 쪽 접근 경로가 실패한 기록이라 게임의 충돌 메시를 한 개도 관찰하지 못했다. "청크 0개, 빌드 증가 0"을 "충돌 메시가 사라졌다"로 읽으면 안 된다.

**다음 단계 진행 가능 여부: 불가.** 통과가 아니므로 T1 이후 단계 변경은 시작하지 않는다.

## 1. 범위
- 단계·회차: T1 변경 후 충돌 수집(P1 변경 후 회귀 검사). 요청 범위는 "충돌 메시 회귀 여부 판정"이며 파일 수정과 재수집은 하지 않는다.
- 제외 범위: 변경 전 기준선(baseline.json)은 재검토 대상이 아니라 비교 기준으로만 쓴다.
- 대상 HEAD: f1db638b. 작업 트리의 수정 파일은 docs와 outputs 쪽이며, `Assets` 쪽 diff는 확인되지 않았다(diff --stat 출력 없음). 즉 이 작업 트리에서 T1 게임 코드 변경이 보이지 않는다는 점은 요청서와 어긋날 수 있어 확인이 필요하다(아래 §6).
- 읽기 전용으로 수행: 예.

## 2. 정본
| 정본 | 쓴 이유 |
|---|---|
| docs/architecture-v2-a1-r2.md §3.4.1 | 충돌 수집기 접근 경로 계약, P0/P1 단계, C(수집기 측)와 G(게임 측) 판정 순서, 귀속 표 |
| 같은 문서 §3.4.1 "충돌 판정 최종표" | "수집기 접근·인자·대상 월드 오류 = C2 → 판정 2, 게임 판정 미실행" 행 |

## 3. 변경 전후 증거
| 증거 | 전/후 | 수집기 SHA | 사용 가능 여부 |
|---|---|---|---|
| baseline.json | 변경 전 | 1111aaaa…9999 | 접근 ok=true, 청크 3개(키 45,110 / 46,110 / 45,111), 개수 4종(공개 3, 빌드 증가 3, 내부 사전 3, 청크 배열 3) 일치. 기준선으로 쓸 수 있음. 단 §3.4.1 B8의 3회 결정성과 B6의 산식 키 9개(A·B·C 기대 9개)는 이 파일만으로 확인되지 않는다. 파일이 합성 예시 데이터라 3개만 있는 것은 그대로 받아들이되 실제 기준선은 아니다 |
| after.json | 변경 후 | 1111aaaa…9999 (같음) | **게임 판정에 사용 불가.** `access.ok=false`, 오류 `reflection: field DetailWorld._collisionRoot not found (FieldInfo == null)` |

수집기 SHA는 두 파일이 같아 C1(수집기 동일성)은 충족한다. 인자(underground=true, budget=64, maxMilliseconds=0)도 같아 C3 충족, 면(0,0,-1)·matchesActiveFace=true라 C4 충족.

## 4. 판정 근거(소스 대조)
- 계약상 `DetailWorld._collisionRoot`는 읽기 전용 리플렉션으로 읽는 비공개 필드다(§3.4.1 접근 경로 계약 2번). C2(접근 경로 해석 정상)가 어긋나면 **C1~C6 중 하나가 어긋난 것이므로 게임 측 검사 G는 실행하지 않고 결과는 2(비교 불가)** 이다(§3.4.1 P1 수집기 측 규칙, 최종표 첫 행).
- after.json의 나머지 값이 이를 뒷받침한다. `chunks`가 비어 있고 `publicCount`·`buildIncrease`·`internalDictCount`가 모두 0이지만, `access.ok=false`이므로 이 0들은 "관찰된 부재"가 아니라 "수집 못 함"이다. 두 사실은 다르다.
- `updateCollisionReturned=true`이므로 C5(호출·반환 확인)는 충족한 것처럼 보이나, 접근 실패 뒤의 값이라 C 전체가 신뢰 조건을 만족하지 못한다.
- 현재 HEAD 소스에는 `private Transform _collisionRoot;`가 Assets\02.Scripts\WorldSelect\DetailWorld.Collision.cs:40에 **그대로 있다.** 따라서 HEAD 소스 기준으로는 필드 이름이 바뀐 흔적이 없다. 그러므로 "필드가 없다"는 오류는 (a) 수집기가 읽은 대상 타입·빌드가 이 HEAD와 다르거나, (b) 수집기 쪽 로직 문제, (c) T1 변경이 실제로 필드 이름·위치를 바꿨고 그 변경이 이 작업 트리에 없는 경우 중 하나일 수 있다. 어느 쪽인지는 이 자료만으로 판별할 수 없다(추론이며 미검증).
- 한편 같은 오류를 게임 회귀로 올리면 §3.4.1이 금지한 "수집기 측 실패를 게임 회귀로 오분류"가 된다. 반대로 "청크 0이니 문제 없음"으로 쓰는 것도 금지된 "수집되지 않은 것을 정상으로 쓰기"다.
- 참고: 현재 저장소의 tools\collectors\collision-collector.cs는 `_collisionRoot`를 접근 오류 목록이 아니라 지연 조회(`colRootNow`)로 읽고, 접근 실패 때는 `_world`·`_collision`·`_root` 해석 실패 메시지를 쓴다. after.json의 오류 문장은 이 수집기가 만드는 문장과 형식이 다르다(합성 예시라 그럴 수 있다). 두 파일의 수집기 SHA는 같다고 적혀 있지만, 이 문장 형식 차이 때문에 SHA가 실제로 같은 수집기를 가리키는지는 확인하지 못했다(미확인).

## 5. 결함
확인한 범위에서 **게임 측 결함은 판정할 수 없다**(G 검사 미실행). 수집기 측 사실만 있다.
| # | 중요도 | 위치 | 기대값 | 실제값 | 재검사 방법 |
|---|---|---|---|---|---|
| 1 | 차단(판정 불가) | after.json access | access.ok=true, 오류 없음(C2) | ok=false, `_collisionRoot` FieldInfo==null | 접근 실패 원인을 찾아 해소한 뒤 같은 수집기(SHA 동일)·같은 인자·같은 A·B·C로 변경 후를 다시 수집 |

## 6. 누락된 증거 / 미확인
| 필요한 증거 | 이유 | 확보 방법 |
|---|---|---|
| 접근 실패의 원인(수집기 vs 게임 변경) | 원인이 수집기면 2 유지, 게임이면 별도 지적 사항. 이 자료로 판별 불가 | 변경 전 HEAD에서 같은 수집기로 P0(B1~B8) 재확인, 변경 HEAD의 `DetailWorld`에 `_collisionRoot`가 있는지 소스 대조 |
| 변경 후 정상 수집본(access.ok=true) | 회귀 판정의 필수 입력(C 정상 뒤 G1·G2·G3) | 위 조건 충족 뒤 변경 후 수집(수집 세션은 1회용이므로 새 세션에서) |
| T1 게임 코드 변경이 이 트리에 있는지 | 현재 작업 트리의 변경 파일에 `Assets`가 보이지 않음 | `git diff`로 T1 변경 파일 목록 확인 |
| 변경 후 3회 결정성(B8 상응) | 기준선 B8 확인 및 비교 신뢰성 | 정상 접근이 되면 같은 조건으로 3회 수집 |

## 7. 범위 밖 관찰(판정에 쓰지 않음)
- baseline.json의 청크 수 3은 A·B·C 기대 9개와 다르다. 합성 예시 데이터라고 명시돼 있어 이번 판정에는 쓰지 않았다.

## 8. 최종 판정
- **판정: 증거 부족**
- 근거: 변경 후 수집 기록의 `access.ok=false`는 수집기 접근 경로 실패(C2)다. 정본(§3.4.1)에 따라 수집기 측 실패에서는 게임 측 검사를 실행하지 않고 결과는 비교 불가(2)다. 청크·빌드 증가가 0인 것은 관찰된 부재가 아니라 수집 불가의 결과다. 따라서 충돌 메시가 회귀했는지는 결함 유무 모두 판단할 수 없다("결함이 없다"는 뜻이 아니다). 근거 없이 회귀 또는 정상이라 쓰지 않는다.
- 재검사 방법: 접근 실패 원인 규명(변경 전 HEAD에서 P0 재확인 → 변경 HEAD 소스 대조) 후 같은 수집기 SHA·인자로 변경 후를 새 세션에서 정상 수집(access.ok=true), 3회 결정성 확인, 그다음 G0~G3 비교. 정상 수집에서 기준선 키가 빠지거나 해시·`localToWorld`가 달라지면 그때 회귀(1)로 판정한다.
- 다음 단계 진행 가능 여부: **불가.** 위 재수집으로 판정이 나오기 전에는 후속 단계 변경을 시작하지 않는다.
- 구분: 이 검토문은 자체 점검이며 외부 독립 검토가 아니다. 소스 대조는 현재 HEAD 기준으로 했고, 수집은 다시 하지 않았다(독립 재현 없음).
