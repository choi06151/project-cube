# Meadow low ledges: grass / soil / stone segments (2026-12-11)

All values and colors are `PROVISIONAL (not final)`. Height, collision, and jump detection are unchanged (`repro/collision-sample.cs`: same collision hash `3473F99F` and ground hash `BD1D3824` with segments on and off).

## Reference capture
Same seed, position, and camera as the previous task (`../20261211-meadow-places/README.md`): seed 12345, +Y face (top face assigned meadow only for this capture session), hero face coordinates (272, 2063), framing E.
"Before" means the current working copy (with the meadow places vegetation and material applied); the same paused frame with only the ledge segments turned off (`repro/6-ledges-off.cs`).

## Files
| File | Contents |
|---|---|
| `01-before-A/B`, `02-after-A/B` | Before/after in the reference framing (A = default material, B = candidate material) |
| `compare-*-before-top-after-bottom`, `compare-B-ledge-crop` | Top = before, bottom = after / x1.5 crop of the ledge |
| `03-beside-below`, `04-beside-on-tread`, `beside-crop-x2` | Character against the ledge foot / standing on the middle step of the ledge |
| `05-cliff-before/after` | Seed 16, a tall slope where several tiers stack (around 20 blocks) |

## Assessment from the captures
- The long uniform dark lines become stretches of grass overhang, exposed soil, and embedded stones, each 2–6 world units long. The difference stays visible at play distance.
- Light tops vs dark walls remain: the step faces keep the grass color and only the walls change.
- Stepping surface: the flat ground at the ledge foot gets no soil color (`TreadWeight` = 0), so the place to land reads as before. With the character on the middle step, the three steps still read.
- Tall slope: variation drops to 35% and walls get darker (`Variety`) so the same pattern doesn't repeat tier after tier. Repetition remains in the stripe direction (the layered slope itself is the cause).
- Shortcomings: embedded stone texture is drawn on walls only (on the steps it looked like pickup drops, so it was removed). The ledge stones (3D) are gray and can resemble the existing small rocks at the ledge foot.

## Cost
Chunk generation 9.26 → 9.04 ms (with cache), 9.71 ms on first computation (editor, average of 49 chunks, `repro/chunk-cost-ledges.cs`).
