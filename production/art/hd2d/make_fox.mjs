// Generates a chibi pixel fox (32x28, faces right) as PNG. Pure node, no deps. Deterministic.
import fs from 'node:fs'; import zlib from 'node:zlib';
const OX = 2, W = 34, H = 28, px = Array.from({ length: H }, () => Array(W).fill(null));
const C = { out: [0x4a,0x2a,0x28], o: [0xf4,0x8e,0x42], l: [0xff,0xb8,0x70], s: [0xd0,0x66,0x30], c: [0xff,0xf0,0xdc], cs: [0xe8,0xd0,0xb8],
  paw: [0x6a,0x3a,0x30], eye: [0x2a,0x1a,0x24], hi: [0xff,0xff,0xff], nose: [0x2a,0x18,0x1c], ear: [0xe8,0x8a,0x88] };
const ell = (cx, cy, rx, ry, f) => { for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const dx = (x + .5 - OX - cx) / rx, dy = (y + .5 - cy) / ry; if (dx*dx + dy*dy <= 1) f(x, y, dx, dy); } };
const setRaw = (x, y, c) => { if (x >= 0 && x < W && y >= 0 && y < H) px[y][x] = c; };
const set = (x, y, c) => setRaw(x + OX, y, c);
const tri = (a, b, c, col) => { for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const p = [x + .5 - OX, y + .5];
  const s = (p1, p2, p3) => (p1[0]-p3[0])*(p2[1]-p3[1]) - (p2[0]-p3[0])*(p1[1]-p3[1]);
  const d1 = s(p, a, b), d2 = s(p, b, c), d3 = s(p, c, a); if (!((d1<0||d2<0||d3<0) && (d1>0||d2>0||d3>0))) setRaw(x, y, col); } };
// far legs (darker), then tail, body, near legs, head
for (const lx of [9, 17]) for (let y = 21; y < 26; y++) for (let x = lx; x < lx + 2; x++) set(x, y, y >= 24 ? C.paw : C.s);
// tail: thick curved stroke sweeping up-left, cream tip
const tail = [[8,18,3],[6,17,3.6],[4,15,4],[3,12,4.2],[3.5,9,3.6],[5,6.5,2.8]];
for (const [tx, ty, r] of tail) ell(tx, ty, r, r, (x, y, dx, dy) => setRaw(x, y, dy < -0.2 ? C.l : dy > 0.5 ? C.s : C.o));
ell(5, 6.2, 2.4, 2.4, (x, y) => setRaw(x, y, C.c));
// body
ell(14, 18, 8.5, 5, (x, y, dx, dy) => setRaw(x, y, dy > 0.45 ? C.c : dy < -0.45 ? C.l : C.o));
// near legs
for (const lx of [11, 19]) for (let y = 21; y < 26; y++) for (let x = lx; x < lx + 2; x++) set(x, y, y >= 24 ? C.paw : (x === lx ? C.o : C.s));
// ears (behind head top)
tri([17.5, 8], [18.5, 1], [22, 6.5], C.o); tri([22, 6.5], [25.5, 1], [26.5, 8.5], C.o);
tri([18.8, 6.8], [19, 3.2], [21, 6.4], C.ear); tri([23, 6.4], [25, 3.2], [25.6, 7.2], C.ear);
// head
ell(22.5, 13, 7.2, 6, (x, y, dx, dy) => setRaw(x, y, dy < -0.5 ? C.l : dy > 0.55 ? C.c : C.o));
ell(27.5, 15, 3.6, 2.6, (x, y) => setRaw(x, y, C.c));      // muzzle
ell(20, 17, 3.5, 2.4, (x, y) => setRaw(x, y, C.c));        // cheek fluff
set(31, 14, C.nose); set(30, 14, C.nose);               // nose
set(25, 12, C.eye); set(25, 13, C.eye); set(26, 12, C.eye); set(26, 13, C.eye); set(25, 12, C.hi);   // eye + glint
set(22, 11, C.s); set(23, 11, C.s);                     // brow tint
// outline: transparent px 4-adjacent to filled
const filled = (x, y) => y >= 0 && y < H && x >= 0 && x < W && px[y][x];
const outl = [];
for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (!px[y][x] && (filled(x-1,y)||filled(x+1,y)||filled(x,y-1)||filled(x,y+1))) outl.push([x, y]);
for (const [x, y] of outl) px[y][x] = C.out;
// PNG encode (RGBA)
const raw = Buffer.alloc((W * 4 + 1) * H);
for (let y = 0; y < H; y++) { raw[y * (W*4+1)] = 0; for (let x = 0; x < W; x++) { const p = px[y][x], o = y*(W*4+1)+1+x*4; if (p) { raw[o]=p[0]; raw[o+1]=p[1]; raw[o+2]=p[2]; raw[o+3]=255; } } }
const crcT = Array.from({ length: 256 }, (_, n) => { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; return c >>> 0; });
const crc = (b) => { let c = 0xffffffff; for (const v of b) c = crcT[(c ^ v) & 255] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; };
const chunk = (t, d) => { const l = Buffer.alloc(4); l.writeUInt32BE(d.length); const td = Buffer.concat([Buffer.from(t), d]); const c = Buffer.alloc(4); c.writeUInt32BE(crc(td)); return Buffer.concat([l, td, c]); };
const ihdr = Buffer.alloc(13); ihdr.writeUInt32BE(W, 0); ihdr.writeUInt32BE(H, 4); ihdr[8] = 8; ihdr[9] = 6;
const png = Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]), chunk('IHDR', ihdr), chunk('IDAT', zlib.deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]);
fs.writeFileSync(process.argv[2] ?? 'fox.png', png);
// 10x preview on a pastel ground for eyeballing
const S = 10, PW = W * S, PH = H * S, rr = Buffer.alloc((PW * 4 + 1) * PH);
for (let y = 0; y < PH; y++) { rr[y * (PW*4+1)] = 0; for (let x = 0; x < PW; x++) { const p = px[(y/S)|0][(x/S)|0] ?? [0xc8,0xe6,0xb0], o = y*(PW*4+1)+1+x*4; rr[o]=p[0]; rr[o+1]=p[1]; rr[o+2]=p[2]; rr[o+3]=255; } }
const ih2 = Buffer.alloc(13); ih2.writeUInt32BE(PW, 0); ih2.writeUInt32BE(PH, 4); ih2[8] = 8; ih2[9] = 6;
fs.writeFileSync('fox_preview.png', Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]), chunk('IHDR', ih2), chunk('IDAT', zlib.deflateSync(rr)), chunk('IEND', Buffer.alloc(0))]));
console.log('fox.png', W, H);
