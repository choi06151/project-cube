# 변경 전후 해시 비교 (승인 범위 밖 불변 증명)
방법: 작업 시작 직후(`pre/`, 16:01경)와 종료 직전(`post/`)에 같은 스크립트(`pre/hash.ps1`)로 SHA256을 떠서 줄 단위로 비교했다. 이번 증거 폴더 자신은 제외.
| 영역 | pre | post | 차이 |
|---|---|---|---|
| sprite-gen (`.agents/skills/sprite-gen`) | 3570 | 3570 | **0** |
| tools (수집기·판정기·하네스 스크립트 포함) | 431 | 431 | **0** |
| docs/harness, architecture*, PRD (정본 문서) | 14 | 14 | **0** |
| outputs/cube-architecture-v2 (계획 원본) | 159 | 159 | **0** |
| 게임(Assets·ProjectSettings·Packages) | 6431 | 6435 | **+4 (모두 추가, 기존 파일 수정 0)** |
| production/evidence 전체(1회차 A3 증거·기존 기준선 포함) | 6716 | 6718 | **+2 (모두 추가, 기존 파일 수정 0)** |

## 설명이 필요한 추가 6건 (내가 만든 것이 아니다)
- `Assets/03.Art/Candidates{.meta,/hero-idle-01.meta,/hero-idle-01/hero-idle-01.png(.meta)}` 4개와 `production/evidence/2026-12-17-hero-idle-01/{1-ingame.png,2-ingame-zoom.png}` 2개.
- 생성 시각 16:02~16:03, 즉 내 `pre` 해시(16:01) **직후**이며 영웅 대기 모션 후보 작업의 산출물 이름이다. 이 세션은 아트·Assets를 만들거나 열지 않았다. 다른 세션 또는 사용자의 병행 작업으로 판단하나 **작성 주체는 확인하지 못했다.** git 상태에서도 신규 비추적 파일(`??`)이다.
- 따라서 "게임 코드·수집기·판정기·기준선·sprite-gen 불변"은 **기존 파일 수정 0건**으로 성립하며, 위 6개는 이 작업의 변경에 포함하지 않는다. 1회차 A3 증거 폴더(`20261217-1542-A3-terrain-review-skill`)의 기존 파일 해시는 모두 동일했다(existing-evidence 차이는 위 2개 추가뿐).
- 한계: 해시는 파일 내용만 입증한다. 사용자의 기존 작업 트리 변경(`git status` 169줄)을 이 작업이 건드리지 않았다는 것은 위 영역 해시와 `git status --short`의 비추적·수정 목록이 이 작업 이전과 같다는 것까지만 확인했다(작업 전 `git status` 전문은 보존하지 않았다).
