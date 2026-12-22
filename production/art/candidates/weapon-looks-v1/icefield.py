# 빙판 무기 외관 후보: 빙상 발도검·빙룡의 창 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python icefield.py
from facet import *
GOLD,WOOD,STEEL,SNOW,ICE,LAKE=PAL['gold'],PAL['wood'],PAL['metal'][:3],PAL['snow'],PAL['ice'],PAL['lake']
DARK=(INK,INK2,PAL['metal'][0]); DEEP=(LAKE[0],ICE[0],ICE[1])
class Ax:
    """t: 무기 길이 방향, s: 옆(+ 는 화면 아래·오른쪽)."""
    def __init__(a,p,q): a.o=np.array(p,float); d=np.array(q,float)-a.o; a.L=np.linalg.norm(d); a.d=d/a.L; a.q=np.array([-a.d[1],a.d[0]]); a.deg=math.degrees(math.atan2(a.d[1],a.d[0]))
    def __call__(a,t,s=0): return tuple(a.o+a.d*t+a.q*s)
    def poly(a,im,pts,c): poly(im,[a(*p) for p in pts],c)
def sword(im,X,t0,t1,bend,w,paint,tip=9):
    """등이 살짝 휜 외날. 휨은 네 마디 직선으로 꺾는다."""
    n=5; P=[]; W=[]
    for i in range(n+1): u=i/n; P.append(X(t0+(t1-tip-t0)*u,bend*(u*u))); W.append(w)
    P.append(X(t1,bend*1.28)); W.append(.3); band(im,P,W,paint)
def hilt(X,t0,t1,ramp,wrap,half=3.0):
    h=new(); n=4; rings=[((i+.55)/n,(i+.95)/n,wrap) for i in range(n)]; rod(h,X(t0),X(t1),half,ramp,rings); return h
def katana(core,edge,back,hamon):
    def paint(k,n,u,left,s,w):           # n: 화면 위쪽(등) 방향
        if left<9: return M3 if k<.2 else edge[2]
        if k<-.62: return M3 if light(*n)>-2 else edge[2]
        if k<-.05+(.34 if int(u*9)%2 else 0) and hamon: return edge[2] if int(u*9)%2==0 else edge[1]
        if k<.1: return edge[1]
        return core if k<.55 else back
    return paint
def katA():   # 빙하 장도: 짙은 남청 날에 각진 물결 날무늬, 금 코등이
    X=Ax((8,82),(91,17)); o=new(); b=new(); sword(b,X,28,106,-13,3.7,katana(ICE[0],ICE,LAKE[0],True))
    g=new(); rod(g,X(26,-7.5),X(26,7.5),2.3,GOLD)
    p=new(); disc(p,X(0),3.6,GOLD); return layers(b,hilt(X,0,26,DARK,ICE),g,p)
def katB():   # 발도 순간: 칼집에서 반쯤 뽑혀 나오며 냉기가 터진다
    X=Ax((8,69),(88,32)); o=new(); s=new()
    band(s,[X(44,0),X(62,-.5),X(80,-2),X(92,-5)],[6.0,5.8,5.4,4.2],two(DEEP[:3],(INK,LAKE[0],LAKE[0])))
    for t in (47,66,84): e=X(t,-.6-(t>70)*2); rod(s,X(t-2.2,-.6-(t>70)*2),X(t+2.2,-.6-(t>70)*2),6.6,GOLD)
    b=new(); sword(b,X,18,58,0,3.9,katana(ICE[1],ICE,ICE[0],True),2)
    k=new()
    for a,l,h in ((-150,22,4.2),(-118,30,5),(-84,24,4.4),(62,24,4.4),(96,29,5),(130,20,4.0)): c=X(43); spike(k,c,(c[0]+l*math.cos(math.radians(a)),c[1]+l*math.sin(math.radians(a))),h,ICE)
    g=new(); rod(g,X(16,-8),X(16,8),2.4,GOLD); p=new(); disc(p,X(-3),3.4,GOLD)
    o=outline(k); o.alpha_composite(layers(b,s,hilt(X,-3,15,DARK,SNOW),g,p)); return o
def katC():   # 서릿날: 등에 얼음 가시가 돋은 투명한 날, 눈꽃 코등이
    X=Ax((8,82),(91,17)); k=new()
    for t,l,h in ((42,14,5.2),(55,13,5),(68,11.5,4.6),(80,9,4)): u=(t-28)/69; spike(k,X(t,-13*u*u-1),X(t+13,-13*u*u-3-l),h,ICE)
    b=new(); sword(b,X,28,106,-13,3.9,katana(ICE[1],SNOW,ICE[0],False)); g=new(); star(g,X(27),12.5,5,6,math.radians(X.deg+30),SNOW); d=new(); disc(d,X(27),4.2,GOLD); p=new(); disc(p,X(0),3.6,GOLD)
    return layers(k,b,hilt(X,0,26,(LAKE[0],LAKE[1],ICE[1]),SNOW),g,d,p)
Y=Ax((8,89),(90,6))
def pole(ramp,t1=66):
    h=new(); rod(h,Y(2),Y(t1),2.7,ramp,((.0,.08,GOLD),(.30,.34,GOLD),(.34,.56,ICE),(.56,.60,GOLD))); spike(h,Y(3),Y(-6),3.4,GOLD); return h
def lance(im,t0,t1,w,front,back,mid=.32):
    m=t0+(t1-t0)*mid
    for s in (-1,1):
        r=front if s<0 else back; n=np.array(Y.q)*s
        Y.poly(im,[(t0,0),(m,s*w),(t1,0)],tone(*n,r)); Y.poly(im,[(t0,0),(t0,s*w*.42),(m,s*w)],tone(*(n-Y.d*1.2),r))
        a,b=Y(m,s*(w-1)),Y(t1-2,0)
        if s<0: line(im,a,b,M3)
def dragon(im,ramp,horn,t=60):
    """옆얼굴: 뒤로 뻗는 뿔, 벌린 위아래 턱, 눈."""
    h=new()
    for a,b,w in (((t-1,-8),(t-27,-17),4.4),((t-6,-3),(t-22,-8),3.0),((t-4,6),(t-19,13),3.4)): e=new(); spike(e,Y(*a),Y(*b),w,horn); h.alpha_composite(outline(e))
    j=new(); Y.poly(j,[(t-9,2),(t+4,3),(t+20,11),(t+13,14),(t-2,11)],ramp[0]); Y.poly(j,[(t+2,5),(t+20,11),(t+4,8)],ramp[1])
    u=new(); Y.poly(u,[(t-10,-6),(t-1,-11),(t+8,-9),(t+6,-2),(t-8,3)],ramp[1]); Y.poly(u,[(t-10,-6),(t-1,-11),(t+8,-9),(t+22,-12),(t+25,-8),(t+8,-5.5)],ramp[2]); Y.poly(u,[(t+6,-5.5),(t+25,-8),(t+20,-4),(t+5,1),(t-6,3)],ramp[0])
    f=new()
    for a in (12,18): spike(f,Y(t+a,-5),Y(t+a+1,1.5),1.9,(SNOW[1],M3,M3))
    spike(f,Y(t+15,10),Y(t+15,4.5),1.9,(SNOW[1],M3,M3))
    o=h; o.alpha_composite(layers(j,f,u)); px=o.load(); e=new(); Y.poly(e,[(t-2,-7.5),(t+6,-6.5),(t+5,-2.2),(t-1,-2.8)],INK); im.alpha_composite(o); im.alpha_composite(e); o=new()
    Y.poly(o,[(t+.2,-6.0),(t+5,-5.6),(t+3.6,-3.2),(t+.4,-3.6)],GOLD[2]); line(o,Y(t+3,-5.4),Y(t+2.6,-3.8),INK); line(o,Y(t+20,-9.5),Y(t+22,-9.2),INK)
    im.alpha_composite(o)
def spA():   # 용머리 창: 벌린 용의 입에서 얼음 창날이 뻗는다
    o=layers(pole(WOOD,58)); b=new(); lance(b,64,117,7,ICE,ICE,.30); o.alpha_composite(outline(b)); dragon(o,(LAKE[0],ICE[0],ICE[1]),GOLD,55); return o
def spB():   # 용이 감은 창: 긴 자루를 얼음 용이 휘감고 창날을 받친다
    o=layers(pole(DARK,74)); b=new(); lance(b,72,117,9.5,ICE,ICE,.34); P=[]; 
    c=new()
    for i,(t,s) in enumerate(((13,1),(25,1),(38,1),(52,1))):     # 자루 앞을 지나는 마디만 보인다
        e=new(); band(e,[Y(t-5,-6),Y(t-1,-3.2),Y(t+3,3.2),Y(t+7,6)],[1.2+i*.2,3.0+i*.45,3.0+i*.45,1.2+i*.2],two((LAKE[0],ICE[0],ICE[1]),(LAKE[0],LAKE[0],ICE[0]))); spike(e,Y(t-3,-4-i*.5),Y(t-8,-9.5-i*.8),2.6+i*.2,GOLD); c.alpha_composite(outline(e))
    o.alpha_composite(c); o.alpha_composite(outline(b)); g=new()
    for s in (-1,1): e=new(); spike(e,Y(73,s*2),Y(64,s*19),5,ICE); spike(e,Y(75,s*2),Y(80,s*17),4,GOLD); g.alpha_composite(outline(e))
    d=new(); disc(d,Y(73),6.2,GOLD,(3.4,LAKE)); o.alpha_composite(g); o.alpha_composite(outline(d)); return o
def spC():   # 빙룡 날개창: 날개처럼 펼친 창날받이와 큼직한 삼각 창날
    o=layers(pole(WOOD,66)); w=new()
    for s in (-1,1):
        for a,b,h in (((64,s*3),(46,s*25),4.6),((66,s*4),(60,s*29),5.0),((69,s*4),(77,s*27),5.0)): e=new(); spike(e,Y(*a),Y(*b),h,(LAKE[0],ICE[0],ICE[1])); w.alpha_composite(outline(e))
    o.alpha_composite(w); b=new(); lance(b,68,118,11,ICE,ICE,.30); o.alpha_composite(outline(b)); c=new(); lance(c,74,104,4.2,(LAKE[0],LAKE[1],LAKE[2]),LAKE,.3); 
    px=c.load()
    o.alpha_composite(c); d=new(); disc(d,Y(67),6.4,GOLD,(3.4,SNOW)); o.alpha_composite(outline(d)); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('katana',(katA,katB,katC)),('dragonspear',(spA,spB,spC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/icefield.png')
