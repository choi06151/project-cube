"""솔방울 부엉이(숲 사수) 완성형 도트. 크기 0.8 → 귀깃~가지 약 36px. 오른쪽을 보는 3/4 시점으로 가지에 앉아 솔방울을 쥐고 있다.
기준(2026-12-13): 늑대 털과 같은 명도 6단, 낮은 채도, 그림자는 보라 쪽. 강조색은 눈·불씨만."""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from enemy_pixel import Canvas, render, Pen, hexc, ramp, style_ramp, far_of, style_outline

W, H = 52, 46
CX = 26
OUTLINE = style_outline(28)
BARK = style_ramp(28, 0.40, 0.16)                      # 깃털: 나무껍질 갈색
BARK_D = [BARK[0], BARK[0], BARK[1], BARK[2], BARK[3], BARK[3]]   # 날개(짙게, 새 색 없음)
FACE = style_ramp(34, 0.32, 0.10)                      # 얼굴 접시
BRANCH = far_of(BARK)
CONE = style_ramp(16, 0.46, 0.24, cool=0.06)
EYE = hexc('f29a28'); EYE_RIM = hexc('ffc85a'); EYE_GLOW = hexc('fff0a0'); PUPIL = OUTLINE
BEAK = hexc('d8b45a'); BEAK_D = hexc('9a7a3a')
TALON = BEAK
EMBER = hexc('e8582a'); EMBER_HI = hexc('ffb040')
LEAF = [style_ramp(100, 0.5, 0.4)[i] for i in (1, 2, 3)]


def build(wings='fold', face='front', cone=True, eyes='open', branch_only=False):
    """wings: fold|open, face: front(3/4 로 오른쪽을 봄)|back(고개를 돌려 뒤통수), cone: 솔방울을 쥐었나, eyes: open|half|wide|shut."""
    c = Canvas(W, H)
    # 가지(뒤에 가로로)
    c.line([(0, 40.5), (18, 39.5), (34, 40), (52, 39)], 'g', 4.0)
    c.line([(40, 39.5), (47, 35)], 'g', 3.0)
    if branch_only:
        img = render(c, {'g': BRANCH}, {'g': 0}, OUTLINE)
        Pen(img).stamp(45, 32, [".LO", "LlL", "OL."], {'L': LEAF[1], 'l': LEAF[2], 'O': OUTLINE})
        return img, c, {'ground': 42, 'cx': CX}
    if wings == 'open':
        # 편 날개: 가까운 쪽(왼쪽 뒤로)이 크고 먼 쪽(오른쪽)은 몸에 가려 작다
        c.poly([(CX - 6, 17), (CX - 24, 12), (CX - 26, 19), (CX - 21, 22), (CX - 24, 27), (CX - 15, 28), (CX - 7, 30)], 'v')
        c.poly([(CX + 7, 17), (CX + 20, 13), (CX + 22, 19), (CX + 18, 22), (CX + 19, 26), (CX + 9, 28)], 'v')
    # 꼬리 깃(왼쪽 아래로)
    c.poly([(CX - 8, 30), (CX - 14, 37), (CX - 10, 38), (CX - 4, 33)], 'v')
    # 몸통: 목 없는 공 모양, 얼굴 쪽(오른쪽)으로 살짝 쏠림
    c.ellipse(CX + 0.5, 23, 12, 13.5, 'b')
    # 귀깃: 가까운 쪽(오른쪽)은 크게, 먼 쪽은 작게
    c.poly([(CX + 3, 11.5), (CX + 10, 3.5), (CX + 10, 12)], 'b')
    c.poly([(CX - 9, 13), (CX - 10, 6), (CX - 3, 11)], 'b')
    if wings == 'fold':
        # 접은 날개(가까운 쪽 하나가 몸 왼쪽을 덮는다)
        c.poly([(CX - 11, 19), (CX - 4, 17), (CX + 1, 24), (CX, 33), (CX - 6, 36), (CX - 12, 31)], 'v')
    if face == 'front':
        # 얼굴 접시: 가까운 쪽 크게, 먼 쪽은 좁게(3/4)
        c.ellipse(CX + 6, 18.5, 5.2, 5.2, 'e')
        c.ellipse(CX - 0.5, 18.5, 3.6, 4.8, 'e')
    if cone:
        c.ellipse(CX + 3, 33.5, 6.0, 8.0, 'c')
    ramps = {'g': BRANCH, 'v': BARK_D, 'b': BARK, 'e': FACE, 'c': CONE}
    z = {'g': 0, 'v': 2, 'b': 1, 'e': 3, 'c': 4}
    if wings == 'open':
        z['v'] = 0.5
    img = render(c, ramps, z, OUTLINE, bias={'e': -0.15})
    pen = Pen(img)
    p = pen.p
    # 몸의 얼룩(나무껍질 무늬): 짧은 가로 줄
    for x, y in ((CX + 2, 27), (CX + 3, 27), (CX + 7, 25), (CX + 8, 25), (CX + 5, 30), (CX + 9, 29),
                 (CX - 3, 9), (CX + 2, 10), (CX - 1, 8), (CX - 7, 15)):
        if c.grid[y][x] == 'b':
            p(x, y, BARK[1])
    for x, y in ((CX + 2, 26), (CX + 7, 24), (CX + 5, 29), (CX - 2, 8), (CX + 1, 9)):
        if c.grid[y][x] == 'b':
            p(x, y, BARK[4])
    # 날개 깃 결
    if wings == 'fold':
        for k, y in enumerate((21, 24, 27, 30, 33)):
            for t in range(3):
                x = CX - 10 + k + t * 3
                if c.grid[y][x] == 'v':
                    p(x, y, BARK[0])
                    if c.grid[y - 1][x] == 'v':
                        p(x, y - 1, BARK[3])
    else:
        for s, n in ((-1, 4), (1, 3)):
            for k in range(n):
                for t in range(3):
                    p(CX + s * (11 + k * 3), 18 + t + k, BARK[0])
    if face == 'front':
        for ex, wide in ((CX + 6, True), (CX - 0.5, False)):
            ex = int(ex)
            if eyes == 'shut':
                for x in range(ex - (2 if wide else 1), ex + (3 if wide else 2)):
                    p(x, 18, OUTLINE)
                continue
            ring = EYE_GLOW if eyes == 'wide' else EYE_RIM
            iris = EYE_GLOW if eyes == 'wide' else EYE
            if eyes == 'half':
                rows = ["OOOOO", "OiPiO", ".OOO."] if wide else ["OOO", "iPO", "OO."]
                pen.stamp(ex - (2 if wide else 1), 17, rows, {'O': OUTLINE, 'i': EYE, 'P': PUPIL})
                continue
            if wide:
                pen.stamp(ex - 2, 16, [".OOO.", "OrrrO", "OiPiO", "OiiiO", ".OOO."], {'O': OUTLINE, 'r': ring, 'i': iris, 'P': PUPIL})
                p(ex - 1, 17, FACE[5])
            else:
                pen.stamp(ex - 1, 16, [".OO", "OrO", "iPO", "iiO", ".OO"], {'O': OUTLINE, 'r': ring, 'i': iris, 'P': PUPIL})
            if eyes == 'wide':
                p(ex, 15, EYE_GLOW)
        # 부리(두 눈 사이에서 오른쪽으로 조금)
        pen.stamp(CX + 2, 21, ["BB", "Bb", ".b"], {'B': BEAK, 'b': BEAK_D})
        # 눈썹 깃(찌푸림)
        for x, y in ((CX + 1, 14), (CX + 2, 15), (CX + 4, 14), (CX + 3, 15)):
            p(x, y, BARK[1])
    else:
        for x, y in ((CX - 3, 15), (CX + 2, 16), (CX, 19), (CX - 4, 21), (CX + 5, 20)):
            p(x, y, BARK[1])
    if cone:
        # 솔방울 비늘과 그 사이 불씨
        # 비늘: 3줄마다 엇갈린 'v' 모양 짧은 그늘(점무늬가 되지 않게 크게)
        for row, y in enumerate(range(28, 41, 3)):
            for x in range(CX - 3 + (2 if row % 2 else 0), CX + 10, 4):
                for dx, dy in ((0, 0), (1, 1), (2, 0)):
                    if c.grid[y + dy][x + dx] == 'c':
                        p(x + dx, y + dy, CONE[1])
                if c.grid[y - 1][x + 1] == 'c':
                    p(x + 1, y - 1, CONE[4])
        for x, y in ((CX + 3, 32), (CX + 5, 35), (CX + 1, 37)):
            p(x, y, EMBER)
        p(CX + 4, 32, EMBER_HI)
        # 솔방울을 쥔 발톱
        for s in (-1, 1):
            pen.stamp(CX + 3 + s * 5 - 1, 29, ["TT", "T.", "TT"] if s < 0 else ["TT", ".T", "TT"], {'T': TALON})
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
