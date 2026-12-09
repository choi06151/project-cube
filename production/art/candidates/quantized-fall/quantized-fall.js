import { Rng, fit, clamp, ease, mix, sparkle, WHITE, READY } from "../../core/index.js";
import { bodyOf } from "../spawn/_lib.js";

export const meta = {
  name: "Quantized burst",
  desc: "A sharp hit pops the body into square pixel chunks that blast away from the impact side, drift outward, and fade in flight.",
  tags: ["cube", "death", "impact", "pixel", "burst", "one-shot"],
  size: [320, 224],
  origin: [160, 132],
  duration: 1.5,
  loop: false,
  fps: 30,
  bg: "ground",
  actor: 2,
  options: {
    palette: ["#25272b", "#45494e", "#686e73", "#90969a", "#b5b6b2", "#d4d0c7", "#ffffff"],
    seed: 7,
    hitSide: 1,
  },
};

const SNAP = 0.055;
const BURST = 0.12;
const BURST_SPREAD = 0.04;
const FADE_START = 0.14;
const FADE_DURATION = 0.65;
const GRID = 3;

export const act = {
  onBody: true,
  follow: 0,
  poses: [
    [-0.16, READY],
    [0.02, { turn: 0.6, crouch: 1, lean: -2, fx: -8, fy: -23, bx: 8, by: -24 }],
    [0.12, { turn: 0.8, crouch: 2, lean: -5, hy: 1, fx: -10, fy: -19, bx: 8, by: -23 }],
    [1.5, { turn: 0.8, crouch: 2, lean: -5, hy: 1, fx: -10, fy: -19, bx: 8, by: -23 }],
  ],
  hits: [{ t: BURST, stop: 0.02, shake: 0.08, amp: 2 }],
};

export const actorAlpha = () => 0;

export function create(o) {
  const C = fit(o.palette, 7), R = new Rng(o.seed), body = bodyOf(o.actor, C);
  const cells = new Map(), hitSide = o.hitSide < 0 ? -1 : 1;
  const hitX = body.x + body.w / 2 + hitSide * body.w * 0.4;
  const hitY = body.y + body.h * 0.48;
  for (const px of body.list) {
    const gx = Math.floor(px.mx / GRID), gy = Math.floor(px.my / GRID), key = `${gx},${gy}`;
    if (!cells.has(key)) cells.set(key, { gx, gy, colors: [], count: 0 });
    const cell = cells.get(key);
    cell.colors.push(px.c);
    cell.count++;
  }

  const chunks = [...cells.values()].map((cell) => {
    let color = cell.colors[0];
    for (let i = 1; i < cell.colors.length; i++) color = mix(color, cell.colors[i], 1 / (i + 1));
    const x = body.x + cell.gx * GRID, y = body.y + cell.gy * GRID;
    const dx = x + GRID / 2 - hitX, dy = y + GRID / 2 - hitY;
    return {
      x,
      y,
      color,
      delay: R.range(0, BURST_SPREAD),
      vx: clamp(-hitSide * R.range(48, 128) + dx * 1.3 + R.range(-36, 36), -150, 150),
      vy: dy * 1.4 + R.range(-80, 50),
      released: false,
      size: cell.count > 5 ? 3 : 2,
    };
  });

  let t = 0;
  return {
    update(dt) {
      const previous = t;
      t += dt;
      for (const chunk of chunks) {
        const releaseAt = BURST + chunk.delay;
        if (!chunk.released && previous < releaseAt && t >= releaseAt) chunk.released = true;
        if (!chunk.released) continue;
        chunk.vy += 14 * dt;
        chunk.x += chunk.vx * dt;
        chunk.y += chunk.vy * dt;
        chunk.vx *= Math.max(0, 1 - 0.24 * dt);
        chunk.vy *= Math.max(0, 1 - 0.12 * dt);
      }
    },
    drawBack(p) {
      const pop = clamp((t - BURST) / 0.18);
      if (t >= BURST && t < BURST + 0.18) {
        const radius = 2 + ease.outCubic(pop) * 17;
        p.ring(hitX, hitY, radius, 1.2, C[5], 1 - pop);
        p.glow(hitX, hitY, 24 * (1 - pop), C[4], 0.48 * (1 - pop));
      }
    },
    draw(p) {
      if (t < SNAP) {
        for (const px of body.list) {
          if (px.edge) p.px(px.x, px.y, WHITE, 0.45);
        }
      }
      const snap = ease.outCubic(clamp((t - SNAP) / 0.065));
      const flash = t >= BURST && t < BURST + 0.045;
      for (const chunk of chunks) {
        const releaseAt = BURST + chunk.delay;
        if (!chunk.released) {
          const color = flash ? WHITE : mix(chunk.color, C[5], snap * 0.2);
          p.rect(chunk.x, chunk.y, GRID, GRID, C[0]);
          p.rect(chunk.x + 1, chunk.y + 1, GRID - 1, GRID - 1, color);
          if ((chunk.y + chunk.x) % 2 === 0) p.px(chunk.x + 1, chunk.y + 1, C[6], snap);
          continue;
        }
        const age = Math.max(0, t - releaseAt);
        const alpha = 1 - ease.inOutSine(clamp((age - FADE_START) / FADE_DURATION));
        if (alpha <= 0.005) continue;
        const color = age < 0.07 ? WHITE : chunk.color;
        p.rect(Math.round(chunk.x), Math.round(chunk.y), chunk.size, chunk.size, color, alpha);
        p.px(Math.round(chunk.x), Math.round(chunk.y), C[6], 0.45 * alpha);
      }
      if (t >= BURST && t < BURST + 0.08) {
        const pop = (t - BURST) / 0.08;
        sparkle(p, hitX, hitY, 8 * (1 - pop), WHITE, C[5], 0.65 * (1 - pop));
      }
    },
  };
}
