# 직검 v9: 스타일리시 액션 3안(X 일섬 / Y 난무 / Z 강타) × (기본 3연 + 홀드 특수기) × 4방향.
# 팔을 덧그리지 않고 시트 그림 전체를 웅크림·늘임·기울임·돌기·도약으로 연기한다. 프레임은 모두 구워 둔다. 실행: python gen.py
import os, math, json, importlib.util
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
v7=open(os.path.join(HERE,'..','traveler-sword-v7','gen.py'),encoding='utf-8').read()
exec(v7[:v7.index('def blank():')])             # 팔레트 상수
W=H=500; CX=CY=250; SQ=0.75; GROUND=30; N=64
def blank(): return Image.new('RGBA',(W,H),(0,0,0,0))
exec(v7[v7.index('_cache={}'):v7.index('def screen(p):')])   # blade_img (검 A 모양)
spec=importlib.util.spec_from_file_location('psheet',os.path.join(HERE,'..','player-sheet-v5','gen','sheet.py'))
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
# ---------- Y 난무: 몸을 돌리며 이어 베기 ----------
Y_ATK=[
 F(70,(-6,30,8,120),B(sy=.94,lean=-3,turn=0)),
 F(40,(36,30,6,70),B(fwd=6,lean=2,stream=1),[('cres',(6,0,56,20,150,60,0))],ghost=2),
 F(40,(56,-12,4,-30),B(fwd=10,lean=5,stream=3,turn=-1),[('cres',(10,0,62,26,150,-40,0))],ghost=2,shake=2),
 F(90,(30,-40,4,-100),B(fwd=12,lean=4,stream=3,turn=-1),[('cres',(10,0,62,22,140,-110,0)),('burst',(72,-4,4,18))]),
 F(40,(-20,-34,8,-170),B(fwd=16,stream=2,turn=-2),[('cres',(14,0,60,26,-20,-190,0,6))],ghost=2),
 F(40,(-20,34,14,-270),B(fwd=20,stream=3,turn=-3),[('cres',(20,0,62,28,-90,-280,0,8))],ghost=2),
 F(40,(56,24,18,-335),B(fwd=26,lean=4,stream=3,turn=0),[('cres',(26,0,66,30,-160,-345,0,10))],ghost=2,shake=2),
 F(100,(64,-16,14,-390),B(fwd=30,lean=6,stream=3,turn=0),[('cres',(28,0,70,26,-210,-400,0,12)),('burst',(94,-10,12,22,2))]),
 F(60,(46,-30,14,-430),B(fwd=30,lean=2,stream=1),[('cres',(28,0,72,26,-210,-400,1,12))]),
 F(130,(34,0,46,-270),B(fwd=30,sx=1.08,sy=.86,bob=1),[('dust',(28,0))],charge=.6),
 F(50,(44,0,62,-280),B(fwd=40,hop=22,sx=.9,sy=1.12,lift=2,stream=2)),
 F(30,(66,0,-2,-90),B(fwd=58,hop=8,sx=.92,sy=1.08,lean=8,lift=2,stream=3),[('line',((48,0,86),(70,0,-30),11,0))],ghost=3,after=2,shake=4),
 F(110,(68,0,-4,-90),B(fwd=64,sx=1.16,sy=.8,lean=5,stream=3,bob=1),[('line',((52,0,70),(70,0,-30),7,1)),('burst',(70,0,-18,30)),('ring',(68,28,0)),('dust',(64,0))],shake=5),
 F(70,(68,0,-2,-90),B(fwd=64,sx=1.08,sy=.9,stream=2),[('ring',(68,48,0)),('shards',(68,0,-14,30,0)),('dust',(64,1))],shake=3),
 F(80,(66,6,6,-100),B(fwd=64,stream=1),[('ring',(68,64,1)),('shards',(68,0,-14,30,1))]),
 F(70,(48,22,24,-200),B(fwd=64),[('ring',(68,74,2)),('shards',(68,0,-14,30,2))],ghost=2),
]
def whirl(i,f,hopv=0):   # 선풍 한 컷
    a=90-i*105
    return F(45,(f+40*math.cos(math.radians(a)),40*math.sin(math.radians(a)),6,a-30),B(fwd=f,hop=hopv,sx=1.06,sy=.94,stream=3,lift=1,turn=-i),
             [('cres',(f,6,58,26,a+170,a-10,0,4)),('cres',(f,-6,46,14,a+350,a+180,1)),('dust',(f,i%3))],ghost=2,after=1,shake=2 if i%2 else 0)
Y_SP=[
 F(80,(-8,28,6,120),B(sy=.93,lean=-4)),
 F(120,(20,30,4,60),B(sx=1.07,sy=.88,lean=-6,bob=1),charge=.2),
 F(120,(30,26,4,40),B(sx=1.09,sy=.86,lean=-7,bob=1),charge=.6),
 F(120,(34,22,4,20),B(sx=1.1,sy=.85,lean=-8,bob=1),charge=.95),
]+[whirl(i,f,h) for i,(f,h) in enumerate(((14,4),(32,8),(50,12),(68,14),(84,12),(96,8),(106,4),(112,0)))]+[
 F(130,(160,0,10,-360*2+0),B(fwd=114,sx=1.14,sy=.84,lean=8,stream=3),[('cres',(114,6,76,34,200,-10,0,8)),('burst',(188,0,6,30)),('ring',(114,50,0))],ghost=2,shake=5),
 F(80,(150,-30,12,-765),B(fwd=114,lean=3,stream=2),[('cres',(114,6,80,34,200,-10,1,8)),('ring',(114,68,1)),('shards',(184,0,6,24,0))]),
 F(80,(120,-20,20,-700),B(fwd=114,stream=1),[('ring',(114,80,2)),('shards',(184,0,6,24,1))],ghost=2),
]
# ---------- Z 강타: 도약과 묵직한 내려찍기 ----------
Z_ATK=[
 F(120,(-20,10,-8,215),B(sx=1.08,sy=.86,lean=-5,bob=1),[('dust',(0,0))]),
 F(30,(52,0,40,70),B(fwd=18,hop=8,sx=.88,sy=1.14,lean=7,lift=2,stream=3),[('cres',(20,14,54,30,-60,40,0,46)),('line',((26,0,-28),(60,0,56),9,0))],ghost=3,after=2,shake=3),
 F(110,(44,0,52,95),B(fwd=22,hop=14,sx=.94,sy=1.07,lean=4,lift=2,stream=2),[('cres',(20,14,56,28,-60,50,0,46)),('burst',(64,0,34,24))]),
 F(90,(10,-24,56,200),B(fwd=24,hop=20,lift=2,stream=1)),
 F(40,(58,6,30,330),B(fwd=34,hop=20,lift=2,stream=3,turn=1),[('cres',(34,30,58,30,130,-30,0))],ghost=2),
 F(40,(14,-48,28,440),B(fwd=38,hop=18,lift=2,stream=3,turn=2),[('cres',(36,28,60,32,30,-130,0))],ghost=2,shake=2),
 F(40,(-14,40,26,620),B(fwd=42,hop=14,lift=2,stream=3,turn=3),[('cres',(40,26,62,32,-130,-300,0))],ghost=2),
 F(100,(96,8,20,715),B(fwd=48,hop=6,lean=7,stream=3,lift=1),[('cres',(46,22,68,34,-230,-365,0)),('burst',(112,4,18,26,1))],shake=3),
 F(180,(40,0,74,630),B(fwd=46,sx=1.1,sy=.82,lean=-6,bob=1),[('dust',(44,0))],charge=.8),
 F(60,(62,0,86,630),B(fwd=60,hop=34,sx=.86,sy=1.16,lift=2,stream=3)),
 F(30,(92,0,-6,630),B(fwd=80,hop=10,sx=.9,sy=1.12,lean=10,lift=2,stream=3),[('line',((66,0,128),(96,0,-30),18,0))],ghost=3,after=3,shake=5),
 F(140,(94,0,-8,630),B(fwd=86,sx=1.22,sy=.74,lean=6,stream=3,bob=1),[('line',((74,0,96),(96,0,-30),11,1)),('burst',(96,0,-18,44)),('ring',(94,34,0)),('dust',(86,0))],shake=6),
 F(80,(94,0,-6,630),B(fwd=86,sx=1.12,sy=.86,stream=2),[('ring',(94,62,0)),('ring',(94,34,1)),('shards',(94,0,-14,40,0)),('dust',(86,1))],shake=4),
 F(90,(92,0,0,630),B(fwd=86,sy=.95,stream=1),[('ring',(94,84,1)),('shards',(94,0,-14,40,1)),('dust',(86,2))]),
 F(80,(64,16,22,540),B(fwd=86),[('ring',(94,96,2)),('shards',(94,0,-14,40,2))],ghost=2),
]
Z_SP=[
 F(90,(-8,14,16,120),B(sy=.93,lean=-3)),
 F(130,(6,0,52,90),B(sx=1.08,sy=.86,bob=1),charge=.15,fx=[('dust',(0,0))]),
 F(130,(6,0,58,90),B(sx=1.1,sy=.84,bob=1),charge=.55),
 F(130,(6,0,62,90),B(sx=1.12,sy=.82,bob=1),charge=.95,fx=[('ring',(0,30,1))]),
 F(50,(24,0,96,40),B(fwd=20,hop=34,sx=.86,sy=1.16,lift=2,stream=3),[('dust',(0,1))],ghost=2,after=1,shake=2),
 F(90,(66,0,108,-60),B(fwd=54,hop=52,lift=2,stream=2,turn=-1)),
 F(30,(126,0,-6,-90),B(fwd=106,hop=16,sx=.86,sy=1.18,lean=12,lift=2,stream=3),[('line',((78,0,150),(130,0,-30),24,0))],ghost=3,after=3,shake=6),
 F(160,(128,0,-8,-90),B(fwd=116,sx=1.25,sy=.7,lean=7,stream=3,bob=1),[('line',((100,0,110),(130,0,-30),14,1)),('burst',(130,0,-18,56)),('ring',(126,44,0)),('dust',(116,0))],shake=8),
 F(80,(128,0,-6,-90),B(fwd=116,sx=1.14,sy=.84,stream=2),[('ring',(126,80,0)),('ring',(126,48,0)),('shards',(128,0,-10,48,0)),('line',((126,-52,-26),(126,-44,34),6,0)),('line',((126,52,-26),(126,44,34),6,0))],shake=5),
 F(90,(126,0,0,-90),B(fwd=116,sy=.94,stream=1),[('ring',(126,104,1)),('shards',(128,0,-10,48,1)),('dust',(116,2))],shake=2),
 F(90,(100,18,22,0),B(fwd=116),[('ring',(126,118,2)),('shards',(128,0,-10,48,2))],ghost=2),
]
def push(seq,first,dx):
    """내려찍는 지점을 몸에서 앞으로 띄운다."""
    for f in seq[first:]:
        f['sw']=(f['sw'][0]+dx,)+tuple(f['sw'][1:])
        fx=[]
        for k,a in f['fx']:
            if k=='line': a=((a[0][0]+dx,)+a[0][1:],(a[1][0]+dx,)+a[1][1:])+tuple(a[2:])
            elif k in ('burst','ring','shards'): a=(a[0]+dx,)+tuple(a[1:])
            fx.append((k,a))
        f['fx']=fx
push(Z_ATK,10,32); push(Z_SP,6,32)
SETS={'X':(X_ATK,X_SP),'Y':(Y_ATK,Y_SP),'Z':(Z_ATK,Z_SP)}
NAMES={'X':'일섬','Y':'난무','Z':'강타'}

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
def compose(fr,c,final):
    g=Image.new('RGBA',(W,H),BG); L=fr['L']
    sh=L['shadow'].copy(); sh.putalpha(sh.getchannel('A').point(lambda v:v*40//100)); g.alpha_composite(sh)
    g.alpha_composite(L['after']); bx,by,bim=fr['body']
    g.alpha_composite(L['back'])
    if fr['behind']: g.alpha_composite(L['weapon'])
    g.alpha_composite(bim,(bx,by))
    if not fr['behind']: g.alpha_composite(L['weapon'])
    g.alpha_composite(L['front']); g.alpha_composite(L['cube'])
    fx,fd=c.g(final*0.6,0); s=fr['shake']; ox=round(CX+fx-CW/2)+(s if s else 0); oy=round(CY-fd*SQ-CH/2)-(s//2)
    out=Image.new('RGBA',(CW,CH),BG); out.alpha_composite(g.crop((ox,oy,ox+CW,oy+CH))); return out

meta={}
for k,(atk,sp) in SETS.items():
    for action,seq in (('Attack',atk),('Special',sp)):
        full,a0,a1=timeline(seq); rows={}; final=seq[-1]['b']['fwd']
        for d in 'SENW':
            c=Ctx(d); fr=render(c,full); rows[d]=(c,fr)
            part=fr[a0:a1]; n=len(part)
            for name,prefix,tag in (('weapon','WPN',''),('shadow','WPN','_Shadow'),('back','VFX','_Back'),('front','VFX','_Front'),('after','VFX','_After')):
                s=Image.new('RGBA',(W*n,H))
                for i,f in enumerate(part):
                    assert {q for q in f['L'][name].get_flattened_data() if q[3]}<=ALLOWED|set().union(*[{p for p in v.values()} for v in views.values()]),(k,name)
                    s.paste(f['L'][name],(W*i,0))
                s.save(f'{HERE}/{prefix}_TravelerSword_{action}_{d}{tag}_{k}.png')
            s=Image.new('RGBA',(BC*n,BC))
            for i,f in enumerate(part): s.paste(f['body'][2],(BC*i,0))
            s.save(f'{HERE}/CHR_Player_{action}_{d}_{k}.png')
            meta[f'{k}_{action}_{d}']={'ms':[f['ms'] for f in part],'behind_body':[f['behind'] for f in part],
                'body_topleft':[[f['body'][0]-CX,f['body'][1]-CY] for f in part],'shake':[f['shake'] for f in part]}
        gif=[]; durs=[f['ms'] for f in full]
        for i in range(len(full)):
            o=Image.new('RGBA',(CW*4,CH))
            for j,d in enumerate('SENW'):
                c,fr=rows[d]; o.paste(compose(fr[i],c,final),(CW*j,0))
            dr=ImageDraw.Draw(o)
            for j,d in enumerate('SENW'): dr.text((CW*j+6,6),f'{k} {d}',fill='white')
            gif.append(o.resize((CW*8,CH*2),Image.NEAREST).convert('RGB'))
        low=action.lower()
        gif[0].save(f'{HERE}/preview_{k}_{low}.gif',save_all=True,append_images=gif[1:],duration=durs,loop=0)
        # 확인 시트(우측)
        c,fr=rows['E']; idx=list(range(a0,a1)); cols=6
        s=Image.new('RGBA',(CW*cols,CH*((len(idx)+cols-1)//cols)),BG)
        for n_,i in enumerate(idx): s.paste(compose(fr[i],c,final),(CW*(n_%cols),CH*(n_//cols)))
        s.save(f'{HERE}/frames_{k}_{low}.png')
        print(k,action,sum(f['ms'] for f in seq),'ms',len(seq),'frames')
json.dump({'vfx_frame':[W,H],'pivot':[CX,CY],'body_frame':[BC,BC],'clips':meta},open(f'{HERE}/timing.json','w'))

CUBE.save(f'{HERE}/CORE_Placeholder.png')
# 방향 전환: 정면→우측→후면→좌측. 무기와 큐브는 서로 반대편에서 함께 돈다
FACES=(270,0,90,180); WTH=(180,180,360,360,540)
turn=[]; tick=0
for k,face in enumerate(FACES):
    nxt=FACES[(k+1)%4]
    for j in range(8):
        c=Ctx(BYANG[face]); turn.append((c,I(110,tick))); tick+=1
    if WTH[k]!=WTH[k+1]:
        for j in range(1,7):
            q=j/7; q=q*q*(3-2*q); th=math.radians(WTH[k]+(WTH[k+1]-WTH[k])*q)
            c=Ctx(BYANG[face if j<4 else nxt])
            dp=WPOS[face][1]*(1-q)+WPOS[nxt][1]*q+22*math.sin(th)
            fr=F(60,('abs',30*math.cos(th),dp,3,270-12*math.cos(th)),B(),aura=1)
            fr['cube']=(-27*math.cos(th),4-18*math.sin(th)); turn.append((c,fr))
gif=[]; durs=[]
for c,f in turn:
    r=render(c,[f])[0]; g=compose(r,c,0); gif.append(g.resize((CW*2,CH*2),Image.NEAREST).convert('RGB')); durs.append(f['ms'])
gif[0].save(f'{HERE}/preview_turn.gif',save_all=True,append_images=gif[1:],duration=durs,loop=0)
still=Image.new('RGBA',(CW*4,CH),BG)
for k,d in enumerate('SENW'):
    c=Ctx(d); still.paste(compose(render(c,[I(110,0)])[0],c,0),(CW*k,0))
still.crop((0,80,CW*4,220)).resize((CW*8,280),Image.NEAREST).save(f'{HERE}/idle_4dir.png')
