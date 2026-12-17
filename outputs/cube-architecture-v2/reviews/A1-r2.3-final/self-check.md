# 자체 점검 (A1 r2.3 최종 정정) — 네 단계 구분(§8.1)

이 점검은 **설계 검증**이다. 구현 검증이 아니다(수집기 구현·Unity 실행 없음).

| 단계 | 한 것 | 결과 |
|---|---|---|
| ① 원본 실측 | 입력으로 실제 T0 r2 B0 관찰(51표본)을 변환해 사용, T0 변환 검증 재실행(`out/t0-validate.md`) | 스키마 15/15, 오라클 41/41, 자기 비교 9/9, 쌍 비교 9/9 유지 |
| ② 추상 시뮬레이션 | 사용하지 않음 | — |
| ③ 실제 계약 픽스처 | 기존 167행 재실행(정정 엔진·정정 스크립트), 신규 noFloor 136행·축 42행, 충돌 F2 20행 | 아래 표 |
| ④ 미래 수집기·게임 검증 | **하지 않음** | A1 범위 밖(§3.4.3) |

## 수치
| 검사 | 결과 | 증거 |
|---|---|---|
| 외부 반례 재현(r2.3 엔진) | X2·X3·X4 불일치 재현, X1 일치. 추가로 반대 방향 포함 **계약 행 13/130 불일치**(NF 10 + X 3, 허용 목록 AL 5행은 기능 부재로 별도) | `out/nofloor-final-before-r2.3.json` |
| noFloor 최종 판정표(정정 엔진) | 종료 코드 **136/136**, 축(지도·ID·좌표) **42/42** | `out/nofloor-final-after.json` |
| 허용 목록 AL 6행 | 6/6 | 같은 파일 |
| 충돌 F2(§3.4.1 최종 판정표, P0·P1) | **20/20** (엔진 무변경) | `out/collision-final.json` |
| 기존 판정 행렬 | **167/167**(R18 N16 P19 F10 I9 FA11 V7 M12 OV5 CV2 CB14 CC24 K20) | `out/verdict-summary.json`, `verdict-matrix.md` |
| 우선순위 1>3>2>0 | 32건 위반 0 | `out/priority-check.txt` |
| 문서 간 규칙 일치 | 27 PASS / 0 FAIL(A2 ID 1~33 분류 누락 0, 옛 서술 잔존 0, 상태·정본 참조 일치) | `out/doc-consistency.txt` |
| `tools\verify.ps1`(Unity 미실행) | FAIL 0, 종료 2 는 NOT_RUN(`unity-mcp`·`unity-tests`) 때문 — 게임 코드 무변경이라 `-Batch` 생략 | `out/verify-static.txt` |
| B류 탐침(엔진 갭 기록) | 15개 중 엔진 불일치 10개 → A2 이관 | `out/b-class-probes.json` |

## 기존 검증을 바꾼 곳 (전부)
1. 엔진 `compareTable`: presence 비교를 `classifyPair`(순서 L→NC→I→M→F→좌표)로 교체. 체크 ID 신설 `S5.map.change`·`S5.map.fixedMismatch`·`S5.noFloor.mapAbsentPair`, 제거 `S5.noFloorReason`(fail).
2. 기존 픽스처 **N12 의 `has` 검사 ID 하나**: `S5.noFloorReason:fail` → `S5.map.change:fail`(기대 종료 코드 1 은 그대로). 다른 166행은 수정 없음.
3. 판정 행렬 재생성 시 `run-cases-physical.js` 에 `module.exports` 항목(`colRun` 등)만 추가(판정 로직 변경 없음).
기대 종료 코드를 바꾼 기존 픽스처는 없다. 정본의 규칙이 1 에서 2 로 바뀐 것은 §5.3.2 표의 `present↔noFloor·mapIncomplete/unknown` 조합(기존 픽스처에는 없었음).

## 알려진 한계
⒜ 검사별 고정 조건 H2·H5·H7 은 코어 집합만 모델링(r2.3 한계 유지). ⒝ 충돌·단면 행은 합성 입력. ⒞ `tickLiveness` 입증 방법 열림(HO-28). ⒟ 해시 49건 C# 교차검증은 이번에 재실행하지 않았다(해시 알고리즘 무변경: r2.3 의 49/49 를 유지, 재현은 `scripts/hashcheck`). ⒠ 기대값(NF 126행)은 사람(에이전트)이 도출했으며 외부 검토자가 독립 재도출해야 한다.
