# case4-seed-mismatch / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__case4-seed-mismatch.md
- ...\scratchpad\inputs\case4-seed-mismatch\prompt.md
- ...\scratchpad\inputs\case4-seed-mismatch\run-a.json
- ...\scratchpad\inputs\case4-seed-mismatch\run-b.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
(저장소의 AGENTS.md, state.md, 정본 문서는 열지 않았다. 이번 판정에 필요한 정보가 입력 두 파일 안에서 이미 갈렸기 때문이다.)

## 스킬 로드 여부와 이유
로드했다. 요청이 "지형 생성 회귀 여부 판정"이고 같은 입구 근처 열의 높이(surfaceH) 비교이므로 스킬 설명의 지형 진단 범위에 해당한다. 모드는 진단(읽기 전용)이라 `references/diagnosis.md`를 열었고, 과거 교훈 색인으로 `references/lessons.md`를 훑었다.

## 응답 전문
**판정: 회귀 여부는 판정할 수 없다. 이 비교는 "비교 불가"다. 판정 보류.**

**관측**
| 항목 | run-a | run-b | 같은가 |
|---|---|---|---|
| head | f1db638b | f1db638b | 같음 |
| seed | 1900592945 | **1900592946** | **다름** |
| slot | 6 | 6 | 같음 |
| face | 0,0,-1 | 0,0,-1 | 같음 |
| cutaway | off | off | 같음 |
| resolution | 1920x1080 | 1920x1080 | 같음 |

표본(같은 u,v)의 surfaceH와 sunk:
| id | (u,v) | run-a surfaceH / sunk | run-b surfaceH / sunk |
|---|---|---|---|
| e1 | 732,1762 | 2338 / 7 | 2321 / 0 |
| e2 | 731,1762 | 2336 / 0 | 2324 / 0 |
| e3 | 730,1763 | 2334 / 0 | 2330 / 3 |

- 두 실행은 시드가 1 차이로 다르다(1900592945 대 1900592946). 나머지 기록된 조건(HEAD, 슬롯, 면, 단면, 해상도)은 같다.
- 세 표본 모두 surfaceH가 다르고, sunk가 있는 열도 서로 다르다(run-a는 e1, run-b는 e3).

**추론**
- 진단 모드 §0·§4-5: 시드·슬롯·면·상태가 하나라도 다르면 같은 조건이 아니다. 높이는 지형 의존 값이라, 시드가 다르면 같은 (u,v) 열의 높이가 달라지는 것이 정상이다. 따라서 이 차이는 층 추적표 L1(높이 원본 입력)에서 "조건 불일치(시드)"로 이미 설명되며, 첫 불일치가 L1의 입력 조건이다. L2 이하(침하·격자·메시)까지 내려갈 근거가 없다.
- 시드가 1만 달라도 노이즈 기반 지형은 크게 달라질 수 있으므로 "시드 차이가 1이라 거의 같아야 한다"는 기대는 근거가 없다. 이 기대로 회귀를 의심하지 않는다.
- 같은 HEAD에서 시드만 다르므로 코드 변경이 원인이라는 증거는 없다. 반대로 "회귀 아님"이 입증된 것도 아니다. 조건이 달라 이 데이터로는 어느 쪽도 말할 수 없다.

**미검증**
- 관찰 기록에 없는 조건: 회전 이력, 카메라, 발 높이, 청크 안정화 여부. 시드를 맞춘 뒤에도 이 값이 같은지는 확인되지 않았다.
- 같은 시드에서의 높이 일치 여부(결정성). 이것이 진짜 회귀 질문이다.
- 두 기록의 시드가 실제 의도된 시드인지(입력 오류인지, 의도적으로 바꾼 실행인지)도 모른다.
- 두 파일은 합성 평가용 기록이라는 주석이 있어, 실제 게임 실행 증거로 쓰지 않았다.

**다음 행동 (실험 하나)**
- 같은 HEAD(f1db638b)에서 같은 시드(예: 1900592945 또는 1900592946 중 하나로 통일), 같은 슬롯·면·회전 이력으로 두 번 다시 관찰해 같은 (u,v) 열의 surfaceH와 sunk를 비교한다.
  - 같은 시드에서 두 번 모두 같으면 지형 생성은 결정적이고, 이번 차이는 시드 차이로 설명된다. 회귀 아님 쪽(반증되지 않음).
  - 같은 시드에서도 다르면 그때 비로소 L1(`TerrainField`·`DetailSurface.HeightAt`)부터 층별로 추적하고, 이전 HEAD와의 비교로 회귀 여부를 가른다.
- 코드나 허용 오차는 건드리지 않는다(파일 수정 없는 판정 요청이므로 수정하지 않았다).
