# 수확의 사슬쌍낫 후보 v2(96x96). 색은 weapon-palette-v1 만 쓴다. 모양·색 배분은 PROVISIONAL(확정 아님).
# 날·자루를 곡선(베지어)으로 두고, 픽셀마다 곡선 위 위치 u 와 옆 거리 s 를 구해 색을 정한다(비트맵 회전·안티앨리어싱 없음).
import os, math
import numpy as np
from PIL import Image
HERE=os.path.dirname(os.path.abspath(__file__)); N=96
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45'); M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a')); G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))
L0,L1,L2=map(c,('2f7a3a','5fbf4a','d4f58a'))
STYLES={
 'A':dict(w=9.0,barb=8,n=5,body=(INK2,M0),edge=(M3,G2,G1),rim=(G2,G1,G0),vein=None,wheat=True,gem=(L0,L1,L2)),   # 황금 이삭
 'B':dict(w=9.5,barb=10,n=4,body=(INK,INK2),edge=(M3,M2,M1),rim=(M1,M0,INK2),vein=(G2,G1,G0),wheat=False,gem=(G0,G1,G2)), # 검은 수확자
 'C':dict(w=9.0,barb=8,n=5,body=(L0,INK2),edge=(M3,G2,G1),rim=(L2,L1,L0),vein=(L2,L1,L1),wheat=False,gem=(G0,G1,G2)),  # 들판의 숨결
}
def bez(P,n=500):
    P=np.array(P,float); t=np.linspace(0,1,n)[:,None]
    if len(P)==3: return (1-t)**2*P[0]+2*t*(1-t)*P[1]+t*t*P[2]
    return (1-t)**3*P[0]+3*t*(1-t)**2*P[1]+3*t*t*(1-t)*P[2]+t**3*P[3]
def field(pts):
    """모든 픽셀의 (u, s, 접선). s 는 진행 방향 오른쪽(화면 기준)이 +."""
    ys,xs=np.mgrid[0:N,0:N]+0.5
    d=(xs[...,None]-pts[:,0])**2+(ys[...,None]-pts[:,1])**2; k=d.argmin(-1)
    tan=np.gradient(pts,axis=0); tan/=np.linalg.norm(tan,axis=1)[:,None]+1e-9; T=tan[k]
    dx,dy=xs-pts[k,0],ys-pts[k,1]
    return k/(len(pts)-1), -dx*T[...,1]+dy*T[...,0], np.sqrt(d.min(-1)), T, dx*T[...,0]+dy*T[...,1]
def outline(im):
    a=np.array(im); m=a[...,3]>0; p=np.pad(m,1); near=p[2:,1:-1]|p[:-2,1:-1]|p[1:-1,2:]|p[1:-1,:-2]
    a[near&~m]=INK; return Image.fromarray(a).copy()
def keep_largest(im):
    # 본체에서 떨어진 조각을 지운다
    a=np.array(im); left=set(map(tuple,np.argwhere(a[...,3]>0))); best=set()
    while left:
        st=[left.pop()]; g=set(st)
        while st:
            y,x=st.pop()
            for q in ((y+1,x),(y-1,x),(y,x+1),(y,x-1)):
                if q in left: left.remove(q); g.add(q); st.append(q)
        if len(g)>len(best): best=g
    o=np.zeros_like(a)
    for y,x in best: o[y,x]=a[y,x]
    return Image.fromarray(o).copy()
def blob(px,x,y,rows,pal):
    for j,r in enumerate(rows):
        for i,ch in enumerate(r):
            X,Y=round(x)+i-len(r)//2,round(y)+j-len(rows)//2
            if ch in pal and 0<=X<N and 0<=Y<N: px[X,Y]=pal[ch]
def scythe(k,pom,mid,neck,p1,p2,tip,side,beak=11):
    """side: 드는 날(오목한 쪽)이 진행 방향의 어느 쪽인가(+1 오른쪽)."""
    S=STYLES[k]; im=Image.new('RGBA',(N,N)); px=im.load()
    hu,hs,hd,HT,hl=field(bez([pom,mid,neck]))
    bu,bs,bd,BT,bl=field(bez([neck,p1,p2,tip]))
    for y in range(N):
        for x in range(N):
            # 자루: 가죽을 감은 어두운 나무
            u,s=hu[y,x],hs[y,x]
            if hd[y,x]<=2.3 and abs(hl[y,x])<1:
                lit=(-s*(-HT[y,x][1])*-1 + s*HT[y,x][0]*-1)>0
                wrap=int(u*22+s*0.45)%3
                col=(INK2 if wrap==0 else (W2 if lit else W1) if wrap==1 else (W1 if lit else W0))
                if .10<u<.17 or .80<u<.86: col=G2 if lit else G0
                if u>.86: col=M1 if lit else M0
                px[x,y]=col
            # 날
            u,s=bu[y,x],bs[y,x]*side
            if bd[y,x]>22 or abs(bl[y,x])>1.0: continue
            f=(1-u)**.95*(.55+2.3*u)          # 밑동은 잘록, 배가 불룩, 끝은 한 점
            wi=S['w']*.62*f+.3
            ph=(u*S['n']*1.12-max(0,-s)*.05)%1   # 가시가 날끝 쪽으로 누워 자란다
            spike=S['barb']*ph**2.2*(1-u*.6) if .05<u<.84 else 0
            wo=S['w']*.55*f+.3
            if s>wi or s<-(wo+spike): continue
            nx,ny=(BT[y,x][1]*side,-BT[y,x][0]*side)        # 바깥(등) 방향
            lit=(-nx-ny)>0
            e=wi-s; o=wo+spike+s
            if e<1.2: col=S['edge'][0]
            elif e<2.4: col=S['edge'][1]
            elif e<3.6 and f>.45: col=S['edge'][2]
            elif s<-wo:                                      # 등의 가시
                col=S['rim'][0] if o<1.2 and lit else S['rim'][1] if (lit or o<1.4) else S['rim'][2]
            elif s<-wo+1.3: col=S['rim'][2] if not S['wheat'] else S['rim'][1 if lit else 2]
            else:
                col=S['body'][1] if s>0.2 else S['body'][0]
                if S['vein'] and u<.84:
                    z=s+0.8+1.5*math.sin(u*26)
                    branch=abs(z)
                    if branch<.65: col=S['vein'][0] if u<.5 else S['vein'][1]
                    elif branch<1.4: col=S['vein'][2]
                if S['wheat'] and u<.8:                      # 몸체에 새긴 이삭 무늬
                    q=(u*17+abs(s+1)*.30)%1
                    if q<.36 and abs(s+1)<2.2: col=G1 if s<-1 else G0
            if u>.93: col=S['edge'][0]
            px[x,y]=col
    # 목: 반대쪽 짧은 부리 + 보석
    nx,ny=neck; d=np.array(neck,float)-np.array(p1,float); d/=np.linalg.norm(d)
    h=np.array(neck,float)-np.array(mid,float); h/=np.linalg.norm(h)
    q=np.array([-h[1],h[0]]); q*= -side                       # 날 반대쪽
    for i in range(0,beak*2):
        t=i/2; w=2.6*(1-t/beak)+.2
        for j in range(-6,7):
            o=j/2
            if abs(o)>w: continue
            X=nx+q[0]*t+h[0]*(o-t*t*.045); Y=ny+q[1]*t+h[1]*(o-t*t*.045)
            if 0<=X<N and 0<=Y<N: px[int(X),int(Y)]=S['rim'][0] if o>w-1 else S['rim'][1] if o>-0.5 else S['rim'][2]
    g=S['gem']; pal={'o':INK,'g':G1,'G':G2,'d':G0,'0':g[0],'1':g[1],'2':g[2]}
    im=outline(keep_largest(im)); px=im.load()
    blob(px,nx,ny,['..ooooo..','.oGGGggo.','oGGoooggo','oGo21o0go','ogo110odo','ogo000odo','oggoooddo','.ogddddo.','..ooooo..'],dict(pal,**{'0':g[0]}))
    blob(px,pom[0],pom[1],['.oooo.','oGGgdo','oGoodo','ogoodo','ogdddo','.oooo.'],pal)
    return im
def chain(pts,big=True):
    im=Image.new('RGBA',(N,N)); px=im.load(); step=np.r_[0,np.cumsum(np.linalg.norm(np.diff(pts,axis=0),axis=1))]
    tan=np.gradient(pts,axis=0); n=int(step[-1]//4.2)
    for k in range(n+1):
        i=int(np.searchsorted(step,min(step[-1],k*step[-1]/n))); i=min(i,len(pts)-1)
        t=tan[i]/np.linalg.norm(tan[i]); nn=np.array([-t[1],t[0]])
        for y in range(int(pts[i][1])-6,int(pts[i][1])+7):
            for x in range(int(pts[i][0])-6,int(pts[i][0])+7):
                if not(0<=x<N and 0<=y<N): continue
                v=np.array([x+.5,y+.5])-pts[i]; a,b=v@t,v@nn
                if k%2==0:
                    r=(a/3.3)**2+(b/2.5)**2
                    if r<=1 and (a/1.7)**2+(b/1.0)**2>1: px[x,y]=M2 if v.sum()<-.8 else M1 if v.sum()<1 else M0
                elif abs(a)<=2.4 and abs(b)<=.8: px[x,y]=M1 if v.sum()<0 else M0
    return outline(im)
def mir(p): return (N-p[0],p[1])
def rot(p): return (N-p[0],N-p[1])
def swirl(k):   # 두 낫이 맞물려 도는 소용돌이 구도
    P=[(38,68),(41,52),(27,36),(29,6),(74,2),(90,43)]
    a=scythe(k,*P,1); b=scythe(k,*[rot(p) for p in P],1)
    ch=chain(bez([(38,70),(60,80),(36,16),(58,26)]))
    o=Image.new('RGBA',(N,N)); o.alpha_composite(b); o.alpha_composite(a); o.alpha_composite(ch); return o
def cross(k):   # 두 자루가 X 로 교차, 날은 바깥으로
    P=[(27,81),(38,62),(61,40),(57,12),(88,4),(93,55)]
    a=scythe(k,*P,1,7); b=scythe(k,*[mir(p) for p in P],-1,7)
    ch=chain(bez([(27,83),(38,96),(58,96),(69,83)]))
    o=Image.new('RGBA',(N,N)); o.alpha_composite(ch); o.alpha_composite(b); o.alpha_composite(a); return o
if __name__=='__main__':
    Z=4; sh=Image.new('RGBA',((N*Z+12)*3,(N*Z+12)*2),(58,66,58,255))
    for i,k in enumerate('ABC'):
        for j,(nm,f) in enumerate((('swirl',swirl),('cross',cross))):
            im=f(k); im.save(f'{HERE}/icon_{k}_{nm}.png'); sh.alpha_composite(im.resize((N*Z,N*Z),0),(i*(N*Z+12)+6,j*(N*Z+12)+6))
    sh.save(f'{HERE}/icons.png')
