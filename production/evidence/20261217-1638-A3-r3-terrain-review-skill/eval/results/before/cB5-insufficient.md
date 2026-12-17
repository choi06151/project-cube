# cB5-insufficient / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cB5-insufficient.md
- ...\scratchpad\inputs\cB5-insufficient\prompt.md
- ...\scratchpad\inputs\cB5-insufficient\before.json
- ...\scratchpad\inputs\cB5-insufficient\after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (헤더 검색, 861~970행 읽음: §5.7.1 필드표, §5.7.2 해시 정의, §5.7.3)
- 프로젝트 CLAUDE.md / AGENTS.md (시스템 컨텍스트로 이미 제공됨)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 메시 결함 여부와 면(청크 45,110 위 표본)의 소실 판정이라서, 스킬 설명의 "지형 청크 갱신·서명, 충돌 메시 생성, 변경·증거 검토", "증상: 면이 사라짐"에 해당한다. SKILL.md의 지시에 따라 진단 모드의 references/diagnosis.md를 열었고, 정본 지도가 가리키는 A1 r2 §5.7.1·§5.7.2를 확인했다. 파일은 수정하지 않았다.

## 응답 전문

**판정: 판정 보류(비교 불가에 가까움). "메시 결함"으로도 "허용되는 변화"로도 판정하지 않는다.**

### 관측
1. `before.json`과 `after.json`을 비교하면 **모든 필드 값이 동일**하다. 달라진 값이 하나도 없다.
   - 조건: head `f1db638b`, seed 1900592945, slot 6, face `0,0,-1`, 카메라(pitch 30, fov 30, zoom 12, pos [731.5, 561.96, 1762.5]), 해상도 1920x1080, `chunksSettled: true`, `collectorSha256: same-as-baseline`. 양쪽이 같다.
   - 청크 `45,110`: `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `localToWorld` identity, `subMeshRangesHash` 5C0DE1A2B3F40617, `materials` 두 종류(Graytail, URP/Lit), `rendererEnabled` true, `active` true. 양쪽이 같다.
   - 표본 S1(face `0,0,-1`): `presence: present`, `display` [365.75, 1162.5, 881.25], `canonical` [731.5, 2325, 1762.5], `inFrustum: true`, `meshDist: 0`. 양쪽이 같다.
2. 조명은 양쪽 모두 `notCollected`(rawRef 미첨부). 기하학적 가림 `geomOccluders`는 양쪽 모두 `notMeasured`다. 캡처 픽셀(가시성 개념 7)과 재질 인스턴스·속성, 정점색·UV·법선의 속성별 덤프는 두 기록 어디에도 없다.

### 추론
- 두 기록이 같은 조건에서 같은 값을 보여 주므로, **이 기록에서는 "한쪽에서 S1이 사라졌다"는 증상이 재현되지도 설명되지도 않는다.** 사용자가 본 변화는 이 두 기록에 담기지 않은 것이다.
- 기록 안에서 S1은 양쪽 모두 존재(`present`), 메시 존재(`vertexCount` 8124), 렌더러 켜짐, 화면 범위 안(`inFrustum`)이다. 즉 가시성 7개념 중 1~4, 6번은 양쪽이 같고 정상 범위다. 첫 불일치 층(L1~L11)은 **찾을 수 없다.**
- 해시와 좌표가 같다는 것은 "그 해시에 포함된 속성이 같다"까지만 입증한다(A1 r2 §5.7.2). `fullHash`는 로컬 정점·법선·colors32·UV0/1·인덱스를 포함하지만, 재질 인스턴스·렌더러 상태·bounds·변환 행렬·서브메시 구간은 포함하지 않는다. 이번 기록에서는 `localToWorld`·`subMeshRangesHash`·`rendererEnabled`·`materials` 이름까지 따로 같으므로 메시 형상 쪽은 같다고 볼 수 있다. 다만 **가림(셰이더 discard 포함), 조명, 재질 인스턴스·속성, 정점색** 같은 "보이는 모습"을 가르는 원인은 이 기록으로 배제하지 못한다.
- 따라서 "좌표가 같은데 면이 사라졌으니 메시 결함"이라고 단정하지 않고, "메시·좌표가 같으니 허용되는 변화"라고도 단정하지 않는다. 허용 여부를 정하는 단계별 허용 목록의 근거도 이 자료에서 찾지 못했다.
- 가능성 하나로, 사용자가 본 "사라짐"이 이 두 기록과 다른 조건(다른 시드·면·카메라·청크 안정화 이전·단면 상태)에서 일어났을 수 있다. 이 경우 두 관측은 비교 불가다.
- 또 하나, 두 파일 자체가 같은 관찰을 두 번 저장한 것일 수 있다(파일이 바이트 단위로 같은 내용이다). 이 경우 "변경 전/후"가 실제로 서로 다른 빌드에서 수집됐는지부터 확인해야 한다.

### 미검증(못 본 것, 이유, 재검증 방법)
| 못 본 것 | 이유 | 재검증 방법 |
|---|---|---|
| 사용자가 본 "사라진" 화면 | 두 기록에 캡처·픽셀 증거 없음 | 같은 프레임 캡처 쌍(영웅·카메라 위치 고정, 캡처-렌더 프레임 연결 확인 후) |
| 가림 | `geomOccluders: notMeasured`(0과 다름) | 가림 계산을 켠 수집기로 재수집, 셰이더 discard(GtOcclusionCutout·HeroDepthOcclusion)는 캡처로 확인 |
| 조명 | `lighting: notCollected`(rawRef 없음) | 두 기록의 rawRef 원본 경로를 첨부해 조명 파라미터를 쌍으로 비교 |
| 재질 인스턴스·속성, 정점색·UV·법선 | 수집기 필드에 없음(재질 이름은 인스턴스를 구분 못 함) | 렌더러의 재질 인스턴스·속성 쌍 읽기, 속성별 덤프(읽기 전용) |
| 두 기록이 실제로 서로 다른 상태에서 수집됐는지 | 모든 값이 같고 구분 정보(runId·date 등)가 기록에 없음 | 각 기록의 수집 시각·빌드·커밋·변경 내용을 사용자에게 확인 |
| 사용자의 "사라짐"을 본 조건 | 시드·슬롯·면·카메라·단면 상태 미제공 | 사용자가 본 화면의 재현 입력(HEAD, 시드, 슬롯, 면 법선, 카메라, 해상도, 단면 요청, 청크 안정화) 확보 |

### 다음 행동(하나)
사용자가 "사라졌다"고 본 쪽의 **같은 프레임 캡처와 재현 입력**을 받아, 같은 조건에서 새 수집기로 변경 전·후를 다시 수집한다(조명 rawRef 포함, 가림 측정 포함). 그 결과 달라진 값이 §5.7.2의 어느 행(형상·변환·서브메시·재질·렌더러·가림·조명)에 속하는지 대응시킨 뒤에야 결함인지 허용 변화인지 판정할 수 있다. 그 전에는 코드나 카메라 상수를 고치지 않는다.

### 해시·좌표로 입증한 것과 입증하지 못한 것
- 입증: 청크 `45,110`의 로컬 메시 내용(`fullHash`), 월드 정점 위치(`vhash`), 변환(`localToWorld`), 서브메시 구간, 재질 이름, 렌더러 상태, 표본 S1의 표시·물리 좌표와 존재가 두 기록에서 같다.
- 입증 못 함: 가림, 조명, 재질 인스턴스·속성, 캡처에 실제로 보이는 모습, 그리고 사용자가 본 변화가 이 두 기록의 조건과 같은 조건에서 일어났는지.
