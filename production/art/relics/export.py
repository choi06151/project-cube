"""유물 아이콘과 효과 시트를 게임 자원으로 내보낸다. 실행: python export.py [--preview 폴더]"""
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', 'weapons', 'proto'))

import facet as fc  # noqa: E402
from PIL import Image  # noqa: E402

import effects  # noqa: E402
import icons  # noqa: E402

RESOURCES = os.path.normpath(os.path.join(HERE, '..', '..', '..', 'Assets', '03.Art', 'Resources'))
WIDTH = 2048


def check(name, im, most=16):
    colours = {c for _, c in im.getcolors(1 << 20) if c[3]}
    assert colours <= fc.ALLOWED, (name, colours - fc.ALLOWED)
    assert len(colours) <= most, (name, len(colours))


def pack(made):
    """그림마다 빈 곳을 잘라 선반에 채운다. 조각 좌표는 원점 기준(위가 +)."""
    pieces, art = [], []
    for a in made:
        rows = a['images']
        ox, oy = a.get('origin') or (rows[0][0].width // 2, rows[0][0].height // 2)
        out = []
        for row in rows:
            for im in row:
                box = im.getbbox()
                if box is None:
                    out.append(dict(i=-1, x=0, y=0))
                    continue
                check(a['name'], im)
                out.append(dict(i=len(pieces), x=box[0] - ox, y=oy - box[3]))
                pieces.append(im.crop(box))
        art.append(dict(name=a['name'], directions=len(rows), frames=len(rows[0]), fps=a['fps'], loop=a['loop'], ground=a['ground'], pieces=out))
    x = y = tall = 0
    at = {}
    for i in sorted(range(len(pieces)), key=lambda i: -pieces[i].height):
        w, h = pieces[i].size
        if x + w + 2 > WIDTH:
            x, y, tall = 0, y + tall + 2, 0
        at[i] = (x, y)
        x, tall = x + w + 2, max(tall, h)
    atlas = Image.new('RGBA', (WIDTH, y + tall))
    for i, p in at.items():
        atlas.paste(pieces[i], p)
    rects = [dict(x=at[i][0], y=atlas.height - at[i][1] - p.height, w=p.width, h=p.height) for i, p in enumerate(pieces)]
    return atlas, dict(rects=rects, arts=art)


def preview(made, drawn, folder):
    os.makedirs(folder, exist_ok=True)
    sheet = Image.new('RGBA', (6 * 200, 2 * 200), (70, 96, 70, 255))
    for i, im in enumerate(drawn.values()):
        sheet.alpha_composite(im.resize((160, 160), Image.NEAREST), (i % 6 * 200 + 20, i // 6 * 200 + 20))
        sheet.alpha_composite(im, (i % 6 * 200 + 2, i // 6 * 200 + 2))
    sheet.save(os.path.join(folder, 'icons.png'))
    rows = [(a['images'][0] if len(a['images']) == 1 else [r[0] for r in a['images']]) for a in made]
    board = Image.new('RGBA', (9 * 250, sum(min(320, r[0].height) for r in rows)), (70, 96, 70, 255))
    y = 0
    for row in rows:
        h = min(320, row[0].height)
        for i, im in enumerate(row):
            cut = im.crop(((im.width - 250) // 2, im.height - h, (im.width + 250) // 2, im.height)) if im.width >= 170 else im
            board.alpha_composite(cut, (i * 250, y))
        y += h
    board.save(os.path.join(folder, 'effects.png'))


def main():
    drawn = {name: icons.draw(name) for name in icons.ALL}
    for name, im in drawn.items():
        check(name, im)
        im.save(os.path.join(RESOURCES, 'Items', f'{name}.png'))
    made = effects.make()
    atlas, data = pack(made)
    folder = os.path.join(RESOURCES, 'Relics')
    os.makedirs(folder, exist_ok=True)
    atlas.save(os.path.join(folder, 'atlas.png'))
    with open(os.path.join(folder, 'effects.json'), 'w', encoding='utf-8') as handle:
        json.dump(data, handle, separators=(',', ':'))
    print('atlas', atlas.size, len(data['rects']))
    if '--preview' in sys.argv:
        preview(made, drawn, sys.argv[sys.argv.index('--preview') + 1])


if __name__ == '__main__':
    main()
