# 하니스 자동 발견 확인

- 일시: 2026-12-17, 이 세션(Claude Code, 프로젝트 루트 `C:\Users\choi0\Desktop\Projects\UnityPluginTest`).
- 세션 시작 시 제공된 스킬 목록에는 `.claude/skills/`의 `pixelcore`·`pixelfx`와 플러그인 스킬이 있고, `.agents/skills/sprite-gen`은 **없었다**.
- 스킬 생성 후 `Skill` 도구에 `skill: "cube-terrain-review"`를 호출: 결과 `Unknown skill: cube-terrain-review`.
- 결론: Claude Code 하니스는 `.agents/skills/`를 스캔하지 않는다(적어도 이 세션·버전에서). 이 환경에서 **자동 발견·자동 발동은 확인되지 않았다.** `.agents/skills/` 규약을 읽는 다른 에이전트(예: Codex)에서의 발견도 이 환경에서는 시험하지 못했다(미검증).
- 직접 읽기 방법(기록): `.agents/skills/cube-terrain-review/SKILL.md`를 열어 따른다. Claude Code에서 자동 발견이 필요하면 `.claude/skills/cube-terrain-review/`로 복사·링크해야 하며, 같은 내용을 두 곳에 두면 정본이 둘이 되므로 **디렉터 결정 사항**으로 남긴다(이번 작업에서 만들지 않았다).
