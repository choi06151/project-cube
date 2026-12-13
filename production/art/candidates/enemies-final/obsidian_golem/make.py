"""흑요석 골렘(화산 중장) 완성형 도트. 크기 2.8 → 어깨~발 약 112px. 어깨가 넓고 주먹이 머리보다 큰 고릴라 체형, 각진 검은 유리판 갑옷,
판 사이 틈으로 새는 붉은 용암빛, 어깨에 박힌 머리, 길게 찢어진 붉은 눈 하나. 웅크리거나 내려칠 때 틈새 빛이 하얗게 올라온다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 150, 132
G = 128
BX = 66
OUTLINE = style_outline(265)
GLASS = style_ramp(258, 0.30, 0.14, values=(0.14, 0.21, 0.30, 0.42, 0.56, 0.74))
LAVA = [hexc('7a1e14'), hexc('d23e1c'), hexc('ff7a2a'), hexc('ffc860'), hexc('fff6d0')]


def build(arms='rest', dy=0, lean=0, legs=(0, 0), heat=1, cracks=False, core=False):
    """arms: rest(주먹을 땅에) | walk | raise(한 주먹 높이) | slam | pull. heat: 틈새 빛 0~3."""
    c = Canvas(W, H)
    L = lean
    by = 50 + dy
    for (x, ch), lift in zip(((50, 'f'), (72, 'k')), legs):
        c.poly([(x + L * 0.3, 98 + dy), (x + 16 + L * 0.3, 98 + dy), (x + 18, G - lift), (x - 2, G - lift)], ch)
    A = {
        'rest': (((40, by + 6), (28, by + 34), (30, G - 8)), ((92, by + 6), (104, by + 34), (104, G - 8))),
        'walk': (((40, by + 6), (30, by + 34), (36, G - 8)), ((92, by + 6), (108, by + 30), (114, G - 10))),
        'raise': (((40, by + 6), (28, by + 34), (30, G - 8)), ((92, by + 4), (106, by - 18), (100, by - 40))),
        'slam': (((40, by + 6), (28, by + 34), (30, G - 8)), ((92, by + 8), (114, by + 34), (122, G - 9))),
        'pull': (((40, by + 6), (28, by + 34), (30, G - 8)), ((92, by + 8), (110, by + 36), (116, G - 6))),
    }[arms]

    def arm(pts, ch, fist):
        pts = [(x + L, y) for x, y in pts]
        c.line(pts, ch, 15)
        fx, fy = pts[-1]
        c.poly([(fx - 11, fy - 9), (fx + 10, fy - 10), (fx + 12, fy + 8), (fx - 10, fy + 9)], fist)
        return fx, fy
    ff = arm(A[0], 'q', 'Q')
    c.poly([(30 + L, by + 4), (54 + L, by - 10), (86 + L, by - 10), (104 + L, by + 6), (96 + L, by + 30), (86 + L, 100 + dy), (48 + L, 100 + dy), (38 + L, by + 30)], 'b')
    # 머리: 어깨에 박힘
    hx, hy = 74 + L, by - 12
    c.poly([(hx - 12, hy + 4), (hx - 8, hy - 8), (hx + 8, hy - 10), (hx + 14, hy), (hx + 10, hy + 8), (hx - 8, hy + 8)], 'h')
    nf = arm(A[1], 'n', 'N')
    ramps = {'f': far_of(GLASS), 'k': GLASS, 'q': far_of(GLASS), 'Q': far_of(GLASS), 'b': GLASS, 'h': GLASS, 'n': GLASS, 'N': GLASS}
    z = {'f': 0, 'q': 1, 'Q': 1.5, 'k': 2, 'b': 3, 'h': 4, 'n': 6, 'N': 7}
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.05})
    pen = Pen(img)
    p = pen.p
    seam = LAVA[min(4, heat)]
    seam_d = LAVA[max(0, min(4, heat) - 1)]
    # 유리판: 고정된 씨앗점으로 나눈 각진 판(보로노이). 판마다 면 밝기가 다르고 판 사이 틈에서 용암빛이 샌다.
    import random
    rng = random.Random(7)
    seeds = [(rng.uniform(0, W), rng.uniform(0, H)) for _ in range(70)]
    owner = {}
    for y in range(H):
        for x in range(W):
            if c.grid[y][x] in ('b', 'n', 'N', 'k', 'h', 'q', 'Q', 'f'):
                owner[(x, y)] = min(range(len(seeds)), key=lambda i: (seeds[i][0] - x) ** 2 + ((seeds[i][1] - y) * 1.3) ** 2)
    for (x, y), k in owner.items():
        ch = c.grid[y][x]
        far = ch in ('q', 'Q', 'f')
        edge = any(owner.get((x + dx, y + dy2), k) != k for dx, dy2 in ((1, 0), (0, 1)))
        if img.getpixel((x, y)) == OUTLINE:
            continue
        if edge:
            p(x, y, seam_d if far else (seam if (x + y) % 2 else seam_d))
            continue
        lv = (1, 2, 3, 2, 1, 3)[k % 6] - (1 if far else 0) - (1 if y > by + 30 + (k % 3) * 4 else 0)
        top_edge = owner.get((x, y - 1), k) != k or owner.get((x - 1, y), k) != k
        p(x, y, GLASS[min(5, max(0, lv + (2 if top_edge and not far else 0)))])
    if core:
        # 갑옷이 떨어져 드러난 속살
        for y in range(by + 10, by + 30):
            for x in range(60 + L, 84 + L):
                d = ((x - 72 - L) ** 2) / 120 + ((y - by - 20) ** 2) / 90
                if c.grid[y][x] == 'b' and d < 1:
                    p(x, y, LAVA[4] if d < 0.2 else LAVA[3] if d < 0.55 else LAVA[2] if d < 0.85 else LAVA[1])
    # 눈: 길게 찢어진 붉은 틈
    for x in range(hx - 2, hx + 10):
        p(x, hy - 1, LAVA[min(4, heat + 1)])
        p(x, hy, LAVA[heat] if x % 2 else OUTLINE)
    if cracks:
        fx, fy = nf
        for k, (dx, dy2) in enumerate(((-14, 0), (-8, 2), (8, 1), (16, -1), (22, 1))):
            for i in range(6):
                p(round(fx + dx * i / 5), round(G - 1 + (i % 2)), LAVA[3] if i % 2 else LAVA[2])
    return img, G


POSES = [
    dict(arms='rest', heat=1),
    dict(arms='rest', heat=2, dy=1),
    dict(arms='walk', legs=(5, 0), lean=2, heat=1),
    dict(arms='rest', legs=(0, 5), lean=1, heat=1, dy=-1),
    dict(arms='raise', heat=2, dy=-2, lean=-2),
    dict(arms='raise', heat=3, dy=-3, lean=-3),
    dict(arms='slam', heat=3, dy=6, lean=4, cracks=True),
    dict(arms='pull', heat=1, dy=5, lean=3, core=True),
    dict(arms='pull', heat=0, dy=5, lean=3, core=True),
]
if __name__ == '__main__':
    make_enemy('obsidian_golem', build, POSES, HERE, anchor_x=BX)
