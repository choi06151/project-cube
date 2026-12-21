# 여행자의 직검: 부유 비행형 기본 공격 3안(F1~F3), 홀드 특수기 3안(H1~H3). 오른쪽 방향. 실행: python gen.py
import os, math, json
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
# 검 그리기 함수는 선택된 v2에서 그대로 가져온다(모양 고정)
src=open(os.path.join(HERE,'..','traveler-sword-v2','gen.py'),encoding='utf-8').read()
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a'))
G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))
RED,ORG=c('8c1c24'),c('f0502a')
W,H=224,168; CX,CY=64,92; SQ=0.75; GROUND=30; DT=40
S=W  # v2 함수가 쓰는 이름
def blank(): return Image.new('RGBA',(W,H),(0,0,0,0))
exec(src[src.index('def outline(im):'):src.index('def arc(')].replace('range(S)','range(W)' ).replace('for y in range(W)','for y in range(H)')
     .replace('0<=x+i<S and 0<=y+j<S','0<=x+i<W and 0<=y+j<H'))

IDLE=(-30,0,-16,72)   # X(전방), D(지면 깊이), Z(높이), 화면 각도

def catmull(p0,p1,p2,p3,u):
    return 0.5*((2*p1)+(-p0+p2)*u+(2*p0-5*p1+4*p2-p3)*u*u+(-p0+3*p1-3*p2+p3)*u*u*u)
def ease(u,kind):
    if kind=='in': return u*u*u
    if kind=='out': return 1-(1-u)**3
    if kind=='lin': return u
    return u*u*(3-2*u)
def pose(keys,t):
    """keys: (ms, X, D, Z, ang, ease, fx). fx: 'cut'|'thrust'|'charge'|''  (그 키로 들어오는 구간)."""
    if t<=keys[0][0]: return keys[0][1:5],''
    if t>=keys[-1][0]: return keys[-1][1:5],''
    i=next(i for i in range(1,len(keys)) if t<=keys[i][0])
    a,b=keys[i-1],keys[i]; u=ease((t-a[0])/(b[0]-a[0]),b[5])
    p=keys[max(i-2,0)]; n=keys[min(i+1,len(keys)-1)]
    xyz=[catmull(p[k],a[k],b[k],n[k],u) if b[5]=='io' else a[k]+(b[k]-a[k])*u for k in (1,2,3)]
    return (*xyz, a[4]+(b[4]-a[4])*u), b[6]

def screen(p):
    X,D,Z,ang=p; return CX+X, CY-(D*SQ+Z), math.radians(ang)
def blade(p,k):
    x,y,a=screen(p); return (x+math.cos(a)*k, y-math.sin(a)*k)

def weapon(p):
    X,D,Z,ang=p; a=math.radians(ang)
    return sword(ang, X-math.cos(a)*25.5, D*SQ+Z-math.sin(a)*25.5)
def shade(p):
    X,D,Z,ang=p; a=math.radians(ang); im=blank(); d=ImageDraw.Draw(im)
    k=max(0.5,min(1,1-(Z+16)/80)); hx=max(5,abs(math.cos(a))*24*k)
    mx,my=CX+X, CY+GROUND-D*SQ
    for t in range(-20,21):
        u=t/20; w=max(1,(1-u*u)**0.5*3.2*k); x=mx+u*hx; y=my-u*math.sin(a)*math.copysign(6*k,math.cos(a))
        d.ellipse((x-w,y-w*0.6,x+w,y+w*0.6),fill=INK)
    return im

def star(d,x,y,r,col):
    d.line((x-r,y,x+r,y),fill=col); d.line((x,y-r,x,y+r),fill=col)
    if r>3: d.rectangle((x-1,y-1,x+1,y+1),fill=col)

def effects(keys,t):
    """검이 지나간 면을 리본으로 남긴다. 최근일수록 밝다."""
    im=blank(); d=ImageDraw.Draw(im)
    for age0,age1,col,inner in ((90,130,M1,18),(45,90,M2,10),(0,45,M3,6)):
        steps=8
        for s in range(steps):
            t1=t-age1+(age1-age0)*s/steps; t2=t1+(age1-age0)/steps
            if t1<0: continue
            p,fa=pose(keys,t1); q,fb=pose(keys,t2)
            if fb=='cut':
                d.polygon([blade(p,inner),blade(p,27),blade(q,27),blade(q,inner)],fill=col)
    p,fx=pose(keys,t)
    prev,_=pose(keys,max(0,t-DT*2))
    x,y,a=screen(p); px,py,_=screen(prev); L=math.hypot(x-px,y-py)
    if fx=='thrust' and L>6:
        ux,uy=(x-px)/L,(y-py)/L; tx,ty=blade(p,27)
        d.polygon([(tx+ux*16,ty+uy*16),(tx-ux*14-uy*10,ty-uy*14+ux*10),(tx-ux*4,ty-uy*4),(tx-ux*14+uy*10,ty-uy*14-ux*10)],fill=M2)
        d.polygon([(tx+ux*16,ty+uy*16),(tx-ux*6-uy*5,ty-uy*6+ux*5),(tx-ux*6+uy*5,ty-uy*6-ux*5)],fill=M3)
        for off,ln,col in ((-12,1.0,M2),(11,0.8,M1),(-4,1.5,M1)):
            d.line((x-uy*off,y+ux*off,x-uy*off-ux*min(L,60)*ln,y+ux*off-uy*min(L,60)*ln),fill=col,width=1)
    elif fx=='' and L>8:   # 베지 않고 날 때는 옅은 비행선
        for k,col in ((-4,M1),(5,M2)):
            a0=blade(prev,-20); a1=blade(p,-24); d.line((a0[0],a0[1]+k,a1[0],a1[1]+k),fill=col)
    elif fx=='charge':     # 빛 알갱이가 검으로 모인다
        for i in range(7):
            ph=((t/230)+i/7)%1; an=i*2.4+0.6; r=34*(1-ph)+8
            gx,gy=x+math.cos(an)*r, y+math.sin(an)*r*0.8
            star(d,round(gx),round(gy),1 if ph<0.5 else 2,G2 if i%2 else M3)
    return im

def K(t,X,D,Z,ang,e='io',fx=''): return (t,X,D,Z,ang,e,fx)
H0=lambda t: K(t,*IDLE)

ATTACK={
 # F1 회전 비행: 원반처럼 돌며 날아가 두 번 긁고, 회전을 멈추며 꽂는다
 'F1':[H0(0),K(120,-14,8,12,150,'out'),
       K(200,30,16,14,60,'in','cut'),K(280,56,-4,-6,-140,'lin','cut'),K(360,34,-18,-12,-300,'out','cut'),
       K(440,26,-6,-4,-440,'lin','cut'),K(520,58,8,6,-640,'lin','cut'),K(600,36,20,14,-760,'out','cut'),
       K(720,-4,0,2,-720,'out'),K(820,92,0,0,-720,'in','thrust'),K(900,100,0,2,-726,'out','thrust'),
       K(1040,40,14,26,-640,'io'),H0(1220)[:4]+(-648,'io','')],
 # F2 유영 참격: 캐릭터에서 멀리 떨어져 큰 곡선을 그리며 날이 앞서 베고 지나간다
 'F2':[H0(0),K(130,-8,18,26,130,'out'),
       K(220,46,10,16,35,'in','cut'),K(290,56,-14,-16,-75,'lin','cut'),K(370,34,-26,-22,-130,'out'),
       K(440,30,-24,-20,-60,'io'),K(520,58,-6,-4,20,'in','cut'),K(590,48,18,22,110,'lin','cut'),K(670,20,24,28,150,'out'),
       K(790,0,0,0,0,'io'),K(880,100,0,0,0,'in','thrust'),K(960,108,0,3,-6,'out','thrust'),
       K(1080,56,-16,20,40,'io'),H0(1240)],
 # F3 염력 순간 타격: 허공에 멈춰 떨다가 번개처럼 튕겨 벤다
 'F3':[H0(0),K(100,26,14,28,115,'out'),K(150,24,14,30,121),K(200,26,14,28,116),
       K(250,46,-10,-14,-65,'in','cut'),K(330,48,-14,-18,-76,'out'),K(380,36,-14,-16,-110),K(430,37,-13,-15,-104),
       K(480,54,14,24,75,'in','cut'),K(560,56,18,28,88,'out'),
       K(660,6,0,4,0,'io'),K(700,3,0,5,2),K(740,6,0,3,-2),K(790,106,0,0,0,'in','thrust'),K(900,110,0,1,3,'out'),
       K(1000,108,0,4,-4),H0(1180)],
}
# 홀드: 0~440ms 충전, 이후 돌진. dash=(시작ms, 끝ms, 전진px) — 게임에서는 플레이어가 이동한다
HOLD={
 # H1 회전 톱날: 앞에서 프로펠러처럼 돌며 충전, 도는 채로 밀고 나가며 탄을 튕긴다
 'H1':([H0(0),K(160,30,0,-4,200,'out'),K(440,32,0,-4,1080,'in','charge'),
        K(520,40,0,-4,1440,'lin','cut'),K(600,42,0,-4,1800,'lin','cut'),K(700,44,0,-4,2160,'lin','cut'),
        K(800,56,0,-2,2340,'out','cut'),K(940,30,12,18,2230,'io'),H0(1140)[:4]+(2232,'io','')],(440,700,60),600),
 # H2 조준 일섬: 뒤로 당겨 빛을 모은 뒤 일직선 돌진, 끝에서 위로 걷어 벤다
 'H2':([H0(0),K(180,-18,0,0,0,'out'),K(440,-30,0,0,0,'out','charge'),
        K(540,92,0,0,0,'in','thrust'),K(640,100,0,0,0,'out','thrust'),
        K(720,84,8,18,120,'out','cut'),K(820,70,12,24,150,'out'),K(960,24,8,14,100,'io'),H0(1140)],(460,580,70),520),
 # H3 앞세운 반달: 검을 세워 몸 앞을 막고 빛을 모은 뒤 넓게 휩쓸며 전진
 'H3':([H0(0),K(180,28,0,-2,92,'out'),K(440,26,0,0,98,'io','charge'),
        K(520,30,18,18,140,'out'),K(620,58,0,-4,0,'in','cut'),K(700,34,-22,-18,-120,'lin','cut'),
        K(820,14,-18,-14,-160,'out'),K(980,-12,0,2,-300,'io'),H0(1180)[:4]+(-288,'io','')],(480,660,56),590),
}

def disp(dash,t):
    if not dash: return 0
    a,b,dist=dash; u=min(1,max(0,(t-a)/(b-a))); return dist*(1-(1-u)**2)

ALLOWED={INK,INK2,M0,M1,M2,M3,W0,W1,W2,G0,G1,G2}
def build(name,keys,action,hit=None):
    n=keys[-1][0]//DT+1; out=[]
    for i in range(n):
        t=i*DT; p,fx=pose(keys,t); fxim=effects(keys,t)
        if hit and 0<=t-hit<120:    # 탄환 쳐내기 불꽃
            d=ImageDraw.Draw(fxim); x,y=blade(pose(keys,hit)[0],20); r=14-(t-hit)//12
            star(d,x+6,y,r,G2); star(d,x+6,y,r//2,M3)
            for dx,dy in ((1,1),(1,-1),(-1,1),(-1,-1)): d.line((x+6+dx*4,y+dy*4,x+6+dx*r,y+dy*r),fill=G1)
        out.append((weapon(p),fxim,shade(p)))
    for idx,prefix,tag in ((0,'WPN',''),(1,'VFX','_Slash'),(2,'WPN','_Shadow')):
        sheet=Image.new('RGBA',(W*n,H))
        for i,f in enumerate(out):
            assert {q for q in f[idx].get_flattened_data() if q[3]}<=ALLOWED
            if idx==0:
                b=f[0].getbbox(); assert b[0]>0 and b[1]>0 and b[2]<W and b[3]<H,(name,i,b)
            sheet.paste(f[idx],(W*i,0))
        sheet.save(f'{HERE}/{prefix}_TravelerSword_{action}_E{tag}_{name}.png')
    return out

BG=(98,112,84,255)
def compose(f,label,dx=0,bullet=None):
    g=Image.new('RGBA',(W+70,H),BG); d=ImageDraw.Draw(g); x=CX+dx
    d.ellipse((x-10,CY+GROUND-4,x+10,CY+GROUND+4),fill=(70,80,62,255))
    d.ellipse((x-11,CY-14,x+11,CY+8),fill=(128,128,136,255)); d.rectangle((x-9,CY+4,x+9,CY+GROUND),fill=(128,128,136,255))
    sh=f[2].copy(); sh.putalpha(sh.getchannel('A').point(lambda v:v*35//100))
    g.alpha_composite(sh,(round(dx),0)); g.alpha_composite(f[1],(round(dx),0)); g.alpha_composite(f[0],(round(dx),0))
    if bullet:
        bx,by=bullet; d.ellipse((bx-4,by-4,bx+4,by+4),fill=ORG,outline=RED)
    d.text((4,4),label,fill='white'); return g

def render(sets,fname,holds):
    total=max(len(v[0])*DT for v in sets.values())+600
    gif=[]
    for t in range(0,total,DT):
        cells=[]
        for name,(frames,dash,hit,keys) in sets.items():
            tt=t-240; i=min(max(tt//DT,0),len(frames)-1); dx=disp(dash,tt); bullet=None
            if holds:
                if tt>=len(frames)*DT: dx=dash[2]
                hp=pose(keys,hit)[0]; hx=blade(hp,20)[0]+disp(dash,hit)+8; hy=blade(hp,20)[1]
                q=tt-hit
                if -360<q<0: bullet=(hx-q*0.35,hy)
                elif 0<=q<240: bullet=(hx+q*0.25,hy-q*0.45)
            cells.append(compose(frames[i],name,dx,bullet))
        o=Image.new('RGBA',((W+70)*3,H))
        for k,cell in enumerate(cells): o.paste(cell,((W+70)*k,0))
        ImageDraw.Draw(o).line([(W+70,0),(W+70,H)],fill='black'); ImageDraw.Draw(o).line([((W+70)*2,0),((W+70)*2,H)],fill='black')
        gif.append(o.resize((o.width*2,H*2),Image.NEAREST).convert('RGB'))
    gif[0].save(f'{HERE}/{fname}.gif',save_all=True,append_images=gif[1:],duration=DT,loop=0)

atk={n:(build(n,k,'Attack'),None,None,k) for n,k in ATTACK.items()}
hold={n:(build(n,k,'Special',hit),dash,hit,k) for n,(k,dash,hit) in HOLD.items()}
render(atk,'preview_attack',False); render(hold,'preview_special',True)
json.dump({'frame':[W,H],'pivot':[CX,CY],'frame_ms':DT,'dash':{n:HOLD[n][1] for n in HOLD},'shadow_alpha':0.35},open(f'{HERE}/timing.json','w'))
# 확인용 시트: 안마다 2프레임 간격
for fname,sets in (('frames_attack',atk),('frames_special',hold)):
    cols=8; rows=[]
    for name,(frames,*_) in sets.items():
        pick=list(range(1,len(frames),2))[:16]
        row=Image.new('RGBA',((W+70)*cols,H*2),BG)
        for k,i in enumerate(pick): row.paste(compose(frames[i],f'{name} {i*DT}ms'),((W+70)*(k%cols),H*(k//cols)))
        rows.append(row)
    s=Image.new('RGBA',(rows[0].width,H*6))
    for r,row in enumerate(rows): s.paste(row,(0,H*2*r))
    s.save(f'{HERE}/{fname}.png')
for n,v in list(atk.items())+list(hold.items()): print(n,len(v[0])*DT,'ms')
