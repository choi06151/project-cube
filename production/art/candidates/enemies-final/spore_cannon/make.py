"""포자 대포(버섯 숲 사수) 완성형 도트. 크기 1.5 → 갓 끝~뿌리 약 60px. 굵고 짧은 줄기 위에 갓이 위로 나팔처럼 벌어짐,
갓 바깥 주황·안쪽 주름 노랑, 줄기에 반쯤 감긴 눈 둘과 꾹 다문 입, 발치의 새끼 버섯 서넛. 쏘기 전 줄기가 아래에서 위로 꿀렁이며 부풀고 갓 안쪽이 초록빛으로 밝아진다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 76, 72
G = 68
BX = 36
OUTLINE = style_outline(20)
CAP = style_ramp(26, 0.60, 0.44, cool=0.03)
GILL = style_ramp(48, 0.50, 0.30, cool=0.03)
STEM = style_ramp(40, 0.22, 0.08)
BABY = style_ramp(330, 0.36, 0.2)
GLOW = [hexc('5ae07a'), hexc('a8ff9a'), hexc('eaffd8')]
DUST = hexc('d8e8a0')
EYE = hexc('1e1418')


def build(bulge=-1.0, bulge_r=0.0, glow=0, tilt=0, shot=False, slim=False, dust=1, eyes='half', mouth='shut'):
    """bulge: 줄기 부푼 곳의 높이(0 아래 ~ 1 위, -1 없음). glow: 갓 안쪽 초록 0~2."""
    c = Canvas(W, H)
    # 새끼 버섯
    for x, h in ((BX - 16, 5), (BX - 11, 3), (BX + 14, 4), (BX + 19, 3)):
        c.poly([(x - 0.8, G), (x + 0.8, G), (x + 0.8, G - h), (x - 0.8, G - h)], 'y')
        c.ellipse(x, G - h, 2.6, 1.8, 'z')
    # 줄기(굵고 짧게) + 꿀렁이는 부푼 곳
    top = 34
    for y in range(top, G):
        t = (G - y) / (G - top)
        hw = (9 if not slim else 7) + (2 - t * 1.5)
        if bulge >= 0:
            hw += bulge_r * math.exp(-((t - bulge) / 0.16) ** 2)
        for x in range(int(BX - hw), int(BX + hw) + 1):
            c.set(x, y, 's')
    # 갓: 위로 벌어진 나팔(바깥 주황, 안쪽 노란 주름이 보임)
    cx = BX + tilt
    c.poly([(BX - 8, top + 2), (BX + 8, top + 2), (cx + 20, top - 16), (cx + 14, top - 19), (cx - 14, top - 19), (cx - 20, top - 16)], 'c')
    c.ellipse(cx, top - 17.5, 17, 4.2, 'g')
    ramps = {'y': STEM, 'z': BABY, 's': STEM, 'c': CAP, 'g': GILL}
    z = {'y': 0, 'z': 1, 's': 2, 'c': 3, 'g': 4}
    img = render(c, ramps, z, OUTLINE, bias={'s': -0.2, 'g': -0.1, 'c': -0.25})
    pen = Pen(img)
    p = pen.p
    # 주름 줄(안쪽)
    for k in range(-14, 15, 3):
        for d in range(-2, 3):
            x, y = cx + k, top - 17 + d
            if c.grid[y][x] == 'g' and img.getpixel((x, y)) != OUTLINE:
                p(x, y, GILL[1])
    if glow:
        for y in range(top - 21, top - 13):
            for x in range(cx - 14, cx + 15):
                if c.grid[y][x] == 'g' and img.getpixel((x, y)) != OUTLINE and (x + y) % (3 - glow) == 0:
                    p(x, y, GLOW[glow])
    # 갓 바깥 줄무늬
    for k in range(-3, 4):
        for i in range(18):
            t = i / 17
            x = round(BX + k * 2.2 + (cx + k * 5.5 - BX - k * 2.2) * t)
            y = round(top + 1 - 19 * t)
            if c.grid[y][x] == 'c' and img.getpixel((x, y)) != OUTLINE and i % 2:
                p(x, y, CAP[1])
    # 얼굴: 반쯤 감긴 눈, 꾹 다문 입
    fy = top + 10
    for ex in (BX - 5, BX + 3):
        if eyes == 'half':
            pen.stamp(ex, fy, ["OOO", ".EE"], {'O': OUTLINE, 'E': EYE})
        else:
            pen.stamp(ex, fy - 1, ["EEE", "EwE", "EEE"], {'E': EYE, 'w': STEM[5]})
    if mouth == 'shut':
        for x in range(BX - 2, BX + 3):
            p(x, fy + 6, OUTLINE)
    else:
        pen.stamp(BX - 2, fy + 5, ["OOOO", "OOOO"], {'O': OUTLINE})
    # 가루
    for k in range(dust):
        for x, y in ((cx - 6, top - 22), (cx + 4, top - 24), (cx, top - 27)):
            p(x + k * 3, y - k * 4, DUST)
    if shot:
        pen.stamp(cx - 3, top - 34, ["..OOO..", ".OgGgO.", "OgGGGgO", "OgGGGgO", ".OgggO.", "..OOO.."], {'O': OUTLINE, 'g': GLOW[0], 'G': GLOW[1]})
        for x, y in ((cx - 8, top - 26), (cx + 8, top - 27), (cx - 5, top - 30), (cx + 6, top - 31)):
            p(x, y, GLOW[2])
    return img, G


POSES = [
    dict(),
    dict(dust=2, tilt=1),
    dict(tilt=2),
    dict(tilt=3),
    dict(bulge=0.15, bulge_r=4, glow=1, eyes='open'),
    dict(bulge=0.75, bulge_r=4, glow=2, eyes='open'),
    dict(glow=1, shot=True, tilt=2, eyes='open', mouth='open'),
    dict(slim=True, dust=0, eyes='half'),
    dict(slim=True, dust=0, eyes='half'),
]
if __name__ == '__main__':
    make_enemy('spore_cannon', build, POSES, HERE, anchor_x=BX)
