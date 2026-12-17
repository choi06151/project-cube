# observation/1 필드 ↔ 원본 경로 대조 (contract-check.js, 실제 파일 열람)

| observation/1 필드 | r1 경로 → 존재/타입 | r2 경로 → 존재/타입 |
|---|---|---|
| face.viewUp (← faceUp) | `faceUp` → 6/6 array[3] | `explorer.faceUp` → 9/9 array[3] |
| seed | `seed` → 6/6 number | `explorer.seed` → 9/9 number |
| slotId (StandingSlotId) | `slot` → 6/6 number | `explorer.slot` → 9/9 number |
| anchor.u | `u` → 6/6 number | `explorer.u` → 9/9 number |
| anchor.v | `v` → 6/6 number | `explorer.v` → 9/9 number |
| anchor.feet | `feet` → 6/6 number | `explorer.feet` → 9/9 number |
| entry.normal (← entryDirection) | `entryDirection` → 0/1  | `entryDirection` → 1/1 array[3] |
| legacyCovered | `covered` → 6/6 boolean | `explorer.covered` → 9/9 boolean |
| inCave | `inCave` → 6/6 boolean | `explorer.inCave` → 9/9 boolean |
| worldCutawayNull | `worldCutawayNull` → 6/6 boolean | `explorer.worldCutawayNull` → 9/9 boolean |
| explorerCutawayNull | `explorerCutawayNull` → 6/6 boolean | `explorer.explorerCutawayNull` → 9/9 boolean |
| collisionMode (collisionLeak) | `collisionMode` → 6/6 boolean | `explorer.collisionMode` → 9/9 boolean |
| generation.gridReference | `gridReference` → 6/6 number | `explorer.gridReference` → 9/9 number |
| snapshotCamera.pos | `camPos` → 6/6 array[3] | `camera.pos` → 9/9 array[3] |
| snapshotCamera.view[16] | 원본 없음 | `camera.view` → 9/9 array[16] |
| snapshotCamera.proj[16] | 원본 없음 | `camera.proj` → 9/9 array[16] |
| snapshotCamera.pixelW | 원본 없음 | `camera.pixelW` → 9/9 number |
| snapshotCamera.screen | `screen` → 6/6 array[2] | `camera.screenW` → 9/9 number |
| timeScale | 원본 없음 | `timeScale` → 9/9 number |
| ready.jobActive | 원본 없음 | `ready.jobActive` → 9/9 boolean |
| ready.pendingList | 원본 없음 | `ready.pendingList` → 9/9 number |
| ready.caveChanged | 원본 없음 | `ready.caveChanged` → 9/9 boolean |
| ready.signatureMinus1 | 원본 없음 | `ready.signatureMinus1` → 9/9 number |
| ready.streamRemaining | 원본 없음 | `ready.streamRemaining` → 9/9 number |
| ready.buildingCave | 원본 없음 | `ready.buildingCave` → 9/9 boolean |
| ready.chunkCount | `chunkCount` → 6/6 number | `ready.chunkCount` → 9/9 number |
| samples[].id | `samples[].id` → 6/6 string | `samples[].id` → 9/9 string |
| samples[].kind | 원본 없음 | `samples[].kind` → 9/9 string |
| samples[].presence (noFloor) | 원본 없음 | `samples[].noFloor` → 4/9 boolean |
| samples[].logic{u,v,h,sunk,surfaceH} | `samples[].u` → 6/6 number | `samples[].logic` → 9/9 object |
| samples[].coords.display (← screen) | `samples[].screen` → 6/6 array[3] | `samples[].display` → 9/9 array[3] |
| samples[].coords.displayH1 (← screenH1) | `samples[].screenH1` → 6/6 array[3] | `samples[].displayH1` → 9/9 array[3] |
| samples[].coords.canonical | `samples[].canonical` → 6/6 array[3] | `samples[].canonical` → 9/9 array[3] |
| samples[].coords.unityWorld | 원본 없음 | `samples[].world` → 9/9 array[3] |
| samples[].coords.viewport | 원본 없음 | `samples[].viewport` → 9/9 array[3] |
| samples[].inFrustum | 원본 없음 | `samples[].inFrustum` → 9/9 boolean |
| samples[].meshDist | 원본 없음 | `samples[].meshDist` → 9/9 number |
| samples[].geomOccluders | 원본 없음 | `samples[].geomOccluders` → 9/9 number |
| chunks[].key | 원본 없음 | `chunks[].key` → 9/9 string |
| chunks[].storedSig | `signatures` → 6/6 object | `chunks[].storedSig` → 9/9 number |
| chunks[].recomputedSig | 원본 없음 | `chunks[].recomputedSig` → 9/9 number |
| chunks[].near (파생) | 원본 없음 | `chunks[].near` → 9/9 number |
| chunks[].passage (파생) | 원본 없음 | `chunks[].passage` → 9/9 number |
| chunks[].vertexCount (← verts) | 원본 없음 | `chunks[].verts` → 9/9 number |
| chunks[].triangleCount (← tris) | 원본 없음 | `chunks[].tris` → 9/9 number |
| chunks[].vhash | 원본 없음 | `chunks[].vhash` → 9/9 number |
| chunks[].fullHash | 원본 없음 | `chunks[].fullHash` → 9/9 string |
| chunks[].materials | 원본 없음 | `chunks[].materials` → 9/9 string |
| chunks[].subMeshCount (← subMeshes) | 원본 없음 | `chunks[].subMeshes` → 9/9 number |
| chunks[].nearByCutaway | 원본 없음 | `chunks[].nearByCutaway` → 9/9 boolean |
| chunks[].rendererEnabled/active | 원본 없음 | `chunks[].rendererEnabled` → 9/9 boolean |
| chunks[].bounds{center,size} | 원본 없음 | `chunks[].boundsCenter` → 9/9 array[3] |
| chunks[].goId/meshId (식별 전용) | 원본 없음 | `chunks[].goId` → 9/9 number |
| chunks[].localToWorld[16] | 원본 없음 | `chunks[].localToWorld` → 0/9  |
| chunks[].subMeshRangesHash | 원본 없음 | `chunks[].subMeshRanges` → 0/9  |
| collisionChunks[] | 원본 없음 | `collisionChunks` → 0/9  |
| capture.ring[].{frame,view,proj,pixelW,pixelH} | 원본 없음 | `entries[].frame` → 9/9 number |
| capture.ring[].view | 원본 없음 | `entries[].view` → 9/9 array[16] |
| capture.imageW/H (overlay.width/height) | 원본 없음 | `width` → 9/9 number |
| capture.overlay.projected[].{px,py,inFrustum} | 원본 없음 | `projected[].px` → 9/9 number |
| capture.pixelOrigin/yAxis (기록) | 원본 없음 | `pixelOrigin` → 0/9  |
| capture.ringEntryLink (기록) | 원본 없음 | `ringFrame` → 0/9  |
| hero.meshNearest | 원본 없음 | `hero.meshNearest` → 9/9 array[3] |

r2 원본에 **없는**(0/N) 필드: chunks[].localToWorld[16], chunks[].subMeshRangesHash, collisionChunks[], capture.pixelOrigin/yAxis (기록), capture.ringEntryLink (기록)

참고(r2 raw 외 위치): 입구 면 법선은 `run.json.entryDirection`=[0,0,-1] (r1은 `review.md` 38행의 `EnterSlot(6,(0,0,-1))` 텍스트 기록, run.json 필드는 없음)
## 해석
- 0/N으로 나온 행은 T0 원본에 **없는** 값이다. 3부 §5.7.1은 이 필드를 `notCollected` 또는 `derived`(근거 기록)로 표시하며 임의 기본값으로 채우지 않는다.
- r1에 없고 r2에 있는 값(카메라 행렬, `ready.*`, `timeScale`)은 r1 쌍 비교에서 비교 불가다.
- r2에도 없는 값: `chunks[].localToWorld`, `chunks[].subMeshRanges`, `collisionChunks`, `pixelOrigin`, `ringFrame`(ring↔PNG 연결), 실제 `face`(derived로 복원). 이 값을 쓰는 검사의 기준선은 변경 전 HEAD에서 신규 수집기로 확보한다.
