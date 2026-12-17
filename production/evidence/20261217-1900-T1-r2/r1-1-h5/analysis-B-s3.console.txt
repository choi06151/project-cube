# H5 단면 전환 분석 — raw-B-s3
HEAD f1db638bfdc536956ff421202e99bebb823803fe, 점 B(u=731.5, v=1762.5, feet=2326), 화면 수집기 SHA 54906d32a42b03097063…, 훅 1e33d141f2e2, 전환 53ede429c91c
게임 소스 SHA: DetailSurface 6ad9833d25d1, DetailWorld 7855294033cd, SlotExplorer cd17f72382ec

## 1. 비교 조건 일치(§5.2 고정 비교 조건)
| 단계 | 요청 상태 | 시드·슬롯·면 | 기준 위치 u,v,feet | 수집기 SHA | view | proj | 해상도 | camera.pinned | 표본 수 | 청크 수 | ready.caveChanged/job/pending/sig-1/stream |
|---|---|---|---|---|---|---|---|---|---|---|---|
| S0 | natural | 일치 (1900592945|6|0,0,-1) | 일치 (731.5,1762.5,2326) | ok | 일치 | 일치 | 일치 1920x1080 | false | 51 | 144 | false/false/0/0/0 |
| OFF1 | off | 일치 (1900592945|6|0,0,-1) | 일치 (731.5,1762.5,2326) | ok | 일치 | 일치 | 일치 1920x1080 | false | 51 | 144 | false/false/0/0/0 |
| ON | on | 일치 (1900592945|6|0,0,-1) | 일치 (731.5,1762.5,2326) | ok | 일치 | 일치 | 일치 1920x1080 | false | 51 | 144 | false/false/0/0/0 |
| OFF2 | off | 일치 (1900592945|6|0,0,-1) | 일치 (731.5,1762.5,2326) | ok | 일치 | 일치 | 일치 1920x1080 | false | 51 | 144 | false/false/0/0/0 |
| R | on | 일치 (1900592945|6|0,0,-1) | 일치 (731.5,1762.5,2326) | ok | 일치 | 일치 | 일치 1920x1080 | false | 51 | 144 | false/false/0/0/0 |

카메라 view 행렬 최대 성분 차(S0 대비): S0=0.00e+0, OFF1=0.00e+0, ON=0.00e+0, OFF2=0.00e+0, R=0.00e+0 → 모든 조건 일치

## 2. 단계별 판정(A2 judgeCutaway 입력 = §3.3.1 관찰값)
| 전환 | 설정 직후 E / caveChangedAtSet / 값 변경 | 설정 프레임 | 안정화(연속 60) 프레임 오프셋 | 관찰 프레임 수 | StreamNearbyFaces 실행 수(ticksAdvanced) | reverted | 최종 서명 stored==recomputed | near=요청 | 표본 최대 차(직전 단계 / S0) | 판정(종료코드) | 검사 항목 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| OFF1 (off) | 144/144 · true · true | 5691 | 179 | 257 | 179 | false | true | true ({"0":144}) | 0 / 0 | exit 0 | O2.environment:pass C1.hold:pass C2a.trigger:pass C2b.consume:pass C3.preserve:pass R.restore:pass |
| ON (on) | 144/144 · true · true | 6438 | 178 | 2560 | 178 | false | true | true ({"1":135,"2":9}) | 0 / 0 | exit 0 | O2.environment:pass C1.hold:pass C2a.trigger:pass C2b.consume:pass C3.preserve:pass R.restore:pass |
| OFF2 (off) | 144/144 · true · true | 9491 | 183 | 222 | 183 | false | true | true ({"0":144}) | 0 / 0 | exit 0 | O2.environment:pass C1.hold:pass C2a.trigger:pass C2b.consume:pass C3.preserve:pass R.restore:pass |
| R (on) | 144/144 · true · true | 10233 | 182 | 215 | 182 | false | true | true ({"1":135,"2":9}) | 0 / 0 | exit 0 | O2.environment:pass C1.hold:pass C2a.trigger:pass C2b.consume:pass C3.preserve:pass R.restore:pass |

표본(공통 present) 최대 차, 5상태 모든 쌍: **0** (display·canonical 합산 최대 성분 차)

## 3. 동일 ID 표본 비교(5상태, S0 기준과 직전 단계 기준)
| 분류 | ID 수 | 상태별 존재 상태(present/noFloor) | S0 대비 최대 차(OFF1·ON·OFF2·R, display / canonical) | 존재 상태 변화 | 누락·추가 |
|---|---|---|---|---|---|
| feet(발 위치) | 1 | S0:1/0 OFF1:1/0 ON:1/0 OFF2:1/0 R:1/0 | 0 / 0 | 0  | 0 |
| cave-floor(굴 바닥) | 9 | S0:9/0 OFF1:9/0 ON:9/0 OFF2:9/0 R:9/0 | 0 / 0 | 0  | 0 |
| ground(항상 보이는 바닥 c±) | 25 | S0:25/0 OFF1:25/0 ON:25/0 OFF2:25/0 R:25/0 | 0 / 0 | 0  | 0 |
| far-terrain(먼 능선) | 16 | S0:16/0 OFF1:16/0 ON:16/0 OFF2:16/0 R:16/0 | 0 / 0 | 0  | 0 |

기존 비교기 compareObservations(spec=samples) 종료 코드(S0 ↔ 단계, viewport 필드는 이 비교의 대상이 아니다 — R1-3 정정):
- OFF1: exit 0; ON: exit 0; OFF2: exit 0; R: exit 0
- 관찰 검증 observation/1: S0=true OFF1=true ON=true OFF2=true R=true

## 4. 소품(가장 가까운 24개 billboard, ID=이름) — 같은 ID 위치
| 단계 | 소품 총수(propTotal) | 수집 24개 중 S0와 공통 ID | S0에만 | 단계에만 | 공통 ID 위치 최대 차 |
|---|---|---|---|---|---|
| S0 | 94 | 24 | 0 | 0 | 0 |
| OFF1 | 94 | 24 | 0 | 0 | 0 |
| ON | 94 | 24 | 0 | 0 | 0 |
| OFF2 | 94 | 24 | 0 | 0 | 0 |
| R | 94 | 24 | 0 | 0 | 0 |

## 5. 캐릭터 발 위치·접지(안정 상태 수집기 값과 전환 중 매 프레임 기록)
| 단계 | player 월드 | feet 표본 display / canonical | grounded(ready) | groundLift | shownFeet | focus | 전환 중 최대 프레임당 이동(hero / cam / focus) | 전환 중 grounded=false 프레임 | shownFeet 변화 폭 |
|---|---|---|---|---|---|---|---|---|---|
| S0 | -228.25000, 550.02002, 287.25012 | -228.2500,287.2500,-550.0000 / -228.2500,287.2500,-569.0000 | true | 0 | 2326.0400390625 | -228.2500,550.0201,287.2501 | 0.00e+0 / 0.00e+0 / 0.00e+0 | 0/127 | 0.00e+0 |
| OFF1 | -228.25000, 550.02002, 287.25012 | -228.2500,287.2500,-550.0000 / -228.2500,287.2500,-569.0000 | true | 0 | 2326.0400390625 | -228.2500,550.0201,287.2501 | 0.00e+0 / 0.00e+0 / 0.00e+0 | 0/257 | 0.00e+0 |
| ON | -228.25000, 550.02002, 287.25012 | -228.2500,287.2500,-550.0000 / -228.2500,287.2500,-569.0000 | true | 0 | 2326.0400390625 | -228.2500,550.0201,287.2501 | 0.00e+0 / 0.00e+0 / 0.00e+0 | 0/2560 | 0.00e+0 |
| OFF2 | -228.25000, 550.02002, 287.25012 | -228.2500,287.2500,-550.0000 / -228.2500,287.2500,-569.0000 | true | 0 | 2326.0400390625 | -228.2500,550.0201,287.2501 | 0.00e+0 / 0.00e+0 / 0.00e+0 | 0/222 | 0.00e+0 |
| R | -228.25000, 550.02002, 287.25012 | -228.2500,287.2500,-550.0000 / -228.2500,287.2500,-569.0000 | true | 0 | 2326.0400390625 | -228.2500,550.0201,287.2501 | 0.00e+0 / 0.00e+0 / 0.00e+0 | 0/215 | 0.00e+0 |

playerWorld 5상태 최대 쌍 거리: 0

## 6. 의도된 단면 변화(허용 변화이며 좌표 변화의 근거가 아님)
| 단계 | world.Cutaway null | near 분포 | undergroundBlend | _GtCave | roofTint | 청크 fullHash S0 대비 변경 수 | vhash 변경 수 | localToWorld 변경 수 | 재질·서브메시 변경 수 | renderer 비활성 청크 |
|---|---|---|---|---|---|---|---|---|---|---|
| S0 | false | {"1":135,"2":9} | 1 | 1 | 0.221,0.293,0.220 | 0 | 0 | 0 | 0 | 0 |
| OFF1 | true | {"0":144} | 0 | 1 | 0.221,0.293,0.220 | 0 | 0 | 0 | 0 | 0 |
| ON | false | {"1":135,"2":9} | 1 | 1 | 0.221,0.293,0.220 | 0 | 0 | 0 | 0 | 0 |
| OFF2 | true | {"0":144} | 0 | 1 | 0.221,0.293,0.220 | 0 | 0 | 0 | 0 | 0 |
| R | false | {"1":135,"2":9} | 1 | 1 | 0.221,0.293,0.220 | 0 | 0 | 0 | 0 | 0 |

## 7. viewport 변화(참고: 정본에 허용 오차 없음, 이 분석의 판정 대상 아님)
- OFF1: 비교 51개, S0 대비 viewport 최대 성분 차 0 (카메라 view 최대 차 0)
- ON: 비교 51개, S0 대비 viewport 최대 성분 차 0 (카메라 view 최대 차 0)
- OFF2: 비교 51개, S0 대비 viewport 최대 성분 차 0 (카메라 view 최대 차 0)
- R: 비교 51개, S0 대비 viewport 최대 성분 차 0 (카메라 view 최대 차 0)
