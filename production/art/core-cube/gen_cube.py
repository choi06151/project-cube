"""HUD 삼면 코어 큐브 도트 원본 생성(64x64). 면 가장자리는 세로 오프셋으로 밀어 2:1 계단이 깨끗하게 나온다.
글자: . 투명, k 먹선(1a1426), n 먹선2(332a45), w 흰(f4f1e4), a-c 윗면 · d-f 왼면 · g-i 오른면 (각 암·중·명 램프 3단계).
Glyph 글자(파츠 낀 면만): d m l = 그 면 램프 암·중·명, w 흰, n 먹선2."""
import json,sys
G=64
def face_of(fx,fy):
    u=min(fx,G-fx)
    if 16-u/2<=fy<16+u/2:return 0
    if 16+u/2<=fy<48+u/2:return 1 if fx<32 else 2
    return -1
VERTS=[(0,16),(64,16),(32,0),(32,64),(0,48),(64,48)]
def trimmed(fx,fy):
    return any(abs(fx-vx)+abs(fy-vy)<2.6 for vx,vy in VERTS)
face={}
for y in range(G):
  for x in range(G):
    f=face_of(x+.5,y+.5)
    face[(x,y)]=-1 if f<0 or trimmed(x+.5,y+.5) else f
def F(x,y):return face.get((x,y),-1)
def edges(f,fx,fy):
    u=min(fx,G-fx)
    if f==0:return {'up':fy-(16-u/2),'low':(16+u/2)-fy}
    if f==1:return {'top':fy-(16+u/2),'bot':(48+u/2)-fy,'l':fx,'r':32-fx}
    return {'top':fy-(16+u/2),'bot':(48+u/2)-fy,'l':fx-32,'r':64-fx}
base={};glyph={}
def L(f,t):return 'abcdefghi'[f*3+t]
for y in range(G):
  for x in range(G):
    glyph[(x,y)]='.'
    f=F(x,y)
    if f<0:base[(x,y)]='.';continue
    fx,fy=x+.5,y+.5
    e=edges(f,fx,fy)
    sil=any(F(x+dx,y+dy)<0 for dx,dy in((1,0),(-1,0),(0,1),(0,-1)))
    lit = fx<32 and fy<34   # 좌상단 광원을 받는 실루엣
    c=None
    if sil:
        if f==0 and fx<32: c='w'
        elif f==1 and fx<32 and e['l']<1.6 and e.get('top',9)>=1: c=L(1,2)
        else: c='n' if True else 'k'
    else:
        # creases against another face
        crease=(f==1 and (e['top']<1 or e['r']<1)) or (f==2 and (e['top']<1 or e['l']<1)) or (f==0 and e['low']<1)
        if crease: c='k'
    if c is None:
        tone={0:2,1:1,2:0}[f]
        c=L(f,tone)
        if f==0:
            if e['low']<2: c=L(0,1)
        elif f==1:
            if min(e['top'],e['l'])<2: c=L(1,2)
            elif min(e['bot'],e['r'])<2: c=L(1,0)
        else:
            if e['top']<2: c=L(2,1)
            elif min(e['bot'],e['r'])<2: c='n'
        # plate seam
        d=min(e.values())
        if 4<=d<5:
            c={0:L(0,1),1:L(1,0),2:'n'}[f]
    base[(x,y)]=c
    # emblem
    if sil or c in('k','n','w'):continue
    d=min(e.values())
    if f==0:
        if 9<=d<10: glyph[(x,y)]='m'
        q=abs(fx-32)/2+abs(fy-16)
        if q<=1.9: glyph[(x,y)]='w'
        elif q<=3.4: glyph[(x,y)]='d'
    elif f==1:
        if 8<=fx<=24:
            for r in (10,15,20):
                if r<=e['top']<r+1: glyph[(x,y)]='l'
                elif r+1<=e['top']<r+2: glyph[(x,y)]='d'
# dice on right face
for s,t in((0.28,0.28),(0.72,0.28),(0.5,0.5),(0.28,0.72),(0.72,0.72)):
    cx=32+s*32; cy=(32-s*16)+t*32
    x0=int(cx);y0=int(cy)
    for dx,dy in((0,0),(1,0),(0,1),(1,1)):
        x,y=x0+dx,y0+dy
        if F(x,y)==2 and base[(x,y)] not in('k','n','w') : glyph[(x,y)]='l'
    for dx in (0,1):
        x,y=x0+dx,y0+2
        if F(x,y)==2 and glyph[(x,y)]=='.' and base[(x,y)] not in('k','n','w'): glyph[(x,y)]='n'
json.dump({'base':[''.join(base[(x,y)] for x in range(G)) for y in range(G)],'glyph':[''.join(glyph[(x,y)] for x in range(G)) for y in range(G)]},open(sys.argv[1],'w'))
