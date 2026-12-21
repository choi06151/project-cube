# 태양의 대검(W014) 대기 원화 후보 3개. 실행: python gen.py  (프로젝트 팔레트 v1 색만 사용, 빛은 화면 좌상단)
# 좌표: t = 손잡이 끝(0)에서 칼끝으로, s = 날을 가로지른 거리(음수가 빛 받는 쪽). PROVISIONAL(확정 아님) 후보.
import math
import os

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..'))


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


PALETTE = {}
with open(os.path.join(HERE, '..', 'weapon-palette-v1', 'palette.txt'), encoding='utf-8') as handle:
    for line in handle:
        if line.strip() and not line.startswith('#'):
            name, *colours = line.split()
            PALETTE[name] = [rgb(c) for c in colours]

INK, INK2 = PALETTE['ink']
M0, M1, M2, M3 = PALETTE['metal']
W0, W1, W2 = PALETTE['wood']
G0, G1, G2 = PALETTE['gold']
V0, V1, V2 = PALETTE['volcano']
WHITE = M3
ALLOWED = {c for group in PALETTE.values() for c in group}

TILT = 7.0          # 채택한 직검 대기처럼 칼끝이 몸 쪽으로 살짝 기운다.
W, H = 56, 96
TOP = 6


def facet(s, hw):
    """마름모 단면의 황금 날: 빛 받는 날 → 능선 → 그늘 → 되비침."""
    if s <= -hw + 1.5:
        return WHITE
    if s < -1.0:
        return G2
    if s <= 0.3:
        return G2
    if s <= 1.5:
        return G0
    if s < hw - 1.5:
        return G1
    return G2


def grip(t, s, t0, t1, half=2.4):
    if t0 <= t <= t1 and abs(s) <= half:
        colour = W2 if s < -0.8 else W1 if s < 0.9 else W0
        if int(t) % 4 >= 2:
            colour = W1 if s < -0.8 else W0
        return colour
    return None


def ball(t, s, ct, r, dark=G0, mid=G1, light=G2):
    d = math.hypot(t - ct, s)
    if d > r:
        return None
    if math.hypot(t - ct + r * 0.35, s + r * 0.35) <= r * 0.5:
        return light
    return mid if (s + (t - ct)) < r * 0.5 else dark


def sun(t, s, ct, r):
    """해: 흰 심 → 노랑 → 주황 → 붉은 테."""
    d = math.hypot(t - ct, s)
    if d > r:
        return None
    glow = math.hypot(t - ct + r * 0.2, s + r * 0.2)
    if glow <= r * 0.28:
        return WHITE
    if glow <= r * 0.58:
        return V2
    if d <= r - 1.3:
        return V1
    return V0 if s + (t - ct) > 0 else V1


def blade_a(t, s):
    """정오: 곧고 넓은 양날, 날 아래쪽에 큰 해와 여덟 갈래 햇살."""
    colour = None
    if 26 <= t <= 84:
        hw = min(9.0, (85 - t) * 0.55)
        if abs(s) <= hw:
            colour = facet(s, hw)
            if 49 <= t < 68 and abs(s) <= 1.6:
                colour = V2 if s <= 0 else V1
    d = math.hypot(t - 39, s)
    angle = math.degrees(math.atan2(s, t - 39))
    # 햇살: 좌우로는 날 밖까지 뻗는 긴 살, 대각선은 짧은 살.
    for ray, reach, width in ((90, 17.0, 3.4), (-90, 17.0, 3.4), (45, 13.0, 2.2), (-45, 13.0, 2.2), (135, 13.0, 2.2), (-135, 13.0, 2.2)):
        turn = math.radians((angle - ray + 180) % 360 - 180)
        along, across = d * math.cos(turn), abs(d * math.sin(turn))
        if 6.0 < along <= reach and across <= width * (reach - along) / (reach - 7.0):
            colour = G2 if s + (t - 39) < 0 else G0
    if 7.2 < d <= 9.0:
        colour = G1 if s + (t - 39) < 0 else G0
    colour = sun(t, s, 39, 7.2) or colour
    if 20 <= t <= 27 and abs(s) <= 14:
        colour = G2 if t < 22.5 and s < 4 else G1 if t < 25 else G0
    colour = ball(t, s, 23.5 - 0.5, 0) or colour
    for side in (-14, 14):
        colour = ball(t, s - side, 22, 3.4) or colour
    colour = grip(t, s, 8, 20) or colour
    return ball(t, s, 4.5, 4.6) or colour


def blade_b(t, s):
    """해바퀴: 가드가 살 달린 해바퀴, 날은 끝으로 갈수록 넓어진다."""
    colour = None
    if 30 <= t <= 85:
        hw = 5.6 + max(0.0, min(t, 68) - 34) * 0.13
        if t > 68:
            hw = min(hw, (86 - t) * 0.56)
        if abs(s) <= hw:
            colour = facet(s, hw)
            if 36 <= t < 70 and abs(s) <= 1.2:
                colour = WHITE if s <= -0.2 else V2
    colour = grip(t, s, 8, 17) or colour
    d = math.hypot(t - 27, s)
    angle = math.degrees(math.atan2(s, t - 27)) % 45
    off = min(angle, 45 - angle)
    if 11.0 < d <= 16.5 and off <= (16.5 - d) * 2.4:
        colour = G2 if s + (t - 27) < 0 else G1
    if 7.0 < d <= 11.5:
        colour = G2 if math.hypot(t - 24, s + 3) <= 7.5 else G1 if s + (t - 27) < 6 else G0
    if 4.5 < d <= 7.0:
        colour = G0 if off > 9 else G1
    colour = sun(t, s, 27, 5.4) or colour
    return ball(t, s, 4.5, 4.4) or colour


def blade_c(t, s):
    """일륜: 잎처럼 벌어진 날, 가운데 구멍에 작은 해가 떠 있고 가드는 날개처럼 휘어 오른다."""
    colour = None
    if 25 <= t <= 84:
        hw = 6.0 + 6.2 * math.sin(math.pi * max(0.0, min(1.0, (t - 34) / 56.0)))
        if t > 66:
            hw = min(hw, (85 - t) * 0.62)
        if abs(s) <= hw:
            colour = facet(s, hw)
            if 29 <= t < 41 and abs(s) <= 1.4:
                colour = G0 if s > 0 else G1
        d = math.hypot(t - 53, s)
        if d <= 8.6:
            colour = None if d <= 7.0 else (G0 if s + (t - 53) < 0 else G2)
    colour = sun(t, s, 53, 4.6) or colour
    reach = abs(s)
    if reach <= 17:
        centre = 25 - (reach / 17.0) ** 2 * 11
        thick = 3.4 - reach * 0.13
        if abs(t - centre) <= thick:
            colour = G2 if t < centre - 0.6 and s < 5 else G1 if t < centre + 1.0 else G0
    colour = sun(t, s, 24, 3.8) or colour
    colour = grip(t, s, 8, 21) or colour
    return ball(t, s, 4.5, 4.4) or colour


def render(shape):
    a = math.radians(TILT)
    ux, uy = math.sin(a), math.cos(a)        # 화면 좌표(아래가 +)에서 칼끝 방향
    nx, ny = math.cos(a), -math.sin(a)       # 오른쪽이 +s
    ox, oy = W / 2 - ux * 42, TOP
    im = Image.new('RGBA', (W, H))
    p = im.load()
    for y in range(H):
        for x in range(W):
            dx, dy = x + 0.5 - ox, y + 0.5 - oy
            colour = shape(dx * ux + dy * uy, dx * nx + dy * ny)
            if colour:
                p[x, y] = colour
    solid = im.copy().load()
    for y in range(H):                        # 두께: 아래·오른쪽으로 밀려 보이는 옆면
        for x in range(W):
            if not solid[x, y][3]:
                continue
            side = W0 if solid[x, y] in (W0, W1, W2) else G0
            for i, j in ((1, 0), (1, 1)):
                if x + i < W and y + j < H and not p[x + i, y + j][3]:
                    p[x + i, y + j] = side
    body = im.copy().load()
    for y in range(H):                        # 1px 외곽선
        for x in range(W):
            if body[x, y][3]:
                continue
            near = [(i, j) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))
                    if 0 <= x + i < W and 0 <= y + j < H and body[x + i, y + j][3]]
            if near:
                p[x, y] = INK2 if all(i > 0 or j > 0 for i, j in near) else INK
    used = {c for _, c in im.getcolors(W * H) if c[3]}
    assert used <= ALLOWED, used - ALLOWED
    return im.crop(im.getbbox())


def preview(candidates):
    sheet = Image.open(os.path.join(ROOT, 'Assets', '03.Art', 'Resources', 'Player', 'player_default.png')).convert('RGBA')
    body = sheet.crop((0, 0, 66, 66))
    out = Image.new('RGBA', (360, 120), (95, 150, 80, 255))
    for n, im in enumerate(candidates):
        x, ground = 20 + n * 118, 104
        out.alpha_composite(im, (x, ground - 8 - im.height))
        out.alpha_composite(body, (x + im.width - 4, ground - 59))
    return out.resize((out.width * 5, out.height * 5), Image.NEAREST)


images = []
for letter, shape in zip('ABC', (blade_a, blade_b, blade_c)):
    image = render(shape)
    image.save(os.path.join(HERE, f'WPN_SunGreatsword_Idle_{letter}.png'))
    images.append(image)
    print(letter, image.size, len({c for _, c in image.getcolors(9999) if c[3]}), 'colours')
preview(images).save(os.path.join(HERE, 'preview.png'))
