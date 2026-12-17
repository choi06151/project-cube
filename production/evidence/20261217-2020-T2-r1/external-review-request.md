<!-- 양식: .agents/skills/cube-terrain-review/templates/review-request.md. 값은 실제로 확인한 것만 적었다. 자체 검증은 외부 독립 검토가 아니다. -->
# 외부 독립 검토 요청 — T2 1회차

## 1. 요청 범위
- 검토 대상 단계·회차: T2(물리/화면 경계 분리, `_collisionMode` 제거) 1회차.
- 이번 회차가 확인받고 싶은 범위(한정 문구): 시드 1900592945·슬롯 6·면 0,0,-1·기준점 A/B/C에서 측정한 범위 안에서, (a) 충돌 메시·화면 메시·좌표가 변경 전과 같은지, (b) `_collisionMode`가 다른 가변 상태로 대체되지 않고 제거됐는지, (c) 복원 코드 제거가 근거 있는지, (d) 미검증으로 적은 항목이 정직하게 분류됐는지. 이 범위 밖(다른 시드·면·군계, 이동 감각)은 요청하지 않으며 통과로 읽지 않기를 요청한다.
- 이미 통과해서 재검토 대상이 아닌 범위: T1(3회차 외부 독립 재검토 최종 "통과", 증거 `production/evidence/20261217-1912-T1-r3/`). T1 이월 항목(H=0 띠 전후, 원시 정점 배열 비교, cornerLL 픽셀 차 원인, 이전 증거 11개 미검증 파일, E-1~E-3)은 T2에서 다루지 않았다.
- 직전 회차 지적과 처리: T2는 1회차이므로 해당 없음. T1 3회차 지적(R3-1, R3-2)은 T1 문서 정정으로 처리했고 T1 최종 통과로 종결됐다.

## 2. 읽을 순서와 정본
| 순서 | 파일 | 이유 |
|---|---|---|
| 1 | `docs/architecture-v2-a1-r2.md` §2(`_collisionMode` 전수 표·제거 후보)·§2.5(완료 조건 7개) | T2 정본 |
| 2 | `production/evidence/20261217-2020-T2-r1/README.md` | 한 일·결과·미검증·환경 문제 |
| 3 | `survey/callpath-survey.md` | 호출 경로 전수 조사(14곳, 장소 모서리 캐시 발견, 버퍼 도달 조사) |
| 4 | `changed-files.md` + `git diff -- Assets` | 실제 변경(10파일)과 전/후 SHA |
| 5 | `baseline-pre/v1-v2-compat.txt`, `tools/cmp-v1-v2.js` | 수집기 v1↔v2 사전 비교 |
| 6 | `after-stage1/`, `after-stage2/` `eval-pre-post.txt`, `tools/eval-pre-post.js` | 사전/사후 판정 87건(판정 규칙 포함) |
| 7 | `review.md` | ①~⑦ 표, 남은 공유 쓰기, 자체 결함 |
| 8 | `tools/collectors/t2-suite.cs`, `run-t2.ps1`, `screen-collector-t2.cs` | 측정 도구(게임 런타임과 분리, 리플렉션 읽기 전용) |

## 3. 변경 내용
| 변경 파일(실제 diff·해시 기준) | 변경 요약 | 요청 범위 안? |
|---|---|---|
| `DetailWorld.cs` | 필드 삭제·`ToPosition`→`GridPosition`·용도 인자 전달·화면 전용 호출부 분기 | 예 |
| `DetailWorld.Collision.cs` | `BuildPurpose` enum, `PositionFor`, 충돌 소품 `ToCanonical`, `BuildCollisionChunk`의 모드 set/reset·버퍼 복원 코드 제거 | 예 |
| `DetailWorld.ChunkVoxels.cs` | 생성자 용도 인자(`nearCave`·`passageChunk` 가드는 Screen일 때만) | 예 |
| `DetailWorld.BiomeProps/CaveDecor/Clumps/Litter/PropShadow/SetPieces/Trees.cs` | 내부 모드 가드 제거·용도 인자 전달 | 예 |
| `tools/a2/rules/architecture-rules.json`, `docs/architecture.md`, `docs/harness/a2-checks.md` | A2-4 주석·문서 현행화 | 예(문서·도구) |
| `tools/collectors/{run-t2.ps1,t2-suite.cs,screen-collector-t2.cs}` | T2 측정 도구(신규, 검증 전용) | 예 |
- 변경하지 않은 것과 증거: `ToCanonical`·`ProjectCanonical`·`UpdateCollision`/`HasUsableCollision` 시그니처, 기존 수집기 v1(`screen-collector.cs`)·`collision-collector.cs`. 좌표·메시 사전/사후 해시 일치(`after-stage2/eval-pre-post.txt`).
- 사용자의 기존 작업 트리 변경 보존: 보존(T1 정정 문서 8개 포함). 커밋·푸시·파일 삭제 없음.

## 4. 자체 검증 결과 (외부 검토가 아님)
| 검사 | 실행 방법 | 결과·수치 | 증거 경로 | 한계 |
|---|---|---|---|---|
| 사전/사후 동일성 | `t2-suite.cs`·`screen-collector-t2.cs` 세션(점 A/B/C × 스위트·자연) → `eval-pre-post.js` | 87/87 일치(2단계 최종) | `after-stage2/eval-pre-post.txt` | 한 시드·한 면·3점, 청크 격자 한정. 카메라계열 값은 최대 5.49e-4 차(분류만 하고 허용치는 정하지 않음) |
| ⑤ 버퍼 불변 | 복원 코드 제거 후 441키×2플래그 충돌 빌드 전후 | 변화 0건(880~882 빌드/지점) | 같은 파일 ⑤buf | 1단계(복원 코드 있음)의 ⑤는 증거로 쓰지 않음 |
| `verify-logic.ps1` | dotnet | 사전·사후 1460/1460, 종료 0 | `20261217-204028-logic-T2-pre`, `20261217-222531-logic-T2-post` | Unity 러너 대체 아님 |
| `verify.ps1 -Batch` | Unity EditMode | 사전·사후 1460/1460, 종료 0 | `20261217-204317-T2-pre`, `20261217-222808-T2-post` | 새 테스트 없음(T2에 새 순수 계산 없음) |
| `check-a2.ps1 -Suite arch -Stage T2` | 정적 규칙 | 사전 종료 1(5/6, A2-4 fail) → 사후 종료 0(6/6) | `cmd/pre-check-a2-arch-T2-FAIL.txt`, `cmd/post-check-a2-arch-T2.txt` | 이름 `_collisionMode`만 검사 |
| `check-view-compile.ps1` | 컴파일 점검 | errors=0 | `cmd/pre-/post2-check-view-compile.txt` | 실행 아님 |
| Unity 콘솔 | 세션 후 `console status` | `groundTruth.consoleErrors` 전후 0 | `*/raw/console-after-*.json` | 버퍼 `counts.error:1`은 변경 전부터 있던 항목 |
| 시각 | `captures/post-C-natural-game.png` 열어 확인 | 정상 렌더 1장 | `captures/` | C 1지점 정지 화면, 변경 전 캡처 없음 |

## 5. 미검증·한계·결정 대기
- 미검증(원인, 재검증 방법): H6 면 전환·모서리 이동, H3 경계·소품 접지 캡처(A/B/경계), H4 캐릭터 이동 동적 확인, 측정 범위 밖(다른 시드·면·군계), `_fineJagged` 동적 확인 — 표는 `README.md` §7. 장소 모서리 캐시 공유 쓰기는 T2에서 바꾸지 않았고 ④에서 결과 동일(`review.md` §4).
- 자체 결함·주의: 1단계 ⑤ 무효 판정 후 재측정, 비교 도구 카메라 분류 보정 이력, 세션 반복 측정 부족(`review.md` §5).
- 환경 문제: 수집 세션 실패 3건(CLI 출력 형식 변경)·태그 충돌 1건 보존(`baseline-pre/aborted-*`), 게임 뷰 크기 변동 1회, D: 드라이브 오류로 에디터 정지 1회(`README.md` §8).
- 디렉터 결정 대기(AGENTS.md §6): 커밋 단위(B안 권고), H3·viewport 허용 오차, 가장자리 외형 의도. 이번 T2에서 결정하지 않았다.

## 6. 검토자에게 요청하는 것
- 판정 어휘와 회신 양식: `.agents/skills/cube-terrain-review/templates/review.md`(통과 / 수정 후 재검토 / 증거 부족 / 디렉터 결정 필요 중 하나).
- 특히 봐 달라는 점: (1) `PositionFor`·용도 인자가 "다른 이름의 공유 모드"가 아닌지, (2) 호출부 분기로 충돌 전용·화면 전용 소품 동작이 보존됐는지(소스 대조), (3) 카메라계열 분류가 메시·배치 판정을 가리지 않는지, (4) 미검증 분류의 적절성.
- 검토 범위 밖 관찰은 따로 적어 달라는 요청.
- 현재 상태 한 줄: **T2 1회차 구현 및 자체 검증 완료, 외부 독립 검토 대기, T3 착수 보류.**
