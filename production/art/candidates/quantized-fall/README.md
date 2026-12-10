# Quantized Burst — VFX candidate

Status: visual candidate, not adopted or connected to the game.

At impact the body pops into outlined square pixels. The chunks keep their square shape, scatter away from the hit side, fall under gravity, stop when they touch the floor, and fade in place after a brief rest. The preview defaults to `hitSide: 1` (hit from the right, fragments fly left); set it to `-1` for the reverse direction. The preview uses PixelFX's stock silhouette. Fragment RGB is ignored: all occupied grid cells use one fixed neutral gray, and all fragments use the same 3 px size. In the game, the shared `PixelDisintegration` samples each enemy's alpha silhouette for placement while applying a fixed provisional gray palette and common timing/physics values. The effect is already used by the sprite-sheet and voxel slime appearances; future enemy appearances should call the same shared class.

Files:
- `quantized-fall.js` — editable PixelFX source
- `quantized-fall.png` and `quantized-fall.json` — 48-frame sprite sheet and frame metadata
- `anim.gif` — animation preview
- `contact.png` — rendered frame contact sheet
- `act-contact.png` — consecutive character pose and effect timing frames
- `act-preview.mp4` — animated pose and effect timing preview

Verification: `node ..\pixelfx\tools\check.mjs cube/quantized-fall` passed (1 effect, 0 warnings). The contact sheet was opened and reviewed. Unity import, in-game scale, and the appearance on the project's slime/enemy sprites are unverified.


## Integration note

The candidate's hit-side burst is still a visual reference and is not wired into the game. The in-game shared effect currently standardizes fragment color and keeps the existing release, landing, rest, and fade behavior. To add an enemy later, prepare a silhouette bitmap (transparent pixels preserved), then call `PixelDisintegration.Begin` from its appearance on death and `Render` while the death phase advances. Keep `blockPixels / pixelsPerUnit` equivalent to the existing 1/14 world-unit fragments. Candidate burst direction and exact timing need a separate visual pass before adoption.
