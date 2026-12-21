"""삼면 코어 파츠 27종의 문양(16x16 마스크). 파츠 능력(성장-탐험-전면개편안 §3.1)마다 하나씩이다.
BIOMES 순서는 CoreRamp(BiomeKind)와 같다: 초원 숲 설원 빙판 화산 호수 사막 수정 버섯. 면 순서: 기동(윗면) 스킬(왼면) 운명(오른면)."""
import math
C=16
def D(cx,cy,r):return {(x,y) for x in range(C) for y in range(C) if (x+.5-cx)**2+(y+.5-cy)**2<=r*r}
def P(pts):
    out=set()
    for y in range(C):
        for x in range(C):
            px,py=x+.5,y+.5;ins=False;j=len(pts)-1
            for i in range(len(pts)):
                xi,yi=pts[i];xj,yj=pts[j]
                if (yi>py)!=(yj>py) and px<(xj-xi)*(py-yi)/(yj-yi)+xi:ins=not ins
                j=i
            if ins:out.add((x,y))
    return out
def LN(pts,w=1.0):
    out=set()
    for (x0,y0),(x1,y1) in zip(pts,pts[1:]):
        n=int(max(abs(x1-x0),abs(y1-y0))*3)+1
        for i in range(n+1):
            t=i/n;x=x0+(x1-x0)*t;y=y0+(y1-y0)*t
            out|=D(x,y,w/2+0.2)
    return out
def RING(cx,cy,r,w=1.6):return D(cx,cy,r)-D(cx,cy,r-w)
def R(x0,y0,x1,y1):return {(x,y) for x in range(x0,x1) for y in range(y0,y1)}
def ARC(cx,cy,r,a0,a1,w=1.4):
    pts=[(cx+r*math.cos(math.radians(a)),cy+r*math.sin(math.radians(a))) for a in range(int(a0),int(a1)+1,6)]
    return LN(pts,w)
def SPIRAL(turns=2.3,w=1.4,k=0.72):
    pts=[]
    for i in range(0,300):
        t=i/300*turns*2*math.pi;r=0.8+t*k
        pts.append((8+r*math.cos(t),8+r*math.sin(t)))
    return LN(pts,w)
# --- 초원
def wind_leap():return P([(8,1),(14,7),(14,9.5),(8,3.8),(2,9.5),(2,7)])|P([(8,7),(14,13),(14,15.5),(8,9.8),(2,15.5),(2,13)])
def gust():return SPIRAL(2.2,1.5,0.7)
def clover():return ((D(5.1,4.9,2.8)|D(10.9,4.9,2.8)|D(5.1,10.1,2.8)|D(10.9,10.1,2.8))-R(7,0,9,16)-R(0,7,16,8))|D(8,7.5,1.3)|LN([(8,9),(9,15)],1.1)
# --- 숲
def vine_hook():return LN([(4,15),(4,5),(7,2),(11,3.5),(12.5,7),(10,9.5)],1.8)|P([(7.5,9.5),(12.5,9.5),(10,13.5)])
def snare():return RING(8,6.2,4.6,1.6)|LN([(6,10.5),(3,15)],1.4)|LN([(10,10.5),(13,15)],1.4)|D(8,11,1.8)
def night_eye():
    s=set()
    for x in range(C):
        u=(x+.5-8)/7
        if abs(u)<=1:
            h=4.8*math.sqrt(1-u*u)
            for y in range(C):
                if abs(y+.5-8)<=h:s.add((x,y))
    return (s-D(8,8,3.4))|D(8,8,1.7)|D(13,3,1.2)
# --- 설원
def snowshoe():
    s=set()
    for x in range(C):
        for y in range(C):
            if ((x+.5-8)/6)**2+((y+.5-8)/7.4)**2<=1:s.add((x,y))
    inner={(x,y) for (x,y) in s if ((x+.5-8)/4)**2+((y+.5-8)/5.4)**2<=1}
    return (s-inner)|LN([(8,4),(8,12)],1)|LN([(5,8),(11,8)],1)
def blizzard():
    s=set()
    for dy in(3.5,8,12.5):
        s|=LN([(2,dy),(5,dy-2),(8,dy),(11,dy+2),(14,dy)],1.4)
    return s
def frost_heart():
    return D(5.3,6.2,3.4)|D(10.7,6.2,3.4)|P([(2,7.5),(14,7.5),(8,14.5)])|LN([(8,0),(8,2)],1)
# --- 빙판
def skate():return P([(4,3),(8,3),(8,10),(14,10),(14,12),(3,12),(3,9),(4,9)])|LN([(2,14),(14,14)],1.2)
def mirror_shield():return P([(2,2),(14,2),(14,8),(8,15),(2,8)])-P([(5,5),(11,5),(11,8),(8,11.5),(5,8)])|LN([(6,6),(6,9)],1)
def prism():return P([(8,1.5),(14.5,13.5),(1.5,13.5)])-P([(8,6),(11,12),(5,12)])|LN([(0,8),(4,8)],1)|LN([(12,9),(16,6)],1)
# --- 화산
def lava_step():return P([(8,1),(12,6),(12,11),(8,15),(4,11),(4,6)])-D(8,9,2.2)|LN([(8,13),(8,16)],1)
def eruption():return P([(1,15),(6,6),(10,6),(15,15)])|LN([(8,5),(8,0)],1.8)|LN([(5,4),(3,1)],1.2)|LN([(11,4),(13,1)],1.2)
def brazier():return P([(2,8),(14,8),(12,15),(4,15)])|P([(8,0.5),(11.5,5),(11,8),(5,8),(4.5,5)])
# --- 호수
def wave():
    s=set()
    for dy in(4,8.5,13):
        s|=ARC(4,dy,2.5,180,360,1.4)|ARC(10,dy,2.5,180,360,1.4)|ARC(16,dy,2.5,180,360,1.4)
    return {p for p in s if 0<=p[0]<C and 0<=p[1]<C}
def torrent():return LN([(2,13),(6,10),(10,9),(14,4)],2.2)|P([(10,1),(15.5,2),(14,7.5)])|LN([(2,8),(5,6)],1.2)|D(3,3,1.1)|D(7,3.5,0.9)
def pearl():return D(8,8,5.8)-D(6.4,6.4,1.6)|D(8,14.5,0.0)
# --- 사막
def sand_dash():return LN([(2,6),(14,6)],1.6)|LN([(2,10),(11,10)],1.6)|ARC(10,13,3,180,360,1.2)|D(14,10,1)
def quicksand():return SPIRAL(2.6,1.6,0.62)
def scales():return LN([(8,3),(8,13)],1.2)|LN([(2,5),(14,5)],1.2)|ARC(4,5,0,0,0,0)|P([(1,10),(7,10),(4,13.5)])|P([(9,10),(15,10),(12,13.5)])|R(5,14,11,16)
# --- 수정
def blink():
    s=set()
    for x in range(C):
        for y in range(C):
            if abs(x+.5-8)**.6+abs(y+.5-8)**.6<=7.4**.6:s.add((x,y))
    return s
def crystal_stake():return P([(8,0.5),(12,4),(11,15),(5,15),(4,4)])-P([(8,4),(10,6),(9,12),(7,12),(6,6)])
def prism_core():return D(8,8,3.4)|LN([(8,8),(8,1)],1.2)|LN([(8,8),(14,12)],1.2)|LN([(8,8),(2,12)],1.2)
# --- 버섯
def spore_umbrella():
    cap={(x,y) for (x,y) in D(8,8.5,7) if y<8.5}
    return cap|R(7,8,9,14)|D(5,5,0.0)
def hallucination():return D(8,8,5)-D(8,8,3.3)|D(8,8,1.4)|D(2.5,3,1)|D(13.5,3.5,1)|D(13,13.5,1)|D(3,13,1)
def mycelium():return LN([(8,15),(8,7)],1.6)|LN([(8,7),(3,2)],1.4)|LN([(8,7),(13,2)],1.4)|LN([(8,11),(3,13)],1.2)|LN([(8,11),(13,13)],1.2)
BIOMES=['초원','숲','설원','빙판','화산','호수','사막','수정','버섯']
PARTS=[
 [('바람 도약',wind_leap),('돌풍 방출',gust),('네잎 클로버',clover)],
 [('덩굴 갈고리',vine_hook),('올가미 덫',snare),('야행의 눈',night_eye)],
 [('설피 도약',snowshoe),('눈보라 장막',blizzard),('서리 심장',frost_heart)],
 [('거울 스케이트',skate),('거울 방패',mirror_shield),('결정 프리즘',prism)],
 [('용암 발걸음',lava_step),('분화 강타',eruption),('불씨 화로',brazier)],
 [('물결 유영',wave),('급류 소환',torrent),('심해 진주',pearl)],
 [('모래 잠행',sand_dash),('유사 소용돌이',quicksand),('황금 천칭',scales)],
 [('공명 점멸',blink),('수정 말뚝',crystal_stake),('분광 핵',prism_core)],
 [('포자 우산',spore_umbrella),('환각 포자탄',hallucination),('균사 뿌리',mycelium)],
]
