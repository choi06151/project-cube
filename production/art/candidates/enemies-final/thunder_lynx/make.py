"""번개 살쾡이(수정 지대 돌격) 완성형 도트. 크기 0.9 → 귀털~발 약 38px. 긴 다리·날씬한 허리, 귀 끝에 뾰족 솟은 긴 털, 은회색 털에
짙은 번개 무늬, 짧고 굵은 꼬리. 귀 끝 털과 꼬리 끝이 노랗게 빛나며 전기가 튄다. 뛰기 전 털이 곤두서 몸이 두 배로 부풀어 보인다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 76, 56
G = 52
BX = 34
OUTLINE = style_outline(230)
FUR = style_ramp(222, 0.20, 0.06, values=(0.30, 0.43, 0.57, 0.70, 0.82, 0.92))
VOLT = [hexc('ffd23a'), hexc('fff07a'), hexc('ffffff')]
EYE = hexc('ffc23a')


def build(legs='stand', step=0, dy=0, bristle=0, spark=0, sit=False, leap=0, shake=0):
    """bristle: 털 곤두섬 0~2. spark: 전기 0~2. leap: 공중 높이."""
    c = Canvas(W, H)
    by = 30 + dy - leap
    def leg(pts, ch):
        c.line(pts, ch, 3.4)
        fx, fy = pts[-1]
        c.ellipse(fx + 1, fy, 2.6, 1.4, ch)
    LG = {
        'stand': [[(24, by + 4), (21, by + 13), (23, G - 1)], [(42, by + 4), (42, by + 13), (42, G - 1)],
                  [(27, by + 4), (25, by + 14), (27, G - 1)], [(45, by + 4), (46, by + 13), (46, G - 1)]],
        'walk': [[(24, by + 4), (21 - step, by + 13), (22 - step * 2, G - 1)], [(42, by + 4), (43 + step, by + 12), (45 + step * 2, G - 1)],
                 [(27, by + 4), (26 + step, by + 13), (29 + step * 2, G - 1)], [(45, by + 4), (45 - step, by + 13), (43 - step * 2, G - 1)]],
        'crouch': [[(24, by + 4), (18, by + 10), (22, G - 1)], [(42, by + 4), (46, by + 10), (44, G - 1)],
                   [(27, by + 4), (21, by + 11), (26, G - 1)], [(45, by + 4), (49, by + 10), (48, G - 1)]],
        'leap': [[(24, by + 4), (16, by + 8), (10, by + 10)], [(42, by + 4), (50, by + 9), (56, by + 12)],
                 [(27, by + 4), (19, by + 9), (13, by + 12)], [(45, by + 4), (53, by + 8), (60, by + 10)]],
    }[legs]
    for pts, ch in zip(LG, ('f', 'f', 'k', 'n')):
        leg(pts, ch)
    # 몸통(날씬) — 곤두서면 등선이 들쭉날쭉 부푼다
    c.poly([(19, by - 4), (34, by - 6), (48, by - 7), (54, by), (50, by + 8), (36, by + 6), (22, by + 6)], 'b')
    if bristle:
        for x in range(21, 52, 4):
            h = 2 + bristle * 2 + (x % 3)
            c.poly([(x - 2.5, by - 4), (x, by - 6 - h), (x + 2.5, by - 4)], 'b')
            c.poly([(x - 2.5, by + 5), (x, by + 7 + h * 0.6), (x + 2.5, by + 5)], 'b')
    # 짧고 굵은 꼬리
    c.line([(21, by), (15, by - 4 - bristle), (13, by - 7 - bristle)], 't', 4.4 + bristle)
    # 머리·귀털
    hx, hy = 54 + shake, by - 6
    c.ellipse(hx, hy, 7, 6, 'h')
    c.poly([(hx + 3, hy - 1), (hx + 10, hy + 1), (hx + 4, hy + 4)], 'h')
    for ex in (hx - 3, hx + 2):
        c.poly([(ex - 3, hy - 2), (ex, hy - 10 - bristle), (ex + 3, hy - 2)], 'e')
    # 볼털
    c.poly([(hx - 5, hy + 2), (hx - 8, hy + 6), (hx - 2, hy + 5)], 'h')
    ramps = {'f': far_of(FUR), 'k': FUR, 'n': FUR, 'b': FUR, 't': FUR, 'h': FUR, 'e': FUR}
    z = {'f': 0, 't': 1, 'b': 2, 'k': 3, 'n': 4, 'h': 5, 'e': 4.5}
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.1, 'h': -0.1})
    pen = Pen(img)
    p = pen.p
    # 짙은 번개 무늬(등의 지그재그)
    for x0 in (26, 34, 42):
        for i, (dx, dyy) in enumerate(((0, 0), (1, 1), (0, 2), (1, 3))):
            if c.grid[by - 2 + dyy][x0 + dx] == 'b':
                p(x0 + dx, by - 2 + dyy, FUR[0])
    # 눈(금색 세로 동공)
    p(hx + 2, hy - 1, EYE); p(hx + 3, hy - 1, EYE); p(hx + 3, hy - 2, OUTLINE); p(hx + 2, hy, OUTLINE)
    p(hx + 10, hy + 1, OUTLINE)
    # 귀털·꼬리 끝 빛과 전기
    for ex in (hx - 3, hx + 2):
        for k in range(3):
            p(ex, hy - 11 - bristle - k, OUTLINE)
    tips = [(hx - 3, hy - 14 - bristle), (hx + 2, hy - 14 - bristle), (13, by - 8 - bristle)]
    for x, y in tips:
        p(x, y, VOLT[min(2, spark)]); p(x, y + 1, VOLT[0])
    if spark:
        for x, y in tips:
            for k in range(spark + 1):
                a = k * 2.1 + x
                p(round(x + math.cos(a) * 3), round(y + math.sin(a) * 3), VOLT[1])
                p(round(x + math.cos(a) * 4), round(y + math.sin(a) * 4 - 1), VOLT[2])
    if leap:
        for k in range(5):
            p(8 - k * 2, by + 2 + (k % 2) * 2, VOLT[1])
    return img, G


POSES = [
    dict(),
    dict(dy=1, spark=1),
    dict(legs='walk', step=2, dy=1),
    dict(legs='walk', step=-2, dy=1),
    dict(legs='crouch', bristle=1, spark=1, dy=2),
    dict(legs='crouch', bristle=2, spark=2, dy=2),
    dict(legs='leap', leap=10, spark=2),
    dict(legs='stand', shake=1, dy=1),
    dict(legs='stand', shake=1, dy=1),
]
if __name__ == '__main__':
    make_enemy('thunder_lynx', build, POSES, HERE, anchor_x=BX)
