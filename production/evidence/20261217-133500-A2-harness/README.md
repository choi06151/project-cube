# A2 최소 검증 하네스 구현 증거 (2026-12-17)

- 구현: `tools/check-a2.ps1`(PS 5.1, UTF-8 BOM) + `tools/a2/`(Node, 의존성 0). 현황 표: `docs/harness/a2-checks.md`.
- TDD FAIL→PASS 쌍 (구현 전 실제 실패 → 구현 후 통과):

| 단위 | FAIL(구현 전) | PASS(구현 후) |
|---|---|---|
| A 판정 기반·B 정적 아키텍처·C 변환/해시 | `fail/A-B-before-impl.txt`, `fail/C-before-impl.txt` | `pass/A-B-C-after-impl.txt` |
| D 비교·noFloor·HO-01~06 | `fail/D-before-impl.txt` | `pass/D-after-impl.txt` (119) |
| E 오버레이·가시성·호출 관찰·CV | `fail/E-before-impl.txt` | `pass/E-after-impl.txt` (31) |
| F 충돌·단면·A/B 분리 | `fail/F-before-impl.txt` | `pass/F-after-impl.txt` (77) |

- 기대값은 정본·A1 증거에서 정했고 신규 검사기 출력으로 만들지 않았다(`tools/a2/fixtures/a1/MANIFEST.sha256`).
- 통합·회귀 실행(이 폴더 밖, 같은 날):
  - `20261217-134503-A2-full/`: `check-a2.ps1 -WithExisting` (a2 exit 0, bom 0, verify-selftest-judge 0(21/21), verify-static 2 = `-Batch` 미지정이라 테스트 NOT_RUN, 의도된 값)
  - `20261217-134436-A2-selftest/`: `check-a2.ps1 -SelfTest fixtures` (fx 6종 0/1/2/2/3/2 일치)
  - `20261217-134518-A2-regress-batch/`: `verify.ps1 -Batch` total=1454 passed=1454 failed=0 exit 0
  - `20261217-134519-logic-A2-regress-logic/`: `verify-logic.ps1` total=1454 passed=1454 exit 0
- 미검증(이관): 실제 Unity 수집기·호출 관찰·강제 단면·ring↔PNG 연결·T4 서명/성능 → `docs/harness/a2-checks.md` §1·§2.
