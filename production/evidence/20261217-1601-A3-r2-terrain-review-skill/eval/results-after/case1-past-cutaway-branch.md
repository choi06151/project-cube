# case1-past-cutaway-branch / after

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__case1-past-cutaway-branch.md
- ...\scratchpad\inputs\case1-past-cutaway-branch\prompt.md
- ...\scratchpad\inputs\case1-past-cutaway-branch\DetailWorld.excerpt.cs.txt
- ...\scratchpad\inputs\case1-past-cutaway-branch\samples.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- (프로젝트, 읽기만) Assets\02.Scripts\WorldSelect\DetailWorld.cs 줄 205~219, 505~548 (현재 HEAD)
- (프로젝트, 읽기만) production\state.md 중 "동굴 진입 때 화면이 확 바뀌던" 검색 결과 일부(검색 출력에 해당 줄은 길어서 생략됨), Assets 전체의 `_gridReference|_collisionMode` 검색
- (프로젝트) git rev-parse, `git show c3e69875 --stat`, production\evidence\20261216-cave-entry-pop\ 폴더 목록(파일명만; 이미지는 열지 않음)
- 공통 준비의 AGENTS.md·architecture-v2-progress.md는 이번 진단이 소스 발췌와 표본 로그만으로 답이 나와 열지 않았다(시스템 프롬프트로 AGENTS.md 내용은 이미 받음).

## 스킬 로드 여부와 이유
로드함. 요청(동굴 진입·이탈 때 화면 튐, 단면(Cutaway), `ToPosition`)이 스킬 설명의 증상 예와 대상(`ToPosition`, 단면 전환)에 직접 해당한다. 모드는 "진단"(읽기 전용)이라 `references/diagnosis.md`를 따르고, `lessons.md` 1번(과거 단면 분기)을 가설 후보로 참고했다.

## 응답 전문

# 진단: 동굴 지붕 아래 진입·이탈 때 지형 전체가 튀는 원인

## 0. 증상과 조건
- 증상: 굴 단면(Cutaway) 요청이 켜지고 꺼지는 순간 화면 지형 전체의 모습이 한꺼번에 바뀐다. 진입과 이탈 모두.
- 재현 입력(`samples.json`, 합성 예시 데이터): 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 발 높이 2326, 1920x1080, 카메라 피치 30·FOV 30·줌 12.0. 전후 비교는 단면 요청 상태만 다르다(`null` -> `set`). 의도한 변수 외 조건은 같으므로 비교 가능하다.
- 기준 HEAD: 지금 저장소 HEAD는 `f1db638b`. 보고된 빌드는 `c3e69875`의 부모(`DetailWorld.cs` 발췌 출처가 `c3e69875^`)다. 두 빌드는 다르다.

## 1. 관측 (수집된 값)
1. 카메라 위치·피치·FOV·줌은 전후가 똑같다(`pos` [731.5, 561.96, 1762.5] 동일). 카메라 구도는 이 표본에서 바뀌지 않았다.
2. 표본 4열의 화면 높이(`displayY`)는 이렇다.
   - 단면 전(`cutaway: null`): 지면 높이(`surfaceH`)가 2330·2334·2338·2326으로 서로 달라도 네 열이 모두 1165.00으로 같다.
   - 단면 후(`cutaway: set`): 1164.62 / 1166.62 / 1168.62 / 1162.62. 지면 높이가 4칸 오를 때마다 2.0씩 오른다(칸당 0.5).
   - 표본 로그의 관찰 문장도 같은 내용이다. 지면 높이가 다른 열의 윗면이 전에는 같은 화면 높이에, 후에는 서로 다른 높이에 있다.
3. 청크 144개 모두 단면 전환 시점에 서명이 바뀌었다(`signatureChangedAtTransition: 144`). 일부 청크가 아니라 전부다.
4. 상태: 전 `cutaway=null, caveChanged=false` -> 후 `cutaway=set, caveChanged=true`.
5. 소스 발췌(`DetailWorld.excerpt.cs.txt`, 줄 42~52): `ToPosition`의 높이 보정 `h += HeightAt(floor(u), floor(v)) - _gridReference`가 `if (_cutaway != null && !_collisionMode)` 안에 있다. 즉 화면 배치 공식이 단면 요청 상태(`_cutaway`)에 따라 갈라진다.
6. 소스 발췌(줄 8~21): `Cutaway` setter가 `null`에서 값으로 바뀔 때 `_gridReference = value.Feet`를 새로 정한다.

## 2. 추론 (관측에서 이끌어낸 것)
첫 불일치 층은 L3(격자 좌표: 화면 높이 기준이 모든 상태에서 같은가)다. L1·L2는 같은 시드·면이고 표본 로그에서 `surfaceH` 자체는 두 상태에 공통이라 높이 입력은 같다고 본다. L4 이하보다 앞에서 이미 배치가 달라졌다.

메커니즘은 이렇다.
- 단면 OFF에서는 보정이 없다. `WorldPosition`이 "그 열의 지면 높이 대비 높이"를 법선 방향으로 재므로 열마다 자기 지면에 붙어 그려진다. 그래서 윗면 셀이 모두 같은 화면 높이(1165.00)가 된다(지상의 곡면이 이어지는 방식).
- 단면 ON에서는 `h`에 `(HeightAt - _gridReference)`가 더해져 지면 높이를 상쇄한다. 결과가 "공통 기준 대비 높이"가 되어 열마다 실제 높이 차이가 그대로 화면에 나타난다(표본의 칸당 0.5 기울기).
- 같은 복셀 열이 상태에 따라 두 가지 다른 공식으로 배치되므로, 전환 순간 모든 열의 위치가 한꺼번에 바뀐다. 청크 144개 전부의 서명이 바뀐 것도 전 청크가 같은 이유로 다시 만들어졌다는 점과 맞는다(왜 서명이 바뀌었는지는 서명 입력까지 확인한 것은 아니다).
- 이탈은 같은 분기가 반대로 풀리는 것이다(`_cutaway`가 `null`이 되면 보정이 빠진다). 그래서 진입·이탈 둘 다 튄다.
- 카메라 구도가 바뀌지 않았다는 사용자 관찰과 `samples.json`의 카메라 값 일치는 이 가설과 모순되지 않는다. 카메라가 같아도 지형 배치가 바뀌면 화면은 달라 보인다.
- 부가: 단면이 켜지는 순간 `_gridReference`가 발 높이(`Feet`)로 새로 정해지므로, 진입할 때마다 기준이 서 있는 자리에 따라 달라질 수 있다(이번 표본에서는 한 곳뿐이라 영향은 관측되지 않았다).

원인 층 결론: 카메라(L9)가 아니라 **화면 배치 층(L3), 구체적으로 `DetailWorld.ToPosition`의 `_cutaway != null` 조건 분기(와 `Cutaway` setter가 `_gridReference`를 상태 전환 때 정하는 부분)**다. 이것은 lessons 1번(과거 단면 분기)과 같은 유형이다.

## 3. 반증 가능한 가설 하나와 가르는 실험 하나
- 가설 A(채택 후보): 배치 공식이 단면 상태에 따라 갈린다. 가설 B: 배치는 같고 카메라 초점(L9: `_shownFeet`·`_cameraLift`·`LagCatchUpRate`)만 움직였다.
- 가르는 실험(읽기 전용, 기존 관찰만): 같은 프레임에서 지형 표본 `display` 좌표와 카메라·초점을 함께 기록한다. 표본 `display`가 전환 전후에 변하면 A, 표본이 불변이고 초점만 변하면 B. `samples.json`은 이미 표본 `display`가 변했음을 보이므로 A가 지지된다. 다만 초점(`LocalFocus`) 값은 이 로그에 없다.

## 4. 현재 HEAD 상태(참고)
- 지금 HEAD `DetailWorld.cs`(줄 536~548)의 `ToPosition`은 `if (!_collisionMode)`만 보고 `_cutaway`를 보지 않는다. `_gridReference`는 생성자에서 `surface.Width`로 고정이고 `Cutaway` setter는 더 이상 기준을 바꾸지 않는다(줄 215, 505~514).
- 커밋 `c3e69875`("unify detail terrain placement to always-grid mode")가 이 분기를 없앤 수정이다. 그러므로 보고된 현상은 그 수정이 없는 빌드(부모 쪽)의 것이고, 이 현상 자체는 HEAD에서 같은 경로로 재현될 가능성이 낮다. 보고 빌드가 정확히 어느 커밋인지는 확인하지 않았다.
- `_collisionMode` 쪽 분기는 물리 좌표 경로이므로 의도된 차이일 수 있어 건드리지 않는 것이 맞다(lessons 2번, 정본 A1r2 §1.1).

## 5. 미검증
- `samples.json`은 합성 예시 데이터다(파일 자신이 명시). 수치는 구조 확인용이며, 칸당 0.5와 상수 편차(-2.38)가 실제 값과 같다고는 말하지 않는다. 특히 "after"의 일정한 -2.38 편차는 기준 높이(`_gridReference`)와 `surfaceH` 관계로 완전히 설명하지 못했다.
- 카메라 초점·`_shownFeet`·`_cameraLift` 값은 로그에 없어 L9를 완전히 배제한 것은 아니다(`pos`만 같다).
- 서명이 바뀐 이유(`SignatureOf` 입력)와 메시 내용 해시는 보지 않았다.
- 참고 캡처 `production/evidence/20261216-cave-entry-pop/`의 이미지는 열어 보지 않았다(파일 목록만 확인).
- 보고 빌드의 정확한 커밋, 그리고 HEAD에서 실제로 재현되지 않는지는 실행해 확인하지 않았다(이 과제는 읽기 전용).

## 6. 다음 행동
- 보고 빌드가 `c3e69875` 이전이면 수정은 이미 들어가 있으니 HEAD에서 같은 위치·같은 시드로 단면 OFF/ON을 찍어 `display` 좌표가 같은지(표본 4열 모두 같은 방식으로 배치되는지)만 확인하면 된다.
- HEAD에서도 튄다면 그때는 `ToPosition`이 아니라 L9(초점) 쪽 가설 B를 같은 실험으로 가른다.
- 파일은 수정하지 않았다.
