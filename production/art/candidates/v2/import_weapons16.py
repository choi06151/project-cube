"""runs16/weapon-W0xx/frame-sprite.png(16px)를 Assets/03.Art/Resources/Weapons/W0xx.png 로 복사하고,
쥐는 자리(WeaponHoldCatalog)와 효과 색(WeaponVisualCatalog)을 그림에서 재어 C# 줄로 찍는다(저작 보조, PROVISIONAL).
실행: python import_weapons16.py  → holds16.txt, colors16.txt"""
import colorsys
import math
import os
import shutil

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", "..", "..", ".."))
DEST = os.path.join(ROOT, "Assets", "03.Art", "Resources", "Weapons")

# 도감 무기 모양으로 정한 쥐는 법. 나머지는 근접 = Swing, 던지는 것 = Carry.
THRUST = {"W003", "W024", "W029", "W030", "W037", "W052"}
AIM = {"W017", "W019", "W021", "W033", "W043", "W047", "W049", "W051", "W053"}
CARRY = {"W001", "W004", "W006", "W007", "W008", "W011", "W013", "W025", "W026", "W028", "W031", "W036",
         "W039", "W042", "W045", "W018"}


def opaque(im):
    w, h = im.size
    return [(x, y) for y in range(h) for x in range(w) if im.getpixel((x, y))[3] > 0]


def hold_of(wid, im):
    pts = opaque(im)
    cx = sum(p[0] for p in pts) / len(pts)
    cy = sum(p[1] for p in pts) / len(pts)
    if wid in CARRY or wid in AIM:
        style = "Aim" if wid in AIM else "Carry"
        return style, round(cx), round(cy), 0
    # 16px 무기 원화는 모두 손잡이를 왼쪽 아래에 두고 대각선으로 그렸다. 왼쪽 아래 모서리에서 가장 가까운 도트에서
    # 한 칸 안쪽을 쥐고, 거기서 가장 먼 도트 쪽을 무기가 뻗는 방향으로 본다.
    w, h = im.size
    end = min(pts, key=lambda p: p[0] + (h - 1 - p[1]))
    far = max(pts, key=lambda p: (p[0] - end[0]) ** 2 + (p[1] - end[1]) ** 2)
    length = math.hypot(far[0] - end[0], far[1] - end[1])
    ux, uy = (far[0] - end[0]) / length, (far[1] - end[1]) / length
    want = (end[0] + ux * 1.5, end[1] + uy * 1.5)
    grip = min(pts, key=lambda p: (p[0] - want[0]) ** 2 + (p[1] - want[1]) ** 2)
    axis = round(math.degrees(math.atan2(-uy, ux))) % 360
    return ("Thrust" if wid in THRUST else "Swing"), grip[0], grip[1], axis


def color_of(im):
    best, score = (200, 200, 200), -1
    counts = {}
    for p in opaque(im):
        c = im.getpixel(p)[:3]
        counts[c] = counts.get(c, 0) + 1
    for c, n in counts.items():
        h, l, s = colorsys.rgb_to_hls(*(v / 255 for v in c))
        if l < 0.25 or l > 0.92:
            continue
        val = n * (0.3 + s)
        if val > score:
            best, score = c, val
    return best


def main():
    holds, colors = [], []
    for n in range(1, 55):
        wid = f"W{n:03d}"
        src = os.path.join(HERE, "runs16", f"weapon-{wid}", "frame-sprite.png")
        im = Image.open(src).convert("RGBA")
        assert im.size == (16, 16), (wid, im.size)
        shutil.copyfile(src, os.path.join(DEST, f"{wid}.png"))
        style, gx, gy, axis = hold_of(wid, im)
        holds.append(f'            ["{wid}"] = new(WeaponHoldStyle.{style}, {gx}, {gy}, {axis}),')
        r, g, b = color_of(im)
        colors.append(f'            ["{wid}"] = new Color({r / 255:.2f}f, {g / 255:.2f}f, {b / 255:.2f}f, 1f),')
    open(os.path.join(HERE, "holds16.txt"), "w", encoding="utf-8").write("\n".join(holds) + "\n")
    open(os.path.join(HERE, "colors16.txt"), "w", encoding="utf-8").write("\n".join(colors) + "\n")
    print("imported 54")


if __name__ == "__main__":
    main()
