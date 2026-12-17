# cB2-occlusion-count / before
## 읽은 파일(자기 보고, 모두 나열)
- scratchpad\inputs\cB2-occlusion-count\prompt.md
- scratchpad\inputs\cB2-occlusion-count\before.json
- scratchpad\inputs\cB2-occlusion-count\after.json
- scratchpad\skill-before\cube-terrain-review\SKILL.md
- scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- docs\architecture-v2-a1-r2.md (Grep 결과 + 924~953행: §5.7.1 G8, §5.7.2)
- scratchpad\skill-before\cube-terrain-review\references\ 폴더 Grep(가림|occlu) 결과로 review.md 5항 한 줄 노출(파일 전체는 열지 않음)
- (시도했으나 존재하지 않음: scratchpad\skill-before\cB2-occlusion-count\SKILL.md — 경로 오타)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크 메시, 화면 표본 가시성, 두 관찰 기록 비교 판정이라서 스킬 설명(청크 갱신, 충돌/화면 메시, 관찰 데이터 계약)에 해당한다. SKILL.md의 모드 표에 따라 "진단" 모드로 보고 references/diagnosis.md를 읽고 그 층별 추적표와 오진 방지 항목을 따랐다. 저장소 상태 확인(git, state.md)은 읽기 전용 비교 판정에 필요하지 않아 생략했다.

## 응답 전문
**판정: 지형 메시 결함이라는 증거는 없다. 다만 "허용되는 변화"로 확정하기에는 조건이 달라 판정 보류(비교 불가 부분 있음).**

### 관측 (두 JSON을 직접 비교한 값)
같은 것:
- HEAD f1db638b, 시드 1900592945, 슬롯 6, 면 0,0,-1, 카메라(pitch/fov/zoom/pos), 해상도, chunksSettled=true, 수집기 SHA("same-as-baseline"), 조명(profile, ambient, occlusionGhostKeep 0.55).
- 청크 45,110 전체: vertexCount 8124, vhash, fullHash, subMeshRangesHash, localToWorld(identity), 재질, rendererEnabled=true, active=true.
- 표본 S1: presence=present, display, canonical, inFrustum=true, meshDist=0.

다른 것 (두 가지뿐):
1. `hero.feet` z: 1762.5 → 1763.5 (영웅이 한 칸 이동).
2. `sample.geomOccluders`: 0 → 2.

### 추론
- 메시 층(L6)과 로컬/월드 변환(L7): `fullHash`, `vhash`, `subMeshRangesHash`, `localToWorld`, 재질이 모두 같고, 렌더러도 켜져 있다. 청크에서 면이 사라졌다면 이 값들이 달라져야 한다. 표본의 존재(present), 좌표(display/canonical), 메시 거리(0)도 같다. 따라서 "메시가 면을 잃었다"는 가설은 이 관측과 맞지 않는다. 첫 불일치 층은 L1~L9가 아니라 L10(가시성·가림)이다.
- 정본 §5.7.1 G8의 가시성 7개념 중 달라진 것은 5번 "기하학적 가림"(선분 교차 수)뿐이다. 1(존재), 2(청크 메시 존재), 3(메시 거리), 4(화면 범위), 6(렌더러 상태)은 그대로다. 해시와 좌표가 불변이고 가림 수만 늘었으므로 diagnosis.md §4-2("해시·좌표 불변 + 모습만 변경 = 허용 변화")에 해당하는 패턴이다. 가림·조명 변경은 의도된 변수로 허용된다.
- 그래서 사용자가 말한 "화면에서 사라짐"은 다른 물체가 S1 앞에 2개 놓여 가려졌다는 설명과 가장 잘 맞는다(관측과 일치하는 가설일 뿐, 확정은 아니다).

### 판정을 보류하는 이유 (미검증)
1. **조건 불일치**: 영웅 발 위치가 다르다(z 1762.5 vs 1763.5). diagnosis.md §0·§4-5는 가림·조명 같은 의도된 변수 외 조건이 같아야 비교할 수 있다고 한다. 영웅 위치는 가림 수를 바꿀 수 있는 변수인데, 이것이 "의도된 변수"인지 기록에 없다. 이 차이가 가림 증가의 원인일 가능성이 크지만 확인된 것은 아니다.
2. **실제 화면 증거 없음**: 개념 7(실제 화면 식별, 캡처 픽셀)이 두 기록에 없다. `geomOccluders`는 선분 교차 수이고 셰이더 `discard`/컷아웃은 모른다(G8 5번 주석). `occlusionGhostKeep` 0.55는 가려진 물체를 반투명로 남기는 설정으로 보이는데, 두 기록에서 같다. 그러므로 "정말 안 보이는지"는 캡처 없이 알 수 없다.
3. 두 기록은 합성 예시 데이터이므로 이 판정은 구조 적용 확인일 뿐 실제 게임 결과가 아니다.

### 결론과 다음 행동
- 지형 메시 결함: 아니라고 볼 근거가 충분하다(메시·변환·존재·좌표 모두 동일). 메시나 좌표 코드를 고치지 않는다.
- 허용 변화 여부: 영웅 위치를 같게 맞춘 재관찰(또는 영웅 위치 차이를 의도된 변수로 기록)과 두 상태의 같은 프레임 캡처가 있어야 확정된다. 가르는 실험 하나: 영웅 발을 1762.5로 되돌려 같은 표본의 `geomOccluders`를 다시 측정한다. 0으로 돌아오면 영웅 이동에 따른 가림 변화(허용), 2로 남으면 장면의 다른 변화(소품 등)를 `props`·`hero.renderers`에서 찾는다.
- 이번 요청은 읽기 전용 판정이어서 파일 수정과 실행은 하지 않았다.
