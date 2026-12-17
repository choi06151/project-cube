# T1 2회차 — 외부 검토 1회차 잔여(R1-1~R1-4) 처리와 자체 검증

상태: **T1 2회차 수정 및 자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류.** (외부 검토 통과를 자체 선언하지 않는다. 커밋·푸시·`git revert` 없음.)

## 한 줄 결론
- **런타임은 이번 회차에 바꾸지 않았다.** `DetailSurface.cs` `6ad9833d…`, `DetailWorld.cs` `78552940…`, `DetailWorld.Collision.cs` `92e7b8d5…`(T1 전과 동일) — `diff/preservation-sha.txt`, `diff/runtime-vs-HEAD.diff`(HEAD 대비 +24/−9, 1회차와 동일).
- R1-1·R1-2는 결함을 찾지 못했다(수용 항목 재개방 없음). R1-3은 1회차 README 문장이 **과대 해석**이었음을 인정하고 정정한다. R1-4는 실험으로 **커밋 단위 B**를 권고한다.
- 이번 회차에 바뀐 파일은 **증거 폴더 안의 새 파일뿐**이다(+ `production/state.md`, `production/architecture-v2-progress.md`).

## 항목별 결과
| 항목 | 판정 | 핵심 | 상세 |
|---|---|---|---|
| R1-1 H5 단면 OFF→ON→OFF | 확인됨(주 실행 B-s4). 보조 B-s3·B-s2·C-s1 | 공통 표본 51/51 전 상태 존재, 좌표 최대 차 0(표시·정규), 소품 24개 ID·위치 차 0, 주인공·착지·카메라 변동 0, 복원(R) 후 누락 0. `judgeCutaway` 4회 모두 exit 0, `tickLiveness='notProven'` | `r1-1-h5/` (`analysis-B-s4.md`), review.md §R1-1 |
| R1-2 H2 높이 보존 | 확인됨 | 1134행 전부 \|관찰−기대\| ≤ 1.02e-4 블록(float32 해상도 1.22e-4 이내), PRE=POST 비트 동일 | `r1-2-h2h3/h2h3-measurements.md` |
| R1-2 H3 경계·소품 | 확인됨(수치) + 실엔진 캡처 3장(해석 한계 있음) | 이음선 표시 간격(공통 h) 0, 소품 밑면 간격 최대 1.17e-4, 경계 밖 장식 0, PRE=POST 1740행 비트 동일 | 같은 파일, `r1-2-h2h3/captures/` |
| R1-3 viewport 정정 | **정정**(1회차 문구 철회) | exit 0 은 형식·`inFrustum` 재계산 일치일 뿐 전/후 viewport 동일성 판정이 아님 | `r1-3-viewport/`, 아래 정정문 |
| R1-4 T1-f 단독 복원성 | 실험 완료 | A(런타임만) 컴파일 실패 exit 2, B(런타임+테스트+필수목록) 1454/1454 PASS | `r1-4-restore/` |

## R1-3 정정문 (1회차 증거는 수정하지 않았다)
1회차 `20261217-1715-T1-r1/README.md` 48행의 "정본 §5.7.3 투영 허용 비교가 exit 0"은 틀린 표현이다. 이유:
1. **형식 유효성**: `tools/a2/lib/schema.js` `visibilityDefects` 는 viewport 가 유한 float32 3개인지와 `inFrustum` 이 `z>0 && 0≤x,y≤1` 재계산과 같은지만 본다. exit 0 은 이것을 뜻한다.
2. **파생값**: `inFrustum` 뒤바뀜 0건은 확인했다(888표본).
3. **실제 전/후 차**: 비교기(`SAMPLE_FIELDS`)에 viewport 가 없다. 직접 계산하면 카메라 행렬이 같은 쌍(A N1 3쌍)은 차 0, 나머지 15쌍은 카메라 view 행렬이 달라(SmoothDamp 꼬리) viewport 최대 차가 x 7.69e-4, y 1.20e-3, z 1.17e-3이다. 월드 좌표 차는 전부 0이고, 카메라를 고정해 다시 투영하면 차가 사라진다(재투영 잔차 ≤ 8.29e-5 = 내 계산의 잡음 하한).
4. **비교 조건**: §5.2 에 따라 카메라가 다른 15쌍은 화면 읽기 비교의 조건 불일치(**비교 불가**)이며 "허용 통과"가 아니다. C 점 동굴 바닥 5표본은 양쪽 `noFloor`라 viewport 자체가 없다(30건 비교 불가).
5. **정본 허용 여부**: 정본(A1 r2 §5.7.3, a2-checks)에는 투영 허용오차가 없다("viewport 범위 제약 없음"). 따라서 어떤 viewport 차도 "허용 안"이라고 주장할 근거가 없고, 이번 회차도 허용오차를 새로 만들지 않았다. 통과 기준 없음 → 수치만 보고한다.

## 폴더
| 경로 | 내용 |
|---|---|
| `review.md` | 항목별 유효성·원인·수정·검증, T1-a~g 조건표, 직접 회귀, 미검증 |
| `disposition.md` | R1-1~R1-4 처리표 |
| `external-review-request.md` | 외부 독립 검토 요청서 |
| `r1-1-h5/` | H5 원자료(raw-*), 분석(analysis-*), 캡처(captures-*), 실행 로그 |
| `r1-2-h2h3/` | H2·H3 측정표·JSON, 실엔진 캡처(`captures/`) |
| `r1-3-viewport/` | viewport 비교·재투영 |
| `r1-4-restore/` | 실험 A·B 로그와 증거 |
| `scripts/` | 이번 회차 검증 스크립트(게임 코드 아님) |
| `cmd/` | `verify.ps1 -Batch` 출력, 콘솔 |
| `diff/` | 실제 diff, 보존 SHA, 1회차 증거 불변 확인 |
| `pre/` | T1 직전 HEAD 해시 |

## 실행한 검사(요약)
| 검사 | 결과 | 증거 |
|---|---|---|
| `verify-logic.ps1` | PASS 1460/1460, requiredMissing 0 | `production/evidence/20261217-184744-logic-t1r2-logic` |
| `check-view-compile.ps1` | PASS errors=0 | — |
| `verify.ps1 -Batch` | exit 0, unity-tests PASS 1460/1460 (필수 케이스 PASS) | `production/evidence/20261217-184948-project/results.xml`, `cmd/verify-batch.stdout.txt` |
| 콘솔(실엔진 H3 세션) | 새 오류 0 (경고 2: Hero 머티리얼 SRP Batcher — 기존) | `cmd/console-after-h3.json` |

한계와 미검증은 review.md §8.
