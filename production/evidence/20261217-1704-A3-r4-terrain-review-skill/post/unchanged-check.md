# 변경 전·후 해시 비교 (A3 r4)
`pre/hash.ps1`(3회차와 같은 스크립트)을 변경 직후(`pre/`)와 문서 작성 후(`post/`)에 실행해 비교했다. 이 증거 폴더(`20261217-1704-A3-r4-terrain-review-skill`)는 제외.

| 대상 | 파일 수 | 결과 |
|---|---|---|
| 게임(Assets, ProjectSettings, Packages) | 6435 | 동일 |
| tools/ | 431 | 동일 |
| .agents/skills/sprite-gen | 3570 | 동일 |
| 계획 원본 outputs/cube-architecture-v2 | 159 | 동일 |
| 정본·하네스 문서(A1/A1r2/A2, architecture, PRD, docs/harness) | 14 | 동일 (아래 주의) |
| **기존 증거 전체(1·2·3회차 포함)** | 7450 | 동일(`cmp` 일치) |

**주의 1 — `pre/hashes-docs-harness-arch.sha256` 손상.** 첫 `pre` 실행이 도중에 끊긴 줄 모르고 두 번째를 시작해 두 프로세스가 같은 파일에 썼다. 그 결과 이 파일은 24줄이고 `docs\harness\a2-checks.md` 줄 한 개의 해시가 깨져 있다(원본 보존, 수정하지 않음). 나머지 13개 파일 해시는 post와 일치한다. 이 한 파일은 r4 pre로 비교할 수 없으므로 **3회차 post(`20261217-1638-A3-r3-terrain-review-skill/post/hashes-docs-harness-arch.sha256`)와 r4 post가 `cmp` 일치**함으로 대신 확인했다(3회차 post는 이번 작업 이전에 만든 기록). 게임·tools·sprite-gen·계획 원본도 3회차 post와 r4 post가 일치한다.
**주의 2 — pre 시점.** 스킬 파일은 이 해시 대상이 아니고(대상은 위 표), `pre`는 스킬 수정 후에 찍었으나 수정한 파일은 `.agents/skills/cube-terrain-review/`뿐이라 표의 대상에는 영향이 없다. 수정 전 스킬의 해시는 `before/skill-before.sha256`(115개), 수정 후는 `diff/skill-after.sha256`.
**주의 3 — 기존 증거 파일 수.** 3회차 시작 시 7102, 이번 시작 시 7450이다. 차이(348)는 3회차 증거 폴더와 병렬 세션 산출물이며 이번 작업 중에는 늘지도 줄지도 않았다(pre = post).

## 스킬 변경 범위
수정 전 스냅샷 해시와 수정 후 해시를 파일별로 비교: **변경 3개**(`references/diagnosis.md`, `evals/expected/cA3-consume-unproven.md`, `evals/expected/cA8-rebuild-stalled-unproven.md`), 불변 112개(총 115). 또 수정 전 스냅샷의 비 `evals` 7개 파일은 3회차 `diff/skill-after.sha256`과 모두 일치해 이번 시작 상태가 3회차 최종 상태와 같음을 확인했다.

## 3회차 증거 보존
`20261217-1638-A3-r3-terrain-review-skill/eval/`의 SHA256 목록 8개(`expected`, `inputs`, `prompts-delivered`, `results`, `scoring`, `skill-run-before`, `skill-run-after`, `scorer-prompts-delivered`) 전부 `sha256sum -c` OK, 위 "기존 증거 전체" 해시 동일.
