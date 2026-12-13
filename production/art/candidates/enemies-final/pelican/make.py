"""물폭탄 펠리컨(호수 사수) 완성형 도트. 크기 1.2 → 날개 끝~주머니 약 50px, 땅 위 약 14px에 떠서 맴돈다. 몸보다 큰 부리와 늘어진 주머니,
흰 깃털에 검은 날개 끝, 노란 부리·주황 주머니(물이 차면 부풀어 반투명하게 비침), 눈가의 파란 테, 한쪽 눈을 찡긋 감고 겨눈다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 76, 72
G = 68
BX = 34
OUTLINE = style_outline(220)
WHITE = style_ramp(215, 0.12, 0.03, values=(0.42, 0.56, 0.69, 0.80, 0.88, 0.95))
BLACK = style_ramp(235, 0.22, 0.1, values=(0.13, 0.19, 0.26, 0.34, 0.43, 0.52))
BEAK = style_ramp(46, 0.58, 0.44, cool=0.03)
POUCH = style_ramp(24, 0.56, 0.40, cool=0.03)
WATER = [hexc('5ab4e6'), hexc('9fd8f6'), hexc('e6f8ff')]
RING = hexc('4a8ae0')
EYE = hexc('141418')


def build(dy=0, wings='up', pouch=0, beak='shut', wink=True, slosh=0, bomb=False, tilt=0):
    """wings: up | mid | down | glide. pouch: 0 빔 / 1 참 / 2 가득(출렁). beak: shut | open(아래로 벌림)."""
    c = Canvas(W, H)
    by = 30 + dy
    # 먼 날개
    WG = {'up': [(28, by - 2), (20, by - 20), (8, by - 28), (14, by - 14)],
          'mid': [(28, by - 2), (14, by - 8), (2, by - 10), (12, by + 1)],
          'down': [(28, by), (18, by + 8), (8, by + 18), (14, by + 4)],
          'glide': [(28, by - 2), (12, by - 5), (0, by - 4), (12, by + 1)]}[wings]
    c.poly([(x + 8, y - 3) for x, y in WG], 'q')
    # 몸통
    c.ellipse(30, by, 13, 8, 'b')
    # 꼬리
    c.poly([(18, by - 2), (10, by - 1), (12, by + 3), (19, by + 3)], 'b')
    # 목·머리
    c.line([(38, by - 3), (42, by - 10)], 'b', 6)
    hx, hy = 44, by - 13
    c.ellipse(hx, hy, 5, 4.5, 'h')
    # 주머니(부리 아래로 늘어짐)
    sag = (3, 7, 10)[pouch] + slosh
    if beak == 'shut':
        c.poly([(hx + 2, hy + 2), (hx + 22, hy + 1.5), (hx + 17, hy + 4 + sag * 0.6), (hx + 6, hy + 4 + sag)], 'p')
        c.poly([(hx + 1, hy - 2), (hx + 24, hy - 0.5), (hx + 24, hy + 2), (hx + 2, hy + 2.5)], 'k')
    else:
        # 아래로 벌린 부리
        c.poly([(hx + 1, hy - 2), (hx + 22, hy + 2), (hx + 22, hy + 5), (hx + 2, hy + 2)], 'k')
        c.poly([(hx + 2, hy + 3), (hx + 18, hy + 13), (hx + 14, hy + 17), (hx + 0, hy + 7)], 'p')
    # 가까운 날개(위)
    c.poly([(x + 2, y) for x, y in WG], 'n')
    ramps = {'q': WHITE, 'b': WHITE, 'h': WHITE, 'p': POUCH, 'k': BEAK, 'n': WHITE}
    z = {'q': 0, 'b': 1, 'h': 2, 'p': 3, 'k': 4, 'n': 5}
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.15, 'n': -0.15, 'h': -0.2, 'q': 0.15, 'p': -0.3, 'k': -0.45})
    pen = Pen(img)
    p = pen.p
    # 날개 끝 검게
    for ch in ('n', 'q'):
        pts = [(x + (2 if ch == 'n' else 8), y - (0 if ch == 'n' else 3)) for x, y in WG]
        tx, ty = pts[2]
        for y in range(H):
            for x in range(W):
                if c.grid[y][x] == ch and math.hypot(x - tx, y - ty) < 7 and img.getpixel((x, y)) != OUTLINE:
                    p(x, y, BLACK[3] if ch == 'n' else BLACK[1])
    # 주머니 속 물(반투명하게 비침)
    if pouch and beak == 'shut':
        for y in range(H):
            for x in range(W):
                if c.grid[y][x] == 'p' and img.getpixel((x, y)) != OUTLINE and y > hy + 3:
                    p(x, y, WATER[1] if (x + y) % 3 else WATER[0] if pouch == 2 else POUCH[3])
        if pouch == 2:
            p(hx + 10, hy + 5, WATER[2]); p(hx + 11, hy + 5, WATER[2])
    # 눈: 파란 테, 찡긋
    p(hx + 1, hy - 2, RING); p(hx + 2, hy - 2, RING); p(hx + 1, hy - 1, RING)
    if wink:
        p(hx + 1, hy - 1, EYE); p(hx + 2, hy - 1, EYE); p(hx + 3, hy - 2, EYE)
    else:
        p(hx + 2, hy - 1, EYE)
    if bomb:
        bx, by2 = hx + 14, hy + 22
        pen.stamp(bx - 3, by2 - 3, ["..OOO..", ".OwWwO.", "OwWWWwO", "OwWWWwO", ".OwwwO.", "..OOO.."], {'O': OUTLINE, 'w': WATER[0], 'W': WATER[1]})
        p(bx - 1, by2 - 1, WATER[2])
    # 떠 있음: 몸 아래 그림자 기준은 G
    return img, G


POSES = [
    dict(wings='up'),
    dict(wings='down', dy=2),
    dict(wings='glide', dy=0),
    dict(wings='mid', dy=1),
    dict(wings='up', pouch=1, dy=-1),
    dict(wings='down', pouch=2, slosh=2, dy=1),
    dict(wings='mid', beak='open', wink=True, bomb=True),
    dict(wings='up', pouch=0, wink=False, dy=3),
    dict(wings='up', pouch=0, wink=False, dy=3),
]
if __name__ == '__main__':
    make_enemy('pelican', build, POSES, HERE, anchor_x=BX)
