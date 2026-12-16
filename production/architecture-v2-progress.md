# 아키텍처 개편 v2 — 진행 시트 (다른 컴퓨터에서 이어가기용)

최종 갱신: 2026-12-16 (T0 r1 실행 완료, 외부 검토 대기)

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
| T0 | 기준선 | **완료(r1)** | **대기** | `production/evidence/20261216-200454-T0-r1/review.md`, `20261216-200802-T0-baseline/` | 기획 전달본: `outputs/cube-architecture-v2/reviews/T0-r1/` |
| A1 | 의존 설계 | 미착수 | - | - | T0 검토 후. docs/architecture.md 에 현재/목표 구분 |
| A2 | 하네스 | 미착수 | - | - | `tools/check-architecture.ps1`, `check-terrain-placement.ps1` 후보 |
| A3 | AI 스킬 | 미착수 | - | - | `.agents/skills/cube-terrain-review/` (기존 sprite-gen 보존) |
| T1 | 화면 배치 | 미착수 | - | - | 계산 TDD 먼저(순수 배치 API) |
| T2 | 물리 경계 | 미착수 | - | - | `_collisionMode` 공유 쓰기 분리 |
| T3 | 상태 분리 | 미착수 | - | - | `_covered` 의 세 역할 분리 |
| T4 | 청크 갱신 | 미착수 | - | - | 동등성 증명된 범위만 |
| T5 | 편집성 | 미착수 | - | - | 카메라 `LagCatchUpRate` 1개 설정 에셋 |
| T6 | 최종 검토 | 미착수 | - | - | T0 와 비교, A2 재검사 |

## 2. T0 기준선 요약 (r1)
- 기준 HEAD: 코드 `c65e3333` (= 병합 후 main). 증거 커밋은 그 위.
- 재현: Unity 6000.3.22f1, `Assets/01.Scenes/IntegratedCombatScene` 재생 → `production/evidence/20261216-mouth-always-open/restore.cs`(시드 1900592945, 슬롯 6, 방향 (0,0,-1)) → `production/evidence/20261216-200454-T0-r1/probe.cs` (`__MODE__`=setup/off/on/read, `__OUT__`=출력 경로로 치환해서 `script_eval`).
  기준점 u=731.5 v=1762.5 feet=2326(입구 구덩이 옆 지붕 아래 칸. 입구 좌표 732.63/1762.52 자체는 하늘이 열려 단면 OFF 유지 불가).
- 결과: 단면 OFF→ON→OFF 에서 25표본 화면·정규 좌표 최대 차이 0. 청크 서명은 토글마다 144개 전부 변경(비용 ms 미측정).
- 검증: `verify.ps1 -Batch` PASS 1454/1454, 로직 dotnet 1454/1454, 뷰 컴파일 PASS, 콘솔 오류 0.
- 한계·미검증: `review.md` §4~5.

## 3. 열려 있는 항목
- **외부 검토 회신 대기**: T0 r1. 회신(통과 / 수정 후 재검토 / 증거 부족 / 디렉터 결정 필요)을 받으면 이 표와 `production/state.md` 에 기록.
- **`구현` 브랜치 병합 주의**: 충돌 9곳을 디렉터 지시(지형구현 우선)로 `main` 쪽 채택. `HeroDepthOcclusion` 마우스 조준 오프셋 코드를 제거했고 `GraytailAtmosphere.hlsl` 에 `_GtOccAim` 선언만 복원했다. 지붕 반투명(`GraytailRoofGhost`)·넓은 시야 기능은 **의도적 비활성, 화면 미검증**. `구현` 작업자가 되살릴지는 디렉터 결정.
- 청크 재생성 비용(ms)·프레임 시간 분포: 미측정 → T4 에서 Profiler 로.
- 4.99칸 초점 점프(과거 관측): 미재현 → T3/H6.
- Notion 현황(AGENTS §3.2): 기능(단계) 완료 시. T0 는 아직 미반영.
- 승인 경계(AGENTS §6): 규칙 변경·스타일 채택·비용 확대·삭제·공개·푸시는 디렉터 결정. 이번 푸시는 디렉터 지시("커밋푸시해서 메인에")에 따른 것.

## 4. 자주 쓰는 명령 (프로젝트 루트, PowerShell)
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-view-compile.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify-logic.ps1 -Label <이름>
powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch -Label <이름>
```
`Art`·셰이더는 `check-view-compile` 이 포함하지 않으므로 Unity 에디터 컴파일(`script_recompile`)과 콘솔 확인을 따로 한다.
