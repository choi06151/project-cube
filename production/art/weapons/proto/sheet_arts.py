"""쏘거나 깔아 두는 것의 그림을 한 장에 모은다(눈으로 확인용). 실행: python sheet_arts.py 저장할.png"""
import sys

from PIL import Image

from export import BUILD

CELL = 200
rows = []
for name, make in BUILD.items():
    for art in make().shot_arts:
        images = art['images'][0] if len(art['images']) == 1 else [r[0] for r in art['images']]
        rows.append([im.crop((im.size[0] // 2 - 100, im.size[1] // 2 - 130, im.size[0] // 2 + 100, im.size[1] // 2 + 70)) for im in images[:9]])
half = (len(rows) + 1) // 2
sheet = Image.new('RGBA', (CELL * 18, CELL * half), (62, 72, 62, 255))
for j, row in enumerate(rows):
    for i, im in enumerate(row):
        sheet.alpha_composite(im, ((i + 9 * (j // half)) * CELL, (j % half) * CELL))
sheet.convert('RGB').save(sys.argv[1])
