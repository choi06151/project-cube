# 그림자 쌍단검 차징(홀드) 특수기 후보 3종 GIF. 게임용 엔진(production/art/weapons/shadow_daggers)을 그대로 쓴다.
# 실행: python gen.py  (시간·거리는 PROVISIONAL(확정 아님))
import os, sys, math
HERE=os.path.dirname(os.path.abspath(__file__)); OUTD=HERE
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
# ---------- A. 그림자 일섬: 모았다가 적을 관통해 등 뒤로 넘어간다 ----------
def seqA():
    s=[D(110,(-10,-14,4,170),(-14,14,4,190),B(fwd=-6,sx=1.04,sy=.9,lean=-8,bob=1),charge=.15),
       D(110,(-24,-12,3,180),(-28,12,3,180),B(fwd=-12,sx=1.08,sy=.85,lean=-10,bob=1),[('dust',(-10,0))],charge=.5),
       D(110,(-30,-12,3,180),(-34,12,3,180),B(fwd=-14,sx=1.1,sy=.83,lean=-11,bob=1),charge=.9,shake=1),
       D(110,(-31,-13,3,178),(-35,13,3,182),B(fwd=-14,sx=1.1,sy=.83,lean=-11,bob=1),charge=.5,shake=1)]
    s+=[D(40,(70,-6,6,-4),(70,6,6,4),B(fwd=40,sx=1.18,sy=.84,lean=14,stream=3,stride=3),[('line',((-10,0,8),(120,0,8),10,0)),('dust',(10,0))],ghost=3,after=3,shake=3),
        D(40,(150,-14,8,-42),(150,14,8,42),B(fwd=120,sx=1.2,sy=.82,lean=14,stream=3,stride=3),[('line',((110,-26,8),(200,26,8),9,0)),('line',((110,26,8),(200,-26,8),9,0))],ghost=3,after=3,shake=6),
        D(60,(172,-14,8,172),(172,14,8,188),B(fwd=176,turn=2,sx=1.1,sy=.9,lean=4,stream=3),[('line',((130,0,8),(210,0,8),6,1)),('dust',(176,0))],ghost=3,after=2,shake=4),
        D(90,(166,-12,6,200),(166,12,6,160),B(fwd=180,turn=2,sx=1.15,sy=.85,bob=1),[('dust',(180,1))],shake=2),
        D(110,(160,-12,5,205),(160,12,5,155),B(fwd=180,turn=2,sy=.95,bob=1),[('dust',(180,2))])]
    return s
# ---------- B. 그림자 선풍: 몸 주위를 조이며 돌다가 앞으로 폭발하듯 휘몰아친다 ----------
def seqB():
    s=[]
    for k,(r,a,ch) in enumerate([(44,90,.15),(34,200,.5),(26,310,.9),(22,60,.9),(20,170,.5)]):
        s.append(D(110,orb(0,r,a,10),orb(0,r,a+150,10),B(fwd=-4,sx=1.05+.02*k,sy=.9-.02*k,lean=-6,bob=1),[('dust',(0,k%3))] if k in(1,3) else [],ghost=1+k//2,charge=ch,shake=1 if k>1 else 0))
    for i in range(6):
        a=90-i*110; c0=70+i*8
        s.append(D(30,orb(c0,52,a,10+i*2),orb(c0,78,a-150,12+i*2),B(fwd=34+i*10,sx=1.06,sy=.94,lift=2,hop=min(26,i*9),stream=3,turn=-i),
                   [('cres',(c0,6,92,26,a+170,a-10,0,5)),('cres',(c0,-6,92,26,a+20,a-160,0,5)),('dust',(c0,i%3))],ghost=3,after=2,shake=3 if i%2 else 1))
    s+=[D(60,orb(130,60,-120,6),orb(130,80,60,6),B(fwd=96,sx=1.2,sy=.8,bob=1),[('dust',(120,0))],ghost=2,shake=5),
        D(100,(112,-10,2,-60),(112,12,2,70),B(fwd=96,sy=.92,stream=1),[('dust',(120,1))])]
    return s
# ---------- C. 그림자 비검: 두 자루가 손을 떠나 적 앞에서 서로 얽혀 난도질하고 돌아온다 ----------
def seqC():
    s=[D(110,(8,-10,40,-110),(8,10,40,110),B(fwd=2,sx=.96,sy=1.06,lean=-4,lift=1),charge=.15),
       D(110,(10,-8,70,-130),(10,8,70,130),B(fwd=2,sx=.94,sy=1.1,lean=-6,lift=2),charge=.5),
       D(110,(12,-6,92,-150),(12,6,92,150),B(fwd=2,sx=.92,sy=1.14,lean=-8,lift=2),charge=.9,shake=1),
       D(110,(12,-6,96,-150),(12,6,96,150),B(fwd=2,sx=.92,sy=1.14,lean=-8,lift=2),charge=.5,shake=1)]
    s+=[D(40,(70,-24,50,-30),(70,24,50,30),B(fwd=18,sx=1.14,sy=.88,lean=12,stream=2),[('line',((12,-6,90),(150,-20,12),6,0)),('line',((12,6,90),(150,20,12),6,0))],ghost=3,after=1,shake=3)]
    c0=170
    for i in range(8):
        a=-60+i*125
        s.append(D(30,orb(c0,44,a,10+(i%3)*5),orb(c0,44,a+180,10+((i+1)%3)*5),B(fwd=20,sx=1.04,sy=.96,lean=8,bob=1),
                   [('cres',(c0,0,50,20,a+160,a-20,0,6)),('cres',(c0,0,50,20,a+340,a+160,0,6))]+([('dust',(c0,i%3))] if i%2==0 else []),ghost=3,after=0,shake=2 if i%3==0 else 0))
    s+=[D(40,(c0+30,-20,8,-40),(c0+30,20,8,40),B(fwd=20,sx=1.1,sy=.9,lean=10),[('line',((c0-50,-34,8),(c0+60,34,8),10,0)),('line',((c0-50,34,8),(c0+60,-34,8),10,0))],ghost=2,shake=6),
        D(60,(c0+34,-20,8,-40),(c0+34,20,8,40),B(fwd=20,sy=.95),[('line',((c0-50,-34,8),(c0+60,34,8),6,1)),('line',((c0-50,34,8),(c0+60,-34,8),6,1))])]
    return s
CAND=[('A','그림자 일섬',seqA),('B','그림자 선풍',seqB),('C','그림자 비검',seqC)]
for key,name,mk in CAND:
    seq=mk(); root=seq[-1]['b']['fwd']
    full=[I2(110,0),I2(110,1)]+hit_clip(seq)+[I2(110,i,root) for i in range(2)]
    frames=[]; durs=[f['ms'] for f in full]
    cols=[]
    for d in 'ESWN':
        c=Ctx(d); cols.append([comp(f) for f in render(c,full)])
    for i in range(len(full)):
        o=Image.new('RGBA',(1000,560))
        for j in range(4): o.paste(cols[j][i],((j%2)*500,(j//2)*280))
        ImageDraw.Draw(o).text((6,6),f'{key} {name}  frame {i}/{len(full)-1}',fill='white')
        frames.append(o.resize((1000,560),Image.NEAREST).convert('RGB'))
    frames[0].save(os.path.join(OUTD,f'charge_{key}.gif'),save_all=True,append_images=frames[1:],duration=durs,loop=0)
    # 프레임 확인용 동쪽 한 줄
    row=Image.new('RGB',(500*len(full)//2,280//2*1))
    for i in range(len(full)): row.paste(cols[0][i].convert('RGB').resize((250,140),Image.NEAREST),(i*250,0)) if i*250<row.width else None
    print(key,name,len(full),'frames',sum(durs),'ms')
