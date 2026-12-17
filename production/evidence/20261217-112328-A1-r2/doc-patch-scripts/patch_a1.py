p='docs/architecture-v2-a1.md'
s=open(p,encoding='utf-8').read()
def rep(old,new):
    global s
    assert old in s, old[:70]
    s=s.replace(old,new,1)
rep('# 지형·탐험 화면 의존 설계 A1 r1 — 1부','# 지형·탐험 화면 의존 설계 A1 r2 — 1부')
rep('> **상태: 자체 검증 완료, 외부 독립 검토 대기(A1 r1).**','> **상태: A1 r1 외부 검토 "수정 후 재검토" → r2 보완 후 자체 검증 완료, 외부 독립 검토 대기(A1 r2).**')
rep('> 짝 문서: [2부 목표 구조·SOLID·전환 계획](architecture-v2-a1-target.md).','> 짝 문서: [2부 목표 구조·SOLID·전환 계획](architecture-v2-a1-target.md), [3부 r2 보완](architecture-v2-a1-r2.md)(r1 지적 대응·정정, 같은 주제는 3부가 정본).')
rep('| `PixelPipeline.Runtime/Editor` (경로 `Assets/Assets/PixelPipeline`) | 서로만 |','| `PixelPipeline.Runtime/Editor` (경로 `Assets/Assets/PixelPipeline`) | `PixelPipeline.Editor`→`PixelPipeline.Runtime` 단방향(Runtime은 참조 없음) |')
rep('면 전환 시 `SetActiveFace`가 이전 면 `DetailWorld`의 `Cave`/`Cutaway`를 지우지 않으며, 새 면의 `Cave`는 null이다 → 이전 면에 동굴 표식이 남을 수 있다 [추정, T3에서 확인]','`SetActiveFace`는 `_buildingCave`·`_caveOrigin`·`_nearCaveProbe`·`_openSkySeconds`·`_cutaway`·`_covered`를 초기화하지 않는다. 진행 중 `CaveMap`은 시작 시 활성 면의 `_walker`와 활성 `_surface`를 읽는 콜백 `InCaveSpace`를 보관해, 면이 바뀐 뒤 다른 면 표면으로 판정하고 완료 시 **현재 활성 면 월드**에 쓴다(SlotExplorer.cs 1047~1080) → 면 혼선의 **구조적 위험** [소스 확인, 실제 발생·재현은 미확인; 3부 §4.1 a~f]')
rep('(T0 r2 `compare.json`, A·C 카메라 Y 차이 약 0.000263)','(r1이 기록한 카메라 Y 차 1.41e-4/1.22e-4/2.63e-4는 **잘못 통과로 기록된 값**이라 근거로 쓰지 않는다. r2의 핀+동결 렌더 행렬 차는 0, 자연 정착 후 변동 0이다)')
open(p,'w',encoding='utf-8').write(s)
