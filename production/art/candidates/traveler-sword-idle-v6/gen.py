# 여행자의 직검: 등 뒤 후광형 대기 후보 3종(B1~B3), 4방향. 실행: python gen.py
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
# 레퍼런스(옆에 뜬 검, 칼끝 아래, 칼날을 감는 고리) 기준. 고리·빛 조각은 VFX 별도 시트.
ANG=258; POS=(27,3); TILT=[0,0,1,1,1,0,0,0]
RING={'D1':(M3,M2,M1),'D2':(c('f2c8ff'),c('b45cf0'),c('6a2fb0')),'D3':None}
def layers(kind,i,side):
    x,y=POS; y+=BOB[i]*2-2; ang=ANG+TILT[i]
    if side<0: x,ang=-x,180-ang
    w=weapon(x,y,ang); back=blank(); front=blank()
    a=math.radians(ang); rx,ry=x+math.cos(a)*3, y+math.sin(a)*3
    cols=RING[kind]
    if cols:
        tilt=math.radians(20*side)
        for n in range(360):
            t=math.radians(n); ex=15*math.cos(t); ey=4.5*math.sin(t)
            px=CX+rx+ex*math.cos(tilt)-ey*math.sin(tilt); py=CY-(ry+ex*math.sin(tilt)+ey*math.cos(tilt))
            ph=(n*side-i*45)%360      # 한 바퀴 = 8프레임
            if ph>250: continue       # 끊어진 고리
            col=cols[0] if ph<70 else (cols[1] if ph<160 else cols[2])
            layer=front if math.sin(t)<0 else back
            d=ImageDraw.Draw(layer); d.point((round(px),round(py)),fill=col)
            if ph<120: d.point((round(px),round(py)+1),fill=col)
    d=ImageDraw.Draw(front)
    n=6 if kind=='D3' else 4
    for k in range(n):      # 천천히 떠오르는 빛 조각
        ph=(i/8+k/n)%1; gx=CX+x+side*(-13,12,-8,15,6,-15)[k]; gy=CY-(y-24+ph*14+(k*17)%40)
        col=(cols or (M3,M2,M1))[0 if ph<0.4 else (1 if ph<0.75 else 2)]
        d.point((gx,gy),fill=col)
        if 0.2<ph<0.6: d.line((gx-1,gy,gx+1,gy),fill=col); d.line((gx,gy-1,gx,gy+1),fill=col)
    sh=blank(); k=1-BOB[i]*0.08; ImageDraw.Draw(sh).ellipse((CX+x-7*k,CY+GROUND-2,CX+x+7*k,CY+GROUND+2),fill=INK)
    return back,w,front,sh

def dummy(d,facing):
    """크기 확인용 임시 인형. 눈 위치로 방향만 표시(플레이어 디자인 아님)."""
    body,dark=(128,128,138,255),(96,96,108,255)
    d.ellipse((CX-10,CY+GROUND-4,CX+10,CY+GROUND+4),fill=(70,80,62,255))
    d.polygon([(CX-7,CY),(CX+7,CY),(CX+11,CY+24),(CX-11,CY+24)],fill=dark)
    d.rectangle((CX-6,CY+24,CX-2,CY+GROUND),fill=dark); d.rectangle((CX+2,CY+24,CX+6,CY+GROUND),fill=dark)
    d.ellipse((CX-12,CY-HEAD-11,CX+12,CY-HEAD+13),fill=body)
    for ex in {'S':(-5,3),'E':(5,),'N':(),'W':(-6,)}[facing]:
        d.rectangle((CX+ex,CY-HEAD+1,CX+ex+2,CY-HEAD+5),fill=(40,34,48,255))

ALLOWED={INK,INK2,M0,M1,M2,M3,W0,W1,W2,G0,G1,G2,c('f2c8ff'),c('b45cf0'),c('6a2fb0')}
BG=(62,54,72,255); frames=[[] for _ in range(8)]
for k in ('D1','D2','D3'):
    for d,side in (('S',1),('E',1),('N',-1),('W',-1)):
        sheets={n:Image.new('RGBA',(S*8,S)) for n in ('back','weapon','front','shadow')}
        for i in range(8):
            ls=layers(k,i,side)
            for name,im in zip(sheets,ls):
                assert {q for q in im.get_flattened_data() if q[3]}<=ALLOWED
                b=im.getbbox(); assert not b or (b[0]>0 and b[1]>0 and b[2]<S and b[3]<S),(k,d,i,name,b)
                sheets[name].paste(im,(S*i,0))
            back,w,front,sh=ls
            cell=Image.new('RGBA',(S,S),BG)
            sh=sh.copy(); sh.putalpha(sh.getchannel('A').point(lambda v:v*45//100))
            cell.alpha_composite(sh); dummy(ImageDraw.Draw(cell),d)
            for im in (back,w,front): cell.alpha_composite(im)
            ImageDraw.Draw(cell).text((3,2),f'{k} {d}',fill='white'); frames[i].append(cell)
        for name,prefix,tag in (('weapon','WPN',''),('shadow','WPN','_Shadow'),('back','VFX','_AuraBack'),('front','VFX','_AuraFront')):
            sheets[name].save(f'{HERE}/{prefix}_TravelerSword_Idle_{d}{tag}_{k}.png')
def grid(cells):
    o=Image.new('RGBA',(S*4,S*3))
    for n,cell in enumerate(cells): o.paste(cell,(S*(n%4),S*(n//4)))
    return o.resize((S*16,S*12),Image.NEAREST).convert('RGB')
g=[grid(f) for f in frames]
g[0].save(f'{HERE}/preview.gif',save_all=True,append_images=g[1:],duration=130,loop=0)
g[2].save(f'{HERE}/preview.png')
