# T0 r2 표본·noFloor·오버레이 집계 (t0-sample-analysis.js)
| 상태 | ID 수 | 고유 ID | noFloor | 좌표(display) 수 | 오버레이 좌표 | 오버레이 id=좌표 id |
|---|---|---|---|---|---|---|
| A-entrance-natural | 51 | 51 | 0 | 51 | 51 | true |
| B0-natural-on | 51 | 51 | 0 | 51 | 51 | true |
| B1-off | 51 | 51 | 0 | 51 | 51 | true |
| B2-on | 51 | 51 | 0 | 51 | 51 | true |
| B3-off | 51 | 51 | 0 | 51 | 51 | true |
| C0-natural-on | 51 | 51 | 5 | 46 | 46 | true |
| C1-off | 51 | 51 | 5 | 46 | 46 | true |
| C2-on | 51 | 51 | 5 | 46 | 46 | true |
| C3-off | 51 | 51 | 5 | 46 | 46 | true |

합계: noFloor 20, 좌표 439, 오버레이 좌표 439; 9상태 ID 순서 동일 집합 수 1
v1(r2 수집기, r1 위치) 5상태: ID 51,51,51,51,51, noFloor 0,0,0,0,0, 좌표 51,51,51,51,51

noFloor id (C 상태): ["cave-2_2","cave0_2","cave2_-2","cave2_0","cave2_2"]

## 오버레이 좌표 재계산
| 상태 | 크기 | 개수 | 반올림 일치 | ±0.05 이내 | 최대 dx | 최대 dy | inFrustum 불일치 | py=상단원점식 | py=하단원점식 |
|---|---|---|---|---|---|---|---|---|---|
| A-entrance-natural | 1280x720 | 51 | 51 | 51 | 4.92e-2 | 4.79e-2 | 0 | 51 | 0 |
| B0-natural-on | 1280x720 | 51 | 51 | 51 | 4.98e-2 | 4.96e-2 | 0 | 51 | 0 |
| B1-off | 1280x720 | 51 | 51 | 51 | 4.98e-2 | 4.96e-2 | 0 | 51 | 0 |
| B2-on | 1280x720 | 51 | 51 | 51 | 4.98e-2 | 4.96e-2 | 0 | 51 | 0 |
| B3-off | 1280x720 | 51 | 51 | 51 | 4.98e-2 | 4.96e-2 | 0 | 51 | 0 |
| C0-natural-on | 1280x720 | 46 | 46 | 46 | 4.90e-2 | 4.99e-2 | 0 | 46 | 0 |
| C1-off | 1280x720 | 46 | 46 | 46 | 4.90e-2 | 4.99e-2 | 0 | 46 | 0 |
| C2-on | 1280x720 | 46 | 46 | 46 | 4.90e-2 | 4.99e-2 | 0 | 46 | 0 |
| C3-off | 1280x720 | 46 | 46 | 46 | 4.90e-2 | 4.99e-2 | 0 | 46 | 0 |

요약: {"overlayCoordsTotal":439,"exactRoundMatch":439,"within005":439,"mismatchBeyond005":0,"maxDx":0.049774169921875,"maxDy":0.04988212585448082,"inFrustumMismatch":0}

faceUp 서로 다른 값(r2 raw before/after): {"[0,1.0000001192092896,1.1920928955078125e-7]":28}
faceUp 서로 다른 값(r1 sample): {"[0,1.00000012,1.1920929e-7]":6}

청크 필드: key, storedSig, recomputedSig, near, passage, nearByCutaway, goId, meshId, verts, tris, vhash, fullHash, materials, subMeshes, rendererEnabled, active, boundsCenter, boundsSize; 청크 144, 메시 없는 청크 0; subMeshes 값 [4,3,5,6,8,9,14,11,12,13,10,19,18,7,26,21,23,15,16,32,30,27,17]; materials 예 CUBE/Comparison/VoxelDioramaGraytail|CUBE/Comparison/VoxelDioramaGraytail|CUBE/Comparison/VoxelDioramaGraytail|CUBE/Comparison/VoxelDioramaGraytail
near 분포 {"1":135,"2":9} passage 분포 {"0":127,"2755445":1,"3438397":1,"6812867":1,"9555069":1,"9736383":1,"11680899":1,"17324207":1,"17910341":1,"17942773":1,"20214853":1,"23537693":1,"23948459":1,"26066169":1,"26551109":1,"31049779":1,"32018013":1,"32850397":1}
상태 쌍 교차 청크 비교: {"chunkPairsCompared":4704,"bothEqual":4444,"vhashEqualFullDifferent":0,"vhashDifferentFullEqual":0,"bothDifferent":260}; 같은 상태 안 vhash 충돌 그룹 0
직렬화(r1 vs r2 수집기, 같은 B 위치): {"camPosDoubleEqual":0,"camPosFloat32Equal":0,"camPosN":3,"faceUpDoubleEqual":1,"faceUpFloat32Equal":3,"faceUpN":3,"focusDoubleEqual":1,"focusFloat32Equal":3,"focusN":3,"example":{"r1FaceUp":[0,1.00000012,1.1920929e-7],"r2FaceUp":[0,1.0000001192092896,1.1920928955078125e-7],"r1CamPos":[-242.423981,561.962341,273.076141],"r2CamPos":[-242.4239501953125,561.9622802734375,273.0762023925781]},"sampleScreenVsDisplay":{"components":75,"doubleEqual":75,"float32Equal":75,"idsCommon":25}}
r1 표본 구조: {"a-off-settled":{"samples":25,"uniqueIds":25,"noFloor":0,"signatures":"object","chunkCount":144,"faceUp":[0,1.00000012,1.1920929e-7],"sampleFields":["id","u","v","h","screen","screenH1","canonical","sunk"]},"a-off-switch":{"samples":25,"uniqueIds":25,"noFloor":0,"signatures":"object","chunkCount":144,"faceUp":[0,1.00000012,1.1920929e-7],"sampleFields":["id","u","v","h","screen","screenH1","canonical","sunk"]},"b-on-settled":{"samples":25,"uniqueIds":25,"noFloor":0,"signatures":"object","chunkCount":144,"faceUp":[0,1.00000012,1.1920929e-7],"sampleFields":["id","u","v","h","screen","screenH1","canonical","sunk"]},"b-on-switch":{"samples":25,"uniqueIds":25,"noFloor":0,"signatures":"object","chunkCount":144,"faceUp":[0,1.00000012,1.1920929e-7],"sampleFields":["id","u","v","h","screen","screenH1","canonical","sunk"]},"c-off-settled":{"samples":25,"uniqueIds":25,"noFloor":0,"signatures":"object","chunkCount":144,"faceUp":[0,1.00000012,1.1920929e-7],"sampleFields":["id","u","v","h","screen","screenH1","canonical","sunk"]},"c-off-switch":{"samples":25,"uniqueIds":25,"noFloor":0,"signatures":"object","chunkCount":144,"faceUp":[0,1.00000012,1.1920929e-7],"sampleFields":["id","u","v","h","screen","screenH1","canonical","sunk"]}}