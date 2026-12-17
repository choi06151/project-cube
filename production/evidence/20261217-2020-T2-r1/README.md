# T2 1회차 — 물리/화면 경계 분리 (`_collisionMode` 제거)

상태: **T2 1회차 구현 및 자체 검증 완료, 외부 독립 검토 대기, T3 착수 보류.** 이 문서는 자체 검증 기록이며 외부 독립 검토가 아니다.
작성일: 2026-12-17. 기준 HEAD: `9dcfad29`(작업 트리에 T1 정정 문서·T2 변경이 미커밋 상태, 커밋·푸시·파일 삭제 없음).

## 1. 한 일
- `DetailWorld._collisionMode` 필드(쓰기 1곳·읽기 12곳·6파일)를 **필드째 삭제**했다. 다른 가변 필드로 옮기지 않았고, 프로퍼티·범위 객체로 감싸지 않았다.
- 용도를 `enum BuildPurpose { Screen, Collision }`(값 하나, `DetailWorld.Collision.cs`)로 공통 경로의 **인자**로 전달한다: `ChunkVoxels` 생성자, `AddColumn`, `AddBandColumn`, `AddMissingWalls`, `AddCausewayStone`, `BuildSetPiece`, `EmitVoxels`. `AddColumn`은 복제하지 않았다.
- `ToPosition`은 화면 좌표(`DetailSurface.GridPosition`)만 돌려준다. 물리 전용 경로(`AddTrunkCollision`·`AddBoulderCollision`·충돌 소품)는 `ToCanonical`을 직접 부른다. `ToCanonical`↔`ProjectCanonical` 계약은 건드리지 않았다.
- 화면 전용 소품(`TryAddTorch`·`TryAddCaveDecor`·천장면·`AddLitter`)은 **호출부에서** `purpose == Screen`일 때만 호출한다. 충돌 전용 소품(`AddBoulderCollision`)과 세트피스 충돌 필터는 유지했다.
- `BuildCollisionChunk`의 화면용 공유 버퍼 4개 복원 코드(try/finally)를 **제거**했다(2단계). 근거: 호출 경로 조사 §4(정적) + 복원 코드 없는 상태의 동적 측정(⑤, §4 표).
- 하지 않은 것: 이름만 바꾸기, 범위 객체/임시 인스턴스 필드, 새 추상화·인터페이스·컨텍스트 타입, 역변환·접지 동시 변경, T3 이후 작업.

## 2. 읽을 순서
1. `survey/callpath-survey.md` — 호출 경로 전수 조사(14곳 표, 14곳 밖의 읽기·쓰기, 장소 모서리 캐시 발견, 버퍼 도달 조사, 설계 결정).
2. `baseline-pre/` — 변경 전 기준선(`v1-v2-compat.txt`: 수집기 v1·v2 비교, `raw/`: 세션 원본).
3. `changed-files.md` — 변경 파일과 전/후 SHA.
4. `after-stage1/eval-pre-post.txt`, `after-stage2/eval-pre-post.txt` — 사전/사후 판정 87건씩.
5. `review.md` — 완료 조건 ①~⑦ 표, 미검증·남은 공유 쓰기.
6. `external-review-request.md` — 외부 검토 요청서.

## 3. 선행 조건 (게임 코드 변경 전)
| 조건 | 결과 | 증거 |
|---|---|---|
| (4-1) 호출 경로 전수 조사 기록 | 완료. 새로 발견한 공유 쓰기 1건(장소 모서리 캐시) 설계에 반영 | `survey/callpath-survey.md` |
| (4-2) 수집기 v2 준비, 같은 변경 전 HEAD에서 v1과 비교 | 시간에 따라 변하는 조명 값(v1끼리도 다름)을 빼면 v1#1=v1#2=v2#1=v2#2 | `baseline-pre/v1-v2-compat.txt`, `tools/cmp-v1-v2.js` |
| (4-3) 변경 전 기준선 | 화면 메시, 충돌 메시(굴 속/지표), 좌표·왕복, 순서 교환, 끼어들기, 버퍼, 필수 테스트, 콘솔 | `baseline-pre/raw/`, `cmd/pre-*.txt` |
- 변경 전 수집기·소스 SHA: `baseline-pre/raw/meta-*.json`, `pre/source-sha256.txt`.

## 4. 결과 요약 (측정 범위: 시드 1900592945·슬롯 6·면 0,0,-1·기준점 A/B/C 3곳)
| 항목 | 결과 | 비고 |
|---|---|---|
| ① 충돌 메시 동일 | 사전=사후 (굴 속 9청크·지표 25청크 해시, `CollisionBuilds` 증가량, 자연 상태 충돌 수집 3곳) | 한 지점당 충돌 청크 수만큼만 측정 |
| ② 화면 메시 동일 | 사전 v2 = 사후 v2 (메시·배치·버퍼 키 전부) | 카메라계열 값은 최대차 5.49e-4(세션마다 다른 카메라 정착, 허용치 없이 측정만 기록) |
| ③ 순서 교환 | 24행/지점, 화면→충돌 vs 충돌→화면 및 반복 모두 사전=사후, 사후 equal 전부 참 | |
| ④ 끼어들기 | 96행/지점(단계 voxels·corners·mid·late), 사후 equal 전부 참, 사전=사후 | |
| ⑤ 버퍼 불변 | **복원 코드 제거 후** 4개 버퍼 변화 0건(두 플래그, 880~882 빌드/지점), 사전=사후 | 1단계(복원 코드 있음)의 ⑤는 쓰기가 가려지므로 증거로 쓰지 않는다 |
| ⑥ 좌표 | `ToCanonical`/`ProjectCanonical` 해시 사전=사후, 왕복 최대오차 0.078125(사전=사후, 새 오차 아님), 7,910표본 | `ToPosition` 해시도 사전=사후 |
| ⑦ 필드 제거 | `_collisionMode` 소스 참조 0, A2-4 T2 단계 pass(변경 전 fail), 새 가변 필드 없음(새 타입은 값 enum 하나) | 이름만 보는 규칙의 한계는 review.md |

## 5. 검사 수치와 종료 코드
| 검사 | 변경 전 | 변경 후 |
|---|---|---|
| `tools\verify-logic.ps1` | 1460/1460, 종료 0 (`20261217-204028-logic-T2-pre`) | 1460/1460, 종료 0 (`20261217-222531-logic-T2-post`) |
| `tools\verify.ps1 -Batch` | 1460/1460, 종료 0 (`20261217-204317-T2-pre`) | 1460/1460, 종료 0 (`20261217-222808-T2-post`) |
| `check-view-compile.ps1` | errors=0 | errors=0 |
| `check-a2.ps1 -Suite arch -Stage T2` | **종료 1, 5/6, A2-4 fail(7개 파일)** (`cmd/pre-check-a2-arch-T2-FAIL.txt`) | 종료 0, 6/6 (`cmd/post-check-a2-arch-T2.txt`, `post2-…`) |
| `check-a2.ps1` 전체(기본 단계) | — | 종료 0 (A2-4는 단계 게이트로 notrun 1 — T2 단계 실행으로 보완) |
| Unity 콘솔 `groundTruth.consoleErrors` | 0 | 0 (컴파일 실패 없음) |
- 계산 작업 TDD: T2에 **새 순수 계산이 없다**(용도 인자 전달·호출 분기). 따라서 새 계산 테스트의 FAIL→PASS는 없다. 대체 FAIL→PASS 증거는 A2-4(변경 전 fail → 후 pass)이며, 사전/사후 판정 87건은 동일성 검증이다(`tools/eval-pre-post.js`). 이를 새 계산 TDD로 주장하지 않는다.

## 6. 시각 확인
- `captures/post-C-natural-game.png`를 열어 확인했다: 기준점 C에서 주인공이 타일 위에 서 있고 주변 컷어웨이 원이 정상으로 그려지며 틈·깨진 면은 보이지 않는다. **한 지점의 정지 화면 1장**이며 변경 전 캡처는 없다(화면 메시 동일성은 해시로 입증). 면 전환·모서리 이동은 시각으로 확인하지 못했다(§7).

## 7. 미검증 (원인, 재검증 방법)
| 항목 | 원인 | 재검증 |
|---|---|---|
| H6 면 전환·모서리 이동 감각 | 이동·면 전환을 구동하는 수집 절차가 하네스에 없고 T2에서 만들지 않았다 | 면 경계로 이동시킨 뒤 전후 캡처·충돌 질의 비교(변경 전 HEAD는 `git stash` 금지, 별도 워크트리 사용) |
| H3 경계·소품 접지의 화면 확인 | 캡처는 C 1장. A/B와 경계 인접 지점의 캡처 없음 | A/B/경계 지점 캡처를 변경 전후로 확보 |
| H4 물리 좌표·접지 동적 이동 | 충돌 메시 해시·좌표 해시는 같으나 캐릭터를 움직여 본 것은 아님 | `CapsuleMotor` 이동 시나리오 변경 전후 비교 |
| 측정 범위 밖 | 시드 1개, 슬롯 1개, 면 1개, 기준점 3곳, 청크 격자(stride 8)+주변 9×9 | 다른 시드·면·군계에서 같은 스위트 실행 |
| `_fineJagged`(화면 나무 전용 동기 임시 플래그) | 호출 경로 조사에서 빠졌고 리뷰 중 발견. 정적으로만 확인(동적 미측정) — review.md §4 | 충돌 경로 도달 여부를 동적으로 확인하려면 충돌 빌드 전후 `_fineJagged` 값 관찰 |
| 장소 모서리 캐시(`_placeCorners*`) | 충돌 경로가 캐시를 갱신(사전·사후 모두 changed=true). T2에서 바꾸지 않음. ④ 끼어들기에서 결과 동일 | 후속(T3/T4) 결정 대기 — review.md §4 |

## 8. 실행 중 겪은 문제 (환경, 판정 기준 변경 없음)
- 수집 세션 처음 3회 실패: unity CLI 1.3.0이 결과를 `data.result` 봉투 없이 출력하도록 바뀌었다. `run-t2.ps1`에 봉투 유무 겸용 처리만 추가했다. 실패 기록은 `baseline-pre/aborted-first-entry`, `aborted-second-entry`, `aborted-third-entry`(+`WHY.txt`)에 보존. 수집기(.cs)와 판정 기준은 바꾸지 않았다.
- 자연 세션이 스위트와 같은 태그를 써서 meta 덮어쓰기 금지에 걸려 즉시 실패: `aborted-natural-tagclash`(+`WHY.txt`), N1로 재실행.
- 변경 후 v1 수집기는 필드 삭제로 실패(`after-stage*/raw/fail-*-screen-collector-*.json`). 구조적으로 예상된 결과이며 증거로 남겼다. v2는 `collisionMode`를 `notApplicable`(구조적)로 기록한다.
- 변경 후(1단계) B 두 번째 수집에서 게임 뷰 크기가 1920×1080→528×924로 바뀌어 있었다(원인 미관측, 에디터 창 크기로 추정). 같은 세션 첫 수집은 1920×1080이고 나머지 키는 모두 일치. 판정에서 제외하지 않고 환경 기록으로 별도 표기했다.
- 2단계 재컴파일 중 Unity 에디터가 응답 없이 멈췄고 D: 드라이브 읽기 오류(`disk 51`)와 겹쳤다. 사용자 승인으로 강제 종료를 시도했고 재부팅 후 정상화됐다. 이번 코드 변경이 원인이라는 증거도 아니라는 증거도 없다(같은 변경으로 재컴파일·전체 검증이 정상 통과). 재부팅 전후 변경 전 기준선과 1단계 결과는 영향받지 않았다(2단계 세션은 새로 측정).
- 비교 도구 판정 규칙 보정 이력: 카메라계열 키(`camera.pos/view/rot`, `*viewport*`)는 허용치를 정하지 않고 최대 차이를 기록하는 분류로 처리했다. 처음에 `camera.rot`가 빠져 A에서 2건이 불일치로 나왔고(값 차 3e-8), 같은 분류에 추가했다. 이 분류는 메시·배치·버퍼 키에는 적용되지 않는다.

## 9. 사용자 결정 대기 (AGENTS.md §6) — 이번 T2에서 결정하지 않음
- 커밋 단위(B안 권고), H3·viewport 허용 오차, 가장자리 외형 의도, T1 이월 항목(H=0 띠 전후, 원시 정점 배열 비교, cornerLL 픽셀 차이 원인, 이전 증거 11개 미검증 파일, E-1~E-3).
