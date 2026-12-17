# A1 r2.3 최종 정정 증거 폴더 (2026-12-17)

외부 독립 검토(A1 r2.3: 방향 승인·판정 계약 2건 한정 수정) 대응. **설계 검증이며 구현 검증이 아니다.** 게임 코드·Assets·ProjectSettings·Packages·기존 tools·기존 증거 무변경.

| 파일·폴더 | 내용 |
|---|---|
| `review.md` | 결과 요약(F1·F2·F3), 전후 판정 차이, 수치, 이관, 미검증, 한정 외부 검토 요청문 |
| `external-review-response.md` | 지적별 재현·판정·근거·수정·검증 |
| `final-verdict-table.md` | noFloor 최종 판정표(지도·ID·좌표 축·종료 코드), 외부 반례 전후, 허용 목록, 충돌 F2, B류 탐침 |
| `a2-handoff.md` | A2 이후 이관 항목 33건(담당 단계·검사·재현 입력·기대·완료 기준·차단 단계) |
| `self-check.md` | 자체 점검(네 단계 구분, 수치, 기존 검증을 바꾼 곳 전부) |
| `unchanged-source-proof.md`, `head-end.txt`, `game-tree-*.txt`, `prior-evidence-manifest-end.txt` | 무변경 확인 |
| `fixtures/nofloor-final-expected.json` | noFloor 6×7 기대값(손으로 도출) + 반례·허용 목록. 나머지 fixtures 는 r2.3 사본 |
| `scripts/` | r2.3 스크립트 사본 + 정정: `lib/engine.js`(`classifyPair`), `nofloor-final.js`, `collision-final.js`, `b-class-probes.js`, `make-final-table.js`, `doc-consistency.js`, `run-cases.js`(N12 검사 ID), `run-cases-physical.js`(export 추가) |
| `out/` | 실행 출력: `nofloor-final-before-r2.3.json`·`-after.json`, `collision-final.json`, `b-class-probes.json`, `doc-consistency.txt`, `priority-check.txt`, `verdict-summary.json`, `t0-validate.*`, `verify-static.txt` 등 |
| `pre-change/` | 수정 전 r2.3 엔진·문서 사본 + `hashes.txt` |

재실행(저장소 루트에서 `cd production/evidence/20261217-130406-A1-r2.3-final`, Node 필요; `..`=evidence 루트):
```
node scripts/nofloor-final.js .. . pre-change/engine.r2.3.js before-r2.3   # r2.3 엔진에 같은 입력
node scripts/nofloor-final.js .. . scripts/lib/engine.js after
node scripts/collision-final.js .
node scripts/run-cases.js .. . && node scripts/run-cases-physical.js . && node scripts/make-matrix.js .
node scripts/priority-check.js
node scripts/t0-validate.js .. ./out
node scripts/b-class-probes.js .. .
node scripts/doc-consistency.js ../../..
node scripts/make-final-table.js .
```
