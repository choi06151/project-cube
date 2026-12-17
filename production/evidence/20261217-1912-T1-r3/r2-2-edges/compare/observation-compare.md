# 전/후 화면 수집기 관찰 비교(edgeHigh·edgeLow·cornerLL)

| 위치 | 청크 수 전→후 | 청크 불일치(vhash·fullHash·verts·tris·localToWorld·subMeshRangesHash) | 표본 수 | 표본 좌표 불일치(logic·canonical·display·world) | 표본 viewport 최대차 | 소품 수 전→후 | 소품 pos 불일치 | 소품 viewport 최대차 | 카메라 동일 |
|---|---|---|---|---|---|---|---|---|---|
| edgeHigh | 84→84 | 0 | 45/45 | 0 | 2.289e-5 (36쌍) | 17→17 | 0 | 2.289e-5 | 다름(최대 수치차 3.05e-5) |
| edgeLow | 72→72 | 0 | 45/45 | feet.logic | 9.155e-5 (36쌍) | 24→24 | 0 | 3.929e-4 | 다름(최대 수치차 1.53e-4) |
| cornerLL | 36→36 | 0 | 41/41 | feet.logic, feet.display, feet.world, feet.displayH1, feet.worldH1 | 3.562e-1 (32쌍) | 17→17 | 0 | 1.221e-4 | 다름(최대 수치차 3.05e-5) |
