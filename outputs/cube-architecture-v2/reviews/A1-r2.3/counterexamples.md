# 반례·기대 결과 목록 (r2.3)

전체 기대 결과는 `verdict-matrix.md`(167행, 행마다 기대/실제/일치/비정상 검사 표시)에 있다. 이 문서는 **어떤 반례가 어느 계약을 시험하는지**의 색인이다. 입력은 `fixtures/`(고정 입력)와 `scripts/run-cases*.js`(T0 변환 + 선언형 변이)에 있다. 기대 종료 코드는 계약에서 손으로 정했다.
표기: 0=통과, 1=실패, 2=비교 불가·미검증·미발동·원인 미확정, 3=표본 없음. 집계 1>3>2>0, 미실행은 집계 제외·보고에는 표기.

## 외부 지적을 직접 시험하는 반례
| 지적 | 반례(행) | 입력 | 기대 | 구 규칙 결과 |
|---|---|---|---|---|
| P1-1 | V1 | C0 실제 viewport(x,y 화면 밖) 정상 | 0 | 스키마 거부(2) |
| P1-1 | V2 | B0/far40_5 카메라 뒤 z≤0 | 0 | 거부 |
| P1-1 | V3·V7 | `geomOccluders`/`meshDist` 센티널 −1 유입 | 2 | 값으로 통과 |
| P1-1 | V4 | `notMeasured` vs 실제 0 구분 | 0 | 구분 불가 |
| P1-2 | P 19행 | presence 3×3(present·noFloor·notCollected) | 표 | present→notCollected 가 1 |
| P1-3 | I1 | ID 1개 소실 + 남은 행 좌표 필드 누락 | **1** | 2 |
| P1-3 | I2 | 기준선 0개 + 변경 후 같은 ID 2개 | **1** | 3 |
| P1-3 | I3 | 기준선 0개 + 변경 후 수집 실패 | 3 | — |
| P1-3 | I7 | 소실+NaN+notCollected+필드 누락+값 변경 동시 | 1 | — |
| P1-4 | FA1~FA11 | 단일/다중 면 계획, 활성 면 변경, 범위 밖, 소유 면 미확정 | 표 | 구분 불가 |
| P1-4 | CV2 | 변환기가 `viewUp` 을 `face.normal` 로 복사 | 1 | — |
| P1-5 | CC8 | 기대 9·유효 8·빌드 8, C 정상 | **1** | 2(수집기 무효) |
| P1-5 | CC9 | 빌드 9·공개 개수 8 | 2 | — |
| P1-5 | CC1~CC4·CC19 | 수집기 해시/경로/인자/월드 불일치(+게임 결함 동시) | 2, G 미실행 | — |
| P1-5 | CC7·CC7b | 지연 파괴 중복 키 | 그 키 2, 다른 키 G3 불일치 1 보존 | — |
| P2-1 | K4 | E≥1·caveChangedAtSet·요청 유지·소비 없음·Tick 입증 | **1** | 2(시간 초과와 겹침) |
| P2-1 | K4b | 같은 증상, Tick 미입증 | 2 | — |
| P2-1 | K5·K16 | 소비는 됨, 재빌드 진행 중 시간 초과 | 2 | — |
| P2-1 | K6·K6b | 재빌드 정체(입증/미입증) | 1 / 2 | — |
| P2-1 | K7·K7b | Tick 미진행 / timeScale=0 | 2, C1~C3 미실행 | — |
| P2-1 | K14·K15 | 복원 실패 / 소비 누락+복원 실패 | 2 / 1 | — |
| P2-2 | P 행(noFloorReason) | column·mapAbsent·mapIncomplete·unknown | column 만 정상 | — |
| P2-4 | `fixtures/hash-fixtures.json` 49건 | 해시·float32 정규화·정수·−0·범위 | JS=C# | — |
| P2-4 | M7 | 네 요소 같고 `vhash` 만 다름 | 2 | — |
| P3-1 | `out/repro-r22-sim.md` | 구 N7·R6d·N11 정적 확인 | 비검사 확인 | — |

## 보존한 기존 반례
R 18행(전체 소실·ID 불일치·중복·NaN·허용 목록), N 16행(비교 불가 계열), F 10행(좌표 필드 3×3), M0~M6(화면 메시 해시), OV1~OV5(오버레이 원점 439), C0~C3 noFloor 정상(46+5).

## 해시·직렬화 고정 입력 (49건)
`fixtures/hash-fixtures.json` — fullHash 5(정상, −0→+0, 정점 순서 교환, 색 변경, 법선·UV 없음), meshLocalHash 3(정상, 큰 인덱스, 정점 변경), subMeshRangesHash 4(정상, 순서 교환, 음수 baseVertex, 1개), vhash 3, float32 정규화 다수(`1`·`1.0`·`1E0`·`1e0`·`10e-1`·`0.1`·`0.10000000149011612`·`1.00000012`·`1.0000001192092896` 등), 정수·범위·−0·비유한 토큰. 기대값은 JS(`scripts/lib/hash.js`, `num.js`)와 독립 C#(`scripts/hashcheck`)이 **둘 다** 계산해 일치한 값이다(`out/hash-expected-js.json`, `out/hash-csharp.json`, `out/hash-crosscheck.md`).
