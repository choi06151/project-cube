# 여행자의 직검(A / 모션 A1) 부유 세트: 대기, 8방향 3연속 베기, 바닥 그림자. 실행: python gen.py
import os, math, json
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a'))
G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))
S=176; CX=CY=88; SQ=0.75          # 프레임 크기, 피벗(조종 중심), 쿼터뷰 세로 압축
GROUND=30                          # 피벗에서 지면까지(px) PROVISIONAL
def blank(): return Image.new('RGBA',(S,S),(0,0,0,0))

def ground_to_screen(a):
    """지면 평면의 각도 → 화면 각도(쿼터뷰 압축 반영)."""
    r=math.radians(a); return math.degrees(math.atan2(math.sin(r)*SQ,math.cos(r)))

def outline(im):
    src=im.copy().load(); px=im.load()
    for y in range(S):
        for x in range(S):
            if src[x,y][3]: continue
            n=[(i,j) for i,j in((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+i<S and 0<=y+j<S and src[x+i,y+j][3]]
            if n: px[x,y]=INK2 if all(i>0 or j>0 for i,j in n) else INK
    return im

_cache={}
def sword(sang,gx,gy):
    """sang: 화면 각도. (gx,gy): 피벗 기준 자루끝 위치(px, y 위가 +)."""
    key=(round(sang,2),round(gx),round(gy))
    if key in _cache: return _cache[key]
    a=math.radians(sang); ux,uy=math.cos(a),math.sin(a)
    px0,py0=CX+round(gx), CY-round(gy)
    nx,ny=uy,-ux; flip=-1 if (-nx+ny)>0 else 1
    im=blank(); p=im.load()
    for y in range(S):
        for x in range(S):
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
    _cache[key]=outline(im); return _cache[key]

def arc(a0,a1,r0,r1,age):
    im=blank(); p=im.load(); span=a1-a0; start=(0.0,0.35,0.68)[age]
    for y in range(S):
        for x in range(S):
            dx,dy=x-CX,(CY-y)/SQ
            r=math.hypot(dx,dy); ang=math.degrees(math.atan2(dy,dx)); k=None
            for w in (-720,-360,0,360,720):
                q=(ang+w-a0)/span
                if 0<=q<=1: k=q; break
            if k is None or k<start: continue
            q=(k-start)/(1-start); th=(r1-r0)*(q**0.8)*(1,0.7,0.35)[age]
            if not (r1-th<=r<=r1): continue
            d=(r1-r)/max(th,1)
            if age==0: p[x,y]=M3 if d<0.4 else (M2 if d<0.75 else M1)
            elif age==1: p[x,y]=M2 if d<0.5 else M1
            else: p[x,y]=M1
    return im

def pt(a,u,v):
    """조준 방향 a(지면 각도)의 지역 좌표 → 화면."""
    r=math.radians(a)
    return (CX+u*math.cos(r)-v*math.sin(r), CY-(u*math.sin(r)+v*math.cos(r))*SQ)

def thrust(a,age):
    im=blank(); d=ImageDraw.Draw(im); r0,r1=10,70
    def wedge(pts,col): d.polygon([pt(a,u,v) for u,v in pts],fill=col)
    def line(u0,u1,v,col,wd): d.line((*pt(a,u0,v),*pt(a,u1,v)),fill=col,width=wd)
    if age==0:
        wedge([(r0,0),(r1-24,-12),(r1+14,0),(r1-24,12)],M2)
        wedge([(r0+20,0),(r1-18,-7),(r1+14,0),(r1-18,7)],M3)
        line(r0-8,r1-30,-15,M2,2); line(r0,r1-36,15,M1,2)
    elif age==1:
        wedge([(r1-12,-9),(r1+16,0),(r1-12,9),(r1,0)],M2)
        line(r0,r1-14,-12,M2,1); line(r0+8,r1-20,12,M1,1)
    else: wedge([(r1+2,-6),(r1+16,0),(r1+2,6),(r1+10,0)],M1)
    return im

def streak(prev,cur):
    """부유 이동선: 직전 위치에서 지금 위치 쪽으로 남는 짧은 선."""
    im=blank(); d=ImageDraw.Draw(im)
    (x0,y0),(x1,y1)=prev,cur; L=math.hypot(x1-x0,y1-y0)
    if L<9: return im
    ux,uy=(x1-x0)/L,(y1-y0)/L
    for off,a,b,col in ((-5,0.05,0.6,M1),(4,0.2,0.8,M2)):
        d.line((CX+x0+(x1-x0)*a-uy*off, CY-(y0+(y1-y0)*a+ux*off),
                CX+x0+(x1-x0)*b-uy*off, CY-(y0+(y1-y0)*b+ux*off)),fill=col)
    return im

def shadow(sang,gx,gy,height):
    """검의 지면 투영. 높을수록 작아진다(옅기는 렌더러 알파로)."""
    im=blank(); d=ImageDraw.Draw(im); a=math.radians(sang)
    mx=CX+gx+math.cos(a)*25; my=CY-(gy+math.sin(a)*25)+height
    k=max(0.55,1-(height-GROUND)/40); hx=max(5,abs(math.cos(a))*24*k); tilt=math.sin(a)*math.copysign(8*k,math.cos(a))
    for t in range(-20,21):
        u=t/20; w=max(1,(1-u*u)**0.5*3.2*k)
        x=mx+u*hx; y=my-u*tilt*SQ
        d.ellipse((x-w,y-w*0.6,x+w,y+w*0.6),fill=INK)
    return im

# 대기: 플레이어 뒤쪽 어깨 높이에서 둥실거린다. (오른쪽을 볼 때 기준)
IDLE_ANG=72; IDLE_POS=(-30,-16)
BOB=[0,1,3,4,4,3,1,0]; TILT=[0,1,2,3,2,1,0,-1]; IDLE_MS=130
def hover(side,i):
    """side: +1 오른쪽, -1 왼쪽(좌우 대칭)."""
    ang=IDLE_ANG+TILT[i]; x,y=IDLE_POS; y+=BOB[i]
    if side<0: ang=180-ang; x=-x
    return ang,x,y,GROUND+BOB[i]*2

# A1: (지면 각도, 뻗는 거리, 뒤로 밀림(x,y), 뜬 높이 추가, ms, 효과) — 조준 0도 기준
ATTACK=[
 (100, 6,(-14,4), 6,60,None),            # 떠 있던 자리에서 빨려오듯 출발
 (128, 2,(-6,8),  8,60,None),            # 당겨 모으기
 (-55,14,(0,0),   0,40,('arc',125,-55,0)),
 (-78,10,(0,0),   2,60,('arc',125,-55,1)),
 (-100,8,(-4,-6), 4,50,None),            # 지나쳐 흘러감
 (75, 14,(0,0),   0,40,('arc',-95,75,0)),
 (98, 10,(0,0),   2,60,('arc',-95,75,1)),
 (12, -20,(0,0),  4,90,None),            # 뒤로 물러나 조준
 (0,  20,(0,0),   0,40,('thrust',0)),
 (0,  24,(0,0),   0,70,('thrust',1)),
 (-6, 26,(0,4),   4,80,('thrust',2)),    # 관성으로 더 미끄러짐
]
RETURN=[(0.35,60),(0.75,60),(1.12,70),(1.0,90)]   # 대기 위치로 복귀(살짝 지나쳤다가 정착)

# 방향: (조준 각도, 좌우 대칭 여부)
DIRS={'E':(0,False),'NE':(45,False),'N':(90,False),'NW':(45,True),'W':(0,True),'SW':(-45,True),'S':(-90,False),'SE':(-45,False)}
def mir(a,m): return 180-a if m else a

def build(name):
    base,m=DIRS[name]; side=-1 if m else 1; frames=[]
    start=hover(side,0); prev=(start[1],start[2])
    frames.append((sword(*start[:3]),blank(),shadow(*start[:3],start[3]),50))
    last=None
    for ang,reach,(ox,oy),lift,ms,fx in ATTACK:
        g=mir(ang+base,m); sang=ground_to_screen(g); r=math.radians(g)
        bx,by=pt(mir(base,m),0,0)
        rb=math.radians(mir(base,m))
        # 뒤로 밀림(ox,oy)은 조준 방향 기준
        offx=ox*math.cos(rb)-oy*math.sin(rb)*side; offy=(ox*math.sin(rb)+oy*math.cos(rb)*side)*SQ
        gx=math.cos(r)*reach+offx; gy=math.sin(r)*reach*SQ+offy
        trail=blank()
        if fx and fx[0]=='arc': trail=arc(mir(fx[1]+base,m),mir(fx[2]+base,m),34,66,fx[3])
        elif fx: trail=thrust(mir(base,m),fx[1])
        else: trail=streak(prev,(gx,gy))
        frames.append((sword(sang,gx,gy),trail,shadow(sang,gx,gy,GROUND+lift),ms))
        prev=(gx,gy); last=(sang,gx,gy,GROUND+lift)
    sang,gx,gy,h=last
    diff=(start[0]-sang+180)%360-180
    for k,ms in RETURN:
        a=sang+diff*k; x=gx+(start[1]-gx)*k; y=gy+(start[2]-gy)*k; hh=h+(start[3]-h)*min(k,1)
        frames.append((sword(a,x,y),streak(prev,(x,y)) if k<0.8 else blank(),shadow(a,x,y,hh),ms))
        prev=(x,y)
    return frames

ALLOWED={INK,INK2,M0,M1,M2,M3,W0,W1,W2,G0,G1,G2}
def save(frames,action,d):
    n=len(frames)
    for idx,prefix,suffix in ((0,'WPN',''),(1,'VFX','Slash'),(2,'WPN','Shadow')):
        if action=='Idle' and suffix=='Slash': continue
        sheet=Image.new('RGBA',(S*n,S))
        for i,f in enumerate(frames):
            assert {p for p in f[idx].get_flattened_data() if p[3]}<=ALLOWED
            b=f[idx].getbbox()
            assert not b or (b[0]>0 and b[1]>0 and b[2]<S and b[3]<S), f'clipped {action} {d} {prefix}{suffix} {i} {b}'
            sheet.paste(f[idx],(S*i,0))
        tag=f'_{suffix}' if suffix else ''
        sheet.save(f'{HERE}/{prefix}_TravelerSword_{action}_{d}{tag}.png')

idle={}
for side,d in ((1,'E'),(-1,'W')):
    idle[d]=[(sword(*hover(side,i)[:3]),blank(),shadow(*hover(side,i)[:3],hover(side,i)[3]),IDLE_MS) for i in range(8)]
    save(idle[d],'Idle',d)
attack={d:build(d) for d in DIRS}
for d,f in attack.items(): save(f,'Attack',d)
json.dump({'frame':[S,S],'pivot':[CX,CY],'idle_ms':[IDLE_MS]*8,'attack_ms':[f[3] for f in attack['E']],'shadow_alpha':0.35},
          open(f'{HERE}/timing.json','w'))

# 미리보기 GIF: 3x3 나침반 배치, 가운데는 대기만. 회색 인형은 크기 확인용 임시 자리표시(플레이어 미확정)
BG=(98,112,84,255)
def compose(f,label):
    g=Image.new('RGBA',(S,S),BG); d=ImageDraw.Draw(g)
    d.ellipse((CX-10,CY+GROUND-4,CX+10,CY+GROUND+4),fill=(70,80,62,255))
    d.ellipse((CX-11,CY-14,CX+11,CY+8),fill=(128,128,136,255)); d.rectangle((CX-9,CY+4,CX+9,CY+GROUND),fill=(128,128,136,255))
    sh=f[2].copy(); sh.putalpha(sh.getchannel('A').point(lambda v:v*35//100)); g.alpha_composite(sh)
    g.alpha_composite(f[1]); g.alpha_composite(f[0]); d.text((4,4),label,fill='white'); return g
def at(seq,t):
    acc=0
    for f in seq:
        acc+=f[3]
        if t<acc: return f
    return seq[-1]
LEAD=8*IDLE_MS; atk=sum(f[3] for f in attack['E']); total=LEAD+atk+LEAD
GRID=[['NW','N','NE'],['W','IDLE','E'],['SW','S','SE']]
gif=[]
for t in range(0,total,20):
    out=Image.new('RGBA',(S*3,S*3))
    for r,row in enumerate(GRID):
        for k,d in enumerate(row):
            side='W' if DIRS.get(d,(0,False))[1] else 'E'
            if d=='IDLE': f=idle['E'][(t//IDLE_MS)%8]
            elif LEAD<=t<LEAD+atk: f=at(attack[d],t-LEAD)
            else: f=idle[side][(t//IDLE_MS)%8]
            out.paste(compose(f,d),(S*k,S*r))
    gif.append(out.resize((S*6,S*6),Image.NEAREST).convert('RGB'))
gif[0].save(f'{HERE}/preview.gif',save_all=True,append_images=gif[1:],duration=20,loop=0)

n=len(attack['E']); sheet=Image.new('RGBA',(S*8,S*((n+7)//8)*1*3))
for r,d in enumerate(('E','N','W')):
    for i,f in enumerate(attack[d]): sheet.paste(compose(f,f'{d}{i}'),(S*(i%8),S*(r*((n+7)//8)+i//8)))
sheet=sheet.crop((0,0,S*8,S*((n+7)//8)*3)); sheet.save(f'{HERE}/frames.png')
print('frames',n,'attack ms',atk)
