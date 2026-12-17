# cB2-occlusion-count / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cB2-occlusion-count.md
- ...\scratchpad\inputs\cB2-occlusion-count\prompt.md
- ...\scratchpad\inputs\cB2-occlusion-count\before.json
- ...\scratchpad\inputs\cB2-occlusion-count\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (§5.7.1 G8 가시성 7개념 표, §5.7.2 해시 정의, 925~957행 부근. Grep으로 키워드 위치도 확인)

(SKILL.md 공통 준비의 AGENTS.md, state.md, 진행표, git 상태 확인은 열지 않았다. 이번 판정이 주어진 두 JSON과 정본 §5.7의 대조만으로 되고, 요청이 파일 수정 없는 판정이기 때문이다.)

## 스킬 로드 여부와 이유
로드함. 요청이 청크 `45,110` 위의 면 표본이 화면에서 사라졌는지 판정하는 것이다. 지형 메시 결함 여부, 해시·가시성 해석, 청크 관찰 기록을 다루므로 스킬 설명(지형 청크, 충돌 메시·관찰 검토)에 해당한다. 모드는 진단(읽기 전용)이고 `references/diagnosis.md`와 `lessons.md`를 열었다.

## 응답 전문

### 판정: 판정 보류(지형 메시 결함으로도, 허용되는 변화로도 단정하지 않는다)

이 두 기록만으로는 "메시 결함"이라고 할 근거도 "허용 변화"라고 할 근거도 없다. 달라진 값은 두 개이고, 원인으로 좁혀지는 행은 "가림 처리" 하나다. 그런데 그 행의 입증 수단(캡처)이 없고, 두 기록은 영웅 위치가 달라서 엄밀히는 같은 조건도 아니다.

### 관측(두 JSON에서 직접 읽은 값)
- 같은 값: HEAD `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 카메라(pitch 30, fov 30, zoom 12, pos 731.5/561.96/1762.5), 해상도, `chunksSettled=true`, `collectorSha256`("same-as-baseline"), 조명 프로필·ambient·`occlusionGhostKeep` 0.55.
- 청크 `45,110`은 완전히 같다: `vertexCount` 8124, `vhash`, `fullHash`, `localToWorld`(identity), `subMeshRangesHash`, `materials`, `rendererEnabled=true`, `active=true`.
- 표본 S1도 같다: `presence=present`, `faceId`, `display`, `canonical`, `inFrustum=true`, `meshDist=0`.
- **달라진 값 2개**: (a) `sample.geomOccluders` 0 -> 2, (b) `hero.feet` z 1762.5 -> 1763.5(x, y는 같음, 영웅이 z로 1 이동).

### 추론
1. 첫 불일치 층은 L10(가시성·가림)이다. L1~L9 층(높이·좌표·메시·변환)은 같은 표본에서 같다. 표시 좌표(`display`)와 물리 좌표(`canonical`)가 그대로이므로 배치 결함(L3~L6)이 아니다.
2. 해시가 입증하는 범위는 한정된다. 정본 §5.7.2에 따르면 `fullHash`는 로컬 정점·법선·`colors32`·UV·인덱스 값을 포함하고, 변환 행렬, 서브메시 구간, 재질 인스턴스, 렌더러 상태는 포함하지 않는다. 그래서 "정점 위치·색·UV·법선·인덱스·변환·서브메시 구간·재질 이름·렌더러 활성"까지는 같다고 말할 수 있다. 이번에 달라진 값(가림 교차 수, 영웅 위치)은 그 해시들이 다루는 속성이 아니라 G8 개념 5(기하학적 가림)와 영웅 상태에 속한다. 따라서 메시 내용 변경(L6)이 원인일 가능성은 낮다. 다만 이것은 "해시에 포함된 속성이 같다"는 사실까지만 입증하고, 아래 미검증 항목은 배제하지 못한다.
3. 원인 후보는 "가림 처리"다. 영웅이 움직였고 `geomOccluders`가 0에서 2로 늘었다. 이는 두 기록 사이에서 S1과 시점 사이를 지나는 선분과 교차하는 기하가 2개 생겼다는 뜻이다. 영웅 이동이 가림 변화를 만들었다는 관계는 가능하지만 이 두 기록으로 입증되지는 않는다. 확정이 아닌 후보다.
4. 그러나 `geomOccluders`는 선분 교차 수일 뿐이다(정본 G8 개념 5). 셰이더의 `discard`(예: Graytail/가림 컷아웃 쪽 동작, 조명 `occlusionGhostKeep`)는 모른다. 교차 수가 2라는 것이 "화면에서 실제로 안 보인다"를 뜻하는지, 반투명(ghost)으로 보이는지는 이 값으로 알 수 없다. 개념 7(실제 화면 식별, 캡처 픽셀)이 이번 자료에 없다.
5. 동시에 `inFrustum=true`, `rendererEnabled=true`, `presence=present`이므로 "그 자리에 있어야 할 면이 데이터상 있다"는 사실은 양쪽에서 같다. "사라졌다"는 사용자 진술은 캡처 없이는 어느 쪽 현상인지 가를 수 없다(가림으로 가려짐, 의도된 ghost 처리, 재질 인스턴스 속성 차이 등).
6. 조건 불일치: 진단 모드 §0·§4-5는 "가림·조명 같은 의도된 변수 외 조건이 같아야 비교할 수 있다"고 한다. 이번에는 영웅 위치가 다르다. 영웅 위치가 이 비교의 의도된 변수인지는 자료에 적혀 있지 않다. 또 카메라 pos가 영웅 이동에도 그대로여서 카메라가 영웅을 따라가지 않은 상태인 점도 의심스럽다(L9). 의도된 고정인지 기록 오류인지 알 수 없다. 따라서 이 쌍은 "같은 조건의 비교"로 인정하기 어렵고, 엄밀히는 비교 불가에 가깝다.

### 미검증(못 본 것, 이유)
- 같은 프레임 캡처 쌍(개념 7): 자료에 없음.
- 재질 인스턴스·속성: `materials`는 이름만이라 인스턴스를 구분하지 못한다(정본 G6 비고). `rendererEnabled`는 청크 수준이다.
- `geomOccluders`가 센 2개가 무엇인지(영웅 렌더러? 다른 청크? 소품?): 식별 정보 없음. 센티널 -1/`notMeasured`는 아니므로 "측정됨"으로는 보이지만, 값이 0과 2일 때 계산 방식(수집기 SHA 동일)이 같은 선분 정의인지는 자료만으로 확인 불가.
- 조명 원본(`rawRef`)은 첨부되지 않았다. 요약 값(프로필, ambient, ghostKeep)만 같음.
- `hero.renderers[].visible`: 없음.
- 두 관찰의 영웅 위치 차이(z+1)가 의도된 변수인지.
- 정점색·UV·법선 속성별 덤프: 해시에 포함되어 있어 해시 동일로 이미 같다고 볼 수 있으므로 별도 필요는 낮음(`fullHash`가 포함하는 범위).

### 허용 여부
정본의 단계별 허용 목록과 계획 원본 "회귀 방어"에서 이 변화를 허용한다는 근거를 찾지 못했다. 그래서 "허용 변화"라고 쓰지 않고 "허용 후보"로만 남긴다. 반대로 해시·좌표가 동일하므로 "메시 결함"이라고도 쓰지 않는다. 둘 다 단정하지 않는다.

### 다음 행동(실험 하나)
영웅 위치를 두 관찰에서 똑같이 고정한 뒤(예: 둘 다 z 1762.5 또는 둘 다 1763.5) 같은 프레임 캡처 쌍과 `geomOccluders`를 다시 수집한다. 결과가 갈라지는 방식:
- 영웅 위치를 맞췄을 때 `geomOccluders`가 같아지고 캡처도 같으면, 원인은 영웅 이동에 따른 가림 변화다. 이 경우 면이 사라진 것은 가림 처리의 의도된 동작인지 별도 확인(허용 근거는 정본·디렉터 규칙으로 찾는다).
- 위치를 맞춰도 `geomOccluders`가 다르거나 캡처에서 면이 사라지면, 가림 처리나 재질 상태 후보를 추가로 좁힌다(재질 인스턴스·속성, 렌더러 상태, 가림 셰이더 설정).
이 실험은 게임을 고치지 않는 읽기 전용 관찰이다. 지형 메시나 좌표를 고치는 것은 지금 근거가 없다.
