"""용암 도마뱀(화산 돌격) 완성형 도트. 크기 1.0, 길이는 플레이어 키의 두 배(약 92px). 배를 땅에 붙인 납작한 몸, 몸통만큼 긴 굵은 꼬리,
식은 화산암 같은 검은 비늘, 등줄기와 꼬리 마디 사이로 흐르는 주황 용암, 톱니 같은 삼각 돌기, 불꽃색 갈라진 혀, 노란 세로 눈."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 120, 50
G = 45
BX = 58
OUTLINE = style_outline(270)
ROCK = style_ramp(262, 0.24, 0.10, values=(0.15, 0.22, 0.31, 0.41, 0.52, 0.64))
LAVA = [hexc('a8301a'), hexc('e2581e'), hexc('ff9a2e'), hexc('ffd65a'), hexc('fff2b0')]
EYE = hexc('ffd84a')
TONGUE = hexc('ff6a2a')


def spine_path(tail_up, sway, head_up):
    pts = []
    for i in range(13):
        t = i / 12          # 0 꼬리끝 → 1 머리
        x = 8 + t * 92
        y = G - 10 - math.sin(t * math.pi * 1.3 + sway) * 2.5
        if t < 0.45:
            y -= tail_up * (0.45 - t) * 30
            x += tail_up * (0.45 - t) * 22
        if t > 0.85:
            y -= head_up * (t - 0.85) * 90
        pts.append((x, y))
    return pts


def build(sway=0.0, legs=0, tongue=0, head_up=0.0, tail_up=0.0, glow=0.0, dy=0):
    """glow: 등줄기 빛이 머리(0)에서 꼬리(1)로 흐르는 위치. tongue: 0 없음 / 1 날름 / 2 길게. tail_up: 꼬리 휘두름(0~1)."""
    c = Canvas(W, H)
    pts = spine_path(tail_up, sway, head_up)
    # 다리 넷(짧게 옆으로)
    for i, (k, ph) in enumerate(((4, 1), (5, -1), (9, -1), (10, 1))):
        x, y = pts[k + (1 if i % 2 else 0)]
        sw = legs * ph * 3
        ch = 'f' if i % 2 == 0 else 'k'
        c.line([(x, y + 2), (x + sw + 2, G - 1)], ch, 3.6)
        c.ellipse(x + sw + 3, G - 0.5, 3, 1.4, ch)
    # 몸통·꼬리: 두께가 꼬리끝 2 → 몸통 9 → 목 6
    for i in range(len(pts) - 1):
        t = i / 12
        w = 3 + 10 * min(1, t / 0.55) if t < 0.85 else 13 - (t - 0.85) * 26
        c.line([pts[i], pts[i + 1]], 'b', max(3.0, w))
    # 머리: 납작한 삼각 주둥이
    hx, hy = pts[-1]
    c.poly([(hx - 5, hy - 6), (hx + 9, hy - 5), (hx + 17, hy), (hx + 10, hy + 5), (hx - 5, hy + 5)], 'h')
    # 등 돌기
    for k in range(3, 11):
        x, y = pts[k]
        th = 3 + 10 * min(1, (k / 12) / 0.55)
        c.poly([(x - 2.5, y - th / 2 + 1), (x, y - th / 2 - 4), (x + 2.5, y - th / 2 + 1)], 's')
    ramps = {'f': far_of(ROCK), 'k': ROCK, 'b': ROCK, 'h': ROCK, 's': ROCK}
    z = {'f': 0, 'b': 1, 's': 0.5, 'k': 2, 'h': 3}
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.05})
    pen = Pen(img)
    p = pen.p
    # 등줄기 용암과 꼬리 마디 사이 용암(빛이 흐르는 자리만 더 밝게)
    for i in range(len(pts) - 1):
        (ax, ay), (bx, by) = pts[i], pts[i + 1]
        t0 = i / 12
        for s in range(6):
            t = s / 6
            x, y = round(ax + (bx - ax) * t), round(ay + (by - ay) * t)
            pos = 1 - (t0 + t / 12)
            bright = 2 if abs(pos - glow) < 0.12 else 1
            col = LAVA[bright + (1 if bright == 2 and abs(pos - glow) < 0.05 else 0)]
            th = 3 + 10 * min(1, t0 / 0.55)
            p(x, round(y - th / 2 + 2), col)
        if i % 2 == 0 and t0 < 0.55:
            x, y = round(ax), round(ay)
            for d in range(-2, 3):
                if c.grid[y + d][x] == 'b':
                    p(x, y + d, LAVA[0])
    # 눈(노란 세로), 혀
    p(round(hx + 4), round(hy - 1), EYE); p(round(hx + 4), round(hy), OUTLINE)
    p(round(hx + 3), round(hy - 1), OUTLINE)
    if tongue:
        L = 5 if tongue == 1 else 11
        tx, ty = round(hx + 17), round(hy)
        for i in range(L):
            p(tx + i, ty, TONGUE)
        p(tx + L, ty - 1, TONGUE); p(tx + L, ty + 1, TONGUE)
    return img, G


POSES = [
    dict(sway=0.0, tongue=1, glow=-1),
    dict(sway=0.3, tongue=0, glow=-1),
    dict(sway=0.9, legs=1, glow=-1),
    dict(sway=-0.9, legs=-1, glow=-1),
    dict(head_up=0.5, tongue=2, glow=0.2),
    dict(head_up=0.6, tongue=2, glow=0.7),
    dict(tail_up=1.0, legs=1, glow=1.0),
    dict(tail_up=0.4, sway=1.6, legs=-1, glow=-1),
    dict(tail_up=0.4, sway=1.6, legs=-1, glow=-1),
]
if __name__ == '__main__':
    make_enemy('lava_lizard', build, POSES, HERE, anchor_x=BX)
