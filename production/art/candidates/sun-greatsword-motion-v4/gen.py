# 태양의 대검 3타: 1타 가로 베기 → 2타 회전 가로 베기 → 3타 도약 내려찍기. 실행: python gen.py  (동쪽을 보고 시작)
# 디렉터: "스타일리시하지 않다. 옆으로 휘두르고 막타만 위에서 내려라". PROVISIONAL(확정 아님).
# 가로 베기는 발밑 원점의 땅 평면에서 방위각 phi 로 돈다(0 = 앞, 90 = 화면 안쪽, 270 = 화면 앞쪽). 화면에서는 세로를 눌러 보인다.
import math
import os

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
V3_GEN = os.path.join(HERE, '..', 'sun-greatsword-motion-v3', 'gen.py')
with open(V3_GEN, encoding='utf-8') as handle:
    _source = handle.read()
_here = HERE
exec(_source[:_source.index('\ndef combo():')])
HERE = _here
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


def combo():
    f = Film()
    f.go(240, BREATH, (-37, 46, -86, 1, False))
    f.go(240, IDLE, (-37, 42, -84, 1, False))
    # 1타: 뒤로 당겼다가 화면 앞쪽을 지나 앞으로 긋는다.
    f.ready(150, 158, LOAD, root=-4, height=36)
    f.go(90, tremble=1)
    f.sweep(110, 385, HEAVE, root=20, height=30)
    f.hit(372, 0.8, 90)
    f.add('dust', 24, power=0.5)
    f.add('skid', 18)
    f.sweep(130, 402, SLAM, root=25, ease='out', ghost=False)
    # 2타: 그 힘을 거꾸로 받아 몸까지 한 바퀴.
    f.ready(110, 418, LOAD, root=26)
    f.sweep(240, -28, HEAVE, root=50, ease='io', spin=True, height=32)
    f.face = 'E'
    f.hit(-12, 1.0, 110)
    f.add('ring', 50, power=0.9)
    f.add('dust', 50, power=0.9)
    f.add('skid', 46)
    f.sweep(140, -52, SLAM, root=54, ease='out', ghost=False)
    # 3타: 뒤로 넘겨 모으고 → 도약 → 정점에서 멎음 → 위에서 내려찍기.
    f.go(230, COIL, (26, 56, 152, 1, False), root=50, ease='io', face='E')
    f.add('gather', 22, y=56, length=0.34)
    f.go(340, COIL, (21, 50, 164, 1, False), root=48, tremble=1.5, ease='out')
    f.add('dust', 50, power=0.7)
    f.add('ring', 50, power=0.45)
    f.go(130, TAKEOFF, (40, 92, 136, 1, False), root=66, hop=28, ease='out')
    f.go(170, APEX, (56, 106, 122, 1, False), root=82, hop=42, ease='out')
    f.go(110, APEX, (55, 108, 130, 1, False), root=86, hop=43, tremble=1)
    f.go(120, CRASH, (132, 40, -46, 1, True), root=108, hop=0, ease='in', trail=True)
    tip = 132 + math.cos(math.radians(-46)) * TIP
    for kind in ('flash', 'ring', 'dust', 'rocks', 'cracks', 'shards', 'shake'):
        f.add(kind, tip, power=1.6)
    f.add('pillar', tip, power=1.0)
    for i, gap in enumerate((22, 46)):
        for kind in ('pillar', 'dust', 'rocks'):
            f.events.append(dict(kind=kind, x=tip + gap, t=f.now + 80 * (i + 1), power=0.6 + 0.15 * i))
    f.freeze[len(f.states) - 1] = 180
    f.go(360, SETTLE, (132, 40, -47, 1, True))
    f.go(200, TUG, (128, 46, -58, 1, True), root=104)
    f.go(220, RISE_UP, (90, 62, -110, 1, False), root=100, ease='io')
    f.go(300, IDLE, (63, 46, -86, 1, False), root=100, ease='out')
    f.go(360, BREATH, (63, 42, -84, 1, False))
    return f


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


images = render(combo())
save_gif(os.path.join(HERE, 'attack.gif'), images, 3)
print(len(images) * STEP, 'ms')
keys = Image.new('RGBA', (W * 6, H * 3 + 8), INK)
for i in range(18):
    t = 700 + i * 2300 / 17
    keys.paste(images[min(len(images) - 1, int(t // STEP))], ((i % 6) * W, (i // 6) * (H + 4)))
keys.save(os.path.join(HERE, 'keyframes.png'))
