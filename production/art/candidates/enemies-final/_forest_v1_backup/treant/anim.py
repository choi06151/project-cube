"""나무 정령 모션 14칸과 게임용 9칸 시트."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
sys.path.insert(0, HERE)
from enemy_pixel import Rig, sheets, preview, gif, still
import draw

ORDER = ['far_root', 'far_arm', 'body', 'mid_root', 'near_root', 'near_arm']


def group_of(ch, x, y):
    return {'f': 'far_root', 'm': 'mid_root', 'k': 'near_root', 'q': 'far_arm', 'a': 'near_arm'}.get(ch, 'body')


LEGS = {'far_root': 96, 'mid_root': 98, 'near_root': 94}
ATTACH = {'far_root': 50, 'mid_root': 60, 'near_root': 70, 'far_arm': 46, 'near_arm': 72}


def rig(**kw):
    img, c, meta = draw.build(**kw)
    return Rig(img, c.grid, group_of, ORDER, LEGS, ATTACH, meta['ground'], 60, 22, draw.BARK[2])


CHIPS = [('body', 80, 60, draw.BARK[4]), ('body', 84, 56, draw.BARK[3]), ('body', 82, 66, draw.BARK[4]), ('body', 88, 62, draw.BARK[3]),
         ('body', 79, 50, draw.BARK[5])]
rest = rig()
FRAMES = {
    '대기 1': rest.pose(),
    '대기 2': rig(crown_dx=1).pose(body=(0, 1), near_arm=(0, 1), far_arm=(0, 1)),
    '이동 1': rest.pose(body=(1, -1), near_arm=(1, -1), far_arm=(1, -1), near_root_lift=5, near_root_swing=5, far_root_swing=-1),
    '이동 2': rest.pose(body=(1, 0), near_arm=(1, 0), far_arm=(1, 0)),
    '이동 3': rest.pose(body=(1, -1), near_arm=(1, -1), far_arm=(1, -1), far_root_lift=5, far_root_swing=5, mid_root_lift=3, mid_root_swing=3),
    '이동 4': rest.pose(),
    '예고 1': rig(arm='back').pose(tilt=-1),
    '예고 2': rig(arm='back', crown_dx=-1).pose(tilt=-2, near_root_swing=2),
    '공격': rig(arm='swing', crown_dx=1).pose(tilt=2, body=(2, 0), near_arm=(2, 0), far_arm=(2, 0), near_root_swing=3),
    '회수': rest.pose(tilt=1, near_arm=(1, 2)),
    '피격 1': rest.pose(body=(-2, 0), near_arm=(-2, 0), far_arm=(-2, 0), marks=CHIPS),
    '피격 2': rest.pose(body=(1, 0), near_arm=(1, 0), far_arm=(1, 0)),
    '처치 1': rig(glow='off', crown_dx=2).pose(tilt=10, body=(4, 0), near_arm=(5, 4), far_arm=(4, 2)),
    '처치 2': still(draw.build_logs()[0]),
}
# 뿌리 공격 예고(검토용 별도 칸): 다리를 박고 옹이 빛이 발밑으로
ROOT_TELL = rig(arm='ground', glow='feet').pose()

GAME = ['대기 1', '대기 2', '이동 1', '이동 3', '예고 1', '예고 2', '공격', '회수', '처치 2']
CELL = 136
names, cells = sheets(FRAMES, GAME, CELL, draw.GROUND, draw.W, HERE, 'treant')
preview(cells, names, os.path.join(HERE, 'motions_grid.png'), scale=2)
SEQ = [('대기 1', 600), ('대기 2', 600)] * 2 + [('이동 1', 220), ('이동 2', 220), ('이동 3', 220), ('이동 4', 220)] * 2 \
    + [('예고 1', 450), ('예고 2', 500), ('공격', 350), ('회수', 700), ('대기 1', 400),
       ('피격 1', 150), ('피격 2', 180), ('대기 1', 400), ('피격 1', 120), ('처치 1', 400), ('처치 2', 1600)]
gif(cells, names, SEQ, os.path.join(HERE, 'treant_sequence.gif'), scale=3)
ROOT_TELL.save(os.path.join(HERE, 'treant_root_telegraph.png'))
print(len(names))
