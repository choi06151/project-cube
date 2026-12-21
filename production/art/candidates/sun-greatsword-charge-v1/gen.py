# 태양의 대검 홀드 특수기 후보 3개(동쪽 미리보기). 실행: python gen.py
# 최근 결정: 화면에는 검·몸동작·검 궤적만. 모으는 시간은 기획의 0.35~0.5초. PROVISIONAL(확정 아님) 후보.
import math
import os

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
with open(os.path.join(HERE, '..', 'sun-greatsword-motion-v6', 'gen.py'), encoding='utf-8') as handle:
    _source = handle.read()
_here = HERE
_source = _source[:_source.index('\nimages = render(combo())')]
# 넓은 휘두름의 앞쪽 궤적이 잘리지 않게 바닥 아래 잘림 선을 내린다.
assert '_here = HERE\nexec(_source)' in _source
_source = _source.replace('_here = HERE\nexec(_source)', "_swap('GROUND + 18, W', 'GROUND + 44, W')\n_here = HERE\nexec(_source)")
_here = HERE
exec(_source)
HERE = _here
H, GROUND = 290, 232                            # 검이 높이 솟으므로 화면을 위로 늘린다.

_draw_event = draw_event


def draw_event(d, e, t, back):
    """모으는 조각은 그리지 않고, 곧게 떨어진 검의 빛줄기(궤적)를 더한다."""
    age = t - e['t']
    if e['kind'] == 'gather':
        return
    if e['kind'] != 'column':
        _draw_event(d, e, t, back)
        return
    if not back or not 0 <= age < 420:
        return
    fade = 1 - age / 420
    for colour, half in ((INK, 17), (V0, 16), (V1, 13), (V2, 9), (G2, 6), (WHITE, 3)):
        w = half * e.get('power', 1.0) * fade ** 0.6
        top, foot = at(e['x'], 320), at(e['x'], e['y'])
        d.polygon([(top[0], top[1]), (foot[0] - w, foot[1] - 26), (foot[0], foot[1]),
                   (foot[0] + w, foot[1] - 26)], fill=colour)


def opening():
    f = Heavy()
    f.go(300, IDLE, (-37, 42, -84, 1, False))
    return f


def charge(f, ms, pose, sword, root=None):
    """누르고 있는 동안: 자세를 잡고 검이 떨며 빛난다."""
    f.add('gather', 0, y=60, length=ms / 1000)
    f.go(170, pose, sword, root=root, ease='out')
    f.go(ms - 170, pose, (sword[0], sword[1] + 4, sword[2], sword[3], sword[4]), tremble=2.0, ease='io')


def stop(f, ms):
    f.freeze[len(f.states) - 1] = ms


def recover(f, root):
    f.go(260, SETTLE, ease='io', tremble=0.6)
    f.go(240, RISE_UP, (root - 6, 62, -108, 1, False), root=root, ease='io')
    f.go(320, IDLE, (root - 37, 46, -86, 1, False), ease='out')
    f.go(360, BREATH, (root - 37, 42, -84, 1, False))


def falling_sun():
    """A 천낙: 검만 하늘로 솟구쳤다가 앞에 곧게 꽂힌다."""
    f = opening()
    charge(f, 420, COIL, (-8, 66, 96, 1, False), root=-4)
    f.go(130, RISE_UP, (6, 320, 90, 1, False), root=4, ease='in', trail=True)
    f.add('column', 6, y=80, power=0.5)
    f.go(240, APEX, (110, 330, -90, 1, True), root=6, ease='lin')       # 화면 밖에서 잠깐 뜸.
    f.go(100, CRASH, (112, 40, -90, 1, True), root=14, ease='in')
    f.add('column', 112, y=0, power=1.9)
    f.events[-1]['t'] -= STEP                  # 꽂히는 그 순간부터 보인다.
    stop(f, 320)
    f.go(520, CRASH, (112, 40, -90, 1, True), tremble=0.8)
    f.go(220, TUG, (108, 70, -92, 1, True), ease='io')
    recover(f, 14)
    return f


def leap_wheel():
    """B 도약 바퀴: 몸이 뛰어올라 검을 머리 위로 한 바퀴 돌려 내려찍는다."""
    f = opening()
    charge(f, 420, COIL, (-20, 50, 196, 1, False), root=-6)
    f.go(110, TAKEOFF, (14, 98, 118, 1, False), root=20, hop=30, ease='out')
    for pose, sword, root, hop in ((APEX, (40, 118, 0, 1, True), 46, 52), (APEX, (34, 118, -120, 1, True), 62, 58),
                                   (APEX, (48, 124, -240, 1, False), 78, 58)):
        f.go(80, pose, sword, root=root, hop=hop, ease='lin', trail=True)
    f.go(150, APEX, (66, 122, 128, 1, False), root=92, hop=54, ease='out', tremble=1.5)
    f.go(90, CRASH, (146, 40, -46, 1, True), root=120, hop=0, ease='in', trail=True)
    f.add('column', 184, y=0, power=1.4)
    f.events[-1]['t'] -= STEP                  # 꽂히는 그 순간부터 보인다.
    stop(f, 320)
    f.go(520, CRASH, (146, 40, -46, 1, True))
    f.go(220, TUG, (142, 47, -58, 1, True), root=116, ease='io', tremble=1.2)
    recover(f, 112)
    return f


def sun_wheel():
    """C 해바퀴: 앞에서 검이 풍차처럼 점점 빨리 돌다가 던져져 앞에 꽂힌다."""
    f = opening()
    charge(f, 380, LOAD, (26, 66, 90, 1, True), root=-4)
    angle = 90
    for n, ms in enumerate((110, 90, 80, 70, 70, 70)):
        angle -= 150
        f.go(ms, LOAD if n < 3 else HEAVE, (34, 68, angle, 1, True), ease='lin', trail=True)
    f.go(110, HEAVE, (76, 96, -600, 1, True), root=10, ease='out', trail=True)
    f.go(90, SLAM, (134, 52, -790, 1, True), root=26, ease='in', trail=True)
    f.go(60, SLAM, (136, 40, -810, 1, True), ease='in')
    f.add('column', 136, y=0, power=1.6)
    f.events[-1]['t'] -= STEP                  # 꽂히는 그 순간부터 보인다.
    stop(f, 300)
    f.go(520, SLAM, (136, 40, -810, 1, True), tremble=0.8)
    f.go(220, TUG, (130, 66, -812, 1, True), ease='io')
    recover(f, 26)
    return f


def whirl_advance():
    """D 회전 돌진: 검과 몸이 빙글빙글 돌며 앞으로 밀고 나간 뒤, 넓게 휘둘러 끝낸다."""
    f = opening()
    f.add('gather', 0, y=60, length=0.4)
    f.ready(170, 180, LOAD, root=-8, height=34)
    f.go(230, LOAD, tremble=2.0)
    phi = 180
    for n, (ms, root) in enumerate(((260, 30), (220, 72), (190, 112))):
        phi += 360
        f.sweep(ms, phi, HEAVE, root=root, ease='in' if n == 0 else 'lin', spin=True, height=30, ghost=False)
    # 마무리: 같은 방향으로 계속 돌면서 느려지며 검을 당겨 올리고(예비 동작), 그대로 가속해 크게 뿌린다.
    spin_step = 360 / 190 * STEP                                     # 마지막 바퀴의 빠르기(도/프레임).
    gather_steps = [spin_step + (7 - spin_step) * smooth((i + 1) / 11) for i in range(11)] + [7, 7, 8]
    whip_steps = [14, 27, 42, 56, 62, 60, 56, 50]
    # 끝 자세(검이 앞, 몸이 동쪽)에 맞도록 감속 구간의 총 각도를 정한다.
    settle = (-(phi + sum(gather_steps) + sum(whip_steps))) % 360
    settle += 360 if settle < 150 else 0
    weights = [(1 - (i + 0.5) / 16) ** 2 for i in range(16)]
    settle_steps = [settle * w / sum(weights) for w in weights]

    last = [112, 30]

    def turn_step(delta, pose, height, add, root):
        nonlocal phi
        phi += delta
        WIDE['add'] = add
        WIDE['log'].append((f.now, add))
        f.sweep(STEP, phi, pose, root=root, ease='lin', spin=True, height=height, ghost=False)
        # 높이·위치도 프레임 사이를 이어야 궤적이 계단지지 않는다.
        samples = f.states[-1]['trail']
        for k, (kind, _, _, around, moment) in enumerate(samples):
            u = (k + 1) / len(samples)
            samples[k] = (kind, last[0] + (root - last[0]) * u, last[1] + (height - last[1]) * u, around, moment)
        last[:] = root, height

    WIDE['log'].append((0, 0))
    WIDE['log'].append((f.now - STEP, 0))
    for i, delta in enumerate(gather_steps):
        u = smooth((i + 1) / len(gather_steps))
        turn_step(delta, LOAD, 30 + 28 * u, -10 * u, 112 + 14 * u)
    for i, delta in enumerate(whip_steps):
        u = smooth(min(1.0, (i + 1) / 5))
        turn_step(delta, HEAVE, 58 - 28 * u, -10 + (10 + WIDE_REACH) * u, 126 + 42 * smooth((i + 1) / len(whip_steps)))
    for i, delta in enumerate(settle_steps):
        u = (i + 1) / len(settle_steps)
        turn_step(delta, SLAM, 30 - 6 * u, WIDE_REACH, 168 + 2 * u)
    f.face = 'E'
    WIDE['add'] = 0
    recover(f, 170)
    return f


WIDE_REACH = 26                                 # 마무리 휘두름이 더 뻗는 길이(도트).
WIDE = {'add': 0, 'log': []}
_flat, _crescent = flat, crescent


def flat(phi, root, height=WAIST, reach=ORBIT):
    return _flat(phi, root, height, reach + WIDE['add'])


def reach_at(moment):
    """그 순간의 반경 증감. 검과 같은 값을 써야 궤적이 칼끝에 붙는다."""
    log = WIDE['log']
    for (t0, a0), (t1, a1) in zip(log, log[1:]):
        if t0 <= moment <= t1:
            return a0 + (a1 - a0) * (moment - t0) / max(1, t1 - t0)
    return log[-1][1] if log and moment > log[-1][0] else 0


def smooth(u):
    return u * u * (3 - 2 * u)


def crescent(samples, t):
    """v5 초승달과 같고, 표본마다 그때의 반경을 쓴다(넓어질 때 앞 궤적이 튀지 않게)."""
    for width, colour, extra in ((58, INK, 5), (54, V0, 3), (44, V1, 2), (31, V2, 1), (18, G2, 0), (8, WHITE, 0)):
        outer, inner = [], []
        for n, sample in enumerate(samples):
            _, root, height, phi, moment = sample
            orbit = ORBIT + reach_at(moment)
            fade = max(0.0, 1 - (t - moment) / TRAIL_MS) ** 0.7
            tooth = (5 if n % 6 == 0 else 2 if n % 3 == 0 else 0) if colour in (V0, V1) else 0
            c, s = math.cos(math.radians(phi)), math.sin(math.radians(phi))
            far = orbit + TIP + extra + tooth * fade
            outer.append((at(root + c * far, height + s * far * SQUASH), s))
            near = orbit + TIP + 3 - width * fade
            inner.append((at(root + c * near, height + s * near * SQUASH), s))
        yield colour, outer, inner


_wide_crescent, crescent = crescent, _crescent


def label(image, text):
    out = image.copy()
    d = ImageDraw.Draw(out)
    d.rectangle([4, 4, 20, 20], fill=INK)
    d.text((9, 7), text, fill=WHITE)
    return out


tracks = []
for name, build in (('A', falling_sun), ('B', leap_wheel), ('C', sun_wheel)):
    images = [label(i, name) for i in render(build())]
    tracks.append(images)
    save_gif(os.path.join(HERE, f'charge_{name}.gif'), images, 3)
    print(name, len(images) * STEP, 'ms')

together = []
for n in range(max(len(t) for t in tracks)):
    sheet = Image.new('RGBA', (W, H * 3 + 8), INK)
    for i, track in enumerate(tracks):
        sheet.paste(track[min(n, len(track) - 1)], (0, i * (H + 4)))
    together.append(sheet)
save_gif(os.path.join(HERE, 'compare.gif'), together, 2)

keys = Image.new('RGBA', (W * 6, H * 3 + 8), INK)
for i, track in enumerate(tracks):
    for k in range(6):
        ms = (550, 850, 1000, 1140, 1300, 1700)[k]
        keys.paste(track[min(len(track) - 1, ms // STEP)], (k * W, i * (H + 4)))
keys.save(os.path.join(HERE, 'keyframes.png'))

W = 420
crescent = _wide_crescent
_film = whirl_advance()
images = [label(i, 'D') for i in render(_film)]
save_gif(os.path.join(HERE, 'charge_D.gif'), images, 3)
print('D', len(images) * STEP, 'ms')
keys = Image.new('RGBA', (W * 6, H * 2 + 4), INK)
for i in range(12):
    ms = 1300 + i * 65
    keys.paste(images[min(len(images) - 1, ms // STEP)], ((i % 6) * W, (i // 6) * (H + 4)))
keys.save(os.path.join(HERE, 'keyframes_D.png'))
