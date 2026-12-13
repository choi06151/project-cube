"""솔방울 부엉이(숲 사수) 완성형 도트. 크기 0.8 → 귀깃~가지 약 36px. 정면을 보고 가지에 앉아 솔방울을 쥐고 있다."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from enemy_pixel import Canvas, render, Pen, hexc, ramp

W, H = 52, 46
CX = 26
OUTLINE = hexc('1e140e')
BARK = ramp('2e1d14', '4a3020', '6b4a30', '8c6542', 'ad8458', 'c9a274')       # 깃털: 나무껍질 갈색
BARK_D = ramp('20140d', '33221a', '4a3224', '5e4130', '73523c', '88644a')     # 날개(짙게)
FACE = ramp('7a5a3c', '9c7a54', 'bd9b70', 'd6b98e', 'e8d2ac', 'f5e8cc')       # 얼굴 접시
BRANCH = ramp('2a1a10', '3f2a1a', '5a3d26', '765236', '8f6845', 'a88058')
CONE = ramp('3a1e10', '5a2e18', '7c4422', '9c5c30', 'b97a44', 'd49a5e')
EYE = hexc('ff9a1e'); EYE_RIM = hexc('ffcf5a'); EYE_GLOW = hexc('fff0a0'); PUPIL = hexc('140c08')
BEAK = hexc('e8c050'); BEAK_D = hexc('a8822e')
TALON = hexc('e0b040')
EMBER = hexc('ff4a1a'); EMBER_HI = hexc('ffb040')
LEAF = ramp('2a4d25', '4a8434', '86c64a')


def build(wings='fold', face='front', cone=True, eyes='open', branch_only=False):
    """wings: fold|open, face: front|back(고개를 돌려 뒤통수), cone: 솔방울을 쥐었나, eyes: open|half|wide|shut."""
    c = Canvas(W, H)
    # 가지(뒤에 가로로)
    c.line([(0, 40.5), (18, 39.5), (34, 40), (52, 39)], 'g', 4.0)
    c.line([(40, 39.5), (47, 35)], 'g', 2.2)
    if branch_only:
        img = render(c, {'g': BRANCH}, {'g': 0}, OUTLINE)
        Pen(img).stamp(45, 32, [".LO", "LlL", "OL."], {'L': LEAF[1], 'l': LEAF[2], 'O': OUTLINE})
        return img, c, {'ground': 42, 'cx': CX}
    if wings == 'open':
        # 활짝 편 날개
        c.poly([(CX - 6, 18), (CX - 24, 14), (CX - 26, 20), (CX - 21, 23), (CX - 24, 27), (CX - 16, 28), (CX - 8, 30)], 'v')
        c.poly([(CX + 6, 18), (CX + 24, 14), (CX + 26, 20), (CX + 21, 23), (CX + 24, 27), (CX + 16, 28), (CX + 8, 30)], 'v')
    # 몸통: 목 없는 공 모양
    c.ellipse(CX, 23, 12.5, 13.5, 'b')
    # 귀깃 두 개
    c.poly([(CX - 10, 13), (CX - 12, 4.5), (CX - 5, 10.5)], 'b')
    c.poly([(CX + 10, 13), (CX + 12, 4.5), (CX + 5, 10.5)], 'b')
    if wings == 'fold':
        # 접은 날개(몸 옆)
        c.ellipse(CX - 10.5, 25, 4.5, 9.5, 'v')
        c.ellipse(CX + 10.5, 25, 4.5, 9.5, 'v')
    if face == 'front':
        # 얼굴 접시 두 개(하트꼴)
        c.ellipse(CX - 4.6, 18.5, 5.4, 5.2, 'e')
        c.ellipse(CX + 4.6, 18.5, 5.4, 5.2, 'e')
    if cone:
        # 쥔 솔방울(몸만 하다)
        c.ellipse(CX, 33.5, 6.2, 8.2, 'c')
    ramps = {'g': BRANCH, 'v': BARK_D, 'b': BARK, 'e': FACE, 'c': CONE}
    z = {'g': 0, 'v': 2, 'b': 1, 'e': 3, 'c': 4}
    if wings == 'open':
        z['v'] = 0.5
    img = render(c, ramps, z, OUTLINE, bias={'e': -0.15})
    pen = Pen(img)
    p = pen.p
    # 몸의 얼룩(나무껍질 무늬): 짧은 가로 줄
    for x, y in ((CX - 6, 27), (CX - 5, 27), (CX + 2, 29), (CX + 3, 29), (CX - 2, 31), (CX + 6, 25), (CX - 7, 32), (CX + 5, 33),
                 (CX - 3, 9), (CX + 3, 10), (CX, 8)):
        if c.grid[y][x] == 'b':
            p(x, y, BARK[1])
    for x, y in ((CX - 5, 26), (CX + 3, 28), (CX - 1, 30), (CX + 7, 24), (CX - 6, 31)):
        if c.grid[y][x] == 'b':
            p(x, y, BARK[4])
    # 날개 깃 결
    if wings == 'fold':
        for s in (-1, 1):
            for y in (22, 25, 28, 31):
                p(CX + s * 10, y, BARK_D[1])
                p(CX + s * 11, y + 1, BARK_D[3])
    else:
        for s in (-1, 1):
            for k in range(4):
                for t in range(3):
                    p(CX + s * (12 + k * 3), 19 + t + k, BARK_D[1])
    if face == 'front':
        # 큰 주황 눈 두 개(접시 같은 눈)
        for s in (-1, 1):
            ex = CX + s * 5  # 눈 가운데
            if eyes == 'shut':
                for x in range(ex - 2, ex + 3):
                    p(x, 18, OUTLINE)
                continue
            if eyes == 'half':
                pen.stamp(ex - 2, 17, ["OOOOO", "OiPiO", ".OOO."], {'O': OUTLINE, 'i': EYE, 'P': PUPIL})
                continue
            ring = EYE_GLOW if eyes == 'wide' else EYE_RIM
            iris = EYE_GLOW if eyes == 'wide' else EYE
            pen.stamp(ex - 2, 16, [".OOO.", "OrrrO", "OiPiO", "OiiiO", ".OOO."], {'O': OUTLINE, 'r': ring, 'i': iris, 'P': PUPIL})
            p(ex - 1, 17, hexc('ffffff'))
            if eyes == 'wide':
                p(ex, 15, EYE_GLOW)
        # 부리
        pen.stamp(CX - 1, 21, ["BB", "Bb", ".b"], {'B': BEAK, 'b': BEAK_D})
        # 눈썹 깃(찌푸림)
        p(CX - 2, 14, BARK[1]); p(CX + 1, 14, BARK[1]); p(CX - 1, 15, BARK[1]); p(CX, 15, BARK[1])
    else:
        # 뒤통수: 귀깃 사이로 얼룩만
        for x, y in ((CX - 3, 15), (CX + 2, 16), (CX, 19), (CX - 4, 21), (CX + 4, 21)):
            p(x, y, BARK[1])
    if cone:
        # 솔방울 비늘과 그 사이 불씨
        for y in range(27, 41, 2):
            for x in range(CX - 5, CX + 6, 2):
                xx = x + (1 if (y // 2) % 2 else 0)
                if c.grid[y][xx] == 'c':
                    p(xx, y, CONE[1])
                    if c.grid[y + 1][xx] == 'c':
                        p(xx, y + 1, CONE[4])
        for x, y in ((CX - 2, 30), (CX + 2, 33), (CX - 1, 36), (CX + 3, 29), (CX - 3, 34)):
            p(x, y, EMBER)
        p(CX + 2, 32, EMBER_HI); p(CX - 2, 29, EMBER_HI)
        # 솔방울을 쥔 발톱
        for s in (-1, 1):
            pen.stamp(CX + s * 5 - 1, 29, ["TT", "T.", "TT"] if s < 0 else ["TT", ".T", "TT"], {'T': TALON})
    else:
        # 빈 발(가지를 쥠)
        for s in (-1, 1):
            pen.stamp(CX + s * 4 - 1, 36, ["TTT", "T.T"], {'T': TALON})
    # 가지의 잎 한 장
    pen.stamp(45, 32, [".LO", "LlL", "OL."], {'L': LEAF[1], 'l': LEAF[2], 'O': OUTLINE})
    meta = {'ground': 42, 'cx': CX}
    return img, c, meta


OUT = os.path.dirname(os.path.abspath(__file__))
if __name__ == '__main__':
    from PIL import Image
    tiles = []
    for kw in ({}, {'eyes': 'wide'}, {'face': 'back'}, {'wings': 'open', 'cone': False}):
        img, _, _ = build(**kw)
        tiles.append(img.resize((W * 6, H * 6), 0))
    out = Image.new('RGBA', (W * 6 * 4 + 30, H * 6), (255, 255, 255, 255))
    for i, t in enumerate(tiles):
        out.paste(t, (i * (W * 6 + 10), 0), t)
    out.save(os.path.join(OUT, 'variants.png'))
    build()[0].save(os.path.join(OUT, 'pinecone_owl_still.png'))
