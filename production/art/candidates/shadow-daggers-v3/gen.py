# 그림자 쌍단검 아이콘 후보 v3: 검정·회색 강철, 톱니·가시·갈고리 날(디렉터 참고 이미지: 어둡고 뾰족한 장식 무기). 실행: python gen.py
# weapon-palette-v1 의 ink/metal/snow 색만 사용. 모양·크기는 PROVISIONAL(확정 아님).
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
S0,S1=c('5b5f94'),c('a3a8d6')
N=64

def outline(im):
    src=im.copy().load(); px=im.load()
    for y in range(N):
        for x in range(N):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<N and 0<=y+j<N and src[x+i,y+j][3]]
            if n: px[x,y]=INK
    return im

L0,L1=44,104
def edges(kind,t):
    """(왼쪽(빛) 반폭, 오른쪽(그늘) 반폭, 중심선 이동). 날 밖이면 None."""
    if not (L0<=t<=L1): return None
    u=(t-L0)/(L1-L0)
    if kind=='a':   # 톱니 곡도
        base=5.2*(1-u**1.3)+0.4
        shift=-(u**2)*9
        saw=0.0
        if 0.12<u<0.85: saw=3.0*((t%6)/6.0)*(1-u*0.6)
        return base, base+saw, shift
    if kind=='b':   # 가시 갈래(양쪽 갈고리 가시)
        base=4.2*(1-u**1.5)+0.4
        extra=0.0
        for tb in (62,76):
            if tb-9<=t<=tb: extra=max(extra,4.2*(t-(tb-9))/9)
        return base+extra, base+extra, 0.0
    base=4.0*(1-u**1.2)+0.4      # c 깃날: 그늘쪽에 깊은 홈 세 개 + 갈고리 끝
    cut=0.0
    for tb in (58,70,82):
        if tb-6<=t<=tb: cut=max(cut,2.6*(1-abs(t-(tb-3))/3))
    hook=(u**3)*2.0 if u>0.8 else 0
    return base+hook, max(0.4,base-cut)+hook, -hook*1.0

def blade(kind,t,s):
    e=edges(kind,t)
    if e is None: return None
    hl,hr,shift=e
    d=s-shift
    if d<-hl or d>hr: return None
    col=M1 if d<0 else M0
    if d<=-hl+1.2: col=M2
    elif d>=hr-1.0: col=INK2
    if abs(d)<=0.5 and L0+6<t<L1-14: col=INK2          # 가운데 홈
    if t>=L1-3 and d<0: col=M3
    return col

def hilt(kind,t,s):
    if kind=='a':   # 앞으로 굽은 뿔 코등이
        if abs(s)<=9:
            top=38+ (abs(s)**2)/9.0
            if top-2.5<=t<=top+0.5 or 36<=t<=39 and abs(s)<=3: return M1 if s<0 else M0
    elif kind=='b': # 높이 솟은 가시 날개
        if abs(s)<=9:
            top=37+abs(s)*1.0
            if top-3<=t<=top: return (M2 if abs(s)>8 else M1) if s<0 else M0
            if 36<=t<=40 and abs(s)<=3: return M1 if s<0 else M0
    else:           # 갈고리 코등이: 한쪽 날개만 길게
        if -9<=s<=7:
            top=38+(abs(s)**2)/7.0
            if top-2.5<=t<=top+0.5 or 36<=t<=39 and abs(s)<=3: return M1 if s<0 else M0
    if abs(t-38)<=1 and abs(s)<=1: return S1 if kind!='c' else S1
    if 20<=t<=35 and abs(s)<=2.0:
        ring=(t//3)%2
        if ring: return M1 if s<0 else M0
        return INK2
    if kind=='a' and (t-16)**2+s*s<=22:     # 고리 꼬리
        return None if (t-16)**2+s*s<=6 else (M1 if s<0 else M0)
    if kind=='b' and 10<=t<=19:             # 세 갈래 꼬리
        if abs(s)<=1 or (abs(s)>=3 and abs(s)<=4 and t>=13) : return M1 if s<0 else M0
    if kind=='c' and 12<=t<=19 and abs(s)<=(t-11)*0.35: return M0 if s>0 else M1
    return None

def icon(kind):
    im=Image.new('RGBA',(N,N),(0,0,0,0)); px=im.load()
    for y in range(N):
        for x in range(N):
            Y=N-1-y
            for off in (-15,15):
                t=x+Y-16; s=(x-Y)-off
                col=hilt(kind,t,s) or blade(kind,t,s)
                if col: px[x,y]=col
    return outline(im)

ALLOWED={INK,INK2,M0,M1,M2,M3,S0,S1}
for k,label in zip('abc','ABC'):
    im=icon(k)
    used={p for p in im.get_flattened_data() if p[3]}
    assert used<=ALLOWED and all(p[3] in (0,255) for p in im.get_flattened_data())
    im.save(f'{HERE}/WPN_ShadowDaggers_Icon_{label}.png'); print(label,len(used),'colors',im.getbbox())

out=Image.new('RGBA',(420*3,400+130),(52,50,60,255)); d=ImageDraw.Draw(out)
for i,L in enumerate('ABC'):
    s=Image.open(f'{HERE}/WPN_ShadowDaggers_Icon_{L}.png'); x=i*420
    d.text((x+8,6),L,fill='white'); out.alpha_composite(s.resize((384,384),Image.NEAREST),(x+10,10))
    for j,bgc in enumerate(((44,52,40),(70,80,100),(90,86,84))):
        d.rectangle((x+10+j*130,400,x+10+j*130+120,400+120),fill=bgc+(255,))
        out.alpha_composite(s.resize((128,128),Image.NEAREST).crop((4,4,124,124)),(x+10+j*130,400))
    d.line((x,0,x,530),fill='black')
out.save(f'{HERE}/preview.png')
