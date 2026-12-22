# 그림자 쌍단검 게임 그림의 그리기 코드. export_game.py 가 exec 로 불러 쓴다.
# 몸·효과 도구는 ../traveler_sword/engine.py 를 그대로 쓰고, 무기를 단검 두 자루로 바꾼다. 시간·거리는 PROVISIONAL(확정 아님).
import os, math, importlib.util
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
exec(open(os.path.join(HERE,'..','traveler_sword','engine.py'),encoding='utf-8').read())     # 몸 리그·효과 도구·Ctx
_spec=importlib.util.spec_from_file_location('dagger_art',os.path.join(HERE,'dagger.py'))
dg=importlib.util.module_from_spec(_spec); _spec.loader.exec_module(dg)
# 효과 팔레트를 그림자 색으로(흰 → 연보라, 금 → 보라)
M3,G2,G1,M2,M1=dg.S2,dg.S1,dg.C1,dg.S1,dg.C0
UNIT=1.65           # 그림 1단위당 화면 도트(아이콘 96px → 게임에서 약 52px)
_dc={}
def dagger_img(ang):
    """단검 중심이 (N/2,N/2)인 작은 그림. 각도마다 새로 찍는다(비트맵 회전 없음)."""
    key=round(ang)%360
    if key in _dc: return _dc[key]
    a=math.radians(key); ux,uy=math.cos(a),math.sin(a); nx,ny=uy,-ux
    flip=-1 if (-nx+ny)>0 else 1
    im=Image.new('RGBA',(N,N),(0,0,0,0)); p=im.load()
    for y in range(N):
        for x in range(N):
            dx,dy=x+0.5-N/2,N/2-y-0.5
            t=(dx*ux+dy*uy)*UNIT+49; s=(dx*nx+dy*ny)*UNIT*flip
            col=dg.hilt('b',t,s) or dg.blade('b',t,s)
            if col: p[x,y]=col
    s0=im.copy().load()
    for y in range(N):
        for x in range(N):
            if s0[x,y][3]: continue
            if any(0<=x+i<N and 0<=y+j<N and s0[x+i,y+j][3] for i,j in((1,0),(-1,0),(0,1),(0,-1))): p[x,y]=dg.INK
    _dc[key]=im; return im

def D(ms,a,b,bd,fx=(),**k): return F(ms,(a,b),bd,fx,**k)
def pair_idle(c,i,root=0):
    x,dp=WPOS[c.aim]; rx,rd=c.g(root,0); a=2*math.pi*(i%8)/8
    # 한 자루는 어깨 위로 높이 떠 기울어진 채 흔들리고, 한 자루는 낮게 반대 위상으로 돈다(붙어 다니지 않게)
    A=(x+rx-12+round(2*math.cos(a)),dp+rd+round(1.5*math.sin(a)),8+round(4*math.sin(a)),238+round(9*math.sin(a)))
    B=(x+rx+10+round(2*math.sin(a)),dp+rd-round(1.5*math.cos(a)),1+round(3*math.sin(a+math.pi)),298-round(11*math.sin(a+1.6)))
    return [A,B]
def pairs(c,sw):
    if sw[0]=='idle': return pair_idle(c,sw[2],sw[1])
    if sw[0]=='ret':
        _,last,root,k=sw; a=[sword_screen(c,s) for s in last]; b=pair_idle(c,0,root); out=[]
        for u,v in zip(a,b):
            ang=u[3]+(((v[3]-u[3]+180)%360)-180)*k
            out.append((u[0]+(v[0]-u[0])*k,u[1]+(v[1]-u[1])*k,u[2]+(v[2]-u[2])*k+math.sin(min(k,1)*math.pi)*12,ang))
        return out
    return [sword_screen(c,s) for s in sw]
def I2(ms,i,root=0,**k): return F(ms,('idle',root,i),B(fwd=root,bob=(i//2)%2),**k)

def render(c,seq):
    out=[]; hist=[]; bhist=[]
    for i,f in enumerate(seq):
        ws=pairs(c,f['sw'])
        rx,rd=c.g(f['b']['fwd'],0); bx,by=round(CX+rx-BC/2), round(CY-rd*SQ+GROUND-BFOOT-f['b']['hop'])
        bim=body(c.aim,f['b'])
        L={k:blank() for k in ('back','weapon','front','shadow','after')}
        if f['after'] and bhist:
            px,py,pim=bhist[-1]
            for k in range(f['after'],0,-1):
                q=k/(f['after']+1); L['after'].alpha_composite(silhouette(pim,M0 if k==1 else INK2),(round(bx+(px-bx)*q-(bx-px)*0.1*k),round(by+(py-by)*q)))
        cur=[]; depth=0
        for wi,(x,dp,z,ang) in enumerate(ws):
            sx,sy=CX+x, CY-dp*SQ-z; cur.append((sx,sy,ang)); depth+=dp-rd
            if f['ghost'] and hist:
                px,py,pa=hist[-1][wi]
                for k in range(f['ghost'],0,-1):
                    q=k/(f['ghost']+1); ga=ang+(((pa-ang+180)%360)-180)*q
                    L['back'].alpha_composite(silhouette(dagger_img(ga),M0 if k>1 else M1),(round(sx+(px-sx)*q)-N//2,round(sy+(py-sy)*q)-N//2))
            L['weapon'].alpha_composite(dagger_img(ang),(round(sx)-N//2,round(sy)-N//2))
            kk=max(0.45,1-max(0,z-3)/110); hx=max(4,abs(math.cos(math.radians(ang)))*16*kk); gy=CY+GROUND-dp*SQ
            ImageDraw.Draw(L['shadow']).ellipse((CX+x-hx,gy-2*kk,CX+x+hx,gy+2*kk),fill=INK)
        br=max(6,13-f['b']['hop']/8); ImageDraw.Draw(L['shadow']).ellipse((CX+rx-br,CY-rd*SQ+GROUND-br*0.3,CX+rx+br,CY-rd*SQ+GROUND+br*0.3),fill=INK)
        for kind,args in f['fx']: FX[kind](c,L,*args)
        if f['charge'] is not None: glints(c,L,cur[0][0],cur[0][1],f['charge'])
        out.append(dict(L=L,body=(bx,by,bim),behind=(depth/2)>4,shake=f['shake'],ms=f['ms'],root=(rx,rd),ang=ws[0][3]))
        hist.append(cur); bhist.append((bx,by,bim))
    return out

def cr(*a): return ('cres',a)
# ---------- 6연 콤보(후보 shadow-daggers-combo-v1 에서 옮김) ----------
H1=[ # 1타 우측 올려베기: 오른손
 D(30,(8,-20,6,120),(-12,-18,6,200),B(fwd=4,sy=.95,lean=-4)),
 D(30,(52,-10,8,-50),(8,-26,8,150),B(fwd=12,sx=1.08,sy=.92,lean=8,stream=3,stride=3),[cr(10,0,58,22,110,-50,0,8)],ghost=2,after=1,shake=2),
 D(40,(54,-14,8,-72),(38,-24,8,-20),B(fwd=14,lean=6,stream=2),[cr(10,0,60,20,110,-50,1,8)]),
 D(50,(40,-14,8,-80),(24,-22,6,-50),B(fwd=14,stream=1),[cr(10,0,60,20,110,-50,2,8)],ghost=1)]
H2=[ # 2타 좌측 역베기: 왼손
 D(30,(30,-18,6,-100),(10,20,6,150),B(fwd=14,sx=.95,sy=1.04,lean=-4)),
 D(30,(20,-24,8,-135),(52,12,8,55),B(fwd=22,sx=.94,sy=1.08,lean=8,stream=3,stride=3),[cr(14,0,58,22,-110,50,0,8)],ghost=2,after=1,shake=2),
 D(40,(14,-28,10,-160),(54,16,8,78),B(fwd=24,lean=6,stream=2),[cr(14,0,60,20,-110,50,1,8)]),
 D(50,(18,-26,8,-150),(40,16,8,86),B(fwd=24,stream=1),[cr(14,0,60,20,-110,50,2,8)],ghost=1)]
H3=[ # 3타 교차 베기: 두 자루가 X
 D(30,(14,-30,6,-130),(14,30,6,130),B(fwd=24,sx=1.06,sy=.92,lean=-6,bob=1)),
 D(30,(64,10,8,60),(40,24,8,100),B(fwd=34,sx=1.1,sy=.9,lean=10,stream=3,stride=3),[('line',((16,-26,8),(92,26,8),8,0))],ghost=2,after=1,shake=3),
 D(40,(68,8,8,50),(68,-10,8,-60),B(fwd=36,lean=6,stream=2),[('line',((16,-26,8),(92,26,8),6,1)),('line',((16,26,8),(92,-26,8),8,0))],ghost=2,shake=2),
 D(50,(50,10,10,40),(50,-10,10,-40),B(fwd=36,stream=1),[],ghost=1)]
H4=[ # 4타 전진 찌르기: 한 걸음 파고든다
 D(30,(-6,16,6,170),(30,-6,8,-10),B(fwd=34,sx=1.08,sy=.9,lean=-8,bob=1)),
 D(30,(24,22,8,190),(110,-4,8,-4),B(fwd=64,sx=1.18,sy=.84,lean=14,stream=3,stride=3),[('line',((10,-4,8),(150,0,8),9,0)),('dust',(40,0))],ghost=3,after=2,shake=3),
 D(40,(62,26,8,200),(118,-4,8,-4),B(fwd=68,sy=.92,lean=9,stream=3,stride=3),[('line',((60,-4,8),(156,0,8),6,1))],after=1),
 D(50,(84,24,8,12),(88,-4,8,-4),B(fwd=68,stream=1),[],ghost=1)]
def spin(i,f):
    c0=f+66     # 몸이 아니라 몸 앞쪽(약 66도트 앞)을 중심으로 돈다
    a=90-i*120; r=34; b=a-150; r2=50; zb=8+round(5*math.sin(i*2.1))
    return D(30,(c0+r*math.cos(math.radians(a)),r*math.sin(math.radians(a)),8,a-30),(c0+r2*math.cos(math.radians(b)),r2*math.sin(math.radians(b)),zb,b-30),
             B(fwd=f,sx=1.06,sy=.94,stream=3,lift=1,turn=-i),[cr(c0,6,54,22,a+170,a-10,0,4),cr(c0,-6,54,22,b+170,b-10,0,4),('dust',(c0,i%3))],ghost=2,after=1,shake=2 if i%2 else 0)
H5=[ # 5타 회전 베기: 앞쪽에서 한 바퀴
 D(30,(112,-20,6,-60),(100,22,6,60),B(fwd=68,sx=1.06,sy=.9,lean=-4)),
 spin(0,68),spin(1,66),spin(2,64),
 D(50,(118,-16,8,-30),(118,16,8,30),B(fwd=64,stream=1),[],ghost=1)]
H6=[ # 6타 마무리: 도약해 두 자루를 앞쪽에서 X로 내리꽂는다(두 번째는 한 박자 늦게)
 D(60,(96,-26,60,-130),(96,26,60,130),B(fwd=66,sx=.9,sy=1.12,hop=22,lift=2,stream=2)),
 D(40,(116,-18,70,-150),(104,24,84,120),B(fwd=72,sx=.88,sy=1.16,hop=34,lift=2,stream=3),charge=.5),
 D(30,(150,-8,-4,-90),(128,16,40,110),B(fwd=84,sx=.9,sy=1.1,hop=10,lean=10,lift=2,stream=3),[('line',((132,-6,96),(150,-6,-24),14,0))],ghost=3,after=3,shake=5),
 D(110,(152,-8,-4,-90),(154,10,-4,90),B(fwd=88,sx=1.22,sy=.76,lean=6,stream=3,bob=1),[('line',((138,-18,70),(152,-4,-24),8,1)),('line',((140,22,70),(154,6,-24),12,0)),('dust',(150,0))],ghost=2,shake=7),
 D(70,(152,-8,-2,-90),(154,10,-2,90),B(fwd=88,sx=1.1,sy=.88,stream=2),[('dust',(150,1))],shake=4),
 D(80,(150,-8,0,-90),(152,10,0,90),B(fwd=88,sy=.95,stream=1),[('dust',(150,2))])]
HITS=[H1,H2,H3,H4,H5,H6]
RETURN=3
def smooth(u): return u*u*(3-2*u)
def hit_clip(seq):
    """한 타 + 단검 복귀 RETURN 프레임(여기부터 다음 타·이동으로 끊을 수 있다)."""
    end=seq[-1]; root=end['b']['fwd']; last=end['sw']
    back=[F(30,('ret',last,root,smooth((i+1)/RETURN)),B(fwd=root),ghost=2 if i==0 else 0) for i in range(RETURN)]
    return list(seq)+back

# ---------- 길게 눌러 쓰는 특수기 "난도": 앞 4프레임은 모으기(누르는 동안 보여 줌), 이어서 16연타 + X 일섬 ----------
# 후보 shadow-daggers-nando-v1 의 N2 를 옮겼다. 시간·거리는 PROVISIONAL(확정 아님).
def charge_phase(tight=1):
    s=[]
    for k,ch in enumerate([.15,.5,.9,.5]):
        j=1 if k>1 else 0
        s.append(D(110,(-8-k*2,-12,4+k,172+j*4),(-12-k*2,12,4+k,188-j*4),B(fwd=-6-k,sx=1.04+.02*k,sy=.9-.02*k,lean=-8-k,bob=1),[('dust',(-8,0))] if k==1 else [],ghost=1,charge=ch,shake=1 if k>1 else 0))
    return s
def stab(y,hy,fwd,ms,r):   # 한 자루 찌르기, 다른 자루는 몸 쪽에 접어 둔다
    d=(96+r*8,y,8,-2+y*.2); h=(34,hy,6,172 if hy<0 else 188)
    return d,h
def stab_frame(i,ms,fwd,withdust=False):
    right=(i%2==0); y=[-10,-2,8,-6,4,-12,10,0][i%8]; hy=18 if right else -18
    d,h=stab(y,hy,fwd,ms,i%3)
    a,b=(d,h) if right else (h,d)
    fx=[('line',((40,y,8),(150+(i%3)*8,y,8),6,0))]
    if withdust: fx.append(('dust',(fwd+20,i%3)))
    return D(ms,a,b,B(fwd=fwd,sx=1.07,sy=.9,lean=9,stream=2,bob=i%2),fx,ghost=2,after=1,shake=2 if i%3==0 else 0)
def slash_frame(i,ms,fwd):
    right=(i%2==0); y=-8 if right else 8; ang=-60 if right else 60
    d=(64,y,8,ang); h=(30,-y*2,6,172 if right else 188)
    a,b=(d,h) if right else (h,d)
    a0,a1=(110,-50) if right else (-110,50)
    return D(ms,a,b,B(fwd=fwd,sx=1.07,sy=.9,lean=9,stream=2,bob=i%2),[('cres',(20,0,70,18,a0,a1,0,6))],ghost=2,after=1,shake=2)
def finisher(fwd,big=1):
    k=big
    return [D(40,(70,-24,8,-70),(70,24,8,70),B(fwd=fwd,sx=1.1,sy=.88,lean=12,stream=2),[],ghost=2,charge=.6),
            D(40,(110,18,8,150),(110,-18,8,-150),B(fwd=fwd+4,sx=1.12,sy=.86,lean=14,stream=3),[('line',((30,-34*k,8),(180,34*k,8),10,0)),('line',((30,34*k,8),(180,-34*k,8),10,0))],ghost=3,after=2,shake=6),
            D(60,(112,16,8,150),(112,-16,8,-150),B(fwd=fwd+4,sx=1.08,sy=.92,lean=8,stream=2),[('line',((30,-34*k,8),(180,34*k,8),6,1)),('line',((30,34*k,8),(180,-34*k,8),6,1)),('dust',(fwd+30,0))],ghost=2,shake=3),
            D(90,(80,-12,6,-30),(80,12,6,30),B(fwd=fwd+4,sy=.95,stream=1),[('dust',(fwd+30,1))])]
NANDO_HITS=16
def nando_seq():
    s=charge_phase()
    for i in range(NANDO_HITS):
        f=stab_frame(i,20,14+i,withdust=(i%5==0)) if i%3 else slash_frame(i,20,14+i)
        f['b']['stream']=3; s.append(f)
    return s+finisher(32,2)
