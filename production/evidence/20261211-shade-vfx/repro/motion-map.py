# 프레임 FROM..끝에서 첫 프레임 대비 바뀐 픽셀을 빨갛게 칠한 움직임 지도(어디가 움직였나).
import sys, glob
from PIL import Image, ImageChops
d, start = sys.argv[1], int(sys.argv[2])
fs = sorted(glob.glob(d + '/f*.png'))[start:]
base = Image.open(fs[0]).convert('RGB').resize((1280, 720), Image.NEAREST)
acc = Image.new('L', (1280, 720), 0)
for f in fs[1:]:
    im = Image.open(f).convert('RGB').resize((1280, 720), Image.NEAREST)
    acc = ImageChops.lighter(acc, ImageChops.difference(base, im).convert('L').point(lambda v: 255 if v > 18 else 0))
out = Image.composite(Image.new('RGB', (1280, 720), (255, 40, 40)), base.point(lambda v: v // 2), acc)
out.save(d + '-motion-map.png')
print('changed%', round(sum(1 for v in acc.getdata() if v) / (1280 * 720) * 100, 2))
