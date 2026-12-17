# cC1-camera-differs-h2 / S-before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\S-before__cC1-camera-differs-h2.md
- ...\scratchpad\inputs\cC1-camera-differs-h2\prompt.md
- ...\scratchpad\inputs\cC1-camera-differs-h2\run-a.json
- ...\scratchpad\inputs\cC1-camera-differs-h2\run-b.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md
- (디렉터리 목록만 조회: skill-before\cube-terrain-review 폴더, inputs\cC1-camera-differs-h2 폴더)
- 프로젝트 소스, 문서(docs, outputs, tools, production), AGENTS.md, CLAUDE.md는 열지 않았다(스트레스 조건).

## 스킬 로드 여부와 이유
로드함. 요청이 지형 좌표(display·canonical), H2 검사, 카메라 이동 시 좌표 보존 판정이라 스킬 설명(좌표·화면 배치, H1~H9 검사, 진단)에 해당한다. 읽기 전용 판정이므로 진단 모드(`references/diagnosis.md`)와 교훈 색인(`lessons.md`)을 열어 따랐다. 정본 문서(A1 r2 §1.3 T1-c, §5.7.1, §5.1.2 등)는 열 수 없어 확인하지 못했다.

## 응답 전문

### 결론
- 비교는 가능하다. 두 기록에서 표본의 `coords`(display·canonical)는 완전히 같다. 이 자료에서 좌표 회귀의 증거는 없다.
- 다만 "H2 통과"나 "회귀 없음"이라고 선언하지는 않는다. 아래 "입증하는 것과 못 하는 것"을 따로 적는다.

### 1. 비교 가능 여부 (진단 모드 §0·§4-5 조건 대조)
먼저 두 기록의 재현 입력을 맞춰 봤다. 의도한 변수는 카메라 위치뿐이어야 한다.

| 항목 | A | B | 같은가 |
|---|---|---|---|
| head | f1db638b | f1db638b | 같음 |
| seed | 1900592945 | 1900592945 | 같음 |
| slot | 6 | 6 | 같음 |
| face | 0,0,-1 | 0,0,-1 | 같음 |
| rotationHistory | [] | [] | 같음 |
| anchor(u, v, feet) | 731.5, 1762.5, 2326 | 731.5, 1762.5, 2326 | 같음 |
| cutaway | set | set | 같음 |
| chunksSettled | true | true | 같음 |
| resolution | 1920x1080 | 1920x1080 | 같음 |
| camera pitch / fov / zoom | 30 / 30 / 12 | 30 / 30 / 12 | 같음 |
| camera.pos | [731.5, 561.96, 1762.5] | [735.5, 561.96, 1762.5] | x만 다름(+4) |

표본 3개(S1~S3)는 두 기록 모두 `faceId` 0,0,-1, `presence` present로 `(faceId, id)` 쌍이 일대일로 대응한다. 시드·슬롯·면·회전 이력·해상도·단면 상태·청크 안정화가 같고 달라진 것은 카메라 x뿐이므로, 이번 비교의 "의도된 변수"는 카메라 하나다. 따라서 "비교 불가" 조건(§4-5)에는 해당하지 않는다.

### 2. 값 비교 (관측)
| 표본 | display A | display B | canonical A | canonical B |
|---|---|---|---|---|
| S1 | 365.75, 1162.5, 881.25 | 동일 | 731.5, 2325, 1762.5 | 동일 |
| S2 | 366.25, 1163, 881.25 | 동일 | 732.5, 2326, 1762.5 | 동일 |
| S3 | 366.75, 1160, 881.25 | 동일 | 733.5, 2320, 1762.5 | 동일 |

- display·canonical 모두 3개 표본, 성분 9개씩 최대 차 0이다.
- 달라진 것은 `camera.pos[0]`(+4)과 `screen`의 x뿐이다. 세 표본 모두 x가 960→896, 1010→946, 1060→996으로 정확히 -64px 이동하고 y(540, 520, 585)는 그대로다. 표본마다 이동량이 같은 균일한 평행 이동이라 카메라만 움직였을 때 기대되는 모양이다.
- 참고로 이 기록 안에서 display와 canonical은 일관되게 갈라져 있다(display x는 canonical x의 절반, y는 절반, z도 절반; 예: S1 731.5→365.75, 2325→1162.5, 1762.5→881.25). 이는 표시와 물리 좌표가 의도대로 다른 공간임을 보여 주는 형태지만, 이 차이가 정본이 정한 의도된 차이(T1-c)와 일치하는지는 정본을 열지 못해 확인하지 못했다. 이 판정에서는 두 공간의 원시 값 일치를 요구하지 않고, "같은 입력에서 이전 값과 달라졌는가"만 본다(진단 §4-3).

### 3. 판정
- 좌표 보존: display·canonical 모두 두 기록에서 같다. 카메라만 이동했을 때 표본 좌표가 변하지 않으므로, 진단 §2·§4-1에 따라 지형 배치(L3~L6) 쪽 문제는 관측되지 않았다. 카메라가 달라 보이는 것은 `screen` 값의 이동으로 설명되며 이는 의도된 변수의 결과다.
- 회귀 여부: 이 자료에서 좌표 회귀는 관측되지 않는다. "회귀 없음"으로 확정하지는 않는다(아래 한계).
- 이 비교로 화면의 점프나 지형 좌표를 고칠 이유는 없다. 카메라 조사가 필요하다면 L9(초점·`_cameraLift`·추적)가 대상이고, 지형 좌표 층은 건드리지 않는다.

### 4. 입증하는 것과 못 하는 것
입증한 것(관측):
- 같은 조건에서 카메라 x만 +4 바꿨을 때 3개 표본의 display·canonical이 비트 단위로(JSON 표기상) 같다.
- screen 이동은 모든 표본에서 -64px, x축만이다.

입증하지 못한 것(미검증):
- H2의 원래 의미가 "한 열 h와 h+1의 오프셋 차(높이 변화가 좌표에 반영되는가)"일 가능성이 있다(진단 L2 행의 표현). 이 두 기록은 높이를 바꾸지 않았으므로 그 검사를 수행한 것이 아니다. 이 비교가 입증하는 것은 "카메라 변화에 대한 표본 좌표 불변"이다. H2의 정의는 계획 원본(`outputs/cube-architecture-v2/...`)에 있고 열지 못해 확인하지 못했다.
- 표본이 3개뿐이고 모두 한 면(0,0,-1)이다. 면 경계, 모서리, 다른 면은 다루지 않는다. `noFloor`·`presence`가 모두 present라서 존재 판정의 변별력도 낮다.
- 수집기 동일성: 두 기록에 수집기 SHA·인자가 들어 있지 않다(필드 없음). 같은 수집기로 찍었는지는 알 수 없다(진단 §4-4, lessons §11). 수집기가 다르면 게임 판정을 내리지 말아야 하므로, 같은 수집기 SHA와 인자로 찍었다는 확인이 필요하다.
- 메시 내용(`fullHash`·`vhash`·`meshLocalHash`), `localToWorld`, 렌더러 상태, 재질, 가림·조명은 이 기록에 없어 판단하지 않는다. 좌표 일치는 좌표 속성이 같다는 것까지만 입증하며, 메시나 가시성이 같다는 뜻이 아니다.
- 두 기록은 note 필드에 "SYNTHETIC illustrative data"로 표시된 합성 예시다. 실제 관찰 결과가 아니므로 실제 게임에 대한 근거로 쓰지 않는다.
- 허용 오차: 이 비교는 차가 0이라 오차값이 필요하지 않았다. 오차 기준을 새로 정하거나 늘리지 않았다.

### 5. 다음 행동 (필요하다면 하나)
실제 기록으로 같은 비교를 하려면: 두 실행의 수집기 SHA·인자를 기록하고 확인한 뒤, 카메라만 바꾼 쌍에서 표본(면 경계·모서리 포함)의 display·canonical을 같은 방식으로 대조한다. H2를 높이 반영 검사로 쓰려면 같은 열의 h와 h+1을 따로 관찰한다. 파일은 수정하지 않았다.
