# Signature environment models: meadow tree and volcanic basalt pillar (2026-12-11)

All sizes and colors are `PROVISIONAL (not final)`. Collision is the existing trunk box (4×4 blocks) unchanged: `repro/collision-sample.cs` gives the same collision hash `792DC7D5` and ground hash `BD1D3824` with the new shapes on and off (around the tree).
Before/after are the same paused frame with only `SetShapedLandmarks(false/true)` toggled (`repro/6-landmarks*.cs`).

## Capture setup
- Meadow: seed 12345, top face assigned meadow (`repro/1-enter-ref.cs`), tree at face coordinates (268,2080). Character to the right of the trunk (275,2078) and behind the tree (270,2088).
- Volcano: seed 12345, top face assigned volcano (`repro/1-enter-volcano-ref.cs`, Snow↔Volcano candidate order swapped), seen from the start position (401,1984), framing B (pitch 30, yaw 45, half-height 10.7).
  Seed 9 (natural +Y volcano) kills the character within about 3 seconds at the start spot, so it wasn't used. The pillar-adjacent spot lands in a lava groove or cave entrance (cutaway view), so the volcano comparison uses the hero at the start position with the pillars at mid and far distance in the same frame.

## Files
| File | Contents |
|---|---|
| `03-tree-beside-before/after`, `compare-tree-beside` | Framing E, character standing right next to the trunk (left = before) |
| `03-tree-wide-before/after`, `compare-tree-wide` | Framing B (wide), whole tree (top = before) |
| `04-behind-tree-fade(-before)`, `compare-behind-tree-x2` | Character behind the tree: whole-tree translucency (left = old shape) |
| `06-pillar-wide-before/after`, `compare-pillar-wide`, `compare-pillar-near-x2`, `compare-pillar-far-x3` | Volcano, same frame (top/left = before) |

## Assessment from the captures
- Tree: the trunk base flares out and five roots reach 3.4–5.2 blocks out with their ends sinking into the ground. The crown splits into four masses of different size and height (high main, low left, small right, back), so the outline is no longer one round blob. The trunk is about 3–4 times the character's height (unchanged).
- Roots vs vegetation underneath: small plants are kept off within reach of the roots, and the two base tufts only go in the gaps between roots. Roots are light bark-colored, so they read against the shade soil.
- Fade: walking behind the tree, the existing whole-tree translucency applies (tree alpha 0.30, trunk mesh and leaves together). The first version stacked 26 leaves so the 0.3 alpha piled up and hid the character. Cut to about 15 leaves (3–4 per mass), the character's faint silhouette shows through as with the old tree. That the silhouette is only faint is the same as before (existing alpha value).
- Basalt pillar: a bundle of four columns with differing heights (main column, about 60%, about 40%, a low stump), light top caps that set the heights apart, a broken top where the high half and the low half meet, and debris fallen at the base. The glow is placed only where the rock splits: the broken face, a crack on the lower step, and a vertical crack on the front face (it shows as a glowing line on the far pillar).
- Shortcomings: on the near pillar in the volcano capture, the crack lands under the HUD and is not visible. Debris is small (0.5–1.1 blocks) and reads only at close range. Comparing the character right next to the pillar is unverified (see above).
