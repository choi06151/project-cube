# A1 r2.3 최종 판정표 (설계 검증, A2 실행이 아님)

기대값은 계약 규칙에서 손으로 도출했다(`fixtures/nofloor-final-expected.json`, 엔진 출력 복사 아님). 입력은 실제 T0 B0 관찰(51 표본 중 `c0_0` 행을 변이)이며 충돌은 계약 필드를 가진 합성 입력이다.

## 1. noFloor·지도 상태 (A1-F1)

정정 엔진: 종료 코드 136행 중 불일치 **0**, 축 판정 42행 중 불일치 **0**. r2.3 엔진에 같은 입력: 계약 행 130행 중 불일치 **13**(허용 목록 AL 5행은 r2.3 엔진에 기능이 없어 별도).

### 1.1 외부 반례 (r2.3 엔진 vs 정정)

| # | 기준선 → 변경 후 | r2.3 엔진 | 정정 | 기대 |
|---|---|---:|---:|---:|
| X1 | present → noFloor·column | 1 | 1 | 1 |
| X2 | present → noFloor·mapIncomplete | 1 | 2 | 2 |
| X3 | present → noFloor·unknown | 1 | 2 | 2 |
| X4 | noFloor·mapAbsent → noFloor·mapAbsent | 0 | 2 | 2 |

같은 결함이 반대 방향에도 있었다(외부 지적에는 없음): present→noFloor·mapIncomplete(r2.3: 1, 기대 2), present→noFloor·unknown(r2.3: 1, 기대 2), noFloor·mapAbsent→noFloor·mapAbsent(r2.3: 0, 기대 2), noFloor·mapIncomplete→present(r2.3: 1, 기대 2), noFloor·unknown→present(r2.3: 1, 기대 2).

### 1.2 최종 판정표: 종료 코드와 축 (고정 조건 일치, 정상 표본이 함께 비교된 관찰)

지도 = 지도 존재 상태 판정, ID = 행·ID 판정, 좌표 = 바닥 좌표 비교, 미실행 = 그 행에서 실행하지 않은 것과 원인.

| 기준선 → 변경 후 | 지도 | ID·존재 | 좌표 | 미실행·원인 | 종료(고정 일치) | 종료(고정 불일치) | 종료(단일 행) | 근거 검사 |
|---|---|---|---|---|---:|---:|---:|---|
| present → present | 유지(있음) | 행 있음 | 비교 | 없음 | **0** | 2 | 0 | `S5.presence.same` |
| present → noFloor·column | 유지(있음) | 행 있음·바닥 변화 | 대상 아님 | 좌표 비교 미실행(선행 실패 1) | **1** | 2 | 1 | `S5.presence.change` |
| present → noFloor·mapAbsent | 소실 | 행 있음·지도 변화 | 대상 아님 | 좌표 비교 미실행(선행 실패 1) | **1** | 2 | 1 | `S5.map.change` |
| present → noFloor·mapIncomplete | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| present → noFloor·unknown | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| present → notCollected | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| present → 행 소실 | 판정 안 함 | **소실 1** | 대상 아님 | 좌표 비교 미실행(행 없음) | **1** | 1 | 1 | `S5.lost` |
| noFloor·column → present | 유지(있음) | 행 있음·바닥 변화 | 대상 아님 | 좌표 비교 미실행(선행 실패 1) | **1** | 2 | 1 | `S5.presence.change` |
| noFloor·column → noFloor·column | 유지(있음) | 행 있음 | 대상 아님 | 좌표 대상 아님(정상 사유) | **0** | 2 | 3 | `S5.presence.same` |
| noFloor·column → noFloor·mapAbsent | 소실 | 행 있음·지도 변화 | 대상 아님 | 좌표 비교 미실행(선행 실패 1) | **1** | 2 | 1 | `S5.map.change` |
| noFloor·column → noFloor·mapIncomplete | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·column → noFloor·unknown | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·column → notCollected | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| noFloor·column → 행 소실 | 판정 안 함 | **소실 1** | 대상 아님 | 좌표 비교 미실행(행 없음) | **1** | 1 | 1 | `S5.lost` |
| noFloor·mapAbsent → present | 생성 | 행 있음·지도 변화 | 대상 아님 | 좌표 비교 미실행(선행 실패 1) | **1** | 2 | 1 | `S5.map.change` |
| noFloor·mapAbsent → noFloor·column | 생성 | 행 있음·지도 변화 | 대상 아님 | 좌표 비교 미실행(선행 실패 1) | **1** | 2 | 1 | `S5.map.change` |
| noFloor·mapAbsent → noFloor·mapAbsent | 유지(없음) | 행 있음 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloor.mapAbsentPair` |
| noFloor·mapAbsent → noFloor·mapIncomplete | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·mapAbsent → noFloor·unknown | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·mapAbsent → notCollected | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| noFloor·mapAbsent → 행 소실 | 판정 안 함 | **소실 1** | 대상 아님 | 좌표 비교 미실행(행 없음) | **1** | 1 | 1 | `S5.lost` |
| noFloor·mapIncomplete → present | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·mapIncomplete → noFloor·column | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·mapIncomplete → noFloor·mapAbsent | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·mapIncomplete → noFloor·mapIncomplete | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·mapIncomplete → noFloor·unknown | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·mapIncomplete → notCollected | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| noFloor·mapIncomplete → 행 소실 | 판정 안 함 | **소실 1** | 대상 아님 | 좌표 비교 미실행(행 없음) | **1** | 1 | 1 | `S5.lost` |
| noFloor·unknown → present | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·unknown → noFloor·column | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·unknown → noFloor·mapAbsent | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·unknown → noFloor·mapIncomplete | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·unknown → noFloor·unknown | 미확정 | 행 있음·사유 미확정 | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.noFloorReason.unconfirmed` |
| noFloor·unknown → notCollected | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| noFloor·unknown → 행 소실 | 판정 안 함 | **소실 1** | 대상 아님 | 좌표 비교 미실행(행 없음) | **1** | 1 | 1 | `S5.lost` |
| notCollected → present | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| notCollected → noFloor·column | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| notCollected → noFloor·mapAbsent | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| notCollected → noFloor·mapIncomplete | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| notCollected → noFloor·unknown | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| notCollected → notCollected | 판정 안 함 | 행 있음(상태 미수집 2) | 비교 불가 | 좌표 비교 미실행(비교 불가) | **2** | 2 | 2 | `S5.presence.notCollected` |
| notCollected → 행 소실 | 판정 안 함 | **소실 1** | 대상 아님 | 좌표 비교 미실행(행 없음) | **1** | 1 | 1 | `S5.lost` |

### 1.3 허용 목록

| # | 기준선 → 변경 후 | 허용 | 기대 | 실제 |
|---|---|---|---:|---:|
| AL1 | noFloor·mapAbsent → noFloor·column | 예 | 0 | 0 |
| AL2 | noFloor·column → noFloor·mapAbsent | 예 | 0 | 0 |
| AL3 | present → noFloor·mapAbsent | 예 | 0 | 0 |
| AL4 | present → noFloor·mapAbsent | 아니오 | 1 | 1 |
| AL5 | present → noFloor·column | 예 | 0 | 0 |
| AL6 | present → noFloor·mapIncomplete | 예 | 2 | 2 |

## 2. 충돌 "빌드 증가 0" (A1-F2)

참조 엔진 변경 없음. 20행 중 불일치 **0**.

| # | 단계 | 상황 | 기대 | 실제 | 일치 | 비정상 검사 |
|---|---|---|---:|---:|---|---|
| F2-1a | P1 | 수집기 접근 오류 | 2 | 2 | ✅ | C2.access:unverified G.*:notrun |
| F2-1b | P1 | 수집 인자 오류 | 2 | 2 | ✅ | C3.args:unverified G.*:notrun |
| F2-1c | P1 | 대상 월드 오류 | 2 | 2 | ✅ | C4.world:unverified G.*:notrun |
| F2-2a | P1 | UpdateCollision 호출·반환 미확인(빌드 증가 0·구획 0) | 2 | 2 | ✅ | C5.updateReturned:untriggered G.*:notrun |
| F2-2b | P1 | UpdateCollision 반환 미확인이나 빌드 증가는 9(관찰값이 있어도 반환 미확인은 미발동) | 2 | 2 | ✅ | C5.updateReturned:untriggered G.*:notrun |
| F2-3 | P1 | 정상 인자·정상 반환·빌드 0·구획 0 | 1 | 1 | ✅ | G2.missingKeys:fail |
| F2-4 | P1 | 기대 9·실제 8·빌드 증가 8·공개 및 내부 개수 8 | 1 | 1 | ✅ | G2.missingKeys:fail |
| F2-5 | P1 | 빌드 증가 9·공개 개수 8·관찰 키 8(원인 미확정) | 2 | 2 | ✅ | G1.countConsistency:unattributed G2.missingKeys:unattributed |
| F2-6a | P1 | 정상 수집 후 필수 충돌 메시 소실(MeshCollider 누락) | 1 | 1 | ✅ | G3.meshCollider:fail |
| F2-6b | P1 | 정상 수집 후 필수 충돌 메시 소실(sharedMesh=null) | 1 | 1 | ✅ | G3.sharedMesh:fail |
| F2-7a | P1 | 정상 수집 후 메시 해시 변경 | 1 | 1 | ✅ | G3.meshLocalHash:fail |
| F2-7b | P1 | 정상 수집 후 물리 배치(localToWorld)만 변경 | 1 | 1 | ✅ | G3.localToWorld:fail |
| F2-8 | P1 | 기준선 표본 자체가 0인 방어적 입력 | 3 | 3 | ✅ | G2.keys:nosample |
| F2-9a | P1 | 빌드 증가 0 이나 반환 확인·공개 개수 9·관찰 9(카운터와 관찰 모순) → 원인 미확정 | 2 | 2 | ✅ | G1.countConsistency:unattributed |
| F2-9b | P1 | 빌드 증가 0·키 8(반환 확인): 개수 불일치라 소실은 원인 미확정 | 2 | 2 | ✅ | G1.countConsistency:unattributed G2.missingKeys:unattributed |
| F2-9c | P1 | 빌드 증가 0 이나 반환 미확인 + 필수 메시 해시도 변경: 수집기 측이 선행(게임 판정 미실행) | 2 | 2 | ✅ | C5.updateReturned:untriggered G.*:notrun |
| F2-P0a | P0 | P0 정상 | 0 | 0 | ✅ |  |
| F2-P0b | P0 | P0 반환 미확인 | 2 | 2 | ✅ | B5.updateReturned:unverified |
| F2-P0c | P0 | P0 빌드 증가 0·공개 개수 9(수집기 계약 불일치 → 시작 금지) | 2 | 2 | ✅ | B6.counts:unverified |
| F2-P0d | P0 | P0 빌드 0·구획 0(기준선에서 산식 키 9개를 못 읽음 → 수집기 무효) | 2 | 2 | ✅ | B6.formula:unverified |

## 3. 기존 회귀 (정정 엔진 + 정정 스크립트로 재실행)

판정 행렬 167행 중 일치 167, 불일치 0. 그룹별: R 18/18, N 16/16, P 19/19, F 10/10, I 9/9, FA 11/11, V 7/7, M 12/12, OV 5/5, CV 2/2, CB 14/14, CC 24/24, K 20/20. 우선순위 32건은 `out/priority-check.txt`. **기존 픽스처 중 바뀐 것은 N12 의 `has` 검사 ID 하나**(`S5.noFloorReason:fail` → `S5.map.change:fail`, 기대 종료 코드 1 은 그대로).

## 4. B류(참조 엔진이 정본을 아직 모르는 항목) — A2 이관

| # | 상황 | 기대 | 참조 엔진 현재 | 일치 |
|---|---|---:|---:|---|
| BP1 | 유일한 비교 대상의 필수 필드 누락(변경 후) | 2 | 3 | 엔진 미구현(HO 항목) |
| BP2 | 같은 행에 필수 필드 누락(logic.u 계열 앞 필드) + 뒤 필드 NaN | 1 | 3 | 엔진 미구현(HO 항목) |
| BP3 | NaN 단독 | 1 | 1 | ✅ |
| BP4 | 필드 누락 + NaN, NaN 이 앞 필드 | 1 | 1 | ✅ |
| BP5 | 반복 수집 기록 없음(repeats 미제공) | 2 | 0 | 엔진 미구현(HO 항목) |
| BP6 | 반복 3회 중 한 회 접근 경로 실패(메시 해시는 동일) | 2 | 0 | 엔진 미구현(HO 항목) |
| BP7 | 반복 3회 중 한 회 메시 읽기 불가(키·해시는 동일) | 2 | 0 | 엔진 미구현(HO 항목) |
| BP8 | 반복 3회 중 한 회 공개 개수≠빌드 증가(키·해시는 동일) | 2 | 0 | 엔진 미구현(HO 항목) |
| BP9 | 반복 3회 중 한 회 undergroundArg 가 다름 | 2 | 0 | 엔진 미구현(HO 항목) |
| BP10 | tickLiveness=proven 이나 trace=[] | 2 | 1 | 엔진 미구현(HO 항목) |
| BP11 | 마지막 30프레임 기록 부족(5프레임) | 2 | 2 | ✅ |
| BP12 | 추적 필수 필드 누락(pending 없음) | 2 | 1 | 엔진 미구현(HO 항목) |
| BP13 | 환경 오류(timeScale 0)에서도 복원 검사는 수행: 복원 실패 | 2 | 2 | ✅ |
| BP14 | 선행 실패 1(조건 3 불일치) 뒤 복원 실패: 1 을 2 가 덮지 않음 | 1 | 1 | ✅ |
| BP15 | 관찰 실패(추적 필드 누락)와 실제 소비 정체를 구분 | 2 | 1 | 엔진 미구현(HO 항목) |