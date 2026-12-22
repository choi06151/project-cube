# 사막 무기 외관 2차(1차 desert.py 는 디렉터 반려): 초승달 쌍곡도·일식의 언월도 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python desert2.py
from facet import *
from icefield import Ax
GOLD,WOOD,SNOW,TEAL,LAVA,CRYS=PAL['gold'],PAL['wood'],PAL['snow'],PAL['desert'],PAL['volcano'],PAL['crystal']
STEEL=PAL['metal'][1:4]; BLACK=(INK,INK2,PAL['metal'][0]); RED=(LAVA[0],LAVA[0],LAVA[1])
def add(o,im): o.alpha_composite(outline(im))
def strip(im,X,P,Q,ramp,out=1):
    """P 와 Q 사이를 네모 면으로 채운다. 면마다 바깥(Q 쪽) 기울기로 한 색."""
    for i in range(len(P)-1):
        q=[np.array(X(*p)) for p in (P[i],P[i+1],Q[i+1],Q[i])]; e=q[2]-q[3]; m=np.array([e[1],-e[0]]); d=(q[2]+q[3]-q[0]-q[1])
        m=m if m@d>0 else -m; poly(im,[tuple(v) for v in q],tone(*(m*out),ramp))
def mix(P,Q,k): return [(a[0]+(b[0]-a[0])*k,a[1]+(b[1]-a[1])*k) for a,b in zip(P,Q)]
def blade(X,back,edge,face,spine,rim,ridge=.42,bevel=.78,groove=None):
    """등 → 능선 → 날 면 → 날선. back·edge 는 같은 개수의 점, 마지막 점이 칼끝."""
    b=new(); r=mix(back,edge,ridge); v=mix(back,edge,bevel)
    strip(b,X,r,back,spine); strip(b,X,r,v,face); strip(b,X,v,edge,rim)
    if groove:
        g=mix(back,edge,ridge-.10); h=mix(back,edge,ridge+.10)
        for i in range(len(g)-2): poly(b,[X(*p) for p in (g[i],g[i+1],h[i+1],h[i])],groove)
    return b
def crescent(im,c,R,W,a0,a1,ramp,n=8):
    P=[]; w=[]
    for i in range(n+1): u=i/n; a=math.radians(a0+(a1-a0)*u); P.append((c[0]+R*math.cos(a),c[1]+R*math.sin(a))); w.append(.3+W*math.sin(math.pi*u)**.8)
    band(im,P,w,two(ramp,ramp))
BACK=[(20,-3),(34,-1),(47,1),(56,0),(59,-7),(70,-11),(80,-19),(90,-31)]
EDGE=[(20,4),(33,8),(45,12),(56,14),(66,12),(76,5),(84,-6),(90,-31)]
def scim(o,p,q,sd,face=STEEL,spine=TEAL,rim=(STEEL[1],M3,M3),gem=TEAL,wrap=TEAL,spikes=False,groove=None,K=.88):
    X=Ax(p,q); f=lambda L:[(20+(t-20)*K,s*sd*(K+.06)) for t,s in L]
    if spikes:
        e=new()
        for t,s,l,h in ((28,1,8,4),(38,2,10,4.6)): spike(e,X(t,sd*s),X(t+7,sd*(s-l)),h,GOLD)
        add(o,e)
    add(o,blade(X,f(BACK),f(EDGE),face,spine,rim,groove=groove))
    h=new(); rod(h,X(0),X(18),2.8,WOOD,((.12,.32,wrap),(.52,.72,wrap))); add(o,h)
    g=new(); crescent(g,X(25),9.5,2.9,X.deg+92,X.deg+268,GOLD); add(o,g)            # 초승달 코등이
    d=new(); disc(d,X(16.5),3.3,gem); add(o,d); k=new(); spike(k,X(1),X(-8),3.4,GOLD); disc(k,X(0),3.2,GOLD); add(o,k)
def sciA():   # 만월: 교차한 두 자루의 날이 위에서 달 고리를 그린다
    o=new(); scim(o,(74,86),(17,23),-1); scim(o,(22,86),(79,23),1); return o
def sciB():   # 모래 발톱: 나란히 선 두 자루, 금 등에 모래바람 가시
    o=new(); [scim(o,p,q,1,spine=GOLD,spikes=True,K=.84) for p,q in (((12,74),(56,20)),((43,89),(87,35)))]; return o
def sciC():   # 해와 달: 금빛 날 한 자루, 청록 달빛 날 한 자루
    o=new(); scim(o,(74,86),(17,23),-1,TEAL,STEEL,(TEAL[2],M3,M3),groove=INK2); scim(o,(22,86),(79,23),1,GOLD,LAVA,(GOLD[2],M3,M3),LAVA,LAVA,groove=LAVA[0]); return o
Y=Ax((10,90),(74,20))
def pole(o,t1,ramp=WOOD,wrap=CRYS):
    h=new(); rod(h,Y(0),Y(t1),2.7,ramp,((.0,.08,GOLD),(.40,.45,GOLD),(.45,.68,wrap),(.68,.73,GOLD))); spike(h,Y(2),Y(-7),3.5,GOLD); add(o,h)
def eclipse(o,c,r,n=8,R=5,rot=12):
    for i in range(n): a=math.radians(i*360/n+rot); l=r+R+(3 if i%2 else 0); e=new(); spike(e,c,(c[0]+l*math.cos(a),c[1]+l*math.sin(a)),3.8,GOLD); add(o,e)
    d=new(); disc(d,c,r+2,(LAVA[1],LAVA[2],M3)); disc(d,c,r,(INK,INK,INK2)); add(o,d)
def crack(im,pts):
    for a,b in zip(pts,pts[1:]):
        line(im,Y(*a),Y(*b),LAVA[1])
        line(im,Y(a[0]+1.2,a[1]),Y(b[0]+1.2,b[1]),LAVA[2])
def collar(o,t):
    g=new(); rod(g,Y(t-3.5),Y(t+3.5),4.6,GOLD); add(o,g)
GB=[(50,-4),(60,-7),(70,-8),(78,-8),(86,-10),(93,-15),(99,-24)]
GE=[(50,5),(58,13),(68,19),(79,20),(89,14),(96,2),(99,-24)]
def hook(o,ramp=GOLD):
    e=new(); spike(e,Y(68,-4),Y(75,-23),5.4,ramp); spike(e,Y(58,-2),Y(59,-15),4,ramp); add(o,e)
def glaA():   # 일식 균열: 검은 큰 날에 붉은 균열, 금빛 날선, 목에 검은 해
    o=new(); pole(o,54); hook(o); b=blade(Y,GB,GE,BLACK,RED,(GOLD[1],GOLD[2],M3),ridge=.30)
    crack(b,((60,2),(68,8),(73,3),(82,7),(87,0),(93,-9))); add(o,b); eclipse(o,Y(51),6); return o
def glaB():   # 해를 문 언월도: 날 등이 둥글게 파이고 그 자리에 검은 해가 뜬다
    o=new(); pole(o,52,BLACK,LAVA)
    back=[(48,-4),(56,2),(66,8),(78,8),(87,1),(92,-10),(94,-27)]; edge=[(48,6),(56,16),(67,23),(81,23),(94,14),(100,-3),(94,-27)]
    add(o,blade(Y,back,edge,GOLD,BLACK,(GOLD[2],M3,M3),ridge=.36)); collar(o,49); eclipse(o,Y(73,-5),8,8,5); return o
def glaC():   # 코로나: 보랏빛 날선의 검은 날, 등에서 햇살 불꽃이 줄지어 솟는다
    o=new(); pole(o,54,BLACK,CRYS); e=new()
    for t,s,l,h in ((60,-3,17,5),(71,-5,19,5.4),(82,-7,14,4.6)): spike(e,Y(t,s),Y(t+9,s-l),h,LAVA)
    add(o,e); b=blade(Y,GB,GE,BLACK,GOLD,(CRYS[1],CRYS[1],CRYS[2]),ridge=.26); add(o,b)
    c=new(); crescent(c,Y(51),12,4,Y.deg+75,Y.deg+285,GOLD); add(o,c); d=new(); disc(d,Y(51),7.4,(LAVA[1],LAVA[2],M3)); disc(d,Y(51),5.4,(INK,INK,INK2)); add(o,d); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('scimitars2',(sciA,sciB,sciC)),('glaive2',(glaA,glaB,glaC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/desert2.png')
