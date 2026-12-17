# A1 r2.2 증거 폴더
| 파일 | 내용 |
|---|---|
| `review.md` | 검토 자료·외부 검토 요청문 |
| `r2.1-response.md` | 외부 8건 → 독립 재검증·판정(수용/부분 수용/반박) |
| `self-check.md` | 자체 검증 15항목 |
| `observation-contract-check.md` | `observation/1` 필드 ↔ r1/r2 원본 존재 개수 |
| `verdict-matrix.md` | 판정표 시뮬레이션(설계 점검) |
| `out/` | 스크립트 출력(표본 집계, 면 지문, 러너 순서 실행, 소스 앵커 41개, 참조 해시, 시뮬레이션) |
| `scripts/` | 재현용 읽기 전용 스크립트(`node scripts/*.js`, `dotnet run` for face-find, `judge-order-probe.ps1`) |
| `r2.1-docs-preserved/` | 수정 전 4개 문서 사본 + 해시 |
| `game-tree-*`, `head-*`, `prior-evidence-hashes-*` | 무변경 증명(시작/종료) |
게임 런타임·Assets·ProjectSettings·Packages·tools·기존 T0/A1 증거는 변경하지 않았다. `face-find`의 csproj는 이 컴퓨터의 절대 경로를 가리킨다(재현 시 수정).
