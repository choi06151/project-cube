# Claude Code Game Studios 선별 도입 결정

조사 대상: https://github.com/Donchitos/Claude-Code-Game-Studios
- 조사 커밋: `abc0de79d6ceb0b5d7aa693945849b3937afbe6a` (Release 1.3.0, shallow clone을 프로젝트 밖 임시 위치에서 확인)
- 라이선스: MIT (Copyright (c) 2026 Donchitos)
- 구성: `.claude/agents` 49개, `.claude/skills` 약 80개, `.claude/hooks` 18개(전부 `.sh`), `.claude/scripts` 50여 개(`.sh`/`.awk`/`.js`),
  `project.yaml`, `design/`·`production/`·`docs/` 템플릿, `studio-tests/`.

## 의존성 확인 결과 (결정의 근거)
- 스킬 프런트매터가 `bash .claude/scripts/*.sh`, `${CLAUDE_SKILL_DIR}/../../hooks/yaml-helper.sh resolve_config`를 호출한다.
  스킬 한 개가 `project.yaml`, `.claude/docs/*.md`, `production/…` 경로 규약, 스크립트 여러 개에 의존한다.
- 이 PC의 `bash.exe`는 WSL 스텁(`WindowsApps\bash.exe`)이라 훅·스크립트를 그대로 실행할 수 없다. Git Bash는 별도 경로로만 가능.
- `smoke-check`는 Godot/npm 중심이고 Unity는 `com.unity.test-framework` 존재 grep 정도다. 이 조사에서 Unity 배치 실행 경로는 찾지 못했다.
- 이 프로젝트는 Git 저장소가 아니다. 템플릿 훅 다수(`validate-commit`, `session-start` 등)가 Git에 의존한다.
- 따라서 슬래시 명령 파일만 복사하면 훅·스크립트·설정이 빠진 반쪽 설치가 된다. **복사본은 만들지 않았다.**
  결과적으로 템플릿 파일은 이 프로젝트에 **한 줄도 들어오지 않았고**, 별도의 LICENSE 보존 의무는 발생하지 않는다.
  (개념을 참고했음을 이 문서에 출처로 남긴다.)

## 기능별 선택

| 기능(CCGS 스킬) | 선택 | 이 프로젝트의 대응 | 이유 |
|---|---|---|---|
| 기존 프로젝트 분석 (`adopt`, `project-stage-detect`) | 개념 참고 → 재작성 | `production/baseline-2026-12-08.md` + `tools\verify.ps1`의 식별 단계 | 템플릿은 design/·production/ 규약과 yaml 설정이 선행되어야 동작 |
| 작업 인계 (`session-state`, `story-done`의 상태 갱신) | 개념 참고 → 재작성 | `production/state.md` (현재 작업·선행·마지막 통과 검사·증거·다음 명령) | 훅 없이 파일 하나로 새 세션이 재개 가능해야 함 |
| QA 계획 (`qa-plan`) | 보류 | — | 에픽/스토리 파일 체계 전제. 첫 프로토타입 한 작업에는 과함. PRD §4 검증 기준으로 대체 |
| 스모크 테스트 (`smoke-check`) | 개념 참고 → 재작성 | `tools\verify.ps1 -Batch` | "실행 안 함·0개·실패"를 구별하는 아이디어만 채택. Unity 배치 경로는 직접 구현 |
| 테스트 증거 검토 (`test-evidence-review`) | 개념 참고 → 재작성 | `production/evidence/<날짜-라벨>/`와 `AGENTS.md` §5 완료 조건 | 증거 폴더 + 열어서 확인 규칙으로 충분 |
| 코드 리뷰 (`code-review`) | 보류(대체: Claude Code 내장 `/code-review`) | — | 템플릿 판은 ADR/스토리 문서에 묶여 있음. 내장 스킬을 독립 리뷰에 사용 |
| 훅 전반, 에이전트 49종, 상태 표시줄 | 보류 | — | Windows/Git 의존, 첫 프로토타입에 불필요, 과도한 역할 배정 회피 |

## 다시 검토할 조건
- Git을 도입하면 `validate-commit`류 훅과 `story-*` 흐름을 다시 평가한다.
- 에픽/스토리 단위 관리가 필요해지면 `create-stories`, `story-done`의 개념을 `production/state.md` 확장으로 반영한다.
- 외부 템플릿 전체가 런타임 의존성이 되지 않도록 한다. 필요한 파일은 복사하고 LICENSE를 함께 둔다.
