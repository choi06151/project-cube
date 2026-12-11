# 영역별 평균 밝기(Rec.709 휘도 0~255). 좌표는 1280x720 기준 구도 E.
import sys
from PIL import Image
L=lambda p:.2126*p[0]+.7152*p[1]+.0722*p[2]
def avg(im,b):
    c=list(im.crop(b).getdata()); return sum(map(L,c))/len(c)
R={'open grass (sun)':(700,180,860,260),'shade grass':(120,430,300,560),'tree trunk':(440,60,500,170),'shade soil':(340,170,420,230),'hero body':(615,345,660,378),'lantern warm':(1120,330,1200,380)}
for f in sys.argv[1:]:
    im=Image.open(f).convert('RGB'); print(f, ' | '.join(f'{k}={avg(im,b):.0f}' for k,b in R.items()))
