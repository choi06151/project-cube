# 수확의 사슬쌍낫 후보 v3(96x96): 직검·태양의 대검과 같은 그림체로 다시 그린다. 색은 weapon-palette-v1 만. PROVISIONAL(확정 아님).
# 규칙: 날은 곡선이 아니라 꺾인 직선 면, 면마다 단색 한 덩어리, 빛은 화면 왼쪽 위, 흰색은 빛 받는 좁은 곳에만, 자루·고리는 단순하게.
import os, math
import numpy as np
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__)); N=96
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45'); M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a')); G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))
L0,L1,L2=map(c,('2f7a3a','5fbf4a','d4f58a'))
GOLD=(G0,G1,G2); STEEL=(M0,M1,M2)
# edge: 드는 날의 (그늘, 중간, 빛), back: 등과 가시, core: 가운데 어두운 판, mark: 판 위 장식
STYLES={'A':dict(edge=GOLD,back=GOLD,core=(INK2,W0),mark='seed'),
        'B':dict(edge=STEEL,back=GOLD,core=(INK,INK2),mark=None),
        'C':dict(edge=GOLD,back=GOLD,core=(INK2,W0),mark='vein')}
def tone(nx,ny,ramp):
    """면이 보는 방향(화면 좌표)으로 세 단계 중 하나."""
    l=(-nx*.6-ny*.8)/(math.hypot(nx,ny)+1e-9)
    return ramp[2] if l>.35 else ramp[1] if l>-.35 else ramp[0]
def outline(im):
    a=np.array(im); m=a[...,3]>0; p=np.pad(m,1); near=p[2:,1:-1]|p[:-2,1:-1]|p[1:-1,2:]|p[1:-1,:-2]
    a[near&~m]=INK; return Image.fromarray(a).copy()
def disc(px,x0,y0,r,ramp,hole=None):
    for y in range(N):
        for x in range(N):
            dx,dy=x+.5-x0,y+.5-y0; d=math.hypot(dx,dy)
            if d>r: continue
            l=(-dx*.6-dy*.8)/r
            px[x,y]=ramp[2] if l>.25 else ramp[1] if l>-.35 else ramp[0]
            if hole and d<=hole[0]+1.1: px[x,y]=INK
            if hole and d<=hole[0]: px[x,y]=hole[1][2] if l>.12 else hole[1][1] if l>-.2 else hole[1][0]
def scythe(k,pom,neck,nodes,wid,side):
    S=STYLES[k]; im=Image.new('RGBA',(N,N)); px=im.load(); dr=ImageDraw.Draw(im)
    P=[np.array(p,float) for p in [neck]+nodes]; seg=[]
    for i in range(len(P)-1):
        d=P[i+1]-P[i]; L=np.linalg.norm(d); d/=L; seg.append((P[i],d,L,np.array([d[1],-d[0]])*side))   # 마지막 = 등 방향
    # 등의 가시: 꺾이는 곳마다 하나. 태양의 대검 햇살처럼 반은 밝고 반은 어둡다
    for i in range(1,len(P)-2):
        o=seg[i-1][3]+seg[i][3]; o/=np.linalg.norm(o); d=seg[i][1]
        b=P[i]+o*wid[i]*.35; tip=P[i]+o*(wid[i]+11.5-i*1.6)+d*(9-i); h=6.2-i*.8
        for q,n in ((b-d*h,o-d),(b+d*h,o*.3+d)):
            dr.polygon([tuple(q),tuple(tip),tuple(b)],fill=tone(n[0],n[1],S['back']))
    # 자루(직검 손잡이처럼 단색 덩어리 + 금 테)
    a,b=np.array(pom,float),np.array(neck,float); hd=b-a; HL=np.linalg.norm(hd); hd/=HL; hn=np.array([hd[1],-hd[0]])
    if hn@np.array([-.6,-.8])<0: hn=-hn
    for y in range(N):
        for x in range(N):
            v=np.array([x+.5,y+.5])-a; t,s=v@hd,v@hn
            if 0<=t<=HL and abs(s)<=2.7:
                col=W2 if s>1.3 else W1 if s>-.8 else W0
                if HL-10<t<HL-6: col=G2 if s>1.0 else G1 if s>-1 else G0
                elif int(t/4.2)%2 and s<=1.3: col=W0
                px[x,y]=col
    # 날
    for y in range(N):
        for x in range(N):
            v0=np.array([x+.5,y+.5]); best=None
            for i,(p,d,L,n) in enumerate(seg):
                t=min(L,max(0,(v0-p)@d)); r=np.linalg.norm(v0-p-d*t)
                if best is None or r<best[0]-1e-6: best=(r,i,t)
            r,i,t=best; p,d,L,n=seg[i]; s=(v0-p)@n                      # + 가 등
            along=(v0-p)@d
            if (i==0 and along<0) or (i==len(seg)-1 and along>L): continue
            w=wid[i]+(wid[i+1]-wid[i])*t/L
            if r>w or abs(s)>w: continue
            back=tone(n[0],n[1],S['back']); edge=tone(-n[0],-n[1],S['edge'])
            if s>w*.45: col=back
            elif s<-w*.20:
                col=edge
                if s<-w+1.15 and edge==S['edge'][2]: col=M3               # 빛 받는 날선만 희다
                elif s<-w+1.3: col=S['edge'][min(2,S['edge'].index(edge)+(2 if i>=len(seg)-2 else 1))]   # 드는 날은 면보다 한 단계 밝다
            else: col=S['core'][0] if s>w*.1 else S['core'][1]
            if w<3.2: col=back if s>0 else S['edge'][2]
            if i==len(seg)-1 and L-t<4.5: col=M3 if s<0 or tone(n[0],n[1],GOLD)==G2 else M2
            px[x,y]=col
    if S['mark']:
        for i in range(0,len(seg)-1):
            p,d,L,n=seg[i]
            for q in ((.30,.75) if S['mark']=='seed' else np.linspace(0,1,40)):
                w=wid[i]+(wid[i+1]-wid[i])*q
                if w<4: continue
                if S['mark']=='seed':                                      # 굵은 낟알 하나씩
                    m=p+d*L*q+n*w*.10
                    for j in (-1.8,-.9,0,.9,1.8):
                        for g in (-.5,.5):
                            X,Y=m+d*j+n*g; px[int(X),int(Y)]=G2 if j<0 else G1
                else:
                    z=1.0 if int(q*2.99)%2 else -.6
                    for g in (0,.8):
                        X,Y=p+d*L*q+n*(w*.08+z+g); px[int(X),int(Y)]=L2 if .3<q<.62 else L1
    im=outline(im); px=im.load()
    k0=Image.new('RGBA',(N,N)); disc(k0.load(),*neck,5.8,GOLD,(2.5,(L0,L1,L2))); disc(k0.load(),*pom,3.6,GOLD)
    k0=outline(k0); im.alpha_composite(k0); return im
def chain(pts,n):
    """굵은 고리 몇 개. 정면 고리와 옆 고리를 번갈아 놓는다."""
    P=np.array(pts,float); t=np.linspace(0,1,400)[:,None]
    C=(1-t)**3*P[0]+3*t*(1-t)**2*P[1]+3*t*t*(1-t)*P[2]+t**3*P[3]
    L=np.r_[0,np.cumsum(np.linalg.norm(np.diff(C,axis=0),axis=1))]; o=Image.new('RGBA',(N,N))
    for odd in (1,0):
        for k in range(odd,n+1,2):
            i=min(399,int(np.searchsorted(L,L[-1]*k/n))); d=C[min(399,i+3)]-C[max(0,i-3)]; d/=np.linalg.norm(d); m=np.array([-d[1],d[0]])
            q=Image.new('RGBA',(N,N)); px=q.load()
            for y in range(N):
                for x in range(N):
                    v=np.array([x+.5,y+.5])-C[i]; a,b=v@d,v@m
                    if odd: ok=abs(a)<=3 and abs(b)<=1.0
                    else: e=(a/4.1)**2+(b/3.0)**2; ok=e<=1 and (a/1.7)**2+(b/1.0)**2>1
                    if ok: px[x,y]=M2 if (v[0]+v[1])<-1.6 and not odd else M1 if v[0]+v[1]<1 else M0
            o.alpha_composite(outline(q))
    return o
rot=lambda p:(N-p[0],N-p[1]); mir=lambda p:(N-p[0],p[1])
WID=[4.6,6.6,7.0,5.6,3.4,.3]
def swirl(k):
    pom,neck=(40,67),(27,44); B=[(26,27),(38,15),(56,12),(73,20),(85,40)]
    a=scythe(k,pom,neck,B,WID,1); b=scythe(k,rot(pom),rot(neck),[rot(p) for p in B],WID,1)
    o=Image.new('RGBA',(N,N)); o.alpha_composite(chain([(40,69),(57,76),(39,20),(56,27)],8)); o.alpha_composite(b); o.alpha_composite(a); return o
def cross(k):
    pom,neck=(29,80),(62,42); B=[(63,27),(71,17),(81,18),(88,30),(90,52)]; W=[4.4,5.8,6.0,5,3.2,.3]
    a=scythe(k,pom,neck,B,W,1); b=scythe(k,mir(pom),mir(neck),[mir(p) for p in B],W,-1)
    o=Image.new('RGBA',(N,N)); o.alpha_composite(chain([(29,82),(40,94),(56,94),(67,82)],8)); o.alpha_composite(b); o.alpha_composite(a); return o
if __name__=='__main__':
    for k in 'ABC': swirl(k).save(f'{HERE}/icon_{k}_swirl.png'); cross(k).save(f'{HERE}/icon_{k}_cross.png')
