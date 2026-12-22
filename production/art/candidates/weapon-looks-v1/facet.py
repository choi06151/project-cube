# 채택된 무기 그림체(각진 면, 면마다 단색, 왼쪽 위 빛, 1px 먹선)를 그리는 공용 도구. 색은 weapon-palette-v1 만 쓴다.
import os, math
import numpy as np
from PIL import Image
HERE=os.path.dirname(os.path.abspath(__file__)); N=96
PAL={}
for l in open(os.path.join(HERE,'..','weapon-palette-v1','palette.txt'),encoding='utf-8'):
    if l.strip() and l[0]!='#':
        n,*q=l.split(); PAL[n]=tuple(tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,) for h in q)
INK,INK2=PAL['ink']; M3=PAL['metal'][3]; ALLOWED={c for g in PAL.values() for c in g}
def new(): return Image.new('RGBA',(N,N))
def light(nx,ny): return (-nx*.6-ny*.8)/(math.hypot(nx,ny)+1e-9)
def tone(nx,ny,r):
    l=light(nx,ny); return r[2] if l>.35 else r[1] if l>-.35 else r[0]
def outline(im):
    a=np.array(im); m=a[...,3]>0; p=np.pad(m,1); a[(p[2:,1:-1]|p[:-2,1:-1]|p[1:-1,2:]|p[1:-1,:-2])&~m]=INK
    return Image.fromarray(a).copy()
def put(px,x,y,c):
    if 0<=x<N and 0<=y<N: px[int(x),int(y)]=c
def poly(im,pts,col):
    """픽셀 중심이 안에 드는 칸만 칠한다."""
    px=im.load(); n=len(pts)
    for y in range(N):
        xs=[]
        for i in range(n):
            (x0,y0),(x1,y1)=pts[i],pts[(i+1)%n]
            if (y0<=y+.5)!=(y1<=y+.5): xs.append(x0+(y+.5-y0)*(x1-x0)/(y1-y0))
        xs.sort()
        for a,b in zip(xs[::2],xs[1::2]):
            for x in range(max(0,math.ceil(a-.5)),min(N,math.ceil(b-.5))): px[x,y]=col
def spike(im,base,tip,half,ramp):
    """가시·깃·햇살: 가운데 능선으로 나뉜 밝은 면과 어두운 면."""
    b,t=np.array(base,float),np.array(tip,float); d=(t-b)/np.linalg.norm(t-b); m=np.array([d[1],-d[0]])
    for s in (1,-1): poly(im,[tuple(b+m*half*s),tuple(t),tuple(b)],tone(*(m*s),ramp))
def star(im,o,R,r,n,rot,ramp):
    o=np.array(o,float)
    for i in range(n):
        a=rot+i*2*math.pi/n; tip=o+R*np.array([math.cos(a),math.sin(a)])
        for s in (1,-1):
            q=a+s*math.pi/n; v=o+r*np.array([math.cos(q),math.sin(q)]); m=(tip+v)/2-o; e=v-tip; k=np.array([e[1],-e[0]]); k*=1 if k@m>0 else -1
            poly(im,[tuple(o),tuple(tip),tuple(v)],tone(*k,ramp))
def disc(im,o,r,ramp,hole=None):
    px=im.load()
    for y in range(N):
        for x in range(N):
            dx,dy=x+.5-o[0],y+.5-o[1]; d=math.hypot(dx,dy)
            if d>r: continue
            l=(-dx*.6-dy*.8)/r; px[x,y]=ramp[2] if l>.25 else ramp[1] if l>-.35 else ramp[0]
            if hole and d<=hole[0]+1.1: px[x,y]=INK
            if hole and d<=hole[0]: px[x,y]=hole[1][2] if l>.12 else hole[1][1] if l>-.2 else hole[1][0]
def band(im,P,W,paint):
    """꺾인 선을 따라가는 띠. paint(s/w, n, 전체 진행 0..1, 끝까지 남은 길이, s, w) 가 색을 준다. n 은 진행 방향의 왼쪽."""
    P=[np.array(p,float) for p in P]; seg=[]
    for a,b in zip(P,P[1:]): d=b-a; L=np.linalg.norm(d); d/=L; seg.append((a,d,L,np.array([d[1],-d[0]])))
    tot=sum(s[2] for s in seg); acc=[sum(s[2] for s in seg[:i]) for i in range(len(seg))]; px=im.load()
    for y in range(N):
        for x in range(N):
            v=np.array([x+.5,y+.5]); best=None
            for i,(p,d,L,n) in enumerate(seg):
                t=min(L,max(0,(v-p)@d)); r=np.linalg.norm(v-p-d*t)
                if best is None or r<best[0]-1e-6: best=(r,i,t)
            r,i,t=best; p,d,L,n=seg[i]; q=(v-p)@d
            if (i==0 and q<0) or (i==len(seg)-1 and q>L): continue
            w=W[i]+(W[i+1]-W[i])*t/L; s=(v-p)@n
            if r<=w and abs(s)<=w:
                c=paint(s/w,n,(acc[i]+t)/tot,tot-acc[i]-t,s,w)
                if c: px[x,y]=c
def rod(im,a,b,half,ramp,rings=()):
    """단색 덩어리 자루. rings: (시작, 끝, 색 단계) 를 길이 비율로."""
    def paint(k,n,u,left,s,w):
        l=light(*n); k=k if l>=0 else -k; r=ramp
        for x,y,q in rings:
            if x<=u<=y: r=q
        return r[2] if k>.42 else r[1] if k>-.35 else r[0]
    band(im,[a,b],[half,half],paint)
def two(front,back,core=None):
    """띠의 앞면·뒷면 2색 면 + (있으면) 가운데 어두운 홈."""
    def paint(k,n,u,left,s,w):
        if core and abs(s)<w*.30 and w>2.6: return core
        return tone(*n,front) if k>0 else tone(*(-n),back)
    return paint
def turn(p,deg,o=(48,48)):
    a=math.radians(deg); return (o[0]+p[0]*math.cos(a)-p[1]*math.sin(a),o[1]+p[0]*math.sin(a)+p[1]*math.cos(a))
def layers(*ims):
    o=new()
    for i in ims: o.alpha_composite(outline(i))
    return o
def line(im,a,b,c):
    n=int(max(abs(a[0]-b[0]),abs(a[1]-b[1])))+1; px=im.load()
    for i in range(n+1): put(px,a[0]+(b[0]-a[0])*i/n,a[1]+(b[1]-a[1])*i/n,c)
