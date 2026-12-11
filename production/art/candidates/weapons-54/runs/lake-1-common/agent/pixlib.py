"""Tiny helper to compose 32x32 character grids for sprite-gen --grid (agent drawing aid)."""
import math

W = H = 32
S2 = math.sqrt(2)


class Canvas:
    def __init__(self):
        self.g = [['.'] * W for _ in range(H)]

    def inb(self, x, y):
        return 0 <= x < W and 0 <= y < H

    def set(self, x, y, k):
        if self.inb(x, y):
            self.g[y][x] = k

    def get(self, x, y):
        return self.g[y][x] if self.inb(x, y) else '.'

    def fill(self, pred, k, only=None):
        for y in range(H):
            for x in range(W):
                if pred(x + 0.5, y + 0.5) and (only is None or self.g[y][x] in only):
                    self.g[y][x] = k

    def capsule(self, x0, y0, x1, y1, r, k):
        def pred(px, py):
            vx, vy = x1 - x0, y1 - y0
            L = vx * vx + vy * vy
            t = 0 if L == 0 else max(0, min(1, ((px - x0) * vx + (py - y0) * vy) / L))
            cx, cy = x0 + t * vx, y0 + t * vy
            return (px - cx) ** 2 + (py - cy) ** 2 <= r * r
        self.fill(pred, k)

    def ellipse(self, cx, cy, rx, ry, k):
        self.fill(lambda px, py: ((px - cx) / rx) ** 2 + ((py - cy) / ry) ** 2 <= 1.0, k)

    def line(self, x0, y0, x1, y1, k):
        dx, dy = abs(x1 - x0), -abs(y1 - y0)
        sx = 1 if x0 < x1 else -1
        sy = 1 if y0 < y1 else -1
        err = dx + dy
        while True:
            self.set(x0, y0, k)
            if x0 == x1 and y0 == y1:
                break
            e2 = 2 * err
            if e2 >= dy:
                err += dy
                x0 += sx
            if e2 <= dx:
                err += dx
                y0 += sy

    def snapshot(self):
        return [r[:] for r in self.g]

    def outline(self, fam, ok, against='.'):
        """Pixels of family `fam` touching (4-nbr) any key in `against` become `ok`."""
        snap = self.snapshot()
        for y in range(H):
            for x in range(W):
                if snap[y][x] in fam:
                    for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                        v = snap[ny][nx] if self.inb(nx, ny) else '.'
                        if v in against:
                            self.g[y][x] = ok
                            break

    def shade(self, mid, light, dark, fam):
        """Upper/left edge -> light, lower/right edge -> dark (light from upper-left)."""
        snap = self.snapshot()
        for y in range(H):
            for x in range(W):
                if snap[y][x] != mid:
                    continue
                def edge(nx, ny):
                    v = snap[ny][nx] if self.inb(nx, ny) else '.'
                    return v not in fam
                tl = edge(x, y - 1) or edge(x - 1, y)
                br = edge(x, y + 1) or edge(x + 1, y)
                if tl and not br and light:
                    self.g[y][x] = light
                elif br and not tl and dark:
                    self.g[y][x] = dark

    def rows(self):
        return [''.join(r) for r in self.g]


def write(path, palette, canvas):
    lines = ['PALETTE', '. transparent']
    for k, hx in palette:
        lines.append(f'{k} {hx}')
    lines.append('FRAME sprite')
    lines.extend(canvas.rows())
    lines.append('END')
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        f.write('\n'.join(lines) + '\n')
    used = set(''.join(canvas.rows())) - {'.'}
    keys = {k for k, _ in palette}
    print('unused palette:', sorted(keys - used), 'unknown:', sorted(used - keys))
    print('\n'.join(canvas.rows()))
