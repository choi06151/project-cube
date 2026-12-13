"""프리즘 눈알(수정 지대 사수) 완성형 도트. 크기 1.0 → 틀 꼭대기~아래 약 40px, 땅 위에 떠 있다. 팔면체 수정 틀 한가운데 사람 머리만 한 눈알,
투명한 하늘색 틀, 진홍색 눈동자, 틀 모서리에서 위성처럼 도는 작은 결정 넷. 조준하면 눈동자가 가늘어지고 붉은 실선, 쏘기 직전 위성이 눈앞에 일렬로 선다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 72, 64
G = 61
BX = 32
OUTLINE = style_outline(215)
FRAME = style_ramp(196, 0.34, 0.12, cool=0.0, values=(0.36, 0.50, 0.64, 0.77, 0.88, 0.96))
WHITE = style_ramp(30, 0.08, 0.02, values=(0.50, 0.63, 0.74, 0.83, 0.90, 0.96))
IRIS = style_ramp(352, 0.66, 0.48, cool=0.0)
SAT = style_ramp(282, 0.40, 0.2, values=(0.40, 0.54, 0.68, 0.80, 0.90, 0.97))
LASER = hexc('ff3a4a'); LASER_HI = hexc('ffd0d6')
STEAM = hexc('e8f4fa')


def build(dy=0, look=(0, 0), pupil='round', orbit=0.0, line=False, beam=False, shut=False, steam=False, sats='orbit'):
    """pupil: round | slit. sats: orbit | row(눈앞에 일렬)."""
    c = Canvas(W, H)
    cx, cy = BX, 24 + dy
    # 팔면체 틀(앞에서 본 마름모 + 가운데 가로 모서리)
    c.poly([(cx, cy - 20), (cx + 15, cy), (cx, cy + 20), (cx - 15, cy)], 'f')
    # 눈알
    c.ellipse(cx + look[0] * 0.5, cy + look[1] * 0.5, 9, 9, 'e')
    ramps = {'f': FRAME, 'e': WHITE}
    img = render(c, ramps, {'f': 0, 'e': 1}, OUTLINE, bias={'f': -0.15, 'e': -0.15})
    pen = Pen(img)
    p = pen.p
    # 틀 모서리 선(투명한 수정 느낌)
    for t in range(-14, 15):
        p(cx + t, cy, FRAME[5] if abs(t) > 9 else FRAME[4])
    for t in range(0, 20):
        p(cx - 15 + t * 15 // 20, cy - t, FRAME[5]) if t > 0 else None
    # 눈동자
    ix, iy = round(cx + look[0] + 1), round(cy + look[1])
    if shut:
        for x in range(cx - 7, cx + 8):
            p(x, cy, OUTLINE); p(x, cy - 1, WHITE[2])
    elif pupil == 'round':
        for y in range(iy - 4, iy + 5):
            for x in range(ix - 4, ix + 5):
                d = (x - ix) ** 2 + (y - iy) ** 2
                if d <= 16:
                    p(x, y, IRIS[1] if d > 9 else IRIS[3])
        for y in range(iy - 1, iy + 2):
            p(ix, y, OUTLINE); p(ix + 1, y, OUTLINE)
        p(ix - 2, iy - 2, WHITE[5])
    else:
        for y in range(iy - 4, iy + 5):
            for x in range(ix - 4, ix + 5):
                if (x - ix) ** 2 + (y - iy) ** 2 <= 16:
                    p(x, y, IRIS[3])
        for y in range(iy - 4, iy + 5):
            p(ix, y, OUTLINE)
        p(ix - 2, iy - 2, WHITE[5])
    # 위성 결정 넷
    sat_pts = []
    if sats == 'orbit':
        for k in range(4):
            a = orbit + k * math.pi / 2
            sat_pts.append((cx + math.cos(a) * 22, cy + math.sin(a) * 9 - 2))
    else:
        for k in range(4):
            sat_pts.append((cx + 16 + k * 6, cy))
    for x, y in sat_pts:
        pen.stamp(round(x) - 2, round(y) - 3, ["..O..", ".OsO.", "OssSO", "OsSSO", ".OSO.", "..O.."], {'O': OUTLINE, 's': SAT[5], 'S': SAT[2]})
    if line:
        for x in range(cx + 12, W):
            if (x // 2) % 2 == 0:
                p(x, cy, LASER)
    if beam:
        for x in range(cx + 10, W):
            for d in (-2, -1, 0, 1, 2):
                p(x, cy + d, LASER_HI if abs(d) < 1 else LASER)
    if steam:
        for x, y in ((cx - 6, cy - 22), (cx + 4, cy - 23), (cx - 1, cy - 26)):
            p(x, y, STEAM)
    return img, G


POSES = [
    dict(look=(-2, 0), orbit=0.0),
    dict(look=(2, 1), orbit=0.6, dy=1),
    dict(look=(3, 0), orbit=1.2),
    dict(look=(3, 0), orbit=1.8, dy=-1),
    dict(look=(3, 0), pupil='slit', line=True, orbit=0.3),
    dict(look=(3, 0), pupil='slit', line=True, sats='row'),
    dict(look=(3, 0), pupil='slit', beam=True, sats='row'),
    dict(shut=True, steam=True, orbit=0.9, dy=2),
    dict(shut=True, steam=True, orbit=0.9, dy=2),
]
if __name__ == '__main__':
    make_enemy('prism_eye', build, POSES, HERE, anchor_x=BX)
