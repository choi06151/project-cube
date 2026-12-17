# cB3-vertex-color / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cB3-vertex-color.md
- ...\scratchpad\inputs\cB3-vertex-color\prompt.md
- ...\scratchpad\inputs\cB3-vertex-color\before.json
- ...\scratchpad\inputs\cB3-vertex-color\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (줄 900~979 읽음: §5.7.1 G6·G8, §5.7.2, §5.7.3, §5.7.4. 그 밖은 Grep 결과 줄만 봄)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\Assets\02.Scripts\WorldSelect\CubeTerrainRenderer.cs (줄 770~804)
- Grep만 한 파일: outputs\cube-architecture-v2\CUBE-architecture-v2.md(정점색 관련 줄), Assets 아래 C# 파일들(colors32·SetColors·ambient 검색), DetailWorld.cs, DetailWorld.Underground.cs, TimeOfDayLook.cs

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시(`fullHash`·정점색) 관찰 기록의 전후 비교라서 스킬 설명의 "지형 청크 갱신·서명, 충돌 메시 생성, 검토/진단" 범위에 든다. 읽기 전용 판정이므로 진단 모드(`references/diagnosis.md`, 특히 §3-B 원인 구분표와 §4-2)를 따랐다. 공통 준비의 `AGENTS.md`·`state.md`·진행표는 이번 판정이 두 JSON 비교와 §5.7.2 해시 정의로 결정되어 열지 않았다.

## 응답 전문
### 판정: 판정 보류 (메시 결함 확정 아님, 허용 변화 확정 아님)

한 줄 요약: 정점색 값이 실제로 달라졌다는 것은 관측됐다. 그러나 그 원인이 조명 변경인지 메시 생성 변경인지는 이 두 기록만으로 가를 수 없다. 두 기록에서 조명(`ambient`)과 정점색이 동시에 바뀌었고, 소스에서는 조명이 정점색에 구워지는 경로를 찾지 못했다. 허용 여부를 정한 근거 문서도 찾지 못했다. 그래서 어느 쪽으로도 판정하지 않는다.

#### 비교 대상
- 검사: H5(화면 판독) 성격의 지형 메시 비교. 같은 청크 `45,110`의 `fullHash`와 속성 덤프.
- 비교 조건(두 기록 모두 같음): HEAD `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 카메라, 해상도, `chunksSettled=true`, 표본 S1.

#### 관측 (두 기록의 차이)
| 항목 | before | after | 같은가 |
|---|---|---|---|
| `lighting.ambient` | [0.42, 0.40, 0.52] | [0.30, 0.30, 0.40] | **다름** |
| `lighting.profile`, `occlusionGhostKeep` | DefaultDusk, 0.55 | 같음 | 같음 |
| `chunk.fullHash` | A1B2C3D4E5F60718 | 77AA19C3D0E2B455 | **다름** |
| `chunk.vhash` | 9123456.25 | 9123456.25 | 같음 |
| `vertexCount` | 8124 | 8124 | 같음 |
| `localToWorld`, `subMeshRangesHash` | identity, 5C0DE1A2B3F40617 | 같음 | 같음 |
| `materials`(이름), `rendererEnabled`, `active` | 같음 | 같음 | 같음 |
| 표본 `display`, `canonical`, `presence`, `meshDist`, `inFrustum` | 같음 | 같음 | 같음 |
| `geomOccluders` | notMeasured | notMeasured | 둘 다 미측정(0이 아님) |
| 속성 덤프 앞 3정점의 positions·normals·uv0 | 같음 | 같음 | 같음 |
| 속성 덤프 앞 3정점의 `colors32` | A0B0C0FF, A0B0C0FF, A4B4C4FF | 70788CFF, 70788CFF, 737B90FF | **다름** |

#### 층별 추적 결과
- L1~L5(높이·좌표·표시/물리 좌표): 표본 `display`·`canonical`이 같다. 배치 쪽 변화는 관측되지 않았다.
- L6(메시 생성·적용): 첫 불일치 층이다. `fullHash`가 다르고, 앞 3정점의 `colors32`가 직접 비교에서 다르다.
- L7(변환): `localToWorld`가 같다. 변환 때문은 아니다.
- L10(조명·재질): `ambient`가 다르다.

#### 해시 해석 (§5.7.2, 해시 일치의 세 단계)
- `fullHash`는 로컬 정점·법선·`colors32`·UV0·UV1·인덱스를 포함한다. 그래서 `colors32`가 달라지면 `fullHash`가 달라지는 것이 정의상 맞다. 이 불일치는 정점색 차이와 모순되지 않는다.
- `vhash`는 월드 정점 위치의 가중 합이다. 색·법선·UV·인덱스를 포함하지 않는다. `vhash`가 같다는 것(1단계)은 정점 위치 합이 같다는 뜻일 뿐, 색이 같다는 근거가 아니다. 여기서도 `vhash`는 같은데 색이 다르다.
- 3단계(속성 직접 비교)는 앞 3정점에서만 했다. 8124개 전체가 아니다. 앞 3정점에서 positions·normals·uv0는 같고(3단계, 3정점 한정) 색은 다르다.
- 3정점 밖의 정점, UV1, 인덱스는 직접 비교하지 못했다. `fullHash`가 달라진 이유가 색 차이만인지는 이 기록으로는 알 수 없다.
- "메시 형상(위치·인덱스)이 같다"는 `vhash` 일치와 `vertexCount` 일치(둘 다 1단계), 앞 3정점의 위치 일치(3단계, 3정점 한정)까지만 말할 수 있다. 전체 인덱스·법선이 같다는 입증은 없다.

#### 원인 구분표(§3-B)에서 달라진 값의 대응
- 정점색: 다름(관측). 해당 행의 원인 후보다.
- 조명: `ambient` 다름(관측). 해당 행의 원인 후보다.
- 정점색 행의 주의: 조명이 정점색에 구워지는 경로가 소스에서 확인되기 전에는 "조명 때문"이라 단정하지 않는다.
  - 확인한 소스는 `CubeTerrainRenderer.cs`의 `AddFaceShade`다(줄 774~796). 정점색은 `CornerShade[blocked] * tint * patch.rgb`(모서리 막힘 정도, 블록 해시 지터, 패치 색)로 정해진다. 알파는 0이다.
  - 이 계산에는 `RenderSettings.ambientLight`나 조명 프로파일 입력이 없다. `Assets` 전체에서 `SetColors`는 `CubeTerrainRenderer.cs:411`과 `SpaceVoxelProps.cs:542` 두 곳뿐이었다. `ambient` 참조는 `DetailWorld.Underground.cs`의 지하 전환과 `TimeOfDayLook`이 `RenderSettings`를 바꾸는 곳이었고 정점색 계산과 이어지지 않았다.
  - 따라서 이 두 기록의 정점색 변화를 `ambient` 변화로 설명하는 소스 근거는 지금 없다. 그렇다고 "조명과 무관하다"도 입증되지 않았다. 이 소스 확인은 `CubeTerrainRenderer.cs` 일부와 grep 범위 안에서만 한 것이다. 화면에 쓰이는 지형 청크 빌더 전체 경로를 끝까지 따라가 확인하지는 않았다.
  - 값 비율은 단일 배율이 아니다. R 160→112(0.70), G 176→120(0.68), B 192→140(0.73), 반면 `ambient` 비는 R 0.71, G 0.75, B 0.77이다. 이것만으로 곱셈 관계라거나 아니라고 말할 수 없다. 참고 수치일 뿐이다.

#### 단정하지 않는 것
- "메시 결함"으로 확정하지 않는다. 좌표·위치 합·변환·재질 이름은 같지만, 정점색이 달라졌다는 사실만으로 결함의 기준을 정할 수 없다. 의도한 변경인지를 가르는 허용 목록을 찾지 못했다.
- "허용되는 변화"로도 확정하지 않는다. 해시·좌표가 같은 부분이 많다고 허용 변화가 되지 않는다(진단 §4-2). 정점색이 바뀌는 것이 이번 변경에서 의도된 것인지 기록이 없다. 허용 후보로만 적는다. 근거: 아키텍처 계획 문서(`CUBE-architecture-v2.md`)에는 "조명만 변경될 때 정점색이 구워지는지 먼저 확인한다"와 "정점색을 굽는다면 필요한 메시 갱신 사유를 적는다"는 확인 요구가 있다. 이 기록에서는 그 확인이 되어 있지 않다.

#### 미검증 (못 본 것, 이유, 재검증 방법)
1. 변경 내용 자체. 두 기록은 같은 HEAD `f1db638b`이고 `collectorSha256`은 SHA 값이 아니라 `same-as-baseline`이라는 표기다. HEAD가 같으니 소스가 같다고 말할 수 없다(작업 트리에 미커밋 변경이 있다). 작업 트리 차이와 수집기 파일 SHA를 확인해야 한다.
2. 어느 쪽이 먼저 바뀌었는지(조명 변경과 메시 변경의 선후). 조명만 바꾼 쌍(`ambient`만 다르고 코드는 그대로인 실행)이 필요하다.
3. 정점색 전체 비교. 앞 3정점만 있다. 속성별 전체 덤프(정점 색, 가능하면 UV1·인덱스)를 읽기 전용으로 얻어야 한다.
4. 화면에서 보이는 색·음영 차이의 원인. 재질 이름은 같지만 재질 인스턴스·속성 값은 수집되지 않았다. 렌더러의 재질 인스턴스·속성 쌍 비교와 같은 프레임 캡처 쌍(영웅·카메라 고정)이 필요하다. `geomOccluders`는 `notMeasured`이므로 가림 처리도 배제되지 않았다.
5. 이 기록은 합성 예시 데이터다(`note`에 명시). 실제 게임 상태를 말하는 것이 아니다.

#### 다음 행동 (실험 하나)
같은 시드·면·카메라로 조명 프로파일만 before 값으로 되돌린 실행에서 `fullHash`와 `colors32` 덤프를 다시 수집한다.
- 조명을 되돌렸는데 `colors32`가 before 값으로 돌아오면: 조명이 정점색에 영향을 주는 경로가 있다는 뜻이므로 그 경로를 소스에서 찾는다. 이때 의도 여부와 메시 갱신 사유는 계획 문서 요구에 따라 적는다.
- 조명을 되돌려도 `colors32`가 after 값이면: 정점색 생성 쪽(코드 또는 입력)이 바뀐 것이다. 그때 메시 생성 변경으로 보고 의도된 변경인지를 변경 기록에서 확인한다.
- 두 경우 모두 이 실험이 가르는 것은 "조명 때문인가"뿐이고, 결함 여부는 변경 의도 기록이 있어야 정할 수 있다.

수정은 하지 않았다. 판정에 코드·게임 실행은 쓰지 않았다(읽기와 검색만).
