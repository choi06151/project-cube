# 여행자의 직검 게임 그림의 그리기 코드. export_game.py 가 exec 로 불러 쓴다.
# 2026-12-21 후보 traveler-sword-v10/v7 에서 게임에 쓰는 부분만 옮겼다. 이제 여기가 원본이다.
# 직검 v9: 스타일리시 액션 3안(X 일섬 / Y 난무 / Z 강타) × (기본 3연 + 홀드 특수기) × 4방향.
# 팔을 덧그리지 않고 시트 그림 전체를 웅크림·늘임·기울임·돌기·도약으로 연기한다. 프레임은 모두 구워 둔다. 실행: python gen.py
import os, math, json, importlib.util
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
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

W=H=500; CX=CY=250; SQ=0.75; GROUND=30; N=64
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


spec=importlib.util.spec_from_file_location('psheet',os.path.join(HERE,'..','..','candidates','player-sheet-v5','gen','sheet.py'))
ps=importlib.util.module_from_spec(spec); spec.loader.exec_module(ps)
views=ps.cut(); MIR=Image.Transpose.FLIP_LEFT_RIGHT
_w=max(x for x,_ in views['left']); flipped={(_w-x,y):col for (x,y),col in views['left'].items()}
FACE={'S':270,'E':0,'N':90,'W':180}; BYANG={270:'S',0:'E',90:'N',180:'W'}
BC=120; BFOOT=96            # 몸 프레임 크기와 발 선

def B(fwd=0,hop=0,sx=1.0,sy=1.0,lean=0,stream=0,bob=0,lift=0,stride=0,turn=0):
    return dict(fwd=fwd,hop=hop,sx=sx,sy=sy,lean=lean,stream=stream,bob=bob,lift=lift,stride=stride,turn=turn)
_body={}
def body(aim,b):
    face=(aim+90*b['turn'])%360; d=BYANG[face]
    lean=b['lean']; sx,sy=b['sx'],b['sy']; ca=math.cos(math.radians(aim)); sa=math.sin(math.radians(aim))
    shear=lean*ca; sy=sy*(1+0.007*lean*sa)
    key=(d,b['bob'],b['stream'],b['lift'],b['stride'],round(sx,2),round(sy,2),round(shear,1))
    if key in _body: return _body[key]
    p=ps.pose(bob=b['bob'],stream=b['stream'],lift_a=b['lift'],stride=b['stride'])
    im=(ps.frame(views['front'],False,p) if d=='S' else ps.frame(views['right'],True,p) if d=='E'
        else ps.frame(views['back'],False,p) if d=='N' else ps.frame(flipped,True,p).transpose(MIR))
    w,h=round(ps.N*sx),round(ps.N*sy); im=im.resize((w,h),Image.NEAREST); foot=round(ps.FOOT_LINE*sy)
    out=Image.new('RGBA',(BC,BC))
    for y in range(h):          # 줄 단위 밀기: 구멍 없이 몸 전체가 기운다
        row=im.crop((0,y,w,y+1)); off=round(shear*max(0,foot-y)/55)
        out.paste(row,((BC-w)//2+off,BFOOT-foot+y),row)
    _body[key]=out; return out

def silhouette(im,col):
    s=Image.new('RGBA',im.size,col); out=Image.new('RGBA',im.size); out.paste(s,(0,0),im.getchannel('A')); return out

class Ctx:
    def __init__(s,d): s.d=d; s.aim=FACE[d]; s.m=-1 if d=='W' else 1
    def g(s,f,l):               # 조준 기준(앞 f, 왼쪽 l) → 지면 (x, 깊이)
        a=math.radians(s.aim); l*=s.m
        return f*math.cos(a)-l*math.sin(a), f*math.sin(a)+l*math.cos(a)
    def pt(s,f,l,z):
        x,dp=s.g(f,l); return (CX+x, CY-dp*SQ-z)

# 레퍼런스 시트 배치: 무기 = 등 뒤쪽, 삼면 코어(큐브) = 바라보는 쪽. (화면 x, 지면 깊이)
WPOS={270:(-30,8),0:(-30,6),90:(30,-6),180:(30,6)}
CPOS={a:(-x*0.9,4) for a,(x,_) in WPOS.items()}
def cube_img():
    """자리표시 삼면 코어(보라). 확정 디자인 아님."""
    im=Image.new('RGBA',(17,19),(0,0,0,0)); d=ImageDraw.Draw(im)
    top,left,right=(242,200,255,255),(106,47,176,255),(180,92,240,255)
    d.polygon([(8,1),(15,5),(8,9),(1,5)],fill=top); d.polygon([(1,5),(8,9),(8,17),(1,13)],fill=right); d.polygon([(8,9),(15,5),(15,13),(8,17)],fill=left)
    for p in (((8,1),(15,5)),((15,5),(15,13)),((15,13),(8,17)),((8,17),(1,13)),((1,13),(1,5)),((1,5),(8,1))): d.line(p,fill=INK)
    d.line((8,9,8,17),fill=INK2); d.line((1,5,8,9),fill=INK2); d.line((8,9,15,5),fill=INK2); d.point((5,5),fill=M3)
    return im
CUBE=cube_img()
def sword_screen(c,sw):
    """(x, 깊이, 높이, 화면각). sw=(f,l,z,조준 기준 각) 또는 ('idle', f, i)."""
    if sw[0]=='idle':
        _,root,i=sw; x,dp=WPOS[c.aim]; rx,rd=c.g(root,0); bob=[0,0,1,2,2,2,1,0][i%8]
        return (x+rx, dp+rd, 3+bob*2-2, 282 if x<0 else 258)
    if sw[0]=='abs': return sw[1:]
    f,l,z,ang=sw; x,dp=c.g(f,l); return (x,dp,z,c.aim+ang*c.m)

# ---------- 효과 ----------
def crescent(c,layers,cf,z,r,th,a0,a1,stage,tilt=0):
    """양끝이 뾰족한 초승달. a0→a1(칼끝). 바깥에 어두운 테, 흰 몸통, 금빛 안쪽."""
    n=48
    def P(q,rad):
        a=math.radians(a0+(a1-a0)*q); return (c.pt(cf+rad*math.cos(a), rad*math.sin(a), z+tilt*math.sin(a)), c.g(cf+rad*math.cos(a), rad*math.sin(a))[1])
    lo=(0.0,0.3,0.62)[stage]; k=(1,0.62,0.3)[stage]
    width=lambda q: th*k*max(0,q-lo)/(1-lo)*max(0,1-max(0,(q-0.82)/0.18)**2)**0.5 if q>lo else 0
    cols=((0.0,0.45,M3),(0.45,0.75,G2),(0.75,1.0,G1)) if stage==0 else ((0.0,0.5,M2),(0.5,1.0,M1))
    for i in range(n):
        q0,q1=i/n,(i+1)/n
        if q1<=lo: continue
        if stage==2 and (i//3)%2: continue
        depth=P((q0+q1)/2,r)[1]-c.g(cf,0)[1]
        d=ImageDraw.Draw(layers['back' if depth>10 else 'front'])
        w0,w1=width(q0),width(q1)
        for u,v,col in cols:
            d.polygon([P(q0,r-w0*u)[0],P(q1,r-w1*u)[0],P(q1,r-w1*v)[0],P(q0,r-w0*v)[0]],fill=col)
        if stage==0 and w0>2: d.line([P(q0,r+1)[0],P(q1,r+1)[0]],fill=INK2)
def spindle(c,layers,p0,p1,wd,stage):
    """p=(f,l,z). 양끝이 뾰족한 긴 일섬선."""
    d=ImageDraw.Draw(layers['front']); a=c.pt(*p0); b=c.pt(*p1)
    L=math.hypot(b[0]-a[0],b[1]-a[1]) or 1; nx,ny=-(b[1]-a[1])/L,(b[0]-a[0])/L
    m=(a[0]+(b[0]-a[0])*0.68,a[1]+(b[1]-a[1])*0.68); wd=wd*(1,0.55,0.25)[stage]
    for k,col in (((1.7,INK2),(1.2,G1),(0.55,M3)) if stage==0 else ((1.0,M2),(0.45,M3)) if stage==1 else ((1.0,M1),)):
        d.polygon([a,(m[0]+nx*wd*k,m[1]+ny*wd*k),b,(m[0]-nx*wd*k,m[1]-ny*wd*k)],fill=col)
def burst(c,layers,f,l,z,r,seed=0):
    d=ImageDraw.Draw(layers['front']); x,y=c.pt(f,l,z)
    for i in range(10):
        a=i*math.tau/10+seed*0.7; rr=r*(1.0 if i%2 else 0.55)
        d.polygon([(x+math.cos(a)*rr,y+math.sin(a)*rr),(x+math.cos(a+1.45)*r*0.14,y+math.sin(a+1.45)*r*0.14),
                   (x+math.cos(a-1.45)*r*0.14,y+math.sin(a-1.45)*r*0.14)],fill=G2 if i%2 else M3)
    d.ellipse((x-r*0.22,y-r*0.22,x+r*0.22,y+r*0.22),fill=M3)
def ring(c,layers,f,r,stage):
    x,y=c.pt(f,0,-GROUND+2); box=(x-r,y-r*0.45,x+r,y+r*0.45)
    for a0,a1,l in ((180,360,'back'),(0,180,'front')):
        d=ImageDraw.Draw(layers[l])
        if stage==0: d.arc(box,a0,a1,fill=M3,width=4); d.arc((box[0]+4,box[1]+2,box[2]-4,box[3]-2),a0,a1,fill=G1,width=2)
        else:
            for s in range(a0,a1,30): d.arc(box,s,s+16,fill=M2 if stage==1 else M1,width=2 if stage==1 else 1)
def shards(c,layers,f,l,z,r,stage):
    d=ImageDraw.Draw(layers['front']); x,y=c.pt(f,l,z)
    for i in range(14):
        a=i*2.4; rr=r*(0.6+(i%3)*0.22)*(1+stage*0.35); px,py=x+math.cos(a)*rr,y+math.sin(a)*rr*0.7+stage*stage*3
        col=(M3,G2,G1)[(i+stage)%3]
        if stage<2: d.line((px,py,px+math.cos(a)*(6-stage*3),py+math.sin(a)*(4-stage*2)),fill=col,width=2 if i%3==0 else 1)
        else: d.point((px,py),fill=col)
def dust(c,layers,f,stage):
    d=ImageDraw.Draw(layers['back'])
    for i,(df,dl) in enumerate(((-8,9),(-12,-8),(-18,2),(-4,-12))):
        x,y=c.pt(f+df-stage*6,dl*(1+stage*0.4),-GROUND+2+stage*2+i%2*2); r=4-stage-(i%2)
        if r>0: d.ellipse((x-r,y-r*0.7,x+r,y+r*0.7),fill=M1 if i%2 else M2,outline=INK2)
def glints(c,layers,sx,sy,ph):
    d=ImageDraw.Draw(layers['front'])
    for i in range(9):
        q=(ph+i/9)%1; a=i*2.4; r=38*(1-q)+6; x,y=sx+math.cos(a)*r, sy+math.sin(a)*r*0.8
        d.line((x,y,x+math.cos(a)*(8*(1-q)+1),y+math.sin(a)*(6*(1-q)+1)),fill=G2 if i%2 else M3)
    R=4+int(ph*5); d.line((sx-R*2,sy,sx+R*2,sy),fill=M3); d.line((sx,sy-R,sx,sy+R),fill=G2)

FX={'cres':crescent,'line':spindle,'burst':burst,'ring':ring,'shards':shards,'dust':dust}
def F(ms,sw,b,fx=(),ghost=0,after=0,shake=0,charge=None,aura=0): return dict(ms=ms,sw=sw,b=b,fx=list(fx),ghost=ghost,after=after,shake=shake,charge=charge,aura=aura)
def I(ms,i,root=0,**k): return F(ms,('idle',root,i),B(fwd=root,bob=(i//2)%2),aura=1,**k)

# ---------- X 일섬: 멈춤과 순간 베기 ----------
X_ATK=[
 F(70,(-18,14,2,150),B(sy=.95,lean=-3)),
 F(110,(-26,18,-4,165),B(sx=1.06,sy=.9,lean=-6,stream=0,bob=1),[('dust',(-4,0))]),
 F(30,(54,-20,6,-55),B(fwd=12,sx=1.1,sy=.92,lean=8,stream=3,stride=3),[('cres',(10,2,66,24,150,-60,0,8))],ghost=2,after=1,shake=2),
 F(100,(56,-22,6,-62),B(fwd=16,sy=.94,lean=7,stream=3,stride=3),[('cres',(10,2,68,20,150,-64,0,8)),('burst',(70,-8,6,20))]),
 F(50,(50,-24,6,-85),B(fwd=16,lean=4,stream=2),[('cres',(10,2,70,20,150,-64,1,8))]),
 F(80,(34,-26,-2,-135),B(fwd=16,sx=1.05,sy=.91,lean=-4,bob=1)),
 F(30,(56,22,20,65),B(fwd=26,sx=.92,sy=1.09,lean=7,stream=3,lift=1),[('cres',(26,4,64,24,-130,70,0,22))],ghost=2,after=1,shake=2),
 F(100,(52,24,24,75),B(fwd=28,sx=.94,sy=1.06,lean=5,stream=2,lift=1),[('cres',(26,4,66,20,-130,74,0,22)),('burst',(80,6,18,20,1))]),
 F(50,(40,20,28,100),B(fwd=28,lean=1,stream=1),[('cres',(26,4,68,20,-130,74,1,22))]),
 F(150,(-4,6,16,0),B(fwd=24,sx=1.09,sy=.86,lean=-7,bob=1),[('dust',(22,0))],charge=.5),
 F(30,(120,0,4,0),B(fwd=62,sx=1.14,sy=.86,lean=12,stream=3,stride=3),[('line',((-4,0,4),(158,0,4),9,0)),('dust',(40,0))],ghost=3,after=2,shake=3),
 F(90,(128,0,4,0),B(fwd=70,sy=.92,lean=9,stream=3,stride=3),[('line',((14,0,4),(166,0,4),7,0)),('burst',(140,0,4,26))],after=1),
 F(60,(130,0,4,-4),B(fwd=72,lean=5,stream=2),[('line',((60,0,4),(168,0,4),6,1)),('line',((100,-30,-14),(160,28,26),7,0)),('line',((104,30,-10),(156,-28,28),7,0)),('ring',(132,22,0))],shake=3),
 F(80,(112,10,18,50),B(fwd=72,stream=1),[('shards',(132,0,6,22,0)),('ring',(132,30,1)),('line',((100,-30,-14),(160,28,26),7,1))]),
 F(70,(86,18,32,140),B(fwd=72,sy=1.03),[('shards',(132,0,6,22,1)),('ring',(132,36,2))],ghost=2),
 F(70,(56,26,20,230),B(fwd=72),[('shards',(132,0,6,22,2))],ghost=2),
]
X_SP=[
 F(80,(-10,16,4,160),B(sy=.93,lean=-4)),
 F(110,(-20,12,2,180),B(sx=1.07,sy=.88,lean=-7,bob=1),charge=.15),
 F(110,(-24,12,2,180),B(sx=1.09,sy=.85,lean=-8,bob=1),charge=.5),
 F(120,(-26,12,3,180),B(sx=1.1,sy=.84,lean=-9,bob=1),charge=.9),
 F(30,(140,-14,6,-10),B(fwd=110,sx=1.2,sy=.82,lean=14,stream=3,stride=3),[('line',((-20,0,6),(178,0,6),12,0)),('dust',(30,0))],ghost=3,after=3,shake=4),
 F(120,(142,-16,6,-20),B(fwd=118,sy=.9,lean=10,stream=3,stride=3),[('line',((0,0,6),(180,0,6),8,0)),('burst',(70,0,6,24))],after=2),
 F(80,(138,-18,8,-30),B(fwd=120,sy=.92,lean=4,stream=2),[('line',((20,-22,-12),(70,24,30),7,0))],shake=2),
 F(60,(136,-18,10,-30),B(fwd=120,stream=1),[('line',((20,-22,-12),(70,24,30),7,1)),('line',((50,26,-14),(104,-22,30),8,0)),('burst',(74,0,8,18,1))],shake=2),
 F(60,(132,-10,14,20),B(fwd=120),[('line',((50,26,-14),(104,-22,30),8,1)),('line',((80,-20,4),(150,18,12),9,0)),('ring',(100,34,0))],shake=4),
 F(90,(118,6,22,90),B(fwd=120),[('line',((80,-20,4),(150,18,12),9,1)),('shards',(90,0,8,30,0)),('ring',(100,46,1))]),
 F(80,(100,18,28,170),B(fwd=120),[('shards',(90,0,8,30,1)),('ring',(100,54,2))],ghost=2),
]
def timeline(seq):
    """앞 대기 → 동작 → 검 복귀 → 대기."""
    end=seq[-1]; root=end['b']['fwd']
    head=[I(110,i) for i in range(5)]
    last=end['sw']
    back=[F(60,('ret',last,root,.45),B(fwd=root,bob=0),ghost=2),F(60,('ret',last,root,.85),B(fwd=root),ghost=2),F(70,('ret',last,root,1.08),B(fwd=root))]
    return head+seq+back+[I(110,i,root) for i in range(6)], len(head), len(head)+len(seq)+len(back)

def resolve(c,sw,i):
    if sw[0]!='ret': return sword_screen(c,sw)
    _,last,root,k=sw; a=sword_screen(c,last); b=sword_screen(c,('idle',root,0))
    ang=a[3]+(((b[3]-a[3]+180)%360)-180)*k
    return (a[0]+(b[0]-a[0])*k, a[1]+(b[1]-a[1])*k, a[2]+(b[2]-a[2])*k+math.sin(min(k,1)*math.pi)*12, ang)

def render(c,seq):
    out=[]; hist=[]; bhist=[]
    for i,f in enumerate(seq):
        x,dp,z,ang=resolve(c,f['sw'],i); sx,sy=CX+x, CY-dp*SQ-z
        rx,rd=c.g(f['b']['fwd'],0); bx,by=round(CX+rx-BC/2), round(CY-rd*SQ+GROUND-BFOOT-f['b']['hop'])
        bim=body(c.aim,f['b'])
        L={k:blank() for k in ('back','weapon','front','shadow','after','cube')}
        cx_,cd=f.get('cube') or CPOS[c.aim]; cz=16+[0,1,2,3,3,2,1,0][(i//2+3)%8]+f['b']['hop']
        L['cube'].alpha_composite(CUBE,(round(CX+rx+cx_)-8, round(CY-(rd+cd)*SQ-cz)-9))
        if f['after'] and bhist:       # 몸 잔상: 직전 위치의 단색 실루엣
            px,py,pim=bhist[-1]
            for k in range(f['after'],0,-1):
                q=k/(f['after']+1)
                L['after'].alpha_composite(silhouette(pim,M0 if k==1 else INK2),(round(bx+(px-bx)*q-(bx-px)*0.1*k),round(by+(py-by)*q)))
        if f['ghost'] and hist:        # 검 잔상
            px,py,pa=hist[-1]
            for k in range(f['ghost'],0,-1):
                q=k/(f['ghost']+1); gx,gy=sx+(px-sx)*q, sy+(py-sy)*q
                ga=ang+(((pa-ang+180)%360)-180)*q
                L['back'].alpha_composite(silhouette(blade_img(ga),M0 if k>1 else M1),(round(gx)-N//2,round(gy)-N//2))
        L['weapon'].alpha_composite(blade_img(ang),(round(sx)-N//2,round(sy)-N//2))
        sd=ImageDraw.Draw(L['shadow']); a=math.radians(ang)
        k=max(0.45,1-max(0,z-3)/110); hx=max(5,abs(math.cos(a))*23*k); gy=CY+GROUND-dp*SQ
        sd.ellipse((CX+x-hx,gy-2.5*k,CX+x+hx,gy+2.5*k),fill=INK)
        br=max(6,13-f['b']['hop']/8); sd.ellipse((CX+rx-br,CY-rd*SQ+GROUND-br*0.3,CX+rx+br,CY-rd*SQ+GROUND+br*0.3),fill=INK)
        for kind,args in f['fx']: FX[kind](c,L,*args)
        if f['charge'] is not None: glints(c,L,sx,sy,f['charge'])
        if f['aura']:
            d=ImageDraw.Draw(L['front'])
            for t in range(0,360,2):
                ph=(t-i*45)%360
                if ph>230: continue
                q=math.radians(t); ex,ey=15*math.cos(q),4.5*math.sin(q); tl=math.radians(20)
                col=M3 if ph<70 else M2 if ph<150 else M1
                (ImageDraw.Draw(L['back']) if math.sin(q)>0 else d).point((sx+ex*math.cos(tl)-ey*math.sin(tl), sy-3-(ex*math.sin(tl)+ey*math.cos(tl))+6),fill=col)
        out.append(dict(L=L,body=(bx,by,bim),behind=(dp-rd)>4,shake=f['shake'],ms=f['ms'],root=(rx,rd),ang=ang))
        hist.append((sx,sy,ang)); bhist.append((bx,by,bim))
    return out

CW,CH=330,300; BG=(58,66,52,255)

