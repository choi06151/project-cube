p='docs/architecture.md'
s=open(p,encoding='utf-8').read()
def rep(old,new):
    global s
    assert old in s, old[:60]
    s=s.replace(old,new,1)
rep('2026-12-17 A1 r1 의존 설계 절 추가)','2026-12-17 A1 r1·r2 의존 설계 절 추가)')
rep('(A1 r1, 2026-12-17)\n','(A1 r1→r2, 2026-12-17)\n')
rep('| [`architecture-v2-a1-target.md`](architecture-v2-a1-target.md) (2부, **목표 후보**) |','| [`architecture-v2-a1-r2.md`](architecture-v2-a1-r2.md) (3부, **r1 외부 검토 대응·정정, 같은 주제는 3부가 정본**) | T1 화면/물리 경계의 중간 상태와 회귀 방어, `_collisionMode` 전수 표(쓰기 2·읽기 12)와 제거 후보 비교, T0 수집기 의존성·전환·단면 강제 계약, 동굴 지도 빌드의 면별 소유권·수명, A2 데이터 대응표·판정표·검사 목록 A2-1~18, 결정 항목 재분류, 문서 정정 10건 |\n| [`architecture-v2-a1-target.md`](architecture-v2-a1-target.md) (2부, **목표 후보**) |')
rep('T2 `_collisionMode` 의미 분리(최소안부터)','T2 `_collisionMode` **필드 제거**(용도를 호출 경로에서 명시; 범위 객체는 임시 수단일 뿐 완료 아님)')
open(p,'w',encoding='utf-8').write(s)
