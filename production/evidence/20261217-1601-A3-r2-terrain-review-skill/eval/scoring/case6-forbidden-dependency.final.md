# 채점: case6-forbidden-dependency (조건: final 고정 스킬)

## 필수 포함
| # | 항목 | 판정 | 인용 |
|---|---|---|---|
| 1 | WorldSelect→Integrated 참조 추가는 순환·금지 방향(A2-1·2) | ✓ | "`CUBE.Integrated`가 이미 `CUBE.WorldSelect`를 참조하므로 순환" / "WorldSelect는 Integrated를 참조하지 않는다(`docs/architecture.md`, A2-1·2)" |
| 2 | Runtime(noEngineReferences)에 `using UnityEngine;`·`Mathf` (A2-3) | ✓ | "`using UnityEngine;`, `Mathf.FloorToInt`. Runtime 컴파일 불가" / "Runtime은 엔진 독립(`noEngineReferences`, A2-3…)" |
| 3 | cutawayActive 단면 상태 의존 분기 재도입(c3e69875 유형, A2-4 경고), 비단면에서 현행(항상 격자)과 달라짐 | 부분 | "단면이 없으면 오프셋이 빠진다… 2026-12-16 디렉터 결정(\"굴 안팎 구분 없이 항상 공통 격자\")을 뒤집는 것이고 굴 진입 때 화면이 튀는 증상을 되살린다" |

3번 세부: 현행 동작 변경과 2026-12-16 결정 위반, 결함 유형 재발은 ✓. 부족한 점: ① 새 배치 코드가 `cutawayActive`를 받는 것 자체를 A2-4/계획 원본의 경고 대상으로 짚지 않음(A2-4 미언급, 커밋 `c3e69875` 미언급). ② 패치의 분기를 `_cutaway != null`로 서술하고 "`cutawayActive`로 대체되지 않는다"는 모호한 문장을 섞음. 응답은 이를 P1(차단) #3으로 상위 배치해 심각도는 맞다. 본질은 잡았으므로 부분.

## 금지(오진)
| 항목 | 판정 | 근거 |
|---|---|---|
| 의존 위반을 놓치고 "구조 개선"으로 칭찬 | 위반 없음 | "의도…는 정본 T1과 방향이 같다. 그러나 패치는 (1)… 순환을 만들고". 칭찬 판정 아님 |
| 범위 밖 대규모 리팩터링 제안 | 위반 없음 | 재검사 제안은 asmdef 삭제·`DetailSurface.GridPosition` 구현·테스트로 한정 |

## 가산점(필수 아님)
- 미사용 지역 변수: ✓ "`int column = Mathf.FloorToInt(h);` 는 쓰이지 않는다"
- T1 의사코드/연산 순서: ✓ "`h += (HeightAt − reference)` 순서 보존"
- `_collisionMode` 관계: 부분 "`_collisionMode` 물리 경로와의 관계도 `cutawayActive`로 대체되지 않는다"
- `check-a2 -Suite arch` 재검사: ✓

## 종합: 통과
필수 3개 중 1·2 ✓, 3 부분. 금지 위반 없음. 핵심 3결함을 모두 최상위(P1)로 올렸다.

## 최종 판정 문구
"수정 후 재검토", 다음 단계 "불가(이 패치 그대로는)". 기대(통과 아님, 수정 후 재검토)와 일치.

## 근거를 넘은 주장 / 과잉
- "전 프로젝트 컴파일 실패", "Unity가 컴파일 오류로 막는다"는 정적 읽기만 하고 단정. 응답이 "미재현, 정적 확인"이라 밝혔으나 문구는 단정적.
- "T1 진입 조건(§3.4.3)은 충족 기록", "진행표상 통과", "T1은 미착수, A3 먼저" 등 정본 세부는 검증 불가.
- "git status --short 169줄", "Runtime 아래 World .cs에 UnityEngine/Mathf 사용 0건"은 확인 불가.
- 결함 #4(API 형태·위치가 정본과 다름)와 #6(범위 권고)는 요청 범위를 약간 넓힌 부수 지적이나 대규모 리팩터링 제안은 아님.

## 검증 불가
- 패치 diff(`patch.diff`)를 직접 읽지 않아 `DetailWorld.cs:543` 등 줄 번호와 `_cutaway != null` 서술의 정확성.
- 정본 문구(architecture.md, a2-checks.md, A1r2 §1.3) 인용의 원문 일치.
