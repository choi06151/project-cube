"""펭귄 썰매단(빙판 떼) 완성형 도트. 크기 0.5 → 머리~발 약 22px. 달걀 몸, 짧은 날개, 주황 발, 남색 등·흰 배,
주황 고글과 짧은 빨간 스카프, 배 밑 얼음 썰매. 출발 직전 고글이 번쩍인다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 44, 30
G = 27
BX = 20
OUTLINE = style_outline(228)
NAVY = style_ramp(226, 0.46, 0.26)
BELLY = style_ramp(215, 0.10, 0.03, values=(0.44, 0.58, 0.70, 0.81, 0.89, 0.95))
SCARF = style_ramp(354, 0.58, 0.40, cool=0.05)
ORANGE = style_ramp(28, 0.66, 0.50, cool=0.0)
SLED = hexc('a8e4f4'); SLED_D = hexc('5aa8c8')
FLASH = hexc('fff6c8')


def build(tilt=0, dy=0, wings=0, flash=False, slide=False, feet=0, shake=False):
    """tilt: 좌우 기울기(-2~2). wings: 0 붙임 / 1 반쯤 / 2 활짝(파닥). slide: 배를 깔고 엎드려 미끄러짐."""
    c = Canvas(W, H)
    if slide:
        # 엎드린 몸: 가로로 누운 달걀
        c.ellipse(BX, G - 5, 10, 4.6, 'b')
        c.ellipse(BX + 8, G - 7, 4.6, 4.2, 'b')
        c.poly([(BX - 8, G - 3), (BX + 9, G - 3), (BX + 8, G - 1), (BX - 7, G - 1)], 'w')
        c.poly([(BX - 3, G - 9), (BX - 11, G - 11), (BX - 5, G - 7)], 'b')
        c.poly([(BX - 12, G - 4), (BX - 15, G - 6), (BX - 15, G - 3)], 'o')
        img = render(c, {'b': NAVY, 'w': BELLY, 'o': ORANGE}, {'w': 0, 'b': 1, 'o': 2}, OUTLINE)
        pen = Pen(img)
        p = pen.p
        for x in range(BX - 10, BX + 10):
            p(x, G, SLED if x % 3 else SLED_D)
        for x in range(BX + 7, BX + 12):
            p(x, G - 8, ORANGE[3])
        p(BX + 10, G - 8, FLASH); p(BX + 13, G - 6, ORANGE[3]); p(BX + 14, G - 6, ORANGE[2])
        for x, y in ((BX - 14, G - 9), (BX - 17, G - 6), (BX - 16, G - 1)):
            p(x, y, BELLY[5])
        return img, G
    t = tilt
    # 발
    c.ellipse(BX - 2 - feet, G - 0.5, 2.3, 1.3, 'o')
    c.ellipse(BX + 3 + feet, G - 0.5, 2.3, 1.3, 'o')
    # 몸통 달걀(등 남색), 배 흰색
    c.ellipse(BX + t * 0.5, G - 9 + dy, 7, 8.6, 'b')
    c.ellipse(BX + 2 + t * 0.5, G - 7 + dy, 4.6, 6.2, 'w')
    # 머리(몸과 이어짐)
    c.ellipse(BX + 1 + t, G - 17 + dy, 5.2, 4.6, 'b')
    # 부리
    c.poly([(BX + 5 + t, G - 17 + dy), (BX + 9 + t, G - 16 + dy), (BX + 5 + t, G - 15 + dy)], 'o')
    # 날개
    if wings == 0:
        c.poly([(BX - 4, G - 13 + dy), (BX - 7, G - 6 + dy), (BX - 4, G - 6 + dy)], 'k')
    elif wings == 1:
        c.poly([(BX - 4, G - 14 + dy), (BX - 11, G - 10 + dy), (BX - 10, G - 7 + dy), (BX - 4, G - 8 + dy)], 'k')
    else:
        c.poly([(BX - 4, G - 14 + dy), (BX - 12, G - 19 + dy), (BX - 11, G - 15 + dy), (BX - 5, G - 10 + dy)], 'k')
        c.poly([(BX + 4, G - 14 + dy), (BX + 12, G - 20 + dy), (BX + 12, G - 16 + dy), (BX + 6, G - 10 + dy)], 'k')
    # 스카프
    c.poly([(BX - 4 + t, G - 14 + dy), (BX + 5 + t, G - 14 + dy), (BX + 5 + t, G - 12 + dy), (BX - 4 + t, G - 12 + dy)], 's')
    c.poly([(BX - 3, G - 13 + dy), (BX - 7, G - 10 + dy), (BX - 5, G - 9 + dy)], 's')
    img = render(c, {'o': ORANGE, 'b': NAVY, 'w': BELLY, 'k': NAVY, 's': SCARF}, {'o': 0, 'b': 1, 'w': 2, 'k': 3, 's': 4}, OUTLINE,
                 bias={'w': -0.2})
    pen = Pen(img)
    p = pen.p
    # 고글(주황 띠 + 렌즈)
    gy = G - 18 + dy
    for x in range(BX - 3 + t, BX + 5 + t):
        p(x, gy, ORANGE[2])
    pen.stamp(BX + 1 + t, gy - 1, ["OOOO", "OllO", "OOOO"], {'O': OUTLINE, 'l': FLASH if flash else ORANGE[4]})
    if flash:
        for x, y in ((BX + 7 + t, gy - 3), (BX + 8 + t, gy - 1), (BX + 6 + t, gy - 4)):
            p(x, y, FLASH)
    if shake:
        for x, y in ((BX - 10, G - 16), (BX + 11, G - 15), (BX - 11, G - 12)):
            p(x, y, BELLY[5])
    # 썰매(배 밑 얼음 조각, 서 있을 땐 발 뒤)
    for x in range(BX - 6, BX + 2):
        p(x, G + 1, SLED if x % 3 else SLED_D)
    return img, G + 1


POSES = [
    dict(tilt=-1),
    dict(tilt=1, dy=0),
    dict(tilt=-2, feet=1, dy=-1, wings=1),
    dict(tilt=2, feet=-1, wings=1),
    dict(wings=2, dy=-1),
    dict(wings=2, flash=True, dy=-2),
    dict(slide=True),
    dict(wings=1, shake=True, tilt=1),
    dict(wings=1, shake=True, tilt=1),
]
if __name__ == '__main__':
    make_enemy('sled_penguin', build, POSES, HERE, anchor_x=BX)
