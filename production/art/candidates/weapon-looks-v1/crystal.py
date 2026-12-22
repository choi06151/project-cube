# 수정 무기 외관 후보: 공명 레이피어·프리즘 스태프 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python crystal.py
from facet import *
from icefield import Ax
from desert2 import add,strip,crescent
GOLD,WOOD,SNOW,CRYS,ICE,LAVA,GRASS,TEAL=(PAL[k] for k in ('gold','wood','snow','crystal','ice','volcano','grass','desert'))
STEEL=PAL['metal'][1:4]; BLACK=(INK,INK2,PAL['metal'][0]); RAIN=(LAVA[1],LAVA[2],GRASS[1],ICE[1],CRYS[1])
def gem(im,X,t0,t1,w,ramp,mid=.4,s0=0):
    """길쭉한 수정: 세로 네 칸 × 위아래로 나눈 단색 면."""
    m=t0+(t1-t0)*mid; ks=(-1,-.35,.4,1)
    for (t,sg) in ((t0,-1),(t1,1)):
        for a,b in zip(ks,ks[1:]):
            n=np.array(X.q)*(a+b)*1.2+np.array(X.d)*sg*.55; X.poly(im,[(t,s0),(m,s0+a*w),(m,s0+b*w)],tone(*n,ramp))
    line(im,X(m,s0-.35*w),X(t1-3,s0-.1*w),M3)
def needle(im,X,t0,t1,w,front,back):
    for s,r in ((-1,front),(1,back)): X.poly(im,[(t0,0),(t0,s*w),(t1-14,s*w*.8),(t1,0)],tone(*(np.array(X.q)*s),r))
    line(im,X(t1-8,0),X(t1-1,0),M3)
R=Ax((10,87),(88,9))
def grip(o,t1=22,ramp=BLACK,wrap=CRYS,pom=CRYS):
    h=new(); rod(h,R(0),R(t1),2.7,ramp,((.18,.32,wrap),(.48,.62,wrap),(.78,.92,wrap))); add(o,h)
    d=new(); disc(d,R(-1),4.4,GOLD,(1.9,pom)); add(o,d)
def bow(o,t=24,s=14):   # 손을 감싸는 금 고리
    g=new(); band(g,[R(t,3),R(t-3,s*.8),R(t-11,s),R(t-19,s*.75),R(0,2)],[1.7,2.2,2.2,1.9,1.3],two(GOLD,GOLD)); add(o,g)
def rapA():   # 수정 바늘: 통째로 깎은 보랏빛 수정 날, 금 컵과 손 고리
    o=new(); bow(o); b=new(); needle(b,R,26,111,3.3,(CRYS[1],CRYS[2],CRYS[2]),(CRYS[0],CRYS[1],CRYS[1])); add(o,b)
    for t,s,l in ((40,-1,1),(40,1,1)): e=new(); spike(e,R(28,s*3),R(43,s*10),3.4,CRYS); add(o,e)
    grip(o); g=new(); crescent(g,R(33),11,4,R.deg+105,R.deg+255,GOLD); add(o,g); d=new(); gem(d,R,18,33,4.6,CRYS,.5); add(o,d); return o
def rapB():   # 소리굽쇠: 두 갈래 은날 사이에서 수정 심이 울린다
    o=new(); bow(o); c=new(); gem(c,R,30,74,2.6,CRYS,.3); 
    for s in (-1,1):
        b=new(); f=[(27,0),(34,s*3.6),(94,s*2.2),(109,s*2.4)]; g=[(27,s*4),(34,s*7),(94,s*5.2),(109,s*2.4)]; strip(b,R,f,g,STEEL); add(o,b)
    add(o,c); 
    grip(o); g=new(); rod(g,R(25,-11),R(25,11),2.5,GOLD); [disc(g,R(25,s*11),3.2,GOLD) for s in (-1,1)]; add(o,g); d=new(); disc(d,R(25),4,CRYS); add(o,d); return o
def rapC():   # 수정 폭발: 코등이에서 수정 가시가 별처럼 터지고 은날에 번개 홈이 흐른다
    o=new()
    for a,l,h in ((-62,23,4.6),(-100,20,4.4),(-140,17,4),(62,23,4.6),(100,20,4.4),(140,17,4)):
        r=math.radians(R.deg+a); c=np.array(R(27)); e=new(); spike(e,c,c+l*np.array([math.cos(r),math.sin(r)]),h,CRYS); add(o,e)
    b=new(); needle(b,R,28,111,3.6,STEEL,(PAL['metal'][0],STEEL[0],STEEL[1])); p=[(34,-1.2),(46,1.4),(52,-1.4),(66,1.4),(72,-1.2),(88,.6)]
    for u,v in zip(p,p[1:]): line(b,R(*u),R(*v),CRYS[1]); line(b,R(u[0]+1,u[1]),R(v[0]+1,v[1]),CRYS[0])
    add(o,b); grip(o); d=new(); disc(d,R(27),6.6,GOLD,(3.6,CRYS)); add(o,d); return o
Y=Ax((9,90),(74,20))
def pole(o,t1,ramp=WOOD,wrap=CRYS):
    h=new(); rod(h,Y(0),Y(t1),2.8,ramp,((.0,.08,GOLD),(.44,.49,GOLD),(.49,.74,wrap),(.74,.79,GOLD))); spike(h,Y(2),Y(-7),3.5,GOLD); add(o,h)
def fork(o,t0,pts,w=(3.2,4,3.2,.4)):
    for s in (-1,1): g=new(); band(g,[Y(t,s*v) for t,v in pts],list(w),two(GOLD,GOLD)); add(o,g)
def staA():   # 삼각 프리즘: 자루 끝의 금테 삼각 수정에서 다섯 빛줄기가 갈라져 나온다
    o=new(); pole(o,60); c=np.array(Y(73)); v=[c+22*np.array([math.cos(math.radians(Y.deg+a)),math.sin(math.radians(Y.deg+a))]) for a in (0,120,-120)]
    for i,l in ((0,33),(4,30),(1,36),(3,33),(2,36)): a=math.radians(Y.deg+60+(i-2)*19); e=new(); k=RAIN[i]; q=next(g for g in (LAVA,GRASS,ICE,CRYS) if k in g); spike(e,c,c+l*np.array([math.cos(a),math.sin(a)]),6,(k,k,k) if i==1 else q); add(o,e)
    t=new(); k=lambda u:[tuple(c+(q-c)*u) for q in v]; a,b=k(1),k(.68)
    for x,y in ((0,1),(1,2),(2,0)): m=(v[x]+v[y])/2-c; poly(t,[a[x],a[y],b[y],b[x]],tone(*m,GOLD))
    poly(t,k(.72),INK); a=k(.58); m=tuple(c)
    for (x,y),q in (((2,0),SNOW[2]),((0,1),CRYS[1]),((1,2),CRYS[2])): poly(t,[a[x],a[y],m],q)
    add(o,t); d=new(); rod(d,Y(55),Y(62),4.6,GOLD); add(o,d); return o
def staB():   # 무지개 결정: 금 갈퀴가 쥔 큰 수정, 면마다 다른 빛
    o=new(); pole(o,54); X=Y; g=new(); m=78; w=14; ks=(-1,-.35,.4,1)
    up=(SNOW[2],ICE[1],CRYS[1]); lo=(LAVA[2],LAVA[1],CRYS[0])
    for a,b,p,q in zip(ks,ks[1:],up,lo): X.poly(g,[(101,0),(m,a*w),(m,b*w)],p); X.poly(g,[(54,0),(m,a*w),(m,b*w)],q)
    line(g,X(m,-.35*w),X(98,-.6),M3); add(o,g); fork(o,50,((50,1),(57,12),(70,18),(84,15))); d=new(); disc(d,Y(51),5,GOLD,(2.4,CRYS)); add(o,d); return o
def staC():   # 빛 고리: 금 고리 안의 보라 프리즘, 둘레에 다섯 빛깔 조각
    o=new(); pole(o,48,BLACK); c=np.array(Y(74))
    for i,k in enumerate((LAVA,(GOLD[0],LAVA[2],GOLD[2]),GRASS,ICE,CRYS)):
        a=math.radians(Y.deg-100+i*50); u=np.array([math.cos(a),math.sin(a)]); e=new(); spike(e,c+u*13,c+u*28,5.2,k); add(o,e)
    d=new(); px=d.load()
    for y in range(N):
        for x in range(N):
            q=np.array((x+.5,y+.5))-c; r=np.linalg.norm(q)
            if 13<r<=18: px[x,y]=tone(*(q if r>15.4 else -q),GOLD)
    add(o,d); g=new(); gem(g,Y,60,89,7.6,CRYS,.5); add(o,g); e=new(); rod(e,Y(49),Y(56),4.6,GOLD); add(o,e); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('rapier',(rapA,rapB,rapC)),('prism',(staA,staB,staC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/crystal.png')
