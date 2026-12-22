# 그림자 쌍단검의 단검 한 자루 그림(blade/hilt)과 아이콘(X 로 교차한 두 자루). 후보 shadow-daggers-v6 에서 옮겼다. 이제 여기가 원본이다.
# weapon-palette-v1 의 ink / snow(어두운 두 단계) / crystal 보라만 사용. 모양·크기·색 배분은 PROVISIONAL(확정 아님).
import os
from PIL import Image, ImageDraw
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0=c('4a4f66')
S0,S1,S2=c('5b5f94'),c('a3a8d6'),c('f3efff')
C0,C1,C2=c('6a2fb0'),c('b45cf0'),c('f2c8ff')
N=96; K=1.5; PX=1/K
P={ 'a': dict(L1=92,curve=9, tooth=8,depth=3.8,base=4.4,gem=C1),
    'b': dict(L1=94,curve=14,tooth=7,depth=3.8,base=4.2,gem=C1),
    'c': dict(L1=92,curve=10,tooth=6,depth=3.6,base=4.8,gem=C2) }
L0=40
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
    if k=='c' and 0.10<u<0.8: hl+=1.2*(((t+2)%4)/4)
    d=s-shift
    if d<-hl or d>hr: return None
    col=S0 if d<0 else INK2                          # 빛 면 남보라 / 그늘 면 먹빛
    if u>0.55 and d<-1: col=S0
    if d<=-hl+PX*1.2: col=S1                         # 빛 받는 날선
    elif d>=hr-PX*1.4: col=C0                        # 그늘 날선: 보랏빛 번짐
    elif d>=hr-PX*3.0 and (t%p['tooth'])<2: col=C0  # 톱니 사이 보랏빛
    if -hl+PX*1.2<d<-0.4 and (int(t*1.5)//2)%6==0: col=S1
    if abs(d)<=PX*1.1 and L0+7<t<L1-14: col=INK    # 능선
    elif 0<d<=PX*2.2 and L0+7<t<L1-14: col=C0       # 능선 옆 그림자 빛
    if d<=-hl+PX*1.2 and int(t)%10==0 and u>0.15: col=S2   # 날선 반짝임
    if t>=L1-3.5 and d<0: col=S2                     # 날끝
    return col

def hilt(k,t,s):
    gem=P[k]['gem']
    if abs(s)<=7.5:
        top=37+(s*s)/22.0
        if top-2.2<=t<=top+0.4: return M0 if s<0 else INK2
        if top-2.2<=t<=top-1.2 and s<0: return S0
    r2=(t-38)**2+s*s
    if r2<=1.8: return C2 if r2<0.6 else gem
    if r2<=6.5: return INK
    if 20<=t<=35 and abs(s)<=2.2:
        wrap=((t+int(s))//2)%2
        if wrap==0: return M0 if s<0 else INK2
        return INK
    if 35<t<=37 and abs(s)<=2.2: return M0
    r=(t-15)**2+s*s
    if r<=28:
        if r<=7: return C0 if (t-15)**2+s*s<=2 else None
        return S0 if (s<0 and t>15) or s<-2.5 else INK2
    if 5<=t<=10 and abs(s)<=0.7: return INK2
    return None


def _layer(mirror):
    im=Image.new('RGBA',(N,N),(0,0,0,0)); px=im.load()
    for y in range(N):
        for x in range(N):
            Y=N-1-y; X=(N-1-x) if mirror else x
            t=(X+Y)/K-12; s=(X-Y)/K
            col=hilt('b',t,s) or blade('b',t,s)
            if col: px[x,y]=col
    return outline(im)

def make_icon():
    """X 로 교차한 두 자루(96x96). 왼쪽 위로 향하는 자루는 오른쪽 자루의 거울상이다."""
    back=_layer(True); back.alpha_composite(_layer(False)); return back
