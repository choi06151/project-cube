"""runs16/의 16px 결과를 4배로 풀밭 바탕에 늘어놓은 검토 시트를 만든다. 플레이어 화면 크롭을 왼쪽에 둔다.
실행: python sheet16.py <접두어> <출력.png>"""
import glob
import os
import sys

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "../../../.."))
prefix, out = sys.argv[1], sys.argv[2]
names = sorted(n for n in os.listdir(os.path.join(HERE, "runs16"))
               if n.startswith(prefix) and "try" not in n and os.path.isdir(os.path.join(HERE, "runs16", n)))
shot = Image.open(os.path.join(ROOT, "production/evidence/20261212-hud-icons/hotbar-32.png")).convert("RGBA")
player = shot.crop((890, 440, 1010, 570))
cols, cell = 7, 96
rows = (len(names) + cols - 1) // cols
W, H = player.width + 30 + cols * cell, max(player.height + 20, rows * (cell + 16) + 10)
c = Image.new("RGBA", (W, H), (70, 90, 40, 255))
c.paste(player, (10, 10))
d = ImageDraw.Draw(c)
for i, n in enumerate(names):
    x, y = player.width + 25 + (i % cols) * cell, 10 + (i // cols) * (cell + 16)
    f = glob.glob(os.path.join(HERE, "runs16", n, "frame-*.png"))
    label = n.rsplit("-", 1)[-1] if "-" in n.split("-", 1)[1] else n.split("-", 1)[1]
    if f:
        c.alpha_composite(Image.open(f[0]).convert("RGBA").resize((64, 64), Image.NEAREST), (x + 16, y))
    else:
        label += " X"
    d.text((x + 16, y + 68), label, fill=(240, 240, 220, 255))
c.resize((W * 2, H * 2), Image.NEAREST).save(out)
print(len(names), "->", out)
