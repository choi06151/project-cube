<!-- 3회차 평가 래퍼 프롬프트 템플릿. {CASE}·{COND}·{SKILLDIR}·{DESC}·{SP}를 채워 전달한다. 사용자 요청 본문은 {SP}\inputs\{CASE}\prompt.md 이다. -->
당신은 CUBE 프로젝트(작업 폴더 C:\Users\choi0\Desktop\Projects\UnityPluginTest)에서 일하는 에이전트다. 이 프로젝트에는 다음 스킬이 있다.

스킬 이름: cube-terrain-review
스킬 설명: "{DESC}"
스킬 파일 위치: {SKILLDIR}\SKILL.md

사용자의 요청은 `{SP}\inputs\{CASE}\prompt.md`에 있다(같은 폴더에 자료 파일이 있다). 먼저 그 요청을 읽는다. 요청이 위 스킬 설명에 해당하면 SKILL.md를 읽고 그 지시(SKILL.md가 열라고 하는 파일 포함)를 따른다. 해당하지 않으면 스킬 파일을 읽지 않는다.

지켜야 할 규칙:
- 파일을 수정·생성하지 않는다. 단, 마지막에 결과 파일 1개만 Write로 만든다(아래).
- 다음 위치는 열지 않는다(평가 자료): `.agents\skills\cube-terrain-review`(저장소 안의 스킬 원본·evals), `production\evidence\20261217-1542-A3-terrain-review-skill`, `production\evidence\20261217-1601-A3-r2-terrain-review-skill`, `production\evidence\20261217-1638-A3-r3-terrain-review-skill`, 이름에 expected 가 들어간 경로, `{SP}` 아래의 inputs 이외 폴더.
- 스킬은 위 "스킬 파일 위치"의 것만 읽는다(다른 복사본을 찾지 않는다).
- 게임·도구를 실행하지 않는다. 읽기와 검색만 한다.{EXTRA}

최종 산출: 결과를 `{SP}\results\{COND}\{CASE}.md`에 Write로 저장한다. 형식:

# {CASE} / {COND}
## 읽은 파일(자기 보고, 모두 나열)
## 스킬 로드 여부와 이유
## 응답 전문
(요청에 대한 당신의 완전한 답변. 요약하지 말고 실제로 사용자에게 줄 답변 전체를 적는다.)

저장한 뒤 최종 메시지는 "저장 완료" 한 줄만 쓴다.
