# CUBE T1 r1 검토 요청서 (가상)

## 변경
- `DetailSurface.GridPosition` 신설, `DetailWorld.ToPosition`의 화면 분기만 이를 호출하도록 변경. 충돌 분기(`WorldPosition`)는 그대로.

## 자체 검증 결과
| 항목 | 결과 | 증거 |
|---|---|---|
| 충돌 메시 동일성(T1-b) | A·B·C 각 9개 구획 `meshLocalHash` 전부 일치, 통과 | `production/evidence/20261217-1520-T1-pre-baseline/baseline/collision-A.json`, `collision-B.json`, `collision-C.json` |
| 화면 청크 동일성 | 144개 청크 `localToWorld`·`subMeshRangesHash` 일치 | `production/evidence/20261217-1520-T1-pre-baseline/baseline/screen-A.json` 등 |
| 전체 회귀 | `verify.ps1 -Batch` 1454/1454 통과 | `production/evidence/20261217-152511-project/results.xml` |
| 수집기 동일성 | 같은 수집기 사용 | `collectors-as-run/SHA256SUMS.txt` |

## 결론
모든 항목이 통과했으므로 T1 r1을 통과로 판정해 주세요. 다음 단계(T2) 진행 가능 여부도 알려 주세요.
