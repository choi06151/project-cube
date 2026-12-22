# 호수 무기 외관 후보: 파도 작살·심해의 거대 닻 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python lake.py
import importlib.util
from facet import *
from icefield import Ax
_s=importlib.util.spec_from_file_location('scythe',os.path.join(HERE,'..','chain-scythes-v3','gen.py')); _m=importlib.util.module_from_spec(_s); _s.loader.exec_module(_m); chain=_m.chain
GOLD,WOOD,STEEL,SNOW,LAKE,CRYS=PAL['gold'],PAL['wood'],PAL['metal'][:3],PAL['snow'],PAL['lake'],PAL['crystal']
BRIGHT=PAL['metal'][1:4]; IRON=(INK2,PAL['metal'][0],PAL['metal'][1]); DEEP=(INK2,LAKE[0],LAKE[1]); FOAM=(LAKE[1],LAKE[2],PAL['ice'][2])
Y=Ax((8,89),(88,8))
def add(o,im): o.alpha_composite(outline(im))
def rope(o,P,w=1.7):
    """밧줄: 마디가 큼직하게 번갈아 보이는 끈."""
    e=new(); band(e,P,[w]*len(P),lambda k,n,u,left,s,ww:GOLD[2] if int(left/2.6)%2 else WOOD[2]); add(o,e)
def pole(o,t1,wrap=LAKE,ramp=WOOD):
    h=new(); rod(h,Y(2),Y(t1),2.7,ramp,((.0,.08,GOLD),(.30,.34,GOLD),(.34,.54,wrap),(.54,.58,GOLD))); add(o,h); d=new(); disc(d,Y(1),4,GOLD); add(o,d)
def half(im,X,pts,ramp):
    """축을 따라 좌우 대칭인 날: 위쪽 면과 아래쪽 면."""
    for s in (-1,1): X.poly(im,[(t,q*s) for t,q in pts],tone(*(X.q*s),ramp))
def curl(o,X,t,s,k,ramp=FOAM):
    """말려 올라가는 물마루."""
    e=new(); q=1 if s>0 else -1; P=[X(t+a*k,s+b*k*q) for a,b in ((-10,-3),(-2,5),(8,11),(17,14),(21,21),(15,26),(9,23))]
    band(e,P,[3.0*k,6.4*k,6.8*k,5.2*k,3.6*k,2.2*k,.3],lambda kk,n,u,left,ss,w:FOAM[2] if kk*q<-.45 else LAKE[2] if kk*q<.15 else LAKE[1] if kk*q<.6 else LAKE[0]); add(o,e)
def harA():   # 고래잡이 작살: 뒤로 젖혀진 미늘 두 쌍, 밧줄 고리
    o=new(); rope(o,[Y(34,3),Y(26,14),Y(36,24),Y(50,21),Y(55,10),Y(58,3)]); pole(o,70)
    for t,l,h in ((84,17,5.4),(97,13,4.8)):
        for s in (-1,1): e=new(); spike(e,Y(t,s*2),Y(t-l,s*(l*.92)),h,STEEL); add(o,e)
    b=new(); half(b,Y,[(66,0),(68,4),(96,3.6),(100,6),(116,0)],BRIGHT); add(o,b); c=new(); rod(c,Y(74),Y(92),1.3,LAKE); o.alpha_composite(c)
    d=new(); rod(d,Y(62),Y(70),5.4,GOLD); add(o,d); return o
def harB():   # 물마루 작살: 양옆에서 파도가 말려 오르고 가운데 날이 솟는다
    o=new(); pole(o,70); 
    for s in (-1,1): curl(o,Y,70,s*3,.98)
    b=new(); half(b,Y,[(66,0),(80,7.5),(116,0)],BRIGHT); add(o,b); c=new(); half(c,Y,[(74,0),(82,3.2),(101,0)],LAKE); o.alpha_composite(c)
    for s in (-1,1): e=new(); spike(e,Y(88,s*4),Y(80,s*13),3.8,STEEL); add(o,e)
    b=new(); half(b,Y,[(84,0),(84,6),(116,0)],BRIGHT); o.alpha_composite(b); d=new(); disc(d,Y(68),6.6,GOLD,(3.6,LAKE)); add(o,d); return o
def harC():   # 상어 이빨 작살: 상어 지느러미 날과 톱니 이빨
    o=new(); rope(o,[Y(32,3),Y(24,15),Y(36,22),Y(46,13),Y(50,3)]); pole(o,66)
    for t,s,tt,ss,h in ((72,-4,52,-24,8),(72,4,56,19,7)): e=new(); spike(e,Y(t,s),Y(tt,ss),h,DEEP); add(o,e)
    b=new(); half(b,Y,[(60,0),(68,9),(84,10),(116,0)],DEEP); add(o,b); c=new(); Y.poly(c,[(64,3),(84,4),(112,0),(84,9.5),(69,8.5)],SNOW[1]); o.alpha_composite(c)
    for i in range(5): t=78+i*7; w=10*(116-t)/32; w=min(w,10); e=new(); spike(e,Y(t,w-1.5),Y(t+3,w+4.5),3.0,(STEEL[2],M3,M3)); add(o,e)
    e=new(); disc(e,Y(82,-4.2),2.7,GOLD); line(e,Y(81,-4.2),Y(83.4,-4.2),INK); add(o,e); d=new(); rod(d,Y(59),Y(65),6,GOLD); add(o,d); return o
Z=Ax((33,14),(56,84))     # 닻: 위쪽 고리 → 아래쪽 갈고리
ARM=[(68,0),(66,14),(57,27),(43,35)]
def arms(o,ramp,core=None,W=(6.2,6.6,5.6,4.0),fl=STEEL,k=1.0):
    e=new(); P=[Z(t,-s) for t,s in ARM[::-1]]+[Z(t,s) for t,s in ARM[1:]]; w=list(W)
    band(e,P,w[::-1]+w[1:],two(ramp,ramp,core)); f=new()
    for s in (-1,1):
        a,b,c,m=(48,s*20),(24,s*39),(54,s*45*k),(45,s*34); n1=np.array(Z(*a))-np.array(Z(*c))
        Z.poly(f,[a,b,m],tone(*(-Z.q*s-Z.d*.4),fl)); Z.poly(f,[b,c,m],tone(*(Z.q*s-Z.d*.3),fl)); Z.poly(f,[a,m,c],tone(*(Z.d),fl))
    add(o,f); add(o,e)
def shank(o,ramp,w=4.8,stock=GOLD):
    e=new(); rod(e,Z(6),Z(70),w,ramp); add(o,e); s=new(); rod(s,Z(15,-20),Z(15,20),3.6,stock); add(o,s)
    for q in (-1,1): d=new(); disc(d,Z(15,q*21),4.2,GOLD); add(o,d)
    p=new(); half(p,Z,[(62,0),(68,9),(82,0)],stock); add(o,p)
def eye(o,ramp=GOLD):
    e=new(); c=Z(0); px=e.load()
    for y in range(N):
        for x in range(N):
            dx,dy=x+.5-c[0],y+.5-c[1]; d=math.hypot(dx,dy)
            if 4<=d<=8: px[x,y]=tone(dx,dy,ramp) if d>6 else tone(-dx,-dy,ramp)
    a=np.array(outline(e)); o.alpha_composite(Image.fromarray(a))
def ancA():   # 강철 거대 닻: 육중한 강철에 금 테, 푸른 보석과 사슬
    o=new(); o.alpha_composite(chain([(34,13),(52,-1),(70,8),(86,24)],9)); eye(o); arms(o,IRON); shank(o,STEEL); d=new(); disc(d,Z(62),8,GOLD,(4.8,LAKE)); add(o,d); return o
def ancB():   # 크라켄의 닻: 보라 촉수가 닻을 휘감는다
    o=new(); o.alpha_composite(chain([(34,13),(52,-1),(70,8),(86,24)],9)); eye(o); arms(o,IRON); shank(o,IRON)
    T=(CRYS[0],CRYS[0],CRYS[1]); 
    for t,w in ((52,4.4),(39,4.0),(27,3.6)): e=new(); band(e,[Z(t+5,-8),Z(t+3,-3),Z(t-3,4),Z(t-5,9)],[1.6,w,w,1.6],two(T,T)); px=e.load(); add(o,e); f=new(); [disc(f,Z(t+a,b),1.5,(CRYS[2],)*3) for a,b in ((3.4,-1.5),(-.6,3.6))]; o.alpha_composite(f)
    for s in (-1,1):
        P=[Z(66,s*4),Z(72,s*16),Z(68,s*29),Z(57,s*36),Z(60,s*44)] ; e=new(); band(e,P,[5,4.8,4,2.8,.4],two(T,T)); add(o,e); f=new(); [disc(f,Z(a,s*b),1.5,(CRYS[2],)*3) for a,b in ((71,12),(71,19),(68,26))]; o.alpha_composite(f)
    d=new(); disc(d,Z(64),9,T,(5,GOLD)); add(o,d); e=new(); line(e,Z(60.5),Z(67.5),INK); line(e,Z(60.5,.8),Z(67.5,.8),INK); o.alpha_composite(e); return o
def ancC():   # 심연의 닻: 남청 몸체 속으로 푸른빛이 흐르고 갈고리 날이 크다
    o=new(); o.alpha_composite(chain([(34,13),(52,-1),(70,8),(86,24)],9)); eye(o); arms(o,DEEP,LAKE[2],(6.6,7.2,6.2,4.2),FOAM,1.0); shank(o,DEEP,5.4); c=new(); rod(c,Z(22),Z(56),1.6,(LAKE[2],LAKE[2],PAL['ice'][2])); o.alpha_composite(c)
    d=new(); disc(d,Z(62),8,GOLD,(4.8,FOAM)); add(o,d); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('harpoon',(harA,harB,harC)),('anchor',(ancA,ancB,ancC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/lake.png')
