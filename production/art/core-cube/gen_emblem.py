"""HUD 삼면 코어 큐브: 파츠 문양 시안(16x16 캔버스를 면에 사상). 사용: python gen_emblem.py <세트 A|B|C> out.json
윗면은 45° 회전·세로 절반으로 눌러 사상하고, 왼·오른면은 세로 전단(열마다 반 칸씩)으로 사상한다. 문양은 새긴 모양: 몸통 + 오른쪽 아래 그늘 1칸 + 왼쪽 위 흰 점."""
import json,math,sys
C=16
def disc(cx,cy,r):return {(x,y) for x in range(C) for y in range(C) if (x+.5-cx)**2+(y+.5-cy)**2<=r*r}
def poly(pts):
    out=set()
    for y in range(C):
        for x in range(C):
            px,py=x+.5,y+.5;inside=False;j=len(pts)-1
            for i in range(len(pts)):
                xi,yi=pts[i];xj,yj=pts[j]
                if (yi>py)!=(yj>py) and px<(xj-xi)*(py-yi)/(yj-yi)+xi:inside=not inside
                j=i
            if inside:out.add((x,y))
    return out
def arrow_up():
    return poly([(8,1),(14,8),(10.5,8),(10.5,15),(5.5,15),(5.5,8),(2,8)])
def chevrons():
    a=poly([(8,1),(14.5,7),(14.5,10),(8,4.2),(1.5,10),(1.5,7)])
    b=poly([(8,7),(14.5,13),(14.5,16),(8,10.2),(1.5,16),(1.5,13)])
    return a|b
def burst8():
    s=disc(8,8,2.6)
    for k in range(4):
        dx,dy=[(1,0),(0,1),(-1,0),(0,-1)][k]
        for t in range(3,8):
            w=1 if t>4 else 2
            for o in range(-w+1 if w>1 else 0,w if w>1 else 1):
                x=int(8+dx*t+(o if dx==0 else 0)-(1 if dx<0 else 0));y=int(8+dy*t+(o if dy==0 else 0)-(1 if dy<0 else 0))
                s.add((x,y))
    for dx,dy in((1,1),(-1,1),(1,-1),(-1,-1)):
        for t in (4,5):
            s.add((int(8+dx*t-(1 if dx<0 else 0)),int(8+dy*t-(1 if dy<0 else 0))))
    return {p for p in s if 0<=p[0]<C and 0<=p[1]<C}
def star4():
    s=set()
    for x in range(C):
        for y in range(C):
            if abs(x+.5-8)**.55+abs(y+.5-8)**.55<=7.2**.55:s.add((x,y))
    return s
def eye():
    s=set()
    for x in range(C):
        u=(x+.5-8)/6.9
        if abs(u)<=1:
            h=4.4*math.sqrt(1-u*u)
            for y in range(C):
                if abs(y+.5-8)<=h:s.add((x,y))
    hole=disc(8,8,3.4)
    ring=s-(hole)
    return ring|disc(8,8,1.8)
def moon():
    return disc(8,8,6.2)-disc(10.6,6.6,5.2)
def bolt():
    return poly([(10,1),(4,9),(7.5,9),(5.5,15),(12,6.5),(8.5,6.5)])
def swirl():
    s=set()
    for i in range(400):
        t=i/400*2.6*math.pi;r=1+t*0.78
        x=8+r*math.cos(t);y=8+r*math.sin(t)
        for dx in(-.5,.5):
            for dy in(-.5,.5):
                px,py=int(x+dx),int(y+dy)
                if 0<=px<C and 0<=py<C:s.add((px,py))
    return s
def die():
    sq={(x,y) for x in range(2,14) for y in range(2,14)}
    inner={(x,y) for x in range(4,12) for y in range(4,12)}
    pips=set()
    for cx,cy in((5.5,5.5),(10.5,5.5),(8,8),(5.5,10.5),(10.5,10.5)):
        pips|=disc(cx,cy,1.3)
    return (sq-inner)|pips
SETS={'A':(chevrons,burst8,eye),'B':(swirl,bolt,moon),'C':(arrow_up,star4,die)}
def relief(mask,tones):
    body,shadow,spark=tones
    img={}
    for p in mask:img[p]=body
    for (x,y) in mask:
        q=(x+1,y+1)
        if q not in mask and 0<=q[0]<C and 0<=q[1]<C:img[q]=shadow
    # 왼쪽 위 흰 점: 몸통에서 위·왼쪽이 모두 비는 픽셀 하나
    cand=sorted((p for p in mask if (p[0]-1,p[1]) not in mask and (p[0],p[1]-1) not in mask),key=lambda p:p[0]+p[1])
    if cand:img[cand[0]]=spark
    return img
def sample(img,u,v):  # 캔버스 좌표(정수) 한 칸
    return img.get((int(math.floor(u)),int(math.floor(v))))
def render(set_key):
    top_m,left_m,right_m=[f() for f in SETS[set_key]]
    imgs=(relief(top_m,('m','d','w')),relief(left_m,('l','d','w')),relief(right_m,('l','n','w')))
    out={}
    # 윗면: 화면 (x,y) -> 캔버스 (u,v): u=(x'+2y')/2, v=(2y'-x')/2, 중심 (32,16), 캔버스 중심 8
    for y in range(64):
        for x in range(64):
            xp=x+.5-32;yp=y+.5-16
            u=(xp+2*yp)/2+8;v=(2*yp-xp)/2+8
            c=sample(imgs[0],u,v)
            if c:out[(x,y)]=('top',c)
    # 왼면: 중심 (16,40), y = y0+v + floor(u/2)
    for y in range(64):
        for x in range(64):
            u=x-16+8
            v=y-40+8-int(math.floor((x-16)/2))
            c=sample(imgs[1],u,v)
            if c and 0<=u<C:out[(x,y)]=('left',c)
            u=x-48+8
            v=y-40+8+int(math.floor((x-48)/2))
            c=sample(imgs[2],u,v)
            if c and 0<=u<C:out[(x,y)]=('right',c)
    return out
if __name__=='__main__':
    o=render(sys.argv[1])
    g=[['.']*64 for _ in range(64)]
    for (x,y),(f,c) in o.items():g[y][x]=c
    json.dump({'glyph':[''.join(r) for r in g]},open(sys.argv[2],'w'))
