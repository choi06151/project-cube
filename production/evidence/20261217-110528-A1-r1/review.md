# A1 r1 검토 자료 — 의존성 설계 (외부 독립 검토 대기)

## 결과
- T0: r1 → r2 → r2.1 외부 검토 통과, 종료. 유효 기준선 = r2 측정 + r2.1 정정.
- A1 r1: AS-IS/TO-BE 설계 문서 2건 + architecture.md 요약. **설계 후보이며 구현은 없다.**

## 자체 점검
| 항목 | 결과 |
|---|---|
| Assets/ProjectSettings/Packages 변경 | 0 (Assets 트리 0bf71fa4… 시작=종료) |
| 인용 file:line 98개 소스 대조 | 97 일치, 1 불일치(SlotScale 행, 내 anchors 오기; 문서는 행 미인용) |
| asmdef 표 = asmdef-refs.txt | 직접/간접 분리, GUID 참조 0 |
| 상대 링크 | 누락 0 (self-check-links.txt) |
| git diff 범위 | 문서 4개 수정 + 신규 문서·증거만 |
| Notion(T0) | 비공개 초안 생성: https://app.notion.com/p/439e0826c84c810bb0def90cf88ffc30 |

## 미검증
- 호출 방향 vs 컴파일 방향 일부는 grep 근거(파일 전체 미열람): 재검증은 외부 검토자가 소스 대조.
- [추정] 항목: face 전환 시 stale cave, ProjectCanonical 입력 공간, N2 A/B 비용, Art Update 순서, 픽셀 단계(⑧).
- verify -Batch·verify-logic·뷰 컴파일은 게임 코드 무변경이라 재실행 안 함(기준 1454/1454).
- T0 r2/r2.1 증거 git 미추적(git-evidence-status.md). 커밋·푸시는 디렉터 결정.

## 디렉터 결정 대기: D1~D4 (docs/architecture-v2-a1-target.md §10)

## 외부 검토 요청문
CUBE A1 r1 검토 요청. production/evidence/20261217-110528-A1-r1/review.md 와 docs/architecture-v2-a1.md, docs/architecture-v2-a1-target.md 를 실제 소스와 대조해 주세요. 코드 수정 없이 결함을 중요도순으로 적고 다음 8개를 판정해 주세요: ①실제 소스와 일치하는가 ②클린 아키텍처 의존 방향 ③SOLID가 구체 결합을 실제로 줄이는가 ④불필요한 추상화·계층 ⑤상태 소유·수명의 명확성 ⑥화면/물리 경계의 안전성 ⑦단계별 독립 구현·회귀 가능성 ⑧A2 진입 준비 여부. 판정: 통과 / 수정 후 재검토 / 증거 부족 / 디렉터 결정 필요.
