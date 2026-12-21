# 태양의 대검 3타: 디렉터가 고른 A(대지 가르기)를 다듬는다. 실행: python gen.py  (동쪽만)
# "좋은데 퀄리티가 낮고 부자연스럽다, 마지막 차징은 약간 점프". 몸 자세를 프레임마다 잇고, 검은 중심을 두고 원호로 돈다. PROVISIONAL(확정 아님).
# 좌표: 발밑 원점, x = 앞, y = 위. 검 각도 = 칼끝 방향(0 = 앞, 90 = 위). 키의 검 자리는 (몸 기준) 가드 보석.
import os

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
V2_GEN = os.path.join(HERE, '..', 'sun-greatsword-motion-v2', 'gen.py')
with open(V2_GEN, encoding='utf-8') as handle:
    _source = handle.read()
_here = HERE
exec(_source[:_source.index('\ndef draw_trail(')])                     # 검 그림·흙먼지·돌·균열·빛기둥
exec(_source[_source.index('\ndef save_gif('):_source.index('\ndef label(')])
HERE = _here
H, GROUND = 224, 190                           # 도약 정점의 칼끝까지 담는다.

ARM = 18.0                                     # 검이 도는 원의 반지름(중심 → 보석).


def pchip(keys, t):
    """(시각, 값) 을 지나는 단조 3차 곡선. 값이 같은 구간은 멈추고, 그 밖에서는 속도가 끊기지 않으며 넘치지 않는다."""
    if t <= keys[0][0]:
        return keys[0][1]
    if t >= keys[-1][0]:
        return keys[-1][1]
    i = next(i for i in range(len(keys) - 1) if t < keys[i + 1][0])

    def slope(k):
        if k == 0 or k == len(keys) - 1:
            return 0.0
        a = (keys[k][1] - keys[k - 1][1]) / (keys[k][0] - keys[k - 1][0])
        b = (keys[k + 1][1] - keys[k][1]) / (keys[k + 1][0] - keys[k][0])
        return 0.0 if a * b <= 0 else 2 * a * b / (a + b)
    (t0, v0), (t1, v1) = keys[i], keys[i + 1]
    h, u = t1 - t0, (t - t0) / (t1 - t0)
    u2, u3 = u * u, u * u * u
    return (2 * u3 - 3 * u2 + 1) * v0 + (u3 - 2 * u2 + u) * h * slope(i) + (-2 * u3 + 3 * u2) * v1 + (u3 - u2) * h * slope(i + 1)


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


class Score:
    """채널별 키. 시각은 ms."""

    def __init__(self):
        self.t = 0
        self.body, self.sword, self.move = [], [], []
        self.strikes, self.shakes, self.events = [], [], []

    def key(self, ms, body=None, sword=None, move=None):
        """ms 뒤의 자세·검(x, y, 각도)·(전진, 높이). 적지 않은 채널은 다음 키까지 이어진다."""
        self.t += ms
        if body:
            self.body.append((self.t, body))
        if sword:
            self.sword.append((self.t, sword))
        if move:
            self.move.append((self.t, move))

    def hold(self, ms):
        self.key(ms, self.body[-1][1], self.sword[-1][1], self.move[-1][1])

    def strike(self, start, end):
        self.strikes.append((start, end))


def channel(keys, t, index):
    return pchip([(k, v[index]) for k, v in keys], t)


def arc_sword(score, t):
    """검을 중심 + 반지름으로 바꿔 보간한다. 각도가 도는 동안 보석이 원호를 그린다."""
    keys = []
    for when, (x, y, angle) in score.sword:
        a = math.radians(angle)
        keys.append((when, (x - math.cos(a) * ARM, y - math.sin(a) * ARM, angle)))
    for start, end in score.strikes:
        if start <= t <= end:                   # 베기: 천천히 떨어지기 시작해 땅에 닿을 때 가장 빠르다.
            a = next(v for k, v in keys if k == start)
            b = next(v for k, v in keys if k == end)
            u = ((t - start) / (end - start)) ** 2.3
            cx, cy, angle = (p + (q - p) * u for p, q in zip(a, b))
            break
    else:
        cx, cy, angle = (channel(keys, t, i) for i in range(3))
    a = math.radians(angle)
    return cx + math.cos(a) * ARM, cy + math.sin(a) * ARM, angle


def pose_at(score, t):
    """몸은 검보다 조금 먼저 움직이고, 망토는 한 박자 늦게 따라온다."""
    v = [channel(score.body, t + 40, i) for i in range(8)]
    cape = channel(score.body, t - 70, 2)
    return rig.K(v[0], round(v[1]), cape, (round(v[3]), round(v[4])), (round(v[5]), round(v[6])), 0, round(v[7]))


def state_at(score, t):
    root, hop = channel(score.move, t, 0), channel(score.move, t, 1)
    x, y, angle = arc_sword(score, t)
    for hit, power in score.shakes:             # 내려친 뒤 검이 살짝 튕긴다.
        age = t - hit
        if 0 < age < 220:
            bounce = math.sin(math.pi * age / 110) * math.exp(-age / 90) * 7 * power
            y += max(0.0, bounce)
            angle += bounce * 0.6
    low = tip_of((x, y + hop, angle))[1]
    y += max(0.0, -4 - low)                     # 칼끝은 땅속으로 파고들지 않고 긁으며 지나간다.
    return (x + root, y + hop, angle), root, hop


def combo():
    s = Score()
    s.key(0, IDLE, (-37, 42, -84), (0, 0))
    s.key(320, BREATH, (-37, 46, -86), (0, 0))
    s.key(320, IDLE, (-37, 42, -84), (0, 0))
    # 1타: 칼끝을 땅에 끌며 뒤로 → 앞으로 긁으며 퍼 올린다.
    s.key(260, LOAD, (-36, 24, -148), (-3, 0))
    s.key(240, LOAD, (-40, 20, -157), (-6, 0))
    a = s.t
    s.key(210, HEAVE, (32, 66, 48), (10, 0))
    s.strike(a, s.t)
    s.events.append(('scrape', a + 60, a + 160))
    s.key(190, RISE_UP, (24, 76, 92), (12, 0))
    # 2타: 머리 위에서 멎었다가 제 무게로.
    s.key(180, POISE, (8, 82, 112), (11, 0))
    s.key(90, POISE, (6, 83, 116), (11, 0))
    a = s.t
    s.key(170, SLAM, (44, 40, -48), (30, 0))
    s.strike(a, s.t)
    s.events.append(('impact', s.t, 0.85))
    s.shakes.append((s.t, 0.85))
    s.key(140, STUCK, (44, 40, -48), (32, 0))
    s.key(230, STUCK, (44, 40, -48), (32, 0))
    # 3타: 뽑아 뒤로 넘기고 → 깊게 앉아 모은다 → 도약 → 정점에서 멎음 → 함께 내리꽂는다.
    s.key(200, TUG, (38, 46, -56), (27, 0))
    s.key(150, RISE_UP, (34, 64, -10), (26, 0))
    s.key(230, COIL, (-30, 56, 152), (22, 0))
    s.events.append(('gather', s.t - 40, 420))
    s.key(400, COIL, (-33, 52, 162), (21, 0))
    takeoff = s.t
    s.key(130, TAKEOFF, (-22, 78, 138), (32, 22))
    s.events.append(('takeoff', takeoff, 0.7))
    s.key(180, APEX, (-12, 84, 128), (48, 36))
    s.key(150, APEX, (-14, 86, 136), (56, 38))
    a = s.t
    s.key(170, CRASH, (46, 38, -46), (74, 0))
    s.strike(a, s.t)
    s.events.append(('finisher', s.t, 1.6))
    s.shakes.append((s.t, 1.6))
    s.key(120, CRASH, (46, 38, -46), (76, 0))
    s.key(220, SETTLE, (46, 39, -47), (76, 0))
    s.hold(200)
    s.key(240, TUG, (40, 46, -56), (70, 0))
    s.key(180, RISE_UP, (10, 62, -112), (62, 0))
    s.key(300, IDLE, (-37, 46, -86), (58, 0))
    s.key(380, IDLE, (-37, 42, -84), (58, 0))
    return s


def build_events(score):
    """악보의 표시를 v2 의 효과(흙·돌·균열…)로 바꾼다. 위치는 그 순간 칼끝에서 잰다."""
    events = []

    def add(kind, t, x, **extra):
        events.append(dict(kind=kind, t=int(t // STEP * STEP), x=x, **extra))
    for name, t, value in score.events:
        if name == 'scrape':
            for when in range(int(t), int(value) + 120, 40):
                add('spark', when, tip_of(state_at(score, when)[0])[0])
        elif name == 'gather':
            sword = state_at(score, t + value)[0]
            add('gather', t, sword[0], y=sword[1], length=value / 1000)
        elif name == 'takeoff':
            x = state_at(score, t)[1]
            add('dust', t, x, power=value)
            add('ring', t, x, power=0.45)
        else:
            x = tip_of(state_at(score, t)[0])[0]
            for kind in ('flash', 'ring', 'dust', 'rocks', 'cracks', 'shards', 'shake'):
                add(kind, t, x, power=value)
            add('skid', t, state_at(score, t)[1])
            if name == 'finisher':
                for i, gap in enumerate((22, 52, 84)):
                    add('pillar', t + 80 * i, x + gap, power=0.45 + 0.2 * i)
                    for kind in ('dust', 'rocks', 'cracks'):
                        add(kind, t + 80 * i, x + gap, power=0.6)
    return events


TRAIL_MS = 130


def draw_trail(d, history, t):
    """칼끝이 지나온 길을 초승달로 칠한다: 지금 자리는 두껍고 지나간 자리일수록 가늘다."""
    runs, run = [], []
    for when, sword, fast in history:
        if fast and t - when <= TRAIL_MS:
            run.append((when, sword))
        elif run:
            runs.append(run)
            run = []
    if run:
        runs.append(run)
    for run in runs:
        for width, colour in ((40, V0), (31, V1), (22, V2), (12, G2), (4, WHITE)):
            outer, inner = [], []
            for when, (x, y, angle) in run:
                fade = max(0.0, 1 - (t - when) / TRAIL_MS) ** 0.8
                a = math.radians(angle)
                far = TIP + 3
                outer.append(at(x + math.cos(a) * far, y + math.sin(a) * far))
                inner.append(at(x + math.cos(a) * (far - width * fade), y + math.sin(a) * (far - width * fade)))
            if len(run) > 1:
                d.polygon(outer + inner[::-1], fill=colour)


def render(score):
    events = build_events(score)
    images, history = [], []
    for index in range(score.t // STEP + 1):
        t = index * STEP
        for k in range(1, 9):
            when = t - STEP + STEP * k / 8
            now, before = state_at(score, when)[0], state_at(score, when - STEP / 8)[0]
            history.append((when, now, abs(now[2] - before[2]) * 8 > 9))   # 빠르게 도는 동안만 자국.
        history = [h for h in history if t - h[0] <= TRAIL_MS]
        sword, root, hop = state_at(score, t)
        jitter = 0
        for name, start, length in score.events:
            if name == 'gather' and start <= t < start + length:
                jitter = (1 if index % 2 else -1) * (1 if t - start < length / 2 else 2)

        canvas = Image.new('RGBA', (W, H), GRASS)
        d = ImageDraw.Draw(canvas)
        for x in range(0, W, 23):
            d.line([(x, GROUND + 9 + x % 7), (x + 3, GROUND + 9 + x % 7)], fill=GRASS_DARK, width=2)
        for e in events:
            draw_event(d, e, t, back=True)
        for x, half, height in ((root, 13, hop), (sword[0], 16, sword[1] - 40)):
            small = max(0.45, 1 - max(0.0, height) / 90)
            sx, sy = at(x, 0)
            d.ellipse([sx - half * small, sy - 4 * small, sx + half * small, sy + 4 * small], fill=GRASS_DARK)

        layer = Image.new('RGBA', (W, H))
        image = sword_image(sword[2])
        px, py = at(sword[0] + jitter, sword[1])
        layer.alpha_composite(image, (round(px) - SIZE // 2, round(py) - SIZE // 2))
        layer.paste((0, 0, 0, 0), (0, GROUND + 3, W, H))
        cell, _ = rig.draw('E', pose_at(score, t))
        behind = sword[0] < root - 8
        if behind:
            canvas.alpha_composite(layer)
        rx, ry = at(root, hop)
        canvas.alpha_composite(cell, (round(rx) - 33, round(ry) - 59))
        trail = Image.new('RGBA', (W, H))
        draw_trail(ImageDraw.Draw(trail), history, t)
        trail.paste((0, 0, 0, 0), (0, GROUND + 3, W, H))
        canvas.alpha_composite(trail)
        if not behind:
            canvas.alpha_composite(layer)
        d = ImageDraw.Draw(canvas)
        for e in events:
            draw_event(d, e, t, back=False)
        for e in events:
            age = t - e['t']
            if e['kind'] == 'shake' and 0 <= age < 240:
                amount = round(8 * e['power'] * (1 - age / 240)) * (1 if (age // STEP) % 2 else -1)
                shaken = Image.new('RGBA', (W, H), GRASS)
                shaken.paste(canvas, (amount // 2, amount))
                canvas = shaken
        images.append(canvas)
        # 내려치는 순간의 멈춤.
        for hit, power in score.shakes:
            if t <= hit < t + STEP:
                images += [canvas] * round(5 * power)
    return images


score = combo()
images = render(score)
save_gif(os.path.join(HERE, 'attack_A.gif'), images, 3)
print('A', len(images) * STEP, 'ms')
keys = Image.new('RGBA', (W * 6, H * 2 + 4), INK)
take = [1060, 1520, 1680, 2300, 2420, 2600, 3560, 3760, 3920, 4060, 4200, 4420]
for i, t in enumerate(take):
    keys.paste(images[min(len(images) - 1, t // STEP)], ((i % 6) * W, (i // 6) * (H + 4)))
keys.save(os.path.join(HERE, 'keyframes.png'))
