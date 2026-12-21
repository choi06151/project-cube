# 태양의 대검: 승인된 v6 모션(동쪽 미리보기)을 8방향 게임 아틀라스 + JSON 으로 내보낸다. 실행: python export_game.py
# 미리보기의 화면 좌표에 "깊이"를 붙여 3차원으로 만든 뒤 바라보는 방향만큼 돌려 다시 눕힌다. 동쪽은 미리보기와 같다.
# 좌표: 조각의 위치는 "그 프레임의 몸 발밑 지면점" 기준 도트(위가 +). PROVISIONAL(확정 아님).
import json
import math
import os

from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.dirname(HERE)
V5_GEN = os.path.join(ART, 'sun-greatsword-motion-v5', 'gen.py')
with open(V5_GEN, encoding='utf-8') as handle:
    _source = handle.read()
_here = HERE
exec(_source[:_source.index('\nimages = render(combo())')])
HERE = _here

CW, CH, OX0, G0 = 760, 640, 380, 420
BW, BH, BY = 120, 112, 3                        # 몸 칸(높이는 56 의 배수: 주인공 톤 셰이더의 세로 음영 주기).
REST = 30                                       # 대기 때 몸 가운데에서 검 가운데까지(도트).
BOB = (0, 0, 1, 2, 2, 2, 1, 0)                  # 게임(FloatingWeaponView.Float)이 지우고 다시 흔드는 계단.
HEADINGS = ('E', 'NE', 'N', 'NW', 'W', 'SW', 'S', 'SE')
LEFT_SIDE = ('E', 'NE', 'SE', 'S')              # 대기 검이 화면 왼쪽에 뜨는 방향. 코어는 반대쪽이다.
marks = {}
_flat = flat
WIDE_REACH = 26                                 # 특수기 마무리 휘두름이 더 뻗는 길이(도트).
WIDE = dict(add=0.0, log=[])                    # add: 지금 만드는 상태의 반경 증감, log: (시각, 증감) — 궤적이 칼끝에 붙게.
_log = []                                       # crescent 가 읽는 지금 클립의 log.


def flat(phi, root, height=WAIST, reach=ORBIT):
    return _flat(phi, root, height, reach + WIDE['add'])


def reach_at(moment):
    for (t0, a0), (t1, a1) in zip(_log, _log[1:]):
        if t0 <= moment <= t1:
            return a0 + (a1 - a0) * (moment - t0) / max(1, t1 - t0)
    return _log[-1][1] if _log and moment > _log[-1][0] else 0.0


def smooth(u):
    return u * u * (3 - 2 * u)


class GameFilm(Heavy):
    """상태마다 깊이(depth)와 칼날의 깊이 성분(q)을 함께 기록한다."""

    def __init__(self):
        super().__init__()
        self.depth, self.q, self._sweeping = 0.0, 0.0, False

    def _push(self, trail, jitter=0.0, ghost=False):
        super()._push(trail, jitter, ghost)
        if self._sweeping:
            s = math.sin(math.radians(self.phi))
            self.depth, self.q = s * (ORBIT + WIDE['add']), s
        self.states[-1].update(depth=self.depth, q=self.q)

    def _blend_depth(self, first, start, end, ease):
        count = len(self.states) - first
        for i in range(count):
            u = EASE[ease]((i + 1) / count)
            self.states[first + i].update(depth=start[0] + (end[0] - start[0]) * u, q=start[1] + (end[1] - start[1]) * u)
        self.depth, self.q = end

    def go(self, ms, pose=None, sword=None, root=None, hop=None, ease='io', tremble=0.0, trail=False, face=None):
        first, start = len(self.states), (self.depth, self.q)
        super().go(ms, pose, sword, root, hop, ease, tremble, trail, face)
        self._blend_depth(first, start, start if sword is None else (0.0, 0.0), ease)

    def sweep(self, *args, **kwargs):
        self._sweeping = True
        super().sweep(*args, **kwargs)
        self._sweeping = False

    def ready(self, ms, phi, pose, root=None, height=WAIST):
        first, start = len(self.states), (self.depth, self.q)
        super().ready(ms, phi, pose, root, height)
        s = math.sin(math.radians(phi))
        self._blend_depth(first, start, (s * ORBIT, s), 'out')

    def brace(self, ms, sink, pose):
        first, start = len(self.states), (self.depth, self.q)
        super().brace(ms, sink, pose)
        self._blend_depth(first, start, start, 'out')

    def mark(self, name):
        marks[name] = len(self.states)


def combo_game():
    """v5 combo() 에서 대기 구간을 빼고 타마다 경계를 표시한 것."""
    f = GameFilm()
    f.mark('start1')
    f.ready(200, 160, LOAD, root=-8, height=36)
    f.brace(170, 7, (-9, 7, -10, 8, 0, -8, 0, 2))
    f.slash(90, 380, HEAVE, 22)
    f.hit(372, 1.0, 130)
    f.add('skid', 18)
    f.sweep(150, 415, SLAM, root=34, ease='out', ghost=False, height=18)
    f.add('skid', 30)
    f.mark('end1')
    f.ready(150, 424, LOAD, root=30, height=24)
    f.brace(150, 6, (-10, 8, -12, 8, 0, -8, 0, 2))
    f.slash(180, -20, HEAVE, 56, spin=True, height=32)
    f.face = 'E'
    f.hit(-10, 1.3, 160)
    f.add('ring', 56, power=1.0)
    f.add('rocks', 110, power=0.8)
    f.add('cracks', 108, power=0.7)
    f.sweep(170, -62, SLAM, root=66, ease='out', ghost=False, height=17)
    f.add('skid', 62)
    f.mark('end2')
    f.go(260, COIL, (38, 56, 152, 1, False), root=62, ease='io', face='E')
    f.add('gather', 34, y=56, length=0.42)
    f.go(420, COIL, (31, 46, 167, 1, False), root=58, tremble=2.0, ease='out')
    f.add('dust', 60, power=0.9)
    f.add('ring', 60, power=0.7)
    f.add('cracks', 60, power=0.5)
    f.go(120, TAKEOFF, (52, 96, 138, 1, False), root=76, hop=30, ease='out')
    f.go(200, APEX, (68, 112, 118, 1, False), root=92, hop=47, ease='out')
    f.go(200, APEX, (66, 116, 134, 1, False), root=96, hop=49, tremble=1.5)
    f.go(100, CRASH, (144, 40, -46, 1, True), root=118, hop=0, ease='in', trail=True)
    tip = 144 + math.cos(math.radians(-46)) * TIP
    # 터지는 별(flash·hit)은 굽지 않는다(디렉터: 피격 효과는 따로 추가). 화면 흔들림도 뺀다.
    for kind in ('ring', 'dust', 'rocks', 'cracks', 'shards'):
        f.add(kind, tip, power=2.0)
    f.add('pillar', tip, power=1.35)
    for i, gap in enumerate((24, 50)):
        for kind in ('pillar', 'dust', 'rocks', 'cracks'):
            f.events.append(dict(kind=kind, x=tip + gap, t=f.now + 90 * (i + 1), power=0.75 + 0.2 * i))
    f.freeze[len(f.states) - 1] = 280
    f.go(420, CRASH, (144, 40, -46, 1, True))
    f.go(260, SETTLE, (144, 39, -47, 1, True), tremble=0.8)
    f.go(220, TUG, (140, 47, -58, 1, True), root=114, tremble=1.2)
    f.mark('end3')
    return f


def special_game():
    """특수기: 0.4초 모으고 → 3바퀴 돌며 전진 → 같은 방향으로 느려지며 검을 당겨 올림 → 가속해 넓게 휘두르기.
    미리보기 `sun-greatsword-charge-v1` 의 D 와 같은 값이다."""
    f = GameFilm()
    WIDE.update(add=0.0, log=[(0, 0.0)])
    f.mark('special')
    f.add('gather', 0, y=60, length=0.4)
    f.ready(170, 180, LOAD, root=-8, height=34)
    f.go(230, LOAD, tremble=2.0)
    f.mark('charged')
    phi = 180.0
    for n, (ms, root) in enumerate(((260, 30), (220, 72), (190, 112))):
        phi += 360
        f.sweep(ms, phi, HEAVE, root=root, ease='in' if n == 0 else 'lin', spin=True, height=30, ghost=False)
        f.mark(f'rev{n + 1}')
    spin_step = 360 / 190 * STEP
    gather_steps = [spin_step + (7 - spin_step) * smooth((i + 1) / 11) for i in range(11)] + [7, 7, 8]
    whip_steps = [14, 27, 42, 56, 62, 60, 56, 50]
    settle = (-(phi + sum(gather_steps) + sum(whip_steps))) % 360
    settle += 360 if settle < 150 else 0
    weights = [(1 - (i + 0.5) / 16) ** 2 for i in range(16)]
    last = [112, 30]

    def turn_step(delta, pose, height, add, root):
        nonlocal phi
        phi += delta
        WIDE['add'] = add
        WIDE['log'].append((f.now, add))
        f.sweep(STEP, phi, pose, root=root, ease='lin', spin=True, height=height, ghost=False)
        samples = f.states[-1]['trail']
        for k, (kind, _, _, around, moment) in enumerate(samples):
            u = (k + 1) / len(samples)
            samples[k] = (kind, last[0] + (root - last[0]) * u, last[1] + (height - last[1]) * u, around, moment)
        last[:] = root, height

    WIDE['log'].append((f.now - STEP, 0.0))
    for i, delta in enumerate(gather_steps):
        u = smooth((i + 1) / len(gather_steps))
        turn_step(delta, LOAD, 30 + 28 * u, -10 * u, 112 + 14 * u)
    for i, delta in enumerate(whip_steps):
        u = smooth(min(1.0, (i + 1) / 5))
        turn_step(delta, HEAVE, 58 - 28 * u, -10 + (10 + WIDE_REACH) * u, 126 + 42 * smooth((i + 1) / len(whip_steps)))
        if i == 3:
            f.mark('fling')
    for i, w in enumerate(weights):
        u = (i + 1) / len(weights)
        turn_step(settle * w / sum(weights), SLAM, 30 - 6 * u, WIDE_REACH, 168 + 2 * u)
    f.face = 'E'
    f.go(260, SETTLE, ease='io', tremble=0.6)
    f.mark('special_end')
    WIDE['add'] = 0.0
    return f


# ---------- 방향 돌리기 ----------
def turn(forward, depth, heading):
    c, s = math.cos(heading), math.sin(heading)
    return forward * c - depth * s, forward * s + depth * c


def posed(state, heading, shift):
    """상태의 검 → 방향을 돌린 화면 자세 dict(x, y, angle, k, front, z, up)."""
    x, y, angle, k, front = state['sword']
    depth, q = state['depth'], state['q']
    height = y - depth * SQUASH
    a = math.radians(angle)
    forward, up = k * math.cos(a), k * math.sin(a) - q * SQUASH
    low = height + up * TIP
    height += max(0.0, -4 - low)                # 칼끝이 땅에 너무 깊이 박히지 않게.
    px, pz = turn(x - shift + state['jitter'], depth, heading)
    dx, dz = turn(forward, q, heading)
    sx, sy = dx, up + dz * SQUASH
    body_depth = turn(x - state['root'], depth, heading)[1]
    if heading:
        front = True if body_depth < -3 else False if body_depth > 3 else front
    return dict(x=px, y=height + pz * SQUASH, z=pz, angle=math.degrees(math.atan2(sy, sx)),
                k=min(1.0, max(0.55, math.hypot(sx, sy))), front=front, up=height)


def rest_pose(direction):
    left = direction in LEFT_SIDE
    return dict(x=-REST if left else REST, y=55.0, z=0.0, angle=-84.0 if left else -96.0, k=1.0,
                front=False, up=55.0)


def blend(a, b, u):
    out = {key: a[key] + (b[key] - a[key]) * u for key in ('x', 'y', 'z', 'k', 'up')}
    out['angle'] = a['angle'] + ((b['angle'] - a['angle'] + 180) % 360 - 180) * u
    out['front'] = b['front'] if u > 0.5 else a['front']
    return out


def screen(x, y):
    return OX0 + x, G0 - y


def blank():
    return Image.new('RGBA', (CW, CH))


def sword_art(pose, white=False, halo=None):
    image = short_image(pose['angle'], pose['k'])
    if white:
        solid = Image.new('RGBA', image.size, WHITE)
        solid.putalpha(image.getchannel('A'))
        image = solid
    layer = blank()
    px, py = screen(pose['x'], pose['y'])
    layer.alpha_composite(image, (round(px) - SIZE // 2, round(py) - SIZE // 2))
    layer.paste((0, 0, 0, 0), (0, round(G0 - pose['z'] * SQUASH) + 3, CW, CH))
    return glow(layer, halo) if halo else layer


def sword_shadow(pose):
    layer = blank()
    height = max(0.0, pose['up'] - 55)
    small = max(0.45, 1 - height / 90)
    sx, sy = screen(pose['x'], pose['z'] * SQUASH)
    ImageDraw.Draw(layer).ellipse([sx - 18 * small, sy - 4 * small, sx + 18 * small, sy + 4 * small], fill=INK)
    return layer


# ---------- 궤적 ----------
_heading, _shift = 0.0, 0.0                     # crescent 가 읽는 지금 방향과 몸 위치.


def crescent(samples, t):
    """v5 의 초승달을 방향에 맞춰 3차원에서 눕힌다."""
    for width, colour, extra in ((58, INK, 5), (54, V0, 3), (44, V1, 2), (31, V2, 1), (18, G2, 0), (8, WHITE, 0)):
        outer, inner = [], []
        for n, sample in enumerate(samples):
            fade = max(0.0, 1 - (t - sample[4]) / TRAIL_MS) ** 0.7
            tooth = (5 if n % 6 == 0 else 2 if n % 3 == 0 else 0) if colour in (V0, V1) else 0
            if sample[0] == 'h':
                _, root, height, phi, _ = sample
                around = math.radians(phi) + _heading
                cx, cz = turn(root - _shift, 0.0, _heading)

                def point(r):
                    return screen(cx + math.cos(around) * r, height + (cz + math.sin(around) * r) * SQUASH)

                side = math.sin(around)
                orbit = ORBIT + reach_at(sample[4])
                far, near = orbit + TIP + extra + tooth * fade, orbit + TIP + 3 - width * fade
            else:
                _, x, y, angle, _ = sample
                c, s = math.cos(math.radians(angle)), math.sin(math.radians(angle))

                def point(r):
                    px, pz = turn(x - _shift + c * r, 0.0, _heading)
                    return screen(px, max(-6.0, y + s * r) + pz * SQUASH)

                side = math.sin(_heading) - 0.2
                far, near = TIP + extra + tooth * fade, TIP + 3 - width * fade
            outer.append((point(far), side))
            inner.append((point(near), side))
        yield colour, outer, inner


def draw_events(layer, events, t, shift, heading, back, kinds):
    """효과마다 원점을 옮겨 돌린 자리에 그린다."""
    global OX, GROUND
    for e in events:
        kind = e['kind']
        if kind not in kinds:
            continue
        px, pz = turn(e['x'] - shift, 0.0, heading)
        OX, GROUND = OX0 + px - e['x'], G0 - pz * SQUASH
        piece = blank()
        d = ImageDraw.Draw(piece)
        if kind == 'scar':
            turned = dict(e, phi0=e['phi0'] + math.degrees(heading), phi1=e['phi1'] + math.degrees(heading))
            draw_ground(d, turned, t)
        else:
            draw_event(d, e, t, back=back)
        if kind == 'pillar':
            piece.paste((0, 0, 0, 0), (0, 0, CW, max(0, round(GROUND) - 170)))
        if kind == 'cracks' and math.cos(heading) < -0.1:
            centre = round(OX0 + px)
            flipped = piece.transpose(Image.FLIP_LEFT_RIGHT)
            piece = blank()
            piece.paste(flipped, (centre * 2 - CW, 0), flipped)
        layer.alpha_composite(piece)
    OX, GROUND = OX0, G0


def body_art(state, pose, face, offset):
    cell, hand = rig.draw(face, rig.K(pose[0], round(pose[1]), pose[2], (round(pose[3]), round(pose[4])),
                                      (round(pose[5]), round(pose[6])), 0, round(pose[7])))
    ox, oy = round(offset[0]), round(offset[1] + state['hop'])
    image = Image.new('RGBA', (BW, BH))
    image.paste(cell, (BW // 2 - 33 + ox, BH - BY - 59 - oy), cell)
    return image, cell, (ox + round(hand[0] - 33), oy + round(59 - hand[1]))


def turned_face(face, direction):
    return HEADINGS[(HEADINGS.index(face) + HEADINGS.index(direction)) % 8]


# ---------- 내보내기 ----------
images, keys = [], {}
# 몸·검에 붙지 않는 효과. 생긴 자리(월드)에 남아 제 수명대로 재생된다.
effects, effect_keys, effect_kinds = [], {}, []
# 디렉터 2026-12-21: 화면에는 검의 궤적만 보인다. 효과 픽셀은 게임에 넣지 않고 별첨 시트로 뽑는다.
BODY_GHOST = False
GROUND_KINDS = ('scar', 'cracks', 'pillar')         # 캐릭터 뒤에 깔린다.
AIR_KINDS = ('ring', 'dust', 'rocks', 'shards', 'skid')  # 캐릭터 앞에 덮인다.
EFFECT_LIFE = 1500                                  # 가장 오래 남는 효과(균열 1.4초)보다 길게.


def add(image):
    key = (image.size, image.tobytes())
    if key not in keys:
        keys[key] = len(images)
        images.append(image)
    return keys[key]


def trim(layer):
    box = layer.getbbox()
    return None if not box else dict(i=add(layer.crop(box)), x=box[0] - OX0, y=G0 - box[3], on=True)


def frame_of(ms, layers, behind, root_xy, body=None, hand=None):
    frame = dict(ms=ms, shake=0, behind=behind, rootX=round(root_xy[0], 2), rootY=round(root_xy[1], 2))
    for name, layer in layers.items():
        piece = trim(layer)
        if piece:
            frame[name] = piece
    if body:
        frame['body'] = dict(i=add(body), x=-BW // 2, y=-BY, on=True)
        frame.update(hand=True, handX=hand[0], handY=hand[1])
    return frame


# 디렉터 2026-12-21: 앞·뒤를 볼 때 3타의 대검은 가로로 눕힌다(머리 위로 가로로 들고 그대로 내려찍는다).
CHOP_CENTRE = 17                                # 가로로 든 검의 길이 가운데가 몸 가운데에 오도록 보석이 비키는 거리.


def lying_pose(state, direction, shift):
    """칼날이 화면 좌우로 누운 자세. 앞뒤 거리와 높이는 원래 동작을 따른다."""
    x, y, angle, _, _ = state['sword']
    a = math.radians(angle)
    down = max(0.0, -math.sin(a))
    height = max(12.0, y - down * TIP * 0.8)
    forward = x - state['root'] + down * math.cos(a) * TIP * 0.5
    heading = math.radians(HEADINGS.index(direction) * 45)
    z = turn(state['root'] - shift + forward, 0.0, heading)[1]
    side = -1 if direction in LEFT_SIDE else 1
    return dict(x=side * CHOP_CENTRE + state['jitter'], y=height + z * SQUASH, z=z, up=height,
                angle=0.0 if side < 0 else 180.0, k=1.0, front=turn(forward, 0.0, heading)[1] < -3)


def chop_band(layer, history, t):
    """누운 칼날이 쓸고 내려온 자국. 다른 방향의 초승달처럼 가운데가 밝고 꼬리가 뾰족하다."""
    d = ImageDraw.Draw(layer)
    samples = [(at, pose) for at, pose in history if t - at <= TRAIL_MS]
    if len(samples) < 2:
        return
    newest = samples[-1][0]
    first = samples[0][0]
    for factor, colour in ((1.06, INK), (1.0, V0), (0.84, V1), (0.64, V2), (0.42, G2), (0.18, WHITE)):
        left, right = [], []
        for n, (moment, pose) in enumerate(samples):
            along = (moment - first) / max(1, newest - first)          # 0 = 꼬리, 1 = 칼날
            fade = max(0.0, 1 - (t - moment) / TRAIL_MS)
            half = 41 * factor * math.sin(along * math.pi / 2) ** 0.7 * fade ** 0.4
            middle = pose['x'] + math.cos(math.radians(pose['angle'])) * CHOP_CENTRE
            tooth = 4 * fade if colour in (V0, V1) and n % 5 == 0 else 0
            left.append(screen(middle - half - tooth, pose['y']))
            right.append(screen(middle + half + tooth, pose['y']))
        d.polygon(left + right[::-1], fill=colour)


def effect_of(event, picked, durations, first, shift, heading):
    """효과 하나의 낱장. 클립 안에서는 클립 프레임과 같은 시간, 그 뒤는 40ms 간격이라 타이밍이 미리보기와 같다."""
    front = event['kind'] in AIR_KINDS
    frames, index, at_frame = [], None, first
    while True:
        if at_frame < len(picked):
            index, ms = picked[at_frame], durations[at_frame]
        else:
            index, ms = index + 2, 40
        t = index * STEP
        if t - event['t'] > EFFECT_LIFE:
            break
        layer = blank()
        draw_events(layer, [event], t, shift, heading, not front, (event['kind'],))
        piece = trim(layer)
        frames.append(dict(ms=ms, piece=piece) if piece else dict(ms=ms))
        at_frame += 1
    while frames and 'piece' not in frames[-1]:
        frames.pop()
    if not frames:
        return None
    effect = dict(front=front, frames=frames)
    key = json.dumps(effect, sort_keys=True)
    if key not in effect_keys:
        effect_keys[key] = len(effects)
        effects.append(effect)
        effect_kinds.append(event['kind'])
    return effect_keys[key]


RETURN = 8      # 검 복귀 프레임 수. PROVISIONAL(확정 아님).


def attack_clip(film, direction, start, end, log=()):
    global _heading, _shift, _log
    _log = list(log)
    heading = math.radians(HEADINGS.index(direction) * 45)
    base = film.states[start]['root']
    rest = rest_pose(direction)
    # 타의 마지막 순간에 더한 효과(t == end)는 그 타의 것이다.
    events = [e for e in film.events if (start * STEP < e['t'] <= end * STEP) or (e['t'] == start * STEP and start == marks['start1'])]
    picked, hit_index, roots = [], None, []
    for index in range(start, end):
        if (index - start) % 2 == 1 or index in film.freeze:
            picked.append(index)
    history, frames, reached, previous = [], [], 0.0, start - 1
    lying = start == marks['end2'] and direction in ('N', 'S')
    swept, earlier = [], None
    charging_events = [e for e in events if e['kind'] == 'gather']
    for index in picked:
        state, t = film.states[index], index * STEP
        for between in range(previous + 1, index + 1):
            history += film.states[between]['trail']
            if lying:
                now_state = film.states[between]
                flat_now = lying_pose(now_state, direction, base + reached)
                if now_state['trail'] and earlier:
                    for k in range(1, 9):               # 프레임 사이를 잘게 채운다.
                        swept.append((between * STEP - STEP + STEP * k / 8, blend(earlier, flat_now, k / 8)))
                earlier = flat_now
        span, previous = index - previous, index
        history = [h for h in history if t - h[4] <= TRAIL_MS]
        reached = max(reached, state['root'] - base)
        _heading, _shift = heading, base + reached
        root_xy = turn(reached, 0.0, heading)
        roots.append(_shift)

        # 처음 0.2초는 대기 자리에서 빠져나온다(방향마다 대기 자리는 화면 기준이다).
        pose = posed(state, heading, _shift)
        entering = min(1.0, (index - start + 1) / 10)
        if start in (marks['start1'], marks.get('special')) and entering < 1:
            pose = blend(rest, pose, entering)
        if lying:
            pose = blend(pose, lying_pose(state, direction, _shift), min(1.0, (index - start + 1) / 13))

        after, back, front = blank(), blank(), blank()
        if BODY_GHOST and state['ghost'] and index - start >= 6:
            for lag, colour in ((6, (120, 60, 140, 255)), (3, (90, 100, 170, 255))):
                old = film.states[index - lag]
                _, cell, _ = body_art(old, old['pose'], turned_face(old['face'], direction), (0, 0))
                shade = Image.new('RGBA', cell.size, colour)
                shade.putalpha(cell.getchannel('A').point(lambda a: a * 2 // 3))
                px, pz = turn(old['root'] - lag * 2 - _shift, 0.0, heading)
                ax, ay = screen(px, pz * SQUASH + old['hop'])
                after.alpha_composite(shade, (round(ax) - 33, round(ay) - 59))
        if lying:
            chop_band(back if direction == 'N' else front, swept, t)
        else:
            draw_sweep(ImageDraw.Draw(back), history, t, True)
            draw_sweep(ImageDraw.Draw(front), history, t, False)

        charging = any(0 <= t - e['t'] < e['length'] * 1000 + 300 for e in charging_events)
        halo = (V2 if (index // 3) % 2 else V1) if charging or state['trail'] else None
        frozen = index in film.freeze
        offset = turn(state['root'] - _shift, 0.0, heading)
        body, _, hand = body_art(state, state['pose'], turned_face(state['face'], direction),
                                 (offset[0], offset[1] * SQUASH))
        layers = dict(shadow=sword_shadow(pose), after=after, back=back,
                      weapon=sword_art(pose, white=frozen, halo=V2 if frozen else halo), front=front)
        ms = span * STEP
        if frozen:
            hit_index = len(frames)
            ms += round(film.freeze[index] * 0.45)      # 게임의 히트스톱이 더해지므로 미리보기보다 짧게.
        frames.append(dict(frame_of(ms, layers, not pose['front'], root_xy, body, hand), angle=round(pose['angle'], 1)))
        last_pose, last_state = pose, state

    durations = [frame['ms'] for frame in frames]
    for event in events:
        if event['kind'] not in GROUND_KINDS + AIR_KINDS:
            continue
        first = next((i for i, index in enumerate(picked) if index * STEP >= event['t']), len(picked) - 1)
        number = effect_of(event, picked, durations, first, roots[first], heading)
        if number is not None:
            frames[first].setdefault('spawns', []).append(number)

    # 복귀 프레임: 여기부터 다음 타·이동으로 끊을 수 있다. 길게 잡아 부드럽게 돌아온다(2026-12-21).
    face = turned_face(last_state['face'], direction)
    offset = turn(last_state['root'] - base - reached, 0.0, heading)
    for step in range(1, RETURN + 1):
        u = step / RETURN
        u = u * u * (3 - 2 * u)
        pose = blend(last_pose, rest, u)
        body_pose = mix(last_state['pose'], IDLE, u)
        body, _, hand = body_art(last_state, body_pose, face, (offset[0] * (1 - u), offset[1] * SQUASH * (1 - u)))
        frames.append(dict(frame_of(40, dict(shadow=sword_shadow(pose), weapon=sword_art(pose)),
                                    not pose['front'], turn(reached, 0.0, heading), body, hand), angle=round(pose['angle'], 1)))
    return frames, hit_index, picked


def idle_clip(direction):
    frames = []
    for i in range(8):
        pose = rest_pose(direction)
        pose['y'] += BOB[i] * 2
        art = sword_art(pose)
        # 게임은 대기 검의 가로 가운데를 restPixels 에 놓으므로 그림도 그 자리에 맞춘다.
        box = art.getbbox()
        shift = round(pose['x'] - ((box[0] + box[2]) / 2 - OX0))
        moved = blank()
        moved.paste(art, (shift, 0), art)
        frames.append(dict(frame_of(110, dict(shadow=sword_shadow(pose), weapon=moved), True, (0.0, 0.0)), angle=pose['angle']))
    return frames


def rest_hand(direction):
    _, (hx, hy) = rig.draw(direction, rig.STAND)
    return dict(x=round(hx - 33), y=round(59 - hy))


def hit(frame, start, end, half, damage):
    return dict(frame=frame, start=start, end=end, half=half, damage=damage)


film = combo_game()
special = special_game()
special_frames = {}
clips, hit_frames = [], {}
SPANS = (('Attack1', 'start1', 'end1'), ('Attack2', 'end1', 'end2'), ('Attack3', 'end2', 'end3'))
for direction in HEADINGS:
    clips.append(dict(name='Idle', direction=direction, frames=idle_clip(direction)))
    for name, a, b in SPANS:
        frames, hit_frame, _ = attack_clip(film, direction, marks[a], marks[b])
        assert hit_frame is not None, (direction, name)
        hit_frames[name] = hit_frame
        clips.append(dict(name=name, direction=direction, frames=frames))
    frames, _, picked = attack_clip(special, direction, marks['special'], marks['special_end'], WIDE['log'])
    clips.append(dict(name='Special', direction=direction, frames=frames))
    if direction == 'E':
        special_frames = {name: next(i for i, index in enumerate(picked) if index >= marks[name] - 1)
                          for name in ('rev1', 'rev2', 'rev3', 'fling')}
        charge_frames = sum(1 for index in picked if index < marks['charged'])
        special_roots = {name: frames[i]['rootX'] for name, i in special_frames.items()}
    print(direction, len(images), flush=True)


# 디렉터 피드백 2026-12-21 "무게감보다 느려서 답답": 그림은 두고 프레임 시간만 다시 매긴다.
# 무게는 내려치기 직전 한 박자와 타격 프레임에만 남기고, 긴 준비와 굳은 후딜은 줄인다. PROVISIONAL(확정 아님).
def tempo(name, i, count):
    if i >= count - RETURN:     # 복귀
        return 40
    if name == 'Attack1':
        h = hit_frames[name]
        return 18 if i < h - 3 else 45 if i == h - 3 else 25 if i < h else 85 if i == h else 28
    if name == 'Attack2':
        h = hit_frames[name]
        return 18 if i < h - 4 else 28 if i < h else 80 if i == h else 28
    if name == 'Attack3':
        h = hit_frames[name]
        return 14 if i < 17 else 18 if i < h - 2 else 70 if i == h - 2 else 30 if i == h - 1 else 130 if i == h else 12
    # 특수기: 회전 판정 16·21·26, 마지막 휘두르기 35 (MOTION 의 판정 프레임과 같은 순서).
    return 45 if i in (16, 21, 26) else 30 if i < 30 else 35 if i < 35 else 90 if i == 35 else 30 if i < 39 else 14


for clip in clips:
    if clip['name'] != 'Idle':
        for i, frame in enumerate(clip['frames']):
            frame['ms'] = tempo(clip['name'], i, len(clip['frames']))

MOTION = dict(
    name='태양의 대검',
    summary='3연속 큰 베기 · 길게 눌러 회전 돌진',
    help='좌클릭 3단 콤보(3타 빛기둥) · 길게 눌렀다 떼면 회전 돌진',
    sound='Sword',
    pitch=0.8, heft=1.4,
    ownGlow=True,
    restPixels=REST,
    chargeFrames=charge_frames,
    holdSeconds=0.4,
    returnFrames=RETURN,
    dashPixels=0,
    combo=[
        dict(hits=[hit(hit_frames['Attack1'], -30, 105, 70, 1.0)]),
        dict(hits=[hit(hit_frames['Attack2'], -80, 105, 85, 1.0)]),
        dict(hits=[hit(hit_frames['Attack3'], 10, 180, 46, 2.0)]),
    ],
    # 돌며 지나가는 자리를 바퀴마다 한 번, 마지막 넓은 휘두름은 더 넓고 세게. 전진은 프레임의 rootX 가 정한다.
    special=dict(hits=[hit(special_frames[n], special_roots[n] - 90, special_roots[n] + 90, 88, 0.8)
                       for n in ('rev1', 'rev2', 'rev3')]
                 + [hit(special_frames['fling'], special_roots['fling'] - 114, special_roots['fling'] + 114, 112, 2.0)]),
    restHands=[rest_hand(d) for d in HEADINGS],
)

def write_effect_sheets():
    """동쪽 클립의 효과를 종류별 가로 시트 + 프레임 시간·피벗(발밑 기준 도트)으로 뽑는다."""
    folder = os.path.join(HERE, 'vfx')
    os.makedirs(folder, exist_ok=True)
    numbers = []
    for clip in clips:
        if clip['direction'] == 'E':
            numbers += [n for f in clip['frames'] for n in f.get('spawns', []) if n not in numbers]
    counts, info = {}, {}
    for number in numbers:
        kind, frames = effect_kinds[number], effects[number]['frames']
        pieces = [f['piece'] for f in frames if 'piece' in f]
        left = min(p['x'] for p in pieces)
        bottom = min(p['y'] for p in pieces)
        width = max(p['x'] + images[p['i']].width for p in pieces) - left
        height = max(p['y'] + images[p['i']].height for p in pieces) - bottom
        sheet = Image.new('RGBA', (width * len(frames), height))
        for k, frame in enumerate(frames):
            if 'piece' in frame:
                p = frame['piece']
                im = images[p['i']]
                sheet.paste(im, (k * width + p['x'] - left, height - (p['y'] - bottom) - im.height))
        counts[kind] = counts.get(kind, 0) + 1
        name = f'VFX_SunGreatsword_{kind.capitalize()}_{counts[kind]:02d}'
        sheet.save(os.path.join(folder, name + '.png'))
        info[name] = dict(frameWidth=width, frameHeight=height, ms=[f['ms'] for f in frames], x=left, y=bottom)
    with open(os.path.join(folder, 'vfx.json'), 'w', encoding='utf-8') as handle:
        json.dump(info, handle, indent=1)
    print('vfx sheets', len(info), counts)


write_effect_sheets()
# 게임에는 효과를 넣지 않는다. 효과만 쓰던 그림은 아틀라스에서 뺀다.
effects = []
used = {}
for clip in clips:
    for frame in clip['frames']:
        frame.pop('spawns', None)
        for value in frame.values():
            if isinstance(value, dict) and 'i' in value:
                value['i'] = used.setdefault(value['i'], len(used))
images = [images[old] for old in used]

# 선반 채우기
order = sorted(range(len(images)), key=lambda i: -images[i].size[1])
AW, x, y, row, pos = 4096, 0, 0, 0, {}
for i in order:
    w, h = images[i].size
    if x + w + 2 > AW:
        x, y, row = 0, y + row + 2, 0
    pos[i] = (x, y)
    x += w + 2
    row = max(row, h)
AH = y + row
print('images', len(images), 'atlas', AW, AH, 'effects', len(effects))
assert AH <= 8192, AH

PALETTE_FILE = os.path.join(ART, 'weapon-palette-v1', 'palette.txt')
OUT = os.path.normpath(os.path.join(ART, '..', '..', '..', 'Assets', '03.Art', 'Resources', 'Weapons', 'SunGreatsword'))
os.makedirs(OUT, exist_ok=True)
atlas = Image.new('RGBA', (AW, AH))
for i, (px, py) in pos.items():
    atlas.paste(images[i], (px, py))
atlas.save(os.path.join(OUT, 'atlas.png'))
rects = [dict(x=pos[i][0], y=AH - pos[i][1] - images[i].size[1], w=images[i].size[0], h=images[i].size[1])
         for i in range(len(images))]
with open(os.path.join(OUT, 'motion.json'), 'w', encoding='utf-8') as handle:
    json.dump(dict(motion=MOTION, rects=rects, clips=clips, effects=effects), handle, separators=(',', ':'))


def paste_piece(cell, piece, ox, oy):
    im = images[piece['i']]
    cell.paste(im, (round(ox + piece['x']), round(oy - piece['y'] - im.height)), im)


def play(clip):
    """게임처럼 클립과 효과를 20ms 간격으로 재생한 그림들. 원점은 클립 시작의 발밑."""
    starts, total = [], 0
    for frame in clip['frames']:
        starts.append(total)
        total += frame['ms']
    live = []
    for frame, begin in zip(clip['frames'], starts):
        for number in frame.get('spawns', []):
            live.append((begin, frame['rootX'], frame['rootY'], effects[number]))
    end = max([total] + [b + sum(f['ms'] for f in e['frames']) for b, _, _, e in live])
    shots = []
    for now in range(0, end, STEP):
        k = max(i for i, begin in enumerate(starts) if begin <= now)
        frame = clip['frames'][k]
        cell = Image.new('RGBA', (400, 300), GRASS)
        ox, oy = 180 + frame['rootX'], 220 - frame['rootY'] * SQUASH

        def draw_live(front):
            for begin, rx, ry, effect in live:
                age = now - begin
                if effect['front'] != front or age < 0:
                    continue
                for shot in effect['frames']:
                    if age < shot['ms']:
                        if 'piece' in shot:
                            paste_piece(cell, shot['piece'], 180 + rx, 220 - ry * SQUASH)
                        break
                    age -= shot['ms']

        draw_live(False)
        keys_in_order = ['shadow', 'after', 'back']
        keys_in_order += ['weapon', 'body'] if frame['behind'] else ['body', 'weapon']
        for key in keys_in_order + ['front']:
            if now < total and key in frame:
                if key == 'body':
                    cell.paste(images[frame[key]['i']], (round(ox) - BW // 2, round(oy) + BY - BH), images[frame[key]['i']])
                else:
                    paste_piece(cell, frame[key], ox, oy)
        draw_live(True)
        shots.append(cell)
    return shots


for name in ('Special',):
    for direction in ('E', 'N'):
        shots = play(next(c for c in clips if c['name'] == name and c['direction'] == direction))
        sheet = Image.new('RGBA', (400 * 6, 300 * 3), INK)
        for n in range(18):
            sheet.paste(shots[n * (len(shots) - 1) // 17], ((n % 6) * 400, (n // 6) * 300))
        sheet.resize((1200, 450), Image.NEAREST).save(os.path.join(HERE, f'play_{name}_{direction}.png'))
for cl in clips:
    if cl['direction'] == 'E':
        print(cl['name'], len(cl['frames']), sum(f['ms'] for f in cl['frames']), 'ms root', cl['frames'][-1]['rootX'])
