# 그림자 쌍단검 차징 특수기 "난도" 계열 후보 3종 GIF. 게임용 엔진(production/art/weapons/shadow_daggers)을 그대로 쓴다.
# 실행: python gen.py  (시간·거리는 PROVISIONAL(확정 아님))
import os, sys, math
HERE=os.path.dirname(os.path.abspath(__file__)); OUTD=HERE; OUTD=HERE
WD=os.path.normpath(os.path.join(HERE,'..','..','weapons','shadow_daggers'))
os.chdir(WD)
src=open(os.path.join(WD,'export_game.py'),encoding='utf-8').read().split("add=PIECES.add")[0]
__file__=os.path.join(WD,'export_game.py')
exec(src)
def comp(f):
    im=Image.new('RGBA',(W,H),(62,72,62,255))
    bx,by,bim=f['body']
    for n in ('shadow','after','back'): im.alpha_composite(f['L'][n])
    im.alpha_composite(bim,(bx,by))
    for n in ('weapon','front'): im.alpha_composite(f['L'][n])
    return im.crop((CX-250,CY-170,CX+250,CY+110))
def orb(c0,r,a,z=8,ry=None):
    ry=r if ry is None else ry
    return (c0+r*math.cos(math.radians(a)),ry*math.sin(math.radians(a)),z,a-30)

def charge_phase(tight):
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
# ---------- N1. 8연 정밀: 찌르기 위주, 또박또박 빠르게 ----------
def seqN1():
    s=charge_phase(1)
    for i in range(8): s.append(stab_frame(i,40,16+i*2,withdust=(i%4==0)))
    return s+finisher(34)
# ---------- N2. 16연 광란: 20ms 로 쏟아붓는다. 찌르기·베기 섞임 ----------
def seqN2():
    s=charge_phase(2)
    for i in range(16):
        f=stab_frame(i,20,14+i,withdust=(i%5==0)) if i%3 else slash_frame(i,20,14+i)
        f['b']['stream']=3; s.append(f)
    return s+finisher(32,2)
# ---------- N3. 리듬: 베기·찌르기를 번갈아, 느림-느림-빠름x4 로 박자를 탄다 ----------
def seqN3():
    s=charge_phase(3); fwd=14
    pat=[('s',70),('t',70),('s',26),('t',26),('s',26),('t',26),('s',70),('t',40),('s',24),('t',24),('s',24),('t',24)]
    for i,(k,ms) in enumerate(pat):
        s.append(slash_frame(i,ms,fwd+i) if k=='s' else stab_frame(i,ms,fwd+i,withdust=(ms>=70)))
    return s+finisher(30)
CAND=[('N1','8연 정밀',seqN1),('N2','16연 광란',seqN2),('N3','리듬 교대',seqN3)]
for key,name,mk in CAND:
    seq=mk(); root=seq[-1]['b']['fwd']
    full=[I2(110,0),I2(110,1)]+hit_clip(seq)+[I2(110,i,root) for i in range(2)]
    durs=[f['ms'] for f in full]; cols=[]
    for d in 'ESWN':
        c=Ctx(d); cols.append([comp(f) for f in render(c,full)])
    frames=[]
    for i in range(len(full)):
        o=Image.new('RGBA',(1000,560))
        for j in range(4): o.paste(cols[j][i],((j%2)*500,(j//2)*280))
        frames.append(o.convert('RGB'))
    frames[0].save(os.path.join(OUTD,f'nando_{key}.gif'),save_all=True,append_images=frames[1:],duration=durs,loop=0)
    n=len(full); cc=6; sh=Image.new('RGB',(250*cc,140*((n+cc-1)//cc)))
    for i in range(n): sh.paste(cols[0][i].convert('RGB').resize((250,140),Image.NEAREST),((i%cc)*250,(i//cc)*140))
    sh.save(os.path.join(OUTD,f'frames_{key}_E.png'))
    print(key,name,n,'frames',sum(durs),'ms')
