# Quantized Burst — VFX candidate

Status: visual candidate, not adopted or connected to the game.

At impact the body pops into outlined square pixels. The chunks keep their square shape, scatter away from the hit side, fall under gravity, stop when they touch the floor, and fade in place after a brief rest. The preview defaults to `hitSide: 1` (hit from the right, fragments fly left); set it to `-1` for the reverse direction. It uses PixelFX's stock character and is not yet adapted to the game's enemies.

Files:
- `quantized-fall.js` — editable PixelFX source
- `quantized-fall.png` and `quantized-fall.json` — 48-frame sprite sheet and frame metadata
- `anim.gif` — animation preview
- `contact.png` — rendered frame contact sheet
- `act-contact.png` — consecutive character pose and effect timing frames
- `act-preview.mp4` — animated pose and effect timing preview

Verification: `node ..\pixelfx\tools\check.mjs cube/quantized-fall` passed (1 effect, 0 warnings). The contact sheet was opened and reviewed. Unity import, in-game scale, and the appearance on the project's slime/enemy sprites are unverified.
