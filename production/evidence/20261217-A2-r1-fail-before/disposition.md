# A2 r1 외부 독립 검토 지적 처리 기록 (P1-1 ~ P1-4)

요청문이 P1-4 중간("수집기 결")에서 끊겨 P1-4 의 뒷부분과 P1-5 이후(총 10건 중 6건 이상)는 받지 못했다. 아래는 받은 4건만 다룬다. 나머지는 미처리다.

판정은 모두 **수용**(독립 재현으로 확인). 반박·부분 수용 없음.

| 지적 | 재현 | 원인 | 수정 |
|---|---|---|---|
| P1-1 vhash | 3143680.875 vs 3143680.8750001: 기존 0, 기대 1 | `compare.js` `flat()` 이 모든 비정수에 `Math.fround` 적용(double 도 축소) | 값 비교는 NORM 이 필드 형별로 정규화한 값을 그대로 비교(`same`). 고정 조건(S3)만 float32 `flat` 유지 |
| P1-2 서명·준비 상태 | recomputedSig 만 변경 → 0, settled=false → 0 | 청크 서명·ready 검사 자체가 compare 에 없었음 | `readyState`·`sigViolations` 추가(G2.ready.*, G6.sig.*, G6.sigDerived.*, G6.sigFields.*, G6.sigMarker.*). 안정화 전이면 S7 값 비교 불가 2, 다른 검사는 계속 |
| P1-3 필수 관찰 정보 | face 누락 0, scope 누락 예외, samples 누락 1, noFloor u 누락 0, null+"NaN" 2 | S3 가 face 누락을 건너뜀, scope 접근 예외, `\|\| []` 로 누락=빈 배열, noFloor 필수성 미검사, `normArr` 가 첫 오류만 보존 | `schema.js` `scopeDefects`·`faceDefects`·`scopeFaces` 를 validateObservation 과 compare 가 공유. `validateRows` 는 표 존재/빈 배열 구분·id 무효·행 형식 처리. `normArr` 가 오류 종류를 전부 보존. scope 무효여도 행 검사는 계속(조기 종료 없음) |
| P1-4 충돌 증거 | meshLocalHash·localToWorld·SHA 누락, 중복 행, 0/0/0 모두 P0=0 | 필수 증거 검증 없음, `undefined===undefined` 를 동일로 판정, 키를 Set 으로 중복 제거 | `collision.js` `runEvidence`: sha·예상 키 집합·개수·행 증거(해시 형식, localToWorld 16 유한 float32, full/low/undergroundArg, 정점·인덱스 수)·중복 복합 키. P0 는 B0·B6·B7 항목과 결정성 게이트, P1 은 C0·C1·C8 과 중복 키 C7 |

## 테스트 데이터 변경(기대값 변경 아님)
- `test/helpers/physical.js` `colRun`: 기본 충돌 실행 기록의 각 행에 `full=true, low=false, undergroundArg=true` 를 더했다. G7 필드가 필수(정본 §5.7.1 G7)가 되어, 이 필드가 없던 합성 기록은 정상 기준선으로 쓸 수 없기 때문이다. A1 픽스처 JSON 과 기존 테스트의 기대 종료 코드는 그대로다.
- `rules/required-tests.json`: `review-r1.test.js: 51` 추가.

## 증거
- FAIL(수정 전): `review-r1-before.txt` — 신규 51 중 42 FAIL(기존 296 은 전부 PASS)
- PASS(수정 후): `review-r1-after-fix.txt` — 51/51. 전체 347(= 296 + 51) 통과
- `check-a2.ps1` 전체 exit 0 (`20261217-140955-A2-r1-full`), fixtures 6종 0/1/2/2/3/2(`20261217-141008-A2-r1-selftest`), `verify.ps1 -SelfTest judge` 21/21

## 남긴 범위
- 청크 서명의 양쪽 값 비교(기준선 vs 변경 후 sig 값)는 기존 계약대로 하지 않았다(T4 의 서명 구조 변경 예외 보존). 각 쪽 내부의 stored==recomputed≥0 만 검사한다.
- 실제 Unity 수집기 실증(HO-22~27)은 기존 이관 상태 유지.
