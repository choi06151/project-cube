"""버섯 거인(버섯 숲 중장) 완성형 도트. 크기 3.0 → 갓 위 정원~발 약 124px. 지붕만 한 갓이 머리이자 어깨, 밤색 갓에 크림 반점·너덜너덜한 가장자리,
굵고 흰 줄기 몸통과 짧고 뭉툭한 팔다리, 갓 그늘 아래 노랗게 빛나는 졸린 눈 둘, 갓 위의 이끼·작은 버섯·꽃 정원. 몸을 흔들기 전 주름에서 발광 포자가 샌다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 170, 140
G = 136
BX = 80
OUTLINE = style_outline(24)
CAP = style_ramp(22, 0.46, 0.24)
SPOT = style_ramp(42, 0.36, 0.16)
STEM = style_ramp(38, 0.16, 0.05, values=(0.40, 0.54, 0.67, 0.79, 0.88, 0.95))
GILL = style_ramp(30, 0.30, 0.14)
MOSS = [style_ramp(100, 0.5, 0.36)[i] for i in (1, 2, 3, 4)]
FLOWER = [hexc('f4a0c8'), hexc('fff0a0'), hexc('ffffff')]
EYE = hexc('ffd84a'); EYE_D = hexc('8a6a1a')
SPORE = [hexc('9af0c0'), hexc('e0fff0')]


def build(tilt=0.0, dy=0, legs=(0, 0), arms='down', eyes='sleepy', spores=0, slam=False, sway=0):
    """tilt: 갓 기울기(도, + 앞으로). arms: down | up | lift. spores: 주름 발광 포자 0~2."""
    c = Canvas(W, H)
    by = 74 + dy
    # 다리(짧고 뭉툭)
    for (x, ch), lift in zip(((62, 'f'), (88, 'k')), legs):
        c.poly([(x, by + 36), (x + 18, by + 36), (x + 19, G - lift), (x - 1, G - lift)], ch)
        c.ellipse(x + 9, G - 2 - lift, 12, 4, ch)
    # 줄기 몸통
    c.poly([(58, by + 40), (108, by + 40), (102, by - 6), (64, by - 6)], 's')
    # 줄기 턱받이(갓 아래 고리)
    c.poly([(60, by + 6), (106, by + 6), (110, by + 12), (56, by + 12)], 'r')
    c.ellipse(83, by + 38, 24, 6, 's')
    # 팔(뭉툭)
    A = {'down': [((62, by + 2), (52, by + 26)), ((104, by + 2), (114, by + 26))],
         'up': [((62, by), (48, by - 14)), ((104, by), (118, by - 14))],
         'lift': [((62, by + 4), (54, by + 40)), ((104, by + 4), (116, by + 40))]}[arms]
    for (a, b), ch in zip(A, ('q', 'a')):
        c.line([a, b], ch, 11)
        c.ellipse(b[0], b[1], 7, 6, ch)
    # 갓: 넓은 지붕(기울기 적용)
    t = math.radians(tilt)
    cx, cy = 83 + sway + math.sin(t) * 14, by - 10 + (1 - math.cos(t)) * 10
    def rot(x, y):
        dx, dy2 = x - cx, y - cy
        return (cx + dx * math.cos(t) - dy2 * math.sin(t), cy + dx * math.sin(t) + dy2 * math.cos(t))
    rim = []
    n = 30
    for i in range(n + 1):
        a = math.pi * i / n
        r = 66 + (3 if i % 3 == 0 else 0) - (4 if i % 7 == 3 else 0)
        rim.append(rot(cx - math.cos(a) * r, cy - math.sin(a) * 44))
    # 너덜너덜한 가장자리
    edge = []
    for i in range(14):
        x = cx + 66 - i * 10.2
        edge.append(rot(x, cy + 6 + (4 if i % 2 else 0)))
    c.poly(rim + edge, 'c')
    # 주름(갓 아랫면)
    c.poly([rot(cx - 58, cy + 2), rot(cx + 58, cy + 2), rot(cx + 40, cy + 9), rot(cx - 40, cy + 9)], 'g')
    ramps = {'r': STEM, 'f': far_of(STEM), 'k': STEM, 's': STEM, 'q': far_of(STEM), 'a': STEM, 'c': CAP, 'g': GILL}
    z = {'f': 0, 'q': 1, 'k': 2, 's': 3, 'r': 3.5, 'a': 4, 'g': 5, 'c': 6}
    img = render(c, ramps, z, OUTLINE, bias={'s': -0.15, 'c': -0.05})
    pen = Pen(img)
    p = pen.p
    # 크림 반점
    for x, y, r in ((-40, -16, 6), (-14, -30, 7), (18, -26, 6), (44, -12, 5), (-2, -10, 4), (-28, -4, 4), (30, -4, 4)):
        X, Y = rot(cx + x, cy + y)
        for yy in range(int(Y - r), int(Y + r) + 1):
            for xx in range(int(X - r), int(X + r) + 1):
                if (xx - X) ** 2 + ((yy - Y) * 1.3) ** 2 <= r * r and c.grid[yy][xx] == 'c' and img.getpixel((xx, yy)) != OUTLINE:
                    p(xx, yy, SPOT[4] if (xx - X) + (yy - Y) < 0 else SPOT[2])
    # 갓 위 정원: 이끼 띠, 작은 버섯, 꽃
    for i in range(6, n - 5):
        x, y = rim[i]
        for k in range(1, 5):
            X, Y = round(x), round(y) + k
            if 0 <= Y < H and c.grid[Y][X] == 'c' and img.getpixel((X, Y)) != OUTLINE:
                p(X, Y, MOSS[min(3, (i + k) % 3 + (1 if k <= 2 else 0))])
    for i, kind in ((9, 'm'), (13, 'f'), (17, 'm'), (21, 'f'), (11, 'f'), (19, 'f')):
        x, y = rim[i]
        x, y = round(x), round(y)
        if kind == 'm':
            pen.stamp(x - 4, y - 8, ["..OOOOO..", ".OrrrrrO.", "OrrwrrrrO", "OOOOOOOOO", "...OsO...", "...OsO...", "...OsO..."], {'O': OUTLINE, 'r': FLOWER[0], 'w': FLOWER[2], 's': STEM[4]})
        else:
            pen.stamp(x - 2, y - 4, [".f.f.", "fffff", ".fcf.", "fffff", ".f.f."], {'f': FLOWER[2], 'c': FLOWER[1]})
    # 주름 결
    for k in range(-54, 55, 4):
        X, Y = rot(cx + k, cy + 5)
        if c.grid[round(Y)][round(X)] == 'g':
            p(round(X), round(Y), GILL[1])
    # 눈(갓 그늘 아래, 졸린 노란 빛)
    ey = by - 2
    for ex in (74, 90):
        if eyes == 'sleepy':
            pen.stamp(ex - 2, ey, ["OOOOO", ".EEE."], {'O': OUTLINE, 'E': EYE})
        elif eyes == 'open':
            pen.stamp(ex - 2, ey - 1, [".OOO.", "OEEEO", "OEeEO", ".OOO."], {'O': OUTLINE, 'E': EYE, 'e': hexc('fff6c0')})
        else:
            pen.stamp(ex - 2, ey, ["OOOOO"], {'O': EYE_D})
    for x in range(64, 104):
        if c.grid[by - 6][x] == 's':
            p(x, by - 6, STEM[0]); p(x, by - 5, STEM[1])
    # 발광 포자
    for k in range(spores * 6):
        X, Y = rot(cx - 50 + k * 9, cy + 11 + (k % 3) * 4)
        p(round(X), round(Y), SPORE[k % 2])
        p(round(X) + 1, round(Y), SPORE[0])
    if slam:
        fx = round(cx + 60)
        for k in range(-16, 17, 4):
            p(fx + k, G - 1, SPOT[4]); p(fx + k + 1, G - 3 - abs(k) // 6, SPORE[0])
    return img, G


POSES = [
    dict(),
    dict(dy=1, sway=1, eyes='blink'),
    dict(legs=(5, 0), sway=2, tilt=3),
    dict(legs=(0, 5), sway=-1, tilt=-3, dy=-1),
    dict(tilt=-14, arms='up', eyes='open', spores=1),
    dict(tilt=-18, arms='up', eyes='open', spores=2, dy=-1),
    dict(tilt=34, arms='down', eyes='open', spores=1, dy=16, slam=True),
    dict(tilt=32, arms='lift', eyes='sleepy', dy=15),
    dict(tilt=32, arms='lift', eyes='blink', dy=15),
]
if __name__ == '__main__':
    make_enemy('mushroom_giant', build, POSES, HERE, anchor_x=BX)
