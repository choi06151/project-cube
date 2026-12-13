"""적 완성형 도트 공용 도구(송곳니 늑대 시안 5에서 뽑아냄).
1) 부위 글자 격자를 칠하고(줄 구간·다각형·타원·굵은 선) 2) 부위 안에서 위·왼쪽 빛으로 명암을 매기고
3) 앞 부위와 맞닿은 뒤 부위를 짙게, 바깥을 외곽선으로 두른 뒤 4) 세부를 픽셀로 찍는다.
모션은 그림을 부위 묶음으로 나눠 옮기고 다리를 늘이거나 줄여 만든다(Rig)."""
import math
import os
from PIL import Image

PAD = 8


def hexc(h):
    h = h.lstrip('#')
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


def ramp(*hexes):
    return [hexc(c) for c in hexes]


class Canvas:
    """부위 글자 격자."""

    def __init__(self, w, h):
        self.W, self.H = w, h
        self.grid = [[None] * w for _ in range(h)]

    def set(self, x, y, ch):
        if 0 <= x < self.W and 0 <= y < self.H:
            self.grid[y][x] = ch

    def runs(self, table):
        for y, spans in table.items():
            for a, b, ch in spans:
                for x in range(a, b + 1):
                    self.set(x, y, ch)

    def poly(self, pts, ch):
        n = len(pts)
        for y in range(self.H):
            for x in range(self.W):
                px, py = x + 0.5, y + 0.5
                inside = False
                j = n - 1
                for i in range(n):
                    xi, yi = pts[i]
                    xj, yj = pts[j]
                    if (yi > py) != (yj > py) and px < (xj - xi) * (py - yi) / (yj - yi) + xi:
                        inside = not inside
                    j = i
                if inside:
                    self.grid[y][x] = ch

    def ellipse(self, cx, cy, rx, ry, ch):
        for y in range(self.H):
            for x in range(self.W):
                if ((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2 <= 1:
                    self.grid[y][x] = ch

    def line(self, pts, ch, width=1.0):
        """굵기 width 의 꺾은선(뿔·가지·꼬리처럼 가는 부위)."""
        r = width / 2
        for y in range(self.H):
            for x in range(self.W):
                px, py = x + 0.5, y + 0.5
                for i in range(len(pts) - 1):
                    (ax, ay), (bx, by) = pts[i], pts[i + 1]
                    vx, vy = bx - ax, by - ay
                    l2 = vx * vx + vy * vy or 1
                    t = max(0, min(1, ((px - ax) * vx + (py - ay) * vy) / l2))
                    if math.hypot(px - (ax + vx * t), py - (ay + vy * t)) <= r:
                        self.grid[y][x] = ch
                        break


def render(canvas, ramps, z, outline, flat=(), bias=None):
    """명암·접촉 그늘·외곽선. flat 의 글자는 명암 없이 ramps[ch][2] 로 칠한다. bias[ch] 는 어둡게(+) 밝게(-)."""
    W, H, grid = canvas.W, canvas.H, canvas.grid
    bias = bias or {}

    def same(x, y, ch):
        return 0 <= x < W and 0 <= y < H and grid[y][x] == ch

    def dist(x, y, dx, dy, ch):
        n = 0
        while same(x + dx * (n + 1), y + dy * (n + 1), ch):
            n += 1
        return n

    img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    px = img.load()
    level = [[0] * W for _ in range(H)]
    for y in range(H):
        for x in range(W):
            ch = grid[y][x]
            if ch is None:
                continue
            if ch in flat:
                level[y][x] = 2
                px[x, y] = ramps[ch][2]
                continue
            du, dd = dist(x, y, 0, -1, ch), dist(x, y, 0, 1, ch)
            dl, dr = dist(x, y, -1, 0, ch), dist(x, y, 1, 0, ch)
            c = 0.72 * du / max(1, du + dd) + 0.28 * dl / max(1, dl + dr) + bias.get(ch, 0.0)
            lv = 4 if c < 0.14 else 3 if c < 0.34 else 2 if c < 0.6 else 1 if c < 0.84 else 0
            level[y][x] = lv
            px[x, y] = ramps[ch][lv]
    for y in range(H):
        for x in range(W):
            ch = grid[y][x]
            if ch is None or ch in flat:
                continue
            for dx, dy in ((0, -1), (1, 0), (-1, 0)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < W and 0 <= ny < H and grid[ny][nx] and z[grid[ny][nx]] > z[ch] and grid[ny][nx] not in flat:
                    px[x, y] = ramps[ch][max(0, level[y][x] - 2)]
                    break

    def filled(x, y):
        return 0 <= x < W and 0 <= y < H and grid[y][x] is not None

    for y in range(H):
        for x in range(W):
            if filled(x, y) and any(not filled(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                px[x, y] = outline
    return img


class Pen:
    """세부 찍기."""

    def __init__(self, img):
        self.img = img
        self.px = img.load()

    def p(self, x, y, c):
        if 0 <= x < self.img.width and 0 <= y < self.img.height:
            self.px[x, y] = c

    def stamp(self, x0, y0, rows, pal):
        for gy, row in enumerate(rows):
            for gx, ch in enumerate(row):
                if ch != '.':
                    self.p(x0 + gx, y0 + gy, pal[ch])


class Rig:
    """그림을 부위 묶음으로 나눠 자세를 만든다.
    group_of(ch, x, y) -> 묶음 이름. legs: {이름: 윗줄}. attach: {묶음: 몸에 붙은 x}. ground: 발 끝 줄."""

    def __init__(self, img, grid, group_of, order, legs, attach, ground, tilt_center, tilt_span, fill):
        self.img, self.grid = img, grid
        self.W, self.H = img.size
        self.order, self.legs, self.attach = order, legs, attach
        self.ground, self.tc, self.ts, self.fill = ground, tilt_center, tilt_span, fill
        bp = img.load()
        cells = [(x, y) for y in range(self.H) for x in range(self.W) if grid[y][x]]
        self.layers = {k: {} for k in order}
        for y in range(self.H):
            for x in range(self.W):
                if bp[x, y][3] == 0:
                    continue
                if grid[y][x]:
                    gx, gy = x, y
                else:
                    gx, gy = min(cells, key=lambda c: (c[0] - x) ** 2 + (c[1] - y) ** 2)
                self.layers[group_of(grid[gy][gx], gx, gy)][(x, y)] = bp[x, y]

    def tilt_at(self, tilt, x):
        return round(tilt * (x - self.tc) / self.ts)

    def offset(self, kw, grp):
        dx, dy = kw.get(grp, (0, 0))
        return dx, dy + self.tilt_at(kw.get('tilt', 0), self.attach.get(grp, self.tc))

    def pose(self, **kw):
        """kw: <묶음>=(dx, dy), <다리>_swing, <다리>_lift, tilt, marks=[(묶음, x, y, 색)], hide=[묶음]."""
        out = {}
        tilt = kw.get('tilt', 0)
        bdx, bdy = kw.get('body', (0, 0))
        for grp in self.order:
            if grp in kw.get('hide', ()):
                continue
            pix = self.layers[grp]
            dx, dy = kw.get(grp, (0, 0))
            if grp in self.legs:
                top = self.legs[grp]
                swing = kw.get(f'{grp}_swing', 0)
                lift = kw.get(f'{grp}_lift', 0)
                d_top = self.tilt_at(tilt, self.attach[grp]) + bdy + dy
                new_top, new_bot = top + d_top, self.ground - lift + dy
                rows = {}
                for (x, y), c in pix.items():
                    rows.setdefault(y, []).append((x, c))
                for ty in range(new_top, new_bot + 1):
                    t = (ty - new_top) / max(1, new_bot - new_top)
                    sy = round(top + t * (self.ground - top))
                    shift = round(swing * t) + dx + round(bdx * (1 - t))
                    for x, c in rows.get(sy, ()):
                        out[(x + shift, ty)] = c
                for (x, y), c in pix.items():
                    if y < top:
                        out[(x + dx + bdx, y + d_top)] = c
                continue
            for (x, y), c in pix.items():
                oy = y + dy + (self.tilt_at(tilt, x) if grp == 'body' else self.tilt_at(tilt, self.attach.get(grp, self.tc)))
                out[(x + dx, oy)] = c
        img = Image.new('RGBA', (self.W + PAD * 2, self.H + PAD * 2), (0, 0, 0, 0))
        p = img.load()
        for (x, y), c in out.items():
            X, Y = x + PAD, y + PAD
            if 0 <= X < img.width and 0 <= Y < img.height:
                p[X, Y] = c
        for _ in range(2):
            holes = [(x, y) for y in range(1, img.height - 1) for x in range(1, img.width - 1)
                     if not p[x, y][3] and p[x - 1, y][3] and p[x + 1, y][3] and p[x, y - 1][3] and p[x, y + 1][3]]
            for x, y in holes:
                p[x, y] = self.fill
        for grp, x, y, c in kw.get('marks', ()):
            ox, oy = self.offset(kw, grp)
            X, Y = x + ox + PAD, y + oy + PAD
            if 0 <= X < img.width and 0 <= Y < img.height:
                p[X, Y] = c
        return img


def still(img):
    """따로 그린 한 장(쓰러짐 등)을 자세 그림과 같은 여백으로."""
    out = Image.new('RGBA', (img.width + PAD * 2, img.height + PAD * 2), (0, 0, 0, 0))
    out.paste(img, (PAD, PAD), img)
    return out


def sheets(frames, game_order, cell, ground, width, out_dir, slug, pivot=6):
    """검토용 전체 시트와 게임용 9칸 시트를 저장한다. ground 는 그림 안 발 끝 줄."""
    def place(img):
        out = Image.new('RGBA', (cell, cell), (0, 0, 0, 0))
        ox = (cell - (width + PAD * 2)) // 2
        oy = cell - pivot - (ground + PAD)
        out.paste(img, (ox, oy), img)
        return out

    names = list(frames)
    cells = {n: place(frames[n]) for n in names}
    review = Image.new('RGBA', (cell * len(names), cell), (0, 0, 0, 0))
    for i, n in enumerate(names):
        review.paste(cells[n], (i * cell, 0))
    review.save(os.path.join(out_dir, f'{slug}_motions.png'))
    game = Image.new('RGBA', (cell * len(game_order), cell), (0, 0, 0, 0))
    for i, n in enumerate(game_order):
        game.paste(cells[n], (i * cell, 0))
    game.save(os.path.join(out_dir, f'{slug}_game.png'))
    with open(os.path.join(out_dir, f'{slug}_motions.txt'), 'w', encoding='utf-8') as f:
        f.write('\n'.join(names))
    return names, cells


def preview(cells, names, out_path, scale=4, cols=7, bg=(111, 154, 90, 255)):
    any_cell = next(iter(cells.values()))
    c = any_cell.width
    rows = (len(names) + cols - 1) // cols
    out = Image.new('RGBA', (cols * c * scale + (cols - 1) * 6, rows * c * scale + (rows - 1) * 6), (255, 255, 255, 255))
    for i, n in enumerate(names):
        b = Image.new('RGBA', (c, c), bg)
        b.alpha_composite(cells[n])
        r, k = divmod(i, cols)
        out.paste(b.resize((c * scale, c * scale), Image.NEAREST), (k * (c * scale + 6), r * (c * scale + 6)))
    out.save(out_path)


def gif(cells, names, seq, out_path, scale=5, bg=(111, 154, 90, 255)):
    frames = []
    for name, _ in seq:
        cimg = cells[name]
        b = Image.new('RGBA', cimg.size, bg)
        b.alpha_composite(cimg)
        frames.append(b.resize((cimg.width * scale, cimg.height * scale), Image.NEAREST).convert('RGB'))
    pal = frames[0].quantize(colors=96)
    q = [f.quantize(palette=pal) for f in frames]
    q[0].save(out_path, save_all=True, append_images=q[1:], duration=[m for _, m in seq], loop=0)


# ── 적 도트 공용 기준(디렉터 채택 2026-12-13, 늑대 v5·플레이어에서 뽑음) ──
# 채도 평균 0.30~0.38, 일반 적 20~26색(큰 적 28색 이하), 가장 어두운 값 0.10~0.15,
# 외곽선은 몸색 계열이되 늑대 외곽선(15111d, 명도 0.11) 수준, 그림자 쪽은 차갑게(보라 쪽으로) 옮긴다.
import colorsys

STYLE_V = (0.21, 0.33, 0.49, 0.66, 0.80, 0.92)   # 늑대 털 6단 명도
COOL_HUE = 250.0                                 # 그림자가 기우는 쪽(늑대 그림자 색조)
WARM_HUE = 50.0                                  # 밝은 면이 살짝 기우는 쪽


def _mix_hue(a, b, t):
    d = ((b - a + 180) % 360) - 180
    return (a + d * t) % 360


def _hsv(h, s, v):
    r, g, b = colorsys.hsv_to_rgb((h % 360) / 360, max(0, min(1, s)), max(0, min(1, v)))
    return (round(r * 255), round(g * 255), round(b * 255), 255)


def style_ramp(hue, sat_dark, sat_light, cool=0.12, warm=0.05, values=STYLE_V):
    """늑대 털과 같은 명도 6단. 어두운 쪽은 COOL_HUE 로, 밝은 쪽은 WARM_HUE 로 조금 기운다."""
    out = []
    n = len(values) - 1
    for i, v in enumerate(values):
        t = i / n
        h = _mix_hue(hue, COOL_HUE, cool * (1 - t))
        h = _mix_hue(h, WARM_HUE, warm * t)
        out.append(_hsv(h, sat_dark + (sat_light - sat_dark) * t, v))
    return out


def far_of(r):
    """먼 쪽 부위: 새 색을 만들지 않고 같은 줄의 어두운 단을 쓴다(색 수 절약)."""
    return [r[0], r[0], r[1], r[1], r[2], r[3]]


def style_outline(hue):
    return _hsv(_mix_hue(hue, COOL_HUE, 0.5), 0.41, 0.11)


def style_report(img, name=''):
    """기준 점검: 색 수·평균 채도·명도 범위."""
    px = [p for p in img.getdata() if p[3] > 0]
    cols = set(p[:3] for p in px)
    hsv = [colorsys.rgb_to_hsv(*[c / 255 for c in p[:3]]) for p in px]
    sat = sum(h[1] for h in hsv) / len(hsv)
    vals = [h[2] for h in hsv]
    ok = 0.30 <= sat <= 0.38 and len(cols) <= 28 and 0.10 <= min(vals) <= 0.15
    print(f'{name}: colors {len(cols)} sat {sat:.2f} val {min(vals):.2f}-{max(vals):.2f} {"OK" if ok else "CHECK"}')
    return len(cols), sat, min(vals)


GAME_COLUMNS = ('대기 1', '대기 2', '이동 1', '이동 2', '예고 1', '예고 2', '공격', '회수', '처치')
ASSET_DIR = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', '..',
                                          'Assets', '03.Art', 'Resources', 'Enemies'))


def make_enemy(slug, build, poses, here, anchor_x, install=True, pivot=6, seq=None):
    """anchor_x: 그림 안에서 칸 가운데(발밑 기준점)에 올 x. poses: 게임 9칸 순서(GAME_COLUMNS)의 build 인자. build(**kw) -> (img, ground) — ground 는 그림 안 발끝 줄.
    칸 크기는 가장 큰 자세에 맞춰 8의 배수로 잡는다. 게임 시트·검토 그리드·GIF를 만들고 install 이면 Assets 에 넣는다."""
    from PIL import Image
    frames = [build(**p) for p in poses]
    need = 0
    for img, ground in frames:
        bb = img.getbbox()
        need = max(need, ground - bb[1] + 1 + pivot + 4)
        need = max(need, max(anchor_x - bb[0], bb[2] - anchor_x) * 2 + 4)
    cell = int((need + 7) // 8 * 8)
    cells = []
    for img, ground in frames:
        out = Image.new('RGBA', (cell, cell), (0, 0, 0, 0))
        out.paste(img, (cell // 2 - anchor_x, cell - pivot - ground), img)
        cells.append(out)
    sheet = Image.new('RGBA', (cell * len(cells), cell), (0, 0, 0, 0))
    for i, c in enumerate(cells):
        sheet.paste(c, (i * cell, 0))
    sheet.save(os.path.join(here, f'{slug}_game.png'))
    named = dict(zip(GAME_COLUMNS, cells))
    preview(named, list(GAME_COLUMNS), os.path.join(here, 'motions_grid.png'), scale=max(2, 256 // cell), cols=9)
    seq = seq or [('대기 1', 500), ('대기 2', 500)] * 2 + [('이동 1', 180), ('이동 2', 180)] * 3 + \
        [('예고 1', 350), ('예고 2', 450), ('공격', 350), ('회수', 600)]
    gif(named, list(GAME_COLUMNS), seq, os.path.join(here, f'{slug}_sequence.gif'), scale=max(2, 320 // cell))
    style_report(cells[0], slug)
    if install:
        sheet.save(os.path.join(ASSET_DIR, f'{slug}.png'))
    return cell


def canvas_from_rows(rows, w, h, x0=0, y0=0, canvas=None, skip='.'):
    """글자 그림(한 줄 = 한 픽셀 줄)을 격자에 찍는다. 작은 적은 도형 대신 이것으로 직접 그린다."""
    c = canvas or Canvas(w, h)
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch not in skip:
                c.set(x0 + x, y0 + y, ch)
    return c


def thin_line(pen, a, b, color, steps=None):
    """외곽선 없는 1px 선(창 자루·꼬리처럼 가는 것)."""
    n = steps or int(max(abs(b[0] - a[0]), abs(b[1] - a[1])) * 2) + 1
    for i in range(n + 1):
        t = i / n
        pen.p(round(a[0] + (b[0] - a[0]) * t), round(a[1] + (b[1] - a[1]) * t), color)
