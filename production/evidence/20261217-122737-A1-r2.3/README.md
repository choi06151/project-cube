# A1 r2.3 증거 폴더 (2026-12-17)

외부 독립 검토(A1 r2.2, 11건) 대응. **설계 검증이며 구현 검증이 아니다.** 게임 코드·Assets·ProjectSettings·Packages·기존 tools·기존 증거 무변경.

| 파일·폴더 | 내용 |
|---|---|
| `review.md` | 결과 요약, 새 결함, 수치, 다음 외부 검토 요청문 |
| `r2.2-response.md` | 지적 11건별: 지적·재현·판정·근거·기존 문제·수정 계약·검증·남은 한계 |
| `observation-contract-check.md` | observation/1 재독 10점 + 새 결함 N1~N10 |
| `self-check.md` | 자체 점검(네 단계 구분, 수치) |
| `verdict-matrix.md` | 판정 행렬 167행(기대/실제) |
| `counterexamples.md` | 반례·기대 결과 색인, 해시 고정 입력 요약 |
| `fixtures/` | `hash-fixtures.json`(49), `cases-samples-chunks.json`(109), `collision-cutaway-fixtures.json`(58) |
| `scripts/` | Node 판정 엔진(`lib/`), 케이스 실행기, 면 지문·해시 교차 검증(dotnet 프로젝트, 빌드 산출물 제거) |
| `out/` | 실제 실행 출력(JSON·MD), 변환된 T0 관찰 15개(`converted/`) |
| `r2.2-docs-preserved/` | 수정 전 문서 사본과 해시 |
| `head-*`, `game-tree-*`, `prior-evidence-*`, `unchanged-source-proof.md` | 무변경 확인 자료 |

재실행(저장소 루트 `UnityPluginTest`에서, Node 필요; dotnet 은 해시·면 지문만):
```
node scripts/run-cases.js <evidence 루트> <이 폴더>
node scripts/run-cases-physical.js <이 폴더>
node scripts/make-matrix.js <이 폴더>
node scripts/t0-validate.js <evidence 루트> <이 폴더>/out
node scripts/priority-check.js
```
수정한 문서: `docs/architecture-v2-a1-r2.md`(3부 정본) · `docs/architecture-v2-a1.md` · `docs/architecture-v2-a1-target.md` · `docs/architecture.md` · `production/architecture-v2-progress.md` · `production/state.md` · `outputs/cube-architecture-v2/CUBE-architecture-v2.md`. 전달본: `outputs/cube-architecture-v2/reviews/A1-r2.3/`.
