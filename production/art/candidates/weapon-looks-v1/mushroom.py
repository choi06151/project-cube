# 버섯 무기 외관 후보: 균사 대낫·포자 마도서 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python mushroom.py
from facet import *
from icefield import Ax
from desert2 import add,blade
GOLD,WOOD,SNOW,CRYS,LAVA,MUSH=(PAL[k] for k in ('gold','wood','snow','crystal','volcano','mushroom'))
STEEL=PAL['metal'][1:4]; BLACK=(INK,INK2,PAL['metal'][0]); CREAM=(WOOD[2],PAL['metal'][2],M3); PLUM=(INK2,CRYS[0],CRYS[1]); RED=(LAVA[0],LAVA[1],LAVA[1])
Z=lambda a,b:(a,b)
def shroom(o,p,deg,r,ramp,stem=None,spot=M3):
    """각진 버섯. p 는 갓 밑 가운데, deg 는 갓이 향하는 방향."""
    X=Ax(p,(p[0]+math.cos(math.radians(deg)),p[1]+math.sin(math.radians(deg)))); h=r*.95
    if stem: s=new(); rod(s,X(-stem),X(1),max(1.6,r*.30),CREAM); add(o,s)
    c=new(); rim=[(-r*.12,-r),(h*.55,-r*.72),(h,-r*.22),(h,r*.25),(h*.55,r*.74),(-r*.12,r)]
    for a,b in zip(rim,rim[1:]): m=np.array(X((a[0]+b[0])/2,(a[1]+b[1])/2))-X(0); X.poly(c,[a,b,(h*.35,0)],tone(*m,ramp))
    X.poly(c,[rim[0],(h*.36,0),rim[-1]],ramp[1]); X.poly(c,[rim[0],(r*.14,0),rim[-1]],ramp[0])
    if spot and r>=6:
        for t,s,k in ((.62,-.36,.17),(.66,.22,.14),(.30,.62,.12)):
            q=X(h*t,r*s); poly(c,[(q[0]-r*k,q[1]-r*k),(q[0]+r*k,q[1]-r*k),(q[0]+r*k,q[1]+r*k),(q[0]-r*k,q[1]+r*k)],spot)
    add(o,c)
def spore(o,x,y,r=1.6): d=new(); disc(d,(x,y),r,MUSH); add(o,d)
S=Ax((22,92),(72,12))
def shaft(o,ramp=WOOD,wrap=MUSH,t1=94):
    h=new(); rod(h,S(0),S(t1),2.7,ramp,((.0,.05,GOLD),(.22,.26,GOLD),(.26,.42,wrap),(.42,.46,GOLD))); spike(h,S(2),S(-6),3.4,GOLD); add(o,h)
OUT=[(76,14),(62,4),(46,3),(30,8),(16,19),(5,41)]; IN=[(70,27),(58,20),(46,19),(34,23),(21,29),(5,41)]
def scyA():   # 독날 대낫: 검보라 큰 날에 독빛 날선, 목에 붉은 독버섯 무리
    o=new(); shaft(o); add(o,blade(Z,OUT,IN,BLACK,PLUM,(MUSH[1],MUSH[2],MUSH[2]),ridge=.40,bevel=.72))
    h=lambda t,l:(S(t)[0]+l,S(t)[1]-l*.35); shroom(o,h(74,8),-20,6.5,RED,7); shroom(o,h(56,7),-20,5,MUSH,6,None); shroom(o,(70,15),-62,11,RED); return o
def scyB():   # 버섯갓 대낫: 자루 끝이 커다란 독버섯이고 갓 밑에서 날이 뻗는다
    o=new(); shaft(o,CREAM,PLUM); a=[(x-2,y+9) for x,y in OUT]; b=[(x-2,y+9) for x,y in IN]
    add(o,blade(Z,a,b,STEEL,MUSH,(STEEL[2],M3,M3),ridge=.36)); shroom(o,(70,23),-58,19,(CRYS[0],CRYS[1],CRYS[1]),None,MUSH[2]); return o
def scyC():   # 균사 가시 대낫: 등에 균사 가시가 솟고 날에서 독이 떨어진다
    o=new(); e=new()
    for p,q,h in (((60,8),(66,-1),4),((45,7),(43,-1),4),((30,12),(20,1),4.4),((18,21),(6,14),4)): spike(e,p,q,h,CREAM)
    a=[(68,17)]+[(x,y+4) for x,y in OUT[1:]]; b=[(65,29)]+[(x,y+5) for x,y in IN[1:-1]]+[(5,45)]
    add(o,e); add(o,blade(Z,a,b,MUSH,BLACK,(MUSH[2],M3,M3),ridge=.44)); shaft(o,BLACK,CREAM)
    for t,s in ((60,1),(74,-1),(50,-1)): e=new(); spike(e,S(t),S(t+7,s*10),2.8,CREAM); add(o,e)
    for x,y in ((40,36),(26,43),(52,31)): spore(o,x,y,1.8)
    d=new(); disc(d,S(90),7,GOLD,(4,MUSH)); add(o,d); return o
class Book:
    """비스듬히 선 닫힌 책. (u,v): 앞표지 0..1."""
    def __init__(b,o,cov,org=(20,24),U=(48,-7),V=(9,58),T=(9,6)):
        b.o,b.U,b.V,b.T=(np.array(k,float) for k in (org,U,V,T)); F=b.at
        k=new(); poly(k,[F(0,0,1.25),F(1.03,0,1.25),F(1.03,1.03,1.25),F(0,1.03,1.25)],cov[0]); add(o,k)
        p=new(); poly(p,[F(.98,.02),F(.98,.02,1),F(.98,.98,1),F(.98,.98)],CREAM[1]); poly(p,[F(.03,.98),F(.98,.98),F(.98,.98,1),F(.03,.98,1)],WOOD[2])
        for t in (.3,.62): line(p,F(.98,.04,t),F(.98,.98,t),STEEL[0]); line(p,F(.05,.98,t),F(.98,.98,t),WOOD[1])
        add(o,p); c=new(); poly(c,[F(0,0),F(1,0),F(1,1),F(0,1)],cov[1]); poly(c,[F(0,0),F(1,0),F(.93,.06),F(.17,.06)],cov[2]); poly(c,[F(0,1),F(1,1),F(.93,.94),F(.17,.94)],cov[0]); poly(c,[F(0,0),F(.13,0),F(.13,1),F(0,1)],cov[0]); poly(c,[F(0,0),F(.05,0),F(.05,1),F(0,1)],cov[2]); add(o,c)
    def at(b,u,v,t=0): return tuple(b.o+b.U*u+b.V*v+b.T*t)
    def corners(b,o):
        F=b.at; g=new()
        for u,v,a,c in ((1,0,-1,1),(1,1,-1,-1)): poly(g,[F(u,v),F(u+a*.27,v),F(u,v+c*.23)],GOLD[2] if v==0 else GOLD[1])
        for v in (.16,.80): poly(g,[F(-.03,v),F(.15,v),F(.15,v+.07),F(-.03,v+.07)],GOLD[2])
        add(o,g)
def tomA():   # 독버섯 마도서: 보랏빛 표지 한가운데 큰 버섯 문장, 책 위로 버섯이 돋는다
    o=new()
    shroom(o,(38,14),-100,8,RED,9); shroom(o,(56,13),-78,6.5,MUSH,8,None)
    b=Book(o,PLUM); b.corners(o); d=new(); disc(d,b.at(.55,.5),14.5,GOLD,(11.5,BLACK)); add(o,d); q=b.at(.55,.53); shroom(o,q,-92,9,MUSH,8,M3); return o
def tomB():   # 펼친 마도서: 펼친 책 가운데서 큰 독버섯이 솟고 포자가 날린다
    o=new(); k=new(); poly(k,[(2,48),(46,58),(46,92),(2,80)],PLUM[1]); poly(k,[(94,48),(50,58),(50,92),(94,80)],PLUM[0]); poly(k,[(44,58),(52,58),(52,93),(44,93)],GOLD[1]); add(o,k)
    for s in (-1,1):
        p=new(); f=lambda x,y:(48+s*x,y); poly(p,[f(0,55),f(16,47),f(42,44),f(42,74),f(16,78),f(0,87)],CREAM[2] if s<0 else CREAM[1]); poly(p,[f(0,55),f(16,47),f(16,78),f(0,87)],CREAM[1] if s<0 else STEEL[0])
        for y in (52,58,64,70): line(p,f(21,y),f(37-(y%4)*2,y-2),CRYS[0] if y!=58 else MUSH[0])
        add(o,p)
    shroom(o,(48,37),-90,21,RED,30); shroom(o,(31,53),-110,7,MUSH,9,None); shroom(o,(66,53),-70,6,MUSH,9,None)
    for x,y,r in ((14,30,2.4),(21,17,1.7),(80,26,2.4),(74,11,1.7),(87,38,1.6)): spore(o,x,y,r)
    return o
def tomC():   # 눈 뜬 마도서: 버섯갓 무늬 붉은 표지에 독빛 눈, 균사 이빨
    o=new(); b=Book(o,RED); F=b.at; c=new()
    for u,v,r in ((.30,.17,3.6),(.72,.14,2.8),(.27,.80,3),(.60,.86,3.8),(.85,.70,2.4)): disc(c,F(u,v),r,CREAM)
    add(o,c); e=new()
    P=[F(.17,.5),F(.36,.31),F(.60,.27),F(.80,.33),F(.98,.48),F(.80,.66),F(.58,.71),F(.36,.68)]; poly(e,P,GOLD[1]); poly(e,P[:5],GOLD[2]); m=np.array(F(.575,.49)); poly(e,[tuple(m+(np.array(p)-m)*.78) for p in P],INK); poly(e,[tuple(m+(np.array(p)-m)*.70) for p in P],M3); disc(e,m,8,MUSH); poly(e,[m+(0,-7.5),m+(2.4,0),m+(0,7.5),m+(-2.4,0)],INK); put(e.load(),m[0]-3,m[1]-4,M3); add(o,e)
    b2=new()
    for i in range(4): spike(b2,F(1.02,.16+i*.2,.5),F(1.24,.20+i*.2,.6),2.8,CREAM)
    add(o,b2); shroom(o,(35,17),-105,6,MUSH,6,None); shroom(o,(49,15),-85,8,(CRYS[0],CRYS[1],CRYS[1]),7,MUSH[2]); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('scythe',(scyA,scyB,scyC)),('tome',(tomA,tomB,tomC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/mushroom.png')
