# 태양의 대검 3타 v5: v4(가로 2타 + 도약 막타)에 무게감과 스타일을 더한다. 실행: python gen.py
# 디렉터: "괜찮다, 좀 더 무게감과 스타일리시함". 연출은 모두 게임에서 만들 수 있는 것만 쓴다(멈춤·흔들림·줌·암전·외곽 발광). PROVISIONAL(확정 아님).
import math
import os
import random

from PIL import Image, ImageChops, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
V4_GEN = os.path.join(HERE, '..', 'sun-greatsword-motion-v4', 'gen.py')
with open(V4_GEN, encoding='utf-8') as handle:
    _source = handle.read()
_here = HERE
exec(_source[:_source.index('\nimages = render(combo())')])
HERE = _here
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


def combo():
    f = Heavy()
    f.go(240, BREATH, (-37, 46, -86, 1, False))
    f.go(240, IDLE, (-37, 42, -84, 1, False))
    # 1타
    f.ready(200, 160, LOAD, root=-8, height=36)
    f.brace(170, 7, (-9, 7, -10, 8, 0, -8, 0, 2))
    f.slash(90, 380, HEAVE, 22)
    f.hit(372, 1.0, 130)
    f.add('skid', 18)
    f.sweep(150, 415, SLAM, root=34, ease='out', ghost=False, height=18)      # 관성에 끌려가며 처진다.
    f.add('skid', 30)
    # 2타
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
    # 3타
    f.go(260, COIL, (38, 56, 152, 1, False), root=62, ease='io', face='E')
    start = f.now
    f.add('dim', 0, length=1.02)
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
    for kind in ('flash', 'ring', 'dust', 'rocks', 'cracks', 'shards', 'shake'):
        f.add(kind, tip, power=2.0)
    f.add('pillar', tip, power=1.35)
    f.add('hit', tip, y=10, power=1.6)
    for i, gap in enumerate((24, 50)):
        for kind in ('pillar', 'dust', 'rocks', 'cracks', 'shake'):
            f.events.append(dict(kind=kind, x=tip + gap, t=f.now + 90 * (i + 1), power=0.75 + 0.2 * i))
    f.freeze[len(f.states) - 1] = 280
    f.go(420, CRASH, (144, 40, -46, 1, True))
    f.go(260, SETTLE, (144, 39, -47, 1, True), tremble=0.8)
    f.go(220, TUG, (140, 47, -58, 1, True), root=114, tremble=1.2)
    f.go(240, RISE_UP, (102, 62, -110, 1, False), root=110, ease='io')
    f.go(320, IDLE, (73, 46, -86, 1, False), root=110, ease='out')
    f.go(360, BREATH, (73, 42, -84, 1, False))
    return f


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


images = render(combo())
save_gif(os.path.join(HERE, 'attack.gif'), images, 3)
print(len(images) * STEP, 'ms')
keys = Image.new('RGBA', (W * 6, H * 3 + 8), INK)
for i in range(18):
    keys.paste(images[min(len(images) - 1, 40 + i * (len(images) - 100) // 17)], ((i % 6) * W, (i // 6) * (H + 4)))
keys.save(os.path.join(HERE, 'keyframes.png'))
