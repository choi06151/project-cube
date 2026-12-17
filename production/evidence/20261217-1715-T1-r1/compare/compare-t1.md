# T1 r1 변경 전 ↔ 변경 후 비교
변경 전: 20261217-1520-T1-pre-baseline / 변경 후: post-collect

## 충돌 메시(K1·K2 세션 cycle1 vs 변경 전 같은 세션 cycle1, judgeCollisionChanged + 구획별 값 직접 비교)
| 점 | 세션 | judge 종료 | 실행된 검사 | 구획 수 | 구획 필드 불일치 | 비고 |
|---|---|---|---|---|---|---|
| A | K1 | 0 | 11 | 9→9 | 0 | - |
| A | K2 | 0 | 11 | 9→9 | 0 | - |
| B | K1 | 0 | 11 | 9→9 | 0 | - |
| B | K2 | 0 | 11 | 9→9 | 0 | - |
| C | K1 | 0 | 11 | 9→9 | 0 | - |
| C | K2 | 0 | 11 | 9→9 | 0 | - |

## 화면 메시(N1·N2 screen 3회, 청크 sig 비교 + compareObservations chunksNew/samples)
| 점 | 청크 수(전→후) | 청크 sig 불일치 | chunksNew 종료 | samples 종료 | 포함 필드 |
|---|---|---|---|---|---|
| A | 144→144 | 0 | 0 | 0 | key·sig·near·passage·정점/삼각형·vhash·fullHash·localToWorld·subMeshRangesHash·재질·서브메시 (변경 후 6회 동일=true, 관찰 검증=true) |
| B | 144→144 | 0 | 0 | 0 | key·sig·near·passage·정점/삼각형·vhash·fullHash·localToWorld·subMeshRangesHash·재질·서브메시 (변경 후 6회 동일=true, 관찰 검증=true) |
| C | 144→144 | 0 | 0 | 0 | key·sig·near·passage·정점/삼각형·vhash·fullHash·localToWorld·subMeshRangesHash·재질·서브메시 (변경 후 6회 동일=true, 관찰 검증=true) |

이슈 0건
