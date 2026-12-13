"""수정 골렘(수정 지대 중장) 완성형 도트. 크기 2.6 → 결정 머리~발 약 112px. 크고 작은 결정 기둥이 붙어 사람 꼴, 한쪽 팔이 두 배 굵다.
반투명한 보라색(안쪽일수록 짙음), 가슴 한가운데 분홍 핵이 맥박처럼 뛴다. 머리는 결정 다발이고 얼굴은 없다. 땅을 치기 전 굵은 팔로 핵의 빛이 번진다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 150, 132
G = 128
BX = 64
OUTLINE = style_outline(272)
AMETHYST = style_ramp(276, 0.44, 0.20, cool=0.0, values=(0.26, 0.38, 0.52, 0.66, 0.80, 0.93))
CORE = [hexc('b83a7a'), hexc('ff6aae'), hexc('ffb4d8'), hexc('fff0f8')]


RIDGES = []


def prism(c, base, ang, length, width, ch):
    """base 에서 ang(도) 방향으로 뻗은 결정 기둥(끝이 뾰족). 면 모서리 줄은 RIDGES 에 모아 렌더 뒤에 긋는다."""
    a = math.radians(ang)
    d = (math.cos(a), math.sin(a))
    n = (-d[1], d[0])
    hw = width / 2
    b = base
    e = (b[0] + d[0] * length, b[1] + d[1] * length)
    tip = (e[0] + d[0] * width * 0.7, e[1] + d[1] * width * 0.7)
    c.poly([(b[0] + n[0] * hw, b[1] + n[1] * hw), (e[0] + n[0] * hw, e[1] + n[1] * hw), tip,
            (e[0] - n[0] * hw, e[1] - n[1] * hw), (b[0] - n[0] * hw, b[1] - n[1] * hw)], ch)
    off = -hw * 0.35
    RIDGES.append((ch, (b[0] + n[0] * off, b[1] + n[1] * off), (e[0] + n[0] * off, e[1] + n[1] * off), tip))
    return tip


def build(arm='rest', dy=0, lean=0, legs=(0, 0), core=1, spread=0, stuck=False):
    """arm(굵은 팔, 가까운 쪽): rest | raise | slam. core: 핵 밝기 0~3. spread: 핵 빛이 팔로 번짐 0~2."""
    c = Canvas(W, H)
    RIDGES.clear()
    L = lean
    by = 44 + dy
    # 다리: 결정 기둥 둘(위로 뻗은 기둥을 거꾸로)
    for (x, ch), lift in zip(((54, 'f'), (74, 'k')), legs):
        prism(c, (x + L * 0.3, by + 50), 90, G - lift - (by + 50) - 6, 15, ch)
    # 가는 팔(먼 쪽)
    prism(c, (42 + L, by + 6), 110, 34, 9, 'q')
    prism(c, (30 + L, by + 38), 95, 18, 7, 'q')
    # 몸통: 결정 기둥 다발
    for (x, ang, ln, wd) in ((48, -100, 40, 18), (84, -78, 38, 17), (66, -88, 48, 24), (54, -118, 26, 12), (82, -55, 22, 11)):
        prism(c, (x + L, by + 56), ang, ln, wd, 'b')
    # 머리: 결정 다발
    hx, hy = 66 + L, by + 2
    for ang, ln, wd in ((-90, 18, 8), (-115, 13, 6), (-65, 14, 6), (-100, 8, 5)):
        prism(c, (hx, hy), ang, ln, wd, 'h')
    # 굵은 팔(가까운 쪽)
    if arm == 'rest':
        p1 = prism(c, (90 + L, by + 8), 70, 30, 18, 'a')
        prism(c, (p1[0] - 2, p1[1] - 4), 92, 26, 20, 'a')
    elif arm == 'raise':
        p1 = prism(c, (90 + L, by + 6), -50, 28, 18, 'a')
        prism(c, (p1[0] - 2, p1[1] + 2), -95, 26, 20, 'a')
    else:
        p1 = prism(c, (90 + L, by + 10), 35, 30, 18, 'a')
        prism(c, (p1[0] - 3, p1[1] - 2), 80, G - 6 - p1[1] - (0 if not stuck else -4), 20, 'a')
    ramps = {'f': far_of(AMETHYST), 'k': AMETHYST, 'q': far_of(AMETHYST), 'b': AMETHYST, 'h': AMETHYST, 'a': AMETHYST}
    z = {'f': 0, 'q': 1, 'k': 2, 'b': 3, 'h': 4, 'a': 5}
    img = render(c, ramps, z, OUTLINE, bias={'a': -0.05})
    pen = Pen(img)
    p = pen.p
    # 결정 면: 기둥마다 축을 따라 밝은 모서리 한 줄과 그 오른쪽 그늘 한 줄
    for ch, b0, e0, tip in RIDGES:
        far = ch in ('f', 'q')
        for (ax, ay), (bx2, by2) in ((b0, e0), (e0, tip)):
            n = int(max(abs(bx2 - ax), abs(by2 - ay))) + 1
            for i in range(n + 1):
                x, y = round(ax + (bx2 - ax) * i / n), round(ay + (by2 - ay) * i / n)
                if 0 <= x < W and 0 <= y < H and c.grid[y][x] == ch and img.getpixel((x, y)) != OUTLINE:
                    if spread and ch == 'a':
                        p(x, y, CORE[2] if spread == 2 else CORE[1])
                    else:
                        p(x, y, AMETHYST[3] if far else AMETHYST[5])
                    if c.grid[y][x + 1] == ch and img.getpixel((x + 1, y)) != OUTLINE:
                        p(x + 1, y, AMETHYST[1] if not far else AMETHYST[0])
    # 가슴 핵(맥박)
    kx, ky = 66 + L, by + 24
    r = 5 + (1 if core >= 2 else 0)
    for y in range(ky - r - 3, ky + r + 4):
        for x in range(kx - r - 3, kx + r + 4):
            d = math.hypot(x - kx, y - ky)
            if d <= r:
                p(x, y, CORE[min(3, core)] if d < r * 0.4 else CORE[min(2, core)] if d < r * 0.75 else CORE[max(0, core - 1)])
            elif d <= r + 2 and core >= 2 and (x + y) % 2 == 0:
                p(x, y, CORE[1])
    # 핵 빛이 굵은 팔로 번짐(팔 안쪽이 분홍으로 물든다)
    if spread:
        for y in range(H):
            for x in range(W):
                if c.grid[y][x] == 'a' and img.getpixel((x, y)) != OUTLINE and (x + 2 * y) % (6 - spread * 2) == 0:
                    p(x, y, CORE[0] if spread == 1 else CORE[1])
    if stuck:
        for k in range(-14, 15, 3):
            p(round(p1[0] + k), G - 1, AMETHYST[5]); p(round(p1[0] + k + 1), G - 2, AMETHYST[4])
    return img, G


POSES = [
    dict(core=1),
    dict(core=2, dy=1),
    dict(core=1, legs=(5, 0), lean=1),
    dict(core=1, legs=(0, 5), lean=1, dy=-1),
    dict(arm='raise', core=2, spread=1, dy=-1),
    dict(arm='raise', core=3, spread=2, dy=-2, lean=-1),
    dict(arm='slam', core=3, spread=1, dy=4, lean=3),
    dict(arm='slam', core=2, dy=5, lean=3, stuck=True),
    dict(arm='slam', core=0, dy=5, lean=3, stuck=True),
]
if __name__ == '__main__':
    make_enemy('crystal_golem', build, POSES, HERE, anchor_x=BX)
