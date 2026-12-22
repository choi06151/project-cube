# 바람 사냥활·별빛 마법봉 외관 후보 3종씩(96x96). PROVISIONAL(확정 아님). 실행: python common.py
from facet import *
GOLD,WOOD,STEEL,SNOW=PAL['gold'],PAL['wood'],PAL['metal'][:3],PAL['snow']
WIND,FOREST,LAKE,ICE=PAL['desert'],PAL['forest'],PAL['lake'],PAL['ice']
A=24   # 활을 기울이는 각도
def T(x,y): return turn((x,y),A,(47,48))
def limbs(im,P,W,paint_up,paint_dn):
    band(im,[T(x,-y) for x,y in P],W,paint_up); band(im,[T(x,y) for x,y in P],W,paint_dn)
def string(im,x,y,pull=0):
    for s in (1,-1): line(im,T(x,s*y),T(x+pull,0),PAL['metal'][3])
def arrow(im,x0,x1,head,ramp,feather):
    rod(im,T(x1,0),T(x0+6,0),1.1,WOOD); spike(im,T(x0+9,0),T(x0-3,0),4.2,ramp)
    for s in (1,-1): poly(im,[T(x1-8,0),T(x1-3,s*4.5),T(x1+2,s*4.5),T(x1-1,0)],feather[2] if s<0 else feather[0])
def bowA():   # 사냥꾼의 활: 두툼한 나무 활대 + 금 고정쇠 + 바람빛 천
    P=[(-9,0),(-12,11),(-7,25),(4,36),(3,44)]; W=[3.6,4.6,4.2,3.0,1.2]
    s=new(); string(s,5,37); b=new(); f=two(WOOD,WOOD); limbs(b,P,W,f,f)
    g=new(); rod(g,T(-9.5,-8),T(-9.5,8),4.2,WIND,((0,.2,GOLD),(.8,1,GOLD)))
    for y in (-37,37): disc(g,T(4,y),2.9,GOLD)
    k=new()
    t=T(4,37)      # 아래 고정쇠에 매달려 바람에 날리는 깃 두 장
    for dx,dy,h in ((16,3,3.4),(12,11,3.0)): e=new(); spike(e,(t[0]+2,t[1]+1),(t[0]+dx,t[1]+dy),h,WIND); k.alpha_composite(outline(e))
    o=outline(s); o.alpha_composite(k); o.alpha_composite(layers(b,g)); return o
def bowB():   # 날개 활: 활대 등에 바람 깃이 층층이 돋는다
    P=[(-8,0),(-11,10),(-5,24),(6,35),(8,43)]; W=[3.4,4.4,4.0,2.8,.8]
    s=new(); string(s,8,37); k=new()
    for y,x,tx,ty,h in ((9,-10,-20,19,4.6),(15,-9,-24,31,5.4),(22,-6,-22,42,5.6),(30,1,-9,47,4.4)):
        for q in (1,-1): e=new(); spike(e,T(x+3,q*y),T(tx,q*ty),h,WIND); k.alpha_composite(outline(e))   # 깃마다 먹선을 둘러 겹쳐 쌓는다
    b=new(); f=two(GOLD,GOLD); limbs(b,P,W,f,f); g=new()
    rod(g,T(-8.5,-7),T(-8.5,7),3.8,WOOD); disc(g,T(-10,0),5.4,GOLD,(2.3,WIND))
    o=outline(s); o.alpha_composite(k); o.alpha_composite(layers(b,g)); return o
def bowC():   # 칼바람 활: 강철 활대에 바람빛 홈, 화살을 건 모습
    P=[(-10,0),(-14,9),(-8,24),(6,33),(1,44)]; W=[3.6,5.6,5.0,3.6,.4]
    s=new(); string(s,6,33,10); b=new()
    limbs(b,P,W,two(STEEL,STEEL,WIND[1]),two(STEEL,STEEL,WIND[1]))
    k=new()
    for q in (1,-1): spike(k,T(-12,q*13),T(-22,q*25),4.0,STEEL)
    a=new(); arrow(a,-24,19,0,WIND,WIND); g=new(); rod(g,T(-10,-7),T(-10,7),4.0,WOOD,((0,.2,GOLD),(.8,1,GOLD)))
    return layers(s,k,b,g,a)
S0,S1=(19,83),(56,38)     # 마법봉: 아래 왼쪽 → 위 오른쪽
D=np.array([S1[0]-S0[0],S1[1]-S0[1]],float); D/=np.linalg.norm(D); Q=np.array([-D[1],D[0]])
def U(t,s): return tuple(np.array(S1)+D*t+Q*s)
UP=math.atan2(D[1],D[0])
def shaft(ramp,wrap):
    h=new(); rod(h,S0,S1,3.0,ramp,((.0,.07,GOLD),(.16,.34,wrap),(.86,1,GOLD))); disc(h,S0,4.0,GOLD); return h
def wandA():   # 큰 별: 태양의 대검과 짝이 되는 금빛 별
    k=new(); star(k,U(14,0),21,9.5,5,UP,GOLD); g=new(); disc(g,U(14,0),6.4,GOLD,(3.4,LAKE))
    w=new()
    for s in (1,-1): spike(w,U(0,0),U(-5,s*13),3.6,GOLD)
    return layers(w,shaft(WOOD,LAKE),k,g)
def wandB():   # 초승달이 별을 품는다
    c=new(); o=U(15,0); P=[tuple(np.array(o)+16*(D*math.cos(a)+Q*math.sin(a))) for a in np.radians([205,170,130,90,50,15])]
    P=[tuple(np.array(o)+16*(D*math.cos(a)+Q*math.sin(a))) for a in np.radians([325,280,235,190,145,100,55])]
    band(c,P,[.4,3.2,5.0,5.6,5.0,3.2,.4],two(GOLD,GOLD)); k=new(); star(k,U(17,0),11.5,5,5,UP,SNOW); g=new(); disc(g,U(0,0),4.6,GOLD,(1.8,LAKE))
    return layers(shaft((INK2,)+SNOW[:2],GOLD),c,k,g)
def wandC():   # 별조각: 금 갈퀴 사이에 떠 있는 네 갈래 별 수정
    p=new()
    for s in (1,-1): band(p,[U(-2,0),U(3,s*11),U(14,s*17),U(27,s*12)],[3.0,4.2,3.6,.4],two(GOLD,GOLD))
    k=new(); star(k,U(18,0),16,5.5,4,UP,LAKE); star(k,U(18,0),7,2.8,4,UP,ICE)
    t=new(); star(t,U(-6,20),5,2,4,0,SNOW); star(t,U(6,-25),4,1.8,4,0,SNOW)
    g=new(); disc(g,U(-1,0),4.6,GOLD); return layers(shaft(WOOD,LAKE),p,k,t,g)
if __name__=='__main__':
    o=Image.new('RGBA',(394*3+10,389*2+10),(58,66,58,255))
    for j,(n,fs) in enumerate((('bow',(bowA,bowB,bowC)),('wand',(wandA,wandB,wandC)))):
        for i,f in enumerate(fs):
            im=f(); im.save(f'{HERE}/{n}_{"ABC"[i]}.png'); cs=[c for _,c in im.getcolors(9999) if c[3]]
            print(n,"ABC"[i],im.getbbox(),len(cs),all(c in ALLOWED for c in cs)); o.alpha_composite(im.resize((384,384),0),(10+i*394,5+j*389))
    o.save(f'{HERE}/common.png')
