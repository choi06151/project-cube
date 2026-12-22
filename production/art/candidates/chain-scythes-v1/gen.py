# 수확의 사슬쌍낫 아이콘 후보 3종(96x96). 팔레트: weapon-palette-v1 의 ink / metal / wood / gold.
# 날은 "초승달"(두께가 일정한 고리)이 아니라 낫이어야 한다: 자루에 붙는 밑동이 가장 두껍고 끝으로 갈수록 가늘어져 한 점으로 모인다.
# 안쪽 오목한 선이 드는 날(밝은 금), 바깥 등이 두꺼운 쪽(어두운 금)이다. 모양·색 배분은 PROVISIONAL(확정 아님).
import os, math
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))

def c(h): return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)
INK, INK2 = c('1a1426'), c('332a45')
M0, M1, M2 = c('4a4f66'), c('7d879e'), c('b9c4d4')
W0, W1, W2 = c('4a2c2a'), c('7a4a33'), c('b57a4a')
G0, G1, G2 = c('a8621f'), c('e0a83a'), c('ffe27a')
N = 140          # 작업 판(잘리지 않게 넉넉히). 마지막에 내용만 잘라 96x96 가운데로 옮긴다.
OUT_N = 96
OFF = (N - OUT_N) // 2

# L: 자루 길이, R: 날이 그리는 원의 반지름, SW: 휘는 각도, W: 밑동 두께, TAPER: 가늘어지는 정도
STYLE = {
    'long':  dict(L=52, R=19.0, SW=150, W=10.0, TAPER=0.90),   # 길게 휘도는 수확용 큰 낫
    'stout': dict(L=44, R=15.0, SW=135, W=10.5, TAPER=0.80),   # 짧고 굵은 손낫
    'hook':  dict(L=48, R=16.0, SW=180, W=9.5, TAPER=1.05),   # 끝이 더 감겨 들어가는 갈고리 낫
}

def scythe_px(u, v, p):
    """낫 한 자루의 국소 좌표(u: 자루 밑 → 날, v: 옆). 색을 돌려주거나 None."""
    L, R, SW, W, TAPER = p['L'], p['R'], p['SW'], p['W'], p['TAPER']
    # --- 날: (L, R) 을 중심으로 한 호. 밑동(각도 -90도, 자루 끝)에서 시작해 휘어 나간다.
    du, dv = u - L, v - R
    d = math.hypot(du, dv)
    phi = math.degrees(math.atan2(dv, du))
    t = ((phi + 90.0) % 360.0) / SW
    if 0.0 <= t <= 1.0:
        w = W * (1.0 - t) ** TAPER + 0.35          # 밑동이 가장 두껍고 끝으로 갈수록 가늘어진다
        if w >= 0.9 and R <= d <= R + w:           # 한 픽셀도 안 되는 꼬리는 그리지 않는다
            inner, outer = d - R, (R + w) - d
            if inner < 1.0:
                col = G2                            # 드는 날(안쪽 오목한 선)
            elif outer < 1.2:
                col = G0                            # 등(바깥 두꺼운 쪽)
            elif inner < 2.3:
                col = G1
            else:
                col = G1 if ((u + v * 0.7) % 7) > 2.0 else G0
            if t < 0.12:
                col = M1 if inner < 1.4 else M0     # 자루에 물리는 쇠 목
            if t > 0.90:
                col = G2                            # 날끝
            return col
    # --- 자루
    if 0.0 <= u <= L and abs(v) <= 2.2:
        if u < 2.0:
            return W0
        if L - 7.0 <= u:
            return M2 if v < 0.6 else M0            # 날이 물리는 쇠 테
        if 3.0 <= u <= 6.0:
            return G1 if v < 0.6 else G0            # 사슬 고리 쪽 금 장식
        return W1 if v < -0.7 else (W2 if v < 0.7 else W0)
    return None

def draw_scythe(im, ox, oy, ang, style='long', scale=1.0, flip=1):
    """자루 밑동이 (ox, oy), 자루가 ang 도(화면에서 위가 +) 방향을 본다."""
    p = STYLE[style]
    a = math.radians(ang)
    ux, uy = math.cos(a), -math.sin(a)
    vx, vy = -uy * flip, ux * flip
    px = im.load()
    for y in range(N):
        for x in range(N):
            dx, dy = x + 0.5 - ox, y + 0.5 - oy
            col = scythe_px((dx * ux + dy * uy) / scale, (dx * vx + dy * vy) / scale, p)
            if col:
                px[x, y] = col

def outline(im):
    src = im.copy().load()
    px = im.load()
    for y in range(N):
        for x in range(N):
            if src[x, y][3]:
                continue
            if any(0 <= x + i < N and 0 <= y + j < N and src[x + i, y + j][3]
                   for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                px[x, y] = INK

def chain(im, p0, p1, sag=8, links=12):
    d = ImageDraw.Draw(im)
    for k in range(links + 1):
        u = k / links
        x = round(p0[0] + (p1[0] - p0[0]) * u)
        y = round(p0[1] + (p1[1] - p0[1]) * u + math.sin(u * math.pi) * sag)
        if k % 2 == 0:
            d.rectangle((x - 3, y - 2, x + 2, y + 2), fill=INK)
            d.rectangle((x - 2, y - 1, x + 1, y + 1), fill=M1)
            d.rectangle((x - 1, y, x, y), fill=INK2)
            d.line((x - 2, y - 1, x, y - 1), fill=M2)
        else:
            d.rectangle((x - 2, y - 3, x + 1, y + 3), fill=INK)
            d.rectangle((x - 1, y - 2, x, y + 2), fill=M0)
            d.line((x - 1, y - 2, x - 1, y), fill=M1)

def new(): return Image.new('RGBA', (N, N), (0, 0, 0, 0))

def fit(im):
    """그린 내용만 잘라 96x96 한가운데(아래쪽 기준)로 옮긴다."""
    box = im.getbbox()
    crop = im.crop(box)
    out = Image.new('RGBA', (OUT_N, OUT_N), (0, 0, 0, 0))
    out.alpha_composite(crop, ((OUT_N - crop.width) // 2, OUT_N - crop.height - 2))
    return out

def stack(ch, im):
    outline(im)
    out = new()
    out.alpha_composite(ch)
    out.alpha_composite(im)
    return fit(out)

def A():
    """큰 낫 두 자루가 V 로 서고 날이 바깥으로 크게 휜다. 사슬은 밑동을 잇는다."""
    im, ch = new(), new()
    chain(ch, (36, 111), (104, 111), sag=5, links=14)
    draw_scythe(im, 38, 110, 70, 'long', 1.0, -1)
    draw_scythe(im, 102, 110, 110, 'long', 1.0, 1)
    return stack(ch, im)

def B():
    """짧고 굵은 손낫 두 자루가 마주 선다. 사슬이 아래로 늘어진다."""
    im, ch = new(), new()
    chain(ch, (46, 110), (94, 110), sag=8, links=12)
    draw_scythe(im, 48, 109, 85, 'stout', 1.1, -1)
    draw_scythe(im, 92, 109, 95, 'stout', 1.1, 1)
    return stack(ch, im)

def C():
    """한 자루는 쥐고, 다른 한 자루는 사슬 끝에서 휘돈다."""
    im, ch = new(), new()
    chain(ch, (42, 106), (78, 72), sag=-8, links=10)
    draw_scythe(im, 36, 112, 58, 'hook', 0.98, -1)
    draw_scythe(im, 80, 74, -24, 'hook', 0.74, 1)
    return stack(ch, im)

sheet = Image.new('RGBA', (OUT_N * 3 * 3 + 8 * 2, OUT_N * 3), (58, 66, 58, 255))
for i, (k, f) in enumerate((('A', A), ('B', B), ('C', C))):
    im = f()
    im.save(os.path.join(HERE, f'icon_{k}.png'))
    sheet.alpha_composite(im.resize((OUT_N * 3, OUT_N * 3), Image.NEAREST), (i * (OUT_N * 3 + 8), 0))
sheet.save(os.path.join(HERE, 'icons.png'))
