# 태양의 대검 3타 모션 후보 v2 의 미리보기 GIF. 실행: python gen.py  (동쪽을 보는 모습만)
# 디렉터: "파편은 VFX 라 검에 붙어 있으면 안 된다", "직검과 큰 차이가 없다, 대검의 묵직함". PROVISIONAL(확정 아님) 후보.
# 무게 = 끝을 땅에 끌기, 긴 버팀(떨림), 떨어지듯 빨라지는 베기, 긴 멈춤, 박힌 검을 힘겹게 뽑기, 흙·돌·균열, 몸이 끌려감.
# 좌표: 발밑 원점, x = 앞, y = 위. 검 각도 = 칼끝 방향(0 = 앞, 90 = 위). 검 자리 = 가드의 보석.
import importlib.util
import math
import os
import random

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.dirname(HERE)
spec = importlib.util.spec_from_file_location('rig', os.path.join(ART, 'traveler-sword-v10', 'rig.py'))
rig = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rig)

V7 = os.path.join(ART, 'sun-greatsword-v7', 'gen.py')
with open(V7, encoding='utf-8') as handle:
    source = handle.read()
sword_ns = {'__file__': V7}
exec(source[:source.index('images = []\nfor name, shape, embers')], sword_ns)
g = sword_ns['g']
g['shard'] = lambda *args: None                 # 날 옆에 떠 있던 조각은 검에서 뺀다.


def sword_shape(x, y):
    return sword_ns['level1'](x, y) or sword_ns['rays'](x, y)


def rgb(h):
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


INK, WHITE = rgb('1a1426'), rgb('f4f1e4')
G0, G1, G2 = rgb('a8621f'), rgb('e0a83a'), rgb('ffe27a')
V0, V1, V2 = rgb('8c1c24'), rgb('f0502a'), rgb('ffc845')
DIRT0, DIRT1, DIRT2 = rgb('4a2c2a'), rgb('7a4a33'), rgb('b57a4a')
GRASS, GRASS_DARK = (95, 150, 80, 255), (74, 126, 66, 255)

TIP = 55.0                                      # 보석에서 칼끝까지.
SIZE = 140
_cache = {}


def sword_image(angle):
    """각도마다 모양 함수로 새로 찍는다. 그림 가운데 = 보석."""
    key = round(angle / 3) * 3 % 360
    if key not in _cache:
        turn = math.radians(key + 90)
        g['W'] = g['H'] = SIZE
        g['TILT'] = turn
        g['OX'], g['OY'] = SIZE / 2 - 21 * math.sin(turn), SIZE / 2 - 21 * math.cos(turn)
        # v4 의 render 는 마지막에 잘라내므로, 자른 위치를 알기 위해 귀퉁이에 표시를 두었다가 지운다.
        corners = ((0, 0), (SIZE - 1, SIZE - 1))

        def marked(x, y, turn=turn):
            px = g['OX'] + x * math.cos(turn) + y * math.sin(turn)
            py = g['OY'] - x * math.sin(turn) + y * math.cos(turn)
            if any(abs(px - cx - 0.5) < 0.4 and abs(py - cy - 0.5) < 0.4 for cx, cy in corners):
                return G0
            return sword_shape(x, y)
        image = g['render'](marked)
        full = Image.new('RGBA', (SIZE, SIZE))
        full.paste(image, ((SIZE - image.width) // 2, (SIZE - image.height) // 2))
        pixels = full.load()
        for cx, cy in ((0, 0), (SIZE - 1, SIZE - 1)):
            for i in range(-3, 4):
                for j in range(-3, 4):
                    if 0 <= cx + i < SIZE and 0 <= cy + j < SIZE:
                        pixels[cx + i, cy + j] = (0, 0, 0, 0)
        _cache[key] = full
    return _cache[key]


W, H, OX, GROUND = 300, 180, 104, 148
STEP = 20


def at(x, y):
    return OX + x, GROUND - y


def tip_of(sword):
    x, y, angle = sword
    return x + math.cos(math.radians(angle)) * TIP, y + math.sin(math.radians(angle)) * TIP


EASE = {
    'in': lambda u: u * u * u,                  # 무게가 실려 점점 빨라진다.
    'out': lambda u: 1 - (1 - u) ** 3,          # 힘겹게 들어 올리다 느려진다.
    'io': lambda u: u * u * (3 - 2 * u),
    'lin': lambda u: u,
}


class Track:
    def __init__(self):
        self.states, self.events = [], []
        self.sword, self.root, self.hop = (-30, 44, -84), 0.0, 0.0

    @property
    def now(self):
        return len(self.states) * STEP

    def move(self, ms, pose, sword=None, root=None, hop=None, ease='io', strike=False, tremble=0.0):
        start, root0, hop0 = self.sword, self.root, self.hop
        sword = start if sword is None else sword
        root = root0 if root is None else root
        hop = hop0 if hop is None else hop
        steps = max(1, round(ms / STEP))
        for i in range(1, steps + 1):
            u = EASE[ease](i / steps)
            here = tuple(a + (b - a) * u for a, b in zip(start, sword))
            jitter = tremble * (1 if i % 2 else -1) * min(1.0, i / steps * 1.6)
            self.states.append(dict(sword=(here[0] + jitter, here[1], here[2]), root=root0 + (root - root0) * u,
                                    hop=hop0 + (hop - hop0) * u, pose=pose, strike=strike))
        self.sword, self.root, self.hop = sword, root, hop

    def add(self, kind, x, **extra):
        self.events.append(dict(kind=kind, x=x, t=self.now, **extra))

    def impact(self, x, power):
        """땅을 치는 순간: 섬광·충격파·흙먼지·돌·균열·파편·화면 흔들림."""
        for kind in ('flash', 'ring', 'dust', 'rocks', 'cracks', 'shards', 'shake'):
            self.add(kind, x, power=power)


def puff(d, x, y, r, colour):
    sx, sy = at(x, y)
    d.ellipse([sx - r, sy - r * 0.8, sx + r, sy + r * 0.8], fill=colour)


def diamond(d, x, y, angle, length, width, colour):
    a = math.radians(angle)
    ux, uy = math.cos(a), math.sin(a)
    d.polygon([at(x + ux * length, y + uy * length), at(x - uy * width, y + ux * width),
               at(x - ux * length, y - uy * length), at(x + uy * width, y - ux * width)], fill=colour, outline=INK)


def draw_event(d, e, t, back):
    age = (t - e['t']) / 1000.0
    if age < 0:
        return
    x, p, kind = e['x'], e.get('power', 1.0), e['kind']
    rng = random.Random(e['t'] * 31 + len(kind))
    if back:
        if kind == 'cracks' and age < 1.4:
            reach = min(1.0, age / 0.08) * 46 * p
            for slope, length in ((0.34, 1.0), (-0.3, 0.9), (0.06, 1.25), (-0.08, -0.55), (0.3, -0.4)):
                points = [at(x, 0)]
                for i in range(1, 6):
                    step = reach * length * i / 5
                    points.append(at(x + step, slope * abs(step) * 0.45 + (2 if i % 2 else -2)))
                d.line(points, fill=DIRT0, width=3)
                if age < 0.6:
                    d.line(points[:4], fill=V1 if age > 0.2 else V2, width=1)
        elif kind == 'pillar' and age < 0.55:
            half = 24 * p * (1 if age < 0.2 else max(0.0, 1 - (age - 0.2) / 0.35))
            for colour, k in ((V1, 1.0), (V2, 0.72), (G2, 0.46), (WHITE, 0.22)):
                x0, y1 = at(x - half * k, 0)
                x1, _ = at(x + half * k, 0)
                if x1 - x0 >= 1:
                    d.rectangle([x0, 0, x1, y1], fill=colour)
        return
    if kind == 'flash' and age < 0.09:
        for i in range(10):
            a = math.pi * i / 5 + 0.2
            long = (34 if i % 2 == 0 else 18) * p
            d.polygon([at(x + math.cos(a) * long, 6 + math.sin(a) * long), at(x + math.cos(a + 0.6) * 6, 6 + math.sin(a + 0.6) * 6),
                       at(x + math.cos(a - 0.6) * 6, 6 + math.sin(a - 0.6) * 6)], fill=G2)
        puff(d, x, 6, 12 * p, WHITE)
    elif kind == 'ring' and age < 0.3:
        r = (16 + 190 * age) * p
        sx, sy = at(x, 0)
        for colour, grow, width in ((V1, 4, 3), (G2, 0, 2), (WHITE, -3, 1)):
            d.ellipse([sx - r - grow, sy - (r + grow) * 0.26, sx + r + grow, sy + (r + grow) * 0.26], outline=colour, width=width)
    elif kind == 'dust' and age < 0.6:
        for i in range(int(14 * p)):
            side = 1 if i % 2 else -1
            spread = rng.uniform(8, 44) * p
            px = x + side * spread * (1 - math.exp(-age * 9))
            py = rng.uniform(1, 9) + age * rng.uniform(6, 26)
            r = rng.uniform(3, 8) * p * max(0.0, 1 - age / 0.6)
            if r > 0.8:
                puff(d, px, py, r, DIRT2 if i % 3 else DIRT1)
    elif kind == 'rocks' and age < 0.7:
        for _ in range(int(11 * p)):
            vx, vy, size = rng.uniform(-95, 130), rng.uniform(70, 230) * p, rng.choice((2, 3, 4))
            px, py = x + vx * age, vy * age - 420 * age * age
            if py > -1:
                sx, sy = at(px, py)
                d.rectangle([sx - size / 2, sy - size / 2, sx + size / 2, sy + size / 2], fill=DIRT1, outline=INK)
    elif kind == 'shards' and age < 0.5:
        for i in range(int(9 * p)):
            a = math.radians(rng.uniform(15, 165))
            speed = rng.uniform(110, 240)
            fly = speed * (1 - math.exp(-age * 6)) / 6 * 1.9
            px, py = x + math.cos(a) * fly, 8 + math.sin(a) * fly - 90 * age * age
            size = max(0.0, 1 - age / 0.5)
            diamond(d, px, py, math.degrees(a), 8 * size + 1, 2.6 * size + 0.5, G2 if i % 2 else V2)
    elif kind == 'gather' and age < e['length']:
        cx, cy = x, e['y']
        for i in range(7):
            u = (age / e['length'] * 1.6 + i / 7) % 1
            a = math.radians(i * 360 / 7 + age * 90)
            far = 52 * (1 - u) + 8
            diamond(d, cx + math.cos(a) * far, cy + math.sin(a) * far, math.degrees(a), 3 + 4 * u, 1 + u, G2 if i % 2 else V2)
    elif kind == 'spark' and age < 0.16:
        for _ in range(5):
            a = math.radians(rng.uniform(20, 160))
            far = rng.uniform(5, 16) * (0.4 + age * 8)
            d.line([at(x + math.cos(a) * far * 0.5, math.sin(a) * far * 0.5), at(x + math.cos(a) * far, math.sin(a) * far)],
                   fill=G2 if age < 0.08 else V1, width=1)
    elif kind == 'skid' and age < 0.35:
        for i in range(5):
            r = rng.uniform(2, 5) * (1 - age / 0.35)
            if r > 0.8:
                puff(d, x - 6 - i * 4 - age * 40, rng.uniform(1, 6) + age * 14, r, DIRT2)


def draw_trail(d, history, t):
    """최근 휘두른 자리를 이어 칼날이 쓸고 간 면을 칠한다. 두꺼울수록 무겁게 보인다."""
    for limit, inner, colour in ((150, 26, V0), (110, 16, V1), (70, 12, V2), (40, 9, G2)):
        for (t0, a), (t1, b) in zip(history, history[1:]):
            if t - t1 > limit or t1 - t0 > STEP:
                continue
            quad = []
            for sword, radius in ((a, inner), (a, TIP + 6), (b, TIP + 6), (b, inner)):
                x, y, angle = sword
                quad.append(at(x + math.cos(math.radians(angle)) * radius, y + math.sin(math.radians(angle)) * radius))
            d.polygon(quad, fill=colour)
    for (t0, a), (t1, b) in zip(history, history[1:]):
        if t - t1 <= 60 and t1 - t0 <= STEP:
            d.line([at(*tip_of(a)), at(*tip_of(b))], fill=WHITE, width=3)


def spaced(track):
    """가드가 커서 몸을 가리지 않게, 검은 몸에서 더 떼고 앞의 효과도 같이 민다."""
    for s in track.states:
        x, y, angle = s['sword']
        s['sword'] = (x + (13 if x - s['root'] > -8 else -9), y, angle)
    for e in track.events:
        if e['kind'] not in ('skid', 'spark'):
            e['x'] += 13
    return track


def render_track(track):
    spaced(track)
    images, history = [], []
    previous = None
    for index, s in enumerate(track.states):
        t = index * STEP
        if s['strike'] and previous:
            for k in range(1, 9):               # 빠른 베기는 프레임 사이를 잘게 채운다.
                u = k / 8
                history.append((t - STEP + STEP * u, tuple(a + (b - a) * u for a, b in zip(previous, s['sword']))))
        previous = s['sword']
        history = [h for h in history if t - h[0] <= 160]

        canvas = Image.new('RGBA', (W, H), GRASS)
        d = ImageDraw.Draw(canvas)
        for x in range(0, W, 23):
            d.line([(x, GROUND + 9 + x % 7), (x + 3, GROUND + 9 + x % 7)], fill=GRASS_DARK, width=2)
        for e in track.events:
            draw_event(d, e, t, back=True)
        rx, ry = at(s['root'], 0)
        d.ellipse([rx - 13, ry - 4, rx + 13, ry + 4], fill=GRASS_DARK)
        sx, _ = at(s['sword'][0], 0)
        d.ellipse([sx - 16, ry - 4, sx + 16, ry + 4], fill=GRASS_DARK)

        layer = Image.new('RGBA', (W, H))
        sword = sword_image(s['sword'][2])
        px, py = at(s['sword'][0], s['sword'][1])
        layer.alpha_composite(sword, (round(px) - SIZE // 2, round(py) - SIZE // 2))
        layer.paste((0, 0, 0, 0), (0, GROUND + 3, W, H))  # 땅에 박힌 부분은 가린다.

        cell, _ = rig.draw('E', getattr(rig, s['pose']))
        behind = s['sword'][0] < s['root'] - 8
        if behind:
            canvas.alpha_composite(layer)
        canvas.alpha_composite(cell, (round(rx) - 33, round(ry) - 59 - round(s['hop'])))
        d = ImageDraw.Draw(canvas)
        draw_trail(d, history, t)
        if not behind:
            canvas.alpha_composite(layer)
        d = ImageDraw.Draw(canvas)
        for e in track.events:
            draw_event(d, e, t, back=False)
        for e in track.events:
            age = t - e['t']
            if e['kind'] == 'shake' and 0 <= age < 240:
                amount = round(8 * e['power'] * (1 - age / 240)) * (1 if (age // STEP) % 2 else -1)
                shaken = Image.new('RGBA', (W, H), GRASS)
                shaken.paste(canvas, (amount // 2, amount))
                canvas = shaken
        images.append(canvas)
    return images


def opening():
    k = Track()
    # 평소에도 무겁게 낮게 떠서 천천히 가라앉았다 오른다.
    k.move(260, 'STAND', (-30, 41, -84))
    k.move(260, 'STAND', (-30, 45, -84))
    return k


def closing(k, root):
    k.move(200, 'RISE', (root - 6, 40, -115), ease='io')
    k.move(280, 'STAND', (root - 30, 44, -84), ease='out')
    k.move(420, 'STAND', (root - 30, 41, -84))


def drag(k, x0, x1, ms):
    """끝을 땅에 끌 때 불꽃."""
    for i in range(int(ms // 60)):
        k.events.append(dict(kind='spark', x=x0 + (x1 - x0) * i / max(1, ms // 60), t=k.now - ms + i * 60))


def combo_a():
    """A 대지 가르기: 끝을 끌다가 퍼 올리고 → 제 무게로 내려꽂히고 → 한참 버텨 대지를 가른다."""
    k = opening()
    # 1타: 칼끝을 뒤로 끌며 당겼다가 앞으로 퍼 올린다.
    k.move(260, 'CROUCH', (-6, 26, -153), ease='out')
    k.move(240, 'DEEP', (-16, 24, -156), root=-6, ease='io')
    drag(k, -52, -64, 240)
    k.move(100, 'STEP', (20, 30, -95), root=6, ease='in', strike=True)
    drag(k, -50, 20, 100)
    k.add('impact_dust', 20)
    k.add('dust', 26, power=0.7)
    k.add('rocks', 26, power=0.6)
    k.move(100, 'STEP', (38, 58, 42), root=12, ease='out', strike=True)
    k.move(200, 'LAND', (30, 68, 82), root=14, ease='out')
    # 2타: 머리 위에서 멈칫했다가 제 무게로 떨어진다. 몸이 끌려 나간다.
    k.move(180, 'CROUCH', (20, 72, 100), ease='io', tremble=1)
    k.move(120, 'STEP', (52, 46, -52), root=34, ease='in', strike=True)
    k.impact(84, 0.8)
    k.add('skid', 34)
    k.move(340, 'LAND', (52, 46, -52))
    # 3타: 뽑아서 뒤로 넘겨 버틴 뒤 대지를 가른다.
    k.move(260, 'DEEP', (44, 58, -58), root=30, ease='io', tremble=1)
    k.move(300, 'CROUCH', (18, 70, 105), root=26, ease='out')
    k.add('gather', 12, y=104, length=0.46)
    k.move(460, 'DEEP', (8, 68, 138), root=22, ease='out', tremble=1.6)
    k.move(140, 'LAND', (58, 42, -48), root=44, ease='in', strike=True)
    k.impact(95, 1.5)
    for i, reach in enumerate((118, 146, 174)):
        k.events.append(dict(kind='pillar', x=reach, t=k.now + 70 * i, power=0.45 + 0.2 * i))
        for kind in ('dust', 'rocks', 'cracks'):
            k.events.append(dict(kind=kind, x=reach, t=k.now + 70 * i, power=0.6))
    k.add('skid', 44)
    k.move(520, 'LAND', (58, 42, -48))
    k.move(260, 'DEEP', (54, 46, -52), tremble=1)
    k.move(120, 'RISE', (46, 58, -70), root=40, ease='in')
    closing(k, 40)
    return k


def combo_b():
    """B 관성: 크게 휘두르면 검이 멈추지 않고 몸을 끌고 간다. 땅을 긁어 겨우 세우고 그 힘으로 되받아 친다."""
    k = opening()
    # 1타: 뒤에서부터 크게 돌려 앞 땅을 긁으며 멈춘다.
    k.move(320, 'DEEP', (-22, 50, 168), root=-6, ease='out', tremble=0.6)
    k.move(160, 'STEP', (40, 44, -25), root=16, ease='in', strike=True)
    k.add('flash', 90, power=0.6)
    k.add('shake', 90, power=0.6)
    k.move(100, 'LAND', (46, 30, -52), root=28, ease='out', strike=True)
    k.add('dust', 80, power=0.8)
    k.add('rocks', 80, power=0.7)
    k.add('cracks', 74, power=0.7)
    k.add('skid', 28)
    drag(k, 66, 90, 100)
    k.move(260, 'LAND', (50, 30, -46), root=34, ease='out')
    drag(k, 82, 98, 220)
    # 2타: 박힌 검을 되끌어 올려 친다.
    k.move(240, 'DEEP', (36, 30, -40), root=30, ease='io', tremble=1)
    k.move(160, 'STEP', (44, 66, 100), root=38, ease='in', strike=True)
    k.add('dust', 66, power=0.9)
    k.add('rocks', 66, power=1.0)
    k.add('shake', 66, power=0.6)
    k.move(220, 'RISE', (22, 62, 150), root=30, ease='out')
    # 3타: 그 관성으로 몸 둘레를 한 바퀴 돌아 내려친다.
    k.add('gather', 18, y=86, length=0.3)
    k.move(300, 'DEEP', (-16, 50, 190), root=26, ease='io', tremble=1.4)
    k.move(160, 'CROUCH', (12, 34, 300), root=32, ease='in', strike=True)
    k.move(140, 'LEAP', (50, 56, 440), root=42, hop=10, strike=True)
    k.move(80, 'LEAP', (40, 68, 470), root=44, hop=14, ease='out', strike=True)
    k.move(120, 'LEAP', (44, 70, 462), ease='io', tremble=1)
    k.move(100, 'LAND', (64, 40, 310), root=54, hop=0, ease='in', strike=True)
    k.impact(98, 1.6)
    k.add('pillar', 98, power=0.9)
    k.add('skid', 54)
    k.sword = (64, 40, -50)
    k.move(560, 'LAND', (64, 40, -50))
    k.move(280, 'DEEP', (58, 46, -56), tremble=1)
    k.move(120, 'RISE', (50, 58, -72), root=48, ease='in')
    closing(k, 48)
    return k


def combo_c():
    """C 낙하 철퇴: 세 번 모두 위에서 떨어진다. 어깨에 지고 → 뽑아 던지듯 올려 → 하늘에서 수직으로 떨어뜨린다."""
    k = opening()
    # 1타: 어깨 너머로 짊어졌다가 비스듬히 찍는다.
    k.move(280, 'CROUCH', (-4, 58, 148), ease='out')
    k.move(160, 'DEEP', (-8, 54, 155), root=-4, ease='io', tremble=1)
    k.move(120, 'STEP', (44, 44, -45), root=18, ease='in', strike=True)
    k.impact(82, 0.75)
    k.move(320, 'LAND', (44, 44, -45))
    # 2타: 흙을 퍼 올리며 검을 띄운다.
    k.move(200, 'DEEP', (40, 40, -52), ease='io', tremble=1.4)
    k.move(120, 'LEAP', (52, 76, 70), root=26, hop=8, ease='in', strike=True)
    k.add('dust', 76, power=1.0)
    k.add('rocks', 76, power=1.2)
    k.add('shake', 76, power=0.7)
    k.move(160, 'RISE', (62, 96, 40), root=26, hop=0, ease='out', strike=True)
    # 3타: 천천히 하늘로 올라가 멎었다가 수직 낙하.
    k.move(300, 'CROUCH', (78, 108, -90), ease='io')
    k.add('gather', 78, y=108, length=0.5)
    k.move(480, 'DEEP', (80, 116, -90), ease='out', tremble=1.8)
    k.move(100, 'DEEP', (82, 46, -90), root=20, ease='in', strike=True)
    k.impact(82, 1.8)
    k.add('pillar', 82, power=1.0)
    k.add('skid', 20)
    k.move(600, 'LAND', (82, 46, -90), root=14, ease='out')
    k.move(300, 'DEEP', (82, 52, -90), tremble=1.2)
    k.move(140, 'RISE', (70, 70, -95), root=16, ease='in')
    closing(k, 16)
    return k


def save_gif(path, images, scale):
    frames, durations, last = [], [], None
    for image in images:
        key = image.tobytes()
        if key == last:
            durations[-1] += STEP
            continue
        last = key
        frames.append(image.resize((image.width * scale, image.height * scale), Image.NEAREST).convert('RGB'))
        durations.append(STEP)
    frames[0].save(path, save_all=True, append_images=frames[1:], duration=durations, loop=0, disposal=1)


def label(image, text):
    out = image.copy()
    d = ImageDraw.Draw(out)
    d.rectangle([2, 2, 16, 16], fill=INK)
    d.text((7, 4), text, fill=WHITE)
    return out


# 검만 따로 저장해 파편이 없는지 확인한다.
g_idle = sword_image(-84)
g_idle.crop(g_idle.getbbox()).save(os.path.join(HERE, 'WPN_SunGreatsword_Idle.png'))
tracks, rows = [], []
for name, build in (('A', combo_a), ('B', combo_b), ('C', combo_c)):
    images = [label(i, name) for i in render_track(build())]
    tracks.append(images)
    save_gif(os.path.join(HERE, f'attack_{name}.gif'), images, 3)
    print(name, len(images) * STEP, 'ms')
    row = Image.new('RGBA', (W * 6, H), INK)
    for i, u in enumerate((0.0, 0.2, 0.36, 0.52, 0.67, 0.74)):
        row.paste(images[int(u * (len(images) - 1))], (i * W, 0))
    rows.append(row)
together = []
for n in range(max(len(t) for t in tracks)):
    sheet = Image.new('RGBA', (W, H * 3 + 8), INK)
    for i, track in enumerate(tracks):
        sheet.paste(track[min(n, len(track) - 1)], (0, i * (H + 4)))
    together.append(sheet)
save_gif(os.path.join(HERE, 'compare.gif'), together, 2)
keys = Image.new('RGBA', (W * 6, H * 3 + 8), INK)
for i, row in enumerate(rows):
    keys.paste(row, (0, i * (H + 4)))
keys.save(os.path.join(HERE, 'keyframes.png'))
