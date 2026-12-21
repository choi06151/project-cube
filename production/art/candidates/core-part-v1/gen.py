"""삼면 코어 파츠 외관 후보 A·B·C (초원 '바람 도약'). 색은 weapon-palette-v1 만 쓴다."""
import os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
def rgb(h): return (h >> 16, (h >> 8) & 255, h & 255, 255)
INK, DARK, MID, LIGHT, WHITE = rgb(0x1a1426), rgb(0x2f7a3a), rgb(0x5fbf4a), rgb(0xd4f58a), rgb(0xf4f1e4)
SIZE = 28

def canvas():
    return Image.new('RGBA', (SIZE, SIZE), (0, 0, 0, 0))

def outline(img):
    """군계 암색 1px 외곽선(오른쪽·아래는 먹색)."""
    src = img.copy()
    for x in range(SIZE):
        for y in range(SIZE):
            if src.getpixel((x, y))[3]:
                continue
            near = {(dx, dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))
                    if 0 <= x + dx < SIZE and 0 <= y + dy < SIZE and src.getpixel((x + dx, y + dy))[3]}
            if near:
                img.putpixel((x, y), DARK if (1, 0) in near or (0, 1) in near else INK)
    return img

def dots(img, pts, c):
    for p in pts:
        img.putpixel(p, c)

# A: 큐브에서 떼어 낸 면 조각 (두께 있는 판 + 소용돌이 문양)
def slab_top():
    im = canvas(); d = ImageDraw.Draw(im)
    d.polygon([(4, 12), (13, 17), (13, 20), (4, 15)], fill=MID)
    d.polygon([(14, 17), (23, 12), (23, 15), (14, 20)], fill=DARK)
    d.polygon([(13, 7), (14, 7), (23, 12), (14, 17), (13, 17), (4, 12)], fill=LIGHT)
    # 납작하게 누운 소용돌이
    dots(im, [(10, 12), (11, 11), (12, 10), (13, 10), (14, 10), (15, 10), (16, 11), (17, 12), (16, 13),
              (15, 14), (14, 14), (13, 14), (12, 13), (13, 12), (14, 12)], DARK)
    return outline(im)

def slab_side(right):
    im = canvas(); d = ImageDraw.Draw(im)
    d.polygon([(7, 6), (17, 11), (17, 22), (7, 17)], fill=MID)
    d.polygon([(18, 11), (20, 10), (20, 21), (18, 22)], fill=DARK)
    d.polygon([(7, 6), (9, 5), (20, 10), (18, 11)], fill=LIGHT)
    dots(im, [(10, 12), (11, 11), (12, 11), (13, 12), (14, 13), (14, 14), (13, 16), (12, 16), (11, 15), (11, 14), (12, 14)], LIGHT)
    im = outline(im)
    return im.transpose(Image.FLIP_LEFT_RIGHT) if right else im

# B: 떠 있는 결정과 조각
def crystal():
    im = canvas(); d = ImageDraw.Draw(im)
    d.polygon([(13, 5), (8, 13), (13, 13)], fill=LIGHT)
    d.polygon([(14, 5), (19, 13), (14, 13)], fill=MID)
    d.polygon([(8, 14), (13, 14), (13, 22)], fill=MID)
    d.polygon([(14, 14), (19, 14), (14, 22)], fill=DARK)
    dots(im, [(11, 10), (11, 11), (12, 9)], WHITE)
    im = outline(im)
    for cx, cy in ((4, 9), (23, 12), (21, 4)):
        dots(im, [(cx, cy - 1), (cx - 1, cy)], LIGHT)
        dots(im, [(cx, cy), (cx + 1, cy), (cx, cy + 1)], MID)
    return im

# C: 효과 상징물 (바람 깃털)
def feather():
    im = canvas(); d = ImageDraw.Draw(im)
    d.polygon([(9, 19), (8, 14), (11, 9), (16, 5), (21, 4), (20, 9), (17, 14), (13, 18)], fill=MID)
    d.polygon([(9, 19), (8, 14), (11, 9), (16, 5), (21, 4)], fill=LIGHT)
    d.line([(6, 22), (19, 6)], fill=WHITE)
    dots(im, [(15, 14), (16, 13), (13, 9), (12, 10)], (0, 0, 0, 0))
    im = outline(im)
    dots(im, [(2, 13), (3, 13), (4, 13), (3, 17), (4, 17), (5, 17), (18, 20), (19, 20), (20, 20)], WHITE)
    return im

GROUND, GROUND2 = (104, 150, 70, 255), (94, 138, 64, 255)
def font(n): return ImageFont.truetype('C:/Windows/Fonts/malgun.ttf', n)

def on_ground(sprite, scale):
    tile = Image.new('RGBA', (36, 36), GROUND)
    d = ImageDraw.Draw(tile)
    for x in range(36):
        for y in range(36):
            if ((x // 6) * 7 + (y // 6) * 13) % 5 == 0:
                tile.putpixel((x, y), GROUND2)
    shadow = Image.new('RGBA', tile.size, (0, 0, 0, 0))
    ImageDraw.Draw(shadow).ellipse([11, 28, 24, 32], fill=(20, 30, 20, 110))
    tile.alpha_composite(shadow)
    tile.alpha_composite(sprite, (4, 3))
    return tile.resize((36 * scale, 36 * scale), Image.NEAREST)

sheet = Image.new('RGBA', (960, 790), (38, 34, 48, 255))
d = ImageDraw.Draw(sheet)
rows = [('A. 면 조각 (추천)', [(slab_top(), '윗면·기동'), (slab_side(False), '왼면·스킬'), (slab_side(True), '오른면·운명')]),
        ('B. 떠 있는 결정', [(crystal(), '면 구분 없음')]),
        ('C. 효과 상징물 (바람 깃털)', [(feather(), '바람 도약')])]
y = 16
for title, items in rows:
    d.text((20, y), title, font=font(24), fill=WHITE)
    x = 20
    for sprite, name in items:
        sheet.alpha_composite(on_ground(sprite, 5), (x, y + 38))
        d.text((x, y + 222), name, font=font(16), fill=(200, 196, 214, 255))
        x += 196
    # 오른쪽: 게임 화면에 가까운 작은 크기
    d.text((660, y + 40), '작게 (2배)', font=font(16), fill=(200, 196, 214, 255))
    for i, (sprite, _) in enumerate(items):
        sheet.alpha_composite(on_ground(sprite, 2), (660 + i * 84, y + 70))
    y += 262
sheet.save(os.path.join(HERE, 'compare.png'))
