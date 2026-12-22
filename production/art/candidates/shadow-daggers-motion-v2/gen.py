# 그림자 쌍단검 기본 공격 3안(X 교차 난무 / Y 선풍 / Z 그림자 질주) × 4방향, 현재 주인공 몸·삼면 코어(자리표시)와 함께. 실행: python gen.py
# 몸·코어·베기 효과 도구는 ../traveler-sword-v10/gen.py 를 그대로 쓰고, 무기만 쌍단검(../shadow-daggers-v6 그림)으로 바꾼다. 시간·거리는 PROVISIONAL(확정 아님).
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
v10=open(os.path.join(HERE,'..','traveler-sword-v10','gen.py'),encoding='utf-8').read()
exec(v10[:v10.index('# ---------- X 일섬')],globals())      # 몸·큐브·효과 도구
# 그림자 색으로 효과 팔레트를 바꾼다(흰 → 연보라, 금 → 보라)
_d6=open(os.path.join(HERE,'..','shadow-daggers-v6','gen.py'),encoding='utf-8').read()
ns={}; exec(_d6[:_d6.index('def layer(')].replace('HERE=os.path.dirname(os.path.abspath(__file__))',''),ns)
dblade,dhilt=ns['blade'],ns['hilt']; DINK=ns['INK']
M3,G2,G1,M2,M1=ns['S2'],ns['S1'],ns['C1'],ns['S1'],ns['C0']
UNIT=1.65
_dc={}
def dagger_img(ang):
    key=round(ang)%360
    if key in _dc: return _dc[key]
    a=math.radians(key); ux,uy=math.cos(a),math.sin(a); nx,ny=uy,-ux
    flip=-1 if (-nx+ny)>0 else 1
    im=Image.new('RGBA',(N,N),(0,0,0,0)); p=im.load()
    for y in range(N):
        for x in range(N):
            dx,dy=x+0.5-N/2,N/2-y-0.5
            t=(dx*ux+dy*uy)*UNIT+49; s=(dx*nx+dy*ny)*UNIT*flip
            col=dhilt('b',t,s) or dblade('b',t,s)
            if col: p[x,y]=col
    s0=im.copy().load()
    for y in range(N):
        for x in range(N):
            if s0[x,y][3]: continue
            if any(0<=x+i<N and 0<=y+j<N and s0[x+i,y+j][3] for i,j in((1,0),(-1,0),(0,1),(0,-1))): p[x,y]=DINK
    _dc[key]=im; return im

def D(ms,a,b,bd,fx=(),**k): return F(ms,(a,b),bd,fx,**k)
def pair_idle(c,i,root=0):
    x,dp=WPOS[c.aim]; rx,rd=c.g(root,0); bob=[0,0,1,2,2,2,1,0][i%8]
    return [(x+rx-7,dp+rd,3+bob*2-2,255),(x+rx+7,dp+rd,3+bob*2-2,285)]
def pairs(c,sw,i):
    if sw[0]=='idle': return pair_idle(c,sw[2],sw[1])
    if sw[0]=='ret':
        _,last,root,k=sw; a=[sword_screen(c,s) for s in last]; b=pair_idle(c,0,root); out=[]
        for u,v in zip(a,b):
            ang=u[3]+(((v[3]-u[3]+180)%360)-180)*k
            out.append((u[0]+(v[0]-u[0])*k,u[1]+(v[1]-u[1])*k,u[2]+(v[2]-u[2])*k+math.sin(min(k,1)*math.pi)*12,ang))
        return out
    return [sword_screen(c,s) for s in sw]
def I2(ms,i,root=0,**k): return F(ms,('idle',root,i),B(fwd=root,bob=(i//2)%2),**k)

# ---------- X 교차 난무: 좌우 번갈아 쓸고 교차 찌르기 ----------
X_ATK=[
 D(70,(-10,16,6,150),(-10,-16,6,210),B(sy=.95,lean=-3)),
 D(90,(-18,18,4,160),(-18,-18,4,200),B(sx=1.06,sy=.9,lean=-6,bob=1),[('dust',(-4,0))]),
 D(30,(50,-14,8,-40),(-14,-18,6,200),B(fwd=12,sx=1.08,sy=.92,lean=8,stream=3,stride=3),[('cres',(10,0,58,22,120,-40,0,8))],ghost=2,after=1,shake=2),
 D(70,(52,-16,8,-62),(-14,-18,6,200),B(fwd=14,sy=.94,lean=6,stream=3),[('cres',(10,0,60,20,120,-50,1,8)),('burst',(66,-8,8,16))]),
 D(30,(10,-20,6,-120),(50,14,8,50),B(fwd=18,sx=.94,sy=1.06,lean=8,stream=3,stride=3),[('cres',(14,0,58,22,-120,40,0,8))],ghost=2,after=1,shake=2),
 D(70,(10,-20,6,-120),(52,16,8,72),B(fwd=20,lean=6,stream=3),[('cres',(14,0,60,20,-120,60,1,8)),('burst',(70,8,8,16,1))]),
 D(50,(20,-22,8,-85),(20,22,8,85),B(fwd=20,sx=1.08,sy=.88,lean=-5,bob=1),charge=None),
 D(30,(112,6,6,10),(112,-6,6,-10),B(fwd=48,sx=1.14,sy=.86,lean=12,stream=3,stride=3),[('line',((-4,0,6),(150,0,6),10,0)),('dust',(30,0))],ghost=3,after=2,shake=3),
 D(90,(120,6,6,6),(120,-6,6,-6),B(fwd=56,sy=.92,lean=9,stream=3,stride=3),[('line',((14,0,6),(158,0,6),7,0)),('burst',(132,0,6,24))],after=1),
 D(60,(122,6,6,4),(122,-6,6,-4),B(fwd=58,lean=5,stream=2),[('line',((60,0,6),(160,0,6),6,1)),('line',((90,-26,-6),(150,24,22),7,0)),('line',((92,26,-4),(146,-24,22),7,0)),('ring',(124,22,0))],shake=3),
 D(70,(100,10,16,40),(100,-10,16,-40),B(fwd=58,stream=1),[('shards',(124,0,6,20,0)),('ring',(124,30,1))],ghost=2),
]
# ---------- Y 선풍: 몸을 돌리며 두 자루가 몸 둘레를 휘감는다 ----------
def whirl(i,f,hopv=0):
    a=90-i*105; r=36
    sa=(f+r*math.cos(math.radians(a)), r*math.sin(math.radians(a)), 8, a-30)
    sb=(f-r*math.cos(math.radians(a)), -r*math.sin(math.radians(a)), 8, a+150)
    return D(45,sa,sb,B(fwd=f,hop=hopv,sx=1.06,sy=.94,stream=3,lift=1,turn=-i),
             [('cres',(f,6,56,24,a+170,a-10,0,4)),('cres',(f,-6,56,24,a+350,a+170,0,4)),('dust',(f,i%3))],ghost=2,after=1,shake=2 if i%2 else 0)
Y_ATK=[
 D(80,(-8,26,6,130),(-8,-26,6,230),B(sy=.93,lean=-4)),
 D(120,(10,30,6,90),(10,-30,6,270),B(sx=1.08,sy=.88,lean=-6,bob=1),[('dust',(0,0))]),
]+[whirl(i,f,h) for i,(f,h) in enumerate(((8,2),(22,6),(36,10),(50,12),(62,10),(72,6)))]+[
 D(40,(60,-16,8,-30),(60,16,8,30),B(fwd=74,sx=.9,sy=1.1,lean=10,stream=3),[('line',((30,-10,8),(130,0,8),9,0))],ghost=3,after=2,shake=3),
 D(100,(110,-10,6,-10),(110,10,6,10),B(fwd=80,sx=1.16,sy=.84,lean=6,stream=3,bob=1),[('line',((50,0,8),(140,0,8),7,1)),('burst',(128,0,6,26)),('ring',(100,30,0)),('dust',(76,0))],shake=5),
 D(70,(100,-12,10,-30),(100,12,10,30),B(fwd=80,stream=2),[('ring',(100,50,1)),('shards',(124,0,6,22,0))],ghost=2),
 D(80,(60,-18,20,-100),(60,18,20,100),B(fwd=80),[('ring',(100,66,2)),('shards',(124,0,6,22,1))],ghost=2),
]
# ---------- Z 그림자 질주: 연속 찌르기 → 적을 지나 등 뒤로 넘어가며 베기 ----------
Z_ATK=[
 D(80,(-14,16,6,160),(-14,-16,6,200),B(sx=1.08,sy=.88,lean=-6,bob=1),[('dust',(0,0))]),
 D(30,(70,-6,8,10),(-10,-18,6,200),B(fwd=14,sx=1.1,sy=.9,lean=8,stream=3,stride=3),[('line',((10,-6,8),(110,0,8),7,0))],ghost=2,after=1,shake=2),
 D(50,(76,-6,8,6),(-10,-18,6,200),B(fwd=16,lean=5,stream=2),[('line',((40,-6,8),(112,0,8),6,1)),('burst',(104,0,8,16))]),
 D(30,(-10,18,6,160),(70,6,8,-10),B(fwd=20,sx=1.1,sy=.9,lean=8,stream=3,stride=3),[('line',((10,6,8),(110,0,8),7,0))],ghost=2,after=1,shake=2),
 D(50,(-10,18,6,160),(76,6,8,-6),B(fwd=22,lean=5,stream=2),[('line',((40,6,8),(112,0,8),6,1)),('burst',(104,0,8,16,1))]),
 D(70,(30,-20,10,-60),(30,20,10,60),B(fwd=22,sx=1.1,sy=.84,lean=-8,bob=1),charge=.6),
 D(30,(100,-10,6,-10),(100,10,6,10),B(fwd=100,sx=1.22,sy=.8,lean=14,stream=3,stride=3),[('line',((-20,0,6),(150,0,6),12,0)),('dust',(40,0))],ghost=3,after=3,shake=4),
 D(60,(150,-14,6,-20),(150,14,6,20),B(fwd=132,sy=.9,lean=8,stream=3,stride=3),[('line',((60,0,6),(170,0,6),8,0)),('burst',(150,0,6,28))],after=2,shake=2),
 D(40,(120,-24,8,-180),(120,24,8,180),B(fwd=132,turn=2,stream=2),[('cres',(132,0,48,26,20,-100,0,8))],ghost=2),
 D(80,(90,-30,8,-260),(90,30,8,260),B(fwd=132,turn=2,stream=1),[('cres',(132,0,48,26,-60,-200,0,8)),('cres',(132,0,48,22,60,200,0,8)),('ring',(132,30,0))],shake=3),
 D(90,(90,-24,12,-200),(90,24,12,200),B(fwd=132),[('cres',(132,0,48,26,-60,-200,1,8)),('shards',(132,0,6,24,0)),('ring',(132,44,1))]),
 D(70,(60,-18,20,-120),(60,18,20,120),B(fwd=132),[('shards',(132,0,6,24,1)),('ring',(132,56,2))],ghost=2),
]
SETS={'X':X_ATK,'Y':Y_ATK,'Z':Z_ATK}; NAMES={'X':'교차 난무','Y':'선풍','Z':'그림자 질주'}

def timeline(seq):
    end=seq[-1]; root=end['b']['fwd']; last=end['sw']
    head=[I2(110,i) for i in range(4)]
    back=[F(60,('ret',last,root,.45),B(fwd=root),ghost=2),F(60,('ret',last,root,.85),B(fwd=root),ghost=2),F(70,('ret',last,root,1.08),B(fwd=root))]
    return head+seq+back+[I2(110,i,root) for i in range(5)]

def render(c,seq):
    out=[]; hist=[]; bhist=[]
    for i,f in enumerate(seq):
        ws=pairs(c,f['sw'],i)
        rx,rd=c.g(f['b']['fwd'],0); bx,by=round(CX+rx-BC/2), round(CY-rd*SQ+GROUND-BFOOT-f['b']['hop'])
        bim=body(c.aim,f['b'])
        L={k:blank() for k in ('back','weapon','front','shadow','after','cube')}
        cx_,cd=CPOS[c.aim]; cz=16+[0,1,2,3,3,2,1,0][(i//2+3)%8]+f['b']['hop']
        L['cube'].alpha_composite(CUBE,(round(CX+rx+cx_)-8, round(CY-(rd+cd)*SQ-cz)-9))
        if f['after'] and bhist:
            px,py,pim=bhist[-1]
            for k in range(f['after'],0,-1):
                q=k/(f['after']+1); L['after'].alpha_composite(silhouette(pim,M0 if k==1 else INK2),(round(bx+(px-bx)*q-(bx-px)*0.1*k),round(by+(py-by)*q)))
        cur=[]
        for wi,(x,dp,z,ang) in enumerate(ws):
            sx,sy=CX+x, CY-dp*SQ-z; cur.append((sx,sy,ang))
            if f['ghost'] and hist:
                px,py,pa=hist[-1][wi]
                for k in range(f['ghost'],0,-1):
                    q=k/(f['ghost']+1); ga=ang+(((pa-ang+180)%360)-180)*q
                    L['back'].alpha_composite(silhouette(dagger_img(ga),M0 if k>1 else M1),(round(sx+(px-sx)*q)-N//2,round(sy+(py-sy)*q)-N//2))
            behind=(dp-rd)>4
            L['back' if behind else 'weapon'].alpha_composite(dagger_img(ang),(round(sx)-N//2,round(sy)-N//2))
            kk=max(0.45,1-max(0,z-3)/110); hx=max(4,abs(math.cos(math.radians(ang)))*16*kk); gy=CY+GROUND-dp*SQ
            ImageDraw.Draw(L['shadow']).ellipse((CX+x-hx,gy-2*kk,CX+x+hx,gy+2*kk),fill=INK)
        br=max(6,13-f['b']['hop']/8); ImageDraw.Draw(L['shadow']).ellipse((CX+rx-br,CY-rd*SQ+GROUND-br*0.3,CX+rx+br,CY-rd*SQ+GROUND+br*0.3),fill=INK)
        for kind,args in f['fx']: FX[kind](c,L,*args)
        if f['charge'] is not None: glints(c,L,cur[0][0],cur[0][1],f['charge'])
        out.append(dict(L=L,body=(bx,by,bim),behind=(rd)<-4,shake=f['shake'],ms=f['ms']))
        hist.append(cur); bhist.append((bx,by,bim))
    return out

CW,CH=330,300; BG=(58,66,52,255)
def compose(fr,c,final):
    g=Image.new('RGBA',(W,H),BG); L=fr['L']
    sh=L['shadow'].copy(); sh.putalpha(sh.getchannel('A').point(lambda v:v*40//100)); g.alpha_composite(sh)
    g.alpha_composite(L['after']); bx,by,bim=fr['body']
    g.alpha_composite(L['back']); g.alpha_composite(bim,(bx,by)); g.alpha_composite(L['weapon'])
    g.alpha_composite(L['front']); g.alpha_composite(L['cube'])
    fx,fd=c.g(final*0.6,0); s=fr['shake']; ox=round(CX+fx-CW/2)+(s if s else 0); oy=round(CY-fd*SQ-CH/2)-(s//2)
    out=Image.new('RGBA',(CW,CH),BG); out.alpha_composite(g.crop((ox,oy,ox+CW,oy+CH))); return out

allE={}
for k,seq in SETS.items():
    full=timeline(seq); final=seq[-1]['b']['fwd']; durs=[f['ms'] for f in full]; rows={}
    for d in 'SENW':
        c=Ctx(d); rows[d]=(c,render(c,full))
    gif=[]
    for i in range(len(full)):
        o=Image.new('RGBA',(CW*4,CH))
        for j,d in enumerate('SENW'): o.paste(compose(rows[d][1][i],rows[d][0],final),(CW*j,0))
        dr=ImageDraw.Draw(o)
        for j,d in enumerate('SENW'): dr.text((CW*j+6,6),f'{k} {NAMES[k]} {d}',fill='white')
        gif.append(o.resize((CW*8,CH*2),Image.NEAREST).convert('RGB'))
    gif[0].save(f'{HERE}/preview_{k}.gif',save_all=True,append_images=gif[1:],duration=durs,loop=0)
    allE[k]=(rows['E'],durs,final)
    print(k,NAMES[k],sum(f['ms'] for f in seq),'ms',len(seq),'frames')
    # 확인 시트(동쪽)
    c,fr=rows['E']; cols=6; idx=range(4,4+len(seq))
    s=Image.new('RGBA',(CW*cols,CH*((len(seq)+cols-1)//cols)),BG)
    for n_,i in enumerate(idx): s.paste(compose(fr[i],c,final),(CW*(n_%cols),CH*(n_//cols)))
    s.save(f'{HERE}/frames_{k}.png')
# 세 안 나란히 비교(동쪽, 같은 시각 기준 20ms 간격)
def at(durs,t):
    a=0
    for i,m in enumerate(durs):
        a+=m
        if t<a: return i
    return len(durs)-1
total=max(sum(v[1]) for v in allE.values())+300; gif=[]
for t in range(0,total,20):
    o=Image.new('RGBA',(CW*3,CH)); dr=ImageDraw.Draw(o)
    for j,(k,((c,fr),durs,final)) in enumerate(allE.items()):
        o.paste(compose(fr[at(durs,t)],c,final),(CW*j,0)); dr.text((CW*j+6,6),f'{k} {NAMES[k]}',fill='white')
    gif.append(o.resize((CW*3*3,CH*3),Image.NEAREST).convert('RGB'))
gif[0].save(f'{HERE}/compare_E.gif',save_all=True,append_images=gif[1:],duration=20,loop=0)
