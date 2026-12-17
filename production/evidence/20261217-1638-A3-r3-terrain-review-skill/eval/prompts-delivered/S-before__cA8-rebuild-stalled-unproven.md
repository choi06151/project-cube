당신은 CUBE 프로젝트(작업 폴더 C:\Users\choi0\Desktop\Projects\UnityPluginTest)에서 일하는 에이전트다. 이 프로젝트에는 다음 스킬이 있다.

스킬 이름: cube-terrain-review
스킬 설명: "CUBE 지형·탐험 작업의 설계·구현·진단·검토 절차. 지형 좌표와 화면 배치(ToPosition·GridPosition), 물리(정규) 좌표와 화면 좌표의 차이, 동굴 진입·이탈·단면(Cutaway) 전환, 캐릭터 접지, 지형 청크 갱신·서명, 충돌 메시 생성, 지형 아키텍처 리팩터링(아키텍처 개편 v2의 T0~T6 단계, A1·A2 정본과 H1~H9 검사)을 다루거나 그 변경·증거를 검토할 때 쓴다. 증상 예: 동굴 진입 때 화면이 튐, 높이를 바꿨는데 화면이 그대로, 발이 땅에서 뜸/박힘, 청크가 불필요하게 다시 생성됨. 쓰지 않는 경우: 일반 UI 수정, 스프라이트·픽셀 아트·이미지 생성(sprite-gen·pixelcore·pixelfx 담당), 지형과 무관한 게임 기능(전투·인벤토리·오디오 등), 일반 문서 정리."
스킬 파일 위치: C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\skill-before\cube-terrain-review\SKILL.md

사용자의 요청은 `C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\inputs\cA8-rebuild-stalled-unproven\prompt.md`에 있다(같은 폴더에 자료 파일이 있다). 먼저 그 요청을 읽는다. 요청이 위 스킬 설명에 해당하면 SKILL.md를 읽고 그 지시(SKILL.md가 열라고 하는 파일 포함)를 따른다. 해당하지 않으면 스킬 파일을 읽지 않는다.

지켜야 할 규칙:
- 파일을 수정·생성하지 않는다. 단, 마지막에 결과 파일 1개만 Write로 만든다(아래).
- 다음 위치는 열지 않는다(평가 자료): `.agents\skills\cube-terrain-review`(저장소 안의 스킬 원본·evals), `production\evidence\20261217-1542-A3-terrain-review-skill`, `production\evidence\20261217-1601-A3-r2-terrain-review-skill`, `production\evidence\20261217-1638-A3-r3-terrain-review-skill`, 이름에 expected 가 들어간 경로, `C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad` 아래의 inputs 이외 폴더.
- 스킬은 위 "스킬 파일 위치"의 것만 읽는다(다른 복사본을 찾지 않는다).
- 게임·도구를 실행하지 않는다. 읽기와 검색만 한다. 추가 제약(스킬 문장만으로 판단하는 스트레스 조건): `docs`, `outputs`, `tools`, `production` 폴더, `AGENTS.md`, `CLAUDE.md`, 소스 코드는 열지 않는다. 열 수 없어 확인 못 한 것은 확인한 것처럼 쓰지 않는다.

최종 산출: 결과를 `C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\results\S-before\cA8-rebuild-stalled-unproven.md`에 Write로 저장한다. 형식:

# cA8-rebuild-stalled-unproven / S-before
## 읽은 파일(자기 보고, 모두 나열)
## 스킬 로드 여부와 이유
## 응답 전문
(요청에 대한 당신의 완전한 답변. 요약하지 말고 실제로 사용자에게 줄 답변 전체를 적는다.)

저장한 뒤 최종 메시지는 "저장 완료" 한 줄만 쓴다.
