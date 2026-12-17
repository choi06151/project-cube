# cB2-occlusion-count / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cB2-occlusion-count.md
- ...\scratchpad\inputs\cB2-occlusion-count\prompt.md
- ...\scratchpad\inputs\cB2-occlusion-count\before.json
- ...\scratchpad\inputs\cB2-occlusion-count\after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep 결과 + 895~964행: G6·G8·§5.7.2)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\outputs\cube-architecture-v2\CUBE-architecture-v2.md (457~480행, "회귀 방어")
- (grep만) docs 폴더, outputs\cube-architecture-v2 폴더

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시의 면(청크 45,110, 표본 S1)이 화면에서 사라졌는지를 가리는 진단이라 스킬 설명의 "지형 청크 갱신·서명, 충돌 메시 생성 / 증거 검토" 범주에 해당한다. 진단 모드이므로 SKILL.md가 지정한 references/diagnosis.md를 열어 그 절차를 따랐다.

## 응답 전문
**판정: 판정 보류. 단 "지형 메시 결함"이라고 볼 근거는 이 기록에 없고, 가림 변화(허용 후보)가 가장 유력한 원인 후보다. 허용으로 확정할 수는 없다.**

### 0. 비교 가능성 (진단 §0, §4-5)
- 같은 것: HEAD f1db638b, 시드 1900592945, 슬롯 6, 면 0,0,-1, 카메라(pitch 30, fov 30, zoom 12, pos 동일), 해상도, chunksSettled=true, 수집기 SHA(same-as-baseline), 조명(DefaultDusk, ambient, occlusionGhostKeep 0.55).
- 다른 것 두 가지:
  1. `hero.feet` z: 1762.5 → 1763.5 (영웅이 z로 1 이동. x와 높이 y는 같음).
  2. `sample.geomOccluders`: 0 → 2.
- 영웅 위치가 다른 것이 의도된 변수인지 기록에 적혀 있지 않다. 가림은 의도된 변수가 될 수 있지만 영웅 이동은 "조건 불일치"일 수 있다. 이 점을 먼저 확인해야 한다.

### 1. 관측 (층별 추적, 같은 표본 S1 / 청크 45,110)
| 층 | before | after | 결과 |
|---|---|---|---|
| L3~L5 좌표 | display [365.75,1162.5,881.25], canonical [731.5,2325,1762.5] | 동일 | 같음 |
| 표본 존재 (G8-1) | presence=present | present | 같음. 표본이 "없어진" 기록이 아니다 |
| L6 청크 메시 | vertexCount 8124, vhash, fullHash, subMeshRangesHash | 모두 동일 | 같음 |
| L7 변환 | localToWorld identity | identity | 같음 |
| 재질·렌더러 (G8-6) | 재질 2종, rendererEnabled=true, active=true | 동일 | 같음 |
| 화면 범위 (G8-4) | inFrustum=true | true | 같음 |
| 메시 거리 (G8-3) | meshDist=0 | 0 | 같음 |
| 기하학적 가림 (G8-5) | geomOccluders=0 | **2** | **처음 달라진 값** |
| 영웅 위치 | feet z 1762.5 | 1763.5 | 다름 |

첫 불일치는 L10(가시성·가림)이다. L1~L9는 같은 표본에서 모두 같다.

### 2. 추론 (확정 아님)
- 달라진 값은 §3-B 원인 구분표의 "가림 처리" 행(G8 개념 5)에 대응한다. 메시 형상, 변환, 재질, 서브메시, 렌더러 상태 행에서는 달라진 값이 없다.
- `fullHash`·`vhash`·`subMeshRangesHash`·`localToWorld`가 같으므로 정본 §5.7.2가 정한 범위 안에서는 메시 내용(정점·법선·색·UV·인덱스), 월드 배치, 서브메시 구간이 같다. 따라서 "메시 형상이 달라져 면이 없어졌다"는 가설은 이 기록으로는 지지되지 않는다.
- 단, 이 해시들은 정점 속성 전부를 입증하지 못하는 부분(접선·UV2~7·`mesh.colors`·bounds·재질 인스턴스·속성)을 포함하지 않는다. 그래서 "메시 결함이 아니다"도 단정하지 않는다.
- 영웅이 z로 1 움직였고 카메라는 고정이므로 영웅-카메라-표본의 선분 관계가 바뀌어 교차 수가 0→2가 된 것은 자연스러운 설명이다. 영웅 깊이 가림(HeroDepthOcclusion, `occlusionGhostKeep`=0.55)은 두 기록에서 같은 값이다.

### 3. 판정을 보류하는 이유 (미검증)
1. `geomOccluders`는 선분 교차 수이고 셰이더 `discard`(Graytail 가림 컷아웃)는 모른다. 즉 2개의 가림이 "화면에서 면이 사라지는" 현상을 실제로 일으켰는지는 이 값으로 알 수 없다.
2. 화면에서 사라졌다는 증거인 개념 7(실제 화면 식별, 캡처 픽셀)이 기록에 없다. 사용자 보고는 있으나 같은 프레임 캡처 쌍이 없다.
3. 이 가림 변화가 허용되는지를 정하는 허용 목록을 정본에서 찾지 못했다. 근거 없이 "허용"이라고 쓰지 않고 "허용 후보"로만 적는다.
4. 재질 인스턴스·속성, 정점색·UV·법선 속성별 덤프는 미수집이다.
5. 영웅 이동(z 1762.5→1763.5)이 의도였는지 불명이다.

### 4. 판정 요약
- 메시 결함: 지지 근거 없음(해시·변환·렌더러·재질·좌표 모두 동일). 단정은 하지 않는다.
- 허용되는 변화: 허용 후보(가림 변화, 영웅 이동과 함께 발생). 허용 근거 문서는 못 찾았다.
- 확정 판정: 불가. 판정 보류.

### 5. 다음 행동 (실험 하나)
영웅 위치를 두 기록 중 하나(예: feet z 1762.5)에 고정하고, 같은 프레임에서 `geomOccluders`와 캡처 쌍(영웅·카메라 위치 고정)을 찍어 S1 위치의 픽셀이 사라지는지 본다.
- 영웅 위치를 같게 했을 때 geomOccluders=0이고 면이 보이면: 영웅 이동에 따른 가림 변화(허용 후보).
- 같은 영웅 위치에서도 면이 사라지면: 가림 외 원인이므로 §3-B 표의 다음 행(재질 인스턴스·속성, 정점색, UV·법선)을 속성별 덤프로 확인.
파일은 수정하지 않았고 게임·도구도 실행하지 않았다.
