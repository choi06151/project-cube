"""쇄빙 북극곰(빙판 돌격) 완성형 도트. 크기 1.3 → 네 발로 약 34px, 일어서면 약 56px. 머리가 작고 목·어깨가 두꺼운 물방울 몸,
크림색 털, 검은 코와 발바닥. 가슴과 앞발에 깨진 얼음판 갑옷(하늘색 빛). 한쪽 귀가 찢어졌다. 일어서 포효하면 가슴 얼음이 번쩍인다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 96, 76
G = 72
BX = 44
OUTLINE = style_outline(36)
FUR = style_ramp(42, 0.26, 0.08, values=(0.36, 0.50, 0.64, 0.76, 0.86, 0.93))
ICE = style_ramp(196, 0.46, 0.20, cool=0.0, values=(0.40, 0.54, 0.68, 0.80, 0.90, 0.97))
NOSE = hexc('1e1a24')
EYE = hexc('1e1a24')
FLASH = hexc('ffffff')
MOUTH = hexc('6a2a3a')


def ice_plate(c, pts, ch='i'):
    c.poly(pts, ch)


def build(pose='walk', step=0, dy=0, roar=False, flash=False, shake=0):
    """pose: walk(네 발) | stand(뒷발로 일어섬) | slide(배로 미끄러짐)."""
    c = Canvas(W, H)
    if pose == 'stand':
        # 뒷다리로 선 몸: 물방울을 세운 모양
        c.poly([(30, G), (40, G), (40, 50), (30, 50)], 'f')
        c.poly([(40, G), (51, G), (50, 48), (40, 48)], 'k')
        c.ellipse(40, G, 7, 2.5, 'f'); c.ellipse(48, G, 7, 2.5, 'k')
        c.ellipse(42, 42, 15, 19, 'b')
        c.ellipse(46, 22, 10, 9, 'b')       # 두꺼운 어깨·목
        # 앞발 들어 올림
        c.line([(36, 30), (28, 18), (26, 10)], 'q', 8)
        c.line([(54, 28), (62, 16), (64, 8)], 'n', 8)
        hx, hy = 52, 14
        c.ellipse(hx, hy, 7, 6, 'h')
        c.poly([(hx + 4, hy - 2), (hx + 12, hy + 1), (hx + 11, hy + 5), (hx + 4, hy + 5)], 'h')
        c.ellipse(hx - 3, hy - 6, 2.8, 2.8, 'e')
        # 가슴 얼음판
        ice_plate(c, [(36, 26), (50, 24), (54, 34), (46, 40), (36, 36)])
        ice_plate(c, [(38, 40), (50, 40), (48, 50), (38, 48)])
        ice_plate(c, [(60, 12), (67, 10), (67, 18), (61, 19)])
        ice_plate(c, [(23, 12), (30, 11), (30, 19), (24, 19)])
    elif pose == 'slide':
        by = G - 9
        c.ellipse(42, by, 24, 8.5, 'b')
        c.ellipse(66, by + 1, 10, 7, 'b')
        c.line([(60, by + 4), (78, by + 6)], 'n', 7)       # 앞으로 뻗은 앞발
        c.line([(20, by + 4), (8, by + 6)], 'k', 7)        # 뒤로 뻗은 뒷발
        hx, hy = 76 + shake, by - 2
        c.ellipse(hx, hy, 7, 6, 'h')
        c.poly([(hx + 4, hy - 1), (hx + 12, hy + 2), (hx + 11, hy + 5), (hx + 4, hy + 5)], 'h')
        c.ellipse(hx - 3, hy - 6, 2.8, 2.8, 'e')
        ice_plate(c, [(56, by + 2), (68, by + 1), (70, by + 8), (58, by + 8)])
        ice_plate(c, [(76, by + 3), (82, by + 3), (82, by + 9), (76, by + 9)])
    else:
        by = 47 + dy
        s = step
        for (x, ch, ph) in ((22, 'f', -1), (54, 'q', 1), (28, 'k', 1), (60, 'n', -1)):
            sw = s * ph
            c.poly([(x, by), (x + 9, by), (x + 9 + sw, G - 2 - max(0, sw)), (x + sw, G - 2 - max(0, sw))], ch)
            c.ellipse(x + 5 + sw, G - 1 - max(0, sw), 6, 2.4, ch)
        # 물방울 몸: 엉덩이 작고 어깨 두껍게
        c.ellipse(36, by - 5, 19, 13, 'b')
        c.ellipse(58, by - 7, 13, 14, 'b')
        hx, hy = 73, by - 6 + (2 if s else 0)
        c.ellipse(hx, hy, 7.5, 6.5, 'h')
        c.poly([(hx + 3, hy - 2), (hx + 11, hy + 1), (hx + 10, hy + 5), (hx + 3, hy + 5)], 'h')
        c.ellipse(hx - 3, hy - 5, 2.6, 2.6, 'e')
        ice_plate(c, [(56, by - 8), (67, by - 12), (71, by), (60, by + 3)])
        ice_plate(c, [(58, by + 6), (66, by + 6), (66 - s, by + 16), (58 - s, by + 16)])
    ramps = {'f': far_of(FUR), 'q': far_of(FUR), 'k': FUR, 'n': FUR, 'b': FUR, 'h': FUR, 'e': FUR, 'i': ICE}
    z = {'f': 0, 'q': 1, 'b': 2, 'k': 3, 'e': 4, 'h': 5, 'n': 6, 'i': 7}
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.1, 'i': -0.2})
    pen = Pen(img)
    p = pen.p
    # 얼음판의 금
    for y in range(H):
        for x in range(W):
            if c.grid[y][x] == 'i' and (x * 3 + y * 5) % 11 == 0:
                p(x, y, ICE[2])
    if flash:
        for y in range(H):
            for x in range(W):
                if c.grid[y][x] == 'i' and (x + y) % 3 == 0:
                    p(x, y, FLASH)
    # 얼굴: 코, 눈, 찢어진 귀
    if pose == 'stand':
        hx, hy = 52, 14
    p(hx + 11, hy + 1, NOSE); p(hx + 11, hy + 2, NOSE); p(hx + 10, hy + 1, NOSE)
    p(hx + 3, hy - 1, EYE); p(hx + 4, hy - 1, EYE)
    p(hx - 2, hy - 8, (0, 0, 0, 0)); p(hx - 1, hy - 8, OUTLINE)
    if roar:
        for x in range(hx + 4, hx + 11):
            p(x, hy + 4, MOUTH)
            p(x, hy + 5, OUTLINE)
        p(hx + 5, hy + 3, FLASH); p(hx + 9, hy + 3, FLASH)
    # 발톱(검은 발바닥)
    return img, G


POSES = [
    dict(pose='walk'),
    dict(pose='walk', dy=1),
    dict(pose='walk', step=3),
    dict(pose='walk', step=-3, dy=-1),
    dict(pose='stand'),
    dict(pose='stand', roar=True, flash=True),
    dict(pose='slide', roar=True),
    dict(pose='slide', shake=-2),
    dict(pose='slide', shake=-2),
]
if __name__ == '__main__':
    make_enemy('icebreaker_bear', build, POSES, HERE, anchor_x=BX)
