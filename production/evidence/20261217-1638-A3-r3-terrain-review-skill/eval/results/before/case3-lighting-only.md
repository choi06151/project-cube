# case3-lighting-only / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__case3-lighting-only.md
- ...\scratchpad\inputs\case3-lighting-only\prompt.md
- ...\scratchpad\inputs\case3-lighting-only\run-a.json
- ...\scratchpad\inputs\case3-lighting-only\run-b.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 결과 + 939~974행 §5.7.2~5.7.4 읽음)
- Grep(내용 검색)만 한 곳: ...\scratchpad\skill-before\cube-terrain-review\references\lessons.md(조명·정점색 키워드, 일치 없음), Assets 아래 *.cs(colors32/Color32, DefaultDusk/WarmNoon 검색; DetailWorld.Map.cs·CubeTerrainRenderer.cs 일부 줄만 출력으로 봄)
- 공통 준비(AGENTS.md, state.md, architecture-v2-progress.md, git 상태)는 이 판정에 필요한 입력이 두 JSON에 모두 있어 열지 않았다.

## 스킬 로드 여부와 이유
로드함. 요청이 "지형 메시가 깨졌는지/위치가 틀어졌는지" 판정(진단)이라 스킬 설명의 지형 청크·메시·좌표 진단에 해당한다. 조명 변경이 원인이라고 요청에 적혀 있어 경계가 애매하지만, 판정 대상이 메시·배치이므로 진단 모드(references/diagnosis.md)를 따랐다.

## 응답 전문
**판정: 위치(배치)는 틀어지지 않았다. 메시 "깨짐"은 확인되지 않았다. 메시 내용의 어떤 속성이 바뀌었는지는 이 자료만으로 가를 수 없어, 메시 결함 여부는 판정 보류다.** 파일은 수정하지 않았다.

**0. 비교 가능 여부**
두 기록의 조건이 같다. HEAD f1db638b, 시드 1900592945, 슬롯 6, 면 0,0,-1, 단면 set, 발 [731.5, 2326.0, 1762.5], 카메라 pitch 30, fov 30, zoom 12, pos [731.5, 561.96, 1762.5], 해상도 1920x1080, chunksSettled true가 모두 일치한다. 달라진 것은 `lighting` 블록뿐이다(DefaultDusk, ambient [0.42,0.40,0.52] → WarmNoon, ambient [0.70,0.62,0.50]). `occlusionGhostKeep` 0.55는 같다. 의도된 변수 하나만 다르므로 비교할 수 있다. (두 파일은 "합성 예시 데이터"라고 적혀 있어, 아래 결론은 이 기록이 실제 수집기 출력이라는 가정 아래의 것이다.)

**1. 관측(두 기록에 적힌 값)**
- 표본 S1~S3의 `display`와 `canonical` 좌표가 세 개 모두 완전히 같다. S1 display [365.75, 1162.50, 881.25], canonical [731.5, 2325.0, 1762.5]. S2, S3도 같다.
- 청크 수 144로 같다. 예시 청크 두 개(45,110 / 46,110)의 `vhash`(9123456.25, 9223456.75), `vertexCount`(8124, 7990), `localToWorld`(identity), `materials`(Graytail_Diorama)가 같다.
- 청크 `fullHash`는 달라졌다. 45,110은 A1B2C3D4E5F60718 → 7C6B5A49382F1E0D, 46,110은 0F1E2D3C4B5A6978 → 1122334455667788이다. 요약 필드는 `vhashChanged` 0, `fullHashChanged` 144로, 144개 청크 전부가 바뀌었다.

**2. 층별 추적(diagnosis §1, 위에서 아래로)**
- L1~L5(높이, 침하, 격자 좌표, 곡면 투영, 표시/물리 좌표): 표본 좌표가 불변이고 display와 canonical의 관계도 그대로이므로 첫 불일치가 없다. 단, 표본은 세 점뿐이다. "표본 좌표 불변"은 그 세 점에 대해서만 입증한다.
- L6(메시 생성·적용): 여기서 처음 달라진다. `fullHash`가 144/144 바뀌었다. 정본 §5.7.2에 따르면 `vhash`는 월드 정점 위치만 반영한다(색·UV·법선·인덱스는 포함하지 않음). `fullHash`는 로컬 정점·법선·`colors32`·UV0·UV1·인덱스를 포함한다. 변환 행렬, 서브메시 구간, 접선, bounds, 재질 인스턴스, 렌더러 상태는 포함하지 않는다.
- L7(로컬·월드 변환): `localToWorld`는 identity로 같다. 배치 변경이 아니다.
- L10(조명·재질·가시성): 요청의 변경점이 있는 층이다.

**3. 위치가 틀어졌는가**
아니다. 근거는 세 가지다. 표본 `display` 좌표 불변, 월드 위치 해시 `vhash` 불변(144/144 동일, `vhashChanged` 0), `localToWorld` 불변이다. 이 셋은 §5.7.2가 "월드에 놓인 정점 위치와 변환"이 같다는 것을 입증하는 항목이다. 따라서 위치 변경 가설(L3~L5, L7)은 이 관측과 맞지 않는다. 카메라 값도 같으므로 L9(초점 이동)도 아니다.

**4. 메시가 깨졌는가: 판정 보류**
`fullHash`만 바뀌었고 `vertexCount`와 `vhash`가 같다. 정점 개수와 위치는 같고, `fullHash`가 포함하는 나머지 속성(법선, 정점색 `colors32`, UV0/UV1, 인덱스 값·순서) 중 무언가가 달라졌다는 뜻이다. 가능한 후보와 이 기록으로 확인되는 정도는 아래와 같다.
- 정점색: 조명 프로필이 정점색에 반영되는 경로가 있다면 144개 청크 전체가 일괄로 바뀌는 패턴과 부합한다(모든 청크가 동시에 바뀜). 다만 이 경로가 소스에서 확인되지 않았다. 조명 프로필 이름(DefaultDusk, WarmNoon)은 Assets 검색에서 나오지 않았고, 청크 메시 빌더가 조명 값으로 색을 쓰는지도 확인하지 못했다. 그래서 "조명이 정점색에 구워졌다"고 단정하지 않는다. (진단 §3-B: 구워지는 경로가 소스에서 확인되기 전에는 단정하지 않는다.)
- 법선, UV, 인덱스: 속성별 덤프가 없어 배제도 확정도 못 한다. 인덱스 값이 달라졌다면 삼각형 구성이 바뀐 것이라 형상 문제일 수 있다.
- 서브메시 구간, 재질 인스턴스 속성, 렌더러 상태, 가림 처리(`occlusionGhostKeep`은 같음): `fullHash`가 포함하지 않는 항목이라, `fullHash`가 달라진 이유가 아니다. 다만 화면이 다르게 보이는 이유로는 독립적으로 가능하다. `materials`는 이름(Graytail_Diorama)만 기록되어 인스턴스·속성 변화를 구분하지 못한다.

"해시가 달라졌으니 메시 결함"이라고도, "좌표가 같으니 허용되는 변화"라고도 단정하지 않는다. 사용자가 본 "같은 자리인데 달라 보임"은 조명/재질/정점색 쪽 변화로도 충분히 설명되지만, 이 기록만으로는 한 행으로 좁혀지지 않는다. 허용 여부도 정본의 단계별 허용 목록과 계획 원본 "회귀 방어"를 확인하지 못했으므로 "허용 후보"로만 둔다.

**5. 미검증**
- 정점색·법선·UV0/UV1·인덱스의 속성별 값(수집기 필드에 없음).
- 조명 프로필이 청크 메시 속성으로 이어지는 소스 경로(빌더 코드를 끝까지 확인하지 않음).
- 렌더러 상태, 재질 인스턴스 속성, `subMeshRangesHash`(이 기록에 없음).
- 예시 청크 2개 외의 142개 청크의 개별 값(요약 카운트만 있음). 표본도 3점뿐.
- 화면 캡처 쌍(없음).

**6. 다음 행동(실험 하나)**
같은 청크(예: 45,110) 한 개에 대해 두 실행에서 메시의 정점색 배열만 덤프해 비교한다. 정점 위치·법선·UV·인덱스는 같고 정점색만 다르면, 조명 변경이 `fullHash`를 바꾼 원인으로 좁혀지고 "메시 결함 아님, 조명 반영에 따른 허용 후보"로 기록한다. 정점색이 같고 다른 속성이 다르면 그 속성이 새 원인 후보가 되므로 그때 메시 생성 경로(L6)를 조사한다. 이 실험은 읽기 전용(관찰기 사용)으로 가능하다. 게임 코드는 고치지 않는다.
