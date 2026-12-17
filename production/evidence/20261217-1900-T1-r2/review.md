# T1 2회차 review — 항목별 유효성·원인·수정·검증

범위: 1회차 외부 검토 잔여 R1-1~R1-4와 직접 관련 회귀. 수용된 항목(T1 런타임, T1-a~e·g, dotnet FAIL→PASS, Batch 1460, 메시 동일성, 고립 결함 주입, HO-27 T1 범위)은 다시 열지 않았다(소스·입력·수집기 변경이 없다 — §7).

## 1. R1-1 (P1) H5 단면 OFF→ON→OFF 실측
- **유효성**: 지적 유효(1회차는 단면 전환 중 화면 좌표 불변을 실엔진으로 보이지 않았다).
- **원인**: 증거 공백. 결함 아님.
- **수정**: 없음(런타임 무변경). 새 실측.
- **방법**: 점 B(731.5, 1762.5, feet 2326, 지붕 아래, 자연 ON), 시드 1900592945, 슬롯 6, 면 (0,0,−1). 한 Play 세션에서 S0(자연)→OFF1→ON→OFF2→R(자연 복원). 설정 직후부터 매 프레임 기록(`scripts/h5-hook.cs`), 설정 시 같은 eval 에서 E·`caveChangedAtSet`·`valueChangedBySet`(`h5-switch.cs`). 안정 60프레임 뒤 **바이트 불변 `screen-collector.cs`**(SHA `54906d32a42b0309…`)와 캡처. 전환 중 6장 연속 캡처. 분석 `scripts/h5-analyze.js`(기존 `judgeCutaway`·`compareObservations` 재사용).
- **주 실행 B-s4** (`r1-1-h5/analysis-B-s4.md`):
  - §5.2 조건: 시드·슬롯·면·위치·카메라 view/proj/해상도·timeScale·지연 정착 모두 일치(카메라 view 차 0).
  - 매 전환: E=144/144, `caveChangedAtSet`=true, `valueChangedBySet`=true, 정착 178~182프레임, `reverted`=false.
  - 최종: stored==recomputed 전부 true. near: OFF {0:144}, ON·R {1:135, 2:9}(2는 `nearByCutaway`와 일치).
  - `judgeCutaway`: OFF1·ON·OFF2·R 모두 exit 0. O2·C1·C2a·C2b·C3·R 통과. **`tickLiveness`는 증명법이 T3 이월이라 `notProven` 그대로** 입력했고 `minTicks=60`은 내 세션 선택이다(정본 값 아님).
  - 공통 표본: 5개 상태 쌍 모두 최대 차 **0**(표시·정규). 51표본 전부 모든 상태에 존재, 누락 0(feet 1·cave-floor 9·ground 25·far-terrain 16). **복원(R) 뒤에도 누락 0.**
  - 소품 24개: ID 동일, 위치 차 0. 주인공: playerWorld·프레임별 이동·카메라·focus 변동 0, 전 프레임 grounded, shownFeet 불변.
  - 청크 `fullHash`·`vhash`·`localToWorld`·머티리얼: S0 대비 변경 0. 의도된 변경: `undergroundBlend` 1(ON)/0(OFF)만.
  - 의도된 단면 변화와 좌표 변화를 구분: 단면은 `undergroundBlend`·near 분류에서만 달라졌고 좌표는 변하지 않았다.
- **캡처를 열어 눈으로 확인**(`captures-B-s4/`: S0/OFF1/ON/OFF2/R, camera·screen, 전환 trans1~6): 해안선·모래·부들·통나무·주인공 X-ray 원·외곽선이 전 단계·전환 샷에서 같다. 물 반짝임만 timeScale 0에서도 달라서(애니메이션) 픽셀 비교는 근거로 쓰지 않았다. ON/OFF 간 지붕·마감의 시각 차는 보이지 않았다(지붕 메시는 설계상 제거하지 않는다). R 캡처 오른쪽 위의 작은 초록 생물은 애니메이션 개체다.
- **보조 실행**:
  - B-s3: 조건 일치, 그러나 백그라운드 프로세스가 `console-tail`·`summary.json`을 쓰기 전에 죽어 **불완전**(보존, 근거로 쓰지 않음).
  - B-s2: 카메라 view 가 1.22e-4까지 어긋나 **화면 읽기 비교 불가**(좌표는 동일).
  - C-s1: judge 전부 exit 0, 표본 최대 차 0, 동굴 바닥 present 4 / noFloor 5(모든 상태). 카메라 view 가 8.1e-3 어긋나 화면 읽기 조건은 불충족(좌표 비교는 카메라 불필요). OFF1 캡처에서 주인공 색이 푸르게 보이는 것은 조명 변화로 **추정**(위치·크기·착지는 동일).
  - B-s1: 도구 오류(변수 대소문자 충돌)로 중단, 보존.
- **내 도구의 부작용(기록)**: 중단된 s1/s2 의 `onBeforeRender` 훅이 도메인 리로드가 없어 남아 약 1984건의 `MissingReferenceException`을 만들었다. 게임 결함이 아니라 **내 검증 훅 잔존**이다. 훅 제거(`h5-unhook.cs`)와 null 가드 추가 후 재실행했고 이후 세션의 `consoleErrors`는 0이다. 누적 카운터(error 1984)는 세션 내 내 훅 몫이다.
- **판정 한계**: 한 점(B) 주 실행 1회 + C 1회. 점 A와 다른 시드는 미실행.

## 2. R1-2 (P2) H2 높이 보존
- **유효성**: 유효(1회차 테스트는 같은 입력을 새 `GridPosition`에 되먹이는 비교가 일부).
- **독립 도출**: 관찰 = `dot(P − ColumnPosition(u,v), SurfaceNormalAt(u,v))`(둘 다 높이를 읽지 않는 공개 질의). 기대 표시 오프셋 = `h − reference − 침하·refine`, 기대 물리 오프셋 = `h − HeightAt − 침하·refine`. 새 `GridPosition` 호출로 기대값을 만들지 않았고 월드 Y 로 대체하지 않았다.
- **조건**: 시드 12345·777·1900592945, 6면, refine 2, 열 종류 same-column / colA·colB(높이차 ≥2) / 침하≠0(입구) / 기울어진 모서리 근처 3종, reference=W 와 정본 예시 R=100(h=98·101).
- **결과**(`r1-2-h2h3/h2h3-measurements.md`): 1134행 \|관찰−기대\| 표시 최대 9.85e-5, 물리 최대 1.016e-4 블록 — 위치 float32 해상도(최대 ULP 1.221e-4) 이내. 최악 표본 seed 1900592945 면 (0,−1,0) 기울어진 모서리 열 (6.5, 2369.5) h=2410.
  - 같은 열 h→h+1: 90쌍 Δ 편차 0, 정확히 1 블록.
  - 높이가 다른 두 열(같은 h): 표시 A−B **0**(공통 기준), 물리 A−B = −(H_A−H_B) 정확(36쌍).
  - 침하 열 18개: 편차 0, 침하 0 열 대비 −침하·refine 정확.
  - 정본 예시 R=100: −2 / +1 / 차 3 (편차 ≤ 6.8e-5).
  - **PRE(T1 직전 산식 사본)=POST(현재 `GridPosition`) 전 필드 비트 동일: true.**
- **허용오차 주의**: 정본에 투영·거리 허용오차가 없어 PASS 기준을 만들지 않았다. 위 수치는 float32 해상도와 비교한 사실일 뿐이다.
- **새 테스트**: 추가하지 않았다. 기존 6개 테스트(`DetailSurfaceGridPositionTests`)가 같은 성질을 이미 검사하고 측정은 외부 프로브(`scripts/h2h3-probe/Probe.cs`, 게임 코드 아님)로 했다. 파괴 복사본(의도적 버그) 검출 증명은 **미실행**(§8).

## 3. R1-2 H3 경계·소품
- **조건**: 시드 12345·1900592945 × 배치 3(초기 / `RotateLayer(Y,2,1)`+`(X,0,-1)` 회전 / 복원).
- **결과**:
  - 6면 중앙 36행, 12모서리 쌍 552, 8꼭짓점 쌍 144, 경계 밖 장식 144, 소품 밑면 864행. **PRE↔POST 1740행 전 필드 비트 동일.** 복원 배치 = 초기 배치.
  - 이음선(모서리·꼭짓점) 표시 간격(공통 h): **최대 0** 전부. 열 높이가 면마다 다른 이음 463/696쌍(높이차 최대 2330)에서도 표시는 같은 h 에서 이어지고 물리(정규)는 그 높이차만큼 의도된 단차. 윗면 간격 − 의도된 높이차 최대 1.475e-4(꼭짓점, seed 12345 initial 면 0↔4), float32 해상도 수준.
  - 경계 밖 장식(u<0, u>W): 경계 점과 거리 표시·물리 모두 최대 0.
  - 소품 밑면 − 지형 윗면 법선 간격(기대 = e): e=0 → 0, e=0.12 → 1.172e-4, e=0.3 → 4.882e-5, e=0.7 → 4.882e-5. 표시−물리 간격 차 최대 0. 침하≠0 열 포함 행 0(이 측정에는 침하 열의 소품이 없다 → 미검증).
- **실엔진 캡처**(`r1-2-h2h3/captures/`, 3점 × 이중 촬영, 열어서 확인):
  - `edgeHigh`(u=2372.5, v=1188.5, H=1942): 면 가장자리의 드문 블록 띠가 보이고 주인공이 한 블록 위에 서 있다(grounded).
  - `edgeLow`(u=3.5, H=0): 길게 늘어진 풀 띠가 원근선으로 이어진다. 주인공은 띠 사이 허공 쪽에 서 있다.
  - `cornerLL`(3.5, 3.5, H=0): 지형이 거의 없고 흩어진 기둥만 보인다.
  - **해석 한계**: 이 위치들은 정상 플레이 영역 밖의 면 가장자리다. 지형이 성기고 주인공이 허공에 서 있는 모양은 T1 이전에도 같은지 이번 회차에 **T1 이전 에디터로 같은 장면을 찍지 않아** 단정할 수 없다. 전/후 동일성의 근거는 위 수치 PRE=POST(비트 동일)이고, 캡처는 "크래시·누락 없이 렌더되고 접지 상태가 stable/grounded 로 보고된다"까지만 보여 준다. 이 외관 자체가 디렉터가 원하는 모양인지는 별도 판단 사항이다.
  - 세션 콘솔: 새 오류 0, 경고 2(Hero 머티리얼 `_TexelSize` / SRP Batcher — 기존, T1과 무관).

## 4. R1-3 (P2) viewport 정정
위 README 정정문과 `r1-3-viewport/`. 요약: 형식 유효 + 파생값 일치 ≠ 전/후 동일. 같은 카메라 3쌍 차 0, 다른 카메라 15쌍은 비교 불가, 월드 좌표 차 0, 카메라 고정 재투영으로 차 소멸. 정본에 허용오차 없음 → 허용 통과 주장 철회. 1회차 증거 파일은 건드리지 않았다.

## 5. R1-4 (P2) T1-f 독립 복원성
- 격리 복사본(`state-after-T1`, `expA`, `expB`), 커밋·`git revert`·`reset`·삭제 없음.
- **A(런타임 2파일만 복원)**: `verify-logic` exit **2**, `dotnet-test.log` CS1061 4건(`DetailSurface`에 `GridPosition` 정의 없음, 테스트 117/158/181/212행; 참조 10곳). 로직 테스트 스위트 전체가 빌드되지 않는다. `tools/required-tests.txt`는 신규 6개를 계속 요구한다. `check-view-compile` PASS.
- **B(런타임 + `DetailSurfaceGridPositionTests.cs`(+meta) 제거 + `required-tests.txt` T1 줄 복원)**: `verify-logic` PASS **1454/1454**(= T1 직전 값), requiredMissing 0. `check-view-compile` PASS.
- 대조(control): 현재 상태 PASS 1460/1460. `DetailWorld.Collision.cs` SHA `92e7b8d5…`는 모든 복사본 동일, `_collisionMode` 7회 유지.
- **권고: 옵션 B**(런타임 2파일 + 직접 의존 테스트 파일(.meta 포함) + `tools/required-tests.txt`의 T1 6줄을 **한 커밋 단위**). 옵션 A는 트리를 빌드 불가로 만든다.
- 필수 목록 파일에는 사용자의 다른 변경이 섞여 있을 수 있어 커밋 시 T1 6줄만 단위에 넣는지 확인해야 한다(`git add -p`). 실제 커밋·`git revert`는 미검증(승인 안 됨). Unity `-Batch`는 격리 복사본에서 돌리지 않았다(dotnet 로직 + 뷰 컴파일만).

## 6. T1-a~g 조건표 (갱신)
| 조건 | 상태 | 이번 회차 근거 |
|---|---|---|
| T1-a 화면 배치가 높이 보존 | 유지 + H2 보강 | 1134행 오차 ≤ float32 해상도, PRE=POST |
| T1-b 물리 경로 불변 | 유지 | `Collision.cs` SHA 동일, `_collisionMode` 7회, `ToCanonical` 위치(`DetailWorld.Collision.cs`) 동일 |
| T1-c 경계 연속·이음 | 유지 + H3 보강 | 이음 표시 간격 0, PRE=POST 1740행 |
| T1-d 소품 접지 | 유지 + H3 보강(침하 열 소품은 미검증) | 간격 오차 ≤ 1.17e-4 |
| T1-e 회전·복원 | 유지 + H3 | 복원 배치 = 초기 |
| T1-f 단독 복원 | **옵션 B 권고, 실험 완료** | §5 |
| T1-g 단면/카메라/접지 불변 | 유지 + H5 보강 | 좌표 차 0, 복원 후 누락 0, 접지·카메라 0 |

## 7. 직접 회귀
- 런타임 SHA256 앞 16자: `DetailSurface` `6ad9833d25d166ed`, `DetailWorld` `7855294033cdf08c`, `Collision` `92e7b8d5e7f1d184`, 테스트 `a3df8351ff2a49df`, `required-tests` `21cd520d22ea91e2`(`diff/preservation-sha.txt`). 이번 회차 런타임 변경 0.
- 수집기: `screen-collector.cs` `54906d32a42b0309`, `collision-collector.cs` `60a92f5357dfde2d` 불변.
- 1회차 증거(`20261217-1715-T1-r1`: 748파일, `…1520-T1-pre-baseline`: 717파일): 이번 회차 시작 이후 수정된 파일 0(`diff/round1-evidence-unchanged.txt`; 해시 매니페스트는 원래 없어 수정 시각 기준임).
- 필수 테스트: 누락 0(verify-logic·Batch).
- `ToCanonical`·`_collisionMode` 보존: 위 표.
- U-5 Unity 경고: 이번 세션 새 경고는 Hero 머티리얼 SRP Batcher 2건과 섀도 아틀라스 로그뿐이며 T1과 무관한 기존 경고로 판단(원인 분석은 하지 않았다).
- A2: `check-a2.ps1` 합산 exit 0(`cmd/check-a2.console.txt`).

## 8. 미검증·한계
| 항목 | 원인 | 재검증 방법 |
|---|---|---|
| H2/H3 파괴 복사본 검출 증명 | 새 테스트를 추가하지 않아 해당 없음. 기존 6테스트의 검출력은 1회차 고립 결함 주입으로 수용됨 | 필요 시 새 테스트 추가 + 의도 버그 복사본 |
| H3 면 가장자리 실엔진 "전" 화면 | T1 이전 에디터 복사본에서 같은 3점을 찍지 않음 | `cube-t1fx` 복사본에서 같은 `h3-heights.cs`·`run-*.cs` 로 촬영 비교 |
| 침하≠0 열 위 소품 간격 | 프로브가 침하 열에 소품 행을 만들지 않음 | 프로브에 입구 열 소품 행 추가 |
| H5 점 A, 다른 시드 | 시간 | `h5-run.ps1 -Point A` |
| `tickLiveness` | 정본상 T3 이월 | T3 |
| 실제 커밋/`git revert` | 승인 안 됨 | 디렉터 승인 후 |
| T1-f 옵션 B Unity `-Batch` | 격리 복사본 배치 미실행 | 격리 복사본에서 `verify.ps1 -Batch` |
| H3 표시 허용오차 | 정본에 값 없음 | 디렉터/정본 결정 |

## 9. HO-27 외부 검토 반영
HO-27(수용 범위의 T1 한정)에 따라 T1 범위 밖은 건드리지 않았다. 허용오차·`tickLiveness`·T2/T3 계약은 새로 정하지 않았고, 정본에 없는 PASS 기준은 만들지 않았다. 판정 요청은 `external-review-request.md`.
