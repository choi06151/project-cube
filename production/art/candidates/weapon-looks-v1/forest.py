# 숲 무기 외관 후보: 가시 덩굴채찍·달빛 장궁 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python forest.py
from facet import *
GOLD,WOOD,STEEL,SNOW=PAL['gold'],PAL['wood'],PAL['metal'][:3],PAL['snow']
FOREST,GRASS,CRYS,RED=PAL['forest'],PAL['grass'],PAL['crystal'],PAL['volcano']
# ---------- 채찍: 손잡이(왼쪽 아래)에서 올라가 안으로 말려 드는 덩굴 ----------
H0,H1=(13,86),(27,63)
def coil(turns=1.45,o=(53,41),R=33,r=5,n=9):
    a0=math.radians(146); P=[]; k=int(turns*n)
    for i in range(k+1):
        u=i/k; a=a0+u*turns*2*math.pi; q=R+(r-R)*u; P.append((o[0]+q*math.cos(a),o[1]+q*math.sin(a)*.98))
    return [H1]+P
def width(P,a,b): n=len(P)-1; return [a+(b-a)*(i/n) for i in range(n+1)]
def outward(P,i,o=(53,41)):
    a=np.array(P[i],float); b=np.array(P[i+1],float); d=(b-a)/np.linalg.norm(b-a); n=np.array([d[1],-d[0]])
    if n@((a+b)/2-np.array(o))<0: n=-n
    return (a+b)/2,d,n
def thorns(P,W,ramp,idx,ln=9,lean=5):
    k=new()
    for i in idx:
        m,d,n=outward(P,i); w=(W[i]+W[i+1])/2; f=.45+.55*w/W[0]; spike(k,tuple(m+n*w*.4),tuple(m+n*(w+ln*f)+d*lean*f),3.4*f+.6,ramp)
    return k
def leaf(im,o,ang,L,ramp):
    a=math.radians(ang); d=np.array([math.cos(a),math.sin(a)]); m=np.array([-d[1],d[0]]); o=np.array(o,float)
    for s in (1,-1): poly(im,[tuple(o),tuple(o+d*L*.45+m*s*L*.30),tuple(o+d*L)],tone(*(m*s),ramp))
def grip(ramp,wrap):
    h=new(); rod(h,H0,H1,3.5,ramp,((.25,.42,wrap),(.6,.77,wrap))); disc(h,H0,4.2,GOLD); disc(h,H1,4.8,GOLD); return h
def whipA():   # 가시 덩굴: 굵은 초록 줄기 + 금빛 가시 + 잎
    P=coil(); W=width(P,4.6,1.4); b=new(); band(b,P,W,two(FOREST,FOREST)); lf=new()
    leaf(lf,P[2],205,15,GRASS); leaf(lf,P[5],-55,15,GRASS); leaf(lf,P[8],75,14,GRASS)
    return layers(thorns(P,W,GOLD,range(1,len(P)-2)),b,lf,grip(WOOD,FOREST))
def whipB():   # 장미 채찍: 짙은 가시나무 끝에 붉은 꽃
    P=coil(1.25,r=11); W=width(P,4.4,2.0); b=new(); band(b,P,W,two(WOOD,WOOD,FOREST[1])); f=new(); o=(52,42)
    star(f,o,13,8,5,math.radians(-90),RED); c=new(); star(c,o,7.5,4.6,5,math.radians(-54),RED); d=new(); disc(d,o,2.6,GOLD)
    lf=new(); leaf(lf,P[3],215,15,GRASS); leaf(lf,P[6],-20,15,GRASS)
    return layers(thorns(P,W,RED,range(1,len(P)-3),8),b,lf,f,c,d,grip(WOOD,RED))
def whipC():   # 잎날 채찍: 덩굴 심에 잎 모양 칼날이 마디마다 꿰였다
    P=coil(1.4,n=8); W=width(P,2.0,1.0); b=new(); band(b,P,W,two(FOREST,FOREST)); o=layers(b); n=len(P)
    for i in range(n-2,0,-1):
        m,d,_=outward(P,i); f=1-.62*i/n; e=new(); L=10.5*f; h=7.6*f; q=np.array([-d[1],d[0]])
        for s in (1,-1): poly(e,[tuple(m-d*L*.8),tuple(m-d*L*.2+q*s*h),tuple(m+d*L)],tone(*(q*s),STEEL))
        line(e,tuple(m-d*L*.5),tuple(m+d*L*.4),FOREST[1]); o.alpha_composite(outline(e))
    o.alpha_composite(layers(grip(WOOD,FOREST))); return o
# ---------- 달빛 장궁 ----------
A=24
def T(x,y): return turn((x,y),A,(46,48))
MOON=SNOW
def limbs(im,P,W,paint):
    # 위아래가 거울이라 한 줄로 이어 그린다
    Q=[T(x,-y) for x,y in P[::-1]]+[T(x,y) for x,y in P[1:]]; band(im,Q,W[::-1]+W[1:],paint)
def string(im,x,y,col=None):
    line(im,T(x,-y),T(x,y),col or M3)
def moonA():   # 초승달 활: 활대 자체가 빛나는 초승달. 등은 희고 안쪽은 보랏빛 그늘
    P=[(-16,0),(-14,14),(-7,27),(5,37),(18,43)]; W=[8.6,7.8,6.0,3.6,.4]
    def paint(k,n,u,left,s,w):
        k,l=-k,light(*(-n))      # 아래로 이어 그리므로 바깥(등)은 진행 방향의 오른쪽
        if k>.62: return SNOW[2] if l>-.3 else SNOW[1]
        if k>-.1: return SNOW[1] if l>-.3 else SNOW[0]
        if k>-.62: return SNOW[0]
        return CRYS[0]
    s=new(); string(s,15,41,CRYS[2]); b=new(); limbs(b,P,W,paint); px=b.load()
    for x,y,r in ((-17,17,2.1),(-9,-27,1.8),(-14,-15,1.3),(-6,30,1.2)):        # 달 분화구
        q=T(x,y)
        for Y in range(N):
            for X in range(N):
                d=math.hypot(X+.5-q[0],Y+.5-q[1])
                if d<=r: px[X,Y]=SNOW[0] if (X+.5-q[0])+(Y+.5-q[1])<.6 else SNOW[2]
    g=new(); rod(g,T(-16,-8.5),T(-16,8.5),7.6,(INK2,)+CRYS[:2],((0,.18,GOLD),(.82,1,GOLD)))
    k=new(); star(k,T(3,0),11,4,4,math.radians(A),GOLD); star(k,T(12,-24),4.5,1.8,4,0,SNOW); star(k,T(11,22),4.5,1.8,4,0,SNOW)
    return layers(s,b,g,k)
def moonB():   # 사슴뿔 활: 갈라진 은빛 뿔이 뻗은 가지 활대, 가운데 보름달
    P=[(-8,0),(-11,11),(-5,24),(7,34),(13,44)]; W=[4.2,4.8,4.2,3.2,.5]; s=new(); string(s,9,37,CRYS[2]); k=new()
    for q in (1,-1):
        for pts,w in (([(-10,13),(-21,18),(-26,30)],[2.9,2.6,.3]),([(-20,18),(-30,16)],[2.3,.3]),([(-4,26),(-13,35),(-13,47)],[2.8,2.4,.3]),([(-12,35),(-22,40)],[2.1,.3])):
            band(k,[T(x,q*y) for x,y in pts],w,two(SNOW,SNOW))
    b=new(); limbs(b,P,W,two(FOREST,FOREST)); lf=new()
    for q in (1,-1): leaf(lf,T(5,q*31),A+q*8,12,GRASS)
    g=new(); disc(g,T(-9,0),8.6,GOLD,(5.6,SNOW)); return layers(s,k,b,lf,g)
def moonC():   # 월광익: 금빛 활대에 보랏빛이 흐르고 은빛 깃날이 날개처럼 펼쳐진다
    P=[(-8,0),(-11,12),(-4,26),(9,36),(16,45)]; W=[4.2,5.8,5.2,4.0,.4]; s=new(); string(s,13,40,CRYS[2]); k=new()
    for q in (1,-1):
        for a,b,h in (((5,34),(-5,49),4.6),((-3,28),(-19,46),5.6),((-8,20),(-28,35),6.0),((-10,11),(-29,20),5.6)):
            e=new(); spike(e,T(a[0]+2,q*a[1]),T(b[0],q*b[1]),h,SNOW); k.alpha_composite(outline(e))
    b=new(); limbs(b,P,W,two(GOLD,GOLD,CRYS[1])); g=new(); star(g,T(-8,0),13,6,4,math.radians(A),GOLD); d=new(); disc(d,T(-8,0),4.2,CRYS)
    o=outline(s); o.alpha_composite(k); o.alpha_composite(layers(b,g,d)); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('whip',(whipA,whipB,whipC)),('moonbow',(moonA,moonB,moonC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/forest.png')
