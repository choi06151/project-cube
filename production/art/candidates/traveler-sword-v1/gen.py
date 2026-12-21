# 여행자의 직검 & 버클러 후보 3종. 실행: python gen.py (이 폴더에 PNG 생성)
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a'))
G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))

def outline(im):
    src=im.copy().load(); px=im.load(); w,h=im.size
    for y in range(h):
        for x in range(w):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<w and 0<=y+j<h and src[x+i,y+j][3]]
            if not n: continue
            # 몸이 오른쪽/아래에만 있으면 빛 받는 좌상단 가장자리
            px[x,y]=INK2 if all(i>0 or j>0 for i,j in n) else INK
    return im

def sword(kind):
    """45도 검. t=칼 길이 방향, s=가로 방향(음수=좌상단, 빛 받는 면)."""
    im=Image.new('RGBA',(48,48),(0,0,0,0)); px=im.load()
    for y in range(48):
        for x in range(48):
            Y=47-y; t=x+Y; s=x-Y; col=None
            if kind=='a':   # 정석 기사검
                if 30<=t<=85:
                    hw=min(5,(86-t)*0.6)
                    if abs(s)<=hw:
                        col=M2 if s<0 else M1
                        if -1<=s<=0 and t<76: col=M0 if s==0 else M3
                        elif s<=-hw+1.2: col=M3
                if 16<=t<=28 and abs(s)<=2: col=W2 if s<0 and t%4<2 else (W1 if t%4<2 else W0)
                if 27<=t<=33 and abs(s)<=11:
                    col=G1 if t>=30 else G0
                    if t>=32 and s<3: col=G2
                if (t-13)**2+s*s<=18: col=G2 if s<-1 else (G1 if t>=12 else G0)
            elif kind=='b': # 넓은 잎날
                if 31<=t<=83:
                    u=(t-31)/52
                    base=5.0+2.6*math.sin(math.pi*max(0,min(1,(u-0.15)/0.7)))
                    hw=min(base,(84-t)*0.55)
                    if abs(s)<=hw:
                        col=M2 if s<0 else M1
                        if s<=-hw+1.5: col=M3
                        elif s>=hw-1.5: col=M0
                        if s==0 and 37<t<68: col=M0
                if 17<=t<=28 and abs(s)<=2: col=W2 if s<0 and t%6<3 else (W1 if s<=0 or t%6<3 else W0)
                if 26<=t<=33 and abs(s)<=8-abs(t-30)*0.6: col=M1 if s>0 else M2
                if (t-30)**2+s*s<=6: col=G2 if s<0 else G1
                if (t-13)**2+s*s<=20: col=M2 if s<0 else M0
            else:           # 가늘고 긴 검 + 앞으로 굽은 코등이
                if 30<=t<=86:
                    hw=min(3,(89-t)*0.45)
                    if abs(s)<=hw:
                        col=M3 if s<0 else (M1 if s>0 else M2)
                if 30<=t<=36 and abs(s)<=2: col=W1
                if 16<=t<=27 and abs(s)<=2: col=W1 if t%4<2 else W0
                bend=27+ (s*s)/11.0
                if abs(s)<=10 and bend-1<=t<=bend+3:
                    col=G1 if s>0 else G2
                    if t<bend+0.5: col=G0
                if (abs(s)-10)**2+(t-37)**2<=7: col=G2 if s<0 else G1
                if (t-13)**2+s*s<=14: col=G1 if s<0 else G0
                if (t-13)**2+s*s<=2: col=M3
            if col: px[x,y]=col
    return outline(im)

def buckler(kind):
    im=Image.new('RGBA',(32,32),(0,0,0,0)); px=im.load()
    cx=cy=15.5
    for y in range(32):
        for x in range(32):
            dx,dy=x-cx,y-cy; r=math.hypot(dx,dy)
            lit=(-dx-dy)/(r*1.414) if r else 0   # +1 = 좌상단
            col=None
            if kind=='a':   # 둥근 나무 + 쇠테 + 쇠 배꼽
                if r<=11.3:
                    if r>8.6: col=M3 if lit>0.75 else (M2 if lit>0.2 else (M1 if lit>-0.55 else M0))
                    elif r>7.6: col=W0
                    else:
                        col=W2 if dx+dy<-5 else (W0 if dx+dy>6 else W1)
                        if x in (11,20): col=W0
                    if r<=3.6: col=M3 if (dx<0 and dy<0 and r<2.6) else (M2 if dx+dy<0 else M1 if dx+dy<3 else M0)
                    if 3.6<r<=4.7: col=M0
            elif kind=='b': # 강철 원반 + 금테
                if r<=11.3:
                    if r>9.2: col=G2 if lit>0.55 else (G1 if lit>-0.35 else G0)
                    elif r>8.2: col=M0
                    else: col=M2 if dx+dy<-4 else (M0 if dx+dy>7 else M1)
                    if r<=5.6 and (abs(dx)<1.2 or abs(dy)<1.2): col=G1 if dx+dy<1 else G0
                    if r<=2.6: col=G2 if dx+dy<0 else G1
                    if -7.5<dx+dy<-6 and abs(dx-dy)<6 : col=M3
            else:           # 방패꼴(아래가 뾰족) + 금 띠
                hw = 9.5 if y<=15 else 9.5-(y-15)**2/11.0
                if 5<=y<=27 and abs(dx)<=hw:
                    edge = y<=6 or abs(dx)>hw-2
                    if edge: col=M3 if (y<=6 and dx<3) or dx<-4 else (M2 if dx<0 else M0 if y>18 else M1)
                    else:
                        col=W2 if dx<0 else W1
                        if y>20: col=W1 if dx<0 else W0
                    if not edge and abs(dy+2+abs(dx)*0.7)<=1.6: col=G2 if dx<0 else G1
            if col: px[x,y]=col
    return outline(im)

ALLOWED={INK,INK2,M0,M1,M2,M3,W0,W1,W2,G0,G1,G2}
for k,label in zip('abc','ABC'):
    for name,im in (('sword',sword(k)),('buckler',buckler(k))):
        used={p for p in im.get_flattened_data() if p[3]}
        assert used<=ALLOWED and all(p[3] in (0,255) for p in im.get_flattened_data())
        im.save(f'{HERE}/WPN_TravelerSword_{name.title()}_Idle_{label}.png')
        print(label,name,len(used),'colors',im.getbbox())

# 미리보기: 8배 확대 + 실제 배경(군계 3곳) 위 3배
bg=Image.open(os.path.join(HERE,'..','weapon-palette-v1','preview.png')).convert('RGBA')
out=Image.new('RGBA',(420*3,400+200*3),(52,50,60,255)); d=ImageDraw.Draw(out)
for i,L in enumerate('ABC'):
    s=Image.open(f'{HERE}/WPN_TravelerSword_Sword_Idle_{L}.png'); b=Image.open(f'{HERE}/WPN_TravelerSword_Buckler_Idle_{L}.png')
    x=i*420; d.text((x+8,6),L,fill='white')
    big=s.resize((384,384),Image.NEAREST); out.alpha_composite(big,(x+10,0))
    sm=b.resize((160,160),Image.NEAREST); out.alpha_composite(sm,(x+250,230))
    for j,(col,row) in enumerate(((2,0),(0,0),(1,1))):   # snow, grass, volcano
        crop=bg.crop((col*320+5,row*200+20,col*320+145,row*200+87)).resize((420,200),Image.NEAREST)
        crop.alpha_composite(s.resize((144,144),Image.NEAREST),(150,25))
        crop.alpha_composite(b.resize((96,96),Image.NEAREST),(70,75))
        out.paste(crop,(x,400+j*200))
    d.line((x,0,x,1000),fill='black')
out.save(f'{HERE}/preview.png')
