# 검 그림(각도마다 새로 찍는다). export_game.py 가 exec 로 불러 gen.py 의 평면 blade_img 를 덮어쓴다.
# 디렉터 요청(2026-12-21): 입체감. 마름모 단면의 면 나눔(밝은 날·능선·그늘 면) + 두께 옆면 + 손잡이·가드의 둥근 명암. PROVISIONAL(확정 아님).
# 색은 gen.py 가 정한 팔레트 상수만 쓴다. 빛은 화면 좌상단.
DEPTH = ((1, 0), (1, 1), (2, 1))     # 두께: 면 아래·오른쪽으로 밀려 보이는 옆면
_solid = {}


def blade_img(ang):
    key = round(ang % 360, 1)
    if key in _solid:
        return _solid[key]
    a = math.radians(ang)
    ux, uy = math.cos(a), math.sin(a)
    nx, ny = uy, -ux
    flip = -1 if (-nx + ny) > 0 else 1        # s<0 이 빛을 받는 쪽
    px0, py0 = N / 2 - ux * 25.5, N / 2 + uy * 25.5
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    p = im.load()
    side = {}                                  # 면 픽셀 → 그 옆면 색
    for y in range(N):
        for x in range(N):
            dx, dy = x - px0, py0 - y
            t = (dx * ux + dy * uy) * 1.414 + 13
            s = (dx * nx + dy * ny) * 1.414 * flip
            col = edge = None
            if 30 <= t <= 85:                   # 칼날
                hw = min(5.4, (86 - t) * 0.6)
                if abs(s) <= hw:
                    if s <= -hw + 1.5:
                        col = M3                # 빛 받는 날
                    elif s < -0.9:
                        col = M2 if t < 66 else M3
                    elif s <= 0.2:
                        col = M3                # 능선 반사
                    elif s <= 1.4:
                        col = M0                # 능선 그림자
                    elif s < hw - 1.4:
                        col = M1
                    else:
                        col = M2                # 그늘 쪽 날의 되비침
                    if 34 <= t < 58 and -0.9 < s <= 1.4:
                        col = M0 if s > -0.3 else M1    # 홈
                    edge = M0
            if 16 <= t <= 28 and abs(s) <= 2.4:     # 손잡이(원기둥)
                col = W2 if s < -0.8 else W1 if s < 0.9 else W0
                if t % 4 >= 2:
                    col = W1 if s < -0.8 else W0
                edge = INK2
            if 26.5 <= t <= 33.5 and abs(s) <= 11.5:    # 가드(둥근 막대)
                col = G2 if t >= 31.5 and s < 3 else G1 if t >= 29 else G0
                if abs(s) >= 8.5:
                    col = G2 if t >= 30 and s < 0 else G1 if s < 0 else G0
                if (t - 30) ** 2 + s * s <= 7:          # 가드 가운데 보석
                    col = M3 if s < -0.4 and t >= 30 else M1 if s > 0.6 else M2
                edge = G0
            r = (t - 13) ** 2 + s * s                   # 손잡이 끝(구)
            if r <= 21:
                col = G2 if (t - 14.5) ** 2 + (s + 1.8) ** 2 <= 6 else G1 if s < 1.2 and t >= 11.5 else G0
                edge = G0
            if col:
                p[x, y] = col
                side[x, y] = edge

    for (x, y), edge in side.items():
        for dx, dy in DEPTH:
            q = (x + dx, y + dy)
            if 0 <= q[0] < N and 0 <= q[1] < N and not p[q][3]:
                p[q] = edge

    src = im.copy().load()
    for y in range(N):
        for x in range(N):
            if src[x, y][3]:
                continue
            n = [(i, j) for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))
                 if 0 <= x + i < N and 0 <= y + j < N and src[x + i, y + j][3]]
            if n:
                p[x, y] = INK2 if all(i > 0 or j > 0 for i, j in n) else INK
    _solid[key] = im
    return im
