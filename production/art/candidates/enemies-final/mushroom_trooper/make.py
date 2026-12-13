"""꼬마 버섯병(버섯 숲 떼) 완성형 도트. 크기 0.5 → 갓~발 약 21px. 머리가 몸의 절반인 2등신, 흰 점 박힌 붉은 갓을 투구처럼 눌러씀,
갓 아래 동그란 눈만 보임, 크림색 줄기 몸, 작은 발, 팔 없음. 들이받기 전 갓의 흰 점이 깜빡인다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 40, 32
G = 28
BX = 19
OUTLINE = style_outline(350)
CAP = style_ramp(356, 0.56, 0.36, cool=0.05)
STEM = style_ramp(40, 0.24, 0.08)
DOT = hexc('fff6ea'); BLINK = hexc('fff2a0')
EYE = hexc('1e1418')


def build(dy=0, tilt=0, feet=0, blink=False, lean=0, fallen=False, squash=0):
    c = Canvas(W, H)
    if fallen:
        # 뒤로 넘어져 발을 버둥
        c.ellipse(BX - 4, G - 5, 8, 5.5, 'c')
        c.poly([(BX - 1, G - 8), (BX + 7, G - 8), (BX + 7, G - 2), (BX - 1, G - 2)], 's')
        img = render(c, {'c': CAP, 's': STEM}, {'c': 0, 's': 1}, OUTLINE, bias={'s': -0.1})
        pen = Pen(img)
        for x, y in ((BX + 8, G - 10), (BX + 9, G - 11), (BX + 9, G - 6), (BX + 10, G - 7)):
            pen.p(x, y, STEM[2])
        for x, y in ((BX - 7, G - 7), (BX - 3, G - 9), (BX - 6, G - 3)):
            pen.p(x, y, DOT)
        return img, G
    sx = BX + lean
    # 발
    c.ellipse(sx - 3 - feet, G - 0.5, 2.4, 1.4, 'f')
    c.ellipse(sx + 2 + feet, G - 0.5, 2.4, 1.4, 'f')
    # 갓(투구처럼 눌러씀)
    cx, cy = sx + tilt, G - 11 + dy + squash
    c.ellipse(cx, cy, 9.5 + squash * 0.6, 7 - squash, 'c')
    for y in range(int(cy + 2), H):
        for x in range(W):
            if c.grid[y][x] == 'c':
                c.grid[y][x] = None
    c.poly([(cx - 9, cy + 1), (cx + 9, cy + 1), (cx + 8, cy + 3), (cx - 8, cy + 3)], 'c')
    # 줄기 몸(갓 아래 빈 곳만)
    for y in range(int(cy + 3), G - 1):
        for x in range(sx - 4, sx + 5):
            if c.grid[y][x] is None and abs(x + 0.5 - sx) <= 4 - (G - y) * 0.05:
                c.grid[y][x] = 's'
    ramps = {'f': far_of(STEM), 's': STEM, 'c': CAP}
    img = render(c, ramps, {'f': 0, 's': 1, 'c': 2}, OUTLINE, bias={'s': -0.25, 'c': -0.15})
    pen = Pen(img)
    p = pen.p
    # 흰 점
    for x, y in ((cx - 5, cy - 3), (cx + 1, cy - 5), (cx + 5, cy - 1), (cx - 2, cy - 1)):
        col = BLINK if blink else DOT
        p(round(x), round(y), col); p(round(x) + 1, round(y), col)
        p(round(x), round(y) + 1, col)
    # 갓 아래 동그란 눈
    ey = round(cy + 4)
    for ex in (sx - 2, sx + 2):
        pen.stamp(ex, ey, ["EE", "Ew"], {'E': EYE, 'w': STEM[5]})
    return img, G


POSES = [
    dict(),
    dict(dy=1, feet=1, squash=1),
    dict(tilt=1, feet=1, dy=-1),
    dict(tilt=-1, feet=-1),
    dict(tilt=3, lean=1, blink=False),
    dict(tilt=4, lean=2, blink=True),
    dict(tilt=5, lean=5, dy=-1, blink=True),
    dict(fallen=True),
    dict(fallen=True),
]
if __name__ == '__main__':
    make_enemy('mushroom_trooper', build, POSES, HERE, anchor_x=BX)
