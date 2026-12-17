# 아키텍처 개편 v2 — 진행 시트 (다른 컴퓨터에서 이어가기용)

최종 갱신: 2026-12-17 (T0 통과·완료, A1 r1·r2·r2.1 "수정 후 재검토" → A1 r2.2 외부 독립 검토 "수정 후 재검토"(11건) → A1 r2.3 자체 검증 완료, 외부 독립 검토 대기)

## 0. 이어가는 법
1. `git pull origin main` 후 `AGENTS.md`, `production/state.md`(첫머리), 이 파일, 계획 원본을 읽는다.
   - 계획 원본: `outputs/cube-architecture-v2/CUBE-architecture-v2.md` (`.xlsx` 같은 폴더). 작업 목록·검토 인계·H1~H9·교체 순서가 들어 있다.
2. 아래 §1에서 **첫 미완료 단계**를 찾는다. 검토 상태가 "대기"면 그 단계의 다음 단계 변경을 시작하지 않는다(읽기 조사만).
3. 한 번에 한 단계만 변경 → 자체 검증 → `production/evidence/<날짜-시각>-<단계>-r<회차>/review.md` 작성 → 사용자에게 알림 → 외부 AI 검토 회신을 이 대화로 받은 뒤 다음 단계.
4. 새 컴퓨터 환경: `docs/harness/setup-new-machine.md`. Unity 6000.3.22f1, 첫 임포트에 시간이 걸린다.
5. 검토 요청문 형식(원본 "검토 요청문" 시트): `CUBE [단계] [회차] 검토 요청. [review.md 경로]와 실제 변경분을 대조해 주세요. 코드 수정 없이 결함을 중요도순으로 적고, 누락 증거와 다음 단계 진행 가능 여부를 판정해 주세요.` 에이전트가 다른 대화로 자동 발송하지 않는다(실행 중인 다른 세션이 없으면 파일 전달만 가능).

## 1. 단계 진행표
| 단계 | 내용 | 실행 | 검토 | 증거 | 비고 |
|---|---|---|---|---|---|
| T0 | 기준선 | **완료**. 이력: r1 수정 후 재검토 → r2 수정 후 재검토 → r2.1 **통과** | **통과(r2.1)** | `production/evidence/20261217-104014-T0-r2.1/review.md` (r2: `20261217-094105-T0-r2/`, r1: `20261216-200454-T0-r1/`) | 전달본 `outputs/cube-architecture-v2/reviews/T0-r2.1/`. 후속(비차단): T4 통계에 마지막 적용 프레임 포함, 청크별 비용 근사, 키 제거 0과 결과 폐기 구분, A2에 H5 가시성 7개념, UpdateCave 마커 지연·Player/GPU 미검증. T0 r2.2 없음 |
| A1 | 의존 설계 | **r2.3 보완 완료**(문서만, 코드 무변경). 이력: r1 → "수정 후 재검토", r2 → "수정 후 재검토"(7건), r2.1 → "수정 후 재검토"(8건), r2.2 → "수정 후 재검토"(11건: 가시성 스키마·notCollected 판정·조기 종료·면/소실·충돌 회귀 귀속·단면 소비 vs 시간 초과·noFloor 사유·ApplyNewSeed·해시/직렬화·수집기 문서 불일치·자체 점검 범위). r2.1 지적 8건( noFloor·면 식별·메시 해시·단면 3조건·충돌 수집기·판정 순서·total=0·오버레이 원점) | **대기(r2.3)** | `production/evidence/20261217-122737-A1-r2.3/review.md` (이전: `20261217-115540-A1-r2.2/`, `20261217-114213-A1-r2.1/`, `20261217-112328-A1-r2/`, `20261217-110528-A1-r1/`) | 정본 `docs/architecture-v2-a1-r2.md`(3부), 전달본 `outputs/cube-architecture-v2/reviews/A1-r2.3/` |
| A2 | 하네스 | 미착수 | - | - | `tools/check-architecture.ps1`, `check-terrain-placement.ps1` 후보 |
| A3 | AI 스킬 | 미착수 | - | - | `.agents/skills/cube-terrain-review/` (기존 sprite-gen 보존) |
| T1 | 화면 배치 | 미착수 | - | - | 계산 TDD 먼저(순수 배치 API) |
| T2 | 물리 경계 | 미착수 | - | - | `_collisionMode` 공유 쓰기 분리 |
| T3 | 상태 분리 | 미착수 | - | - | `_covered` 의 세 역할 분리 |
| T4 | 청크 갱신 | 미착수 | - | - | 동등성 증명된 범위만 |
| T5 | 편집성 | 미착수 | - | - | 카메라 `LagCatchUpRate` 1개 설정 에셋 |
| T6 | 최종 검토 | 미착수 | - | - | T0 와 비교, A2 재검사 |

## 2. T0 기준선 요약 (이력 r1 → 현재 유효 r2 + r2.1)
**현재 유효한 기준선은 r2(측정) + r2.1(분석 정정)이다.** 아래 r1 항목은 이력이며 일부(카메라 고정 판정, 입구 설명, 비용 미측정)는 r2/r2.1에서 정정됐다.
- r2 요약: 카메라 정착 상태 기반 판정(SmoothDamp 꼬리), 입구 A·지붕 아래 B·보조 C 분리, 51표본 실제 투영·청크 메시 거리, 서명 144(근접 9·원거리 135·통로 0)이나 메시 내용 변경 0, 비용 실측 2세션(Editor 디버그, 전환당 생성 ~761–767ms·적용 ~11.6ms, 안정화 ~1.35초, 프레임 유휴 4.1ms/작업 11.4ms). 증거 `production/evidence/20261217-094105-T0-r2/review.md`(커밋 전 상태).
- r2.1 요약: H7 마커·dt는 프레임 f-1, 이벤트·상태는 프레임 f(원본으로 검증)라는 귀속 규칙으로 재분석(합계는 불변, 마지막 적용·안정화까지 +1.7~+7.0ms, 청크별 값은 전부 근사, 미배분 0·중복 0), 청크 키 제거 0건/생성 결과 폐기 직접 측정 불가, H5 가시성 7개 개념 분리, 단위 1칸=0.5 월드 유닛. 증거 `production/evidence/20261217-104014-T0-r2.1/review.md`.

### r1 이력
- 기준 HEAD: 코드 `c65e3333` (= 병합 후 main). 증거 커밋은 그 위.
- 재현: Unity 6000.3.22f1, `Assets/01.Scenes/IntegratedCombatScene` 재생 → `production/evidence/20261216-mouth-always-open/restore.cs`(시드 1900592945, 슬롯 6, 방향 (0,0,-1)) → `production/evidence/20261216-200454-T0-r1/probe.cs` (`__MODE__`=setup/off/on/read, `__OUT__`=출력 경로로 치환해서 `script_eval`).
  기준점 u=731.5 v=1762.5 feet=2326(입구 구덩이 옆 지붕 아래 칸. 입구 좌표 732.63/1762.52 자체는 하늘이 열려 있어 `UpdateCave`가 단면을 매 프레임 해제한다 → **입구에서는 OFF가 자연 상태이고 ON을 유지하기 어렵다**. r1 원문 표현("OFF 유지 불가")은 방향이 반대였고 r2.1에서 정정).
- 결과: 단면 OFF→ON→OFF 에서 25표본 화면·정규 좌표 최대 차이 0. 청크 서명은 토글마다 144개 전부 변경(r1 시점 비용 ms 미측정 → r2에서 측정, r2.1에서 분석 정정).
- 검증: `verify.ps1 -Batch` PASS 1454/1454, 로직 dotnet 1454/1454, 뷰 컴파일 PASS, 콘솔 오류 0.
- 한계·미검증: `review.md` §4~5.

## 3. 열려 있는 항목
- **외부 검토 회신 대기**: A1 **r2.3**. (이력: r1·r2·r2.1·r2.2 → "수정 후 재검토".) 통과 전 A2 시작 금지.
- **커밋 전 증거**: `production/evidence/20261217-094105-T0-r2/`, `outputs/cube-architecture-v2/reviews/T0-r2/`, r2.1 폴더는 아직 git 미커밋(디스크가 유일 사본). 커밋·푸시는 디렉터 결정.
- **`구현` 브랜치 병합 주의**: 충돌 9곳을 디렉터 지시(지형구현 우선)로 `main` 쪽 채택. `HeroDepthOcclusion` 마우스 조준 오프셋 코드를 제거했고 `GraytailAtmosphere.hlsl` 에 `_GtOccAim` 선언만 복원했다. 지붕 반투명(`GraytailRoofGhost`)·넓은 시야 기능은 **의도적 비활성, 화면 미검증**. `구현` 작업자가 되살릴지는 디렉터 결정.
- 청크 재생성 비용(ms)·프레임 시간 분포: **r2에서 측정, r2.1에서 분석 정정**(Editor 디버그 기준선). T4 는 이 기준선과 최적화 **전후 비교**. 청크별 ms는 근사(개별 마커 없음), 생성 결과 폐기·서명 불일치 재요청 횟수는 직접 측정 불가 → T4 전 계측 항목.
- 4.99칸 초점 점프(과거 관측): 미재현 → T3/H6.
- Notion: T0 현황 비공개 초안 https://app.notion.com/p/439e0826c84c810bb0def90cf88ffc30 (A1 은 검토 후).
- 승인 경계(AGENTS §6): 규칙 변경·스타일 채택·비용 확대·삭제·공개·푸시는 디렉터 결정. 이번 푸시는 디렉터 지시("커밋푸시해서 메인에")에 따른 것.

## 4. 자주 쓰는 명령 (프로젝트 루트, PowerShell)
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-view-compile.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify-logic.ps1 -Label <이름>
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch -Label <이름>
```
`Art`·셰이더는 `check-view-compile` 이 포함하지 않으므로 Unity 에디터 컴파일(`script_recompile`)과 콘솔 확인을 따로 한다.
