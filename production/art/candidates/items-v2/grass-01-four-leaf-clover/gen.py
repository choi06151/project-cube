# 개편 누적 아이템 초원-01 네잎클로버 후보 생성기 (32x32, 투명).
# production/art-candidates/items/gen/lib.lua 의 규칙을 옮겼다:
# 부위별 마스크 -> 가장자리 1칸은 재질의 가장 어두운 색(외곽선), 안쪽은 왼쪽 위 빛 기준 3단 명암 + 반사광.
# 실행: python gen.py  (이 폴더에 clover.png, 미리보기 PNG 를 쓴다)
import math
import os
import sys

from PIL import Image

SIZE = 32
HERE = os.path.dirname(os.path.abspath(__file__))


def pal(out, low, mid, top, hi):
    return {"out": out, "low": low, "mid": mid, "top": top, "hi": hi}


GREEN = pal((22, 50, 34), (46, 112, 62), (76, 166, 84), (136, 214, 112), (196, 240, 150))
GOLD = pal((92, 58, 14), (170, 112, 26), (226, 170, 44), (255, 216, 74), (255, 246, 190))
STEM = pal((24, 52, 30), (52, 104, 48), (88, 150, 64), (128, 186, 84), (128, 186, 84))


def circle(cx, cy, r):
    return lambda x, y: (x - cx) ** 2 + (y - cy) ** 2 <= r * r


def poly(pts):
    def inside(x, y):
        hit = False
        j = len(pts) - 1
        for i in range(len(pts)):
            xi, yi = pts[i]
            xj, yj = pts[j]
            if (yi > y) != (yj > y) and x < (xj - xi) * (y - yi) / (yj - yi) + xi:
                hit = not hit
            j = i
        return hit
    return inside


def union(*fs):
    return lambda x, y: any(f(x, y) for f in fs)


def capsule(pts, r):
    def inside(x, y):
        for (ax, ay), (bx, by) in zip(pts, pts[1:]):
            vx, vy = bx - ax, by - ay
            t = max(0.0, min(1.0, ((x - ax) * vx + (y - ay) * vy) / (vx * vx + vy * vy)))
            if (x - ax - t * vx) ** 2 + (y - ay - t * vy) ** 2 <= r * r:
                return True
        return False
    return inside


def mask(pred):
    return [[pred(x + 0.5, y + 0.5) for x in range(SIZE)] for y in range(SIZE)]


def dist_map(m):
    d = [[0.0] * SIZE for _ in range(SIZE)]
    for y in range(SIZE):
        for x in range(SIZE):
            if not m[y][x]:
                continue
            best = 99.0
            for yy in range(max(0, y - 6), min(SIZE, y + 7)):
                for xx in range(max(0, x - 6), min(SIZE, x + 7)):
                    if not m[yy][xx]:
                        best = min(best, (x - xx) ** 2 + (y - yy) ** 2)
            best = min(best, min(x + 1, SIZE - x, y + 1, SIZE - y) ** 2)
            d[y][x] = math.sqrt(best)
    return d


def shade(img, pred, p):
    m = mask(pred)
    d = dist_map(m)
    cells = [(x, y) for y in range(SIZE) for x in range(SIZE) if m[y][x]]
    x0 = min(c[0] for c in cells)
    x1 = max(c[0] for c in cells)
    y0 = min(c[1] for c in cells)
    y1 = max(c[1] for c in cells)
    cx, cy, bw = (x0 + x1) / 2, (y0 + y1) / 2, max(4, x1 - x0 + 1)

    def D(x, y):
        return 0.0 if x < 0 or y < 0 or x >= SIZE or y >= SIZE else d[y][x]

    lx, ly = -0.55, -0.83
    for x, y in cells:
        if D(x, y) <= 1.0:
            c = p["out"]
        else:
            gx = (D(x + 1, y) - D(x - 1, y)) * 0.5
            gy = (D(x, y + 1) - D(x, y - 1)) * 0.5
            ln = math.hypot(gx, gy)
            lit = (-gx * lx - gy * ly) / ln if ln > 0.01 else 0.0
            e = max(0.0, min(1.0, 1 - D(x, y) / 5))
            v = 0.5 + 0.5 * lit * e + 0.16 * ((-(x - cx) * 0.55 - (y - cy) * 0.83) / (bw * 0.5))
            c = p["low"] if v < 0.3 else p["mid"] if v < 0.62 else p["top"]
            if D(x, y) <= 2.2 and lit < -0.35 and c != p["low"]:
                c = p["top"]
        img.putpixel((x, y), c + (255,))
    return {"m": m, "D": D}


# 하트 잎 한 장: 끝(v=0)이 가운데를 향하고 바깥 가장자리(v=9) 가운데에 홈이 있다. v 마다 칠할 u 범위.
HEART = [
    [(0, 0)],
    [(-1, 1)],
    [(-2, 2)],
    [(-3, 3)],
    [(-4, 4)],
    [(-5, 5)],
    [(-6, 6)],
    [(-6, 6)],
    [(-6, 6)],
    [(-6, -1), (1, 6)],
    [(-5, -2), (2, 5)],
]

# 잎 방향별 (u, v) -> 화면 칸. 가운데 칸은 (16, 14).
DIRECTIONS = {
    "up": lambda u, v: (16 + u, 13 - v),
    "right": lambda u, v: (17 + v, 14 + u),
    "down": lambda u, v: (16 - u, 15 + v),
    "left": lambda u, v: (15 - v, 14 - u),
}


def leaf_cells(direction):
    to_xy = DIRECTIONS[direction]
    cells = set()
    for v, spans in enumerate(HEART):
        for a, b in spans:
            for u in range(a, b + 1):
                cells.add(to_xy(u, v))
    return cells


def cell_pred(cells):
    return lambda x, y: (int(x), int(y)) in cells


def vein(img, info, direction, color):
    # 잎 가운데 접힌 선: 끝 가까이부터 홈 바로 앞까지.
    to_xy = DIRECTIONS[direction]
    for v in range(2, 9):
        x, y = to_xy(0, v)
        if info["m"][y][x] and info["D"](x, y) > 1.4:
            img.putpixel((x, y), color + (255,))


def build():
    img = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    # 줄기: 가운데에서 오른쪽 아래 빈 틈으로 휘어 내려간다(맨 뒤).
    shade(img, capsule([(17.5, 15.5), (21.5, 21.0), (24.5, 27.0), (26.0, 30.0)], 1.2), STEM)
    for direction in ("up", "left", "down"):
        info = shade(img, cell_pred(leaf_cells(direction)), GREEN)
        vein(img, info, direction, GREEN["low"])
    gold = shade(img, cell_pred(leaf_cells("right")), GOLD)
    vein(img, gold, "right", GOLD["low"])
    # 금잎 하이라이트: 위쪽 볼의 왼쪽 위 + 흰 점 한 칸
    for x, y in [(23, 9), (24, 9), (23, 10)]:
        if gold["m"][y][x] and gold["D"](x, y) > 1.4:
            img.putpixel((x, y), GOLD["hi"] + (255,))
    # 네 잎이 모이는 가운데 매듭
    shade(img, cell_pred({(16, 14), (15, 14), (16, 13), (17, 14), (16, 15)}), GREEN)
    # 잎 밖 반짝임: 금잎 오른쪽 위에 작은 십자와 점 하나
    spark = GOLD["hi"] + (255,)
    for x, y in [(29, 4), (28, 4), (30, 4), (29, 3), (29, 5), (26, 2)]:
        if img.getpixel((x, y))[3] == 0:
            img.putpixel((x, y), spark)
    return img


def main():
    img = build()
    img.save(os.path.join(HERE, "clover.png"))
    img.resize((SIZE * 8, SIZE * 8), Image.NEAREST).save(os.path.join(HERE, "clover-x8.png"))
    colors = {c for c in img.getdata() if c[3] > 0}
    print(f"colors={len(colors)}")


if __name__ == "__main__":
    sys.exit(main())
