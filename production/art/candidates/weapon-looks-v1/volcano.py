# 화산 무기 외관 후보: 분화 건틀릿·화룡포 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python volcano.py
from facet import *
import icefield as IF
from icefield import Ax
GOLD,WOOD,STEEL,LAVA=PAL['gold'],PAL['wood'],PAL['metal'][:3],PAL['volcano']
ROCK=(INK,INK2,PAL['metal'][0]); IRON=(INK2,PAL['metal'][0],PAL['metal'][1]); SCALE=(INK2,LAVA[0],LAVA[1]); TOOTH=(PAL['metal'][2],M3,M3)
def slab(im,X,t0,t1,a0,a1,b0,b1,bev,ramp,face=None):
    """모서리를 깎은 사다리꼴 판. 뒤쪽(t0)은 a0..a1, 앞쪽(t1)은 b0..b1."""
    c=[(t0,a0),(t1,b0),(t1,b1),(t0,a1)]; i=[(t0+bev,a0+bev),(t1-bev,b0+bev),(t1-bev,b1-bev),(t0+bev,a1-bev)]
    for k,n in enumerate((-X.q,X.d,X.q,-X.d)): j=(k+1)%4; X.poly(im,[c[k],c[j],i[j],i[k]],tone(*n,ramp))
    X.poly(im,i,face or ramp[1])
def crack(im,X,pts,w=1.5):
    """굵은 용암 균열: 붉은 가장자리와 밝은 속."""
    for r,cl in ((w,LAVA[1]),(w*.45,LAVA[2])):
        band(im,[X(*p) for p in pts],[r]*(len(pts)-1)+[.4],lambda *a,cl=cl:cl)
def flame(im,X,t,s,l,ds,h): e=new(); spike(e,X(t,s),X(t+l,s+ds),h,LAVA); im.alpha_composite(outline(e))
G=Ax((20,76),(86,10))
def fist(o,X,t,ramp,face,knuck=None,w=20,ln=12):
    """손등 + 네 손가락 마디 + 엄지."""
    k=new(); slab(k,X,t-2,t+15,w-3,w+7,w-1,w+6,2.4,ramp); o.alpha_composite(outline(k))
    b=new(); slab(b,X,t-8,t+17,-w+3,w-4,-w,w,4.5,ramp,face); o.alpha_composite(outline(b)); q=2*w/4
    for i in range(4):
        e=new(); s=-w+q*i; slab(e,X,t+15,t+15+ln-(2 if i in(0,3) else 0),s,s+q,s+.4,s+q-.4,2.6,ramp); o.alpha_composite(outline(e))
        if knuck: e=new(); spike(e,X(t+17+ln*.5,s+q/2),X(t+17+ln+9-(3 if i in(0,3) else 0),s+q/2),3.7,knuck); o.alpha_composite(outline(e))
def gauA():   # 용암 강철권: 검은 강철 주먹에 용암 균열, 금빛 손목 테와 너클 가시
    X=G; o=new(); c=new(); slab(c,X,2,30,-20,20,-13,13,4.5,ROCK,INK2); crack(c,X,[(5,3),(13,-3),(20,4),(28,0)]); o.alpha_composite(outline(c))
    fist(o,X,44,IRON,INK2,GOLD,19); e=new(); crack(e,X,[(37,-1),(45,5),(51,-3),(58,2)]); crack(e,X,[(45,4),(50,12),(56,12)],1.2); crack(e,X,[(50,-3),(47,-11),(55,-14)],1.2); o.alpha_composite(e)
    g=new(); slab(g,X,27,35,-17,17,-17,17,2.4,GOLD); g2=new(); slab(g2,X,0,6,-22,22,-21,21,2,GOLD); o.alpha_composite(layers(g,g2)); return o
def gauB():   # 화룡 발톱: 붉은 비늘 장갑에 용암 발톱 셋
    X=Ax((17,79),(83,13)); o=new(); c=new()
    for t in (4,13,22): e=new(); h=20-t*.32; slab(e,X,t-3,t+11,-h,h,-h+4,h-4,3,SCALE,LAVA[0]); o.alpha_composite(outline(e))
    for s in (-1,1): e=new(); spike(e,X(14,s*13),X(6,s*27),4.6,GOLD); o.alpha_composite(outline(e))
    for i,(s,l,h) in enumerate(((-12,34,5.4),(0,41,6),(12,34,5.4))): e=new(); spike(e,X(56,s),X(56+l,s*1.25),h,LAVA); o.alpha_composite(outline(e))
    b=new(); slab(b,X,32,62,-14,14,-19,19,4.5,SCALE,LAVA[0]); o.alpha_composite(outline(b)); 
    for s in (-12,0,12): e=new(); slab(e,X,55,65,s-5.6,s+5.6,s-5,s+5,2.2,GOLD); o.alpha_composite(outline(e))
    d=new(); disc(d,X(45),7.6,GOLD,(4.6,LAVA)); o.alpha_composite(outline(d)); return o
def gauC():   # 분화구 주먹: 손등에 작은 화산이 솟아 불을 뿜는 바위 주먹
    X=G; o=new(); c=new(); slab(c,X,2,28,-18,18,-14,14,4.5,ROCK,INK2); o.alpha_composite(outline(c)); fist(o,X,42,ROCK,INK2,None,21,13); g=new(); slab(g,X,0,6,-20,20,-19,19,2,GOLD); o.alpha_composite(outline(g))
    e=new()
    for s in (-15,-5,5,15): crack(e,X,[(60,s),(66,s+1.5),(70,s-1)],1.4)
    o.alpha_composite(e); f=X(42,0)
    for a,l,h in ((-150,25,4.6),(-118,33,5.4),(-84,28,5),(-50,18,4)): e=new(); spike(e,f,(f[0]+1.15*l*math.cos(math.radians(a)),f[1]+1.15*l*math.sin(math.radians(a))),h+1.6,LAVA); o.alpha_composite(outline(e))
    g=new(); slab(g,X,24,31,-17,17,-17,17,2.2,GOLD); o.alpha_composite(outline(g)); d=new(); disc(d,f,13.5,STEEL,(7.5,LAVA)); o.alpha_composite(outline(d)); return o
B=Ax((8,82),(86,22))
def stock(o,X,ramp=WOOD):
    """개머리와 손잡이."""
    s=new(); slab(s,X,-3,22,-5,9,-6,6,2.8,ramp); h=new(); rod(h,X(30,6),X(24,25),4.0,ramp,((.7,1,GOLD),)); o.alpha_composite(layers(h,s))
def barrel(o,X,t0,t1,h0,h1,ramp,face): e=new(); slab(e,X,t0,t1,-h0,h0,-h1,h1,min(h0,h1)*.42,ramp,face); o.alpha_composite(outline(e))
def hoop(o,X,t,h,w=6,ramp=GOLD): e=new(); slab(e,X,t,t+w,-h,h,-h,h,2.2,ramp); o.alpha_composite(outline(e))
class Big(Ax):
    k=1.0; c=50; z=50
    def __call__(a,t,s=0): return Ax.__call__(a,a.z+(t-a.c)*a.k,s*a.k)
def canA():   # 용머리 포: 포신 끝이 통째로 입 벌린 화룡의 머리
    o=new(); stock(o,B); barrel(o,B,14,56,10,12,ROCK,INK2); e=new(); crack(e,B,[(20,0),(28,-3),(35,3),(44,-1),(50,1)],1.7); o.alpha_composite(e); hoop(o,B,16,12.5); hoop(o,B,38,13.5)
    X=Big((8,82),(88,20)); X.k=1.42; X.z=58
    for l,s,h in ((40,-3,5),(45,2,6),(38,7,4.6)): flame(o,B,62,1,l-4,s*1.2,h)
    old=IF.Y; IF.Y=X
    try: IF.dragon(o,(INK2,LAVA[0],LAVA[1]),GOLD,50)
    finally: IF.Y=old
    return o
def canB():   # 화산 구포: 화산 모양으로 벌어진 바위 포구에 용암이 끓는다
    o=new(); stock(o,B); 
    for l,s,h in ((25,-15,6),(30,-7,6.5),(35,0,7),(30,8,6.5),(24,15,6)): flame(o,B,68,s,l-4,s*.25,h)
    barrel(o,B,16,48,13,11,ROCK,INK2); barrel(o,B,44,78,11,22,ROCK,INK2); e=new()
    for p in ([(47,0),(56,-2),(64,3),(76,0)],[(56,-2),(65,-9),(76,-13)],[(58,0),(67,10),(76,13)],[(20,0),(30,3),(42,-1)]): crack(e,B,p,1.7)
    o.alpha_composite(e); hoop(o,B,14,15); hoop(o,B,42,14); e=new(); slab(e,B,74,81,-24,24,-23,23,2.4,GOLD); o.alpha_composite(outline(e)); return o
def canC():   # 화염 강철포: 강철 포신 틈으로 불빛이 새고, 포구에 금빛 불꽃 장식
    o=new(); stock(o,B); barrel(o,B,12,72,12,11,IRON,PAL['metal'][0]); e=new(); slab(e,B,26,62,-4.6,4.6,-4.6,4.6,1.4,(INK,INK,INK),LAVA[1]); crack(e,B,[(29,0),(38,-1),(47,1),(59,0)],2.4); o.alpha_composite(e)
    for s in (-1,1):
        for t,l in ((76,14),(67,11)): e=new(); spike(e,B(t,s*10),B(t-11,s*(12+l)),5,GOLD); o.alpha_composite(outline(e))
    for l,s,h in ((22,-10,5.4),(29,0,6.4),(22,10,5.4)): flame(o,B,76,s,l-4,s*.2,h)
    hoop(o,B,12,14.5); hoop(o,B,42,13.5,5); barrel(o,B,66,82,12,17,IRON,INK2); e=new(); crack(e,B,[(69,-1),(74,-7),(79,-11)]); crack(e,B,[(69,1),(74,7),(79,11)]); o.alpha_composite(e); hoop(o,B,79,18.5,6); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('gauntlet',(gauA,gauB,gauC)),('cannon',(canA,canB,canC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/volcano.png')
