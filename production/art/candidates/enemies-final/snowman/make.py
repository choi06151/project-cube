"""꼬마 눈사람단(설원 떼) 완성형 도트. 크기 0.5 → 양동이~바닥 약 24px. 눈덩이 둘, 나뭇가지 팔, 양동이 모자, 목도리,
석탄 눈과 삐뚤게 꽂힌 당근 코. 구르기 직전 석탄 눈이 붉게 달아오른다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy, thin_line

W, H = 40, 32
G = 29
BX = 20
OUTLINE = style_outline(225)
SNOW = style_ramp(215, 0.16, 0.03, cool=0.05, values=(0.42, 0.56, 0.69, 0.80, 0.88, 0.95))
BUCKET = style_ramp(205, 0.36, 0.18)
SCARF = style_ramp(352, 0.58, 0.40, cool=0.05)
STICK = style_ramp(26, 0.45, 0.3)[1]
CARROT = hexc('f08a32'); CARROT_D = hexc('b85a1e')
COAL = hexc('2a2430'); HOT = hexc('ff5a2a'); HOT_HI = hexc('ffc070')


def build(dy=0, head=(0, 0), arms='down', eyes='coal', ball=False, dizzy=False, spin=0):
    """arms: down | up | back. ball: 머리를 박고 공이 되어 구름."""
    c = Canvas(W, H)
    if ball:
        c.ellipse(BX, G - 8, 8.5, 8.5, 'b')
        img = render(c, {'b': SNOW}, {'b': 0}, OUTLINE, bias={'b': -0.1})
        pen = Pen(img)
        p = pen.p
        # 구르는 공: 목도리 띠와 당근이 돌아간다
        a = math.radians(spin)
        for t in range(-7, 8):
            x = round(BX + math.cos(a) * t)
            y = round(G - 8 + math.sin(a) * t)
            if c.grid[y][x] == 'b':
                p(x, y, SCARF[3]); 
        nx, ny = round(BX + math.cos(a + 1.6) * 6), round(G - 8 + math.sin(a + 1.6) * 6)
        p(nx, ny, CARROT); p(nx + 1, ny, CARROT_D)
        for x, y in ((BX - 12, G - 10), (BX - 13, G - 6), (BX - 11, G - 3)):
            p(x, y, SNOW[4]); p(x - 1, y, SNOW[3])
        return img, G
    hx, hy = head
    # 아래 눈덩이, 위 눈덩이
    c.ellipse(BX, G - 6 + dy * 0.5, 7.5, 6.5, 'b')
    c.ellipse(BX + hx, G - 15 + dy + hy, 5.5, 5.2, 'h')
    # 양동이 모자(살짝 기울어짐)
    X, Y = BX + hx, G - 20 + dy + hy
    c.poly([(X - 4, Y + 1), (X + 4, Y + 1), (X + 3, Y - 5), (X - 3, Y - 5)], 'k')
    c.poly([(X - 5, Y + 2.5), (X + 5, Y + 2.5), (X + 5, Y + 0.5), (X - 5, Y + 0.5)], 'k')
    # 목도리(끝이 뒤로)
    c.poly([(BX - 5 + hx * 0.5, G - 11 + dy), (BX + 5 + hx * 0.5, G - 11 + dy), (BX + 5 + hx * 0.5, G - 9 + dy), (BX - 5 + hx * 0.5, G - 9 + dy)], 's')
    c.poly([(BX - 4, G - 10 + dy), (BX - 8, G - 6 + dy), (BX - 6, G - 5 + dy), (BX - 2, G - 9 + dy)], 's')
    img = render(c, {'b': SNOW, 'h': SNOW, 'k': BUCKET, 's': SCARF}, {'b': 0, 'h': 1, 's': 2, 'k': 3}, OUTLINE, bias={'b': -0.1, 'h': -0.15})
    pen = Pen(img)
    p = pen.p
    # 석탄 눈과 당근 코, 석탄 단추
    ex, ey = X + 1, G - 16 + dy + hy
    for x in (ex - 1, ex + 2):
        if eyes == 'coal':
            p(x, ey, COAL)
        elif eyes == 'hot':
            p(x, ey, HOT); p(x, ey - 1, HOT_HI)
        else:
            p(x - 1, ey - 1, COAL); p(x + 1, ey + 1, COAL); p(x, ey, COAL); p(x + 1, ey - 1, COAL); p(x - 1, ey + 1, COAL)
    p(ex + 3, ey + 2, CARROT); p(ex + 4, ey + 2, CARROT); p(ex + 5, ey + 3, CARROT_D)
    for y in (G - 7, G - 4):
        p(BX + 1 + hx // 2, y + dy // 2, COAL)
    # 양동이 줄무늬
    for x in range(X - 3, X + 3):
        p(x, Y - 2, BUCKET[2])
    # 나뭇가지 팔
    sh = [(BX - 6, G - 9 + dy), (BX + 6, G - 9 + dy)]
    ends = {'down': [(-12, -5), (12, -5)], 'up': [(-11, -16), (11, -16)], 'back': [(-13, -11), (5, -15)]}[arms]
    for (sx, sy), (ox, oy) in zip(sh, ends):
        e = (BX + ox, G + oy + dy)
        thin_line(pen, (sx, sy), e, STICK)
        p(e[0] + (1 if ox > 0 else -1), e[1] - 1, STICK)
    if dizzy:
        for x, y in ((X - 5, Y - 7), (X + 5, Y - 8), (X, Y - 9)):
            p(x, y, HOT_HI); p(x + 1, y, SNOW[5])
    return img, G


POSES = [
    dict(arms='down'),
    dict(arms='up', dy=-2),
    dict(head=(1, 0), arms='up'),
    dict(head=(-1, 0), arms='down', dy=-1),
    dict(head=(-2, 1), arms='back'),
    dict(head=(-3, 1), arms='back', eyes='hot'),
    dict(ball=True, spin=30),
    dict(head=(2, 1), arms='down', eyes='dizzy', dizzy=True),
    dict(head=(2, 1), arms='down', eyes='dizzy', dizzy=True),
]
if __name__ == '__main__':
    make_enemy('snowman', build, POSES, HERE, anchor_x=BX)
