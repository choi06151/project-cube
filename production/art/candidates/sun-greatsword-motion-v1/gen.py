# 태양의 대검(원화 v7 B2) 3타 공격 모션 후보 3개의 미리보기 GIF. 실행: python gen.py  (동쪽을 보는 모습만. 채택 후 8방향으로 만든다)
# 좌표: 발밑 원점, x = 앞(오른쪽), y = 위. 검 각도 = 칼끝 방향(0 = 앞, 90 = 위). PROVISIONAL(확정 아님) 후보.
import importlib.util
import math
import os

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.dirname(HERE)
spec = importlib.util.spec_from_file_location('rig', os.path.join(ART, 'traveler-sword-v10', 'rig.py'))
rig = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rig)


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


INK, WHITE = rgb('1a1426'), rgb('f4f1e4')
G0, G1, G2 = rgb('a8621f'), rgb('e0a83a'), rgb('ffe27a')
V0, V1, V2 = rgb('8c1c24'), rgb('f0502a'), rgb('ffc845')
GRASS, GRASS_DARK = (95, 150, 80, 255), (74, 126, 66, 255)


def split_sword():
    """완성 그림에서 가장 큰 덩어리를 본체로, 나머지를 떠 있는 조각으로 나눈다."""
    art = Image.open(os.path.join(ART, 'sun-greatsword-v7', 'WPN_SunGreatsword_Idle_B2.png')).convert('RGBA')
    pixels = art.load()
    seen, groups = set(), []
    for y in range(art.height):
        for x in range(art.width):
            if (x, y) in seen or not pixels[x, y][3]:
                continue
            stack, group = [(x, y)], []
            seen.add((x, y))
            while stack:
                cx, cy = stack.pop()
                group.append((cx, cy))
                for q in ((cx + 1, cy), (cx - 1, cy), (cx, cy + 1), (cx, cy - 1)):
                    if 0 <= q[0] < art.width and 0 <= q[1] < art.height and q not in seen and pixels[q][3]:
                        seen.add(q)
                        stack.append(q)
            groups.append(group)
    groups.sort(key=len, reverse=True)
    body = Image.new('RGBA', art.size)
    for q in groups[0]:
        body.putpixel(q, pixels[q])
    gem = [q for q in groups[0] if pixels[q] == rgb('f0502a') and q[1] < 30]
    pivot = (sum(x for x, _ in gem) / len(gem), sum(y for _, y in gem) / len(gem))
    pieces = []
    for group in groups[1:]:
        if len(group) < 8:
            continue
        piece = Image.new('RGBA', art.size)
        for q in group:
            piece.putpixel(q, pixels[q])
        pieces.append((piece, sum(x for x, _ in group) / len(group) - pivot[0], sum(y for _, y in group) / len(group) - pivot[1]))
    return body, pieces, pivot


BODY, PIECES, PIVOT = split_sword()
REST_ANGLE = -83.0        # 원화의 칼끝 방향(아래, 몸 쪽으로 7도).
_cache = {}


def rotated(key, image, angle):
    """6배로 키워 돌린 뒤 칸마다 가장 많은 색을 고른다. 팔레트 밖의 색이 생기지 않는다. 반환 그림의 가운데 = 손잡이 보석."""
    turn = round((angle - REST_ANGLE) / 5) * 5 % 360
    if (key, turn) not in _cache:
        size = 180
        pad = Image.new('RGBA', (size, size))
        pad.paste(image, (round(size / 2 - PIVOT[0]), round(size / 2 - PIVOT[1])))
        if turn:
            big = pad.resize((size * 6, size * 6), Image.NEAREST).rotate(turn, Image.NEAREST)
            source = big.load()
            pad = Image.new('RGBA', (size, size))
            target = pad.load()
            for y in range(size):
                for x in range(size):
                    votes = {}
                    for j in (1, 2, 3, 4):
                        for i in (1, 2, 3, 4):
                            c = source[x * 6 + i, y * 6 + j]
                            votes[c] = votes.get(c, 0) + 1
                    best = max(votes, key=votes.get)
                    if best[3]:
                        target[x, y] = best
        _cache[(key, turn)] = pad
    return _cache[(key, turn)]


W, H, OX, GROUND = 280, 170, 92, 138
PUSH = 24                                  # 휘두르는 검과 효과가 몸을 덮지 않게 앞으로 미는 거리.


def at(x, y):
    return OX + x, GROUND - y


def put_sword(canvas, x, y, angle, spread=0.0, orbit=None, ghost=None):
    """x, y = 손잡이 보석 자리. spread = 조각이 벌어진 정도, orbit = 조각이 도는 각도, ghost = 잔상 색."""
    layers = [(('body',), BODY, 0.0, 0.0)] + [(('piece', n), p, dx, dy) for n, (p, dx, dy) in enumerate(PIECES)]
    turn = math.radians(angle - REST_ANGLE)
    for index, (key, image, dx, dy) in enumerate(layers):
        im = rotated(key, image, angle)
        px, py = at(x, y)
        if index and ghost:
            continue
        if index:
            # 조각의 벌어짐은 검의 좌표에서 바깥쪽으로 민 뒤 검과 함께 돌린다.
            sx, sy = dx * spread, dy * spread * 0.35
            px += sx * math.cos(turn) + sy * math.sin(turn)
            py += -sx * math.sin(turn) + sy * math.cos(turn)
            if orbit is not None:
                a = math.radians(orbit + index * 360 / len(PIECES))
                lx, ly = math.cos(a) * 30, math.sin(a) * 12
                px, py = at(x, y)
                px += lx - (dx * math.cos(turn) + dy * math.sin(turn))
                py += ly - (-dx * math.sin(turn) + dy * math.cos(turn))
        if ghost:
            flat = Image.new('RGBA', im.size, ghost)
            flat.putalpha(im.getchannel('A'))
            im = flat
        canvas.alpha_composite(im, (round(px) - im.width // 2, round(py) - im.height // 2))


def arc(draw, cx, cy, radius, a0, a1, width, squash=1.0, tilt=0.0):
    """초승달 모양 궤적. a0 → a1 쪽이 앞머리(굵고 밝다)."""
    def point(a, r):
        a = math.radians(a)
        x, y = math.cos(a) * r, math.sin(a) * r * squash
        t = math.radians(tilt)
        return at(cx + x * math.cos(t) - y * math.sin(t), cy + x * math.sin(t) + y * math.cos(t))
    for colour, inner, begin in ((V0, 1.0, 0.0), (V1, 0.82, 0.15), (V2, 0.62, 0.35), (G2, 0.42, 0.55), (WHITE, 0.22, 0.72)):
        outer_points, inner_points = [], []
        for i in range(25):
            u = begin + (1 - begin) * i / 24
            a = a0 + (a1 - a0) * u
            thick = width * inner * math.sin(math.pi * min(0.93, 0.08 + u * 0.85))
            outer_points.append(point(a, radius + 2))
            inner_points.append(point(a, radius + 2 - thick))
        draw.polygon(outer_points + inner_points[::-1], fill=colour)


def effect(draw, kind, args):
    if kind == 'arc':
        arc(draw, *args)
    elif kind == 'lines':                      # 찌르기·낙하의 속도선
        x0, y0, x1, y1 = args
        dx, dy = x1 - x0, y1 - y0
        n = math.hypot(dx, dy)
        px, py = -dy / n, dx / n
        for offset, colour, start in ((0, WHITE, 0.0), (6, G2, 0.2), (-6, G2, 0.3), (11, V1, 0.45), (-11, V1, 0.5)):
            draw.line([at(x0 + dx * start + px * offset, y0 + dy * start + py * offset), at(x1 + px * offset, y1 + py * offset)],
                      fill=colour, width=2 if offset == 0 else 1)
    elif kind == 'burst':                      # 타격 섬광
        x, y, r = args
        for i in range(8):
            a = math.pi * i / 4
            long = r if i % 2 == 0 else r * 0.55
            draw.polygon([at(x + math.cos(a) * long, y + math.sin(a) * long), at(x + math.cos(a + 0.5) * r * 0.2, y + math.sin(a + 0.5) * r * 0.2),
                          at(x + math.cos(a - 0.5) * r * 0.2, y + math.sin(a - 0.5) * r * 0.2)], fill=G2)
        sx, sy = at(x, y)
        draw.ellipse([sx - r * 0.3, sy - r * 0.3, sx + r * 0.3, sy + r * 0.3], fill=WHITE)
    elif kind == 'ring':                       # 바닥 충격파
        x, r = args
        sx, sy = at(x, 0)
        for colour, grow, width in ((V1, 4, 2), (G2, 0, 3), (WHITE, -3, 1)):
            rr = r + grow
            draw.ellipse([sx - rr, sy - rr * 0.3, sx + rr, sy + rr * 0.3], outline=colour, width=width)
    elif kind == 'cracks':
        x, reach = args
        for slope, length in ((0.5, 1.0), (-0.45, 0.8), (0.1, 1.2), (-0.1, 0.6)):
            points = [at(x, 0)]
            for i in range(1, 5):
                step = reach * length * i / 4
                points.append(at(x + step, slope * step * 0.3 + (2 if i % 2 else -2)))
            draw.line(points, fill=V1, width=2)
            draw.line(points[:3], fill=V2, width=1)
    elif kind == 'pillar':                     # 빛기둥
        x, half, top = args
        for colour, k in ((V1, 1.0), (V2, 0.72), (G2, 0.46), (WHITE, 0.22)):
            x0, y1 = at(x - half * k, 0)
            x1, y0 = at(x + half * k, top)
            draw.rectangle([x0, y0, x1, y1], fill=colour)
            draw.ellipse([x0 - 3, y1 - half * k * 0.35, x1 + 3, y1 + half * k * 0.35], fill=colour)
    elif kind == 'sun':                        # 머리 위·타격점의 작은 해
        x, y, r = args
        sx, sy = at(x, y)
        for colour, k in ((V0, 1.0), (V1, 0.85), (V2, 0.62), (WHITE, 0.3)):
            draw.ellipse([sx - r * k, sy - r * k, sx + r * k, sy + r * k], fill=colour)
        for i in range(8):
            a = math.pi * i / 4
            draw.line([at(x + math.cos(a) * (r + 2), y + math.sin(a) * (r + 2)), at(x + math.cos(a) * (r + 7), y + math.sin(a) * (r + 7))], fill=G2)


def frame(ms, pose, sword, fx=(), back=(), root=0, hop=0, shake=0, spread=0.0, orbit=None, ghosts=()):
    return dict(ms=ms, pose=pose, sword=sword, fx=list(fx), back=list(back), root=root, hop=hop, shake=shake,
                spread=spread, orbit=orbit, ghosts=list(ghosts))


def pushed(f):
    """뒤에 모아 둔 자세는 그대로 두고, 앞에서 휘두르는 검과 효과만 앞으로 민다."""
    x, y, angle = f['sword']
    if x - f['root'] > -6:
        x += PUSH

    def move(kind, args):
        args = list(args)
        args[0] += PUSH
        if kind == 'lines':
            args[2] += PUSH
        return kind, tuple(args)
    return dict(f, sword=(x, y, angle), fx=[move(*e) for e in f['fx']], back=[move(*e) for e in f['back']])


def render(f):
    f = pushed(f)
    canvas = Image.new('RGBA', (W, H), GRASS)
    d = ImageDraw.Draw(canvas)
    for x in range(0, W, 23):
        d.line([(x, GROUND + 9 + x % 7), (x + 3, GROUND + 9 + x % 7)], fill=GRASS_DARK, width=2)
    px, py = at(f['root'], 0)
    d.ellipse([px - 13, py - 4, px + 13, py + 4], fill=GRASS_DARK)
    sx, sy = at(f['sword'][0], 0)
    d.ellipse([sx - 10, sy - 3, sx + 10, sy + 3], fill=GRASS_DARK)
    for kind, args in f['back']:
        effect(d, kind, args)
    behind = f['sword'][0] < f['root'] - 8
    if behind:
        put_sword(canvas, *f['sword'], f['spread'], f['orbit'])
    cell, _ = rig.draw('E', getattr(rig, f['pose']))
    canvas.alpha_composite(cell, (round(px) - 33, round(py) - 59 - f['hop']))
    if not behind:
        put_sword(canvas, *f['sword'], f['spread'], f['orbit'])
    d = ImageDraw.Draw(canvas)
    for kind, args in f['fx']:
        effect(d, kind, args)
    if f['shake']:
        shaken = Image.new('RGBA', (W, H), GRASS)
        shaken.paste(canvas, (f['shake'], -f['shake'] // 2))
        canvas = shaken
    return canvas


REST = (-27, 40, REST_ANGLE)


def idle(ms=260, root=0):
    return [frame(ms, 'STAND', (root - 27, 40, REST_ANGLE), root=root), frame(ms, 'STAND', (root - 27, 42, REST_ANGLE), root=root)]


def settle(root):
    return [frame(70, 'RISE', (root - 8, 46, -100), root=root), frame(70, 'STAND', (root - 24, 42, -88), root=root)]


def combo_a():
    """A 태풍: 몸 둘레를 크게 도는 원 베기. 내려베기 → 올려베기 → 한 바퀴 돌아 내려찍기."""
    seq = idle()
    # 1타 내려베기
    seq += [frame(80, 'CROUCH', (-20, 50, 130)), frame(150, 'CROUCH', (-18, 56, 118), spread=0.5)]
    seq += [frame(30, 'STEP', (16, 34, -28), [('arc', (6, 32, 58, 125, -28, 22))], root=8,
                  ghosts=[(6, 52, 55, V1)]),
            frame(130, 'STEP', (17, 32, -36), [('arc', (6, 32, 58, 40, -36, 9)), ('burst', (62, 14, 17))], root=9, shake=3),
            frame(60, 'LAND', (16, 30, -40), root=10)]
    # 2타 올려베기
    seq += [frame(120, 'CROUCH', (8, 26, -55), root=10, spread=0.5)]
    seq += [frame(30, 'STEP', (22, 44, 62), [('arc', (12, 32, 60, -55, 62, 22))], root=18, ghosts=[(26, 32, 0, V1)]),
            frame(130, 'LAND', (14, 52, 100), [('arc', (12, 32, 60, 30, 100, 9)), ('burst', (46, 66, 14))], root=19, shake=2)]
    # 3타 한 바퀴 → 내려찍기
    seq += [frame(150, 'DEEP', (-10, 34, 185), root=19, spread=1.0)]
    seq += [frame(40, 'LEAP', (19, 24, 260), [('arc', (19, 32, 54, 180, 300, 20, 0.45))], root=19, hop=4, spread=1.0),
            frame(40, 'LEAP', (44, 34, 0), [('arc', (19, 32, 54, 250, 385, 22, 0.45))], root=20, hop=6, spread=1.0),
            frame(40, 'LEAP', (22, 46, 100), [('arc', (19, 34, 54, 350, 470, 22, 0.45))], root=22, hop=9, spread=1.0),
            frame(110, 'LEAP', (16, 62, 105), root=24, hop=12, spread=1.4, back=[('sun', (10, 108, 8))])]
    seq += [frame(30, 'LAND', (44, 30, -48), [('arc', (26, 34, 64, 105, -48, 28))], root=32, ghosts=[(34, 58, 30, V1), (26, 66, 72, G1)]),
            frame(180, 'LAND', (45, 28, -55), [('ring', (78, 22)), ('cracks', (76, 46)), ('burst', (76, 8, 24))], root=33, shake=5),
            frame(80, 'LAND', (45, 28, -55), [('ring', (78, 36)), ('cracks', (76, 40))], root=33, shake=2),
            frame(90, 'LAND', (44, 30, -55), [('cracks', (76, 34))], root=33)]
    return seq + settle(33) + idle(300, 33)


def combo_b():
    """B 낙일: 곧게 뻗고 곧게 떨어진다. 찌르기 → 솟구쳐 베기 → 검을 하늘로 올려 떨어뜨리고 빛기둥."""
    seq = idle()
    # 1타 찌르기
    seq += [frame(90, 'CROUCH', (-30, 30, 0)), frame(160, 'DEEP', (-38, 30, 0), spread=0.6)]
    seq += [frame(30, 'STEP', (30, 30, 0), [('lines', (-40, 30, 78, 30))], root=18, ghosts=[(2, 30, 0, V1), (-18, 30, 0, V0)]),
            frame(130, 'STEP', (38, 30, 0), [('burst', (100, 30, 18)), ('lines', (20, 30, 90, 30))], root=20, shake=3),
            frame(70, 'LAND', (30, 30, -6), root=22)]
    # 2타 솟구쳐 베기
    seq += [frame(120, 'DEEP', (26, 22, -52), root=22, spread=0.6)]
    seq += [frame(30, 'LEAP', (36, 52, 70), [('arc', (26, 30, 58, -52, 72, 20))], root=28, hop=10, ghosts=[(40, 34, 5, V1)]),
            frame(120, 'LEAP', (30, 66, 96), [('arc', (26, 30, 58, 30, 96, 8)), ('burst', (50, 84, 13))], root=30, hop=14, shake=2),
            frame(70, 'LAND', (20, 60, 110), root=30)]
    # 3타 낙일
    for ms, height, spread, size in ((90, 74, 1.0, 5), (90, 92, 1.6, 7), (170, 96, 2.0, 9)):
        seq.append(frame(ms, 'CROUCH', (76, height, -90), root=30, spread=spread,
                         back=[('sun', (76, min(height + 28, 126), size)), ('ring', (86, 16))]))
    seq += [frame(30, 'DEEP', (86, 48, -90), [('lines', (86, 124, 86, 6))], root=30, ghosts=[(82, 74, -90, V1), (79, 96, -90, V0)]),
            frame(60, 'DEEP', (86, 44, -90), [('burst', (86, 6, 30)), ('ring', (86, 26))], root=30, shake=6, spread=2.2),
            frame(90, 'DEEP', (86, 44, -90), [('ring', (86, 44)), ('cracks', (86, 52))], root=30, shake=4, spread=2.2,
                  back=[('pillar', (86, 22, 140))]),
            frame(130, 'LAND', (86, 44, -90), [('ring', (86, 58)), ('cracks', (86, 52))], root=30, shake=2, spread=1.8,
                  back=[('pillar', (86, 16, 140))]),
            frame(90, 'LAND', (86, 44, -90), [('cracks', (86, 44))], root=30, spread=1.2, back=[('pillar', (86, 6, 140))]),
            frame(100, 'RISE', (60, 52, -90), root=30, spread=0.6)]
    return seq + settle(30) + idle(300, 30)


def combo_c():
    """C 해바퀴: 검이 바퀴처럼 돌며 날아간다. 던져 베고 돌아오기 → 넓게 휩쓸기 → 조각이 해 고리를 이루고 대회전."""
    seq = idle()
    # 1타 회전 투척
    seq += [frame(80, 'CROUCH', (-24, 34, -150)), frame(140, 'CROUCH', (-28, 34, -190), spread=0.6)]
    for ms, x, angle, root in ((35, 8, -30, 6), (35, 46, -150, 8), (35, 74, -270, 8), (110, 80, -390, 8), (40, 50, -510, 8), (40, 8, -630, 8)):
        fx = [('arc', (x, 32, 46, angle + 190, angle, 17))]
        if ms == 110:
            fx.append(('burst', (108, 32, 18)))
        seq.append(frame(ms, 'STEP', (x, 32, angle), fx, root=root, shake=3 if ms == 110 else 0, spread=0.8))
    # 2타 휩쓸기
    seq += [frame(130, 'DEEP', (-32, 30, 180), root=8, spread=0.6)]
    seq += [frame(30, 'STEP', (26, 16, -70), [('arc', (10, 28, 68, 180, 300, 22, 0.42))], root=16, ghosts=[(-14, 22, 225, V1)]),
            frame(40, 'STEP', (60, 30, 5), [('arc', (10, 28, 68, 230, 365, 26, 0.42))], root=18, ghosts=[(34, 16, -60, V1)]),
            frame(140, 'LAND', (42, 44, 40), [('arc', (10, 28, 68, 300, 395, 11, 0.42)), ('burst', (78, 30, 16))], root=19, shake=3)]
    # 3타 해 고리 → 대회전
    for ms, spin, y in ((90, 0, 56), (90, 70, 64), (90, 150, 68), (110, 240, 70)):
        seq.append(frame(ms, 'CROUCH', (4, y, 90), root=19, orbit=spin, back=[('sun', (4, y + 4, 10 + spin / 40))]))
    seq += [frame(30, 'LEAP', (50, 58, 10), [('arc', (20, 36, 68, 100, 8, 30))], root=28, hop=8, orbit=330, ghosts=[(34, 72, 55, V1)]),
            frame(30, 'LAND', (44, 26, -60), [('arc', (20, 36, 68, 100, -62, 34))], root=30, orbit=40, ghosts=[(52, 52, -5, V1), (38, 72, 48, G1)]),
            frame(190, 'LAND', (44, 25, -66), [('sun', (76, 14, 20)), ('ring', (76, 30)), ('burst', (76, 14, 34))], root=30, shake=5, orbit=80),
            frame(90, 'LAND', (44, 25, -66), [('sun', (76, 14, 12)), ('ring', (76, 50)), ('cracks', (72, 46))], root=30, shake=2, orbit=150),
            frame(100, 'RISE', (40, 34, -70), [('cracks', (72, 38))], root=30, orbit=220)]
    return seq + settle(30) + idle(300, 30)


def expand(seq, step=10):
    """20ms 보다 잘게 비교할 수 있도록 step 간격 목록으로 편다."""
    images = []
    for f in seq:
        image = render(f)
        images += [image] * max(1, round(f['ms'] / step))
    return images


def save_gif(path, images, step=10, scale=3):
    frames, durations, last = [], [], None
    for image in images:
        key = image.tobytes()
        if key == last:
            durations[-1] += step
            continue
        last = key
        frames.append(image.resize((image.width * scale, image.height * scale), Image.NEAREST).convert('RGB'))
        durations.append(step)
    frames[0].save(path, save_all=True, append_images=frames[1:], duration=durations, loop=0, disposal=1)


def label(image, text):
    out = image.copy()
    d = ImageDraw.Draw(out)
    d.rectangle([2, 2, 16, 16], fill=INK)
    d.text((7, 4), text, fill=WHITE)
    return out


tracks = []
for name, build in (('A', combo_a), ('B', combo_b), ('C', combo_c)):
    images = [label(i, name) for i in expand(build())]
    tracks.append(images)
    save_gif(os.path.join(HERE, f'attack_{name}.gif'), images, scale=4)
    print(name, len(images) * 10, 'ms')
longest = max(len(t) for t in tracks)
together = []
for n in range(longest):
    sheet = Image.new('RGBA', (W * 3 + 8, H), INK)
    for i, track in enumerate(tracks):
        sheet.paste(track[min(n, len(track) - 1)], (i * (W + 4), 0))
    together.append(sheet)
save_gif(os.path.join(HERE, 'compare.gif'), together, scale=2)
# 눈으로 확인할 대표 장면 모음(정지 이미지).
rows = []
for name, build in (('A', combo_a), ('B', combo_b), ('C', combo_c)):
    seq = build()
    keys = [f for f in seq if f['fx'] or f['back']]
    pick = [keys[round(i * (len(keys) - 1) / 6)] for i in range(7)]
    row = Image.new('RGBA', (W * 7, H), INK)
    for i, f in enumerate(pick):
        row.paste(label(render(f), name), (i * W, 0))
    rows.append(row)
sheet = Image.new('RGBA', (W * 7, H * 3 + 8), INK)
for i, row in enumerate(rows):
    sheet.paste(row, (0, i * (H + 4)))
sheet.save(os.path.join(HERE, 'keyframes.png'))
