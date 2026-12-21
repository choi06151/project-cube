"""HUD 삼면 코어 큐브: 빈 슬롯 상태 도트(64x64). 확정안 = 파인 홈 + K1(가는 L 클립) + P1 색(디렉터 선택 2026-12-21).
글자: . 투명, k n 먹선, w 밝은 림, p q r = 프레임 암·중·명, y z = 금빛 클립 명·암. 실제 색은 PlayerStatHud 의 SocketColour(P1 그림자 그릇: 332a45 5b5f94 a3a8d6, 클립 ffe27a e0a83a, 디렉터 선택 2026-12-21).
면 가장자리는 세로 오프셋으로 밀어 2:1 계단이 깨끗하다. 사용: python gen_empty.py out.json (gen_cube.py 와 같은 기하)"""
import json,sys
G=64
VERTS=[(0,16),(64,16),(32,0),(32,64),(0,48),(64,48)]
def face_of(fx,fy):
    u=min(fx,G-fx)
    if 16-u/2<=fy<16+u/2:return 0
    if 16+u/2<=fy<48+u/2:return 1 if fx<32 else 2
    return -1
face={}
for y in range(G):
    for x in range(G):
        f=face_of(x+.5,y+.5)
        if f>=0 and any(abs(x+.5-a)+abs(y+.5-b)<2.6 for a,b in VERTS):f=-1
        face[(x,y)]=f
F=lambda x,y:face.get((x,y),-1)
def edges(f,fx,fy):
    u=min(fx,G-fx)
    if f==0:return {'up':fy-(16-u/2),'low':(16+u/2)-fy}
    if f==1:return {'top':fy-(16+u/2),'bot':(48+u/2)-fy,'l':fx,'r':32-fx}
    return {'top':fy-(16+u/2),'bot':(48+u/2)-fy,'l':fx-32,'r':64-fx}
def quad(f,fx,fy):
    if f==0:return [fy-(16-fx/2),fy-(16-(64-fx)/2),(16+(64-fx)/2)-fy,(16+fx/2)-fy]
    if f==1:return [fy-(16+fx/2),32-fx,(48+fx/2)-fy,fx]
    return [fy-(16+(64-fx)/2),64-fx,(48+(64-fx)/2)-fy,fx-32]
DARKW={'up','l','top'}
px={}
for y in range(G):
    for x in range(G):
        f=F(x,y)
        if f<0:continue
        fx,fy=x+.5,y+.5;e=edges(f,fx,fy);d=min(e.values());nm=min(e,key=e.get)
        sil=any(F(x+a,y+b)<0 for a,b in((1,0),(-1,0),(0,1),(0,-1)))
        crease=(f==1 and (e['top']<1 or e['r']<1)) or (f==2 and (e['top']<1 or e['l']<1)) or (f==0 and e['low']<1)
        if sil:c='w' if (f==0 and fx<32) else ('r' if (f==1 and fx<32 and e['l']<1.6) else 'n')
        elif crease:c='k'
        else:
            c='rqp'[{0:0,1:1,2:2}[f]]
            if f==0 and e['low']<2:c='q'
            elif f==1:
                if min(e['top'],e['l'])<2:c='r'
                elif min(e['bot'],e['r'])<2:c='p'
            elif f==2:
                if e['top']<2:c='q'
                elif min(e['bot'],e['r'])<2:c='n'
            floor={0:'n',1:'n',2:'k'}[f]
            if 4<=d<5:
                darkwall='k' if f==2 else 'n'
                lightwall='q' if f==2 else 'r'
                c=darkwall if nm in DARKW else lightwall
            elif d>=5:c=floor
        px[(x,y)]=c
# K1 클립: 두께 2·팔 6의 L. 몸통은 윗·왼면 q, 오른면 p.
clip={}
for (x,y) in px:
    f=F(x,y);ds=quad(f,x+.5,y+.5)
    if min(ds)<4.9:continue
    for i in range(4):
        a=ds[i];b=ds[(i+1)%4]
        if (5<=a<7 and 5<=b<11) or (5<=b<7 and 5<=a<11):clip[(x,y)]='y' if f<2 else 'z'
px.update(clip)
# 외톨이 클립 도트 정리: 위·아래·좌우 이웃 중 클립이 2개 미만이면 바닥색으로 되돌린다.
for k in list(clip):
    x,y=k
    if sum((x+a,y+b) in clip for a,b in((1,0),(-1,0),(0,1),(0,-1)))<2:
        f=F(x,y);px[k]={0:'n',1:'n',2:'k'}[f]
out=[''.join(px.get((x,y),'.') for x in range(G)) for y in range(G)]
json.dump(out,open(sys.argv[1],'w'))
