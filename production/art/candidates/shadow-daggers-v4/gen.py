# 그림자 쌍단검 아이콘 v4: v3 의 A(톱니 곡도)를 더 정교하게. 실행: python gen.py
# weapon-palette-v1 의 ink/metal/snow 색만 사용. 모양·크기는 PROVISIONAL(확정 아님).
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
S0,S1,S2=c('5b5f94'),c('a3a8d6'),c('f3efff')
N=64
P={ 'a': dict(L1=100,curve=9, tooth=8,  depth=3.8,base=4.4,gem=S1),
    'b': dict(L1=102,curve=14,tooth=7,  depth=3.8,base=4.2,gem=S1),
    'c': dict(L1=100,curve=10,tooth=6,  depth=3.6,base=4.8,gem=S0) }
L0=44
def outline(im):
    src=im.copy().load(); px=im.load()
    for y in range(N):
        for x in range(N):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<N and 0<=y+j<N and src[x+i,y+j][3]]
            if n: px[x,y]=INK
    return im

def blade(k,t,s):
    p=P[k]; L1=p['L1']
    if not (L0<=t<=L1): return None
    u=(t-L0)/(L1-L0)
    hl=p['base']*(1-u**1.25)+0.4
    shift=-(u**2)*p['curve']
    saw=0.0
    if 0.10<u<0.88:
        f=(t%p['tooth'])/p['tooth']
        saw=p['depth']*f**1.6*(1-u*0.45)
    hr=hl+saw
    if k=='c' and 0.10<u<0.8:                       # 날 앞쪽(빛)에도 잔 톱니
        hl+=1.2*(((t+2)%4)/4)
    d=s-shift
    if d<-hl or d>hr: return None
    col=M1 if d<0 else M0
    if d<=-hl+1.1: col=M2                           # 빛 받는 날선
    elif d>=hr-0.9: col=INK2                        # 그늘 날선
    if -hl+1.1<d<-0.5 and (t//2)%7==0: col=M2       # 면의 결
    if abs(d)<=0.6 and L0+7<t<L1-15: col=INK2       # 능선
    if d<=-hl+1.1 and t%9==0 and u>0.15: col=M3     # 날선 반짝임
    if t>=L1-4 and d<0: col=M3                      # 날끝
    return col

def hilt(k,t,s):
    # 코등이: 위로 굽은 긴 뿔 + 바깥쪽 작은 가시 한 쌍
    if abs(s)<=11:
        top=37+(s*s)/8.0
        if top-2.6<=t<=top+0.6: return M1 if s<0 else M0
        if k!='a' and 8<=abs(s)<=11 and top-8<=t<=top-3: return M0 if s>0 else M1
        if k=='c' and abs(s)<=11 and t<=top-3 and t>=top-6 and abs(s)>=9: return INK2
    # 보석
    r2=(t-38)**2+s*s
    if r2<=2.2: return P[k]['gem'] if r2>0.5 else S2
    if r2<=5.5: return INK2
    # 자루: 사선으로 감은 끈
    if 20<=t<=34 and abs(s)<=2.0:
        wrap=((t+int(s))//2)%2
        if wrap==0: return M1 if s<0 else M0
        return INK2
    if 34<t<=36 and abs(s)<=2: return M0
    # 고리 꼬리 + 가시
    r=(t-15)**2+s*s
    if r<=26:
        if r<=6: return None
        return M1 if (s<0 and t>15) or s<-2 else M0
    if 5<=t<=10 and abs(s)<=(t-4)*0.0+0.6: return M0
    return None

def icon(k):
    im=Image.new('RGBA',(N,N),(0,0,0,0)); px=im.load()
    for y in range(N):
        for x in range(N):
            Y=N-1-y
            for off in (-15,15):
                t=x+Y-12; s=(x-Y)-off
                col=hilt(k,t,s) or blade(k,t,s)
                if col: px[x,y]=col
    return outline(im)

ALLOWED={INK,INK2,M0,M1,M2,M3,S0,S1,S2}
for k,label in zip('abc','123'):
    im=icon(k)
    used={p for p in im.get_flattened_data() if p[3]}
    assert used<=ALLOWED and all(p[3] in (0,255) for p in im.get_flattened_data())
    im.save(f'{HERE}/WPN_ShadowDaggers_Icon_A{label}.png'); print('A'+label,len(used),'colors',im.getbbox())

out=Image.new('RGBA',(420*3,400+130),(52,50,60,255)); d=ImageDraw.Draw(out)
for i,L in enumerate('123'):
    s=Image.open(f'{HERE}/WPN_ShadowDaggers_Icon_A{L}.png'); x=i*420
    d.text((x+8,6),'A'+L,fill='white'); out.alpha_composite(s.resize((384,384),Image.NEAREST),(x+10,10))
    for j,bgc in enumerate(((44,52,40),(70,80,100),(90,86,84))):
        d.rectangle((x+10+j*130,400,x+10+j*130+120,400+120),fill=bgc+(255,))
        out.alpha_composite(s.resize((128,128),Image.NEAREST).crop((4,4,124,124)),(x+10+j*130,400))
    d.line((x,0,x,530),fill='black')
out.save(f'{HERE}/preview.png')
