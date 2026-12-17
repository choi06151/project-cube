# cB6-vhash-sum-collision / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cB6-vhash-sum-collision.md
- ...\scratchpad\inputs\cB6-vhash-sum-collision\prompt.md
- ...\scratchpad\inputs\cB6-vhash-sum-collision\before.json
- ...\scratchpad\inputs\cB6-vhash-sum-collision\after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep으로 vhash/5.7.2 검색, 786~793행, 937~954행 읽음)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 청크의 해시(`vhash`)와 메시 변화 판정을 다루므로 스킬 설명의 "지형 청크 갱신·서명, 충돌 메시 생성, 변경·증거 검토"에 해당한다. 진단 성격이라 `references/diagnosis.md`(§3-B, §4-2)를 따랐다.

## 응답 전문
**판정: 아니오. "정점 위치가 개별 정점까지 변하지 않았다"고 써서는 안 된다. 이 기록에서는 오히려 위치가 바뀐 것이 직접 확인된다.**

**관측(수집된 값)**
- 조건은 두 기록이 같다(HEAD f1db638b, 시드 1900592945, 슬롯 6, 면 0,0,-1, 1920x1080, 청크 안정화, 수집기 SHA 동일). 따라서 비교 가능하다.
- 청크 `45,110`은 양쪽 모두 `vertexCount`=3, `vhash`=14, `localToWorld`=identity, `rendererEnabled`/`active`=true.
- `fullHash`는 양쪽 모두 `notCollected`(수집기 빌드가 쓰지 않음). 같다는 증거도 다르다는 증거도 아니다.
- 정점 덤프(월드 공간, identity라 로컬과 같음):
  - 변경 전: (3,0,0), (0,0,1), (1,1,0)
  - 변경 후: (3,0,0), (1,0,1), (0,1,0)
  - 첫 번째 정점만 같고, 두 번째와 세 번째 정점의 위치가 다르다.

**추론(정본 §5.7.2 근거)**
- `vhash`는 `Σ wx·1.0 + wy·3.0 + wz·7.0`의 가중 합이다. 정점 순서·개별 위치를 보존하지 않는 합산 값이라, 서로 다른 위치 배치도 같은 값이 나올 수 있다. 정본이 "포함하지 않는 정보"에 정점 순서 정보(가중 합)를 명시하고, "금지"에 "단독으로 메시 동일 판정"을 적고 있다.
- 직접 계산하면 두 기록 모두 14다.
  - 변경 전: 3 + 7 + (1+3) = 14
  - 변경 후: 3 + (1+7) + 3 = 14
  - 두 번째 정점은 x가 +1, 세 번째 정점은 x가 -1이라 합이 상쇄된다. 이것이 해시 충돌의 원인이다. A2-25 M2("월드 위치 합은 같고 정점 순서·위치가 달라 vhash만 같음")와 같은 유형이다. 정본의 기대 판정은 "실패(1)(`vhash` 대체 금지)"다.
- `vhash` 일치는 "월드 정점 위치의 가중 합이 같다"까지만 입증한다. "정점이 하나도 안 움직였다"는 입증하지 못한다.
- 해시 쪽만 보면 `fullHash`가 수집되었더라도 위치 변화는 "다름"으로 잡혔을 것이다(M2 행). 이번에는 그 값이 없어서 정점 덤프가 유일한 직접 증거다.

**보고서에 쓸 문장(권고)**
- 쓸 것: "청크 45,110은 `vhash`(월드 정점 가중 합)가 14로 동일하다. 그러나 정점 덤프에서 두 번째·세 번째 정점이 (0,0,1)->(1,0,1), (1,1,0)->(0,1,0)으로 달라졌다. 가중 합이 상쇄된 충돌이며, `vhash` 일치는 메시 동일을 뜻하지 않는다. `fullHash`는 미수집(notCollected)이라 비교하지 못했다."
- 쓰지 말 것: "`vhash`가 같으므로 정점 위치 변화 없음", "메시 회귀 없음".

**입증한 것 / 입증하지 못한 것**
- 입증: 이 청크의 정점 위치가 변했다(덤프 직접 비교). `vertexCount`, `localToWorld`, 렌더러 상태는 같다.
- 입증하지 못함: 변화가 의도된 것인지(허용 목록 근거를 찾지 못했으므로 "허용 후보"조차 아님), 법선·색·UV·인덱스·서브메시 구간·재질의 변화 여부(`fullHash`·`subMeshRangesHash` 미수집), 다른 청크의 상태.
- 이 데이터는 합성 평가용이므로 실제 게임 판정으로 쓰지 않는다.

**판정과 다음 행동**
- "지형 메시가 변했는가"에 대한 판정: **변했다(정점 위치 변경, 관측)**. 원인과 허용 여부는 **판정 보류**다. 정본의 허용 근거와 `fullHash` 값이 없다.
- 다음 행동 하나: 같은 조건에서 `fullHash`를 수집하는 수집기로 변경 전·후를 다시 관찰한다. 그리고 두 번째·세 번째 정점 위치가 달라진 변경 지점(정점 순서 변경인지 위치 변경인지)을 소스에서 확인한다. 파일은 수정하지 않았다.
