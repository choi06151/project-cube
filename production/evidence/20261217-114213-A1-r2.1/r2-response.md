# A1 r2 외부 검토(수정 후 재검토, 7건) → r2.1 대응표
| # | 지적 | 독립 재확인 | 판정 | 수정 위치(3부 정본) |
|---|---|---|---|---|
| P1-1 | `_covered`를 `InCave`·`IsArrivalReady`로 대체 | 소스: InCave=`_cutaway!=null`(529), CaveSeeThrough=`_covered∨_cutaway`(535), 쓰기 2곳 다른 식(789 IsCovered / 996 InCaveSpace). 원본(`t0-observed-states.txt`): A covered=true·inCave=false, B1·B3 inCave=true·worldCutawayNull=true | 수용 | §3.1, §3.1.1(의미 키 9개·상황표·미수집) |
| P1-2 | T1-b 충돌 해시 기준선이 T2부터 수집으로 기록 | 소스: `10-snapshot.cs` MeshCollider 0건(T0 수집기 어디에도 없음) | 수용 | §1.3 T1-b, §3.4, §3.4.1(수집 형식, T1 시작 조건) |
| P1-3 | 강제 단면: 사본 의존, A/B 위치 상이 | 소스: 1018 DiffersFrom가 사본에 의존. A 침하7·B 침하1·위치 상이(원본) | 수용 | §3.3(검사 A/B 분리, T3 게이트, 자동 승인 금지), §3.4.2 |
| P2-1 | 부동소수점 연산 순서 | 소스: `h += (int HeightAt − int ref)`(543). 반례 재계산 `float-order-check.txt`: 2288.300048828125 vs 2288.2998046875, 차 0.000244140625 | 수용 | §1.2, §1.3 T1-a, 2부 N1 |
| P2-2a | 필수 테스트 547→546 | `required-tests-count.txt`: 548줄·유효 546·중복 제거 546. 547은 BOM 주석 줄을 센 오류 | 수용 | §5.4, A2-11 |
| P2-2b | 해상도 분리 | 원본(`camera-resolution-check.txt`): 스냅샷 1920×1080, ring 1280×720 2항목, PNG 1280×720, 행렬 동일, 항목-캡처 연결·픽셀 원점 기록 없음 | 수용 | §5.1, §5.1.1, §3.2 |
| P2-2c | 미발동 vs 실패 | 두 서술이 상충(§5.3 vs A2-8) | 수용 | §5.3(표본 없음 3·미발동 2·필수 호출 누락 1), A2-8 |
정정한 외부 의견 없음.
