"""나무 정령(숲 중장) 완성형 도트. 크기 2.8 → 잎 꼭대기~뿌리 약 118px. 오른쪽을 본다."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from enemy_pixel import Canvas, render, Pen, hexc, ramp

W, H = 124, 124
GROUND = 121
OUTLINE = hexc('170f0a')
BARK = ramp('2a1a10', '40281a', '5a3a26', '774f34', '946744', 'b08256')
BARK_FAR = ramp('1c120b', '2a1b12', '3a271a', '4b3424', '5d422e', '6f5038')
LEAVES = ramp('1f3a1c', '2e5426', '3f7030', '568f3c', '74ad4c', '9ccc66')
LEAVES_FAR = ramp('17291a', '203a22', '2b4d2b', '386236', '467640', '568a4c')
NEST = ramp('3e2c18', '5a4224', '7a5c34', '987744', 'b49458', 'ccad70')
GLOW = hexc('7dff8a'); GLOW_D = hexc('2a9a48'); HOLE = hexc('0d0806')
BIRD = hexc('4a7ad0'); BIRD_D = hexc('2a4a90'); BIRD_BELLY = hexc('e8a050'); BEAK = hexc('f0c040')


def build(arm='rest', glow='face', crown_dx=0):
    """arm: rest(앞으로 늘어뜨림) | back(몸 뒤로 길게 뺌) | swing(앞으로 휘두름) | ground(땅을 짚음). glow: face | feet(뿌리로 내려감) | off."""
    c = Canvas(W, H)
    # 뒤 팔(어둡게, 몸 뒤로 늘어진 가지)
    c.line([(46, 50), (34, 62), (24, 78), (20, 92)], 'q', 6.5)
    for t in ([(20, 90), (14, 98)], [(21, 91), (20, 101)], [(22, 90), (27, 99)]):
        c.line(t, 'q', 2.6)
    # 뒤 잎 다발
    for cx, cy, rx, ry in ((44, 24, 16, 12), (78, 26, 12, 10)):
        c.ellipse(cx + crown_dx, cy, rx, ry, 'L')
    # 뿌리 다리 셋: 뒤(어둡게), 가운데, 앞
    c.poly([(48, 96), (58, 96), (50, 108), (40, 116), (30, 121), (22, 121), (30, 114), (42, 104)], 'f')
    c.poly([(54, 98), (66, 98), (66, 110), (68, 121), (56, 121), (58, 110)], 'm')
    c.poly([(64, 96), (76, 94), (84, 104), (92, 114), (100, 121), (88, 121), (80, 112), (70, 104)], 'k')
    # 줄기 몸통: 울퉁불퉁하게 아래가 넓다
    c.poly([(44, 36), (58, 32), (74, 35), (78, 52), (76, 70), (80, 88), (76, 100), (48, 100), (42, 88), (46, 70), (42, 52)], 't')
    # 앞 잎 다발(머리카락처럼)
    for cx, cy, rx, ry in ((58, 20, 17, 13), (70, 30, 12, 9), (50, 32, 10, 7)):
        c.ellipse(cx + crown_dx, cy, rx, ry, 'c')
    # 어깨 둥지
    c.ellipse(47, 40, 8, 4.5, 'n')
    # 앞 팔
    if arm == 'rest':
        c.line([(72, 50), (86, 62), (94, 78), (96, 92)], 'a', 7.0)
        fingers = [[(96, 90), (92, 101)], [(96, 91), (98, 102)], [(97, 90), (104, 98)], [(95, 89), (88, 96)]]
    elif arm == 'back':
        c.line([(70, 48), (60, 36), (44, 22), (30, 16)], 'a', 7.0)
        fingers = [[(31, 16), (22, 10)], [(31, 16), (22, 18)], [(32, 15), (27, 7)]]
    elif arm == 'swing':
        c.line([(72, 50), (88, 52), (104, 54), (116, 56)], 'a', 7.0)
        fingers = [[(115, 56), (122, 50)], [(116, 56), (123, 58)], [(115, 57), (120, 64)]]
    else:
        c.line([(72, 52), (88, 70), (96, 92), (100, 112)], 'a', 7.0)
        fingers = [[(100, 110), (94, 120)], [(100, 111), (102, 121)], [(101, 110), (110, 119)]]
    for t in fingers:
        c.line(t, 'a', 2.8)
    if arm == 'ground':
        c.line([(46, 52), (40, 74), (40, 100), (42, 116)], 'q', 6.5)
    ramps = {'q': BARK_FAR, 'L': LEAVES_FAR, 'f': BARK_FAR, 'm': BARK, 'k': BARK, 't': BARK, 'c': LEAVES, 'n': NEST, 'a': BARK}
    z = {'q': 0, 'L': 1, 'f': 2, 'm': 3, 'k': 4, 't': 5, 'c': 6, 'n': 7, 'a': 8}
    img = render(c, ramps, z, OUTLINE, bias={'t': 0.05})
    pen = Pen(img)
    p = pen.p
    # 껍질 결: 세로 홈
    for gx, y0, y1 in ((50, 44, 96), (56, 40, 90), (64, 38, 98), (70, 46, 94), (74, 60, 92), (48, 70, 98)):
        for y in range(y0, y1, 1):
            x = gx + (1 if (y // 7) % 2 else 0)
            if c.grid[y][x] == 't':
                p(x, y, BARK[1])
                if c.grid[y][x + 1] == 't':
                    p(x + 1, y, BARK[3] if (y // 7) % 2 else BARK[2])
    # 옹이 얼굴: 눈 둘과 입(안쪽이 초록빛)
    face = [((62, 52), 3, 2.5), ((72, 51), 2.5, 2.2), ((67, 64), 4, 2.6)]
    for (fx, fy), rx, ry in face:
        for y in range(int(fy - ry) - 1, int(fy + ry) + 2):
            for x in range(int(fx - rx) - 1, int(fx + rx) + 2):
                d = ((x + 0.5 - fx) / rx) ** 2 + ((y + 0.5 - fy) / ry) ** 2
                if d <= 1:
                    inner = d < 0.45
                    p(x, y, (GLOW if inner else GLOW_D) if glow == 'face' else HOLE)
                elif d <= 1.7:
                    p(x, y, BARK[0])
    if glow == 'feet':
        for x, y in ((34, 118), (40, 114), (60, 118), (62, 112), (92, 118), (86, 112), (56, 104), (72, 104)):
            p(x, y, GLOW)
            p(x + 1, y, GLOW_D)
    # 잎 다발 밝은 잎 끝과 늘어진 덩굴
    for x, y in ((48, 12), (56, 9), (66, 11), (72, 18), (44, 20), (60, 15), (52, 18), (78, 26), (68, 24)):
        p(x + crown_dx, y, LEAVES[5])
        p(x + crown_dx + 1, y + 1, LEAVES[4])
    for x0, y0, n in ((54, 40, 7), (74, 37, 6), (46, 30, 5)):
        for k in range(n):
            if c.grid[y0 + k][x0 + crown_dx] is not None:
                p(x0 + crown_dx, y0 + k, LEAVES[2] if k % 2 else LEAVES[3])
    # 둥지의 새(머리와 배)
    pen.stamp(44, 33, [".BB.", "BBbB", "BEyy", ".BBy"], {'B': BIRD, 'b': BIRD_D, 'E': HOLE, 'y': BIRD_BELLY})
    p(48, 35, BEAK)
    for x in range(40, 55, 2):
        if c.grid[40][x] == 'n':
            p(x, 40, NEST[1])
    # 뿌리 끝의 잔뿌리와 흙
    for x, y in ((22, 120), (26, 119), (56, 120), (68, 120), (100, 120), (96, 119)):
        p(x, y, BARK[1])
    meta = {'ground': GROUND}
    return img, c, meta


def build_logs():
    """쓰러진 뒤: 줄기가 통나무 셋으로 갈라져 땅에 누웠다. 옹이 빛은 꺼졌고 잎과 둥지가 흩어졌다."""
    c = Canvas(W, H)
    for x0, x1, yc, r in ((14, 50, 112, 7), (52, 86, 114, 6.5), (84, 112, 110, 6)):
        c.poly([(x0, yc - r), (x1, yc - r), (x1, yc + r), (x0, yc + r)], 'l')
        c.ellipse(x1, yc, 3.2, r, 'e')
    for cx, cy, rx, ry in ((30, 100, 10, 5), (70, 104, 8, 4)):
        c.ellipse(cx, cy, rx, ry, 'c')
    c.ellipse(104, 101, 7, 3.5, 'n')
    img = render(c, {'l': BARK, 'e': ramp('6e4a2c', '8c6440', 'a88058', 'c49c70', 'dcb88a', 'efd6a8'), 'c': LEAVES, 'n': NEST},
                 {'c': 0, 'l': 1, 'e': 2, 'n': 3}, OUTLINE)
    pen = Pen(img)
    p = pen.p
    # 나이테
    for x1, yc in ((50, 112), (86, 114), (112, 110)):
        for dy in (-3, 0, 3):
            p(x1, yc + dy, BARK[2])
        p(x1 + 1, yc, BARK[1])
    # 꺼진 옹이(가운데 통나무)
    for x, y in ((62, 112), (63, 112), (70, 113), (71, 113)):
        p(x, y, HOLE)
    # 껍질 결
    for x0, x1, yc in ((16, 49, 112), (54, 85, 114), (86, 111, 110)):
        for x in range(x0, x1, 5):
            p(x, yc - 2, BARK[1]); p(x + 1, yc - 2, BARK[1])
    # 흩어진 잎
    for x, y in ((10, 118), (40, 120), (58, 121), (96, 120), (118, 116), (20, 104), (80, 100)):
        p(x, y, LEAVES[4]); p(x + 1, y, LEAVES[2])
    return img, c, {'ground': GROUND}


OUT = os.path.dirname(os.path.abspath(__file__))
if __name__ == '__main__':
    from PIL import Image
    tiles = [build(**kw)[0] for kw in ({}, {'arm': 'back'}, {'arm': 'swing'}, {'arm': 'ground', 'glow': 'feet'})]
    out = Image.new('RGBA', (W * 4 * 3 + 30, H * 3), (255, 255, 255, 255))
    for i, t in enumerate(tiles):
        t3 = t.resize((W * 3, H * 3), 0)
        out.paste(t3, (i * (W * 3 + 10), 0), t3)
    out.save(os.path.join(OUT, 'variants.png'))
    tiles[0].save(os.path.join(OUT, 'treant_still.png'))
