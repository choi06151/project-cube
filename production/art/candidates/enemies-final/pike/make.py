"""창꼬치(호수 돌격) 완성형 도트. 크기 0.6, 길이는 플레이어 키의 1.5배(약 64px). 화살처럼 가늘고 긴 몸, 몸길이 3분의 1의 주둥이,
은색 비늘·짙은 청록 등·주황 지느러미 끝, 크고 동그란 눈. 물속에서는 길쭉한 그림자와 수면 위 등지느러미만 보인다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 84, 40
G = 34
BX = 40
OUTLINE = style_outline(195)
SILVER = style_ramp(200, 0.18, 0.05, values=(0.38, 0.52, 0.66, 0.78, 0.88, 0.95))
TEAL = style_ramp(186, 0.50, 0.30)
FIN = style_ramp(24, 0.60, 0.46, cool=0.0)
SHADOW = (30, 50, 60, 120)
RIPPLE = hexc('cfefff')
DROP = hexc('ffffff')
EYE = hexc('141418')


def fish(c, x0, y0, bend=0.0):
    """x0: 꼬리 끝 x, y0: 몸 가운데 줄. bend: 몸 휘기(파닥일 때)."""
    def yat(x):
        t = (x - x0) / 62
        return y0 + math.sin(t * math.pi) * bend
    # 몸통(가늘고 길게) — 등(청록)과 배(은색)
    for x in range(int(x0), int(x0 + 46)):
        t = (x - x0) / 46
        half = 1.5 + 3.5 * math.sin(min(1, t * 1.15) * math.pi * 0.62)
        yc = yat(x)
        for y in range(int(yc - half), int(yc + half) + 1):
            c.set(x, y, 'd' if y < yc - 0.5 else 'b')
    # 주둥이(길고 뾰족)
    c.poly([(x0 + 45, yat(x0 + 45) - 3), (x0 + 64, yat(x0 + 62) - 0.5), (x0 + 64, yat(x0 + 62) + 0.8), (x0 + 45, yat(x0 + 45) + 3)], 'b')
    # 꼬리지느러미
    c.poly([(x0 + 4, yat(x0 + 3)), (x0 - 6, yat(x0) - 8), (x0 - 1, yat(x0)), (x0 - 6, yat(x0) + 8)], 'f')
    # 등·배지느러미
    c.poly([(x0 + 12, yat(x0 + 14) - 3), (x0 + 9, yat(x0 + 10) - 10), (x0 + 21, yat(x0 + 18) - 3)], 'f')
    c.poly([(x0 + 14, yat(x0 + 14) + 3), (x0 + 11, yat(x0 + 11) + 7), (x0 + 19, yat(x0 + 18) + 3)], 'f')
    return yat


def build(mode='water', dx=0, sparkle=False, bend=0.0, air=0):
    """mode: water(그림자+등지느러미) | air(튀어나와 날아감) | flop(뭍에서 파닥)."""
    c = Canvas(W, H)
    if mode == 'water':
        img = Canvas(W, H)
        c.poly([(BX + 1 + dx, G - 1), (BX + 10 + dx, G - 9), (BX + 16 + dx, G - 1)], 'f')
        out = render(c, {'f': FIN}, {'f': 0}, OUTLINE, bias={'f': -0.25})
        pen = Pen(out)
        p = pen.p
        # 물속 그림자(반투명)
        for x in range(BX - 26 + dx, BX + 30 + dx):
            t = (x - (BX - 26 + dx)) / 56
            half = 0.8 + 2.8 * math.sin(t * math.pi)
            for y in range(int(G - half), int(G + half) + 1):
                if out.getpixel((x, y))[3] == 0:
                    p(x, y, SHADOW)
        # 물결
        for x in (BX - 2 + dx, BX + 1 + dx, BX + 17 + dx, BX + 20 + dx):
            p(x, G - 1, RIPPLE)
        if sparkle:
            sx = BX + 30 + dx
            for ox, oy in ((0, -2), (1, -3), (-1, -3), (0, -4), (0, -6)):
                p(sx + ox, G + oy, DROP)
        return out, G
    x0 = BX - 32 + dx
    y0 = G - 8 - air if mode == 'air' else G - 4
    fish(c, x0, y0, bend)
    out = render(c, {'d': TEAL, 'b': SILVER, 'f': FIN}, {'f': 0, 'd': 1, 'b': 2}, OUTLINE, bias={'b': -0.15, 'f': -0.25})
    pen = Pen(out)
    p = pen.p
    # 큰 동그란 눈
    ex, ey = x0 + 40, round(y0 + math.sin((40 / 62) * math.pi) * bend) - 1
    pen.stamp(ex, ey, ["ww", "wE"], {'w': SILVER[5], 'E': EYE})
    # 옆줄
    for x in range(x0 + 6, x0 + 40, 2):
        p(x, round(y0 + math.sin(((x - x0) / 62) * math.pi) * bend), SILVER[2])
    if mode == 'air':
        for k in range(4):
            p(x0 - 8 - k * 3, y0 + (k % 2) * 2 - 1, DROP)
            p(x0 - 6 - k * 4, y0 + 4 + k, RIPPLE)
    return out, G


POSES = [
    dict(mode='water'),
    dict(mode='water', dx=1),
    dict(mode='water', dx=3),
    dict(mode='water', dx=5),
    dict(mode='water', dx=0),
    dict(mode='water', dx=0, sparkle=True),
    dict(mode='air', air=6),
    dict(mode='flop', bend=-4),
    dict(mode='flop', bend=-4),
]
if __name__ == '__main__':
    make_enemy('pike', build, POSES, HERE, anchor_x=BX)
