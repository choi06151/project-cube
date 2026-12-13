"""검토용: 게임 시트에서 몇 칸을 크게(초록 바탕)."""
import sys
from PIL import Image
path, out = sys.argv[1], sys.argv[2]
idx = [int(i) for i in sys.argv[3].split(',')] if len(sys.argv) > 3 else list(range(9))
sc = int(sys.argv[4]) if len(sys.argv) > 4 else 6
im = Image.open(path).convert('RGBA'); c = im.height
canvas = Image.new('RGBA', (len(idx) * c, c), (111, 154, 90, 255))
for k, i in enumerate(idx):
    f = im.crop((i * c, 0, i * c + c, c)); canvas.alpha_composite(f, (k * c, 0))
bb = canvas.getbbox()
canvas = canvas.resize((canvas.width * sc, canvas.height * sc), Image.NEAREST)
canvas.save(out)
