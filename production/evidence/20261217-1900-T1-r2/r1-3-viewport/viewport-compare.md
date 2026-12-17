# R1-3 viewport 전후 독립 비교 (원본 raw, 읽기 전용)

| 점 | 세션 | 카메라 view 동일 | proj 동일 | 해상도(전/후) | pinned(전/후) | 표본 수 | viewport 비교 가능 | 불가 | 최대 |Δx| | 최대 |Δy| | 최대 |Δz| | 최악 표본(필드 최대) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| A | N1-1 | true | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 0.000e+0 | 0.000e+0 | 0.000e+0 | feet(x 0.000e+0) |
| A | N1-2 | true | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 0.000e+0 | 0.000e+0 | 0.000e+0 | feet(x 0.000e+0) |
| A | N1-3 | true | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 0.000e+0 | 0.000e+0 | 0.000e+0 | feet(x 0.000e+0) |
| A | N2-1 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 2.122e-5 | 9.298e-6 | 0.000e+0 | far40_4(x 2.122e-5) |
| A | N2-2 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 2.122e-5 | 9.298e-6 | 0.000e+0 | far40_4(x 2.122e-5) |
| A | N2-3 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 2.122e-5 | 9.298e-6 | 0.000e+0 | far40_4(x 2.122e-5) |
| B | N1-1 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 7.510e-6 | 6.294e-5 | 0.000e+0 | far40_5(y 6.294e-5) |
| B | N1-2 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 7.510e-6 | 6.294e-5 | 0.000e+0 | far40_5(y 6.294e-5) |
| B | N1-3 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 7.510e-6 | 6.294e-5 | 0.000e+0 | far40_5(y 6.294e-5) |
| B | N2-1 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 0.000e+0 | 1.955e-5 | 3.052e-5 | feet(z 3.052e-5) |
| B | N2-2 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 0.000e+0 | 1.955e-5 | 3.052e-5 | feet(z 3.052e-5) |
| B | N2-3 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 51 | 0 | 0.000e+0 | 1.955e-5 | 3.052e-5 | feet(z 3.052e-5) |
| C | N1-1 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 46 | 5 | 7.689e-4 | 1.204e-3 | 1.172e-3 | far24_5(y 1.204e-3) |
| C | N1-2 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 46 | 5 | 7.689e-4 | 1.204e-3 | 1.172e-3 | far24_5(y 1.204e-3) |
| C | N1-3 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 46 | 5 | 7.689e-4 | 1.204e-3 | 1.172e-3 | far24_5(y 1.204e-3) |
| C | N2-1 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 46 | 5 | 3.648e-5 | 2.813e-5 | 5.341e-5 | far40_0(z 5.341e-5) |
| C | N2-2 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 46 | 5 | 3.648e-5 | 2.813e-5 | 5.341e-5 | far40_0(z 5.341e-5) |
| C | N2-3 | false | true | 1920x1080/1920x1080 | false/false | 51/51 | 46 | 5 | 3.648e-5 | 2.813e-5 | 5.341e-5 | far40_0(z 5.341e-5) |

- 비교한 파일 쌍 18개(점 3 × 세션 N1·N2 × 3회). 카메라 view·proj·해상도가 전후 **완전 일치**하는 쌍: 3개, 불일치: 15개.
- 요약(JSON): {"all":{"pairs":18,"comparable":888,"notComparable":30,"maxDx":0.0007688999176025391,"maxDy":0.0012044906616210938,"maxDz":0.0011720657348632812,"nonzero":735,"flips":0},"sameCamera":{"pairs":3,"comparable":153,"notComparable":0,"maxDx":0,"maxDy":0,"maxDz":0,"nonzero":0,"flips":0},"differentCamera":{"pairs":15,"comparable":735,"notComparable":30,"maxDx":0.0007688999176025391,"maxDy":0.0012044906616210938,"maxDz":0.0011720657348632812,"nonzero":735,"flips":0}}

## 점별 카메라 행렬 차이(전 첫 세션 vs 후 첫 세션)
- A: view 최대 성분차 0, proj 최대 성분차 0, pos Δ [0, 0, 0], pinned false/false
- B: view 최대 성분차 0.000030517578125, proj 최대 성분차 0, pos Δ [0, 0, 0.000030517578125], pinned false/false
- C: view 최대 성분차 0.00213623046875, proj 최대 성분차 0, pos Δ [0.0000152587890625, -0.00250244140625, -0.000030517578125], pinned false/false
