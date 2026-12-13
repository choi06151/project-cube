"""버섯 공벌레(버섯 숲 돌격) 완성형 도트. 크기 0.9 → 갓 끝~발 약 30px(말면 지름 약 30px). 일곱 겹 마디 등껍질에 납작한 버섯 갓이 기와처럼 붙음,
짙은 보라 껍질·형광 청록 갓, 더듬이 둘과 짧은 다리 여러 쌍, 연분홍 배. 말면 갓이 맞물린 울퉁불퉁한 공이 되고 틈새가 청록빛으로 빛난다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 64, 60
G = 56
BX = 30
OUTLINE = style_outline(280)
SHELL = style_ramp(280, 0.38, 0.20)
CAP = style_ramp(172, 0.52, 0.34, cool=0.03)
BELLY = style_ramp(346, 0.28, 0.12)
GLOW = hexc('7ff6e0'); GLOW_HI = hexc('e0fff8')
EYE = hexc('140e18')


def build(mode='walk', step=0, ant=0, glow=0, air=0, spin=0.0, dy=0, curl=0.0):
    """mode: walk | ball | back(뒤집혀 배를 드러냄). curl: 반쯤 말림(0~1, walk 에서)."""
    c = Canvas(W, H)
    if mode == 'ball':
        cy = G - 14 - air
        c.ellipse(BX, cy, 14, 14, 's')
        caps = []
        for k in range(8):
            a = spin + k * math.pi / 4
            x, y = BX + math.cos(a) * 12, cy + math.sin(a) * 12
            c.ellipse(x, y, 5, 4, 'c')
            caps.append((x, y, a))
        img = render(c, {'s': SHELL, 'c': CAP}, {'s': 0, 'c': 1}, OUTLINE, bias={'c': -0.15})
        pen = Pen(img)
        p = pen.p
        for k in range(8):
            a = spin + k * math.pi / 4 + math.pi / 8
            for r in range(3, 13):
                x, y = round(BX + math.cos(a) * r), round(cy + math.sin(a) * r)
                if glow:
                    p(x, y, GLOW if r % 3 else GLOW_HI)
                else:
                    p(x, y, SHELL[1])
        if air:
            for x, y in ((BX - 6, G - 1), (BX + 6, G - 1), (BX, G - 2)):
                p(x, y, (40, 30, 40, 120))
        return img, G
    if mode == 'back':
        cy = G - 7
        c.ellipse(BX, cy, 18, 7, 's')
        c.ellipse(BX, cy - 4, 15, 4.5, 'b')
        img = render(c, {'s': SHELL, 'b': BELLY}, {'s': 0, 'b': 1}, OUTLINE, bias={'b': -0.2})
        pen = Pen(img)
        p = pen.p
        for k, x in enumerate(range(BX - 12, BX + 13, 4)):
            ph = (k % 2) * 2 - 1
            for i in range(4):
                p(x + (i // 2) * ph, cy - 8 - i, OUTLINE)
        for x in range(BX - 13, BX + 14, 4):
            p(x, cy - 4, BELLY[1])
        return img, G
    # 걷기: 낮은 반원 마디 껍질 + 마디마다 갓 기와
    by = G - 4 + dy
    rx, ry = 20 - curl * 6, 11 + curl * 4
    for y in range(H):
        for x in range(W):
            if ((x + 0.5 - BX) / rx) ** 2 + ((y + 0.5 - by) / ry) ** 2 <= 1 and y + 0.5 <= by:
                c.grid[y][x] = 's'
    seg = []
    for k in range(7):
        a = math.pi + (k + 0.5) * math.pi / 7
        x, y = BX + math.cos(a) * (rx - 1), by + math.sin(a) * (ry - 1)
        c.ellipse(x, y - 1, 4.2, 2.6, 'c')
        seg.append((x, y))
    # 머리·더듬이
    hx, hy = BX + rx - 1, by - 3
    c.ellipse(hx, hy, 4, 3.4, 'h')
    img = render(c, {'s': SHELL, 'c': CAP, 'h': BELLY}, {'s': 0, 'c': 1, 'h': 2}, OUTLINE, bias={'c': -0.15, 'h': -0.1})
    pen = Pen(img)
    p = pen.p
    # 마디 골
    for k in range(1, 7):
        a = math.pi + k * math.pi / 7
        for r in range(2, int(ry)):
            x, y = round(BX + math.cos(a) * r * rx / ry), round(by + math.sin(a) * r)
            if c.grid[y][x] == 's':
                p(x, y, SHELL[1] if not glow else GLOW)
    # 다리 여러 쌍
    for k, x in enumerate(range(BX - 15, BX + 16, 4)):
        ph = (1 if (k + step) % 2 else -1)
        p(x, by + 1, OUTLINE); p(x + ph, by + 2, OUTLINE)
    # 더듬이
    for k, (dx, dy2) in enumerate(((3, -4 - ant), (5, -2 + ant))):
        p(hx + 2, hy - 2, OUTLINE)
        p(hx + dx, hy + dy2, OUTLINE); p(hx + dx - 1, hy + dy2 + 1, OUTLINE)
    p(hx + 1, hy - 1, EYE)
    return img, G


POSES = [
    dict(mode='walk', ant=0),
    dict(mode='walk', ant=1, dy=0),
    dict(mode='walk', step=0, dy=-1),
    dict(mode='walk', step=1),
    dict(mode='walk', curl=0.6, glow=1),
    dict(mode='ball', glow=1, spin=0.3),
    dict(mode='ball', glow=1, spin=1.0, air=14),
    dict(mode='back'),
    dict(mode='back'),
]
if __name__ == '__main__':
    make_enemy('pill_bug', build, POSES, HERE, anchor_x=BX)
