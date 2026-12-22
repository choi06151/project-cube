# 바람 사냥활(외관 bow_A)의 게임 크기 그림: 각도·당김마다 새로 찍는다(비트맵 회전 없음). PROVISIONAL(확정 아님).
import os, sys, math
HERE_ART=os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0,os.path.join(HERE_ART,'..','weapon-looks-v1'))
import facet as fc
GOLD,WOOD,WIND=fc.PAL['gold'],fc.PAL['wood'],fc.PAL['desert']; WHITE=fc.PAL['metal'][3]
S=.62; C=48; _b={}; _a={}
def frame(ang):
    a=math.radians(ang); u=(math.cos(a),-math.sin(a)); v=(math.sin(a),math.cos(a))      # 앞(화면), 옆(동쪽을 볼 때 아래)
    return lambda f,s:(C+(u[0]*f+v[0]*s)*S,C+(u[1]*f+v[1]*s)*S)
def nock(pull): return -5-22*pull       # 시위 가운데가 뒤로 간 자리(아이콘 단위)
def bow_img(ang,pull=0,wave=0):
    """그립이 가운데(48,48). ang: 쏘는 쪽 화면 각(위가 +90)."""
    key=(round(ang/3)*3%360,round(pull,1),wave%4)
    if key in _b: return _b[key]
    X=frame(key[0]); k=key[1]; P=[(9,0),(12-k,11),(7-3*k,25-k),(-4-6*k,36-3*k),(-3-9*k,44-4*k)]; W=[w*S*1.12 for w in (3.6,4.6,4.2,3.0,1.2)]
    st=fc.new(); tip=(-4-6*k,37-3*k)
    for s in (1,-1): fc.line(st,X(tip[0],s*tip[1]),X(nock(k),0),WHITE)
    rib=fc.new(); t=X(tip[0],tip[1])
    for i,(l,h,d) in enumerate(((19,2.4,-28),(15,2.0,10))):
        a=math.radians(key[0]+180+d+(8,0,-8,0)[(key[2]+i)%4]); e=fc.new(); fc.spike(e,t,(t[0]+l*S*math.cos(a),t[1]-l*S*math.sin(a)),h,WIND); rib.alpha_composite(fc.outline(e))
    b=fc.new(); f=fc.two(WOOD,WOOD)
    for s in (1,-1): fc.band(b,[X(x,s*y) for x,y in P],W,f)
    g=fc.new(); fc.rod(g,X(9.5,-8),X(9.5,8),3.0,WIND,((0,.22,GOLD),(.78,1,GOLD)))
    for s in (1,-1): fc.disc(g,X(tip[0],s*tip[1]),2.0,GOLD)
    o=st; o.alpha_composite(rib); o.alpha_composite(fc.layers(b,g)); _b[key]=o; return o
def arrow_img(ang,big=0):
    """오늬(뒤끝)가 가운데(48,48)."""
    key=(round(ang/3)*3%360,big)
    if key in _a: return _a[key]
    X=frame(key[0]); L=(46,62)[big]; w=(1.1,1.7)[big]; h=(3.6,6)[big]; k=fc.new()
    fc.rod(k,X(2,0),X(L-6,0),w,WOOD if not big else WIND); fc.spike(k,X(L-10,0),X(L+4,0),h,(WIND[1],WIND[2],WHITE))
    for s in (1,-1): fc.poly(k,[X(9,0),X(5,s*(5+2*big)),X(-2,s*(5+2*big)),X(1,0)],WIND[2] if s<0 else WIND[1])
    _a[key]=fc.outline(k); return _a[key]
