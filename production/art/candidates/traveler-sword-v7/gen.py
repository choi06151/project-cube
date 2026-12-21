# 여행자의 직검: D1 대기에서 출발·복귀하는 공격 3안(G1~G3) × 4방향, 플레이어 시트 v5 합성. 실행: python gen.py
import os, math, json
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a'))
G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))
ALLOWED={INK,INK2,M0,M1,M2,M3,W0,W1,W2,G0,G1,G2}
W=H=304; CX=CY=152; SQ=0.75; GROUND=30; DT=40; N=64
def blank(): return Image.new('RGBA',(W,H),(0,0,0,0))

_cache={}
def blade_img(ang):
    """검 중심이 (N/2,N/2)인 작은 그림. 각도마다 새로 찍는다(비트맵 회전 없음)."""
    key=round(ang%360,1)
    if key in _cache: return _cache[key]
    a=math.radians(ang); ux,uy=math.cos(a),math.sin(a); nx,ny=uy,-ux
    flip=-1 if (-nx+ny)>0 else 1
    px0,py0=N/2-ux*25.5, N/2+uy*25.5
    im=Image.new('RGBA',(N,N),(0,0,0,0)); p=im.load()
    for y in range(N):
        for x in range(N):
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
    src=im.copy().load()
    for y in range(N):
        for x in range(N):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<N and 0<=y+j<N and src[x+i,y+j][3]]
            if n: p[x,y]=INK2 if all(i>0 or j>0 for i,j in n) else INK
    _cache[key]=im; return im

def screen(p):
    X,D,Z,ang=p; return CX+X, CY-(D*SQ+Z), math.radians(ang)
def blade(p,k):
    x,y,a=screen(p); return (x+math.cos(a)*k, y-math.sin(a)*k)
def weapon(p):
    x,y,_=screen(p); im=blank(); im.alpha_composite(blade_img(p[3]),(round(x)-N//2,round(y)-N//2)); return im
def shade(p):
    X,D,Z,ang=p; a=math.radians(ang); im=blank(); d=ImageDraw.Draw(im)
    k=max(0.5,min(1,1-(Z-3)/80)); hx=max(6,abs(math.cos(a))*24*k); mx,my=CX+X,CY+GROUND-D*SQ
    d.ellipse((mx-hx,my-2.5*k,mx+hx,my+2.5*k),fill=INK); return im

def catmull(p0,p1,p2,p3,u):
    return 0.5*((2*p1)+(-p0+p2)*u+(2*p0-5*p1+4*p2-p3)*u*u+(-p0+3*p1-3*p2+p3)*u*u*u)
def ease(u,k):
    return u*u*u if k=='in' else 1-(1-u)**3 if k=='out' else u if k=='lin' else u*u*(3-2*u)
def pose(keys,t):
    if t<=keys[0][0]: return keys[0][1:5],''
    if t>=keys[-1][0]: return keys[-1][1:5],''
    i=next(i for i in range(1,len(keys)) if t<=keys[i][0]); a,b=keys[i-1],keys[i]
    u=ease((t-a[0])/(b[0]-a[0]),b[5]); p=keys[max(i-2,0)]; n=keys[min(i+1,len(keys)-1)]
    xyz=[catmull(p[k],a[k],b[k],n[k],u) if b[5]=='io' else a[k]+(b[k]-a[k])*u for k in (1,2,3)]
    return (*xyz, a[4]+(b[4]-a[4])*u), b[6]

def effects(keys,t):
    im=blank(); d=ImageDraw.Draw(im)
    for age0,age1,col,inner in ((90,130,M1,18),(45,90,M2,10),(0,45,M3,6)):
        for s in range(8):
            t1=t-age1+(age1-age0)*s/8; t2=t1+(age1-age0)/8
            if t1<0: continue
            p,_=pose(keys,t1); q,fb=pose(keys,t2)
            if fb=='cut': d.polygon([blade(p,inner),blade(p,27),blade(q,27),blade(q,inner)],fill=col)
    p,fx=pose(keys,t); prev,_=pose(keys,max(0,t-DT*2))
    x,y,_=screen(p); px,py,_=screen(prev); L=math.hypot(x-px,y-py)
    if fx=='thrust' and L>6:
        ux,uy=(x-px)/L,(y-py)/L; tx,ty=blade(p,27)
        d.polygon([(tx+ux*16,ty+uy*16),(tx-ux*14-uy*10,ty-uy*14+ux*10),(tx-ux*4,ty-uy*4),(tx-ux*14+uy*10,ty-uy*14-ux*10)],fill=M2)
        d.polygon([(tx+ux*16,ty+uy*16),(tx-ux*6-uy*5,ty-uy*6+ux*5),(tx-ux*6+uy*5,ty-uy*6-ux*5)],fill=M3)
        for off,ln,col in ((-12,1.0,M2),(11,0.8,M1),(-4,1.5,M1)):
            d.line((x-uy*off,y+ux*off,x-uy*off-ux*min(L,60)*ln,y+ux*off-uy*min(L,60)*ln),fill=col)
    elif fx=='' and L>8:
        for k,col in ((-4,M1),(5,M2)):
            a0=blade(prev,-20); a1=blade(p,-24); d.line((a0[0],a0[1]+k,a1[0],a1[1]+k),fill=col)
    return im

# D1 고리·빛 조각. amount 0~1: 공격 시작에 흩어지고 끝에 다시 감긴다
def aura(p,i,side,amount):
    back,front=blank(),blank()
    if amount<=0: return back,front
    x,y,a=screen(p); rx,ry=x+math.cos(a)*3, y-math.sin(a)*3
    tilt=math.radians(20*side)
    for n in range(360):
        t=math.radians(n); ex,ey=15*math.cos(t),4.5*math.sin(t)
        qx=rx+ex*math.cos(tilt)-ey*math.sin(tilt); qy=ry-(ex*math.sin(tilt)+ey*math.cos(tilt))
        ph=(n*side-i*45)%360
        if ph>250*amount: continue
        col=M3 if ph<70 else (M2 if ph<160 else M1)
        d=ImageDraw.Draw(front if math.sin(t)<0 else back); d.point((round(qx),round(qy)),fill=col)
        if ph<120: d.point((round(qx),round(qy)+1),fill=col)
    d=ImageDraw.Draw(front)
    for k in range(4):
        ph=(i/8+k/4)%1
        if ph>amount: continue
        gx=round(x+side*(-13,12,-8,15)[k]); gy=round(y+24-ph*14-(k*17)%40)
        col=(M3,M2,M1)[0 if ph<0.4 else (1 if ph<0.75 else 2)]; d.point((gx,gy),fill=col)
        if 0.2<ph<0.6: d.line((gx-1,gy,gx+1,gy),fill=col); d.line((gx,gy-1,gx,gy+1),fill=col)
    return back,front

DIRS={'S':(0,1,-90,False),'E':(1,1,0,False),'N':(2,-1,90,False),'W':(3,-1,0,True)}  # (시트 행, 대기 쪽, 조준각, 좌우 대칭)
def idle_pose(side,i):
    BOB=[0,0,1,2,2,2,1,0]; TILT=[0,0,1,1,1,0,0,0]
    ang=258+TILT[i%8]
    return (32*side, 0, 3+BOB[i%8]*2-2, ang if side>0 else 180-ang)

def K(t,X,D,Z,ang,e='io',fx=''): return (t,X,D,Z,ang,e,fx)
MID={   # 조준이 오른쪽일 때의 중간 동작 (X 전방, D 지면 깊이, Z 높이, 각도)
 'G1':([K(120,-10,8,14,150,'out'),
        K(200,30,16,16,60,'in','cut'),K(280,56,-4,-4,-140,'lin','cut'),K(360,34,-18,-10,-300,'out','cut'),
        K(440,26,-6,-2,-440,'lin','cut'),K(520,58,8,8,-640,'lin','cut'),K(600,36,20,16,-760,'out','cut'),
        K(720,4,0,4,-720,'out'),K(820,82,0,2,-720,'in','thrust'),K(900,90,0,4,-726,'out','thrust'),
        K(1040,44,14,26,-640,'io')],1220,(200,480,820)),
 'G2':([K(130,0,18,28,130,'out'),
        K(220,46,10,18,35,'in','cut'),K(290,56,-14,-14,-75,'lin','cut'),K(370,34,-26,-20,-130,'out'),
        K(440,30,-24,-18,-60,'io'),K(520,58,-6,-2,20,'in','cut'),K(590,48,18,24,110,'lin','cut'),K(670,22,24,30,150,'out'),
        K(790,4,0,2,0,'io'),K(880,86,0,2,0,'in','thrust'),K(960,92,0,5,-6,'out','thrust'),
        K(1080,54,-16,22,40,'io')],1240,(220,520,880)),
 'G3':([K(100,26,14,30,115,'out'),K(150,24,14,32,121),K(200,26,14,30,116),
        K(250,46,-10,-12,-65,'in','cut'),K(330,48,-14,-16,-76,'out'),K(380,36,-14,-14,-110),K(430,37,-13,-13,-104),
        K(480,54,14,26,75,'in','cut'),K(560,56,18,30,88,'out'),
        K(660,8,0,6,0,'io'),K(700,5,0,7,2),K(740,8,0,5,-2),K(790,90,0,2,0,'in','thrust'),K(900,94,0,3,3,'out'),
        K(1000,92,0,6,-4)],1180,(250,480,790)),
}
def keys_for(v,d):
    row,side,aim,mirror=DIRS[d]; mids,end,_=MID[v]
    start=idle_pose(side,0); out=[K(0,*start)]
    a=math.radians(aim)
    for t,X,D,Z,ang,e,fx in mids:
        if mirror: out.append((t,-X,D,Z,180-ang,e,fx))
        else: out.append((t,X*math.cos(a)-D*math.sin(a),X*math.sin(a)+D*math.cos(a),Z,ang+aim,e,fx))
    near=lambda x,ref: x-360*round((x-ref)/360)
    out[0]=K(0,*start[:3],near(start[3],out[1][4]))
    out.append(K(end,*start[:3],near(start[3],out[-1][4])))
    return out

SHEET=Image.open(os.path.join(HERE,'..','player-sheet-v5','player_sheet_v5.png')).convert('RGBA')
CELLP=SHEET.height//4; FOOT=59   # 시트 gen/sheet.py의 N, FOOT_LINE (2026-12-21 10:23 판)
def player(row,col): return SHEET.crop((col*CELLP,row*CELLP,(col+1)*CELLP,(row+1)*CELLP))
def body_col(v,t):
    """플레이어 공격 열(12~17)을 타격마다 한 번. 그 밖에는 대기(0~3)."""
    for h in MID[v][2]:
        q=t-(h-80)
        if 0<=q<280:
            acc=0
            for k,ms in enumerate((40,40,60,60,40,40)):
                acc+=ms
                if q<acc: return 12+k
    return (t//180)%4

def layers(v,d,keys,end,t):
    p,_=pose(keys,t); side=DIRS[d][1]
    amount=max(0,1-t/120) if t<end/2 else max(0,min(1,(t-(end-160))/160))
    back,front=aura(p,t//130,side,amount)
    return {'weapon':weapon(p),'fx':effects(keys,t),'back':back,'front':front,'shadow':shade(p)}, p[1]>6

CELL=272; BG=(74,90,46,255)
def compose(ls,behind,row,col):
    g=Image.new('RGBA',(W,H),BG)
    sh=ls['shadow'].copy(); sh.putalpha(sh.getchannel('A').point(lambda v:v*40//100)); g.alpha_composite(sh)
    ImageDraw.Draw(g).ellipse((CX-11,CY+GROUND-3,CX+11,CY+GROUND+3),fill=(48,58,32,255))
    order=['back','weapon','front','fx']
    if behind:
        for n in order: g.alpha_composite(ls[n])
    g.alpha_composite(player(row,col),(CX-CELLP//2,CY+GROUND-FOOT))
    if not behind:
        for n in order: g.alpha_composite(ls[n])
    m=(W-CELL)//2; return g.crop((m,m,m+CELL,m+CELL))

meta={}
for v in MID:
    end=MID[v][1]; n=end//DT+1; atk={}
    for d in DIRS:
        keys=keys_for(v,d); frames=[layers(v,d,keys,end,i*DT) for i in range(n)]; atk[d]=frames
        for name,prefix,tag in (('weapon','WPN',''),('shadow','WPN','_Shadow'),('fx','VFX','_Slash'),('back','VFX','_AuraBack'),('front','VFX','_AuraFront')):
            sheet=Image.new('RGBA',(W*n,H))
            for i,(ls,_) in enumerate(frames):
                assert {q for q in ls[name].get_flattened_data() if q[3]}<=ALLOWED
                b=ls[name].getbbox(); assert not b or (b[0]>0 and b[1]>0 and b[2]<W and b[3]<H),(v,d,name,i,b)
                sheet.paste(ls[name],(W*i,0))
            sheet.save(f'{HERE}/{prefix}_TravelerSword_Attack_{d}{tag}_{v}.png')
        meta[f'{v}_{d}']={'behind_body':[b for _,b in frames]}
    gif=[]
    for t in range(-520,end+520,DT):
        out=Image.new('RGBA',(CELL*4,CELL))
        for k,d in enumerate(DIRS):
            row,side=DIRS[d][0],DIRS[d][1]
            if 0<=t<=end:
                ls,beh=atk[d][t//DT]; col=body_col(v,t)
            else:
                i=((t+520)//130)%8; p=idle_pose(side,i); back,front=aura(p,i,side,1)
                ls={'weapon':weapon(p),'fx':blank(),'back':back,'front':front,'shadow':shade(p)}; beh=False; col=((t+520)//180)%4
            out.paste(compose(ls,beh,row,col),(CELL*k,0))
        dr=ImageDraw.Draw(out)
        for k,d in enumerate(DIRS): dr.text((CELL*k+6,6),f'{v} {d}',fill='white')
        gif.append(out.resize((CELL*8,CELL*2),Image.NEAREST).convert('RGB'))
    gif[0].save(f'{HERE}/preview_{v}.gif',save_all=True,append_images=gif[1:],duration=DT,loop=0)
    # 확인용: 대기 + 공격 프레임
    cols=8; pick=list(range(1,n,2))[:15]
    for d in ('S','E','N','W'):
        atk[d]
    s=Image.new('RGBA',(CELL*cols,CELL*2*4))
    for r,d in enumerate(DIRS):
        row,side=DIRS[d][0],DIRS[d][1]; p=idle_pose(side,0); back,front=aura(p,0,side,1)
        s.paste(compose({'weapon':weapon(p),'fx':blank(),'back':back,'front':front,'shadow':shade(p)},False,row,0),(0,CELL*2*r))
        for k,i in enumerate(pick):
            ls,beh=atk[d][i]; s.paste(compose(ls,beh,row,body_col(v,i*DT)),(CELL*((k+1)%cols),CELL*(2*r+(k+1)//cols)))
    s.save(f'{HERE}/frames_{v}.png')
    print(v,end,'ms')
json.dump({'frame':[W,H],'pivot':[CX,CY],'player_cell_offset':[33,29],'frame_ms':DT,'shadow_alpha':0.4,'sort':meta},open(f'{HERE}/timing.json','w'))
