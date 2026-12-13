"""눈꽃 해파리(빙판 사수) 완성형 도트. 크기 0.9 → 갓~촉수 끝 약 34px, 땅 위 약 10px에 떠 있다. 옆에서 본 반구 갓(가장자리가
여섯 갈래 눈 결정처럼 톱니), 반투명한 흰 몸, 분홍 가장자리와 촉수 끝, 리본 같은 촉수 여섯 가닥. 갓 안의 핵이 쏘기 전 밝아진다."""
import math, os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
from enemy_pixel import Canvas, render, Pen, hexc, style_ramp, far_of, style_outline, make_enemy

W, H = 48, 52
G = 49
BX = 24
OUTLINE = style_outline(250)
BELL = style_ramp(222, 0.20, 0.05, cool=0.05, values=(0.44, 0.58, 0.70, 0.81, 0.89, 0.96))
PINK = style_ramp(338, 0.42, 0.26, cool=0.0)
CORE = [hexc('7fd6f0'), hexc('bff0ff'), hexc('ffffff')]


def build(dy=0, sx=1.0, sy=1.0, core=0, curl=0, wave=0, shrink=False, shots=False):
    """sx·sy: 갓 늘이기. core: 0 희미 / 1 밝음 / 2 가장 밝음. curl: 촉수가 위로 말림(0~2). wave: 촉수 물결 위상."""
    c = Canvas(W, H)
    top = 6 + dy
    rx, ry = 13 * sx, 11 * sy
    if shrink:
        rx, ry = 10, 8
    cy = top + ry
    # 갓: 아래가 잘린 반구 + 결정 톱니 가장자리
    for y in range(H):
        for x in range(W):
            if ((x + 0.5 - BX) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2 <= 1 and y + 0.5 <= cy + 1:
                c.grid[y][x] = 'b'
    for k in range(6):
        x = BX - rx + (k + 0.5) * (2 * rx / 6)
        c.poly([(x - 2.5, cy), (x + 2.5, cy), (x, cy + 3.5)], 'r')
    # 촉수 여섯
    tent = []
    for k in range(6):
        x0 = BX - rx * 0.7 + k * (rx * 1.4 / 5)
        pts = []
        for j in range(8):
            t = j / 7
            ln = (15 - curl * 3) * t
            xx = x0 + math.sin(wave + j * 0.9 + k) * 1.4 + (k - 2.5) * curl * t * 1.8
            yy = cy + 3 + ln - curl * 1.0 * t * t
            pts.append((xx, yy))
        tent.append(pts)
    ramps = {'b': BELL, 'r': PINK, 't': BELL}
    z = {'t': 0, 'b': 1, 'r': 2}
    img = render(c, ramps, z, OUTLINE, bias={'b': -0.2, 't': -0.1})
    pen = Pen(img)
    p = pen.p
    # 반투명 느낌: 갓 안쪽 옅은 결
    for y in range(int(top + 2), int(cy)):
        for x in range(W):
            if c.grid[y][x] == 'b' and (x + y) % 5 == 0:
                p(x, y, BELL[3])
    # 촉수: 외곽선 없는 2px 리본(밝은 줄 + 그늘 줄)
    for pts in tent:
        for (ax, ay), (bx, by2) in zip(pts, pts[1:]):
            for i in range(5):
                t = i / 4
                x, y = round(ax + (bx - ax) * t), round(ay + (by2 - ay) * t)
                if c.grid[y][x] is None:
                    p(x, y, BELL[4]); 
                    if c.grid[y][x + 1] is None:
                        p(x + 1, y, BELL[1])
    # 촉수 끝 분홍
    for pts in tent:
        x, y = pts[-1]
        p(round(x), round(y), PINK[4]); p(round(x), round(y) - 1, PINK[3])
    # 핵
    kx, ky = BX, int(cy - ry * 0.45)
    size = 2 + core
    for y in range(ky - size + 1, ky + size):
        for x in range(kx - size + 1, kx + size):
            if abs(x - kx) + abs(y - ky) < size:
                p(x, y, CORE[min(2, core + (1 if abs(x - kx) + abs(y - ky) < size - 1 else 0))])
    if core == 2:
        for x, y in ((kx - 6, ky - 4), (kx + 6, ky - 4), (kx, ky - 8)):
            p(x, y, CORE[1])
    if shots:
        for k in range(6):
            a = math.radians(k * 60 + 30)
            x, y = round(BX + math.cos(a) * (rx + 5)), round(cy + math.sin(a) * (ry + 2))
            pen.stamp(x - 1, y - 1, [".O.", "OcO", ".O."], {'O': OUTLINE, 'c': CORE[1]})
    return img, G


POSES = [
    dict(dy=0, wave=0),
    dict(dy=2, wave=1.5),
    dict(sx=0.85, sy=1.15, wave=0.7, dy=-1),
    dict(sx=1.12, sy=0.85, wave=2.2, dy=1),
    dict(sx=1.12, sy=1.08, core=1, curl=1, dy=-1),
    dict(sx=1.2, sy=1.12, core=2, curl=2, dy=-2),
    dict(sx=0.8, sy=0.9, core=1, curl=0, wave=0.3, shots=True),
    dict(shrink=True, dy=6, wave=1.0),
    dict(shrink=True, dy=6, wave=1.0),
]
if __name__ == '__main__':
    make_enemy('snow_jelly', build, POSES, HERE, anchor_x=BX)
