"""송곳니 늑대 모션: 시안 5(배율 1, 키 26px) 그림을 부위(머리·몸·꼬리·네 다리)로 나눠 옮기고 기울여 프레임을 만든다.
결과: 검토용 전체 모션 시트(fang_wolf_motions.png)와 게임용 9칸 시트(fang_wolf_game.png, 64px 칸)."""
import os, runpy
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
g = runpy.run_path(os.path.join(HERE, 'draw_fang_wolf_v5.py'))
base = Image.open(os.path.join(HERE, 'fang_wolf_v5.png')).convert('RGBA')
grid, W, H = g['grid'], g['W'], g['H']
OUTLINE, EYE, EYE_HI, FUR, PALE, GUM, FANG = g['OUTLINE'], g['EYE'], g['EYE_HI'], g['FUR'], g['PALE'], g['GUM'], g['FANG']
bp = base.load()
M = g['META']

def group_of(ch, x, y):
    if ch in ('h', 'j', 'm'):
        return 'head'
    if ch == 'f':
        if y <= M['far_ear_max_y']: return 'head'
        return 'far_hind' if x <= M['far_hind_max_x'] else 'far_front'
    return {'t': 'tail', 'b': 'body', 'w': 'body', 'k': 'near_hind', 'n': 'near_front'}[ch]

# 모든 칠해진 칸에 부위를 붙인다(외곽선·세부처럼 격자 밖 칸은 가장 가까운 격자 칸을 따른다)
label = {}
cells = [(x, y) for y in range(H) for x in range(W) if grid[y][x]]
for y in range(H):
    for x in range(W):
        if bp[x, y][3] == 0: continue
        if grid[y][x]:
            label[(x, y)] = group_of(grid[y][x], x, y)
        else:
            nx, ny = min(cells, key=lambda c: (c[0] - x) ** 2 + (c[1] - y) ** 2)
            label[(x, y)] = group_of(grid[ny][nx], nx, ny)

ORDER = ['far_hind', 'far_front', 'tail', 'body', 'near_hind', 'near_front', 'head']
LEG_TOP = M['leg_top']
GROUND_ROW = M['ground_row']  # 발톱 줄

ATTACH = M['attach']


def tilt_at(tilt, x):
    return round(tilt * (x - M['tilt_center']) / M['tilt_span'])


def pose(**kw):
    """kw: <부위>=(dx, dy), <다리>_swing=발이 앞으로 가는 칸 수, <다리>_lift=발을 드는 칸 수,
    tilt=몸 앞쪽이 내려가는 칸 수(뒤는 올라간다. 다리는 발을 땅에 둔 채 줄거나 늘어난다), eye='bright'|'shut', jaw=아래턱을 내리는 칸 수"""
    layers = {k: {} for k in ORDER}
    for (x, y), grp in label.items():
        layers[grp][(x, y)] = bp[x, y]
    out = {}
    tilt = kw.get('tilt', 0)
    body_dx, body_dy = kw.get('body', (0, 0))
    for grp in ORDER:
        dx, dy = kw.get(grp, (0, 0))
        pix = layers[grp]
        if not pix:
            continue
        top = LEG_TOP.get(grp)
        if top is not None:
            # 다리: 윗끝은 몸을 따라가고 발은 땅(또는 든 높이)에 둔 채 사이를 늘이거나 줄인다
            swing = kw.get(f'{grp}_swing', 0)
            lift = kw.get(f'{grp}_lift', 0)
            d_top = tilt_at(tilt, ATTACH[grp]) + body_dy + dy
            d_bot = -lift + dy
            new_top, new_bot = top + d_top, GROUND_ROW + d_bot
            for ty in range(new_top, new_bot + 1):
                t = (ty - new_top) / max(1, new_bot - new_top)
                sy = round(top + t * (GROUND_ROW - top))
                shift = round(swing * t) + dx + round(body_dx * (1 - t))
                for (x, y), c in pix.items():
                    if y == sy:
                        out[(x + shift, ty)] = c
            # 몸 안쪽에 숨은 윗부분
            for (x, y), c in pix.items():
                if y < top:
                    out[(x + dx + body_dx, y + d_top)] = c
            continue
        jaw = kw.get('jaw', 0) if grp == 'head' else 0
        for (x, y), c in pix.items():
            oy = y + dy
            if grp == 'body':
                oy += tilt_at(tilt, x)
            else:
                oy += tilt_at(tilt, ATTACH[grp])
            if jaw and y >= M['jaw_from'][1] + 1 and x >= M['jaw_from'][0]:
                oy += jaw
            out[(x + dx, oy)] = c
        if jaw and grp == 'head':
            hx, hy = dx, dy + tilt_at(tilt, ATTACH['head'])
            g0, g1 = M['gum_x']
            row = M['gum_row'] + 1
            for x in range(g0 - 1, g1 + 1):
                for k in range(jaw):
                    out[(x + hx, row + k + hy)] = GUM if g0 <= x < g1 else OUTLINE
            for x in M['fang_x']:
                out[(x + hx, row + hy)] = FANG
    img = Image.new('RGBA', (W + 16, H + 16), (0, 0, 0, 0))
    p = img.load()
    for (x, y), c in out.items():
        X, Y = x + 8, y + 8
        if 0 <= X < img.width and 0 <= Y < img.height:
            p[X, Y] = c
    # 부위를 옮기며 생긴 틈 메우기(좌우나 위아래가 모두 칠해진 빈칸)
    for _ in range(2):
        holes = []
        for y in range(1, img.height - 1):
            for x in range(1, img.width - 1):
                if p[x, y][3]:
                    continue
                lr = p[x - 1, y][3] and p[x + 1, y][3]
                ud = p[x, y - 1][3] and p[x, y + 1][3]
                if lr and ud:
                    holes.append((x, y))
        for x, y in holes:
            p[x, y] = FUR[1]
    hx, hy = kw.get('head', (0, 0))
    hy += tilt_at(tilt, ATTACH['head'])
    eye = kw.get('eye')
    if eye == 'bright':
        for x in M['eye_x']:
            p[x + 8 + hx, M['eye_row'] + 8 + hy] = EYE_HI
        gx, gy = M['eye_glow']
        p[gx + 8 + hx, gy + 8 + hy] = EYE
    elif eye == 'shut':
        for x in M['eye_x']:
            p[x + 8 + hx, M['eye_row'] + 8 + hy] = OUTLINE
    for (x, y) in kw.get('dust', []):
        for ddx, ddy, c in ((0, 0, (196, 170, 128, 255)), (1, 0, (226, 206, 168, 255)), (0, -1, (226, 206, 168, 255)), (-1, 0, (160, 136, 100, 255))):
            X, Y = x + 8 + ddx, y + 8 + ddy
            if 0 <= X < img.width and 0 <= Y < img.height and p[X, Y][3] == 0:
                p[X, Y] = c
    return img


def rotate(img, quarter):
    return img.rotate(-90 * quarter, expand=True)

def x_eyes(img):
    """쓰러진 눈: X 자. 뒤집힌 그림에도 쓰도록 호박색 칸을 찾아 덮는다."""
    p = img.load()
    for y in range(img.height):
        for x in range(img.width):
            if p[x, y][:3] in (EYE[:3], EYE_HI[:3], g['EYE_DEEP'][:3]):
                p[x, y] = OUTLINE
    return img

FRAMES = {
    '대기 1': pose(),
    '대기 2': pose(head=(0, -1), tail=(0, 1)),
    '이동 1': pose(body=(0, 1), head=(0, 1), tail=(0, 1), near_front_swing=2, far_hind_swing=2, far_front_swing=-2, near_hind_swing=-2, near_front_lift=1),
    '이동 2': pose(body=(0, 1), head=(0, 2), tail=(0, 1)),
    '이동 3': pose(body=(0, 1), head=(0, 1), tail=(0, 1), near_front_swing=-2, far_hind_swing=-2, far_front_swing=2, near_hind_swing=2, far_front_lift=1),
    '이동 4': pose(body=(0, 1), head=(0, 2), tail=(0, 1)),
    '예고 1': pose(tilt=2, head=(0, 1), near_front_swing=1, far_front_swing=1, near_hind_swing=-1, eye='bright'),
    '예고 2': pose(tilt=3, head=(1, 1), near_front_swing=2, far_front_swing=2, near_hind_swing=-1, far_hind_swing=-1, tail=(-1, 0), eye='bright', jaw=1),
    '공격': pose(head=(2, -2), body=(1, -2), tail=(-1, -3), near_front=(1, 0), far_front=(1, 0), near_front_swing=5, far_front_swing=4,
                near_front_lift=5, far_front_lift=4, near_hind_swing=-5, far_hind_swing=-4, near_hind_lift=1, far_hind_lift=1, eye='bright', jaw=1),
    '회수': pose(tilt=1, body=(0, 1), head=(1, 2), tail=(0, 1), near_front_swing=3, far_front_swing=2, near_hind_swing=-2, far_hind_swing=-1,
                dust=[(29, 24), (31, 23), (8, 24)]),
    # 피격: 맞은 반대쪽으로 움찔 물러나며 몸을 웅크리고 눈을 질끈 감는다. 꼬리는 다리 사이로 말린다.
    '피격 1': pose(tilt=-1, head=(-2, 1), body=(-1, 1), tail=(2, 2), near_front_swing=-2, far_front_swing=-2, near_hind_swing=1, far_hind_swing=1, eye='shut'),
    '피격 2': pose(tilt=-1, head=(-1, 1), body=(-1, 1), tail=(1, 1), near_front_swing=-1, far_front_swing=-1, eye='shut'),
    # 처치: 다리가 풀려 주저앉고, 엎드려 앞발에 턱을 묻은 채 멎는다(시안 5 별도 그림).
    '처치 1': pose(body=(0, 4), head=(0, 6), tail=(0, 3), near_front_swing=2, far_front_swing=2, near_hind_swing=-1, far_hind_swing=-1, eye='shut'),
}
_dead = Image.open(os.path.join(HERE, 'fang_wolf_v5_dead.png')).convert('RGBA')
FRAMES['처치 2'] = Image.new('RGBA', (W + 16, H + 16), (0, 0, 0, 0))
FRAMES['처치 2'].paste(_dead, (8, 8), _dead)

CELL = 48
PIVOT = 6  # 게임은 칸 바닥에서 6px 위를 발 위치로 본다

def place(img, cell=CELL):
    """그림의 아래쪽 끝을 발 위치(바닥에서 PIVOT-1 위)에 맞추고 좌우 가운데에 놓는다."""
    out = Image.new('RGBA', (cell, cell), (0, 0, 0, 0))
    bb = img.getbbox()
    crop = img.crop(bb)
    x = (cell - crop.width) // 2
    y = cell - PIVOT - crop.height + 1
    out.paste(crop, (x, max(0, y)), crop)
    return out

def place_standing(img, cell=CELL):
    """서 있는 프레임: 기준 그림의 발 줄을 발 위치에 맞춘다(떠 있는 몸은 그대로 떠 있게)."""
    out = Image.new('RGBA', (cell, cell), (0, 0, 0, 0))
    ox = (cell - (W + 16)) // 2 - 1
    oy = cell - PIVOT - (GROUND_ROW + 8)
    out.paste(img, (ox, oy), img)
    return out

names = list(FRAMES)
cells = {}
for n in names:
    cells[n] = place_standing(FRAMES[n])

# 검토용 전체 시트
review = Image.new('RGBA', (CELL * len(names), CELL), (0, 0, 0, 0))
for i, n in enumerate(names):
    review.paste(cells[n], (i * CELL, 0))
review.save(os.path.join(HERE, 'fang_wolf_v5_motions.png'))

# 게임 9칸: 대기 2, 이동 2, 예고 2, 공격, 회수, 처치
game_order = ['대기 1', '대기 2', '이동 1', '이동 3', '예고 1', '예고 2', '공격', '회수', '처치 2']
game = Image.new('RGBA', (CELL * len(game_order), CELL), (0, 0, 0, 0))
for i, n in enumerate(game_order):
    game.paste(cells[n], (i * CELL, 0))
game.save(os.path.join(HERE, 'fang_wolf_v5_game.png'))

with open(os.path.join(HERE, 'fang_wolf_v5_motions.txt'), 'w', encoding='utf-8') as f:
    f.write('\n'.join(names))
for i, n in enumerate(names):
    cells[n].resize((CELL * 6, CELL * 6), Image.NEAREST).save(os.path.join(HERE, f'v5_frame_{i:02d}.png'))
print(len(names), 'frames')
