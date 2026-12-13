"""미라 장군(사막 중장) 완성형 도트. 크기 2.6 → 두건~발 약 110px. 어깨가 넓고 허리가 잘록한 장수 체형, 누렇게 바랜 붕대,
팔과 등 뒤로 나부끼는 붕대 끝, 금과 청금석 가슴받이, 줄무늬 두건, 붕대 틈의 초록빛 한쪽 눈, 땅에 끌리는 초승달처럼 굽은 큰 칼.
붕대를 던지기 전 그 팔의 붕대가 스스로 풀려 뱀처럼 일어선다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 150, 128
G = 124
BX = 62
OUTLINE = style_outline(36)
WRAP = style_ramp(42, 0.30, 0.10)
GOLD = style_ramp(44, 0.58, 0.40, cool=0.04)
LAPIS = style_ramp(226, 0.56, 0.36)
BLADE = style_ramp(210, 0.12, 0.04)
EYE = hexc('7dff8a'); EYE_D = hexc('2a9a48')


def wavy(pts_fn, n=14):
    return [pts_fn(i / n) for i in range(n + 1)]


def build(arm='rest', dy=0, lean=0, legs=(0, 0), snake=0, flutter=0, glow=1, rewind=False):
    """arm(앞팔): rest(칼 짚음) | drag(칼 끌기) | raise(붕대가 뱀처럼 일어섬) | throw(붕대를 던짐) | empty(되감기)."""
    c = Canvas(W, H)
    L = lean
    by = 34 + dy
    # 등 뒤로 나부끼는 붕대 끝
    for k, (sx, sy) in enumerate(((44, by + 10), (46, by + 26))):
        pts = wavy(lambda t: (sx + L - t * 30, sy + t * 10 + math.sin(t * 6 + flutter + k) * 3))
        c.line(pts, 'r', 4.6)
    # 다리
    for (x, ch), lift in zip(((52, 'f'), (68, 'k')), legs):
        c.poly([(x + L * 0.3, 84 + dy), (x + 11 + L * 0.3, 84 + dy), (x + 11, G - lift), (x, G - lift)], ch)
        c.poly([(x - 1, G - 4 - lift), (x + 15, G - 4 - lift), (x + 15, G - lift), (x - 1, G - lift)], ch)
    # 뒷팔(먼 쪽)
    c.line([(46 + L, by + 12), (38 + L, by + 34), (40 + L, by + 52)], 'q', 8)
    # 몸통: 넓은 어깨, 잘록한 허리, 치마
    c.poly([(40 + L, by + 6), (84 + L, by + 6), (78 + L, by + 34), (72 + L, by + 46), (54 + L, by + 46), (46 + L, by + 34)], 'b')
    c.poly([(50 + L, by + 44), (76 + L, by + 44), (82 + L, 88 + dy), (46 + L, 88 + dy)], 'b')
    # 어깨 받침(둥글게)
    c.ellipse(42 + L, by + 10, 8, 6, 'b')
    c.ellipse(84 + L, by + 10, 8, 6, 'g')
    # 가슴받이
    c.poly([(48 + L, by + 8), (78 + L, by + 8), (74 + L, by + 24), (52 + L, by + 24)], 'g')
    # 머리와 줄무늬 두건
    hx, hy = 66 + L, by - 8
    c.ellipse(hx, hy, 9, 10, 'h')
    c.poly([(hx - 12, hy - 4), (hx - 6, hy - 12), (hx + 7, hy - 12), (hx + 11, hy - 4), (hx + 12, hy + 14), (hx + 6, hy + 8), (hx - 6, hy + 8), (hx - 12, hy + 14)], 'd')
    c.ellipse(hx + 3, hy + 2, 6, 7, 'h')
    # 칼(초승달처럼 굽음)
    if arm in ('rest', 'drag'):
        hand = (88 + L, by + 40) if arm == 'rest' else (88 + L, by + 44)
        tip = (98 + L, G - 2) if arm == 'rest' else (110 + L, G - 1)
        # 자루 + 초승달 날(바깥으로 볼록)
        c.line([hand, (hand[0] + 3, hand[1] + 10)], 'a', 4)
        b0 = (hand[0] + 3, hand[1] + 10)
        mid = ((b0[0] + tip[0]) / 2 + 12, (b0[1] + tip[1]) / 2)
        c.poly([b0, (mid[0] - 2, mid[1] - 6), (mid[0] + 2, mid[1]), tip, (mid[0] - 6, mid[1] + 2), (b0[0] - 2, b0[1] + 6)], 'x')
    # 앞팔
    if arm == 'rest':
        apts = [(82 + L, by + 12), (88 + L, by + 28), (88 + L, by + 40)]
    elif arm == 'drag':
        apts = [(82 + L, by + 12), (88 + L, by + 30), (88 + L, by + 44)]
    elif arm == 'raise':
        apts = [(82 + L, by + 12), (94 + L, by + 20), (100 + L, by + 12)]
    elif arm == 'throw':
        apts = [(82 + L, by + 12), (98 + L, by + 14), (114 + L, by + 14)]
    else:
        apts = [(82 + L, by + 12), (90 + L, by + 28), (92 + L, by + 36)]
    c.line(apts, 'a', 8)
    # 뱀처럼 일어서는 붕대 / 던진 붕대
    if arm == 'raise':
        ex, ey = apts[-1]
        pts = wavy(lambda t: (ex + math.sin(t * 7) * 4 * (1 + snake * 0.3), ey - t * (18 + snake * 8)))
        c.line(pts, 'r', 4.4)
    elif arm == 'throw':
        ex, ey = apts[-1]
        pts = wavy(lambda t: (ex + t * 30, ey + math.sin(t * 9) * 3))
        c.line(pts, 'r', 4.4)
    elif rewind:
        ex, ey = apts[-1]
        for r in (4, 6):
            c.line([(ex + math.cos(a / 10 * 6.28) * r, ey + math.sin(a / 10 * 6.28) * r) for a in range(11)], 'r', 2.6)
    ramps = {'r': WRAP, 'f': far_of(WRAP), 'k': WRAP, 'q': far_of(WRAP), 'b': WRAP, 'g': GOLD, 'h': WRAP, 'd': GOLD, 'x': BLADE, 'a': WRAP}
    z = {'r': 0, 'f': 1, 'q': 2, 'k': 3, 'b': 4, 'g': 5, 'd': 6, 'h': 7, 'x': 8, 'a': 9}
    img = render(c, ramps, z, OUTLINE, bias={'x': -0.2, 'g': -0.1, 'd': -0.1, 'r': -0.15})
    pen = Pen(img)
    p = pen.p
    # 붕대 감은 줄(비스듬한 띠)
    for y in range(H):
        for x in range(W):
            ch = c.grid[y][x]
            if ch in ('b', 'a', 'k', 'f', 'q', 'h') and img.getpixel((x, y)) != OUTLINE:
                band = (y + x // 6) % 6
                if band == 0:
                    p(x, y, WRAP[1] if ch not in ('f', 'q') else WRAP[0])
                elif band == 1 and ch not in ('f', 'q'):
                    p(x, y, WRAP[4])
    # 가슴받이 청금석 띠와 두건 줄무늬
    for y in range(by + 10, by + 24, 4):
        for x in range(W):
            if c.grid[y][x] == 'g' and img.getpixel((x, y)) != OUTLINE:
                p(x, y, LAPIS[2]); p(x, y + 1, LAPIS[3])
    for y in range(hy - 12, hy + 15):
        for x in range(W):
            if c.grid[y][x] == 'd' and img.getpixel((x, y)) != OUTLINE and (y // 3) % 2:
                p(x, y, LAPIS[2])
    # 초록빛 한쪽 눈
    ex, ey = hx + 5, hy
    pen.stamp(ex - 1, ey - 1, ["OOOO", "OeEO", "OOOO"], {'O': OUTLINE, 'e': EYE if glow else EYE_D, 'E': EYE_D})
    if glow == 2:
        p(ex + 3, ey - 2, EYE); p(ex + 4, ey - 1, EYE)
    return img, G


POSES = [
    dict(arm='rest', flutter=0),
    dict(arm='rest', flutter=1.5, dy=1),
    dict(arm='drag', legs=(4, 0), lean=1, flutter=0.8),
    dict(arm='drag', legs=(0, 4), lean=1, flutter=2.2, dy=-1),
    dict(arm='raise', snake=0, glow=1, flutter=1),
    dict(arm='raise', snake=1, glow=2, flutter=2, lean=-1),
    dict(arm='throw', glow=2, lean=3, flutter=3),
    dict(arm='empty', rewind=True, flutter=1),
    dict(arm='empty', rewind=True, flutter=1, glow=0),
]
if __name__ == '__main__':
    make_enemy('mummy_general', build, POSES, HERE, anchor_x=BX)
