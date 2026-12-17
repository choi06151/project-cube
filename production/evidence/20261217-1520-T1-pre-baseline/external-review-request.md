# T1 진입 외부 독립 검토 요청문

대상: CUBE T1 전 수집기·변경 전 기준선(`production/evidence/20261217-1520-T1-pre-baseline/`). A1·A2 는 승인 완료이므로 전체 재검토는 요청하지 않는다.

## 검토 범위(이것만)
1. 충돌 수집기 `tools/collectors/collision-collector.cs`가 정본 `docs/architecture-v2-a1-r2.md` §3.4.1·§5.7.1 G7 의 접근 경로·필드를 지키는지. 게임 코드에 검증 전용 API 를 넣지 않고, 공개 `ClearCollision()`·`UpdateCollision(...)` 호출과 읽기 전용 리플렉션만 쓰는지.
2. 화면 수집기 `tools/collectors/screen-collector.cs`가 T0 `10-snapshot.cs` 의 의미를 보존하고(T0 r2 비교 0), `localToWorld`(행 우선 16개)와 `subMeshRangesHash`(§5.7.2)를 올바르게 추가했는지.
3. A·B·C 각 P0 B1~B8 판정(`eval/eval-report.md` §1), 3회 이상 독립 수집·세션 간 결정성(§2), C#↔JS 해시 교차 검증(§3).
4. 반례 결과(§5·§6.2): 단일 필드 변조, 증거 누락+독립 회귀, SHA 불일치, 변환/서브메시 변화 판정.
5. 세션 절차(HO-24): 강제 수집 1회용, 화면·자연 상태는 별도 세션.
6. §3.4.3 진입 조건 1~5 충족 여부(`README.md` 표).

## 확인 방법
- `powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-a2.ps1` → 519/519.
- `node tools/collectors/eval-baseline.js` 는 기존 산출물을 덮어쓰지 않으므로 새 출력 폴더로 재평가.
- 원본 `raw/` 는 읽기 전용으로 취급한다. 수집기 SHA-256 은 `collectors-as-run/SHA256SUMS.txt`.

## 알려진 한계(`unverified-and-decisions.md`)
U1 변경 후 해시 동일성(T1 이후), U2 화면 `localToWorld` 변별력 낮음, U3 증거 누락은 복사본 변조로만 확인, U4 지상 경로 미수집, U5 Player 빌드 미검증, U8 Drive 동기화 잠금.

## 요청하지 않는 것
T1 게임 코드 변경 설계·승인, 허용 오차 신설, A1/A2 재검토.

## 결과 형식 요청
통과 / 수정 후 재검토 / 불통과 중 하나와 항목별 근거(파일·줄).
