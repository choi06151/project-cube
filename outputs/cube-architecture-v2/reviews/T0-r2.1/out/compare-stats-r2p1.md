# r2p1 보정 전(r2)·후(r2.1) 비교

- 표기: 중앙값 / P95 / 최대 (ms, 전환 20회씩; 프레임 풀링 항목은 프레임 수 n)
- 지연 추정: work=1(확정 true), dt=1(확정 true)

## OFF_to_ON
| 항목 | r2(보정 전) | r2.1(보정 후) |
|---|---|---|
| 생성 요청 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 근접 | 9 / 9 / 9 | 9 / 9 / 9 |
| 적용 원거리 | 135 / 135 / 135 | 135 / 135 / 135 |
| 생성 합계 ms/전환 | 760.63 / 776.367 / 778.123 | 760.63 / 776.367 / 778.123 |
| 적용 합계 ms/전환 | 11.651 / 11.909 / 12.13 | 11.651 / 11.909 / 12.13 |
| 안정화까지 ms | 1348.436 / 1412.054 / 1653.487 | 1354.265 / 1418.322 / 1660.314 |
| 마지막 적용까지 ms | 1357.314 / 1412.602 / 1664.451 | 1359.447 / 1418.63 / 1666.461 |
| 프레임 시간 ms(작업 구간 풀링) | 11.474 / 15.863 / 31.086 | 11.474 / 15.863 / 31.086 |
| 프레임당 청크 작업 ms(풀링) | 6.026 / 9.606 / 14.048 | 6.026 / 9.606 / 14.048 |
| 청크당 근사 ms(전환별 중앙값의 중앙값) 근접/원거리 | 6.05 / 5.812 | 6.153 / 5.659 |
| 청크당 근사 ms(전환별 P95의 P95) 근접/원거리 | 7.696 / 8.726 | 8.868 / 8.671 |
| 미배분 ms/전환 | 2.165 / 4.943 / 5.029 | 0 / 0 / 0 |
| 중복 배분 ms/전환 | 0 / 0 / 0 | 0 / 0 / 0 |

## ON_to_OFF
| 항목 | r2(보정 전) | r2.1(보정 후) |
|---|---|---|
| 생성 요청 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 | 144 / 144 / 144 | 144 / 144 / 144 |
| 적용 근접 | 9 / 9 / 9 | 9 / 9 / 9 |
| 적용 원거리 | 135 / 135 / 135 | 135 / 135 / 135 |
| 생성 합계 ms/전환 | 761.016 / 774.963 / 776.037 | 761.016 / 774.963 / 776.037 |
| 적용 합계 ms/전환 | 11.584 / 11.824 / 11.974 | 11.584 / 11.824 / 11.974 |
| 안정화까지 ms | 1344.908 / 1381.83 / 1410.242 | 1351.853 / 1386.806 / 1414.905 |
| 마지막 적용까지 ms | 1354.202 / 1387.827 / 1410.242 | 1355.916 / 1390.588 / 1414.905 |
| 프레임 시간 ms(작업 구간 풀링) | 11.476 / 15.139 / 27.986 | 11.477 / 15.139 / 27.986 |
| 프레임당 청크 작업 ms(풀링) | 6.045 / 9.507 / 13.557 | 6.045 / 9.507 / 13.557 |
| 청크당 근사 ms(전환별 중앙값의 중앙값) 근접/원거리 | 6.107 / 5.772 | 6.13 / 5.64 |
| 청크당 근사 ms(전환별 P95의 P95) 근접/원거리 | 8.064 / 8.534 | 9.209 / 8.341 |
| 미배분 ms/전환 | 2.26 / 4.973 / 5.069 | 0 / 0 / 0 |
| 중복 배분 ms/전환 | 0 / 0 / 0 | 0 / 0 / 0 |

## 보존·미배분
```json
{
 "transitions": 40,
 "legacy": {
  "unallocatedMsTotal": 120.65,
  "perTransitionMedian": 2.206,
  "duplicateMsTotal": 0,
  "totalWorkMs": 30963.84
 },
 "r21": {
  "unallocatedMsTotal": 0,
  "duplicateMsTotal": 0,
  "totalWorkMs": 30963.84
 },
 "maxAbsGenDiffPerTransition": 0,
 "maxAbsApplyDiffPerTransition": 0,
 "maxCarryInMs": 0,
 "legacyMisattributedMsApprox": 19703.268,
 "legacyAllocatableMs": 35649.291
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
 "multiApplyFrames": 1421,
 "multiKeyFrames": 5176,
 "duplicateAppliesWithinTransition": 0
}
```