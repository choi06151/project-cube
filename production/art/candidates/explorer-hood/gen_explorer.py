"""청록 두건 탐험가 32x32 4방향 8프레임 걷기 시트 생성기 (후보 아트).

출력: explorer_walk_sheet.png (256x128, 8열x4행, 행 순서: 아래/왼쪽/오른쪽/위쪽)
셀마다 발밑 피벗은 (16, 31). 시트에는 글자·격자선·그림자를 넣지 않는다.
실행: python gen_explorer.py
"""
import os
from PIL import Image

W = H = 32
HERE = os.path.dirname(os.path.abspath(__file__))

PAL = {
    "hood":   (0x2f, 0x5d, 0x66), "hood_l": (0x4d, 0x86, 0x8b), "hood_d": (0x1f, 0x3e, 0x48),
    "inner":  (0x13, 0x22, 0x2b),
    "cape":   (0x3d, 0x31, 0x70), "cape_l": (0x56, 0x49, 0x96), "cape_d": (0x28, 0x21, 0x52),
    "mint":   (0xa9, 0xde, 0xc8), "mint_d": (0x7c, 0xb5, 0xa3),
    "gem":    (0xc3, 0xf5, 0x78), "gem_h": (0xf2, 0xff, 0xc6), "gem_d": (0x7d, 0xc0, 0x40),
    "skin":   (0xee, 0xae, 0x82), "skin_d": (0xc9, 0x80, 0x5d),
    "hair":   (0x1c, 0x17, 0x22), "eye": (0x22, 0x16, 0x1a),
    "pants":  (0xcb, 0x8c, 0x2e), "pants_l": (0xe3, 0xab, 0x4c), "pants_d": (0x96, 0x62, 0x20),
    "boot":   (0x2e, 0x28, 0x32), "boot_l": (0x4a, 0x41, 0x4d), "boot_d": (0x1b, 0x17, 0x1f),
    "belt":   (0x5d, 0x3e, 0x2a), "buckle": (0x9d, 0xa0, 0xa6),
    "ring":   (0xb9, 0xc2, 0xca), "ring_d": (0x7d, 0x87, 0x90),
}
OUTLINE_BASE = (20, 14, 28)
LIGHTABLE = {"hood", "cape", "pants", "boot"}
DARKABLE = {"hood", "cape", "pants"}

# 걷기 주기 (프레임 0 = 왼발 착지, 4 = 오른발 착지)
BOB = [1, 1, 0, 0, 1, 1, 0, 0]              # 착지 때 몸이 1px 낮아진다
LIFT_L = [0, 0, 0, 0, 1, 2, 2, 1]           # 왼발이 땅에서 뜬 높이
LIFT_R = [1, 2, 2, 1, 0, 0, 0, 0]
OFF_L = [3, 2, 0, -2, -3, -1, 1, 3]         # 옆모습에서 발이 앞(+)/뒤(-)로 간 거리
OFF_R = [-3, -1, 1, 3, 3, 2, 0, -2]


class Cv:
    def __init__(self):
        self.k = [[None] * W for _ in range(H)]

    def px(self, x, y, key):
        if 0 <= x < W and 0 <= y < H:
            self.k[y][x] = key

    def rect(self, x0, y0, x1, y1, key):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.px(x, y, key)

    def span(self, y, x0, x1, key):
        self.rect(x0, y, x1, y, key)

    def mirror(self):
        c = Cv()
        for y in range(H):
            for x in range(W):
                c.k[y][x] = self.k[y][W - 1 - x]
        return c

    def get(self, x, y):
        if 0 <= x < W and 0 <= y < H:
            return self.k[y][x]
        return None


def shade(cv):
    """위쪽 가장자리는 밝게, 아래·오른쪽 가장자리는 어둡게 (한 픽셀 림)."""
    out = [row[:] for row in cv.k]
    for y in range(H):
        for x in range(W):
            key = cv.k[y][x]
            if key in LIGHTABLE and cv.get(x, y - 1) != key and cv.get(x, y - 1) not in (None,) + tuple(
                    k for k in LIGHTABLE if k == key):
                pass
            if key in LIGHTABLE:
                up = cv.get(x, y - 1)
                if up != key and key + "_l" in PAL and up != key + "_l":
                    out[y][x] = key + "_l"
            if key in DARKABLE:
                r = cv.get(x + 1, y)
                dn = cv.get(x, y + 1)
                if (r != key and r != key + "_d" and r != key + "_l") or (dn != key and dn is not None and dn != key + "_d" and dn != key + "_l"):
                    if out[y][x] == key:
                        out[y][x] = key + "_d"
    cv.k = out


def to_image(cv):
    img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    p = img.load()
    for y in range(H):
        for x in range(W):
            k = cv.k[y][x]
            if k:
                p[x, y] = PAL[k] + (255,)
    # 외곽선: 이웃 색을 어둡게 눌러서 그린다
    src = img.copy().load()
    for y in range(H):
        for x in range(W):
            if src[x, y][3] == 0:
                for dx, dy in ((0, -1), (-1, 0), (1, 0), (0, 1)):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < W and 0 <= ny < H and src[nx, ny][3]:
                        c = src[nx, ny]
                        p[x, y] = tuple(int(c[i] * 0.28 + OUTLINE_BASE[i] * 0.72) for i in range(3)) + (255,)
                        break
    return img


# ---------------------------------------------------------------- 공통 조각
# 위에서 내려다본 쿼터뷰: 머리(두건)가 크고 몸은 작다. 발밑 y=30(외곽선 31).
def ring(cv, cx, cy):
    """허리 고리: 속이 빈 3x3 사각 고리 (가운데는 비워 둔다)."""
    for dx in (-1, 0, 1):
        cv.px(cx + dx, cy - 1, "ring")
        cv.px(cx + dx, cy + 1, "ring_d")
    cv.px(cx - 1, cy, "ring")
    cv.px(cx + 1, cy, "ring_d")
    cv.px(cx, cy, None)


def leg_front(cv, x0, lift, b):
    top = 25 + b
    bt = 28 - lift
    if bt - 1 >= top:
        cv.rect(x0, top, x0 + 2, bt - 1, "pants")
    cv.rect(x0, bt, x0 + 2, bt, "boot")
    cv.rect(x0 - 1, bt + 1, x0 + 3, bt + 2, "boot")


def cape_rows(cv, top, hem, rows, hem_x):
    y, n = top, 0
    while y < hem:
        a, c = rows[min(n, len(rows) - 1)] if hem - y > 2 else rows[-1]
        cv.span(y, a, c, "cape")
        y += 1
        n += 1
    a, c = hem_x
    cv.span(hem, a, c, "mint")
    cv.span(hem + 1, a, c, "cape")
    cv.px(a, hem + 1, None)
    cv.px(c, hem + 1, None)
    cv.px(a, hem, "mint_d")
    cv.px(c, hem, "mint_d")


def dome_highlight(cv, x0, y0, x1, y1):
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            if cv.get(x, y) == "hood":
                cv.px(x, y, "hood_l")


# ---------------------------------------------------------------- 정면 / 후면
def draw_front(i, back=False):
    cv = Cv()
    b = BOB[i]
    hb = BOB[(i - 1) % 8]          # 망토 밑단은 한 프레임 늦다
    tb = BOB[(i - 2) % 8]          # 두건 끝은 두 프레임 늦다
    tip = tb - b

    sx_r = 1 if LIFT_R[i] == 2 else 0
    sx_l = -1 if LIFT_L[i] == 2 else 0
    leg_front(cv, 12 + sx_r, LIFT_R[i], b)     # 이미지 왼쪽 = 캐릭터 오른쪽
    leg_front(cv, 17 + sx_l, LIFT_L[i], b)
    cv.span(24 + b, 11, 21, "belt")
    cv.span(24 + b, 15, 16, "buckle")

    cape_rows(cv, 18 + b, 22 + hb, [(11, 20), (10, 21), (10, 21), (9, 22)], (9, 22))
    hl = -round(OFF_L[i] / 3)
    hr = -round(OFF_R[i] / 3)
    for hx, h in ((8, hr), (22, hl)):
        y = 21 + b + h
        cv.rect(hx, y, hx + 1, y + 1, "skin")
        cv.px(hx + (1 if hx < 15 else 0), y + 1, "skin_d")
    ring(cv, 21, 26 + b)

    # ---- 두건: 위에서 본 둥근 지붕
    hy = b
    rows = {5: (12, 19), 6: (10, 21), 7: (9, 22)}
    for y, (a, c) in rows.items():
        cv.span(y + hy, a, c, "hood")
    for y in range(8, 15):
        cv.span(y + hy, 8, 23, "hood")
    cv.span(15 + hy, 9, 22, "hood")
    cv.span(16 + hy, 9, 22, "hood")
    cv.span(17 + hy, 11, 20, "hood_d")
    # 접힌 두건 끝: 위로 솟아 왼쪽으로 처지는 굵은 쐐기
    t = hy + tip
    cv.span(3 + t, 6, 9, "hood")
    cv.span(4 + t, 5, 12, "hood")
    cv.span(5 + hy, 8, 11, "hood")
    cv.px(5, 4 + t, "hood_d")
    cv.px(5, 5 + t, "hood_d") if tip >= 0 else None
    if not back:
        cv.rect(11, 11 + hy, 20, 16 + hy, "inner")      # 얼굴 구멍의 그늘 (눈은 가려진다)
        cv.span(10 + hy, 11, 20, "hood_l")              # 접힌 두건 앞 테두리
        cv.px(10, 11 + hy, "hood_l")
        cv.px(21, 11 + hy, "hood_d")
        cv.rect(13, 15 + hy, 18, 16 + hy, "skin")       # 코끝·입·턱만 보인다
        cv.px(18, 15 + hy, "skin_d")
        cv.span(16 + hy, 17, 18, "skin_d")
        cv.px(15, 14 + hy, "skin_d")
        cv.px(16, 14 + hy, "skin_d")
        # 옷깃 + 결정 브로치
        cv.px(15, 18 + b, "gem_h")
        cv.px(16, 18 + b, "gem")
        cv.px(15, 19 + b, "gem")
        cv.px(16, 19 + b, "gem_d")
    else:
        for y in range(9 + hy, 17 + hy):
            cv.px(15, y, "hood_d")
    dome_highlight(cv, 10, 6 + hy, 14, 8 + hy)
    if back:
        cv = cv.mirror()
    return cv


# ---------------------------------------------------------------- 옆모습 (기본 방향 = 왼쪽)
def draw_side(i, near):
    """near='L': 왼쪽을 보고 걷는다(허리 고리 보임). near='R': 오른쪽을 보고 걷는다
    (두건 접힌 끝 보임, 호출쪽이 좌우 반전). 반환은 왼쪽 방향 기준 캔버스."""
    cv = Cv()
    b = BOB[i]
    hb = BOB[(i - 1) % 8]
    tb = BOB[(i - 2) % 8]
    tip = tb - b
    far = "R" if near == "L" else "L"
    off = {"L": OFF_L[i], "R": OFF_R[i]}
    lift = {"L": LIFT_L[i], "R": LIFT_R[i]}

    def leg(side, tone):
        cx = 16 - off[side]
        lf = lift[side]
        top = 25 + b
        bt = 28 - lf
        if bt - 1 >= top:
            cv.rect(cx - 1, top, cx + 1, bt - 1, "pants" if tone else "pants_d")
        kb = "boot" if tone else "boot_d"
        cv.rect(cx - 1, bt, cx + 1, bt, kb)
        cv.rect(cx - 2, bt + 1, cx + 1, bt + 1, kb)
        cv.rect(cx - 3, bt + 2, cx + 1, bt + 2, kb)
        cv.px(cx - 3, bt + 2, "boot_l" if tone else kb)

    leg(far, False)
    leg(near, True)
    cv.span(24 + b, 11, 21, "belt")
    cv.px(14, 24 + b, "buckle")
    cape_rows(cv, 18 + b, 22 + hb, [(12, 21), (11, 22), (11, 22), (10, 23)], (10, 23))
    if near == "L":
        ring(cv, 16, 26 + b)
    hx = 15 + round(-off[near] / 1.5)
    cv.rect(hx, 22 + b, hx + 1, 23 + b, "skin")
    cv.px(hx + 1, 23 + b, "skin_d")

    # ---- 두건 옆모습
    hy = b
    for y, (a, c) in {5: (12, 20), 6: (10, 22), 7: (9, 23)}.items():
        cv.span(y + hy, a, c, "hood")
    for y in range(8, 15):
        cv.span(y + hy, 8, 24, "hood")
    cv.span(15 + hy, 8, 24, "hood")
    cv.span(16 + hy, 9, 23, "hood")
    cv.span(17 + hy, 11, 22, "hood_d")
    cv.rect(8, 11 + hy, 15, 16 + hy, "inner")           # 앞이 열린 얼굴 구멍
    cv.span(10 + hy, 8, 14, "hood_l")                   # 앞 처마
    cv.rect(8, 15 + hy, 12, 16 + hy, "skin")            # 눈은 가려지고 코끝·입·턱만
    cv.px(8, 15 + hy, None)
    cv.px(12, 15 + hy, "skin_d")
    cv.px(12, 16 + hy, "skin_d")
    cv.px(9, 14 + hy, "skin_d")
    cv.px(11, 18 + b, "gem_h")
    cv.px(10, 19 + b, "gem")
    cv.px(11, 19 + b, "gem_d")
    t = hy + tip
    if near == "R":
        cv.span(4 + t, 21, 25, "hood")
        cv.span(5 + t, 22, 27, "hood")
        cv.span(6 + t, 25, 28, "hood")
        cv.px(28, 7 + t, "hood_d")
        cv.px(27, 7 + t, "hood")
    else:
        cv.span(4 + hy, 20, 22, "hood")
        cv.span(3 + t, 21, 23, "hood_d")
        cv.px(24, 5 + t, "hood_d")
    dome_highlight(cv, 11, 6 + hy, 15, 8 + hy)
    return cv


def render_row(direction):
    imgs = []
    for i in range(8):
        if direction == "down":
            cv = draw_front(i, False)
        elif direction == "up":
            cv = draw_front(i, True)
        elif direction == "left":
            cv = draw_side(i, "L")
        else:
            cv = draw_side(i, "R").mirror()
        shade(cv)
        imgs.append(to_image(cv))
    return imgs


def main():
    sheet = Image.new("RGBA", (W * 8, H * 4), (0, 0, 0, 0))
    for r, d in enumerate(("down", "left", "right", "up")):
        for c, im in enumerate(render_row(d)):
            sheet.paste(im, (c * W, r * H))
    path = os.path.join(HERE, "explorer_walk_sheet.png")
    sheet.save(path)
    prev = sheet.resize((W * 8 * 4, H * 4 * 4), Image.NEAREST)
    bg = Image.new("RGBA", prev.size, (150, 170, 120, 255))
    # 셀 격자는 미리보기에만 그린다 (시트에는 없음)
    from PIL import ImageDraw
    bg.alpha_composite(prev)
    d = ImageDraw.Draw(bg)
    for x in range(0, prev.size[0] + 1, W * 4):
        d.line([(x, 0), (x, prev.size[1])], fill=(0, 0, 0, 60))
    for y in range(0, prev.size[1] + 1, H * 4):
        d.line([(0, y), (prev.size[0], y)], fill=(0, 0, 0, 60))
    bg.save(os.path.join(HERE, "preview_x4.png"))
    print("saved", path)


if __name__ == "__main__":
    main()
