"""선인장 사수(사막 사수) 완성형 도트. 크기 1.4 → 모자~뿌리 약 60px. 굵은 기둥 몸에 양팔을 위로 꺾어 든 모양, 짙은 초록,
세로 골마다 흰 가시, 챙 넓은 밀짚 솜브레로와 그 옆 분홍 꽃 한 송이, 검은 구멍 셋으로 된 눈과 입.
쏘기 전 몸통이 부풀고 가시가 곧추선다. 쏘고 나면 가시가 없어 매끈하고 홀쭉하다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 76, 76
G = 72
BX = 36
OUTLINE = style_outline(130)
GREEN = style_ramp(128, 0.44, 0.26)
STRAW = style_ramp(42, 0.44, 0.22)
SAND = style_ramp(40, 0.34, 0.16)
SPINE = hexc('f4f0e0')
FLOWER = hexc('f07ab0'); FLOWER_C = hexc('ffd860')
HOLE = hexc('101a10')


def build(puff=0, spines=1, droop=False, hat_tilt=0, flower=0, shots=False, sway=0):
    """puff: 몸 부풀기 0~2. spines: 0 없음 / 1 누움 / 2 곧추섬."""
    c = Canvas(W, H)
    rw = 8 + puff * 1.5 - (2 if droop else 0)
    top = 22
    # 흙
    c.ellipse(BX, G - 1, 12, 2.5, 'm')
    # 몸 기둥(위가 둥근)
    c.poly([(BX - rw, G - 2), (BX + rw, G - 2), (BX + rw, top + rw), (BX - rw, top + rw)], 'b')
    c.ellipse(BX, top + rw, rw, rw, 'b')
    # 팔: 옆으로 나와 위로 꺾임(처지면 아래로)
    arm_h = -14 if not droop else 6
    for s in (-1, 1):
        y0 = 44 - (4 if s > 0 else 0)
        x0 = BX + s * (rw - 1)
        x1 = BX + s * (rw + 9)
        c.line([(x0, y0), (x1, y0), (x1, y0 + arm_h)], 'a' if s > 0 else 'q', 7 - (2 if droop else 0))
        c.ellipse(x1, y0 + arm_h, (7 - (2 if droop else 0)) / 2, (7 - (2 if droop else 0)) / 2, 'a' if s > 0 else 'q')
    # 솜브레로
    hx = BX + hat_tilt
    c.poly([(hx - 17, top + 1), (hx + 17, top + 1 + hat_tilt * 0.5), (hx + 14, top + 4 + hat_tilt * 0.5), (hx - 14, top + 4)], 's')
    c.poly([(hx - 7, top + 1), (hx - 5, top - 9), (hx + 5, top - 9), (hx + 7, top + 1)], 's')
    ramps = {'m': SAND, 'b': GREEN, 'a': GREEN, 'q': far_of(GREEN), 's': STRAW}
    z = {'m': 0, 'q': 1, 'b': 2, 'a': 3, 's': 4}
    img = render(c, ramps, z, OUTLINE, bias={'s': -0.2, 'm': -0.2})
    pen = Pen(img)
    p = pen.p
    # 세로 골
    for gx in range(int(BX - rw + 3), int(BX + rw), 4):
        for y in range(top + 6, G - 2):
            if c.grid[y][gx] == 'b':
                p(gx, y, GREEN[1])
    # 가시: 골을 따라
    if spines:
        for gx in range(int(BX - rw + 3), int(BX + rw), 4):
            for y in range(top + 9, G - 4, 5):
                if c.grid[y][gx] == 'b':
                    if spines == 2:
                        d = -1 if gx < BX else 1
                        p(gx + d, y, SPINE); p(gx + d * 2, y - 1, SPINE)
                    else:
                        p(gx + 1, y, SPINE)
        for (gx, gy) in ((BX + rw + 9, 36), (BX - rw - 9, 40)):
            for y in range(gy - 8, gy + 4, 4):
                p(round(gx) + (1 if spines == 2 else 0), y, SPINE)
    # 얼굴: 검은 구멍 셋
    fy = top + 12
    for ex in (BX - 3, BX + 3):
        pen.stamp(ex - 1, fy, ["OO", "OO"] if not droop else ["OO"], {'O': HOLE})
    pen.stamp(BX - 1, fy + 5, ["OO", "OO", "OO"] if puff else ["OO", "OO"], {'O': HOLE})
    # 밀짚 짜임 줄
    for x in range(hx - 15, hx + 15, 3):
        p(x, top + 2, STRAW[1])
    for y in range(top - 7, top, 3):
        for x in range(hx - 4, hx + 5):
            p(x, y, STRAW[2])
    # 꽃(모자 옆)
    fx, fy2 = hx + 9, top - 2 + flower
    pen.stamp(fx - 2, fy2 - 2, [".f.f.", "fffff", ".fcf.", "fffff", ".f.f."], {'f': FLOWER, 'c': FLOWER_C})
    if shots:
        for k in range(8):
            a = math.radians(k * 45)
            for r in (rw + 12, rw + 15):
                x, y = round(BX + math.cos(a) * r), round(46 + math.sin(a) * r)
                p(x, y, SPINE)
                p(round(BX + math.cos(a) * (r + 1)), round(46 + math.sin(a) * (r + 1)), SPINE)
    return img, G


POSES = [
    dict(),
    dict(flower=1, hat_tilt=0),
    dict(hat_tilt=1),
    dict(hat_tilt=2, flower=1),
    dict(puff=1, spines=2),
    dict(puff=2, spines=2, hat_tilt=-1),
    dict(puff=0, spines=0, shots=True),
    dict(droop=True, spines=0, flower=1),
    dict(droop=True, spines=0, flower=1),
]
if __name__ == '__main__':
    make_enemy('cactus_archer', build, POSES, HERE, anchor_x=BX)
