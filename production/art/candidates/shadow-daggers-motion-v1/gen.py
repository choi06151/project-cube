# 그림자 쌍단검 기본 공격 모션 후보(오른쪽 방향): 잔상이 남는 초고속 난무 → 교차 찌르기. 실행: python gen.py
# 단검 그림·색은 ../shadow-daggers-v6/gen.py 의 blade/hilt 를 그대로 쓴다. 판정·시간은 PROVISIONAL(확정 아님).
import os, math, json
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
src=open(os.path.join(HERE,'..','shadow-daggers-v6','gen.py'),encoding='utf-8').read()
exec(src[:src.index('def layer(')].replace("HERE=os.path.dirname(os.path.abspath(__file__))",""))   # blade, hilt, 색, P
W,H,CX,CY=160,144,72,72
SQ=0.75
UNIT=1.65     # 그림 1단위당 화면 도트(아이콘 96px → 게임에서 약 52px)
KEY='b'

def outline(im,col=INK):
    s=im.copy().load(); p=im.load()
    for y in range(H):
        for x in range(W):
            if s[x,y][3]: continue
            if any(0<=x+i<W and 0<=y+j<H and s[x+i,y+j][3] for i,j in((1,0),(-1,0),(0,1),(0,-1))): p[x,y]=col
    return im

def dagger(ang,reach,ghost=False):
    a=math.radians(ang); ux,uy=math.cos(a),math.sin(a)
    px0,py0=CX+ux*reach, CY-uy*reach*SQ
    nx,ny=uy,-ux
    flip=-1 if (-nx+ny)>0 else 1
    im=Image.new('RGBA',(W,H),(0,0,0,0)); p=im.load()
    for y in range(H):
        for x in range(W):
            dx,dy=x-px0,py0-y
            t=(dx*ux+dy*uy)*UNIT+4; s=(dx*nx+dy*ny)*UNIT*flip
            col=hilt(KEY,t,s) or blade(KEY,t,s)
            if col:
                if ghost: col=C0 if col in (S1,S2,C0,C1,C2) else INK2
                p[x,y]=col
    return outline(im,INK2 if ghost else INK)

def arc(a0,a1,r0,r1,age):
    """a0→a1 로 쓸고 간 그림자 초승달. age 0 생성, 1·2 사라짐. 불투명 3단."""
    im=Image.new('RGBA',(W,H),(0,0,0,0)); p=im.load()
    span=a1-a0; start=(0.0,0.35,0.68)[age]
    for y in range(H):
        for x in range(W):
            dx,dy=x-CX,(CY-y)/SQ
            r=math.hypot(dx,dy); ang=math.degrees(math.atan2(dy,dx)); k=None
            for w in (-720,-360,0,360,720):
                q=(ang+w-a0)/span
                if 0<=q<=1: k=q; break
            if k is None or k<start: continue
            q=(k-start)/(1-start)
            th=(r1-r0)*(q**0.8)*(1,0.7,0.35)[age]
            if not (r1-th<=r<=r1): continue
            d=(r1-r)/max(th,1)
            if age==0: p[x,y]=S2 if d<0.25 else (S1 if d<0.5 else (C1 if d<0.75 else C0))
            elif age==1: p[x,y]=S1 if d<0.25 else (C1 if d<0.55 else C0)
            else: p[x,y]=C0 if d<0.6 else INK2
    return im

def cross(age):
    """교차 찌르기: 두 단검 앞으로 X 로 겹치는 그림자 쐐기."""
    im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    def wedge(pts,col): d.polygon([(CX+u,CY+v) for u,v in pts],fill=col)
    if age==0:
        wedge([(20,0),(52,-13),(92,0),(52,13)],C0); wedge([(34,0),(56,-8),(92,0),(56,8)],C1); wedge([(46,0),(60,-3),(92,0),(60,3)],S2)
        wedge([(60,-22),(84,-4),(74,-2)],INK2); wedge([(60,22),(84,4),(74,2)],INK2)
    elif age==1:
        wedge([(60,-8),(94,0),(60,8),(72,0)],C1); wedge([(72,-3),(94,0),(72,3)],S1)
    return im

A=lambda *a: ('arc',a)
X=lambda age: ('cross',(age,))
# (왼손 단검 각도, 거리, 오른손 단검 각도, 거리, ms, 궤적)
SEQ=[
 (150, 14, 210, 14, 90, None),                      # 뒤로 당긴 준비
 (100, 18, 215, 12, 30, None),                      # 1타 시작
 (30,  34, 220, 10, 40, A(110,-30,30,64,0)),        # 1타: 위→앞 쓸기
 (-40, 30, 215, 10, 50, A(110,-30,30,64,1)),
 (-40, 26, 120, 18, 30, None),                      # 2타 시작(반대손)
 (-30, 24, 20,  34, 40, A(-110,35,30,64,0)),        # 2타: 아래→위 쓸기
 (-30, 22, 55,  30, 50, A(-110,35,30,64,1)),
 (35,  26, -10, 26, 30, None),                      # 교차 준비
 (14,  44, -14, 44, 40, X(0)),                      # 3타: 교차 찌르기
 (12,  40, -12, 40, 70, X(1)),
 (20,  24, -20, 24, 90, None),                      # 복귀
 (40,  16, 215, 14, 100, None),
]
ALLOWED={INK,INK2,M0,S0,S1,S2,C0,C1,C2}
weapon=Image.new('RGBA',(W*len(SEQ),H)); fx=Image.new('RGBA',(W*len(SEQ),H)); full=[]
hist=[]
for i,(al,rl,ar,rr,ms,f) in enumerate(SEQ):
    left=dagger(al,rl); right=dagger(ar,rr)
    w=Image.new('RGBA',(W,H)); w.alpha_composite(left); w.alpha_composite(right)
    t=Image.new('RGBA',(W,H))
    for g in hist[-2:][::-1]:                       # 잔상: 앞 두 프레임의 단검을 어두운 보라로
        t.alpha_composite(g)
    if f: t.alpha_composite(arc(*f[1]) if f[0]=='arc' else cross(*f[1]))
    hist.append(Image.alpha_composite(dagger(al,rl,True),dagger(ar,rr,True)))
    weapon.paste(w,(W*i,0)); fx.paste(t,(W*i,0))
    both=t.copy(); both.alpha_composite(w); full.append((both,ms))
for im in (weapon,fx): assert {p for p in im.get_flattened_data() if p[3]}<=ALLOWED
weapon.save(f'{HERE}/WPN_ShadowDaggers_Attack_Right.png'); fx.save(f'{HERE}/VFX_ShadowDaggers_Slash_Right.png')
json.dump({'frame':[W,H],'pivot':[CX,CY],'ms':[s[4] for s in SEQ]},open(f'{HERE}/motion.json','w'))
print(len(SEQ),'frames',sum(s[4] for s in SEQ),'ms')

BG=(62,74,60,255)
sheet=Image.new('RGBA',(W*6,H*2),BG)
for i,(f,_) in enumerate(full): sheet.alpha_composite(f,(W*(i%6),H*(i//6)))
sheet.save(f'{HERE}/frames.png')
def at(t):
    a=0
    for f,ms in full:
        a+=ms
        if t<a: return f
    return full[-1][0]
total=sum(m for _,m in full)+400; gif=[]
for t in range(0,total,20):
    g=Image.new('RGBA',(W,H),BG); g.alpha_composite(at(t))
    gif.append(g.resize((W*4,H*4),Image.NEAREST).convert('RGB'))
gif[0].save(f'{HERE}/preview.gif',save_all=True,append_images=gif[1:],duration=20,loop=0)
