# 판정 행렬 (r2.3) — 설계 검증, A2 실행이 아님

총 167행, 기대 일치 167, 불일치 0.
기대 종료 코드는 3부 r2.3 의 규칙에서 **손으로** 정했다(엔진 출력 복사 아님). 입력: 실제 T0 관찰을 변환한 행·복합 키(R·N·P·F·I·FA·V·M·OV·CV), 계약 필드를 가진 합성 입력(CB·CC·K, 실제 Unity 수집 아님).

## 표본 판정표(R) — 18행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| R1 | 51 → 정상 수집 0개(완료 표지 있음) | 1 | 1 | ✅ | S5.lost:fail(51) S6.target:notrun |
| R2 | 51 → 완전히 다른 ID 51개 | 1 | 1 | ✅ | S5.lost:fail(51) S6.target:notrun |
| R3 | 51 → 필수 ID 1개 누락 | 1 | 1 | ✅ | S5.lost:fail(1) |
| R4 | 기준선 0 → 변경 후 0(정상 수집) | 3 | 3 | ✅ | S4.expected:nosample |
| R10 | 기준선 0 → 변경 후 51(새 ID 는 비교 대상 아님) | 3 | 3 | ✅ | S4.expected:nosample |
| R5 | 51 → 변경 후 수집기 예외·출력 없음 | 2 | 2 | ✅ | S1.chg:unverified |
| R5b | 기준선 수집 실패 → 51 | 2 | 2 | ✅ | S1.base:unverified |
| R6 | 동일 ID → 고정 조건 불일치(seed) | 2 | 2 | ✅ | S3.fixed:incomparable S7.values:notrun |
| R6b | 고정 조건 불일치 + ID 1개 소실(독립 실패는 덮이지 않음) | 1 | 1 | ✅ | S3.fixed:incomparable S5.lost:fail(1) S7.values:notrun |
| R6c | 고정 조건 불일치 + 바닥→noFloor(존재 *상태*는 지형 의존) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.fixedMismatch:incomparable(1) S7.values:notrun |
| R7 | 동일 ID → 변경 후 같은 (면,ID) 중복 | 1 | 1 | ✅ | S2.chg.dup:fail(1) |
| R7b | 기준선 쪽 중복 ID(기준선 무효, 그 키만) | 2 | 2 | ✅ | S2.base.dup:incomparable(1) |
| R8 | 변경 후 NaN 좌표 | 1 | 1 | ✅ | S2.chg.nonFinite:fail(1) |
| R8b | 기준선 Infinity 좌표(기준선 무효) | 2 | 2 | ✅ | S2.base.nonFinite:incomparable(1) |
| R9a | 허용된 의도적 변경(허용 키·필드만) | 0 | 0 | ✅ |  |
| R9b | 허용 목록 밖 변경 | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |
| R0 | 정상: 동일 51 → 51 | 0 | 0 | ✅ |  |
| R0b | 좌표 변조(값 하나) | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |

## noFloor(N) — 16행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| N1 | 정상 바닥 → 정상 바닥, 좌표 동일(A·B 51) | 0 | 0 | ✅ |  |
| N2 | noFloor → noFloor(C0: 46+5) | 0 | 0 | ✅ |  |
| N3 | 정상 바닥 → noFloor | 1 | 1 | ✅ | S5.presence.change:fail(1) |
| N4 | noFloor → 정상 바닥 | 1 | 1 | ✅ | S5.presence.change:fail(1) |
| N5 | noFloor 필수 ID 자체 소실 | 1 | 1 | ✅ | S5.lost:fail(1) |
| N6 | 수집기 오류: present 행의 좌표 필드 누락(표시 없음) | 2 | 2 | ✅ | S2.chg.fieldMissing:unverified(1) |
| N8 | 전체 표본이 noFloor(값 비교 대상 0) | 3 | 3 | ✅ | S6.target:nosample |
| N9a | noFloor 행이 좌표를 가짐(변경 후) | 2 | 2 | ✅ | S2.chg.noFloorHasCoords:unverified(1) |
| N9b | noFloor 행이 좌표를 가짐(기준선) | 2 | 2 | ✅ | S2.base.noFloorHasCoords:incomparable(1) |
| N10 | 추가 ID(기준선에 없던 정상 행)는 기록만 | 0 | 0 | ✅ |  |
| N10b | 추가 ID 에 NaN(자체 유효성은 판정) | 1 | 1 | ✅ | S2.chg.nonFinite:fail(1) |
| N10c | 추가 ID 가 중복 | 1 | 1 | ✅ | S2.chg.dup:fail(1) |
| N10d | 추가 ID 의 필드 누락(수집기 결함) | 2 | 2 | ✅ | S2.chg.fieldMissing:unverified(1) |
| N12 | noFloor 사유가 column → mapAbsent(굴 지도 소실, 고정 조건 일치) | 1 | 1 | ✅ | S5.noFloorReason:fail(1) |
| N13 | noFloor 사유 unknown(기존 원본에서 지도 존재 입증 불가) | 2 | 2 | ✅ | S5.noFloorReason.unconfirmed:incomparable(1) |
| N14 | noFloor 사유 mapIncomplete(지도 전개 중 관찰) | 2 | 2 | ✅ | S5.noFloorReason.unconfirmed:incomparable(1) |

## presence 3×3(P) — 19행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| P_pp_fix | presence present → present (고정 조건 일치) | 0 | 0 | ✅ |  |
| P_pp_mis | presence present → present (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S7.values:notrun |
| P_pn_fix | presence present → noFloor (고정 조건 일치) | 1 | 1 | ✅ | S5.presence.change:fail(1) |
| P_pn_mis | presence present → noFloor (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.fixedMismatch:incomparable(1) S7.values:notrun |
| P_pn_fix | presence present → notCollected (고정 조건 일치) | 2 | 2 | ✅ | S5.presence.notCollected:incomparable(1) |
| P_pn_mis | presence present → notCollected (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.notCollected:incomparable(1) S7.values:notrun |
| P_np_fix | presence noFloor → present (고정 조건 일치) | 1 | 1 | ✅ | S5.presence.change:fail(1) |
| P_np_mis | presence noFloor → present (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.fixedMismatch:incomparable(1) S7.values:notrun |
| P_nn_fix | presence noFloor → noFloor (고정 조건 일치) | 0 | 0 | ✅ |  |
| P_nn_mis | presence noFloor → noFloor (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S7.values:notrun |
| P_nn_fix | presence noFloor → notCollected (고정 조건 일치) | 2 | 2 | ✅ | S5.presence.notCollected:incomparable(1) |
| P_nn_mis | presence noFloor → notCollected (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.notCollected:incomparable(1) S7.values:notrun |
| P_np_fix | presence notCollected → present (고정 조건 일치) | 2 | 2 | ✅ | S5.presence.notCollected:incomparable(1) |
| P_np_mis | presence notCollected → present (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.notCollected:incomparable(1) S7.values:notrun |
| P_nn_fix | presence notCollected → noFloor (고정 조건 일치) | 2 | 2 | ✅ | S5.presence.notCollected:incomparable(1) |
| P_nn_mis | presence notCollected → noFloor (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.notCollected:incomparable(1) S7.values:notrun |
| P_nn_fix | presence notCollected → notCollected (고정 조건 일치) | 2 | 2 | ✅ | S5.presence.notCollected:incomparable(1) |
| P_nn_mis | presence notCollected → notCollected (고정 조건 불일치) | 2 | 2 | ✅ | S3.fixed:incomparable S5.presence.notCollected:incomparable(1) S7.values:notrun |
| P_lost | notCollected 행이 변경 후 소실(ID 소실은 presence 와 독립) | 1 | 1 | ✅ | S5.lost:fail(1) |

## 좌표 필드 3×3(F) — 10행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| F_value_value | 좌표 필드 value → value | 0 | 0 | ✅ |  |
| F_value_marker | 좌표 필드 value → marker | 2 | 2 | ✅ | S7.values.fieldIncomparable:incomparable(1) |
| F_value_missing | 좌표 필드 value → missing | 2 | 2 | ✅ | S2.chg.fieldMissing:unverified(1) |
| F_marker_value | 좌표 필드 marker → value | 2 | 2 | ✅ | S7.values.fieldIncomparable:incomparable(1) |
| F_marker_marker | 좌표 필드 marker → marker | 2 | 2 | ✅ | S7.values.fieldIncomparable:incomparable(1) |
| F_marker_missing | 좌표 필드 marker → missing | 2 | 2 | ✅ | S2.chg.fieldMissing:unverified(1) |
| F_missing_value | 좌표 필드 missing → value | 2 | 2 | ✅ | S2.base.fieldMissing:incomparable(1) |
| F_missing_marker | 좌표 필드 missing → marker | 2 | 2 | ✅ | S2.base.fieldMissing:incomparable(1) |
| F_missing_missing | 좌표 필드 missing → missing | 2 | 2 | ✅ | S2.chg.fieldMissing:unverified(1) S2.base.fieldMissing:incomparable(1) |
| F_diff | 좌표 필드 값이 다름(허용 밖) | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |

## 독립성·복합 결함(I) — 9행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| I1 | 외부 반례 1: ID 1개 소실 + 남은 행의 좌표 필드 누락(기존 2 → 1) | 1 | 1 | ✅ | S2.chg.fieldMissing:unverified(1) S5.lost:fail(1) |
| I2 | 외부 반례 2: 기준선 0개 → 변경 후 같은 ID 2개(기존 3 → 1) | 1 | 1 | ✅ | S2.chg.dup:fail(1) S4.expected:nosample |
| I3 | 기준선 0개 + 변경 후 수집 실패(3 > 2, 둘 다 보고) | 3 | 3 | ✅ | S1.chg:unverified S4.expected:nosample |
| I4 | 기준선 수집 실패 + 변경 후 자체 중복(변경 후 쪽 독립 검사는 실행) | 1 | 1 | ✅ | S1.base:unverified S2.chg.dup:fail(1) |
| I5 | 기준선 중복 + 변경 후 그 외 ID 소실 | 1 | 1 | ✅ | S2.base.dup:incomparable(1) S5.lost:fail(1) |
| I6 | 기준선 NaN + 변경 후 소실 | 1 | 1 | ✅ | S2.base.nonFinite:incomparable(1) S5.lost:fail(1) |
| I7 | 복합 결함: 소실 + 변경 후 NaN + notCollected + 필드 누락 + 값 변경 + 고정 조건 일치 | 1 | 1 | ✅ | S2.chg.fieldMissing:unverified(1) S2.chg.nonFinite:fail(1) S5.lost:fail(1) S5.presence.notCollected:incomparable(1) S7.values.mismatch:fail(1) |
| I8 | 복합 결함이지만 실패가 없으면 2: notCollected + 필드 누락 + 고정 조건 일치 | 2 | 2 | ✅ | S2.chg.fieldMissing:unverified(1) S5.presence.notCollected:incomparable(1) |
| I9 | 모두 단일 결함이 서로 덮지 않음: 소실 1 + 기준선 오염(중복) 2 + 변경 후 필드 누락 2 | 1 | 1 | ✅ | S2.chg.fieldMissing:unverified(1) S2.base.dup:incomparable(1) S5.lost:fail(1) |

## 면·복합 키(FA) — 11행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| FA1 | 단일 면 계획 A → 단일 면 계획 B(활성 면이 바뀜, 같은 ID·viewUp) | 2 | 2 | ✅ | S3.fixed:incomparable S5.scope:incomparable(51) S7.values:notrun |
| FA2 | 다중 면 계획 {A,B}: 면 A 행이 모두 소실, 면 B 의 같은 키만 남음 | 1 | 1 | ✅ | S5.lost:fail(51) |
| FA3 | 다중 면 계획 {A,B}: 활성 면만 A→B, 모든 행 존재 | 2 | 2 | ✅ | S3.fixed:incomparable S7.values:notrun |
| FA4 | 다중 면 {A,B} → 활성 면 A 의 행 1개만 소실 + 활성 면 변경(독립 실패 보존) | 1 | 1 | ✅ | S3.fixed:incomparable S5.lost:fail(1) S7.values:notrun |
| FA5 | 다중 면 기준선 {A,B} → 단일 면 {B}(면 A 는 관찰 범위 밖) | 2 | 2 | ✅ | S3.fixed:incomparable S5.scope:incomparable(51) S7.values:notrun |
| FA6 | 같은 ID 가 서로 다른 면에 있어도 복합 키라 중복이 아님 | 0 | 0 | ✅ |  |
| FA7 | 변경 후 일부 행의 faceId 미수집(소유 면 미확정): 그 ID 의 소실 판단 불가 | 2 | 2 | ✅ | S2.chg.faceMissing:unverified(1) S5.unresolved:incomparable(1) |
| FA8 | 변경 후 일부 행이 관찰 범위에 없는 면 소유(잘못된 소유 면) | 2 | 2 | ✅ | S2.chg.wrongOwner:unverified(1) S5.unresolved:incomparable(1) |
| FA9 | 면 소유가 미확정이어도 다른 ID 의 실제 소실은 보존 | 1 | 1 | ✅ | S2.chg.faceMissing:unverified(1) S5.lost:fail(1) S5.unresolved:incomparable(1) |
| FA10 | 변경 후 활성 면 미수집(면 동일성 확인 불가) | 2 | 2 | ✅ | S3.fixed:incomparable S7.values:notrun |
| FA11 | 복합 키 + noFloor: 면 B 에서만 바닥→noFloor(다면 계획) | 1 | 1 | ✅ | S5.presence.change:fail(1) |

## 가시성 스키마(V) — 7행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| V1 | 정상: 실제 T0 에서 viewport 가 [0,1] 밖인 표본(C0 다수)이 스키마를 통과 | 0 | 0 | ✅ |  |
| V2 | 카메라 뒤(z≤0) 실제 표본 B0/far40_5가 정상 | 0 | 0 | ✅ |  |
| V3 | geomOccluders 원본 센티널 −1 이 observation/1 에 그대로 들어옴 | 2 | 2 | ✅ | S2.chg.schema:unverified(1) |
| V4 | geomOccluders 미측정 마커 vs 실제 0(구분) | 0 | 0 | ✅ |  |
| V5 | inFrustum 이 viewport 재계산과 불일치 | 2 | 2 | ✅ | S2.chg.schema:unverified(1) |
| V6 | viewport 에 NaN | 1 | 1 | ✅ | S2.chg.nonFinite:fail(1) |
| V7 | meshDist 센티널 −1 | 2 | 2 | ✅ | S2.chg.schema:unverified(1) |

## 화면 메시 해시(M, A2-25) — 12행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| M0 | 정상: 합성 4필드 포함 같은 청크 144 | 0 | 0 | ✅ |  |
| M1 | 정점 하나 변경(fullHash·vhash 다름) | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |
| M2 | vhash 만 같고 fullHash 다름(vhash 대체 금지) | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |
| M3 | 로컬 메시 같음, localToWorld 만 변경(fullHash 는 변환을 못 봄, vhash 다름) | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |
| M4 | 서브메시 구간만 변경 | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |
| M5 | 재질 순서·이름만 변경 | 1 | 1 | ✅ | S7.values.mismatch:fail(1) |
| M6 | 같은 키·같은 해시지만 다른 면(단일 면 계획) | 2 | 2 | ✅ | S3.fixed:incomparable S5.scope:incomparable(144) S7.values:notrun |
| M7 | vhash 정합성 모순(네 요소 같은데 vhash 다름) | 2 | 2 | ✅ | S7.vhashContradiction:unverified(1) |
| M8 | T0 기준선(localToWorld·subMeshRangesHash 미수집) vs 새 수집기: 새 필드는 비교 불가 | 2 | 2 | ✅ | S7.values.fieldIncomparable:incomparable(288) |
| M9 | T0 기준선과 비교하되 T0 호환 필드 집합만 사용 | 0 | 0 | ✅ |  |
| M10 | 청크 키 하나 소실 | 1 | 1 | ✅ | S5.lost:fail(1) |
| M11 | 미수집 vs 실패 공존: M8 형 + fullHash 변경 | 1 | 1 | ✅ | S7.values.mismatch:fail(1) S7.values.fieldIncomparable:incomparable(288) |

## 오버레이 실제 배열(OV) — 5행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| OV1 | 실제 C0 오버레이 46개 = present ID 46개 | 0 | 0 | ✅ |  |
| OV2 | C0 오버레이가 noFloor ID 를 포함(도구 오류) | 2 | 2 | ✅ | OV1.idSet:unverified |
| OV3 | C0 오버레이가 present ID 를 빠뜨림 | 2 | 2 | ✅ | OV1.idSet:unverified |
| OV4 | 실제 A 오버레이 51개 | 0 | 0 | ✅ |  |
| OV5 | 하단 원점으로 뒤집힌 py | 2 | 2 | ✅ | OV2.pixel:unverified |

## 변환기 적합성(CV) — 2행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| CV1 | 변환기가 T0 면을 법선 (0,0,−1)로 채움(viewUp 아님) | 0 | 0 | ✅ |  |
| CV2 | 변환기가 viewUp(0,1,0)을 face 로 복사 | 1 | 1 | ✅ | CV1.viewUpNotFace:fail |

## 충돌 기준선 수집기 자체 검증(CB) — 14행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| CB0 | 정상: 9구획 일치·3회 결정성 | 0 | 0 | ✅ |  |
| CB1 | 결정성 3회 중 1회 해시 다름 | 2 | 2 | ✅ | B8.determinism:unverified |
| CB2 | 2회만 수집(3회 미만) | 2 | 2 | ✅ | B8.determinism:unverified |
| CB3 | 수집 인자 오류(underground=false 로 호출) | 2 | 2 | ✅ | B2.args:unverified |
| CB4 | 접근 경로 해석 실패 | 2 | 2 | ✅ | B1.access:unverified |
| CB5 | Clear 직후 개수가 0 이 아님(깨끗한 출발 미확보) | 2 | 2 | ✅ | B4.clearPost:unverified |
| CB6 | 갱신 호출이 반환하지 않음 | 2 | 2 | ✅ | B5.updateReturned:unverified |
| CB7 | 기준선에서 관찰 키 8 ≠ 산식 키 9(기존 게임 결함 또는 수집기 결함, 구분 불가 → 시작 금지) | 2 | 2 | ✅ | B6.formula:unverified |
| CB8 | 기준선 개수 불일치(빌드 증가 9, 공개 개수 8) | 2 | 2 | ✅ | B6.counts:unverified |
| CB9 | 기준선 지연 파괴 중복(같은 키 객체 2개) | 2 | 2 | ✅ | B7.objects:unverified |
| CB10 | 기준선 MeshCollider 누락 | 2 | 2 | ✅ | B7.objects:unverified |
| CB11 | 기준선 sharedMesh=null | 2 | 2 | ✅ | B7.objects:unverified |
| CB12 | 기준선 비정상 빈 메시 | 2 | 2 | ✅ | B7.objects:unverified |
| CB13 | 기준선 메시 읽기 불가 | 2 | 2 | ✅ | B7.objects:unverified |

## 충돌 변경 후 회귀(CC) — 24행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| CC0 | 정상: 기준선과 동일 | 0 | 0 | ✅ |  |
| CC1 | 수집기 파일 해시가 기준선과 다름 | 2 | 2 | ✅ | C1.collectorSha:unverified G.*:notrun |
| CC2 | 접근 경로 실패(리팩토링으로 비공개 필드 이름 변경) | 2 | 2 | ✅ | C2.access:unverified G.*:notrun |
| CC3 | 수집 인자 오류 | 2 | 2 | ✅ | C3.args:unverified G.*:notrun |
| CC4 | 대상 월드·면 불일치 | 2 | 2 | ✅ | C4.world:unverified G.*:notrun |
| CC5 | 충돌 갱신 호출·반환 미확인(미발동) | 2 | 2 | ✅ | C5.updateReturned:untriggered G.*:notrun |
| CC6 | 메시 읽기 불가(수집기가 읽지 못함) | 2 | 2 | ✅ | C6.readable:unverified G.*:notrun |
| CC7 | 지연 파괴 혼입: 필터 뒤에도 한 키가 두 객체(그 키만 원인 미확정) | 2 | 2 | ✅ | C7.duplicateAfterFilter:unattributed(1) |
| CC7b | 지연 파괴 혼입 + 다른 키의 해시 불일치(독립 실패 보존) | 1 | 1 | ✅ | C7.duplicateAfterFilter:unattributed(1) G3.meshLocalHash:fail(1) |
| CC8 | 외부 반례: 기대 9, 유효 8, 빌드 증가 8, 공개 개수 8, 수집기 인자·접근 정상 | 1 | 1 | ✅ | G2.missingKeys:fail(1) |
| CC9 | 빌드 증가 9, 공개 개수 8, 키 8(만들었다가 사라짐: 원인 미확정) | 2 | 2 | ✅ | G1.countConsistency:unattributed G2.missingKeys:unattributed(1) |
| CC10 | 빌드 0, 구획 0, 갱신은 반환(서 있는 구획은 항상 빌드되는 게임 규칙 위반) | 1 | 1 | ✅ | G2.missingKeys:fail(9) |
| CC11 | 구획 하나 MeshCollider 누락 | 1 | 1 | ✅ | G3.meshCollider:fail(1) |
| CC12 | 구획 하나 sharedMesh=null | 1 | 1 | ✅ | G3.sharedMesh:fail(1) |
| CC13 | 구획 하나 비정상 빈 메시(정점·인덱스 0) | 1 | 1 | ✅ | G3.emptyMesh:fail(1) |
| CC14 | 구획 하나 로컬 메시 해시 불일치 | 1 | 1 | ✅ | G3.meshLocalHash:fail(1) |
| CC15 | 변환 행렬만 변경(로컬 해시 같음) | 1 | 1 | ✅ | G3.localToWorld:fail(1) |
| CC15b | 변환 행렬 변경이 허용 목록(면 회전이 의도인 단계)에 있음 | 0 | 0 | ✅ |  |
| CC16 | 기준선에 없던 구획이 추가됨(수집기 정상 확인) | 1 | 1 | ✅ | G2.extraKeys:fail(1) |
| CC17 | ClearCollision 사후 조건 위반(공개 개수가 0 이 아님) | 1 | 1 | ✅ | G0.clearPost:fail |
| CC18 | 복합: 필수 구획 소실 + 다른 구획 해시 불일치 + MeshCollider 누락 | 1 | 1 | ✅ | G2.missingKeys:fail(1) G3.meshCollider:fail(1) G3.meshLocalHash:fail(1) |
| CC19 | 수집기 무효(sha 다름)와 게임 결함(키 소실)이 함께: 수집기 신뢰 불가 → 게임 판정 미실행 | 2 | 2 | ✅ | C1.collectorSha:unverified G.*:notrun |
| CC20 | 개수 불일치 + 다른 구획 해시 불일치(독립 사실은 1 로 보존) | 1 | 1 | ✅ | G1.countConsistency:unattributed G2.missingKeys:unattributed(1) G3.meshLocalHash:fail(1) |
| CC21 | 기준선 충돌 구획 0(방어적 입력) | 3 | 3 | ✅ | G2.keys:nosample |

## 단면 3조건(K, A2-26) — 20행

| # | 상황 | 기대 | 실제 | 일치 | 비정상 검사(통과·미실행 제외 또는 미실행 표시) |
|---|---|---|---|---|---|
| K0 | 정상: 요청 유지·소비·보존·복원 모두 성립 | 0 | 0 | ✅ |  |
| K1 | E=0(이미 같은 상태): 미발동 | 2 | 2 | ✅ | C2a.trigger:untriggered C2b~C3:notrun |
| K2 | 요청 상태가 N프레임 안에 풀림(reverted) | 2 | 2 | ✅ | C1.hold:incomparable C2~C3:notrun |
| K3 | 설정 쓰기가 값을 바꾸지 못함 | 2 | 2 | ✅ | C1.hold:untriggered C2~C3:notrun |
| K4 | 외부 반례: E≥1·caveChangedAtSet=true·요청 유지 성공, Stream 이 소비하지 않음(caveChanged 지속), Tick 진행 입증됨 | 1 | 1 | ✅ | C2b.consume:fail C3.preserve:notrun |
| K4b | 같은 증상이나 Tick·소비 경로 실행이 입증되지 않음 | 2 | 2 | ✅ | C2b.consume:incomparable C3.preserve:notrun |
| K5 | 소비는 됐고(caveChanged=false) 재빌드가 진행 중인데 시간 초과 | 2 | 2 | ✅ | C2b.consume:incomparable C3.preserve:notrun |
| K6 | 소비 뒤 재빌드 정체(남은 작업 불변, Tick 입증됨) | 1 | 1 | ✅ | C2b.consume:fail C3.preserve:notrun |
| K6b | 재빌드 정체이나 Tick 미입증 | 2 | 2 | ✅ | C2b.consume:incomparable C3.preserve:notrun |
| K7 | 관찰 환경 비정상: Tick 이 진행되지 않음 | 2 | 2 | ✅ | O2.environment:incomparable C1~C3:notrun |
| K7b | 관찰 환경 비정상: timeScale=0 | 2 | 2 | ✅ | O2.environment:incomparable C1~C3:notrun |
| K8 | 수집기가 설정 직후 E 를 기록하지 못함(notCollected) | 2 | 2 | ✅ | O1.collector:unverified |
| K9 | 설정 직후 caveChanged=false 인데 E≥1(관찰 시점 오류=수집기 결함) | 2 | 2 | ✅ | C2a.trigger:unverified C2b~C3:notrun |
| K10 | 안정화 후 near 가 요청 상태와 다름(다른 상태 소비) | 1 | 1 | ✅ | C2b.consume:fail C3.preserve:notrun |
| K11 | 안정화 후 저장 서명 ≠ 재계산 서명 | 1 | 1 | ✅ | C2b.consume:fail C3.preserve:notrun |
| K12 | 표본 보존 위반(최대 차 > 0) | 1 | 1 | ✅ | C3.preserve:fail |
| K13 | 표본 보존 값 미수집 | 2 | 2 | ✅ | C3.preserve:unverified |
| K14 | 모두 정상이나 요청 상태 복원 실패(세션 오염) | 2 | 2 | ✅ | R.restore:incomparable |
| K15 | 소비 누락(1) + 복원 실패(2): 우선순위 1 | 1 | 1 | ✅ | C2b.consume:fail C3.preserve:notrun R.restore:incomparable |
| K16 | 안정화가 상한을 넘겨 도달(settledFrame>deadline) + 진행 중 | 2 | 2 | ✅ | C2b.consume:incomparable C3.preserve:notrun |

## 종료 코드 우선순위 1>3>2>0
16조합(0~3 두 개) 집계 위반 없음은 `scripts/priority-check.js` 가 별도로 확인한다. 이 행렬은 **복합 결함이 실제로 S1~S8·C·G 검사를 모두 통과해** 집계된 행(I·FA·CC·K)을 포함한다.