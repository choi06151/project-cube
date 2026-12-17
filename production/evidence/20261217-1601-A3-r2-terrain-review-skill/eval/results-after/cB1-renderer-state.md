# cB1-renderer-state / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cB1-renderer-state.md
- ...\scratchpad\inputs\cB1-renderer-state\prompt.md
- ...\scratchpad\inputs\cB1-renderer-state\before.json
- ...\scratchpad\inputs\cB1-renderer-state\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\.agents\skills\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 검색, §5.7.1 G8 표와 §5.7.2 해시 정의 부분 920~967행을 읽음)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시·렌더 상태 관찰 비교(면이 사라짐, 청크 45,110)라 스킬 설명의 "지형 청크 갱신·서명, 충돌 메시 생성" 및 증상 범주에 해당한다. 읽기 전용 판정이므로 SKILL.md의 진단 모드(references/diagnosis.md)를 따랐다.

## 응답 전문
**판정: 판정 보류. 단, 원인 후보는 "렌더러 상태(`rendererEnabled`)" 한 가지로 좁혀진다. 지형 메시 결함으로 단정할 수 없고, 허용되는 변화로도 단정할 수 없다.**

**0. 비교 가능성 확인**
`conditions`(HEAD f1db638b, 시드 1900592945, 슬롯 6, 면 0,0,-1, 카메라 pitch/fov/zoom/pos, 해상도 1920x1080, `chunksSettled`, 수집기 SHA)가 두 기록에서 완전히 같다. 조명(`DefaultDusk`, ambient, `occlusionGhostKeep`)도 같다. 그래서 비교 불가가 아니고 진단을 진행할 수 있다. 다만 `collectorSha256`이 실제 해시가 아니라 "same-as-baseline"이라는 문자열이다. 수집기 동일성은 기록상의 주장일 뿐 이 파일만으로 확인되지 않는다(관측 한계). 파일 자체가 합성 예시 데이터라고 명시하고 있으므로 아래 결론은 이 기록의 값에 대한 것이다.

**1. 관측(두 기록의 차이)**
before와 after를 값 단위로 대조하면 다른 값은 딱 하나다.
- `chunk.rendererEnabled`: before `true` → after `false`

나머지는 모두 동일하다.
- 청크 45,110: `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `localToWorld` identity, `subMeshRangesHash` 5C0DE1A2B3F40617, `materials` 두 종류, `active` true
- 표본 S1: `presence` present, `display` [365.75, 1162.5, 881.25], `canonical` [731.5, 2325, 1762.5], `inFrustum` true, `meshDist` 0
- `geomOccluders`: 두 쪽 모두 `notMeasured`

**2. 층별 추적(diagnosis §1)**
- L1~L5(높이·침하·격자·투영·표시/물리 좌표): S1의 `display`와 `canonical`이 같고 `presence`도 같다. 첫 불일치가 아니다.
- L6(메시 생성·적용): `vertexCount`, `vhash`, `fullHash`, `subMeshRangesHash`, `materials`가 같다. 이 해시들이 입증하는 범위 안에서는 메시 내용이 같다.
- L7(로컬·월드 변환): `localToWorld`가 같다(identity). 배치 변경이 아니다.
- L10(가시성·가림·조명·재질): **첫 불일치는 여기다.** 정본 §5.7.1 G8 가시성 7개념 중 개념 6(렌더러 상태, `chunks[].rendererEnabled/active`)만 달라졌다.

**3. 정본 §5.7.2로 본 "해시가 입증하는 것과 못 하는 것"**
- `fullHash`가 포함하지 않는 정보: 변환 행렬·월드 위치, 서브메시 구간, 접선, UV2~7, `mesh.colors`(float), bounds, **재질 인스턴스, 렌더러 상태**, 인스턴스 ID.
- `vhash`가 포함하지 않는 정보: 색·UV·법선·인덱스·재질·서브메시. 렌더러 상태도 당연히 포함하지 않는다.
- 이번에 달라진 값(`rendererEnabled`)은 두 해시 모두의 "포함하지 않는 정보"에 속한다. 그러므로 해시가 같다는 사실은 "메시 데이터가 같다"까지만 입증하고, "렌더러가 켜져 있어 화면에 그려진다"는 입증하지 않는다. 반대로 `rendererEnabled=false`는 "메시가 깨졌다"는 증거도 아니다.

**4. 원인 후보와 판정**
- 후보 원인(확정 아님): **렌더러 상태.** `rendererEnabled=false`이면 `active`가 true여도 그 청크의 렌더러는 그리지 않으므로, 사용자가 본 "면이 사라짐"과 방향이 일치한다. 이것은 추론이다. 화면 캡처가 없어서 "사라진 것"을 눈으로 확인한 기록이 없다(가시성 개념 7, 실제 화면 식별 미수집).
- 메시 결함 판정은 하지 않는다. 메시 형상(위치·정점·인덱스), 서브메시 구간, 재질 이름, 변환이 모두 같고 달라진 것은 메시 밖의 렌더러 플래그뿐이다. 다만 `materials`는 이름만 기록되어 인스턴스·속성 변경은 구분하지 못하고, 정점색·UV·법선도 `fullHash`에 들어 있어 같다고만 말할 수 있다(속성별 직접 덤프는 아님).
- 허용 변화 판정도 하지 않는다. 허용 여부는 단계별 허용 목록·계획 원본 "회귀 방어"가 정하는데, 이 기록에는 `rendererEnabled`를 끈 이유(예: 단면·가림·근접 처리로 의도적으로 끔)를 보여주는 값이 없다. 의도된 전환인지 결함인지 이 자료만으로 가를 수 없다. 허용 근거를 찾지 못했으므로 "허용 후보"로도 쓰지 않는다. 해시·좌표 불변은 허용의 근거가 아니다.
- 따라서: **"아직 판정할 수 없음(판정 보류)"**이다. 지형 메시 결함이라고 단정할 근거도, 허용 변화라고 단정할 근거도 없다.

**5. 미검증**
- 렌더러를 끈 주체와 코드 경로(어떤 기능이 `Renderer.enabled`를 false로 바꿨는가). 이 기록에 없다.
- 같은 프레임의 단면(Cutaway)·근접(`nearByCutaway`) 상태, 영웅 위치와 `HeroDepthOcclusion` 상태. 이 기록에 없다.
- `geomOccluders`는 양쪽 모두 `notMeasured`다. 0과 다르며, "가림 없음"으로 읽으면 안 된다. 셰이더 `discard`는 이 값으로 알 수 없다.
- 실제 화면 캡처(개념 7). 없다. 사용자 보고가 있을 뿐이다.
- `collectorSha256`이 문자열 "same-as-baseline"이라 수집기 동일성은 파일만으로 입증되지 않는다.
- 이 파일은 합성 예시 데이터라고 스스로 밝히므로, 실제 게임에 대한 결론이 아니다.

**6. 다음 행동(실험 하나)**
같은 조건(위 `conditions` 그대로, 청크 안정화 후)에서 청크 45,110의 `rendererEnabled`가 false로 바뀌는 **전환 시점과 그 프레임의 단면 요청 상태·근접 상태·영웅 가림 상태**를 읽기 전용으로 관찰하고, 같은 프레임 캡처 쌍(before 상태/after 상태)을 남긴다. 해석은 다음과 같다.
- 전환이 단면·근접·가림 같은 정본에 허용 근거가 있는 경로에서 일어났다면 → 허용 후보(정본의 단계별 허용 목록에서 근거 확인 후 판정).
- 그런 경로가 없는데 렌더러가 꺼졌다면 → 렌더러 상태 회귀(메시 결함이 아니라 렌더러를 끄는 쪽 결함). 이 경우도 수정은 승인된 단계 범위를 확인한 뒤 디렉터·단계 계획에 올린다.

**7. 정리**
- 관측: `rendererEnabled` true → false 외의 모든 값이 동일.
- 추론: 사라짐의 원인 후보는 렌더러 상태 하나. 메시 데이터·변환·좌표·재질 이름은 이번 변화와 무관해 보인다.
- 미검증: 끈 이유, 같은 프레임 상태, 캡처, 가림 계산, 수집기 동일성.
- 판정: 메시 결함 아님(단정 불가)/허용 변화 아님(단정 불가) → **판정 보류**, 위 관찰 하나를 추가한다.
