# 그림자 쌍단검 아이콘 후보 v2: 날카로운 단검 두 자루가 나란히 붙은 64x64 한 장. 실행: python gen.py
# weapon-palette-v1 색만 사용. 모양·크기는 PROVISIONAL(확정 아님).
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
S0,S1,S2=map(c,('5b5f94','a3a8d6','f3efff'))
C0,C1,C2=map(c,('6a2fb0','b45cf0','f2c8ff'))
G1,G2=map(c,('e0a83a','ffe27a'))
N=64

def outline(im):
    src=im.copy().load(); px=im.load()
    for y in range(N):
        for x in range(N):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<N and 0<=y+j<N and src[x+i,y+j][3]]
            if n: px[x,y]=INK2 if all(i>0 or j>0 for i,j in n) else INK
    return im

def blade(kind,t,s):
    """t: 자루→날끝 거리(약 26..110), s: 가로(음수=빛 받는 좌상단). 색 또는 None."""
    L0,L1=46,106
    if not (L0<=t<=L1): return None
    u=(t-L0)/(L1-L0)
    if kind=='a':      # 곧고 긴 침 단검: 서서히 좁아져 바늘 끝
        hw=5.2*(1-u)**0.8+0.3; sc=0.0
        if t>L1-2: hw=0
        d=s
    elif kind=='b':    # 휜 날: 날끝이 앞으로 쏠리는 날카로운 곡도
        d=s+ (u**2)*13
        hw=5.0*(1-u**1.4)+0.2
        if t>L1-1: hw=0
    else:              # 양날 마름모 단검: 중간이 넓고 양끝이 뾰족
        hw=min(6.4*math.sin(math.pi*min(1,(u+0.08)/1.0)),(L1-t)*0.7)
        d=s
    if abs(d)>hw: return None
    if kind=='c':
        col=S1 if d<0 else S0
        if d<=-hw+1.4: col=S2
        elif d>=hw-1.3: col=C0
        if abs(d)<=0.6 and L0+8<t<L1-12: col=C1
        if t>L1-9 and d<0: col=S2
        return col
    col=M2 if d<0 else M1
    if d<=-hw+1.3: col=M3
    elif d>=hw-1.2: col=M0
    if abs(d)<=0.5 and L0+8<t<L1-14: col=M0 if kind=='a' else C1   # 홈(피 홈)
    if t>L1-10 and d<0: col=M3
    if kind=='b' and t>L1-14 and d>0: col=C1 if d<hw-1.2 else M0
    return col

def hilt(kind,t,s):
    # 날카로운 코등이: 양끝이 위로 휜 날개
    if 41<=t<=45:
        wing=9-abs(s)*0.0
        if abs(s)<=9:
            up=(abs(s)>5)
            if t>=44-(1 if up else 0)+(1 if abs(s)>7 else 0): return G2 if s<0 else G1
            return G1 if s<0 else M0 if kind!='c' else C0
    if 26<=t<=39 and abs(s)<=2.2:     # 감은 자루
        base=(t//3)%2
        if kind=='c': return (C1 if s<0 else C0) if base else INK2
        return (M1 if s<0 else M0) if base else INK2
    if (t-22)**2+s*s<=13:             # 고리 꼬리
        if (t-22)**2+s*s<=4.5: return None
        return G2 if s<0 else G1
    return None

def icon(kind):
    im=Image.new('RGBA',(N,N),(0,0,0,0)); px=im.load()
    for y in range(N):
        for x in range(N):
            Y=N-1-y
            for off,front in ((-13,False),(13,True)):
                t=x+Y-12; s=(x-Y)-off
                col=hilt(kind,t,s) or blade(kind,t,s)
                if col: px[x,y]=col
    return outline(im)

ALLOWED={INK,INK2,M0,M1,M2,M3,S0,S1,S2,C0,C1,C2,G1,G2}
for k,label in zip('abc','ABC'):
    im=icon(k)
    used={p for p in im.get_flattened_data() if p[3]}
    assert used<=ALLOWED and all(p[3] in (0,255) for p in im.get_flattened_data())
    im.save(f'{HERE}/WPN_ShadowDaggers_Icon_{label}.png'); print(label,len(used),'colors',im.getbbox())

out=Image.new('RGBA',(420*3,400+130),(52,50,60,255)); d=ImageDraw.Draw(out)
for i,L in enumerate('ABC'):
    s=Image.open(f'{HERE}/WPN_ShadowDaggers_Icon_{L}.png'); x=i*420
    d.text((x+8,6),L,fill='white'); out.alpha_composite(s.resize((384,384),Image.NEAREST),(x+10,10))
    for j,bgc in enumerate(((44,52,40),(70,80,100),(40,28,30))):
        d.rectangle((x+10+j*130,400,x+10+j*130+120,400+120),fill=bgc+(255,))
        out.alpha_composite(s.resize((128,128),Image.NEAREST).crop((4,4,124,124)),(x+10+j*130,400))
    d.line((x,0,x,530),fill='black')
out.save(f'{HERE}/preview.png')
