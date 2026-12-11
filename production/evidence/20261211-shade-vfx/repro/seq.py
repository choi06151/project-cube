# 연속 캡처 폴더 → 640x360 GIF, 프레임별 움직임(앞 프레임과 다른 픽셀 비율) 출력, 랜턴·풀 확대 띠 그림.
import sys, glob
from PIL import Image, ImageChops
d = sys.argv[1]
fs = sorted(glob.glob(d + '/f*.png'))
ims = [Image.open(f).convert('RGB').resize((1280, 720), Image.NEAREST) for f in fs]
ims[0].resize((640, 360)).save(d + '.gif', save_all=True, append_images=[i.resize((640, 360)) for i in ims[1:]], duration=150, loop=0)
def moved(a, b, box):
    df = ImageChops.difference(a.crop(box), b.crop(box)).convert('L').point(lambda v: 255 if v > 18 else 0)
    return sum(1 for v in df.getdata() if v) / ((box[2]-box[0])*(box[3]-box[1]))
G = (0, 380, 600, 600); LAMP = (1100, 220, 1280, 360)
print('frame grass% lamp%')
for i in range(1, len(ims)):
    print(i, f'{moved(ims[i-1], ims[i], G)*100:.2f}', f'{moved(ims[i-1], ims[i], LAMP)*100:.2f}')
if len(sys.argv) > 2:
    box = tuple(int(v) for v in sys.argv[2].split(','))
    w = box[2]-box[0]; h = box[3]-box[1]; picks = [int(v) for v in sys.argv[3].split(',')]
    s = Image.new('RGB', (w*3*len(picks)//2*1, h*3//2*1))
    s = Image.new('RGB', (int(w*1.5)*len(picks), int(h*1.5)))
    for k, p in enumerate(picks):
        s.paste(ims[p].crop(box).resize((int(w*1.5), int(h*1.5)), Image.NEAREST), (int(w*1.5)*k, 0))
    s.save(d + f'-strip-{box[0]}.png')
