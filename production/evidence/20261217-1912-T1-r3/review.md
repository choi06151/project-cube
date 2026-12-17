# T1 3회차 review — R2-1~R2-3 처리와 자체 검증

상태: **T1 3회차 수정 및 자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류.** 외부 검토 통과를 자체 선언하지 않는다. 커밋·푸시·`git revert` 없음.
**런타임 변경 없음**: `DetailSurface.cs` `6ad9833d25d166ed`, `DetailWorld.cs` `7855294033cdf08c`, `DetailWorld.Collision.cs` `92e7b8d5e7f1d184`, 테스트 `a3df8351ff2a49df`, `required-tests.txt` `21cd520d22ea91e2`, 수집기 `54906d32a42b0309`/`60a92f5357dfde2d` — 시작·종료 동일(`diff/sha-start.txt`, `diff/sha-end.txt`). 1·2회차·T1 전 증거 2,345개 파일 SHA256 시작·종료 동일(`diff/prior-evidence-sha-*.txt`).

## 지적 타당성 확인
| 지적 | 실제 파일 대조 | 타당성 |
|---|---|---|
| R2-1 | `scripts/h2h3-probe/Probe.cs` 159~168행은 `s.WorldPosition`/`Display()`에 `e` 오프셋을 직접 넣는 계산(`DetailWorld`·`AddDecoration` 미호출). 2회차 review §3은 "소품 밑면 864행"으로 적었고 침하 열 소품은 "미검증"이라 썼다 | **타당**: 합성 계산을 실제 소품 접지 증거로 읽힐 수 있었다 |
| R2-2 | 2회차 캡처 3장은 현재 T1 에디터로만 촬영(`review.md` 52·90행: "T1 이전 에디터로 같은 장면을 찍지 않아 단정할 수 없다") | **타당**(귀속 미확인 상태) |
| R2-3 | 2회차 §6의 조건 이름이 정본 §1.3(117~126행)과 불일치 | **타당**(`t1-conditions-corrected.md` 원인 절) |

## R2-1 — 실제 생성 소품 접지
- 원인: 소품 접지가 합성 오프셋 계산으로만 검증됨. 처리: 실제 `AddDecoration` 출력을 전/후 격리 복사본에서 얼굴 전체 전수 측정(런타임 무변경, 게임에 소품·규칙·훅 추가 없음).
- 결과: 대응 38,392/38,392, **`vhash` 전/후 불일치 0, `minGap` Δ=0**. 조건별 확보: 경계 인접 48, 경계 걸침 40, 침하≠0 열 16, 침하 인접 17, 높이 다른 발자국 11,177, 곡면 띠 2,682, 종류 시그니처 24종. **표본 범위(R3-1 정정)**: H=0 띠는 프로브가 제외해 미측정, 최저 H=152 — 저지대 소품 부재의 전수 확인 주장 철회. `vhash`는 순차 FNV 해시이고 원시 정점은 미저장이라 비트 동일 주장도 하지 않음(R3-2). 경계 밖에서 **시작하는** 소품은 코드상 없음(열 순회 [0,W)).
- 대표 6곳 전/후 캡처를 열어 확인: 뜸/파묻힘/경계 어긋남의 **전후 차이 없음**.
- 상세·표·한계: `r2-1-props/README.md`, `props-analysis.md`.
- 한계(미검증): 소품 밑면을 "실제 메시 아래 가장자리"로 입증했다(상자 정점). 단 ① 곡면 띠 열은 단일 평면 근사 ② Meadow/Graytail/BiomeProp의 종류별 의도 오프셋은 도출하지 않아 **절대 간격(−4.10~+2.17)은 판정하지 않음**(H3 허용 오차 미정 → 합격 보류 유지) ③ 나무·군락·SetPiece·Litter는 대상 밖 ④ 충돌 모드(Boulder 상자)는 대상 밖.

## R2-2 — 면 가장자리 외관 귀속
- 원인 조사: T1 직전 런타임을 가진 **새 격리 복사본**에서 같은 3점을 **BEFORE·AFTER 같은 절차**로 촬영(`r2-2-edges/README.md`). 판정 **A: 변경 전후 동일, 기존 현상.**
- 근거: 청크 메시 `vhash`·`fullHash`·정점·삼각형·`localToWorld` 불일치 0(84→84, 72→72, 36→36), 표본·소품 좌표 불일치 0(발의 1e-5 미세 정착 제외), 표시/물리 표면 광선 값은 미세 차이(표시 표면 전→후: edgeHigh −0.039932→−0.039932, edgeLow −0.682343→−0.682430, cornerLL −0.728680→−0.728626 블록; 동일이 아님 — R3-2 정정), 픽셀 차이는 같은 코드 두 세션의 잡음 수준. 비교용 나란히 이미지 `r2-2-edges/compare/*-sidebyside.png`.
- 이 외관(성긴 지형·허공 접지처럼 보임)이 의도인지는 **판정하지 않음**. 별도 조사 E-1로 이관, 디렉터 판단 대기.
- 대응표: `r2-2-edges/compare/edge-correspondence.md` (표시 표면·물리 표면·접지·H=0과 곡면 띠 관계).

## R2-3 — T1 완료 조건표 정정
`t1-conditions-corrected.md`. 정본 §1.3 원문 행별 대조, H2·H3·H5·H9 분리, T1-f는 "옵션 B 격리 복원 실험 수용"과 "실제 커밋·`git revert` 미실행" 분리. 최종 점검: 7행 각각의 "정본의 정확한 요구사항"을 정본 117~126행 원문과 다시 대조해 문구 차이가 없음을 확인했다(원문 요약 외 새 판정 기준 추가 없음).

## 검증 도구 안정성·콘솔 (제5항)
- 2회차 `onBeforeRender` 훅 잔존: 작업 전 확인 **잔존 없음**(`cmd/hookcheck-before-main.json`: hook/rec/rows 모두 false, 플레이 아님). **이번 회차는 훅·`ProfilerRecorder`를 설치하지 않았다**(프로브는 단발 `script eval`, 상태 저장 없음, `editor.playmode`만 사용). 종료 후 본 프로젝트·격리 에디터 모두 잔존 없음(`cmd/hookcheck-after-*.json`).
- 파괴된 Unity 객체 접근: 프로브가 `null` 검사(`go != null`, `root`, `collRoot`)를 하고 읽기만 한다. Play 정지 후 호출 없음.
- 콘솔(임의 초기화 없음): 본 프로젝트 에디터 `console status`: 작업 전 `counts.error=1984, warn=10, log=6`(2회차 훅 잔재의 누적 카운트, groundTruth `consoleErrors=0`) → 작업 후 **동일**(`cmd/console-before-main.json` ↔ `console-after-main.json`). 이번 회차는 본 프로젝트 에디터에서 Play·eval을 하지 않았고(hook 확인 eval 제외) 새 오류 0. 격리 에디터: 컴파일 오류 0, `consoleErrors=0`, 경고는 기존 종류(Hero 머티리얼 `_TexelSize`/SRP Batcher, 그림자 아틀라스 해상도) `console-after-isolated.json`. **검증 도구 오류와 게임 오류 구분**: 중단 3건(`aborted-*`)은 모두 내 PowerShell 스크립트 오류(변수 충돌·로그 잠금·`BitConverter` API)이며 게임 오류가 아니다.
- 격리 에디터 프로세스는 종료했다. 격리 복사본(약 3.3GB)은 남겨 둔다(삭제는 디렉터 결정).

## 직접 회귀
| 항목 | 결과 | 증거 |
|---|---|---|
| T1 런타임·테스트 SHA 유지 | 동일 | `diff/sha-*.txt` |
| 수집기 SHA 유지 | 동일(`screen-collector` `54906d32…`, `collision-collector` `60a92f5357…`) | 같은 |
| 기존 기준선·1·2회차 증거 보존 | 2,345개 파일 동일 | `diff/prior-evidence-sha-*.txt` |
| 추가 도구의 게임 런타임 비의존 | 새 파일은 증거 폴더 `scripts/`뿐, `Assets/`·`tools/` 변경 0(`git status` Assets·tools 목록이 시작 시와 동일) | `diff/git-status-assets-tools-end.txt` |
| 기존 사용자 작업 보존 | 기존 변경·미추적 파일 건드리지 않음 | 같은 |
| 로직 검증 | PASS 1460/1460, requiredMissing 0, exit 0 | `production/evidence/20261217-193940-logic-t1r3-logic`, `cmd/verify-logic.txt` |
| 뷰 컴파일 | PASS errors=0 | `cmd/check-view-compile.txt` |
| `verify.ps1 -Batch`, `check-a2.ps1` | **미실행**: 런타임·테스트·하네스 무변경(AGENTS.md §5: 변경 경로에 필요한 검증). 재검증 방법은 §미검증 | — |

## 이관 (기존 문제, T1 외부 검토 범위와 분리)
- **E-1** 면 가장자리 외관: 성긴 지형·허공 접지처럼 보이는 모양은 T1 이전과 같다. 의도 여부와 개선 방향은 디렉터 결정(게임 규칙/아트 성격).
- **E-2** 소품 절대 간격: 뜸 >1블록 16개, 묻힘 >1블록 557개(전/후 동일). 종류별 의도 오프셋을 정한 뒤 판정할 후속 조사. 대표 지점: 최대 뜸 u=1416 v=1954(+2.17), 최대 묻힘 u=598 v=1350(−4.10).
- **E-3** 침하 열 소품(침하량 1)에서 표시 표면과 물리 표면이 발 기준 0.18 vs −0.04블록으로 다름(`captures/propSunk-*-edgeprobe.json`; 전/후 동일, 기존 화면≠물리 사례와 같은 계열).

## 미검증과 재검증 방법
| 항목 | 원인 | 재검증 |
|---|---|---|
| 소품 외 구조물(나무·군락·SetPiece·Litter)의 접지 | 이번 범위(AddDecoration) 밖 | `prop-probe.cs`의 호출 대상을 해당 메서드로 바꿔 같은 방식 |
| 절대 간격 합격/불합격 | 허용 오차 정본 없음, 종류별 의도 오프셋 미도출 | 디렉터가 기준을 정한 뒤 `props-*.jsonl`에서 재판정 |
| 다른 시드·면·회전 후 배치의 소품·가장자리 | 1 시드·1 면·초기 배치만 | `r3-session.ps1`의 시드/복원 스크립트만 바꿔 재실행 |
| 단면 ON 상태의 가장자리 | 범위 밖 | H5 절차와 같은 방식 |
| Unity `results.xml` FAIL 짝, 실제 커밋·`git revert` | r1 U-1·U-2 유지 | 디렉터가 커밋 단위를 정한 뒤 |
| `-Batch`·`check-a2` 3회차 재실행 | 무변경 | 필요 시 `tools\verify.ps1 -Batch`(공유 캐시 단독 실행) |
| cornerLL 강한 픽셀 차이 2815 vs 잡음 1165 | 차이 원인을 따로 분해하지 않음(기하 해시는 동일) | 차이 이미지 영역 분류 |

## 디렉터 결정 대기
① 커밋 단위(옵션 B 권고 유지, 실행 안 함) ② H3·viewport 허용 오차(신규 확정 없음, 수치만 보고) ③ 가장자리 외관이 의도인지(E-1; 기존 현상임을 비교 화면과 함께 보고).
