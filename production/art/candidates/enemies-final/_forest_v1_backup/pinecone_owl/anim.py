"""솔방울 부엉이 모션 14칸과 게임용 9칸 시트. 뿌리 박힌 사수라 게임에서는 이동 칸을 쓰지 않는다(활공 칸은 검토용)."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.dirname(HERE))
sys.path.insert(0, HERE)
from PIL import Image
from enemy_pixel import Rig, sheets, preview, gif, PAD
import draw

ORDER = ['branch', 'owl', 'cone']


def group_of(ch, x, y):
    return {'g': 'branch', 'c': 'cone'}.get(ch, 'owl')


def rig(**kw):
    img, c, meta = draw.build(**kw)
    return Rig(img, c.grid, group_of, ORDER, {}, {}, meta['ground'], draw.CX, 10, draw.BARK[1])


def owl_only(**kw):
    """가지 없이 부엉이만(쓰러짐용)."""
    img, c, _ = draw.build(**kw)
    r = Rig(img, c.grid, group_of, ORDER, {}, {}, 42, draw.CX, 10, draw.BARK[1])
    return r.pose(hide=['branch'])


_branch_img = draw.build(branch_only=True)[0]
BRANCH = Image.new('RGBA', (_branch_img.width + PAD * 2, _branch_img.height + PAD * 2), (0, 0, 0, 0))
BRANCH.paste(_branch_img, (PAD, PAD), _branch_img)


def on_branch(img):
    """가지는 따로 그려 맨 뒤에 깐다(부엉이가 움직여도 가지에 구멍이 나지 않게)."""
    out = BRANCH.copy()
    out.alpha_composite(img)
    return out


class _R:
    def __init__(self, r):
        self.r = r

    def pose(self, **kw):
        kw.setdefault('hide', [])
        kw['hide'] = list(kw['hide']) + ['branch']
        return on_branch(self.r.pose(**kw))


_rig = rig


def rig(**kw):
    return _R(_rig(**kw))


base = rig()
FRAMES = {
    '대기 1': base.pose(),
    '대기 2': rig(eyes='half').pose(owl=(0, 1), cone=(0, 1)),
    '이동 1': rig(wings='open').pose(owl=(0, -3), cone=(0, -3)),
    '이동 2': rig().pose(owl=(0, -5), cone=(0, -5)),
    '이동 3': rig(wings='open').pose(owl=(0, -4), cone=(0, -4)),
    '이동 4': rig().pose(owl=(0, -2), cone=(0, -2)),
    '예고 1': rig(face='back').pose(),
    '예고 2': rig(eyes='wide').pose(owl=(0, -1), cone=(0, -1)),
    '공격': rig(eyes='wide').pose(cone=(0, 6)),
    '회수': rig(cone=False).pose(),
    '피격 1': rig(eyes='shut', wings='open').pose(owl=(-2, 0), cone=(-2, 0)),
    '피격 2': rig(eyes='shut').pose(owl=(1, 0), cone=(1, 0)),
    '처치 1': rig(eyes='shut', wings='open', cone=False).pose(owl=(3, 3)),
}
# 처치 2: 가지에서 굴러떨어져 옆으로 누운 채 멎는다. 깃털 몇 가닥이 흩어진다.
dead = BRANCH.copy()
bird = owl_only(eyes='shut', cone=False)
bird = bird.crop(bird.getbbox()).rotate(-90, expand=True)
dp = bird.load()
# X 눈(돌린 얼굴 위 감은 눈 자리를 X 로)
dead.alpha_composite(bird, (dead.width // 2 - bird.width // 2 + 4, PAD + 43 - bird.height))
fp = dead.load()
for x, y in ((14, 46), (20, 48), (24, 45), (12, 49)):
    if fp[x, y][3] == 0:
        fp[x, y] = draw.BARK[4]
FRAMES['처치 2'] = dead

GAME = ['대기 1', '대기 2', '이동 1', '이동 3', '예고 1', '예고 2', '공격', '회수', '처치 2']
CELL = 64
names, cells = sheets(FRAMES, GAME, CELL, 42, draw.W, HERE, 'pinecone_owl')
preview(cells, names, os.path.join(HERE, 'motions_grid.png'), scale=4)
SEQ = [('대기 1', 600), ('대기 2', 900)] * 2 + [('예고 1', 400), ('대기 1', 150), ('예고 2', 500), ('공격', 350), ('회수', 600), ('대기 1', 500),
       ('이동 1', 150), ('이동 2', 150), ('이동 3', 150), ('이동 4', 150), ('대기 1', 400),
       ('피격 1', 140), ('피격 2', 180), ('대기 1', 400), ('피격 1', 120), ('처치 1', 300), ('처치 2', 1600)]
gif(cells, names, SEQ, os.path.join(HERE, 'pinecone_owl_sequence.gif'), scale=5)
print(len(names))
