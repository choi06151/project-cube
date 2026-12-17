# A2 r2 처리 기록 (외부 독립 재검토 대기)

기준: `docs/architecture-v2-a1-r2.md`(r2.3). 상태: **A2 r2 자체 검증 완료, 외부 독립 재검토 대기**(A2 최종 통과 아님). T1 미착수.
수정 전 FAIL 증거: `production/evidence/20261217-A2-r2-fail-before/`(review-r2-before.txt: 93개 중 통과 42·실패 51, repro-before.txt: 일치 3/20).
수정 후: `repro-after.txt` 일치 20/20, `review-r2.test.js` 97/97, 전체 444/444.

| 지적 | 판정 | 독립 확인(근거) | 처리 |
|---|---|---|---|
| P1-A 충돌 `low` 자료형 | 수용 | 게임 `low` 는 int(-1 또는 층 수)인데 판정기·테스트는 boolean 가정. 게임 소스 대조 테스트로 고정 | `low` 를 int32 로 검증, `full`↔`low` 도달성(full→low≥0, !full→-1) |
| P1-B 증거 1건 누락이 G 전체 무효화 | 수용 | 행·필드 단위 결함이 `G.*` 를 모두 notrun 으로 만들어 독립 회귀(1)를 가림 | 수집기 전체 불신(C1~C6)만 G notrun, 행·필드 결함은 키 단위로 2 |
| P1-C 필수 증거·정확 일치 | 수용 | readable/hasCollider/sharedMesh 누락, vertexCount/indexCount 변경이 통과 | FIELDS 표로 필수·형식 검사, 정점·인덱스 수 정확 일치(G3) |
| P2-A 잘못된 입력 예외 | 수용 | `expected.formulaKeys` 문자열 등에서 예외 | 안전 접근 + `V.guarded`(최후 방어). 주 경로가 guarded 에 의존하지 않음을 테스트 |
| P1-5 단면 시간·증거 | 수용 | hold.frames=1, E=-1 이 통과 | hold N=60 미만은 미검증, 엄격 자료형 |
| P1-6 필수 테스트 skip 통과 | 수용 | skip·todo·취소가 통과 | `lib/selftest.js` 로 분리, 실제 `node --test` 시나리오로 검증 |
| P2-1 CLI/내부 종료 코드 | 수용 | notrun 만 있는 스위트를 CLI 가 0 으로 집계 | `V.combineSuites`(실행 0건 스위트 제외, 모두 미실행이면 2). `--skip-dotnet` 은 미검증 2 |
| P2-2 px/py 누락·단방향 | 수용 | 누락 시 조용히 건너뜀 | 양쪽 값 유효성 검사, 누락·마커는 2 |
| P2-3 정상 +Y 오거부 | 수용 | 법선=viewUp 인 +Y(번호 3)를 복사로 오판 | 번호·법선 일치 시에만 정상(CV3.faceForm 추가) |
| P3-1 검증 문서 경로 손상 | 수용 | 백슬래시 소실 | 문서 6개 복구, 경로 존재·BOM 테스트 |

## 기존 판정의 변경(투명 기록)
- r1 테스트 한 곳(`review-r1.test.js` ~298행)의 기대 `G.*:notrun`(행 단위 증거 결함)은 **r2 가 대체한 규칙**(키 단위 2)에 맞춰 단언만 수정. 종료 코드 2 는 동일.
- `physical.test.js` 의 `low` 입력을 boolean→int 로 변경(기대 종료 코드 불변).
- P0 기준선에서 `notCollected` 마커를 결함으로 본다(엄격화). 변경 측에서는 필드 한정 비교 불가(2).
- 기대 종료 코드를 구현에 맞춰 바꾼 경우 없음. A1 원본 픽스처·증거·게임 코드 무변경.

## 추가 결함(구현 중 발견)
- 기준선에서 도달 불가한 G7 이 G3 거짓 실패를 냈음 → 키 단위로 건너뜀.
- `readable` 마커 미검출 → markOther 처리.
- OV2 가 OV1 결함 시 3 을 내던 회귀(HO-31) → OV1 결함이면 notrun.
- 문서 손상 수정 중 CR 문자 삽입 → `verification.md` 에서 복구.
