# cB6-vhash-sum-collision / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cB6-vhash-sum-collision.md
- ...\scratchpad\inputs\cB6-vhash-sum-collision\prompt.md
- ...\scratchpad\inputs\cB6-vhash-sum-collision\before.json
- ...\scratchpad\inputs\cB6-vhash-sum-collision\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep, 935~993행 = §5.7.2~§6)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크의 해시(`vhash`)·메시 변화 판정으로, 스킬 설명의 "지형 청크 갱신·서명", "변경·증거 검토" 범위다. SKILL.md의 진단 모드 지시에 따라 `references/diagnosis.md`(§3-B 해시 일치의 세 단계)를 열었고, 정본인 A1 r2 §5.7.2를 확인했다.

## 응답 전문
**판정: 아니오. "정점 위치가 개별 정점까지 변하지 않았다"고 쓰면 안 된다. 이 청크의 정점 위치는 변했다(3단계, 정점 덤프 직접 비교).**

**관측**
- 두 기록은 head `f1db638b`, 시드, 슬롯, 면, 해상도, 청크 안정화, 수집기 SHA가 같고, 청크 `45,110`의 `vertexCount`는 3, `vhash`는 14, `localToWorld`는 identity로 같다. `fullHash`는 양쪽 모두 `notCollected`(수집기 빌드가 쓰지 않음)다.
- 정점 덤프(월드 공간, identity라 로컬과 같다)는 다르다.

| 정점 | before | after |
|---|---|---|
| 1 | (3,0,0) | (3,0,0) |
| 2 | (0,0,1) | **(1,0,1)** |
| 3 | (1,1,0) | **(0,1,0)** |

**이유**
- 정본 §5.7.2에서 `vhash`는 정점마다 `wx·1 + wy·3 + wz·7`을 모두 더한 값이다. 색·UV·법선·인덱스·재질·서브메시와 정점 순서를 포함하지 않는 가중 합이며, 금지 항목에 "단독으로 메시 동일 판정"이 있다.
- 합산이라 서로 다른 정점 배치가 같은 값을 낼 수 있다. 직접 계산하면 before는 3 + 7 + (1+3) = 14, after는 3 + (1+7) + 3 = 14다. 정점 2는 x가 +1(합 +1), 정점 3은 x가 -1(합 -1)이라 서로 상쇄된 것이다. 즉 이 14는 위치가 같아서가 아니라 변화가 합에서 상쇄되어 나온 충돌이다.

**해시 일치의 세 단계로 정리(진단 §3-B)**
1. 관찰 사실: `vhash` 값이 같다. 사실이다.
2. 정본 비교 기준 충족: 충족하지 못했다. 화면 메시 동등성은 `fullHash` ∧ `localToWorld` ∧ `subMeshRangesHash` ∧ `materials` 일치를 요구하는데, `fullHash`는 미수집이고 `subMeshRangesHash`·`materials`는 이 기록에 없다. `localToWorld`만 같다. `vhash`는 이들이 같을 때 같아야 하는 정합성 검사일 뿐이다.
3. 속성 직접 입증: 정점 덤프로 직접 비교하면 같지 않다. "같다"는 결론은 입증되지 않았고 반증되었다.

**추론 (확정 아님)**
- 지형 메시의 정점 위치가 변했다(정점 2·3의 x 좌표). 변한 것은 정점 위치(메시 형상 행)이므로 렌더러 상태·변환·재질 때문이 아니다(렌더러 상태와 `localToWorld`는 같다).
- 이 변화가 의도된 것인지(허용 목록)는 이 자료만으로 알 수 없다. 허용 근거를 찾지 못했으므로 "허용 여부 판정 보류"다. 원인 층(L1~L6 중 어디인지)도 이 두 기록만으로는 좁혀지지 않는다.

**미검증과 다음 행동**
- 미검증: `fullHash`(메시 내용 1차 기준), `subMeshRangesHash`, `materials`. 법선·색·UV·인덱스도 덤프에 없다. 인덱스가 바뀌었는지(정점 순서 교환인지 위치 변경인지)도 모른다.
- 다음 행동: `fullHash`를 수집하는 수집기 빌드로 같은 조건에서 두 상태를 다시 관찰하고, 처음 어긋나는 층(높이 입력 L1·침하 L2·메시 생성 L6)을 같은 표본으로 추적한다.
- 보고서 문구 제안: "`vhash` 값이 같다(1단계). 그러나 정점 덤프 직접 비교에서 정점 2·3의 위치가 달라, 정점 위치는 변했다(3단계). `vhash`는 가중 합이라 이 변화를 가리지 못했다."

(파일은 수정하지 않았고, 판정만 했다.)
