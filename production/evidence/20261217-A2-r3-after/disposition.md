# A2 r3 최종 정정 처리 기록 (외부 최종 독립 검토 대기)

기준: `docs/architecture-v2-a1-r2.md`(r2.3 최종 정본) §3.4.1(C7·G1~G3, ⑨·⑫)·§3.4.3·§5.6 HO-14, 실제 게임 소스 `DetailWorld.Collision.cs`·`SlotScale.cs`.
상태: **A2 r3 자체 검증 완료, 외부 최종 독립 검토 대기**(A2 최종 통과 아님). T1 미착수. 커밋·푸시 없음.

수정 전 FAIL: `production/evidence/20261217-A2-r3-fail-before/` — `review-r3-before.txt`(34개 중 통과 9·실패 25), `repro-r3-before.txt`(외부 반례 재현 일치 7/15).
수정 후 PASS: 이 폴더 — `review-r3-after.txt`(34/34), `repro-r3-after.txt`(15/15), 전체 Node 478/478.

## 지적별 판정

| 지적 | 판정 | 독립 확인(근거) | 처리 |
|---|---|---|---|
| P1-1 low 도달성 | **수용** | 소스 `wantedLow = underground ? Mathf.Max(0, ((feetBlock - CaveCollisionDepth) / CaveCollisionBucket) * CaveCollisionBucket) : -1`, `CaveCollisionBucket = 8 * Refine`, `Refine = SlotScale.DetailRefine = 2` → 지하 low 는 16 의 음이 아닌 배수(C# 정수 나눗셈은 0 방향 절삭, 음수는 max 로 0). 구 판정기는 `low>=0` 만 확인 → low=1·일부 구획만 16 을 0 으로 통과(수정 전 재현 DIFF 4건) | `GAME.LOW_BUCKET=16`/`SURFACE_LOW=-1`(PROVISIONAL, 영구 규칙 아님) 로 도달성 검사, 같은 실행의 지하 구획 low 일관성 검사. P0 기준 실행·각 반복·P1 기준선에 동일 적용. P1 변경 후는 자료형만 보고 값이 기준선과 다르면 G3.low 1 유지. 게임 상수가 바뀌면 소스 대조 테스트가 FAIL |
| P1-2 반복 기록 중복 | **수용** | 구 코드는 반복 기록에서 `count>1` 만 검사(collision.js:218). 최초 기록은 `evC.dups`(행 중복)까지 검사 → 비대칭. 재현: 반복 기록 동일 키 행 2개(각 count=1) 0(기대 2) | `dupKeysOf(run)`: 최초·모든 반복에 같은 검사(같은 실행 안 행 중복, 한 행 count>1). 실행 사이의 같은 키·다른 faceId 의 같은 key 는 중복 아님. 중복 키만 C7 2, 다른 키 G3 1 보존 |
| P1-3 C7 이 G1 을 가림 | **수용** | 구 코드: `dupKeys.size` 이면 G1 pass(collision.js:226) 및 `inconsistent = !consistent && !dupKeys.size`. 외부 반례 재현: C7 unattributed·G1 pass·G2 fail·최종 1(기대 2) | G1 은 유일 키 수 기준으로 독립 판정(C7 중복 객체는 공개 개수·사전에 이중 계상되지 않음). G1 불일치/확인 불가면 G2 는 원인 미확정. G1 정상이고 소실이 확정이면 1 유지. G3 독립 1 보존 |
| P2-1 P0 수집기 SHA | **수용** | 구 B8 은 키·meshLocalHash·localToWorld 만 비교, `collector.sha` 는 존재(비어 있지 않음)만 확인. A/B/A → 0(기대 2) | 새 `B8.collectorSha`: 기준 실행+모든 반복의 SHA-256 동일성. 64자리 16진수 형식 검사(누락·빈 문자열·63/65자리·16진수 아님·숫자·null·객체 거부, 같은 잘못된 값이어도 통과 아님), 대소문자만 다른 값은 같은 수집기. P1 `C0/C1` 도 같은 형식 검사 |

반박 0, 부분 수용 0.

## 기존 판정의 변경(투명 기록)
- `helpers/physical.js` `colRun` 이 합성 기록의 `collector.sha` 를 결정적인 유효 SHA-256(`SHA_A`/`SHA_B`)으로 덮어쓴다. A1 원본 픽스처 JSON(`'sha-A'`)은 변경하지 않았다. 기존 테스트의 기대 종료 코드는 바뀐 것이 없다(기존 444개 전부 통과).
- P1 의 `collector.sha` 도 SHA-256 형식이어야 한다(구: 비어 있지 않은 문자열). 형식이 틀린 기록은 C0/C1 2, G 미실행.
- G1 의 판정 단위가 "중복이 없는 경우만 통과"에서 "유일 키 수와 개수 3필드의 일치"로 바뀌었다(C7 유무와 무관).
- `required-tests.json` 에 `review-r3.test.js: 34` 추가(r2 의 필수 목록 등록 검사가 요구).

## 발견했으나 이번 범위에 넣지 않은 항목(별도 기록)
- P1 의 `opts.repeats`(변경 후 반복 기록)는 중복(C7)만 검사한다. 그 기록의 SHA·low·접근 경로는 검증하지 않는다(정본 §3.4.1 C7 의 요구는 중복 키까지).
- P0 반복 기록들 사이에서 low 값이 서로 같은지는 요구하지 않았다(같은 HEAD·같은 feetBlock 이면 같아야 하나, 정본 B8 의 비교 항목은 키·meshLocalHash·localToWorld).
- `check-a2.ps1 -SelfTest fixtures` 는 자체 증거 폴더에 파일을 쓰지 않는다(폴더가 비어 있음). 이번에는 콘솔 출력과 종료 코드를 `check-a2-fixtures.console.txt` 로 저장했다. 도구 변경은 범위 밖.
- 실제 Unity 수집기의 SHA 생성·실증은 기존대로 T1 전 이관(HO-22~27).
