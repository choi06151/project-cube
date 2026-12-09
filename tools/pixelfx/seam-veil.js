// Project CUBE seam veil: soft columns of white light rising from deep inside a groove, with no hard edge anywhere.
import { Rng, TAU, fit } from "../../core/index.js";

export const meta = { name: "Seam veil", desc: "Soft pillars of white light welling up from deep below and fading into the air.",
  tags: ["ui", "grid", "marker"], size: [96, 40], origin: [48, 39], duration: 2, loop: true, fps: 12, bg: "dark",
  options: { palette: ["#5a6c94", "#93a9d4", "#c2d6ff", "#e4efff", "#f6faff", "#ffffff"], seed: 11 } };

export function draw(p, t, o) {
  const C = fit(o.palette, 6), phase = (t / meta.duration) % 1, R = new Rng(o.seed);
  let x = -48;
  while (x < 48) {
    const w = Math.floor(R.range(2, 6)), strength = R.range(0.45, 1), top = R.range(24, 39), shift = R.range(0, 1);
    const pulse = 0.75 + 0.25 * Math.sin(TAU * (phase + shift));
    for (let dx = 0; dx < w && x + dx < 48; dx++) {
      for (let h = 0; h < 40; h++) {
        const u = Math.max(0, 1 - h / (top * (0.85 + 0.15 * pulse)));
        p.blend(x + dx, -h, u > 0.55 ? C[5] : u > 0.25 ? C[4] : C[2], Math.min(1, u * 1.25) * strength * 0.8);
      }
    }
    x += w;
  }
}
