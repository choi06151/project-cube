# 설원 무기 외관 후보: 서리 차크람·설인의 대망치 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python snow.py
from facet import *
GOLD,WOOD,STEEL,SNOW,ICE=PAL['gold'],PAL['wood'],PAL['metal'][:3],PAL['snow'],PAL['ice']
BRIGHT=PAL['metal'][1:4]; O=(48,48)
def at(o,r,deg): a=math.radians(deg); return (o[0]+r*math.cos(a),o[1]+r*math.sin(a))
def ring(im,o,R,mid,r,n,front,back,rot=0):
    """각진 고리: 바깥 빗면과 안쪽 빗면."""
    for i in range(n):
        a,b=rot+i*360/n,rot+(i+1)*360/n; m=math.radians((a+b)/2); v=np.array([math.cos(m),math.sin(m)])
        poly(im,[at(o,R,a),at(o,R,b),at(o,mid,b),at(o,mid,a)],tone(*v,front)); poly(im,[at(o,mid,a),at(o,mid,b),at(o,r,b),at(o,r,a)],tone(*(-v),back))
def fin(im,o,r0,r1,a0,a1,sweep,ramp,edge=None):
    """회전 방향으로 휜 날: 뒷면·앞면 두 면과 밝은 날선."""
    p,q,t,m=at(o,r0,a0),at(o,r0,a1),at(o,r1,a1+sweep),at(o,(r0+r1)*.5,(a0+a1)/2+sweep*.35)
    e=at(o,(r0+r1)*.56,a0+sweep*.30)
    va=math.radians((a0+a1)/2+sweep*.5); out=np.array([math.cos(va),math.sin(va)]); tan=np.array([-out[1],out[0]])*(1 if sweep>0 else -1)
    poly(im,[p,e,t,m],tone(*(out-tan*.6),ramp)); poly(im,[p,m,t,q],tone(*(tan-out*.2),ramp))
    if edge: line(im,e,t,edge)
def chakA():   # 얼음 톱날: 휜 얼음 날 여섯 장이 도는 고리
    k=new(); o=new()
    for i in range(6):
        e=new(); a=i*60+10; P=[at(O,q,a+d) for q,d in ((23,-6),(31,4),(38,18),(46,38))]
        band(e,P,[7.6,6.8,4.6,.3],lambda k,n,u,left,s,w:M3 if s>w-1.3 and light(*n)>-.35 else tone(*n,ICE) if k>0 else tone(*(-n),SNOW)); o.alpha_composite(outline(e))
    b=new(); ring(b,O,29,24.5,19,12,SNOW,SNOW,15); g=new()
    for a in (45,225): rod(g,at(O,24,a-17),at(O,24,a+17),4.6,WOOD,((0,.2,GOLD),(.8,1,GOLD)))
    o.alpha_composite(layers(b,g)); return o
def chakB():   # 눈꽃: 여섯 갈래 눈송이 모양 칼날
    o=new(); s=new()
    for i in range(6):
        a=-90+i*60
        for d in (-1,1): spike(s,at(O,28,a),at(at(O,28,a),13,a+d*55),3.0,ICE)
    o.alpha_composite(outline(s)); s=new()
    for i in range(6): spike(s,at(O,14,-90+i*60),at(O,46,-90+i*60),6.2,SNOW)
    o.alpha_composite(outline(s)); b=new(); ring(b,O,21,17.5,13.5,12,GOLD,GOLD,15); g=new(); star(g,O,12,4.6,6,math.radians(-60),ICE)
    o.alpha_composite(layers(b,g)); return o
def chakC():   # 세 갈래 빙하 초승달: 큼직한 초승달 날 셋이 맞물려 돈다
    o=new()
    for i in range(3):
        e=new(); a=-130+i*120; P=[at(O,r,a+q) for r,q in ((17,-20),(31,8),(37,36),(38,64),(43,92))]
        band(e,P,[7.0,9.0,7.6,5.0,.3],lambda k,n,u,left,s,w:(M3 if s>w-1.5 and light(*n)>0 else ICE[2] if s>w-1.5 else tone(*n,ICE)) if k>.1 else tone(*(-n),SNOW) if k>-.55 else tone(*(-n),STEEL))
        o.alpha_composite(outline(e))
    b=new(); ring(b,O,17.5,14,10,12,GOLD,GOLD,15); g=new(); disc(g,O,7.2,SNOW,(4.6,ICE)); o.alpha_composite(layers(b,g)); return o
# ---------- 대망치: 자루 왼쪽 아래 → 머리 오른쪽 위 ----------
S0,S1=(13,87),(52,44); D=np.array([S1[0]-S0[0],S1[1]-S0[1]],float); D/=np.linalg.norm(D); Q=np.array([-D[1],D[0]]); DEG=math.degrees(math.atan2(D[1],D[0]))
def U(t,s): return tuple(np.array(S1)+D*t+Q*s)
def block(im,t0,t1,s0,s1,b,ramp,face=None):
    """모서리를 깎은 덩어리. t: 자루 방향, s: 가로."""
    c=[(t0,s0),(t1,s0),(t1,s1),(t0,s1)]; i=[(t0+b,s0+b),(t1-b,s0+b),(t1-b,s1-b),(t0+b,s1-b)]
    for k,n in enumerate((-Q,D,Q,-D)): j=(k+1)%4; poly(im,[U(*c[k]),U(*c[j]),U(*i[j]),U(*i[k])],tone(*n,ramp))
    poly(im,[U(*p) for p in i],face or ramp[1])
def shaft(ramp=WOOD,wrap=ICE):
    h=new(); rod(h,S0,S1,3.4,ramp,((.0,.07,GOLD),(.14,.20,GOLD),(.20,.40,wrap),(.40,.46,GOLD))); disc(h,S0,4.6,GOLD); return h
def fur(cx,s0,s1,n,ln,ramp=SNOW):
    """털: 아래로 뾰족하게 늘어지는 큼직한 다발."""
    o=new()
    for r in (0,):          # 한 겹만: 겹치면 잔무늬가 된다
        e=new()
        for i in range(n-r):
            s=s0+(s1-s0)*(i+.5+r*.5)/n; spike(e,U(cx+3,s),U(cx-ln*(1 if i%2 else .75)+r*-1,s),(s1-s0)/n*.72,ramp)
        o.alpha_composite(outline(e))
    return o
def hamA():   # 얼음덩이 망치: 통얼음 머리에 금테, 때리는 면에 고드름
    k=new()
    for t,s,l in ((-3,-24,9),(6,-24,13),(15,-24,9),(-3,24,9),(6,24,13),(15,24,9)): spike(k,U(t,s*.9),U(t,s+math.copysign(l,s)),5,ICE)
    b=new(); block(b,-9,21,-24,24,6,ICE)
    px=b.load()
    for a,c in (((13,-14),(1,-5)),((13,-8),(6,-3)),((9,13),(-1,20))): line(b,U(*a),U(*c),ICE[2])
    g=new(); block(g,-12,24,-7,7,3.2,GOLD); d=new(); star(d,U(6,0),6.5,3,4,math.radians(DEG),SNOW); return layers(shaft(),k,b,g,d)
def hamB():   # 설인의 머리: 뿔 달린 강철 머리에 흰 털
    k=new()
    for s in (1,-1): band(k,[U(10,s*20),U(12,s*28),U(21,s*31),U(33,s*24)],[5.6,5.0,3.6,.3],two(GOLD,GOLD))
    b=new(); block(b,-6,20,-21,21,5,STEEL); e=new()
    for s in (1,-1): block(e,-9,23,s*20-3.5,s*20+3.5,2.4,GOLD)
    f=fur(2,-16,16,4,14); g=new(); disc(g,U(9,0),7.0,GOLD,(4.0,ICE)); o=layers(shaft(WOOD,SNOW),k,b,e); o.alpha_composite(f); o.alpha_composite(layers(g)); return o
def hamC():   # 빙하 파쇄자: 강철 틀을 뚫고 얼음 결정이 솟은 머리
    k=new()
    for t,s,tt,ss,h in ((8,-9,33,-24,7.5),(12,-1,42,-5,7.5),(10,8,34,15,7.5),(4,-14,8,-38,7.5),(4,14,10,37,7.5),(0,-10,-10,-28,5.5),(0,10,-8,27,5.5)): e=new(); spike(e,U(t,s),U(tt,ss),h,ICE); k.alpha_composite(outline(e))
    b=new(); block(b,-8,16,-17,17,5,STEEL); g=new(); disc(g,U(4,0),8.2,GOLD,(5.0,SNOW)); o=outline(shaft(WOOD,ICE)); o.alpha_composite(k); o.alpha_composite(layers(b,g)); return o
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('chakram',(chakA,chakB,chakC)),('hammer',(hamA,hamB,hamC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/snow.png')
