"""큰뿔 사슴 모션 14칸과 게임용 9칸 시트."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
sys.path.insert(0, HERE)
from enemy_pixel import Rig, sheets, preview, gif
import draw

ORDER = ['far_hind', 'far_front', 'tail', 'body', 'near_hind', 'near_front', 'head']
DY = 3


def group_of(ch, x, y):
    if ch in ('h', 'r', 'a', 'q', 'c'):
        return 'head'
    if ch in ('b', 'w'):
        return 'body'
    if ch == 't':
        return 'tail'
    if ch == 'k':
        return 'near_hind'
    if ch == 'n':
        return 'near_front'
    return 'far_hind' if x < 26 else 'far_front'


LEGS = {'far_hind': 33 + DY, 'far_front': 33 + DY, 'near_hind': 29 + DY, 'near_front': 33 + DY}
ATTACH = {'head': 40, 'near_front': 35, 'far_front': 30, 'near_hind': 17, 'far_hind': 21, 'tail': 12}
GROUND = 56 + DY

rigs = {}
metas = {}
for mode in ('up', 'down'):
    img, c, meta = draw.build(mode)
    rigs[mode] = Rig(img, c.grid, group_of, ORDER, LEGS, ATTACH, GROUND, 26, 14, draw.COAT[1])
    metas[mode] = meta


def glow(mode):
    return [('head', x, y, draw.DEW_GLOW) for x, y in metas[mode]['tips']]


def petals(n):
    spots = [(30, 52), (44, 50), (52, 55), (22, 49), (38, 46), (58, 52), (26, 56), (48, 45)]
    return [('ground', x, y, draw.FLOWER) for x, y in spots[:n]]


up, down = rigs['up'].pose, rigs['down'].pose
FRAMES = {
    '대기 1': up(),
    '대기 2': up(head=(0, 1), tail=(0, -1)),
    '이동 1': up(body=(0, -1), head=(0, -1), near_front_lift=3, near_front_swing=3, far_hind_lift=2, far_hind_swing=2, near_hind_swing=-1),
    '이동 2': up(),
    '이동 3': up(body=(0, -1), head=(0, -1), far_front_lift=3, far_front_swing=3, near_hind_lift=2, near_hind_swing=2, far_hind_swing=-1),
    '이동 4': up(),
    '예고 1': down(tilt=1, near_hind_swing=-1),
    '예고 2': down(tilt=2, near_hind_swing=-2, far_hind_swing=-1, near_front_swing=1, marks=glow('down')),
    '공격': down(tilt=1, body=(1, -2), head=(2, -1), near_front_lift=6, far_front_lift=5, near_front_swing=4, far_front_swing=3,
                near_hind_swing=-5, far_hind_swing=-4, near_hind_lift=2, marks=glow('down')),
    '회수': down(tilt=4, head=(1, 3), near_hind_swing=-3, far_hind_swing=-2, near_front_swing=2),
    '피격 1': up(head=(-2, 1), body=(-1, 0), tail=(-1, 0), near_front_swing=-2, far_front_swing=-2),
    '피격 2': up(head=(-1, 0), near_front_swing=-1),
    '처치 1': down(tilt=6, head=(0, 4), near_front_swing=2, far_front_swing=2),
    '처치 2': down(body=(0, 12), head=(0, 14), tail=(0, 12), near_front_swing=4, far_front_swing=3, near_hind_swing=-4, far_hind_swing=-3),
}
# 처치 2: 뿔의 꽃잎이 흩날린다(바닥 쪽에 흰 점)
from PIL import Image
_p = FRAMES['처치 2'].load()
for x, y in [(30, 52), (44, 50), (54, 56), (20, 54), (40, 47), (60, 53), (26, 57), (50, 46)]:
    X, Y = x + 8, y + DY + 8
    if 0 <= X < FRAMES['처치 2'].width and 0 <= Y < FRAMES['처치 2'].height and _p[X, Y][3] == 0:
        _p[X, Y] = draw.FLOWER

GAME = ['대기 1', '대기 2', '이동 1', '이동 3', '예고 1', '예고 2', '공격', '회수', '처치 2']
CELL = 88
names, cells = sheets(FRAMES, GAME, CELL, GROUND, draw.W, HERE, 'antler_stag')
preview(cells, names, os.path.join(HERE, 'motions_grid.png'), scale=3)
SEQ = [('대기 1', 500), ('대기 2', 500)] * 2 + [('이동 1', 160), ('이동 2', 160), ('이동 3', 160), ('이동 4', 160)] * 3 \
    + [('대기 1', 300), ('예고 1', 350), ('예고 2', 450), ('공격', 300), ('회수', 700), ('대기 1', 400),
       ('피격 1', 140), ('피격 2', 180), ('대기 1', 400), ('피격 1', 120), ('처치 1', 300), ('처치 2', 1600)]
gif(cells, names, SEQ, os.path.join(HERE, 'antler_stag_sequence.gif'), scale=4)
print(len(names))
