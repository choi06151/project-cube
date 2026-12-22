"""부유 무기 내보내기의 공통 부분: 겹치는 그림 모으기, 아틀라스 배치, motion.json 저장."""
import json
import os

from PIL import Image

WIDTH = 4096
DIRECTIONS = ('E', 'NE', 'N', 'NW', 'W', 'SW', 'S', 'SE')
CLIPS = ('Idle', 'Attack1', 'Attack2', 'Attack3', 'Special')


class Pieces:
    """같은 그림은 한 번만 담고 번호를 돌려준다."""

    def __init__(self):
        self.images = []
        self._keys = {}

    def add(self, image):
        key = (image.size, image.tobytes())
        if key not in self._keys:
            self._keys[key] = len(self.images)
            self.images.append(image)
        return self._keys[key]


def write_atlas(folder, images, max_height, motion, clips, clip_names=CLIPS, **extra):
    """키 큰 조각부터 선반에 채워 atlas.png 와 motion.json 을 쓰고 아틀라스 높이를 돌려준다."""
    # 게임은 (동작 이름, 방향)으로 찾는다. 하나라도 빠지면 공격이 멈추므로 내보내기 전에 확인한다.
    assert {(c['name'], c['direction']) for c in clips} == {(n, d) for n in clip_names for d in DIRECTIONS}
    x = y = row = 0
    place = {}
    for i in sorted(range(len(images)), key=lambda i: -images[i].size[1]):
        width, height = images[i].size
        if x + width + 2 > WIDTH:
            x, y, row = 0, y + row + 2, 0
        place[i] = (x, y)
        x += width + 2
        row = max(row, height)
    total = y + row
    assert total <= max_height, total
    os.makedirs(folder, exist_ok=True)
    atlas = Image.new('RGBA', (WIDTH, total))
    for i, at in place.items():
        atlas.paste(images[i], at)
    atlas.save(os.path.join(folder, 'atlas.png'))
    # Unity 의 조각 좌표는 왼쪽 아래가 원점이다.
    rects = [dict(x=place[i][0], y=total - place[i][1] - images[i].size[1], w=images[i].size[0], h=images[i].size[1])
             for i in range(len(images))]
    with open(os.path.join(folder, 'motion.json'), 'w', encoding='utf-8') as handle:
        json.dump(dict(motion=motion, rects=rects, clips=clips, **extra), handle, separators=(',', ':'))
    return total
