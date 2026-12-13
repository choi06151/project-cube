"""빙벽 사향소(빙판 중장) 완성형 도트. 크기 2.3 → 혹~털끝 약 92px. 땅에 닿는 긴 털이 몸을 덮어 낮고 넓은 사다리꼴.
짙은 고동색 털, 털끝마다 고드름. 이마에서 양옆으로 휘어 내린 뿔 사이에 두꺼운 얼음판 방패(공격 전 금이 가듯 밝은 선). 눈은 털에 가렸고 콧김만 하얗다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 156, 100
G = 96
BX = 72
OUTLINE = style_outline(22)
FUR = style_ramp(20, 0.40, 0.20, values=(0.16, 0.25, 0.36, 0.49, 0.62, 0.76))  # 짙은 고동색: 한 단 어둡게
HORN = style_ramp(36, 0.26, 0.08)
ICE = style_ramp(196, 0.48, 0.22, cool=0.0, values=(0.40, 0.54, 0.68, 0.80, 0.90, 0.97))
CRACK = hexc('ffffff')
STEAM = hexc('e8f4fa')
HOOF = hexc('2a2026')


def build(dy=0, head=(0, 0), sway=0, crack=0, steam=0, step=0, smash=False):
    """head: 머리 위치 이동(+y 아래). crack: 0~2 얼음판의 밝은 금. smash: 바닥에 이마를 찍음(얼음 튐)."""
    c = Canvas(W, H)
    hx, hy = head
    # 발굽(털 아래로 조금)
    for x, ph in ((36, 1), (56, -1), (86, 1), (104, -1)):
        xx = x + step * ph
        c.poly([(xx, G - 6), (xx + 8, G - 6), (xx + 8, G), (xx, G)], 'k')
    # 몸통 + 땅에 닿는 털 치마
    top = 18 + dy
    c.poly([(20, 44 + dy), (34, top + 8), (52, top), (76, top + 4), (104, top + 12), (118, 38 + dy), (122, G - 6), (18, G - 6)], 'b')
    # 털 치마 끝: 들쑥날쑥 + 흔들림
    for k, x in enumerate(range(18, 122, 6)):
        ln = 5 + (k % 3) * 2
        c.poly([(x, G - 8), (x + 6, G - 8), (x + 3 + sway, G - 6 + ln - 4)], 'b')
    # 머리: 낮게 앞으로
    X, Y = 116 + hx, 52 + dy + hy
    c.poly([(X - 14, Y - 16), (X + 6, Y - 19), (X + 18, Y - 7), (X + 21, Y + 13), (X + 11, Y + 22), (X - 5, Y + 20), (X - 14, Y + 4)], 'h')
    # 뿔: 이마에서 옆으로 휘어 내림(가까운 쪽)
    c.line([(X - 2, Y - 16), (X - 13, Y - 14), (X - 19, Y - 4), (X - 15, Y + 8), (X - 7, Y + 10)], 'a', 6.0)
    # 이마 얼음 방패
    c.poly([(X - 3, Y - 21), (X + 13, Y - 21), (X + 20, Y - 9), (X + 18, Y + 5), (X + 4, Y + 3), (X - 3, Y - 9)], 'i')
    ramps = {'k': far_of(FUR), 'b': FUR, 'h': FUR, 'a': HORN, 'i': ICE}
    z = {'k': 0, 'b': 1, 'h': 2, 'a': 3, 'i': 4}
    img = render(c, ramps, z, OUTLINE, bias={'i': -0.2, 'a': -0.1})
    pen = Pen(img)
    p = pen.p
    # 긴 털 결: 위에서 아래로 흐르는 줄
    for x in range(22, 120, 4):
        for y in range(top + 10, G - 6):
            if c.grid[y][x] == 'b' and (y + x) % 7 < 3:
                p(x, y, FUR[1] if (x // 4) % 2 else FUR[3])
    # 털끝 고드름
    for k, x in enumerate(range(21, 122, 6)):
        y = G - 6 + (5 + (k % 3) * 2) - 4
        p(x + 3 + sway, y, ICE[5]); p(x + 3 + sway, y - 1, ICE[3])
    for x in range(X - 10, X + 16, 3):
        y = Y + 19
        if 0 <= y < H:
            p(x, y, ICE[4])
    # 얼음판 금(빛)
    if crack:
        lines = [[(X + 4, Y - 16), (X + 6, Y - 10), (X + 4, Y - 6), (X + 8, Y - 1)], [(X + 12, Y - 14), (X + 10, Y - 8), (X + 14, Y - 3)]]
        for ln in lines[:crack]:
            for (ax, ay), (bx, by) in zip(ln, ln[1:]):
                for i in range(7):
                    t = i / 6
                    p(round(ax + (bx - ax) * t), round(ay + (by - ay) * t), CRACK)
    else:
        for x, y in ((X + 3, Y - 14), (X + 4, Y - 14), (X + 3, Y - 13)):
            p(x, y, ICE[5])
    # 코와 콧김
    p(X + 17, Y + 10, OUTLINE); p(X + 16, Y + 11, OUTLINE)
    for k in range(steam):
        for x, y in ((X + 21, Y + 10), (X + 24, Y + 8), (X + 23, Y + 12), (X + 27, Y + 10)):
            p(x + k * 3, y - k, STEAM)
    if smash:
        for x, y in ((X + 18, G - 2), (X + 22, G - 6), (X + 26, G - 3), (X + 10, G - 5), (X + 30, G - 8)):
            pen.stamp(x - 1, y - 1, [".i.", "iIi", ".i."], {'i': ICE[3], 'I': ICE[5]})
    return img, G


POSES = [
    dict(steam=1),
    dict(dy=1, steam=2, sway=1),
    dict(step=2, sway=-1, head=(2, 1)),
    dict(step=-2, sway=1, head=(2, 0), dy=-1),
    dict(head=(-2, -16), crack=1, dy=-1),
    dict(head=(-3, -20), crack=2, dy=-2, steam=1),
    dict(head=(4, 22), crack=2, smash=True, dy=2),
    dict(head=(3, 24), dy=3, steam=2),
    dict(head=(3, 24), dy=3, steam=2),
]
if __name__ == '__main__':
    make_enemy('musk_ox', build, POSES, HERE, anchor_x=BX)
