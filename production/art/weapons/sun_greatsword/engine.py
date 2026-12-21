# 태양의 대검 게임 그림의 몸·검·효과 코드. export_game.py 가 exec 로 불러 쓴다.
# 2026-12-21 후보 sun-greatsword-motion-v2~v5 의 이어 실행하던 조각을 한 파일로 펼쳤다. 이제 여기가 원본이다.
# 태양의 대검 3타 v5: v4(가로 2타 + 도약 막타)에 무게감과 스타일을 더한다. 실행: python gen.py
# 디렉터: "괜찮다, 좀 더 무게감과 스타일리시함". 연출은 모두 게임에서 만들 수 있는 것만 쓴다(멈춤·흔들림·줌·암전·외곽 발광). PROVISIONAL(확정 아님).
import math
import os
import random

from PIL import Image, ImageChops, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
# 태양의 대검 3타: 1타 가로 베기 → 2타 회전 가로 베기 → 3타 도약 내려찍기. 실행: python gen.py  (동쪽을 보고 시작)
# 디렉터: "스타일리시하지 않다. 옆으로 휘두르고 막타만 위에서 내려라". PROVISIONAL(확정 아님).
# 가로 베기는 발밑 원점의 땅 평면에서 방위각 phi 로 돈다(0 = 앞, 90 = 화면 안쪽, 270 = 화면 앞쪽). 화면에서는 세로를 눌러 보인다.
import math
import os

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
# 태양의 대검 3타: 디렉터가 고른 A(대지 가르기)를 다듬는다. 실행: python gen.py  (동쪽만)
# "좋은데 퀄리티가 낮고 부자연스럽다, 마지막 차징은 약간 점프". 몸 자세를 프레임마다 잇고, 검은 중심을 두고 원호로 돈다. PROVISIONAL(확정 아님).
# 좌표: 발밑 원점, x = 앞, y = 위. 검 각도 = 칼끝 방향(0 = 앞, 90 = 위). 키의 검 자리는 (몸 기준) 가드 보석.
import os

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))

# ===== 모션 v2 에서 옮긴 부분 =====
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
ART = os.path.normpath(os.path.join(HERE, '..', '..', 'candidates'))
spec = importlib.util.spec_from_file_location('rig', os.path.join(HERE, '..', 'common', 'rig.py'))
rig = importlib.util.module_from_spec(spec)
spec.loader.exec_module(rig)

V7 = os.path.join(HERE, 'art', 'blade.py')
with open(V7, encoding='utf-8') as handle:
    source = handle.read()
sword_ns = {'__file__': V7}
exec(source, sword_ns)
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


EASE = {
    'in': lambda u: u * u * u,                  # 무게가 실려 점점 빨라진다.
    'out': lambda u: 1 - (1 - u) ** 3,          # 힘겹게 들어 올리다 느려진다.
    'io': lambda u: u * u * (3 - 2 * u),
    'lin': lambda u: u,
}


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


# ===== 모션 v3 에서 옮긴 부분 =====
H, GROUND = 224, 190                           # 도약 정점의 칼끝까지 담는다.

ARM = 18.0                                     # 검이 도는 원의 반지름(중심 → 보석).


# 몸 자세: (기울기, 웅크림, 망토, 앞발 x, 앞발 y, 뒷발 x, 뒷발 y, 끄덕임)
IDLE = (0, 0, 0, 3, 0, -2, 0, 0)
BREATH = (0, 1, -1, 3, 0, -2, 0, 0)
LOAD = (-7, 4, -6, 6, 0, -7, 0, 1)             # 1타: 뒤로 실으며 앉는다
HEAVE = (8, 2, 10, 10, 0, -7, 0, 0)            # 퍼 올리며 앞발을 딛는다
RISE_UP = (-3, 0, 4, 9, 0, -6, 0, -1)
POISE = (-10, 1, -6, 7, 0, -6, 0, -1)          # 2타: 머리 위에서 버팀
SLAM = (19, 6, 18, 12, 0, -10, 0, 2)
STUCK = (13, 5, 4, 11, 0, -9, 0, 1)
TUG = (-6, 4, -4, 10, 0, -9, 0, 0)             # 박힌 검을 뽑는다
COIL = (-9, 8, -9, 8, 0, -8, 0, 2)             # 3타: 도약 전 깊게
TAKEOFF = (4, 0, 14, 6, 4, -6, 2, 0)
APEX = (-8, 0, 10, 6, 7, -4, 6, -1)            # 공중에서 다리를 접고 뒤로 젖힌다
DIVE = (16, 1, -12, 8, 3, -7, 6, 1)
CRASH = (22, 9, 26, 13, 0, -11, 0, 3)
SETTLE = (14, 7, 6, 12, 0, -10, 0, 2)


# ===== 모션 v4 에서 옮긴 부분 =====
H, GROUND, W, OX = 224, 184, 320, 130
TRAIL_MS = 150

SQUASH = 0.42                                   # 땅 평면의 원이 화면에서 눌리는 비율.
ORBIT, WAIST = 33.0, 30.0                       # 가로 베기 때 보석이 도는 반지름과 높이.
DIRECTIONS = ('E', 'NE', 'N', 'NW', 'W', 'SW', 'S', 'SE')
_short = {}


def short_image(angle, k):
    """칼 길이 방향만 k 배로 눌러 새로 찍는다(카메라 쪽·반대쪽을 향할 때의 원근)."""
    key = (round(angle / 3) * 3 % 360, round(k * 20) / 20)
    if key[1] >= 1:
        return sword_image(angle)
    if key not in _short:
        global sword_shape
        full, saved = sword_shape, dict(_cache)
        sword_shape = lambda x, y, f=full, s=key[1]: f(x, 21 + (y - 21) / s)
        _cache.clear()
        _short[key] = sword_image(angle)
        _cache.clear()
        _cache.update(saved)
        sword_shape = full
    return _short[key]


def flat(phi, root, height=WAIST, reach=ORBIT):
    """가로 베기의 검 상태: (x, y, 화면 각도, 길이 배율, 몸 앞인가)."""
    c, s = math.cos(math.radians(phi)), math.sin(math.radians(phi))
    angle = math.degrees(math.atan2(s * SQUASH, c))
    return (root + c * reach, height + s * reach * SQUASH, angle, max(0.55, math.hypot(c, s * SQUASH)), s <= 0.15)


def mix(a, b, u):
    return tuple(p + (q - p) * u for p, q in zip(a, b))


def near_angle(target, start):
    return start + (target - start + 180) % 360 - 180


class Film:
    def __init__(self):
        self.states, self.events, self.freeze = [], [], {}
        self.sword = (-37.0, 42.0, -84.0, 1.0, False)
        self.root, self.hop, self.pose, self.face, self.phi = 0.0, 0.0, IDLE, 'E', None

    @property
    def now(self):
        return len(self.states) * STEP

    def add(self, kind, x, **extra):
        self.events.append(dict(kind=kind, t=self.now, x=x, **extra))

    def _push(self, trail, jitter=0.0, ghost=False):
        self.states.append(dict(sword=self.sword, root=self.root, hop=self.hop, pose=self.pose, face=self.face,
                                trail=trail, jitter=jitter, ghost=ghost))

    def go(self, ms, pose=None, sword=None, root=None, hop=None, ease='io', tremble=0.0, trail=False, face=None):
        """화면 좌표로 옮긴다(대기·준비·내려찍기)."""
        start, pose0, root0, hop0 = self.sword, self.pose, self.root, self.hop
        end = start if sword is None else (sword[0], sword[1], near_angle(sword[2], start[2]), sword[3], sword[4])
        steps = max(1, round(ms / STEP))
        self.face = face or self.face
        for i in range(1, steps + 1):
            u = EASE[ease](i / steps)
            previous = self.sword
            self.sword = mix(start[:4], end[:4], u) + (end[4] if i > steps / 2 else start[4],)
            self.pose = mix(pose0, pose or pose0, EASE['out'](i / steps))
            self.root = root0 + ((root0 if root is None else root) - root0) * u
            self.hop = hop0 + ((hop0 if hop is None else hop) - hop0) * u
            samples = []
            if trail:
                for k in range(1, 9):
                    x, y, angle = mix(previous[:3], self.sword[:3], k / 8)
                    samples.append(('v', x, y + 0.0, angle, self.now - STEP + STEP * k / 8))
            self._push(samples, tremble * (1 if i % 2 else -1))

    def sweep(self, ms, phi1, pose, root=None, ease='out', spin=False, height=WAIST, ghost=True):
        """땅 평면을 따라 방위각을 돌린다. 돈 자국이 몸을 감싸는 초승달이 된다."""
        phi0, pose0, root0 = self.phi, self.pose, self.root
        steps = max(1, round(ms / STEP))
        for i in range(1, steps + 1):
            before = self.phi
            u = EASE[ease](i / steps)
            self.phi = phi0 + (phi1 - phi0) * u
            self.pose = mix(pose0, pose, min(1.0, i / steps * 2))
            self.root = root0 + ((root0 if root is None else root) - root0) * u
            self.sword = flat(self.phi, self.root, height)
            if spin:
                self.face = DIRECTIONS[round(self.phi / 45) % 8]
            samples = [('h', self.root, height, before + (self.phi - before) * k / 8, self.now - STEP + STEP * k / 8)
                       for k in range(1, 9)] if abs(self.phi - before) > 6 else []
            self._push(samples, ghost=ghost and i < steps * 0.7)

    def ready(self, ms, phi, pose, root=None, height=WAIST):
        """지금 자리에서 가로 베기의 시작 자세로 당긴다."""
        root = self.root if root is None else root
        target = flat(phi, root, height)
        self.go(ms, pose, target, root=root, ease='out')
        self.phi = phi
        self.sword = target

    def hit(self, phi, power, ms):
        x, y = self.sword[0], self.sword[1]
        c, s = math.cos(math.radians(phi)), math.sin(math.radians(phi))
        px, py = self.root + c * 74, WAIST + s * 74 * SQUASH
        self.add('hit', px, y=py, power=power)
        self.add('shards', px, power=power * 0.7)
        self.add('shake', px, power=power * 0.55)
        self.freeze[len(self.states) - 1] = ms


def crescent(samples, t):
    """자국 표본 → 색 겹별 (바깥, 안) 점 목록."""
    for width, colour in ((42, V0), (33, V1), (23, V2), (13, G2), (5, WHITE)):
        outer, inner = [], []
        for sample in samples:
            fade = max(0.0, 1 - (t - sample[4]) / TRAIL_MS) ** 0.75
            if sample[0] == 'h':
                _, root, height, phi, _ = sample
                c, s = math.cos(math.radians(phi)), math.sin(math.radians(phi))
                far = ORBIT + TIP + 3
                outer.append((at(root + c * far, height + s * far * SQUASH), s))
                r = far - width * fade
                inner.append((at(root + c * r, height + s * r * SQUASH), s))
            else:
                _, x, y, angle, _ = sample
                c, s = math.cos(math.radians(angle)), math.sin(math.radians(angle))
                far = TIP + 3
                outer.append((at(x + c * far, y + s * far), -1))
                r = far - width * fade
                inner.append((at(x + c * r, y + s * r), -1))
        yield colour, outer, inner


def draw_sweep(d, history, t, behind):
    """몸 뒤쪽(behind)과 앞쪽을 나눠 칠해 캐릭터를 감싸게 한다."""
    samples = [h for h in history if t - h[4] <= TRAIL_MS]
    for colour, outer, inner in crescent(samples, t):
        for i in range(len(outer) - 1):
            if samples[i + 1][4] - samples[i][4] > STEP:
                continue
            far_side = outer[i][1] > 0.15
            if far_side == behind:
                d.polygon([outer[i][0], outer[i + 1][0], inner[i + 1][0], inner[i][0]], fill=colour)


def draw_hit(d, e, t):
    age = t - e['t']
    if not 0 <= age < 120:
        return
    x, y, size = e['x'], e['y'], e['power'] * (1 - age / 150)
    for i, (angle, long) in enumerate(((20, 34), (110, 14), (200, 34), (290, 14), (70, 20), (250, 20))):
        a = math.radians(angle)
        d.polygon([at(x + math.cos(a) * long * size, y + math.sin(a) * long * size),
                   at(x + math.cos(a + 1.2) * 4 * size, y + math.sin(a + 1.2) * 4 * size),
                   at(x + math.cos(a - 1.2) * 4 * size, y + math.sin(a - 1.2) * 4 * size)], fill=WHITE if i < 4 else G2)
    sx, sy = at(x, y)
    d.ellipse([sx - 6 * size, sy - 6 * size, sx + 6 * size, sy + 6 * size], fill=WHITE)


def sword_layer(sword, jitter=0.0, white=None):
    x, y, angle, k, _ = sword
    low = y + math.sin(math.radians(angle)) * TIP * k
    y += max(0.0, -4 - low)
    image = short_image(angle, k)
    if white:
        solid = Image.new('RGBA', image.size, white)
        solid.putalpha(image.getchannel('A'))
        image = solid
    layer = Image.new('RGBA', (W, H))
    px, py = at(x + jitter, y)
    layer.alpha_composite(image, (round(px) - SIZE // 2, round(py) - SIZE // 2))
    layer.paste((0, 0, 0, 0), (0, GROUND + 3, W, H))
    return layer


def render(film):
    images, history = [], []
    for index, s in enumerate(film.states):
        t = index * STEP
        history += s['trail']
        history = [h for h in history if t - h[4] <= TRAIL_MS]
        canvas = Image.new('RGBA', (W, H), GRASS)
        d = ImageDraw.Draw(canvas)
        for x in range(0, W, 23):
            d.line([(x, GROUND + 9 + x % 7), (x + 3, GROUND + 9 + x % 7)], fill=GRASS_DARK, width=2)
        for e in film.events:
            if e['kind'] != 'hit':
                draw_event(d, e, t, back=True)
        sword = s['sword']
        for x, half, height in ((s['root'], 13, s['hop']), (sword[0], 16, max(0.0, sword[1] - 40))):
            small = max(0.45, 1 - height / 90)
            sx, sy = at(x, 0)
            d.ellipse([sx - half * small, sy - 4 * small, sx + half * small, sy + 4 * small], fill=GRASS_DARK)

        def trail(behind):
            layer = Image.new('RGBA', (W, H))
            draw_sweep(ImageDraw.Draw(layer), history, t, behind)
            layer.paste((0, 0, 0, 0), (0, GROUND + 14, W, H))
            canvas.alpha_composite(layer)

        front = sword[4]
        trail(True)
        if not front:
            canvas.alpha_composite(sword_layer(sword, s['jitter']))
        cell, _ = rig.draw(s['face'], rig.K(s['pose'][0], round(s['pose'][1]), s['pose'][2],
                                            (round(s['pose'][3]), round(s['pose'][4])),
                                            (round(s['pose'][5]), round(s['pose'][6])), 0, round(s['pose'][7])))
        rx, ry = at(s['root'], s['hop'])
        if s['ghost'] and index >= 3:            # 몸의 잔상.
            old = film.states[index - 3]
            shade = Image.new('RGBA', cell.size, (90, 100, 160, 255))
            shade.putalpha(cell.getchannel('A').point(lambda a: a // 2))
            ox, oy = at(old['root'] - 8, old['hop'])
            canvas.alpha_composite(shade, (round(ox) - 33, round(oy) - 59))
        canvas.alpha_composite(cell, (round(rx) - 33, round(ry) - 59))
        trail(False)
        if front:
            canvas.alpha_composite(sword_layer(sword, s['jitter']))
        d = ImageDraw.Draw(canvas)
        for e in film.events:
            if e['kind'] == 'hit':
                draw_hit(d, e, t)
            else:
                draw_event(d, e, t, back=False)
        for e in film.events:
            age = t - e['t']
            if e['kind'] == 'shake' and 0 <= age < 220:
                amount = round(8 * e['power'] * (1 - age / 220)) * (1 if (age // STEP) % 2 else -1)
                shaken = Image.new('RGBA', (W, H), GRASS)
                shaken.paste(canvas, (amount, amount // 2))
                canvas = shaken
        images.append(canvas)
        if index in film.freeze:                 # 타격 멈춤: 첫 한 순간은 검을 희게 번쩍인다.
            flash = canvas.copy()
            flash.alpha_composite(sword_layer(sword, white=WHITE))
            images += [flash] * 2 + [canvas] * max(0, round(film.freeze[index] / STEP) - 2)
    return images


# ===== 모션 v5 에서 옮긴 부분 =====
TRAIL_MS = 190
W = 390                                        # 막타의 빛기둥 3개까지 담는다.
DARK = (34, 30, 52, 255)


def crescent(samples, t):
    """v4 보다 두껍고, 가장자리에 검은 테와 불꽃 톱니를 둔다."""
    for width, colour, extra in ((58, INK, 5), (54, V0, 3), (44, V1, 2), (31, V2, 1), (18, G2, 0), (8, WHITE, 0)):
        outer, inner = [], []
        for n, sample in enumerate(samples):
            fade = max(0.0, 1 - (t - sample[4]) / TRAIL_MS) ** 0.7
            tooth = (5 if n % 6 == 0 else 2 if n % 3 == 0 else 0) if colour in (V0, V1) else 0
            if sample[0] == 'h':
                _, root, height, phi, _ = sample
                c, s = math.cos(math.radians(phi)), math.sin(math.radians(phi))
                far = ORBIT + TIP + extra + tooth * fade
                outer.append((at(root + c * far, height + s * far * SQUASH), s))
                r = ORBIT + TIP + 3 - width * fade
                inner.append((at(root + c * r, height + s * r * SQUASH), s))
            else:
                _, x, y, angle, _ = sample
                c, s = math.cos(math.radians(angle)), math.sin(math.radians(angle))
                far = TIP + extra + tooth * fade
                outer.append((at(x + c * far, y + s * far), -1))
                r = TIP + 3 - width * fade
                inner.append((at(x + c * r, y + s * r), -1))
        yield colour, outer, inner


class Heavy(Film):
    def brace(self, ms, sink, pose):
        """베기 직전: 검이 제 무게로 가라앉고 잘게 떤다."""
        x, y, angle, k, front = self.sword
        self.go(ms, pose, (x - 3, y - sink, angle + 5, k, front), ease='out', tremble=1.4)

    def scar(self, phi0, phi1, root, power):
        self.add('scar', root, phi0=phi0, phi1=phi1, power=power)

    def kick(self, phi, root):
        """칼끝 아래 땅에서 흙이 튄다."""
        c = math.cos(math.radians(phi))
        self.add('dust', root + c * (ORBIT + TIP - 8), power=0.45)

    def slash(self, ms, phi1, pose, root, spin=False, height=30.0):
        """빠른 가로 베기를 셋으로 나눠 지나는 자리마다 흙을 일으킨다."""
        phi0, root0 = self.phi, self.root
        self.scar(phi0, phi1, (root0 + root) / 2, 1.0)
        for i in range(1, 4):
            phi = phi0 + (phi1 - phi0) * i / 3
            self.sweep(ms // 3, phi, pose, root=root0 + (root - root0) * i / 3, ease='lin', spin=spin, height=height)
            self.kick(phi, self.root)


def draw_ground(d, e, t):
    """베고 지나간 땅에 남는 그을린 호."""
    age = t - e['t']
    if not 0 <= age < 900:
        return
    reach = ORBIT + TIP - 6
    count = 40
    shown = min(count, int(age / 4) + 1)
    points = []
    for i in range(shown):
        phi = math.radians(e['phi0'] + (e['phi1'] - e['phi0']) * i / count)
        r = reach + (2 if i % 2 else -2)
        points.append(at(e['x'] + math.cos(phi) * r, math.sin(phi) * r * SQUASH * 0.6))
    if len(points) > 1:
        d.line(points, fill=DIRT0, width=3)
        if age < 260:
            d.line(points, fill=V1 if age > 120 else V2, width=1)


def glow(layer, colour):
    """검 둘레 2도트 발광."""
    alpha = layer.getchannel('A').filter(ImageFilter.MaxFilter(5))
    halo = Image.new('RGBA', layer.size, colour)
    halo.putalpha(alpha)
    halo.alpha_composite(layer)
    return halo


def dimmed(canvas, amount):
    """바닥만 어둡게 한다(그림자색 포함). 캐릭터·검·효과는 그대로라 도드라진다."""
    out = canvas.copy()
    for base in (GRASS, GRASS_DARK):
        flat_base = Image.new('RGBA', canvas.size, base)
        same = ImageChops.difference(canvas.convert('RGB'), flat_base.convert('RGB')).convert('L').point(lambda v: 255 if v == 0 else 0)
        colour = tuple(round(a + (b - a) * amount) for a, b in zip(base, DARK))
        out.paste(colour, (0, 0), same)
    return out


def zoomed(canvas, x, y, scale):
    """타격 지점 쪽으로 화면을 당긴다."""
    if scale <= 1.005:
        return canvas
    w, h = canvas.width / scale, canvas.height / scale
    px, py = at(x, y)
    left = min(max(0, px - px / scale), canvas.width - w)
    top = min(max(0, py - py / scale), canvas.height - h)
    return canvas.crop((round(left), round(top), round(left + w), round(top + h))).resize(canvas.size, Image.NEAREST)


def impact_cut(parts, inverted):
    """타격 컷: 어두운 바탕에 몸·검은 흰 그림자, 궤적만 색. 반전 컷은 흰 바탕에 검은 그림자."""
    back, ink = ((244, 241, 228, 255), INK) if inverted else (INK, WHITE)
    out = Image.new('RGBA', (W, H), back)
    out.alpha_composite(parts['trail'])
    for layer in (parts['body'], parts['sword']):
        solid = Image.new('RGBA', (W, H), ink)
        solid.putalpha(layer.getchannel('A'))
        out.alpha_composite(solid)
    d = ImageDraw.Draw(out)
    rng = random.Random(7)
    cx, cy = parts['focus']
    for _ in range(26):
        a = rng.uniform(0, math.tau)
        near, far = rng.uniform(48, 90), 340
        d.polygon([(cx + math.cos(a) * near, cy + math.sin(a) * near * 0.6),
                   (cx + math.cos(a - 0.02) * far, cy + math.sin(a - 0.02) * far),
                   (cx + math.cos(a + 0.02) * far, cy + math.sin(a + 0.02) * far)], fill=ink)
    return out


def render(film):
    images, history = [], []
    hits = [e for e in film.events if e['kind'] == 'hit']
    for index, s in enumerate(film.states):
        t = index * STEP
        history += s['trail']
        history = [h for h in history if t - h[4] <= TRAIL_MS]
        canvas = Image.new('RGBA', (W, H), GRASS)
        d = ImageDraw.Draw(canvas)
        for x in range(0, W, 23):
            d.line([(x, GROUND + 9 + x % 7), (x + 3, GROUND + 9 + x % 7)], fill=GRASS_DARK, width=2)
        sword = s['sword']
        for x, half, height in ((s['root'], 13, s['hop']), (sword[0], 18, max(0.0, sword[1] - 40))):
            small = max(0.45, 1 - height / 90)
            sx, sy = at(x, 0)
            d.ellipse([sx - half * small, sy - 4 * small, sx + half * small, sy + 4 * small], fill=GRASS_DARK)
        dim = 0.0
        for e in film.events:
            if e['kind'] == 'dim' and 0 <= t - e['t'] < e['length'] * 1000 + 160:
                dim = 0.72 * min(1.0, (t - e['t']) / 260) * min(1.0, (e['t'] + e['length'] * 1000 + 160 - t) / 160)
        if dim:
            canvas = dimmed(canvas, dim)
            d = ImageDraw.Draw(canvas)
        for e in film.events:
            if e['kind'] == 'scar':
                draw_ground(d, e, t)
            elif e['kind'] not in ('hit', 'dim'):
                draw_event(d, e, t, back=True)

        def trail(behind):
            layer = Image.new('RGBA', (W, H))
            draw_sweep(ImageDraw.Draw(layer), history, t, behind)
            layer.paste((0, 0, 0, 0), (0, GROUND + 18, W, H))
            return layer

        blade = sword_layer(sword, s['jitter'])
        if dim or s['trail']:
            blade = glow(blade, V2 if (index // 3) % 2 else V1)
        cell, _ = rig.draw(s['face'], rig.K(s['pose'][0], round(s['pose'][1]), s['pose'][2],
                                            (round(s['pose'][3]), round(s['pose'][4])),
                                            (round(s['pose'][5]), round(s['pose'][6])), 0, round(s['pose'][7])))
        body = Image.new('RGBA', (W, H))
        rx, ry = at(s['root'], s['hop'])
        body.paste(cell, (round(rx) - 33, round(ry) - 59), cell)
        canvas.alpha_composite(trail(True))
        if not sword[4]:
            canvas.alpha_composite(blade)
        if s['ghost']:                             # 색 잔상 두 겹.
            for back, colour in ((6, (120, 60, 140, 255)), (3, (90, 100, 170, 255))):
                if index >= back:
                    old = film.states[index - back]
                    shade = Image.new('RGBA', cell.size, colour)
                    shade.putalpha(cell.getchannel('A').point(lambda a: a * 2 // 3))
                    ox, oy = at(old['root'] - back * 2, old['hop'])
                    canvas.alpha_composite(shade, (round(ox) - 33, round(oy) - 59))
        canvas.alpha_composite(body)
        front_trail = trail(False)
        canvas.alpha_composite(front_trail)
        if sword[4]:
            canvas.alpha_composite(blade)
        d = ImageDraw.Draw(canvas)
        for e in film.events:
            if e['kind'] == 'hit':
                draw_hit(d, e, t)
            elif e['kind'] not in ('scar', 'dim'):
                draw_event(d, e, t, back=False)
        for e in film.events:
            age = t - e['t']
            if e['kind'] == 'shake' and 0 <= age < 280:
                amount = round(11 * e['power'] * (1 - age / 280)) * (1 if (age // STEP) % 2 else -1)
                shaken = Image.new('RGBA', (W, H), canvas.getpixel((2, 2)))
                shaken.paste(canvas, (amount // 2, amount))
                canvas = shaken

        def punch(age):
            for e in hits:
                if e['t'] <= t <= e['t'] + 320:
                    return e, 1 + 0.11 * e['power'] * math.exp(-max(0.0, t - e['t'] + age) / 130)
            return None, 1.0

        focus, scale = punch(0)
        images.append(zoomed(canvas, focus['x'], focus['y'], scale) if focus else canvas)
        if index in film.freeze:
            event = hits[[i for i, e in enumerate(hits) if e['t'] <= t + STEP][-1]]
            both = trail(True)
            both.alpha_composite(front_trail)
            parts = dict(trail=both, body=body, sword=sword_layer(sword), focus=at(event['x'], event['y']))
            images[-1] = zoomed(impact_cut(parts, False), event['x'], event['y'], 1.18)
            images += [images[-1]] + [zoomed(impact_cut(parts, True), event['x'], event['y'], 1.22)] * 2
            hold = max(0, round(film.freeze[index] / STEP) - 3)
            images += [zoomed(canvas, event['x'], event['y'], 1 + 0.12 * event['power'] * (1 - 0.35 * i / max(1, hold))) for i in range(hold)]
    return images


