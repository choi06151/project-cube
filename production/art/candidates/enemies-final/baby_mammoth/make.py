"""꼬마 매머드(설원 사수) 완성형 도트. 크기 1.0 → 눈 뭉치~발 약 40px. 둥근 몸, 기둥 같은 짧은 다리, 눈을 덮는 긴 갈색 털,
머리 꼭대기 털 뭉치에 소복한 눈, 짧고 흰 엄니, 통통한 코. 눈을 빨아들이면 코가 부풀고 볼이 푸르게 빛난다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 72, 52
G = 48
BX = 32
OUTLINE = style_outline(24)
FUR = style_ramp(24, 0.46, 0.22)
SNOW = style_ramp(215, 0.14, 0.03, cool=0.05, values=(0.42, 0.56, 0.69, 0.80, 0.88, 0.95))
TUSK = style_ramp(42, 0.22, 0.06)
GLOW = hexc('8fd8ff'); GLOW_HI = hexc('e0f6ff')
EYE = hexc('1e1418')


def build(dy=0, trunk='rest', legs=(0, 0, 0, 0), puff=0, glow=0, ear=0, head=(0, 0), sneeze=False, shots=0):
    """trunk: rest | down(눈에 박음) | up(들어 뿜음) | droop."""
    c = Canvas(W, H)
    hx, hy = head
    by = 28 + dy
    # 다리(굵은 기둥)
    for (x, ch), lift in zip(((18, 'f'), (36, 'f'), (23, 'k'), (41, 'k')), legs):
        c.poly([(x, by + 6), (x + 7, by + 6), (x + 7, G - lift), (x, G - lift)], ch)
    # 몸통(둥글게) + 늘어진 털 자락
    c.ellipse(30, by, 17, 12, 'b')
    for i, x in enumerate(range(15, 47, 4)):
        c.poly([(x, by + 6), (x + 4, by + 6), (x + 2.5, by + 13 + (i % 2))], 'b')
    # 꼬리
    c.line([(13, by - 3), (10, by + 2)], 'b', 3)
    # 머리
    X, Y = 46 + hx, by - 6 + hy
    c.ellipse(X, Y, 10.5, 10, 'h')
    # 귀(팔랑)
    c.ellipse(X - 6, Y + 1 - ear, 4, 5.5, 'e')
    # 코
    T = {'rest': [(X + 6, Y + 2), (X + 10, Y + 8), (X + 10, Y + 14), (X + 12, Y + 17)],
         'down': [(X + 6, Y + 2), (X + 11, Y + 9), (X + 12, G - 6), (X + 12, G - 1)],
         'up': [(X + 6, Y + 1), (X + 12, Y - 2), (X + 16, Y - 7), (X + 19, Y - 10)],
         'droop': [(X + 5, Y + 3), (X + 8, Y + 10), (X + 8, Y + 16), (X + 6, Y + 18)]}[trunk]
    c.line(T, 't', 5.2 + (1.2 if puff else 0))
    # 머리 꼭대기 털 뭉치와 눈
    c.ellipse(X - 1, Y - 9, 6, 4, 'm')
    c.ellipse(X - 1, Y - 12, 6.5, 3.4, 's')
    ramps = {'f': far_of(FUR), 'k': FUR, 'b': FUR, 'h': FUR, 'e': far_of(FUR), 't': FUR, 'm': FUR, 's': SNOW}
    z = {'f': 0, 'b': 1, 'k': 2, 'e': 3, 'h': 4, 't': 5, 'm': 6, 's': 7}
    img = render(c, ramps, z, OUTLINE, bias={'s': -0.4})
    pen = Pen(img)
    p = pen.p
    # 긴 털 결: 몸과 머리에 짧은 세로 줄
    for x in range(16, 46, 3):
        for y in range(by - 6, by + 8, 5):
            if c.grid[y][x] == 'b':
                p(x, y, FUR[1]); p(x, y + 1, FUR[1])
    # 눈을 덮는 앞머리 털(눈은 반쯤만)
    for x in range(X - 1, X + 6):
        p(x, Y - 3, FUR[1])
    p(X + 4, Y - 1, EYE); p(X + 5, Y - 1, EYE)
    # 엄니(짧고 흰)
    tx, ty = X + 5, Y + 6
    pen.stamp(tx, ty, ["OTT", ".OTT", "..OO"], {'O': OUTLINE, 'T': TUSK[4]})
    # 볼 빛
    if glow:
        for x, y in ((X + 2, Y + 3), (X + 3, Y + 3), (X + 2, Y + 4), (X + 3, Y + 4), (X + 1, Y + 4)):
            p(x, y, GLOW_HI if glow == 2 else GLOW)
        if puff:
            for x, y in T[1:]:
                p(round(x) - 1, round(y), GLOW)
    # 코끝 눈가루
    if trunk == 'down':
        for x, y in ((X + 9, G - 1), (X + 15, G - 2), (X + 14, G), (X + 10, G - 3)):
            p(x, y, SNOW[5])
    if trunk == 'up':
        ex, ey = T[-1]
        for k in range(shots):
            cx, cy = ex + 4 + k * 6, ey - 2 - k * 2
            pen.stamp(int(cx) - 1, int(cy) - 1, [".O.", "OsO", ".O."], {'O': OUTLINE, 's': SNOW[5]})
    if sneeze:
        for x, y in ((X + 9, Y + 20), (X + 12, Y + 19), (X + 11, Y + 22)):
            p(x, y, SNOW[5])
    return img, G


POSES = [
    dict(),
    dict(dy=1, ear=2, head=(0, 1)),
    dict(legs=(3, 0, 0, 3), dy=-1, ear=1),
    dict(legs=(0, 3, 3, 0), ear=-1),
    dict(trunk='down', head=(1, 3)),
    dict(trunk='down', head=(1, 3), puff=1, glow=2),
    dict(trunk='up', head=(0, -1), glow=1, shots=1),
    dict(trunk='droop', sneeze=True, dy=1),
    dict(trunk='droop', sneeze=True, dy=1),
]
if __name__ == '__main__':
    make_enemy('baby_mammoth', build, POSES, HERE, anchor_x=BX)
