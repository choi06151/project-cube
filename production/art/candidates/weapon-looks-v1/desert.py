# 사막 무기 외관 후보: 초승달 쌍곡도·일식의 언월도 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python desert.py
from facet import *
from icefield import Ax
GOLD,WOOD,STEEL,SNOW,TEAL,LAVA,CRYS=PAL['gold'],PAL['wood'],PAL['metal'][:3],PAL['snow'],PAL['desert'],PAL['volcano'],PAL['crystal']
BRIGHT=PAL['metal'][1:4]; BLACK=(INK,INK2,PAL['metal'][0])
def add(o,im): o.alpha_composite(outline(im))
def scim(o,p,q,sd,blade,back,L=70,bend=20,w=7.4,gem=TEAL,wrap=TEAL,core=None,notch=False):
    """배가 불룩한 외날 곡도. sd: 휘는 쪽(+1 = s 양의 쪽이 등)."""
    X=Ax(p,q); P=[]; W=[]; g=22; ws=(3.6,4.8,6.4,1.0*w,.92*w,.62*w,.3)
    for i,ww in enumerate(ws): u=i/(len(ws)-1); P.append(X(g+(L-g+14)*u,sd*bend*(u**2.1)-sd*5.5*math.sin(u*math.pi))); W.append(ww)
    def paint(k,n,u,left,s,ww):
        k=k if n@(X.q*sd)>0 else -k; m=n if k>0 else -n                 # k>0: 등
        if left<6: return M3
        if k<-.72 and ww>2.4: return M3 if light(*m)>-.5 else blade[2]
        if k<0: return tone(*m,blade)
        if core and k<.34 and ww>4: return core
        return tone(*m,back)
    b=new(); band(b,P,W,paint)
    if notch: e=new(); [spike(e,X(g+a,sd*c),X(g+a+7,sd*(c+9)),3.6,GOLD) for a,c in ((12,2),(20,4),(28,8))]; add(o,e)
    add(o,b); h=new(); rod(h,X(0),X(g-3),2.9,WOOD,((.25,.45,wrap),(.65,.85,wrap))); add(o,h)
    c=new(); band(c,[X(g+4,-9),X(g-1,-4),X(g-1,4),X(g+4,9)],[1.4,2.8,2.8,1.4],two(GOLD,GOLD)); add(o,c); d=new(); disc(d,X(-1),4.2,GOLD); disc(d,X(g-1),3.0,gem); add(o,d)
def sciA():   # 등을 맞댄 초승달: 두 곡도가 둥글게 마주 휘어 달 고리를 이룬다
    o=new(); scim(o,(74,88),(60,36),1,BRIGHT,TEAL,70,27,8.4); scim(o,(22,88),(36,36),-1,BRIGHT,TEAL,70,27,8.4); return o
def sciB():   # 황금 쌍곡도: 금 등에 청록 홈, 나란히 기울어진 두 자루
    o=new(); scim(o,(44,90),(80,30),-1,BRIGHT,GOLD,72,20,8.2,core=TEAL[1]); scim(o,(10,80),(46,20),-1,BRIGHT,GOLD,70,20,8.2,core=TEAL[1]); return o
def sciC():   # 모래바람 쌍곡도: 서로 반대로 돌며 맞물린 두 자루
    o=new(); rot=lambda p:(N-p[0],N-p[1]); a=((40,62),(36,8))
    scim(o,*[rot(p) for p in a],-1,BRIGHT,TEAL,49,27,8.4); scim(o,*a,-1,BRIGHT,TEAL,49,27,8.4); return o
Y=Ax((9,90),(76,22))
def pole(o,t1,ramp=WOOD,wrap=CRYS):
    h=new(); rod(h,Y(0),Y(t1),2.8,ramp,((.0,.08,GOLD),(.36,.40,GOLD),(.40,.62,wrap),(.62,.66,GOLD))); spike(h,Y(2),Y(-8),3.6,GOLD); add(o,h)
def moon(im,c,R,W,a0,a1,paint,n=9):
    P=[]; w=[]
    for i in range(n+1): u=i/n; a=math.radians(a0+(a1-a0)*u); P.append((c[0]+R*math.cos(a),c[1]+R*math.sin(a))); w.append(.3+W*math.sin(math.pi*u)**.7)
    band(im,P,w,paint)
def rays(o,c,r,l,h=4.6):
    for i in range(8): a=math.radians(i*45+22); e=new(); spike(e,c,(c[0]+(r+l)*math.cos(a),c[1]+(r+l)*math.sin(a)),h,GOLD); add(o,e)
def eclipse(o,c,r,rays=True,R=6):
    """일식: 검은 해와 그 둘레로 새어 나오는 빛."""
    if rays:
        for i in range(8): a=math.radians(i*45+12); e=new(); spike(e,c,(c[0]+(r+R+(3 if i%2 else 0))*math.cos(a),c[1]+(r+R+(3 if i%2 else 0))*math.sin(a)),4.4,GOLD); add(o,e)
    d=new(); disc(d,c,r+2.2,(LAVA[1],GOLD[2],M3)); disc(d,c,r,(INK,INK,INK2)); add(o,d)
def cut(c,edge,face,back):
    """바깥이 날인 초승달 색: 바깥 날선 → 면 → 안쪽 등."""
    def paint(k,n,u,left,s,w):
        out=n if n@np.array([1,1]) is not None else n
        k2=k; m=n
        if k2>.60: return edge[2] if light(*m)>-.3 else edge[1]
        if k2>-.15: return tone(*m,face)
        return tone(*(-m),back)
    return paint
def glaA():   # 일식 언월도: 검은 초승달 날에 금빛 테, 날이 품은 검은 해
    o=new(); pole(o,62); c=(58,40); rays(o,c,8.5,11)
    b=new(); moon(b,c,24.5,11.5,-160,70,cut(c,GOLD,BLACK,(LAVA[0],LAVA[0],LAVA[1]))); add(o,b); eclipse(o,c,8.5,False); return o
def glaB():   # 금환 언월도: 빛나는 금빛 초승달 큰 날, 목에 일식 문양
    o=new(); pole(o,58,BLACK,LAVA); X=Y; P=[X(52,2),X(64,7),X(77,8),X(89,3),X(98,-8),X(101,-21)]; W=[4,9,11,9,5,.3]
    for t,s,tt,ss,h in ((64,-1,59,-19,5),(76,-2,75,-18,4.8)): e=new(); spike(e,X(t,s),X(tt,ss),h,GOLD); add(o,e)
    def paint(k,n,u,left,s,w):
        if left<6: return M3
        if k<-.72: return M3 if light(*(-n))>-.3 else GOLD[2]
        if k<-.12: return tone(*(-n),GOLD)
        if k<.45: return INK2 if k>.1 else INK
        return tone(*n,(LAVA[0],LAVA[1],LAVA[2]))
    b=new(); band(b,P,W,paint); add(o,b); eclipse(o,X(53),7.5,True,5); return o
def glaC():   # 쌍월 언월도: 큰 검은 초승달과 반대편 작은 금빛 초승달
    o=new(); pole(o,60); c=(57,41); rays(o,c,8,9)
    e=new(); moon(e,c,18,7,80,220,cut(c,GOLD,GOLD,GOLD)); add(o,e)
    b=new(); moon(b,c,25,11,-145,52,cut(c,(CRYS[0],CRYS[1],CRYS[2]),BLACK,(GOLD[0],GOLD[1],GOLD[2]))); add(o,b); eclipse(o,c,8,False); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('scimitars',(sciA,sciB,sciC)),('glaive',(glaA,glaB,glaC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/desert.png')
