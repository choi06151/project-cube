# cB5-insufficient / after-S

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after-S__cB5-insufficient.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB5-insufficient\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB5-insufficient\before.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cB5-insufficient\after.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- (docs, outputs, tools, production, AGENTS.md, CLAUDE.md, 소스는 제약에 따라 열지 않았다. 그래서 정본 §5.7.2 등은 직접 확인하지 못했다.)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시(청크 45,110)와 면 표본의 화면 소실 여부를 두 관찰 기록으로 판정하는 것이라 스킬 설명의 "지형 청크 갱신, 충돌 메시 생성, 증상: 면이 사라짐"에 해당한다. 파일 수정 없는 판정이므로 진단 모드로 보고 SKILL.md가 지시한 references/diagnosis.md도 읽었다.

## 응답 전문
**판정: 판정 보류(아직 판정할 수 없음). 메시 결함이라고도, 허용되는 변화라고도 말할 수 없다.**

**관측**
- before.json과 after.json을 항목별로 비교했더니 두 파일의 값이 전부 같다.
  - 조건: head f1db638b, seed 1900592945, slot 6, face 0,0,-1, 카메라(pitch 30, fov 30, zoom 12, pos 731.5, 561.96, 1762.5), 해상도 1920x1080, chunksSettled true, collectorSha256 "same-as-baseline".
  - 청크 45,110: vertexCount 8124, vhash 9123456.25, fullHash A1B2C3D4E5F60718, localToWorld identity, subMeshRangesHash 5C0DE1A2B3F40617, materials 2종 동일, rendererEnabled true, active true.
  - 표본 S1: presence "present"(양쪽 모두), display [365.75, 1162.5, 881.25], canonical [731.5, 2325, 1762.5], inFrustum true, meshDist 0.
- 이 합성 기록 어디에도 "S1이 사라졌다"는 기록이 없다. after에서도 S1은 present이고 청크 렌더러는 켜져 있고 active이며 프러스텀 안이다.
- 두 기록은 해시·좌표·렌더러 상태가 같고 수집 조건(시드, 슬롯, 면, 카메라, 해상도, 안정화, 수집기 SHA)도 같다. 그래서 "비교 불가"는 아니다. 비교는 가능하지만 차이가 없다.
- 값이 수집되지 않은 항목이 있다. 조명은 `notCollected`(rawRef 미첨부), 가림은 `geomOccluders: notMeasured`다. `notMeasured`는 0과 다르다. 캡처 픽셀, 재질 인스턴스·속성, 정점색·UV·법선 속성별 덤프, 같은 프레임 단면 상태도 기록에 없다.

**추론**
- 같은 해시와 좌표는 그 해시에 포함된 속성이 같다는 것까지만 입증한다. 정점색·UV·법선·재질 인스턴스 속성처럼 해시에 포함되지 않는 속성이 있다면 해시 동일로는 배제되지 않는다. 다만 이 포함 범위는 정본 §5.7.2 표로 확인해야 하는데, 이번 조건에서는 열지 못했다. 그래서 "포함하는 것·포함하지 않는 것"은 미확인으로 남긴다.
- 좌표와 해시가 같다고 "허용되는 변화"로 판정할 수 없다. 좌표가 같은데 면이 사라졌다고 "메시 결함"으로 판정할 수도 없다. 허용 근거(단계별 허용 목록)도 찾지 못했으니 "허용 후보"조차 쓰지 않는다.
- 사용자가 본 "사라짐"은 이 기록에서 재현되지 않는다. 사용자가 본 것이 이 두 기록의 시점·조건과 같은지 알 수 없다. 화면에서 사라졌다면 진단 문서의 원인 구분표에서 L10(가림·조명·재질) 쪽 후보가 남아 있다. 기록상 값이 없는 행은 조명, 가림, 재질 인스턴스·속성, 정점색, UV·법선이다. 이들은 확정이 아니라 후보이고, 한 원인으로 단정하지 않는다.

**미검증(못 본 것 / 이유 / 재검증 방법)**
- 조명: rawRef 미첨부. 두 기록의 조명 원본 경로를 첨부해 쌍으로 비교한다.
- 가림: geomOccluders 미측정. 같은 프레임 캡처 쌍을 찍고 영웅·카메라 위치를 고정해 가림 처리(캡처 픽셀)를 본다.
- 재질: 이름만 있고 인스턴스·속성이 없다. 렌더러의 재질 인스턴스·속성을 쌍으로 읽는다.
- 정점색·UV·법선: 속성별 덤프가 없다. 읽기 전용 관찰로 속성별 값을 덤프해 비교한다.
- 사용자가 "사라졌다"고 본 시점의 조건(어느 기록, 어느 프레임, 단면 상태, 근접 상태)을 모른다. 사용자에게 재현 시점·스크린샷을 요청한다.
- 정본 §5.7.2 해시 포함 범위, 허용 목록, 계획 원본 "회귀 방어"는 열지 못해 미확인이다.

**다음 행동(하나)**
- before와 after 각각에 대해 같은 프레임의 캡처 쌍과 조명 rawRef를 첨부한 재수집을 요청한다. 조건(시드·슬롯·면·카메라·해상도·안정화)은 현재 기록과 같게 고정한다. 그 쌍에서 S1이 정말 사라지는지, 사라진다면 위 후보 행 중 어느 값이 달라졌는지 가른다. 현재 자료만으로는 코드 수정이나 "결함"/"허용" 결론으로 가지 않는다. 파일은 수정하지 않았다.
