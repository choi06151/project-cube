"""수정 박쥐 떼(수정 지대 떼) 완성형 도트. 크기 0.4 → 귀~발 약 17px, 땅 위에 떠서 난다. 솜뭉치 같은 작은 몸, 큰 귀, 짙은 남색 털,
얇은 보랏빛 결정판 날개막(빛이 비쳐 무지개), 접으면 종유석 같은 모양. 붉은 눈 두 점, 입 밖으로 나온 작은 송곳니."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 44, 40
G = 37
BX = 21
OUTLINE = style_outline(250)
FUR = style_ramp(238, 0.42, 0.24)
CRYSTAL = style_ramp(272, 0.42, 0.18, cool=0.0, values=(0.36, 0.50, 0.64, 0.77, 0.88, 0.96))
RAINBOW = [hexc('ff9ad0'), hexc('9ad8ff'), hexc('c8ff9a'), hexc('fff09a')]
EYE = hexc('ff3a4a'); EYE_OFF = hexc('5a1a2a')
FANG = hexc('f4f0ff')


def build(wings='up', dy=0, eyes='dim', dive=0, folded=False):
    """wings: up | down | spread | folded."""
    c = Canvas(W, H)
    cy = 14 + dy + dive
    if wings == 'folded' or folded:
        # 접은 날개: 몸을 감싼 종유석 모양(뾰족하게 아래로)
        c.poly([(BX - 5, cy - 2), (BX + 5, cy - 2), (BX + 3, cy + 8), (BX, cy + 13), (BX - 3, cy + 8)], 'w')
        c.ellipse(BX, cy - 2, 4, 3.5, 'b')
    else:
        WG = {'up': [(-2, 0), (-9, -8), (-16, -6), (-13, -1), (-15, 3), (-8, 2)],
              'down': [(-2, 0), (-9, 4), (-15, 10), (-11, 8), (-9, 11), (-5, 4)],
              'spread': [(-2, 0), (-10, -4), (-18, -2), (-14, 2), (-16, 6), (-7, 3)]}[wings]
        for s in (-1, 1):
            pts = [(BX + s * -x if s > 0 else BX + x, cy + y + (dive * 0.3 if s > 0 else 0)) for x, y in WG]
            c.poly(pts, 'w' if s > 0 else 'v')
        c.ellipse(BX, cy, 5, 4.5, 'b')
        # 귀
        c.poly([(BX - 4, cy - 2), (BX - 5, cy - 8), (BX - 1, cy - 4)], 'b')
        c.poly([(BX + 4, cy - 2), (BX + 5, cy - 8), (BX + 1, cy - 4)], 'b')
    ramps = {'w': CRYSTAL, 'v': far_of(CRYSTAL), 'b': FUR}
    img = render(c, ramps, {'v': 0, 'w': 1, 'b': 2}, OUTLINE, bias={'w': -0.15, 'b': -0.05})
    pen = Pen(img)
    p = pen.p
    # 날개막 무지개 반짝임
    k = 0
    for y in range(H):
        for x in range(W):
            if c.grid[y][x] in ('w', 'v') and img.getpixel((x, y)) != OUTLINE and (x * 3 + y * 7) % 13 == 0:
                p(x, y, RAINBOW[k % 4]); k += 1
    # 눈·송곳니
    ey = round(cy - (3 if (wings == 'folded' or folded) else 0))
    col = EYE if eyes == 'on' else EYE_OFF
    p(BX - 2, ey, col); p(BX + 2, ey, col)
    if eyes == 'on':
        p(BX - 2, ey - 1, hexc('ffc0c8')); p(BX + 2, ey - 1, hexc('ffc0c8'))
    p(BX - 1, ey + 2, FANG); p(BX + 1, ey + 2, FANG)
    return img, G


POSES = [
    dict(wings='up'),
    dict(wings='down', dy=2),
    dict(wings='up', dy=-1),
    dict(wings='down', dy=1),
    dict(wings='spread', eyes='on'),
    dict(wings='spread', eyes='on', dy=-2),
    dict(wings='up', eyes='on', dive=10),
    dict(wings='folded', dy=-2),
    dict(wings='folded', dy=-2),
]
if __name__ == '__main__':
    make_enemy('crystal_bat', build, POSES, HERE, anchor_x=BX)
