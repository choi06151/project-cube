"""큰뿔 사슴(숲 돌격) 완성형 도트. 크기 1.3 → 뿔 끝~발굽 약 56px."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from enemy_pixel import Canvas, render, Pen, hexc, ramp

W, H = 68, 62
OUTLINE = hexc('1c120e')
COAT = ramp('3a2218', '5a3424', '7d4a30', 'a0643e', 'c08458', 'dca77a')
COAT_FAR = ramp('221510', '33201a', '472c22', '5b392b', '6f4836', '845844')
CREAM = ramp('8a6e58', 'b0947a', 'd2b99c', 'e8d6bc', 'f5ead8', 'fffaf0')
BONE = ramp('4a3a2a', '6e5a40', '93805e', 'b8a782', 'd8cba8', 'efe6cc')
BONE_FAR = ramp('2e241a', '44372a', '5c4c38', '75644a', '8d7c5e', 'a69472')
MOSS = ramp('2c4a20', '4d7a30', '7fb24a')
HOOF = hexc('2a1d18')
EYE_D = hexc('1a0f0c'); EYE_HI = hexc('f4ecdc')
EAR_IN = hexc('c98a7a')
DEW = hexc('b8f0c8'); DEW_GLOW = hexc('6fe08a')
FLOWER = hexc('fbf6ee'); FLOWER_C = hexc('f2c84b')

def build(mode):
    """mode: up(고개 든 기본) | down(고개 숙여 뿔을 앞으로 겨눔)."""
    c = Canvas(W, H)
    DY = 3  # 뿔이 위로 크게 뻗어 그림 전체를 3줄 내린다


    def S(pts):
        return [(x, y + DY) for x, y in pts]


    # 먼 쪽 뿔(뒤, 어둡게): 가까운 뿔과 같은 모양을 뒤쪽으로
    if mode == 'up':
        c.line(S([(40, 13), (37, 8), (33, 5), (27, 4), (22, 6)]), 'q', 2.8)
        for t in ([(37, 9), (33, 2)], [(30, 4.5), (28, -1)], [(24, 5), (19, 1)]):
            c.line(S(t), 'q', 2.4)
    else:
        c.line(S([(47, 23), (50, 18), (55, 14.5), (60, 13)]), 'q', 2.8)
        for t in ([(50, 18.5), (49, 12)], [(55, 15), (56, 9)], [(58.5, 13.5), (62, 9.5)]):
            c.line(S(t), 'q', 2.4)
    # 먼 쪽 다리
    c.poly(S([(28.5, 33), (32.5, 33), (32.5, 44), (32, 50), (32, 57), (29, 57), (29, 50), (28.5, 44)]), 'f')
    c.poly(S([(19, 33), (23.5, 33), (23.5, 40), (22, 45), (22, 57), (19, 57), (19, 45), (19.5, 40)]), 'f')
    # 꼬리(흰 깃발)
    c.poly(S([(14.5, 25), (10, 26.5), (11, 30), (15, 28.5)]), 't')
    # 몸통
    c.ellipse(26, 30.5 + DY, 13.5, 6.8, 'b')
    for y in range(34 + DY, 38 + DY):
        for x in range(W):
            if c.grid[y][x] == 'b':
                c.grid[y][x] = 'w'
    # 가까운 뒷다리: 굵은 허벅지, 뒤로 꺾인 발목
    c.poly(S([(13, 26), (22, 27.5), (22, 37), (19, 44), (18.5, 50), (19.5, 57), (15.5, 57), (15.5, 50), (14.5, 43), (12, 35)]), 'k')
    # 가까운 앞다리
    c.poly(S([(32.5, 31), (38.5, 31), (38.5, 44), (37.5, 50), (37.5, 57), (34, 57), (34, 50), (33, 44)]), 'n')
    if mode == 'up':
        # 목(곧게)
        c.poly(S([(32, 30), (39.5, 30.5), (45, 17), (40.5, 13.5), (36, 18)]), 'c')
        # 귀(옆으로 뻗음, 뿔 뿌리 아래)
        c.poly(S([(42, 15), (36, 11.5), (37, 15), (41, 17.5)]), 'r')
        # 머리
        c.poly(S([(39.5, 14), (44, 12), (48, 13.5), (53.5, 17.5), (54, 20.5), (50, 22), (44, 21.5), (40, 19)]), 'h')
        # 가까운 뿔(앞): 뒤로 휘어 오르는 굵은 줄기와 갈래
        c.line(S([(43, 13), (42, 8), (39, 4), (34, 1), (28, 0)]), 'a', 3.0)
        for t in ([(42.5, 10), (47.5, 7), (50, 2.5)], [(40, 5), (44, -1.5)], [(35, 1.5), (36, -3)], [(30, 0.5), (27, -3)]):
            c.line(S(t), 'a', 2.6)
    else:
        # 목을 앞으로 내밀고 머리를 숙여 뿔을 앞으로 겨눈다
        c.poly(S([(31, 27), (38.5, 31), (47, 32), (48, 26), (38, 21.5)]), 'c')
        c.poly(S([(46, 25), (41.5, 21.5), (42.5, 25.5), (45.5, 27.5)]), 'r')
        c.poly(S([(44.5, 24), (49.5, 23), (52.5, 27), (54.5, 33), (52.5, 35.5), (49.5, 34.5), (46.5, 30.5), (44.5, 28)]), 'h')
        c.line(S([(48.5, 23.5), (53, 20.5), (58, 19), (64, 19.5)]), 'a', 3.0)
        for t in ([(52, 21), (54, 14.5)], [(57, 19.5), (59.5, 13)], [(61.5, 19.5), (64.5, 14.5)], [(51.5, 22), (57, 25)]):
            c.line(S(t), 'a', 2.6)
    RAMPS = {'q': BONE_FAR, 'f': COAT_FAR, 't': CREAM, 'b': COAT, 'w': CREAM, 'k': COAT, 'n': COAT, 'c': COAT, 'r': COAT, 'h': COAT, 'a': BONE}
    Z = {'q': 0, 'f': 1, 't': 2, 'b': 3, 'w': 4, 'k': 5, 'n': 6, 'c': 7, 'r': 8, 'h': 9, 'a': 10}
    img = render(c, RAMPS, Z, OUTLINE, bias={'w': -0.1, 't': -0.2})
    pen = Pen(img)
    p = pen.p
    # 발굽
    for y in (55 + DY, 56 + DY):
        for x in range(W):
            if c.grid[y][x] in ('f', 'k', 'n'):
                p(x, y, HOOF)
    if mode == 'up':
        # 눈: 크고 순한 눈
        pen.stamp(44, 15 + DY, ["OO", "OO", ".e"], {'O': EYE_D, 'e': EYE_HI})
        p(45, 16 + DY, EYE_HI)
        # 코
        p(53, 18 + DY, OUTLINE); p(53, 19 + DY, OUTLINE); p(52, 18 + DY, EYE_D)
        for x in range(48, 53):
            p(x, 20 + DY, COAT[1])
        for x, y in ((38, 14), (39, 14), (40, 15)):
            p(x, y + DY, EAR_IN)
        for x, y in ((38, 26), (39, 25), (40, 23), (41, 21), (42, 20)):
            p(x, y + DY, CREAM[2])
    else:
        pen.stamp(48, 25 + DY, ["OO", "OO"], {'O': EYE_D})
        p(49, 25 + DY, EYE_HI)
        p(53, 34 + DY, OUTLINE); p(54, 33 + DY, OUTLINE); p(53, 33 + DY, EYE_D)
        for x, y in ((43, 23), (44, 23), (44, 24)):
            p(x, y + DY, EAR_IN)
        for x, y in ((40, 29), (42, 30), (44, 31), (46, 31)):
            p(x, y + DY, CREAM[2])
    # 엉덩이 흰 반점
    for x, y in ((14, 27), (15, 28), (14, 29)):
        p(x, y + DY, CREAM[3])
    # 뿔의 이끼와 작은 흰 꽃, 뿔 끝 이슬
    if mode == 'up':
        moss1 = ((42, 9), (41, 6), (37, 3), (32, 1), (46, 8))
        moss2 = ((43, 8), (38, 3), (33, 0), (47, 8))
        flowers = ((40, 4), (35, 1), (48, 7))
        centers = ((40, 5), (35, 2))
        tips = [(50, 2), (44, -2), (36, -3), (27, -3), (33, 2), (28, -1), (19, 1), (22, 6)]
    else:
        moss1 = ((53, 21), (56, 19), (60, 19), (52, 18))
        moss2 = ((54, 20), (58, 18), (62, 19))
        flowers = ((55, 19), (60, 18), (53, 15))
        centers = ((55, 20),)
        tips = [(54, 14), (59, 12), (64, 14), (57, 25), (64, 19), (49, 12), (56, 9), (62, 9)]
    for x, y in moss1:
        p(x, y + DY, MOSS[1])
    for x, y in moss2:
        p(x, y + DY, MOSS[2])
    for x, y in flowers:
        p(x, y + DY, FLOWER)
    for x, y in centers:
        p(x, y + DY, FLOWER_C)
    TIPS = [(x, y + DY) for x, y in tips]
    for x, y in TIPS:
        p(x, y, DEW)
    META = {'tips': TIPS, 'ground': 56 + DY}
    return img, c, META


OUT = os.path.dirname(os.path.abspath(__file__))
if __name__ == '__main__':
    for mode in ('up', 'down'):
        img, c, meta = build(mode)
        img.save(os.path.join(OUT, f'antler_stag_{mode}.png'))
        img.resize((W * 8, H * 8), 0).save(os.path.join(OUT, f'antler_stag_{mode}_x8.png'))
        print(mode, img.getbbox())
