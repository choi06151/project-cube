# r2p2 보정 전(r2)·후(r2.1) 비교

- 표기: 중앙값 / P95 / 최대 (ms, 전환 20회씩; 프레임 풀링 항목은 프레임 수 n)
- 지연 추정: work=1(확정 true), dt=1(확정 true)

## OFF_to_ON
| 항목 | r2(보정 전) | r2.1(보정 후) |
|---|---|---|
| 생성 요청 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 근접 | 9 / 9 / 9 | 9 / 9 / 9 |
| 적용 원거리 | 135 / 135 / 135 | 135 / 135 / 135 |
| 생성 합계 ms/전환 | 766.831 / 782.152 / 791.936 | 766.831 / 782.152 / 791.936 |
| 적용 합계 ms/전환 | 11.596 / 12 / 12.151 | 11.596 / 12 / 12.151 |
| 안정화까지 ms | 1355.407 / 1399.554 / 1400.276 | 1361.776 / 1405.289 / 1407.175 |
| 마지막 적용까지 ms | 1366.014 / 1400.118 / 1411.559 | 1368.41 / 1405.613 / 1413.648 |
| 프레임 시간 ms(작업 구간 풀링) | 11.428 / 14.855 / 20.535 | 11.428 / 14.855 / 20.535 |
| 프레임당 청크 작업 ms(풀링) | 6.042 / 9.448 / 15.24 | 6.042 / 9.448 / 15.24 |
| 청크당 근사 ms(전환별 중앙값의 중앙값) 근접/원거리 | 6.225 / 5.961 | 6.211 / 5.722 |
| 청크당 근사 ms(전환별 P95의 P95) 근접/원거리 | 8.25 / 8.553 | 9.462 / 8.43 |
| 미배분 ms/전환 | 4.269 / 5.219 / 5.255 | 0 / 0 / 0 |
| 중복 배분 ms/전환 | 0 / 0 / 0 | 0 / 0 / 0 |

## ON_to_OFF
| 항목 | r2(보정 전) | r2.1(보정 후) |
|---|---|---|
| 생성 요청 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 근접 | 9 / 9 / 9 | 9 / 9 / 9 |
| 적용 원거리 | 135 / 135 / 135 | 135 / 135 / 135 |
| 생성 합계 ms/전환 | 766.854 / 781.087 / 783.132 | 766.854 / 781.087 / 783.132 |
| 적용 합계 ms/전환 | 11.488 / 12.103 / 12.176 | 11.488 / 12.103 / 12.176 |
| 안정화까지 ms | 1349.04 / 1409.643 / 1616.258 | 1356.003 / 1416.239 / 1627.155 |
| 마지막 적용까지 ms | 1352.63 / 1410.37 / 1630.796 | 1358.351 / 1416.782 / 1638.019 |
| 프레임 시간 ms(작업 구간 풀링) | 11.406 / 15.562 / 19.937 | 11.408 / 15.562 / 19.937 |
| 프레임당 청크 작업 ms(풀링) | 6.023 / 9.634 / 14.211 | 6.023 / 9.634 / 14.211 |
| 청크당 근사 ms(전환별 중앙값의 중앙값) 근접/원거리 | 6.073 / 5.907 | 6.122 / 5.736 |
| 청크당 근사 ms(전환별 P95의 P95) 근접/원거리 | 7.359 / 8.608 | 9.03 / 8.435 |
| 미배분 ms/전환 | 4.304 / 5.45 / 5.978 | 0 / 0 / 0 |
| 중복 배분 ms/전환 | 0 / 0 / 0 | 0 / 0 / 0 |

## 보존·미배분
```json
{
 "transitions": 40,
 "legacy": {
  "unallocatedMsTotal": 141.164,
  "perTransitionMedian": 4.283,
  "duplicateMsTotal": 0,
  "totalWorkMs": 31152.129
 },
 "r21": {
  "unallocatedMsTotal": 0,
  "duplicateMsTotal": 0,
  "totalWorkMs": 31152.128
 },
 "maxAbsGenDiffPerTransition": 0,
 "maxAbsApplyDiffPerTransition": 0,
 "maxCarryInMs": 0,
 "legacyMisattributedMsApprox": 19771.724,
 "legacyAllocatableMs": 35815.882
}
```

## 표본 점검
```json
{
 "warmupPhases": 6,
 "warmupCycles": 3,
 "measuredPhases": 40,
 "measuredCyclesPerDirection": {
  "OFF": 20,
  "ON": 20
 },
 "expected": {
  "warmupCycles": 3,
  "measuredCycles": 20
 },
 "finishReason": "completed",
 "hitMax": 0,
 "frameIssues": {
  "gaps": 0,
  "dups": 0,
  "backward": 0
 },
 "phasesWithAllExpected": true,
 "phasesWithWorkMissingFrames": [
  "m22-ON"
 ],
 "phasesWithDurationMissing": [
  "m22-ON"
 ]
}
```

## 이벤트 합계(측정 전환 전체)
```json
{
 "requests": 6624,
 "applies": 6624,
 "keyRemoved_Kminus": 0,
 "keyAdded_Kplus": 0,
 "sigAdded_Splus": 0,
 "hiddenFinishFrames": 0,
 "restartedKeys": 0,
 "multiApplyFrames": 1400,
 "multiKeyFrames": 5196,
 "duplicateAppliesWithinTransition": 0
}
```