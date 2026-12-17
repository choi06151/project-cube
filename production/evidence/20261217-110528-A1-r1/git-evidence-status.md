# T0 r2 / r2.1 증거의 git 추적·재현성 (2026-12-17 조사, 읽기 전용)

삭제·덮어쓰기·커밋·푸시는 하지 않았다. 아래는 `git ls-files` / `git ls-files -o --exclude-standard` / `du` 실측이다.

| 대상 | 추적됨 | 미추적 | ignore | 크기(KB) | 상태 |
|---|---|---|---|---|---|
| production/evidence/20261217-094105-T0-r2 | 0 | 1167 | 6(.log) | 30795 | 디스크가 유일 사본 |
| production/evidence/20261217-104014-T0-r2.1 | 0 | 33 | 0 | 2314 | 디스크가 유일 사본 |
| outputs/cube-architecture-v2/reviews/T0-r2 | 0 | 14 | 0 | 3396 | 전달본, 미추적 |
| outputs/cube-architecture-v2/reviews/T0-r2.1 | 0 | 34 | 0 | 2318 | 전달본, 미추적 |
| production/evidence/20261217-094146-logic-T0-r2, 20261217-102427-T0-r2 (batch) | 0 | 각 1 | - | - | 미추적 |
| T0-r1 계열(20261216-200454, 20261216-200802, reviews/T0-r1) | 전부 추적 | 0 | 0 | - | 보존됨 |

- r2 미추적 1167개 중 `scripts/_run` 990개는 실행 부산물, `raw` 67개·`scripts` 19개·`captures` 72개(overlay 49 포함)가 재현·판독 본체.
- ignore 된 `.log` 6개(r2) + r2.1/기타 합계 8개는 필수 증거가 아니다(재현에 불필요). 이 판단은 [추정]이며 디렉터가 확인한다.
- r2.1 분석 스크립트는 `../20261217-094105-T0-r2/raw`를 상대 경로로 읽는다 → **r2 raw 가 보존되지 않으면 r2.1 은 재현 불가**.
- r2.1 해시 18/18 검증(자체 확인 기록 기준). 이번 작업에서 재계산하지 않았다.
- 같은 폴더의 `20261215-*` 미추적 증거는 이번 T0/A1 작업의 산출물이 아니다(다른 작업, 건드리지 않음).

## 보존 대상(디렉터 결정 대기) — 권장 커밋 단위
1. r2 최소 재현 세트: `raw/`, `scripts/`(`_run` 제외), `h7-stats`, `compare`, `review.md`, `README.md`
2. r2 캡처: `captures/` (overlay 포함)
3. r2.1 폴더 전체
4. `outputs/cube-architecture-v2/reviews/T0-r2`, `T0-r2.1` 전달본
5. 로직·배치 검증 폴더 2개(094146, 102427)
6. A1 r1 문서·증거(`docs/architecture-v2-a1*.md`, `docs/architecture.md`, 이 폴더, 전달본)
`scripts/_run`(990개)은 부산물이므로 제외 또는 별도 결정. **커밋·푸시는 디렉터 결정**(AGENTS §6).
