# T0 원본 → observation/1 r2.3 변환·스키마·오라클 검증

상태: **전부 통과**

## 스키마 검사(정상 T0 데이터가 거부되지 않는가)
| 원본 | 스키마 | ID | 표본 존재 상태 | 청크 | 굴 지도(derived) | noFloor 사유 |
|---|---|---|---|---|---|---|
| r2 A-entrance-natural | ✅ | 51 | {"present":51} | 144 | present/true | — |
| r2 B0-natural-on | ✅ | 51 | {"present":51} | 144 | present/true | — |
| r2 B1-off | ✅ | 51 | {"present":51} | 144 | present/true | — |
| r2 B2-on | ✅ | 51 | {"present":51} | 144 | present/true | — |
| r2 B3-off | ✅ | 51 | {"present":51} | 144 | present/true | — |
| r2 C0-natural-on | ✅ | 51 | {"present":46,"noFloor":5} | 144 | present/true | column |
| r2 C1-off | ✅ | 51 | {"present":46,"noFloor":5} | 144 | present/true | column |
| r2 C2-on | ✅ | 51 | {"present":46,"noFloor":5} | 144 | present/true | column |
| r2 C3-off | ✅ | 51 | {"present":46,"noFloor":5} | 144 | present/true | column |
| r1 a-off-settled | ✅ | 25 | 전부 present | 144 | notCollected | — |
| r1 a-off-switch | ✅ | 25 | 전부 present | 144 | notCollected | — |
| r1 b-on-settled | ✅ | 25 | 전부 present | 144 | notCollected | — |
| r1 b-on-switch | ✅ | 25 | 전부 present | 144 | notCollected | — |
| r1 c-off-settled | ✅ | 25 | 전부 present | 144 | notCollected | — |
| r1 c-off-switch | ✅ | 25 | 전부 present | 144 | notCollected | — |

구 계약(r2.2 G5 "viewport x,y ∈ [0,1]")을 스키마로 쓰면 정상 좌표 표본 251/439 개가 거부된다. r2.3 은 범위 제한을 두지 않고 `inFrustum` 재계산 일치로 검사한다.

## 오라클
41/41 일치

## 자기 비교(같은 관찰끼리, 기대 종료 0)
| 상태 | 표본 | 청크(T0 호환 필드) |
|---|---|---|
| A-entrance-natural | 0 | 0 |
| B0-natural-on | 0 | 0 |
| B1-off | 0 | 0 |
| B2-on | 0 | 0 |
| B3-off | 0 | 0 |
| C0-natural-on | 0 | 0 |
| C1-off | 0 | 0 |
| C2-on | 0 | 0 |
| C3-off | 0 | 0 |

## 실제 상태 쌍 비교(표본)
| 쌍 | 종료 | 기대 | 일치 | 비정상 검사 |
|---|---|---|---|---|
| B0-natural-on → B1-off | 0 | 0 | ✅ |  |
| B1-off → B2-on | 0 | 0 | ✅ |  |
| B2-on → B3-off | 0 | 0 | ✅ |  |
| C0-natural-on → C1-off | 0 | 0 | ✅ |  |
| C1-off → C2-on | 0 | 0 | ✅ |  |
| C2-on → C3-off | 0 | 0 | ✅ |  |
| A-entrance-natural → B0-natural-on | 2 | 2 | ✅ | S3.fixed:incomparable; S7.values:notrun |
| B0-natural-on → C0-natural-on | 2 | 2 | ✅ | S3.fixed:incomparable; S5.presence.fixedMismatch:incomparable; S7.values:notrun |
| r1 b-on-settled → r2 B0(교차 세대) | 2 | 2 | ✅ | S7.values.fieldIncomparable:incomparable |