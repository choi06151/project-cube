"""공명 효과 시트를 게임 자원으로 내보낸다. 실행: python bake.py [--preview 그림.png]"""
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', 'relics'))

import export  # noqa: E402  (유물 시트와 같은 묶기·팔레트 검사를 쓴다. 이 줄이 무기 그림 도구 경로도 연다)
from PIL import Image  # noqa: E402

import sheets  # noqa: E402


def preview(made, path):
    cell = 330
    board = Image.new('RGBA', (cell * 9, cell * len(made)), (96, 74, 66, 255))
    for y, a in enumerate(made):
        for x, im in enumerate(a['images'][0][:9]):
            board.alpha_composite(im, (x * cell, y * cell))
    board.save(path)


def main():
    made = sheets.make()
    atlas, data = export.pack(made)
    folder = os.path.join(export.RESOURCES, 'Resonance')
    os.makedirs(folder, exist_ok=True)
    atlas.save(os.path.join(folder, 'atlas.png'))
    with open(os.path.join(folder, 'effects.json'), 'w', encoding='utf-8') as handle:
        json.dump(data, handle, separators=(',', ':'))
    print('atlas', atlas.size, len(data['rects']))
    if '--preview' in sys.argv:
        preview(made, sys.argv[sys.argv.index('--preview') + 1])


if __name__ == '__main__':
    main()
