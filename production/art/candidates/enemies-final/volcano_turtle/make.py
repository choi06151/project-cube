"""화산 거북(화산 사수) 완성형 도트. 크기 0.9 → 연기 아래 분화구~발 약 36px. 원뿔 분화구 등껍질(꼭대기에서 가는 연기), 적갈색 화산암 껍질에
검게 굳은 용암 줄기, 짧은 회색 다리와 머리, 반쯤 감긴 졸린 눈. 쏘기 전 분화구 속이 붉게 끓어오른다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 64, 52
G = 47
BX = 30
OUTLINE = style_outline(12)
SHELL = style_ramp(12, 0.48, 0.24)
SKIN = style_ramp(230, 0.12, 0.05)
LAVA = [hexc('5a1810'), hexc('c43a1a'), hexc('ff7a2a'), hexc('ffc04a'), hexc('fff0a0')]
SMOKE = [hexc('8a8490'), hexc('b4aeb8'), hexc('dcd8de')]
EYE = hexc('1e1418')


def build(dy=0, head='out', legs=0, boil=0, smoke=1, bomb=False, cough=False, jolt=0):
    """head: out | in(집어넣음). boil: 0 어두움 / 1 붉음 / 2 끓어오름. jolt: 껍질 들썩임."""
    c = Canvas(W, H)
    sy = G - 8 + dy - jolt
    # 다리
    if head == 'out':
        for x, ch, ph in ((18, 'f', 1), (38, 'f', -1), (22, 'k', -1), (42, 'k', 1)):
            sw = legs * ph * 2
            c.poly([(x, sy), (x + 6, sy), (x + 6 + sw, G), (x + sw, G)], ch)
        # 머리·목
        hy = sy - 2 + (2 if cough else 0)
        c.line([(44, sy - 1), (52, hy - 1)], 'h', 6)
        c.ellipse(54, hy - 2, 5.5, 4.2, 'h')
    else:
        for x in (20, 40):
            c.poly([(x, sy), (x + 5, sy), (x + 5, G - 1), (x, G - 1)], 'f')
    # 껍질: 원뿔(분화구) — 위가 잘린 사다리꼴 + 둥근 아랫단
    c.poly([(10, sy + 1), (50, sy + 1), (40, sy - 22), (21, sy - 22)], 's')
    c.ellipse(30, sy, 21, 5, 's')
    # 분화구 입
    c.ellipse(30.5, sy - 22, 9.5, 2.6, 'c')
    ramps = {'f': far_of(SKIN), 'k': SKIN, 'h': SKIN, 's': SHELL, 'c': far_of(SHELL)}
    z = {'f': 0, 's': 1, 'k': 2, 'h': 3, 'c': 4}
    img = render(c, ramps, z, OUTLINE, bias={'s': -0.05})
    pen = Pen(img)
    p = pen.p
    # 굳은 용암 줄기(검게 흘러내린 자국)
    for x0, ln in ((24, 14), (31, 18), (37, 12), (19, 8)):
        for i in range(ln):
            x = x0 + (i // 5) * (1 if x0 > 30 else -1)
            y = sy - 21 + i
            if c.grid[y][x] == 's':
                p(x, y, SHELL[0]); 
                if c.grid[y][x + 1] == 's':
                    p(x + 1, y, SHELL[1])
    # 분화구 속
    cx, cy = 30, sy - 22
    col = [LAVA[0], LAVA[1], LAVA[2]][boil]
    for x in range(cx - 7, cx + 9):
        for y in range(cy - 1, cy + 2):
            if c.grid[y][x] == 'c':
                p(x, y, col)
    if boil == 2:
        for x, y in ((cx - 3, cy - 2), (cx + 2, cy - 3), (cx + 5, cy - 2), (cx, cy - 4)):
            p(x, y, LAVA[3])
        p(cx + 1, cy - 1, LAVA[4])
    # 연기 / 화산탄
    for k in range(smoke):
        for i, (x, y) in enumerate(((cx + 1, cy - 4), (cx + 2, cy - 6), (cx + 1, cy - 8), (cx + 3, cy - 10))):
            p(x + k, y - k * 5, SMOKE[min(2, i // 2 + k)])
    if bomb:
        pen.stamp(cx - 2, cy - 14, [".OOO.", "OlLlO", "OLlLO", "OlLlO", ".OOO."], {'O': OUTLINE, 'l': LAVA[2], 'L': LAVA[3]})
        for x, y in ((cx - 4, cy - 5), (cx + 5, cy - 6), (cx - 6, cy - 3), (cx + 7, cy - 3)):
            p(x, y, LAVA[3])
    # 얼굴: 졸린 반쯤 감긴 눈
    if head == 'out':
        hy = sy - 2 + (2 if cough else 0)
        ex, ey = 55, hy - 3
        p(ex, ey, EYE); p(ex + 1, ey, EYE); p(ex, ey - 1, SKIN[1]); p(ex + 1, ey - 1, SKIN[1])
        p(59, hy - 1, OUTLINE)
        if cough:
            for x, y in ((61, hy - 2), (63, hy - 4), (62, hy - 6)):
                p(x, y, SMOKE[1])
    return img, G


POSES = [
    dict(smoke=1),
    dict(smoke=2, dy=1),
    dict(legs=1, smoke=1),
    dict(legs=-1, smoke=1),
    dict(head='in', boil=1, smoke=0),
    dict(head='in', boil=2, smoke=0, jolt=1),
    dict(head='in', boil=2, bomb=True, jolt=3),
    dict(cough=True, smoke=2),
    dict(cough=True, smoke=2),
]
if __name__ == '__main__':
    make_enemy('volcano_turtle', build, POSES, HERE, anchor_x=BX)
