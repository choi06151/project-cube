# 여행자의 직검 A 3연속 베기 모션 후보 3종(오른쪽 방향). 실행: python gen.py
import os, math, json
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a'))
G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))
W,H,CX,CY=160,144,72,72   # 프레임 크기, 조종 중심(피벗)
SQ=0.75                   # 쿼터뷰: 궤도와 궤적의 세로 압축

def outline(im):
    src=im.copy().load(); px=im.load()
    for y in range(H):
        for x in range(W):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<W and 0<=y+j<H and src[x+i,y+j][3]]
            if n: px[x,y]=INK2 if all(i>0 or j>0 for i,j in n) else INK
    return im

def sword(ang,reach):
    """ang: 도(0=오른쪽, 반시계+). reach: 중심에서 자루끝까지 거리. 비트맵 회전 없이 각도마다 새로 찍는다."""
    a=math.radians(ang); ux,uy=math.cos(a),math.sin(a)
    px0,py0=CX+ux*reach, CY-uy*reach*SQ
    nx,ny=uy,-ux                      # +s 방향(y 위가 +)
    flip=-1 if (-nx+ny)>0 else 1      # s<0 가 항상 좌상단 광원 쪽
    im=Image.new('RGBA',(W,H),(0,0,0,0)); p=im.load()
    for y in range(H):
        for x in range(W):
            dx,dy=x-px0, py0-y
            t=(dx*ux+dy*uy)*1.414+13; s=(dx*nx+dy*ny)*1.414*flip
            col=None
            if 30<=t<=85:
                hw=min(5,(86-t)*0.6)
                if abs(s)<=hw:
                    col=M2 if s<0 else M1
                    if abs(s)<=0.7 and t<76: col=M0
                    elif (-2.0<=s<-0.7 and t<76) or s<=-hw+1.4: col=M3
            if 16<=t<=28 and abs(s)<=2.3: col=(W2 if s<0 else W1) if t%4<2 else W0
            if 27<=t<=33 and abs(s)<=11:
                col=G1 if t>=30 else G0
                if t>=31.5 and s<3: col=G2
            if (t-13)**2+s*s<=19: col=G2 if s<-1 else (G1 if t>=12 else G0)
            if col: p[x,y]=col
    return outline(im)

def arc(a0,a1,r0,r1,age,cy_off=0):
    """a0(시작)→a1(칼끝)로 쓸고 간 초승달. age 0=생성, 1·2=사라짐. 불투명 3단."""
    im=Image.new('RGBA',(W,H),(0,0,0,0)); p=im.load()
    span=a1-a0; start=(0.0,0.35,0.68)[age]
    for y in range(H):
        for x in range(W):
            dx,dy=x-CX,(CY+cy_off-y)/SQ
            r=math.hypot(dx,dy)
            ang=math.degrees(math.atan2(dy,dx))
            k=None
            for w in (-720,-360,0,360,720):
                q=(ang+w-a0)/span
                if 0<=q<=1: k=q; break
            if k is None or k<start: continue
            q=(k-start)/(1-start)
            th=(r1-r0)*(q**0.8)*(1,0.7,0.35)[age]
            if not (r1-th<=r<=r1): continue
            d=(r1-r)/max(th,1)        # 0=바깥 날
            if age==0: p[x,y]=M3 if d<0.4 else (M2 if d<0.75 else M1)
            elif age==1: p[x,y]=M2 if d<0.5 else M1
            else: p[x,y]=M1
    return im

def thrust(ang,r0,r1,age):
    im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    def line(u0,u1,off,col,wd):
        d.line((CX+u0,CY+off,CX+u1,CY+off),fill=col,width=wd)
    def wedge(pts,col): d.polygon([(CX+u,CY+v) for u,v in pts],fill=col)
    if age==0:   # 칼끝을 감싸고 앞으로 뻗는 쐐기
        wedge([(r0,0),(r1-24,-12),(r1+16,0),(r1-24,12)],M2)
        wedge([(r0+20,0),(r1-18,-7),(r1+16,0),(r1-18,7)],M3)
        line(r0-8,r1-30,-15,M2,2); line(r0,r1-36,15,M1,2)
    elif age==1:
        wedge([(r1-12,-9),(r1+18,0),(r1-12,9),(r1,0)],M2)
        line(r0,r1-14,-12,M2,1); line(r0+8,r1-20,12,M1,1)
    else:
        wedge([(r1+2,-6),(r1+18,0),(r1+2,6),(r1+10,0)],M1)
    return im

def F(ang,reach,ms,fx=None): return (ang,reach,ms,fx)
A=lambda *a: ('arc',a)
T=lambda *a: ('thrust',a)
MOTIONS={
 # A1 경쾌: 내려베기 → 올려베기 → 찌르기
 'A1':[F(105,4,70),F(125,2,50),F(-55,12,40,A(125,-55,34,66,0)),F(-75,10,60,A(125,-55,34,66,1)),
       F(-95,6,50),F(75,12,40,A(-95,75,34,66,0)),F(95,10,60,A(-95,75,34,66,1)),
       F(8,-14,90),F(0,18,40,T(10,70,0)),F(0,20,70,T(10,70,1)),F(0,16,90,T(10,70,2)),F(45,6,100)],
 # A2 묵직: 내려베기 → 올려베기 → 한 바퀴 회전베기
 'A2':[F(115,4,90),F(140,0,80),F(-50,12,40,A(140,-50,30,68,0)),F(-72,11,80,A(140,-50,30,68,1)),
       F(-100,6,80),F(80,12,40,A(-100,80,30,68,0)),F(102,10,80,A(-100,80,30,68,1)),
       F(150,2,130),F(10,10,40,A(150,10,30,68,0)),F(-150,10,40,A(30,-150,30,68,0)),
       F(-290,12,50,A(-110,-290,30,68,0)),F(-315,12,90,A(-110,-290,30,68,1)),F(-315,8,80,A(-110,-290,30,68,2))],
 # A3 날렵: 짧은 X 베기 두 번 → 넓은 가로베기
 'A3':[F(80,6,40),F(-40,12,30,A(80,-40,44,64,0)),F(-50,12,40,A(80,-40,44,64,1)),
       F(-80,6,30),F(40,12,30,A(-80,40,44,64,0)),F(50,12,40,A(-80,40,44,64,1)),
       F(130,0,80),F(20,12,30,A(130,20,30,70,0)),F(-110,12,30,A(130,-110,30,70,0)),
       F(-128,11,60,A(130,-110,30,70,1)),F(-135,10,60,A(130,-110,30,70,2)),F(45,6,90)],
}
ALLOWED={INK,INK2,M0,M1,M2,M3,W0,W1,W2,G0,G1,G2}
frames={}
for name,seq in MOTIONS.items():
    n=len(seq); ss=Image.new('RGBA',(W*n,H)); ts=Image.new('RGBA',(W*n,H)); frames[name]=[]
    for i,(ang,reach,ms,fx) in enumerate(seq):
        s=sword(ang,reach)
        t=Image.new('RGBA',(W,H))
        if fx: t=(arc if fx[0]=='arc' else thrust)(*((fx[1]) if fx[0]=='arc' else (0,)+fx[1]))
        ss.paste(s,(W*i,0)); ts.paste(t,(W*i,0))
        t2=t.copy(); t2.alpha_composite(s); frames[name].append((t2,ms))
    for im in (ss,ts):
        assert {p for p in im.get_flattened_data() if p[3]}<=ALLOWED
    ss.save(f'{HERE}/WPN_TravelerSword_Attack_Right_{name}.png')
    ts.save(f'{HERE}/VFX_TravelerSword_Slash_Right_{name}.png')
    json.dump({'frame':[W,H],'pivot':[CX,CY],'ms':[f[2] for f in seq]},open(f'{HERE}/{name}.json','w'))
    print(name,n,'frames',sum(f[2] for f in seq),'ms')

# 확인용: 전체 프레임 시트 + 3종 동시 재생 GIF(실제 타이밍, 끝에 0.4초 쉼)
BG=(62,74,60,255)
cols=13
sheet=Image.new('RGBA',(W*cols,H*3),BG); d=ImageDraw.Draw(sheet)
for r,(name,fs) in enumerate(frames.items()):
    for i,(f,_) in enumerate(fs): sheet.alpha_composite(f,(W*i,H*r))
    d.text((4,H*r+4),name,fill='white')
sheet.save(f'{HERE}/frames.png')
def at(fs,t):
    acc=0
    for f,ms in fs:
        acc+=ms
        if t<acc: return f
    return fs[-1][0]
total=max(sum(m for _,m in fs) for fs in frames.values())+400
gif=[]
for t in range(0,total,20):
    g=Image.new('RGBA',(W*3,H),BG); d=ImageDraw.Draw(g)
    for i,(name,fs) in enumerate(frames.items()):
        g.alpha_composite(at(fs,t),(W*i,0)); d.text((W*i+4,4),name,fill='white')
    gif.append(g.resize((W*3*3,H*3),Image.NEAREST).convert('RGB'))
gif[0].save(f'{HERE}/preview.gif',save_all=True,append_images=gif[1:],duration=20,loop=0)
