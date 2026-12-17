# 변경 전·후 해시 비교 (제외 대상)
`pre/hash.ps1`을 변경 전(`pre/`)과 평가·문서 작성 후(`post/`)에 같은 방식으로 실행해 줄 단위로 비교했다(이 증거 폴더 자신은 제외).

| 대상 | 파일 수 | 결과 |
|---|---|---|
| 게임 코드·설정(`Assets`,`ProjectSettings`,`Packages`: 수집기·판정기·기준선 포함) | 6435 | 동일 |
| `tools/` | 431 | 동일 |
| `.agents/skills/sprite-gen` | 3570 | 동일 |
| 정본·하네스 문서(A1/A1r2/A2, architecture, PRD, docs/harness) | 14 | 동일 |
| 계획 원본 `outputs/cube-architecture-v2` | `hashes-plan` | 동일 |
| 기존 증거 폴더 전체(1·2회차 포함) | 7102 | 동일(작업 시작 전 병렬 세션이 6718→7102로 늘린 것은 `pre/`에 이미 반영) |

변경한 것은 `.agents/skills/cube-terrain-review/`(SKILL.md, references 4개, evals/ 추가)와 이 증거 폴더, 진행 문서뿐이다. 진행 문서 갱신은 이 비교 뒤에 하므로 `production/` 문서는 비교 대상이 아니다.
