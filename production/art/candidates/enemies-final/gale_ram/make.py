"""돌풍 숫양(초원 돌격) 완성형 도트. 크기 1.0 → 뿔~발굽 약 40px. 구름 같은 둥근 털 몸, 가늘고 짧은 남색 다리와 얼굴,
두 바퀴 말린 큰 뿔(홈을 따라 하늘색 바람). 돌진 직전 뿔이 하얗게 빛나고 발밑에 먼지 회오리."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 72, 50
G = 46
BX = 34
OUTLINE = style_outline(228)
WOOL = style_ramp(215, 0.16, 0.03, cool=0.05, values=(0.40, 0.55, 0.68, 0.79, 0.87, 0.94))  # 흰 털: 밝은 쪽으로 올린 명도(흰 적 예외)
NAVY = style_ramp(228, 0.42, 0.22)
HORN = style_ramp(38, 0.30, 0.08)
WIND = hexc('9fd8f2'); WIND_HI = hexc('e8f8ff')
DUST = style_ramp(40, 0.25, 0.1)
EYE = hexc('f2e6c0')


def spiral(cx, cy, r0, r1, turns, start, n=60):
    pts = []
    for i in range(n + 1):
        t = i / n
        a = math.radians(start + 360 * turns * t)
        r = r0 + (r1 - r0) * t
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    return pts


def build(dy=0, head=(0, 0), legs=((0, 0), (0, 0), (0, 0), (0, 0)), glow=False, dust=0, lean=0, chew=False):
    """legs: (뒤 먼 쪽, 앞 먼 쪽, 뒤 가까운 쪽, 앞 가까운 쪽) 각각 (앞뒤 흔들기, 들기)."""
    c = Canvas(W, H)
    hx, hy = head
    # 다리: 몸 아래로 짧고 가늘게(3~4px)
    tops = [(22, 'f'), (40, 'f'), (26, 'k'), (44, 'k')]
    for (x, ch), (sw, lift) in zip(tops, legs):
        x += lean
        c.poly([(x, 36 + dy), (x + 4, 36 + dy), (x + 4 + sw, G - 2 - lift), (x + sw, G - 2 - lift)], ch)
        c.poly([(x - 0.5 + sw, G - 3 - lift), (x + 4.5 + sw, G - 3 - lift), (x + 4.5 + sw, G + 0.5 - lift), (x - 0.5 + sw, G + 0.5 - lift)], 'u' if ch == 'k' else 'v')
    # 구름 털 몸통: 둥근 덩이 여럿
    for cx, cy, rx, ry in ((32, 28, 15, 10), (20, 27, 7, 7), (26, 21, 8, 6), (37, 20, 8, 6), (45, 26, 6, 7), (24, 34, 8, 5), (40, 34, 8, 5)):
        c.ellipse(cx + lean, cy + dy, rx, ry, 'b')
    # 꼬리 털 뭉치
    c.ellipse(16 + lean, 24 + dy, 3.5, 3.5, 'b')
    # 머리(남색, 앞으로 길쭉)
    X, Y = 47 + lean + hx, 17 + dy + hy
    c.poly([(X, Y - 2), (X + 8, Y - 4), (X + 14, Y + 1), (X + 16, Y + 7), (X + 12, Y + 10), (X + 4, Y + 9), (X - 1, Y + 5)], 'h')
    # 머리 위 털 앞머리
    c.ellipse(X + 4, Y - 3, 4.5, 3, 'b')
    # 뿔: 머리 뒤쪽 옆에서 두 바퀴 말린 소용돌이(바깥 고리 + 안쪽 말림, 가운데는 빈 구멍)
    hc = (X + 1, Y + 4)
    c.line(spiral(hc[0], hc[1], 7.0, 4.2, 0.95, -80), 'a', 3.6)
    c.line(spiral(hc[0], hc[1], 4.0, 1.2, 0.6, 260), 'a', 2.6)
    ramps = {'f': far_of(NAVY), 'v': far_of(NAVY), 'k': NAVY, 'u': NAVY, 'b': WOOL, 'h': NAVY, 'a': HORN}
    z = {'f': 0, 'v': 0.5, 'b': 2, 'k': 3, 'u': 3.5, 'h': 4, 'a': 5}
    z['b'] = 2
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.1, 'a': -0.15})
    pen = Pen(img)
    p = pen.p
    # 털의 뭉게 결: 짧은 그늘 곡선
    for x, y in ((24, 24), (25, 25), (30, 22), (31, 22), (36, 25), (37, 26), (28, 30), (29, 31), (40, 29), (41, 29), (20, 29), (33, 34), (34, 34)):
        if c.grid[y + dy][x + lean] == 'b':
            p(x + lean, y + dy, WOOL[2])
    # 뿔 홈의 바람 / 예고 때 하얗게
    pts = spiral(hc[0], hc[1], 7.0, 4.2, 0.95, -80, n=22)
    for i, (x, y) in enumerate(pts[2:-3]):
        if i % 2 == 0:
            p(round(x), round(y), WIND_HI if glow else WIND)
    if glow:
        for x, y in pts[::3]:
            p(round(x), round(y) - 1, HORN[5])
    # 가는 눈(고집스러운 눈), 콧구멍, 씹는 입
    p(X + 9, Y + 2, EYE); p(X + 10, Y + 2, EYE); p(X + 9, Y + 1, OUTLINE); p(X + 10, Y + 1, OUTLINE); p(X + 11, Y + 2, OUTLINE)
    p(X + 15, Y + 6, OUTLINE)
    p(X + 12, Y + 9 - (1 if chew else 0), NAVY[1]); p(X + 13, Y + 9, NAVY[1])
    # 발굽
    # 먼지 회오리
    for i in range(dust):
        for x, y in ((50, G - 1), (53, G - 3), (56, G - 2), (48, G - 4), (58, G - 5), (52, G - 6))[: 2 + i * 2]:
            p(x + lean, y, DUST[4])
            p(x + 1 + lean, y, DUST[3])
    return img, G


L0 = ((0, 0), (0, 0), (0, 0), (0, 0))
POSES = [
    dict(),
    dict(dy=1, head=(0, 1), chew=True),
    dict(legs=((-2, 0), (2, 2), (2, 2), (-2, 0)), dy=-1),
    dict(legs=((2, 2), (-2, 0), (-2, 0), (2, 2))),
    dict(head=(1, 5), legs=((0, 0), (0, 0), (0, 0), (-3, 2)), lean=-1),
    dict(head=(1, 5), legs=((0, 0), (0, 0), (0, 0), (2, 1)), lean=-1, glow=True, dust=2),
    dict(head=(3, 2), legs=((-4, 1), (4, 3), (-3, 2), (5, 3)), lean=2, dy=-2, glow=True, dust=1),
    dict(head=(-1, 2), legs=((3, 0), (3, 0), (3, 0), (3, 0)), lean=-2, dy=1),
    dict(head=(-1, 2), legs=((3, 0), (3, 0), (3, 0), (3, 0)), lean=-2, dy=1),
]
if __name__ == '__main__':
    make_enemy('gale_ram', build, POSES, HERE, anchor_x=BX)
