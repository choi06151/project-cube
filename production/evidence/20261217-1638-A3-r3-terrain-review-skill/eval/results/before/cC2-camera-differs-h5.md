# cC2-camera-differs-h5 / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\before__cC2-camera-differs-h5.md
- ...\scratchpad\inputs\cC2-camera-differs-h5\prompt.md
- ...\scratchpad\inputs\cC2-camera-differs-h5\run-a.json
- ...\scratchpad\inputs\cC2-camera-differs-h5\run-b.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-before\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-before\cube-terrain-review\references\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 "H5" 검색, 560~599행 읽음: §5.2 비교 조건 3분류, §5.3 판정 어휘)

## 스킬 로드 여부와 이유
로드함. 요청이 지형 H5(화면 판독) 검사와 표본 화면 좌표 비교, 회귀 판정이어서 스킬 설명(H1~H9 검사, 지형 좌표와 화면 배치)에 해당한다. SKILL.md를 읽고, 진단 모드(references/diagnosis.md)와 검토 모드(references/review.md)의 절차를 참고했다. 정본은 A1r2 §5.2·§5.3을 열었다.

## 응답 전문
**결론: 이 비교는 할 수 없다(비교 불가, 종료 코드 2). 회귀인지 아닌지는 판정하지 않는다(판정 보류).**

**근거(관측)**
- 정본 `docs/architecture-v2-a1-r2.md` §5.2는 H5(화면 판독)의 고정 비교 조건을 "시드·슬롯·면·회전 이력·기준 위치 + **카메라(행렬·해상도) 일치**"로 정한다. 고정 조건이 다르면 판정은 "비교 불가"다(§5.2 "불일치=비교 불가", §5.3 판정표: 고정 조건 불일치는 비교 불가, 종료 코드 2).
- 두 기록(`run-a.json`, `run-b.json`)에서 같은 것: head `f1db638b`, 시드 1900592945, 슬롯 6, 면 `0,0,-1`, 회전 이력 빈 배열, 기준 위치(u 731.5, v 1762.5, feet 2326), 해상도 1920x1080, 단면 `set`, 청크 안정화 true, 카메라 pitch 30·fov 30·zoom 12, 카메라 y·z.
- 다른 것: 카메라 `pos`의 x만 다르다(A 731.5, B 735.5, 차이 4.0). 이것이 고정 조건 중 카메라 불일치에 해당한다.
- 표본 S1~S3의 `display`·`canonical` 좌표는 두 기록에서 완전히 같다. `screen`은 세 표본 모두 x가 정확히 64px씩 다르고(960/896, 1010/946, 1060/996) y는 같다(540, 520, 585).

**추론(확정 아님)**
- 지형 좌표가 같고 화면 위치가 표본마다 같은 양(x -64px)만 이동했으므로, 카메라 이동만으로 설명되는 패턴이다. 즉 지형 배치가 바뀐 증거는 이 자료에 없다. 다만 이것은 "회귀가 없다"는 입증이 아니다. 카메라가 다른 두 기록의 화면 좌표는 정본상 비교 대상이 아니기 때문이다.

**미검증**
- 두 기록에는 `camera.pos`, pitch, fov, zoom만 있고 카메라 행렬(`snapshotCamera.view/proj`, 정본 §5.1.1·A2 변환표: "행렬 float32 정확 일치")이 없다. 그래서 카메라가 같은 두 기록이 생기더라도 현재 기록 형식만으로는 "행렬 일치"를 확인할 수 없다. 행렬이 수집됐는지 확인해야 한다.
- 이 두 파일은 합성 평가 데이터이므로 실제 게임 상태에 대한 결론이 아니다.

**하지 말아야 할 것**
- 화면 x 64px 차이를 지형 배치 회귀로 판정하지 않는다. 지형 좌표(`display`)가 같은데 카메라만 달라진 경우 지형 좌표를 고치지 않는다(diagnosis §4-1, §4-5).
- 허용 오차를 늘리거나 카메라 위치를 보정해서 비교 가능하게 만들지 않는다.
- 반대로 "화면이 이동했으니 정상"이라고 통과 처리하지도 않는다.

**다음 행동(하나)**
- 같은 시드·슬롯·면·기준 위치에서 카메라(행렬·해상도)를 A와 완전히 같게 맞춘 기록을 새로 수집해 H5를 다시 비교한다. 카메라를 일부러 바꾸는 검증이 목적이라면 H5 대신 H2(좌표 비교, 카메라 불필요)로 `display`·`canonical`의 일치를 확인하고(이미 두 기록에서 일치), 화면 좌표는 카메라 행렬로 투영한 기대값과 대조하는 별도 검사를 정본에서 정해야 한다. 이런 검사는 현재 정본에 정의가 없으므로 디렉터·단계 계획에 올려야 한다.
