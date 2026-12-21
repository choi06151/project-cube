# 여행자의 직검: 등 뒤 세워 든 대기 후보 3종(C1~C3), 4방향. 실행: python gen.py
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
src=open(os.path.join(HERE,'..','traveler-sword-v2','gen.py'),encoding='utf-8').read()
def c(h): return tuple(int(h[i:i+2],16) for i in (0,2,4))+(255,)
INK,INK2=c('1a1426'),c('332a45')
M0,M1,M2,M3=map(c,('4a4f66','7d879e','b9c4d4','f4f1e4'))
W0,W1,W2=map(c,('4a2c2a','7a4a33','b57a4a'))
G0,G1,G2=map(c,('a8621f','e0a83a','ffe27a'))
S=112; CX,CY=56,64; GROUND=30
def blank(): return Image.new('RGBA',(S,S),(0,0,0,0))
exec(src[src.index('def outline(im):'):src.index('def arc(')])

def weapon(x,y,ang):   # 검 중심(피벗 기준, y 위가 +)
    a=math.radians(ang); return sword(ang, x-math.cos(a)*25.5, y-math.sin(a)*25.5)

HEAD=14   # 머리 중심 높이
def arc_pieces(i,side):
    """B3: 검에서 이어지는 끊어진 금빛 고리. 천천히 돈다."""
    im=blank(); d=ImageDraw.Draw(im); R=23
    for k,(a0,ln) in enumerate(((-20,34),(30,30),(76,26),(-62,24))):
        a0+=i*2.5
        for t in range(ln*2):
            a=math.radians(a0+t*0.5); x=CX+side*math.cos(a)*R; y=CY-HEAD-math.sin(a)*R
            d.rectangle((round(x)-1,round(y)-1,round(x),round(y)),fill=G1 if k%2 else G2)
        a=math.radians(a0+ln); x=CX+side*math.cos(a)*R; y=CY-HEAD-math.sin(a)*R
        d.rectangle((round(x)-2,round(y)-2,round(x)+1,round(y)+1),fill=G0)
    return outline(im)

BOB=[0,0,1,2,2,2,1,0]
def parts(kind,i,side,d):
    """곧게 세운 대기. C1 어깨 뒤 / C2 옆 / C3 등 정중앙(자루가 위)."""
    bb=BOB[i]
    if kind=='C1':   x,y,ang=-11,HEAD-2+bb,90
    elif kind=='C2': x,y,ang=-23,-2+bb,90
    else:            x,y,ang=(0 if d in 'SN' else -10),HEAD-2+bb,270
    return weapon(x*side,y,ang)

def dummy(d,facing):
    """크기 확인용 임시 인형. 눈 위치로 방향만 표시(플레이어 디자인 아님)."""
    body,dark=(128,128,138,255),(96,96,108,255)
    d.ellipse((CX-10,CY+GROUND-4,CX+10,CY+GROUND+4),fill=(70,80,62,255))
    d.polygon([(CX-7,CY),(CX+7,CY),(CX+11,CY+24),(CX-11,CY+24)],fill=dark)
    d.rectangle((CX-6,CY+24,CX-2,CY+GROUND),fill=dark); d.rectangle((CX+2,CY+24,CX+6,CY+GROUND),fill=dark)
    d.ellipse((CX-12,CY-HEAD-11,CX+12,CY-HEAD+13),fill=body)
    for ex in {'S':(-5,3),'E':(5,),'N':(),'W':(-6,)}[facing]:
        d.rectangle((CX+ex,CY-HEAD+1,CX+ex+2,CY-HEAD+5),fill=(40,34,48,255))

ALLOWED={INK,INK2,M0,M1,M2,M3,W0,W1,W2,G0,G1,G2}
DIRS=(('S',1,False),('E',1,False),('N',-1,True),('W',-1,False))   # (방향, 좌우, 본체 앞에 그림)
NAMES={'S':'정면','E':'우측','N':'후면','W':'좌측'}
BG=(62,54,72,255)
frames=[[] for _ in range(8)]
for k in ('C1','C2','C3'):
    for d,side,front in DIRS:
        sheet=Image.new('RGBA',(S*8,S))
        for i in range(8):
            p=parts(k,i,side,d); b=p.getbbox()
            assert {q for q in p.get_flattened_data() if q[3]}<=ALLOWED and b[0]>0 and b[1]>0 and b[2]<S and b[3]<S,(k,d,i,b)
            sheet.paste(p,(S*i,0))
            cell=Image.new('RGBA',(S,S),BG); dr=ImageDraw.Draw(cell)
            if not front: ground=None
            dr.ellipse((CX-10,CY+GROUND-4,CX+10,CY+GROUND+4),fill=(46,40,54,255))
            if not front: cell.alpha_composite(p)
            dummy(ImageDraw.Draw(cell),d)
            if front: cell.alpha_composite(p)
            ImageDraw.Draw(cell).text((3,2),f'{k} {d}',fill='white')
            frames[i].append(cell)
        sheet.save(f'{HERE}/WPN_TravelerSword_Idle_{d}_{k}.png')
def grid(cells):
    o=Image.new('RGBA',(S*4,S*3))
    for n,cell in enumerate(cells): o.paste(cell,(S*(n%4),S*(n//4)))
    return o.resize((S*16,S*12),Image.NEAREST).convert('RGB')
g=[grid(f) for f in frames]
g[0].save(f'{HERE}/preview.gif',save_all=True,append_images=g[1:],duration=140,loop=0)
g[0].save(f'{HERE}/preview.png')
