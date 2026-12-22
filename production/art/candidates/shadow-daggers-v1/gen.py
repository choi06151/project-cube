# 그림자 쌍단검 대기 그림 후보 3종(단검 한 자루, 45도, 48x48). 실행: python gen.py
# 쌍단검은 같은 그림을 두 자루로 쓴다. weapon-palette-v1 색만 사용. PROVISIONAL(확정 아님).
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
S0,S1,S2=map(c,('5b5f94','a3a8d6','f3efff'))   # 눈 계열 = 보랏빛 그림자 날
C0,C1,C2=map(c,('6a2fb0','b45cf0','f2c8ff'))   # 수정 계열 = 그림자 광채
W0,W1=map(c,('4a2c2a','7a4a33'))
G1,G2=map(c,('e0a83a','ffe27a'))

def outline(im):
    src=im.copy().load(); px=im.load(); w,h=im.size
    for y in range(h):
        for x in range(w):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<w and 0<=y+j<h and src[x+i,y+j][3]]
            if not n: continue
            px[x,y]=INK2 if all(i>0 or j>0 for i,j in n) else INK
    return im

def dagger(kind):
    im=Image.new('RGBA',(48,48),(0,0,0,0)); px=im.load()
    for y in range(48):
        for x in range(48):
            Y=47-y; t=x+Y; s=x-Y; col=None
            if kind=='a':   # 곧은 암살 단검: 짧고 좁은 날, 보랏빛 면, 금 눈 장식
                if 34<=t<=76:
                    hw=min(3.4,(77-t)*0.5)
                    if abs(s)<=hw:
                        col=S1 if s<0 else S0
                        if s<=-hw+1.2: col=S2
                        if s==0 and 40<t<70: col=M0
                if 29<=t<=34 and abs(s)<=6: col=M1 if s>0 else M2
                if 18<=t<=28 and abs(s)<=2: col=W1 if t%4<2 else W0
                if (t-15)**2+s*s<=12: col=G2 if s<0 else G1
            elif kind=='b': # 휜 단검(카람빗): 날이 한쪽으로 굽음, 수정빛 날끝
                if 32<=t<=70:
                    off=((t-32)**2)/120.0
                    hw=min(4.2,(71-t)*0.5)
                    d=s+off
                    if abs(d)<=hw:
                        col=M2 if d<0 else M1
                        if d<=-hw+1.2: col=M3
                        if t>60: col=C1 if d>0 else C2
                        if d>=hw-1.2 and t<=60: col=M0
                if 28<=t<=33 and abs(s)<=5: col=M1
                if 17<=t<=27 and abs(s)<=2: col=W1 if t%4<2 else W0
                if (abs(s)-0)**2+(t-14)**2<=10: col=C2 if s<0 else C1
                if (t-14)**2+s*s<=3: col=C0
            else:           # 넓은 쿠크리형: 날이 위로 갈수록 넓어지는 그림자 칼
                if 32<=t<=76:
                    u=(t-32)/44
                    hw=2.6+3.0*math.sin(math.pi*min(1,u*1.15))*(1-u*0.35)
                    hw=min(hw,(77-t)*0.6)
                    if abs(s)<=hw:
                        col=S1 if s<0 else S0
                        if s<=-hw+1.3: col=S2
                        elif s>=hw-1.3: col=C0
                        if s==0 and 36<t<66: col=C1
                if 29<=t<=33 and abs(s)<=4: col=M1
                if 17<=t<=28 and abs(s)<=2: col=W0 if t%4<2 else W1
                if (t-14)**2+s*s<=14: col=M2 if s<0 else M0
                if (t-14)**2+s*s<=3: col=G2
            if col: px[x,y]=col
    return outline(im)

ALLOWED={INK,INK2,M0,M1,M2,M3,S0,S1,S2,C0,C1,C2,W0,W1,G1,G2}
for k,label in zip('abc','ABC'):
    im=dagger(k)
    used={p for p in im.get_flattened_data() if p[3]}
    assert used<=ALLOWED and all(p[3] in (0,255) for p in im.get_flattened_data())
    im.save(f'{HERE}/WPN_ShadowDaggers_Idle_{label}.png'); print(label,len(used),'colors',im.getbbox())

bg=Image.open(os.path.join(HERE,'..','weapon-palette-v1','preview.png')).convert('RGBA')
out=Image.new('RGBA',(420*3,400+200*3),(52,50,60,255)); d=ImageDraw.Draw(out)
for i,L in enumerate('ABC'):
    s=Image.open(f'{HERE}/WPN_ShadowDaggers_Idle_{L}.png')
    x=i*420; d.text((x+8,6),L,fill='white')
    out.alpha_composite(s.resize((384,384),Image.NEAREST),(x+10,0))
    for j,(col,row) in enumerate(((2,0),(0,0),(1,1))):
        crop=bg.crop((col*320+5,row*200+20,col*320+145,row*200+87)).resize((420,200),Image.NEAREST)
        crop.alpha_composite(s.resize((120,120),Image.NEAREST),(90,40))
        crop.alpha_composite(s.transpose(Image.FLIP_LEFT_RIGHT).resize((120,120),Image.NEAREST),(210,40))
        out.paste(crop,(x,400+j*200))
    d.line((x,0,x,1000),fill='black')
out.save(f'{HERE}/preview.png')
