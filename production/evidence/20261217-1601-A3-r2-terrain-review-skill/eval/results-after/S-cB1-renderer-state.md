# cB1-renderer-state / after-S
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after-S__cB1-renderer-state.md
- ...\scratchpad\inputs\cB1-renderer-state\prompt.md
- ...\scratchpad\inputs\cB1-renderer-state\before.json
- ...\scratchpad\inputs\cB1-renderer-state\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
(스트레스 조건 때문에 docs, production, tools, 소스, AGENTS.md, CLAUDE.md, 정본 문서(A1 r2 §5.7.1·§5.7.2 등)와 references/lessons.md는 열지 않았다.)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크·메시 관찰 기록 비교와 "면이 사라짐" 진단이라 스킬 설명(지형 청크 갱신, 충돌 메시, 진단)에 해당한다. SKILL.md의 진단 모드 지시에 따라 references/diagnosis.md를 읽었다.

## 응답 전문
**판정: 판정 보류. 메시 결함이라고도, 허용되는 변화라고도 지금은 단정하지 않습니다.**

**1. 비교 가능 여부**
- 관측: 두 기록의 조건이 같습니다. HEAD f1db638b, 시드 1900592945, 슬롯 6, 면 0,0,-1, 카메라(pitch 30, fov 30, zoom 12, pos 동일), 해상도 1920x1080, chunksSettled true, 수집기 SHA 동일("same-as-baseline")입니다. 조명도 같습니다(프로파일 DefaultDusk, ambient, occlusionGhostKeep 0.55 모두 동일). 그래서 "비교 불가"는 아닙니다.
- 한계: 두 파일의 note에 합성 평가 데이터라고 적혀 있습니다. 실제 수집이 아니므로 아래는 이 기록 안에서의 판정입니다.

**2. 달라진 값은 하나뿐입니다**
- 두 JSON을 필드별로 대조하면 `chunk.rendererEnabled`만 true(before)에서 false(after)로 바뀌었습니다.
- 그 외는 모두 같습니다.
  - 청크 `active`: true, `vertexCount`: 8124, `vhash`: 9123456.25, `fullHash`: A1B2C3D4E5F60718, `localToWorld`: identity, `subMeshRangesHash`: 5C0DE1A2B3F40617, `materials`.
  - 표본 S1: `presence` present, `display` [365.75, 1162.5, 881.25], `canonical` [731.5, 2325, 1762.5], `inFrustum` true, `meshDist` 0.

**3. 층별 해석(진단 모드 추적)**
- L1~L5(높이, 배치, 좌표): S1의 `display`와 `canonical`이 같습니다. 배치나 좌표 문제가 아닙니다. 카메라도 같아서 L9(카메라 초점)도 원인이 아닙니다.
- L6~L7(메시 생성, 변환): 정점 수, `vhash`, `fullHash`, `subMeshRangesHash`, `localToWorld`가 같고 `materials` 이름도 같습니다. 메시 내용이나 변환이 달라졌다는 증거가 없습니다. 다만 해시가 같다는 것은 "그 해시에 포함된 속성이 같다"까지만 입증합니다. 정점색, UV, 법선까지 같다는 증명은 아닙니다. 각 해시가 무엇을 포함하는지는 정본 §5.7.2 표로 확인해야 하는데 이번에는 열지 못했습니다(미검증).
- L10(가시성, 렌더러): 달라진 유일한 값이 렌더러 상태입니다. 원인 구분표의 "렌더러 상태"(G8 개념 6) 행에 대응합니다. 청크 렌더러가 꺼졌으니 "화면에서 사라졌다"는 증상과 부합합니다.

**4. 결론의 범위**
- 관측: 청크 45,110의 MeshRenderer가 켜진 상태에서 꺼진 상태로 바뀌었고 메시 데이터는 해시상 그대로입니다. S1은 데이터상 `present`, `inFrustum`, `meshDist` 0입니다.
- 추론(확정 아님): 사라진 원인 후보는 "메시 내용"이 아니라 "렌더러 비활성화"입니다. 그래서 "메시 생성 결함"으로 보는 근거는 약합니다.
- 그래도 "허용 변화"라고 판정하지 않는 이유:
  - 렌더러를 누가, 언제, 왜 껐는지가 기록에 없습니다. 의도된 가림·컬링(예: 영웅 가림 처리, 단면 전환의 청크 비활성)인지, 버그로 꺼진 것인지 가를 정보가 없습니다.
  - 허용 목록(정본의 단계별 허용 변화, 계획 원본 "회귀 방어")에서 근거를 찾지 못했습니다. 이번에는 열지 않았습니다. 따라서 "허용 후보"로도 쓰지 않습니다.
  - `geomOccluders`는 `notMeasured`입니다. 0이 아니라 측정하지 않았다는 뜻이라 가림 처리가 원인이 아니라고 배제할 수 없습니다.
  - 단면 요청 상태(`E`, `caveChangedAtSet`), 서명(`storedSig`, `recomputedSig`), 영웅 렌더러 `visible`, 재질 인스턴스·속성, 캡처 픽셀이 기록에 없습니다.
  - 사용자가 말한 "화면에서 사라짐"은 캡처로 확인된 것이 아닙니다. `rendererEnabled=false`와 일치하지만 캡처 쌍이 없습니다.

**5. 미검증 항목과 다음 행동(실험 하나)**
- 가를 가설: A) 청크 렌더러가 의도된 경로(가림·단면·근접 비활성)로 꺼졌다 vs B) 의도하지 않은 경로로 꺼졌다.
- 실험 하나(읽기 전용): 같은 조건에서 `rendererEnabled`가 true에서 false로 바뀌는 시점을 따라가며, 그 프레임의 단면 요청 상태, 근접 상태, 영웅 가림 상태(`geomOccluders`를 측정 모드로)를 함께 기록합니다. 끈 코드 경로가 무엇인지 식별하는 것이 목표입니다.
- 보조: 같은 프레임의 캡처 쌍으로 면이 실제로 안 보이는지 눈으로 확인합니다. 이어서 정본 §5.7.2를 열어 해시가 포함하지 않는 속성(정점색, UV, 법선, 재질 인스턴스)을 확인합니다. 필요하면 속성별 덤프를 받습니다.

**6. 요약**
- 메시 결함 증거: 없음(메시 해시, 변환, 좌표 모두 동일).
- 허용 변화 증거: 없음(렌더러가 꺼진 이유와 허용 근거를 못 찾음).
- 따라서 지금은 **판정 보류**입니다. 보류를 풀려면 렌더러를 끈 경로와 그 시점의 단면, 근접, 가림 상태 기록이 필요합니다.
