// Project CUBE start marker, floor part: a frameless pool of light that breathes softly.
import { TAU, fit } from "../../core/index.js";

export const meta = { name: "Start grid floor", desc: "A frameless pool of light, seen from above.",
  tags: ["ui", "grid", "marker"], size: [96, 96], origin: [48, 48], duration: 2, loop: true, fps: 12, bg: "dark",
  options: { palette: ["#5a6c94", "#93a9d4", "#c2d6ff", "#e4efff", "#f6faff", "#ffffff"], seed: 1 } };

const SIZE = 96;

export function draw(p, t, o) {
  const C = fit(o.palette, 6), w = 0.5 + 0.5 * Math.sin(TAU * (t / meta.duration));
  for (let y = 0; y < SIZE; y++) {
    for (let x = 0; x < SIZE; x++) {
      // no frame: a soft pool of light that dies out towards the edge
      const r = Math.max(Math.abs(x - SIZE / 2 + 0.5), Math.abs(y - SIZE / 2 + 0.5)) / (SIZE / 2);
      const c = C[5], a = (1 - r * r) * (0.35 + 0.15 * w);
      p.blend(x - SIZE / 2, y - SIZE / 2, c, a);
    }
  }
}
