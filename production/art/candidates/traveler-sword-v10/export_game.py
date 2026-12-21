# X 일섬을 게임용 아틀라스 1장 + JSON 으로 내보낸다. 실행: python export_game.py
# 좌표: 각 조각의 위치는 "그 프레임의 몸 발밑 지면점" 기준 픽셀(위가 +). 전진(root)은 게임이 플레이어를 옮긴다.
import os, json
from PIL import Image
HERE=os.path.dirname(os.path.abspath(__file__))
src=open(os.path.join(HERE,'gen.py'),encoding='utf-8').read()
exec(src[:src.index('meta={}')])
exec(open(os.path.join(HERE,'blade.py'),encoding='utf-8').read())
# 디렉터 요청(2026-12-21): 터지는 별 모양만 굽지 않는다(피격 효과는 따로 추가한다).
FX['burst']=lambda *a,**k: None
exec(open(os.path.join(HERE,'weapon.py'),encoding='utf-8').read())
# 특수기 돌진 거리(도트). 검은 몸에 붙인 채 옮기고 지나간 선·파편은 길이를 늘인다.
DASH=MOTION['dashPixels']; _k=DASH/max(f['b']['fwd'] for f in X_SP)
for f in X_SP:
    _shift=f['b']['fwd']*(_k-1); f['b']['fwd']*=_k
    f['sw']=(f['sw'][0]+_shift,)+tuple(f['sw'][1:])
    _fx=[]
    for n,a in f['fx']:
        if n=='line': a=((a[0][0]*_k,)+a[0][1:],(a[1][0]*_k,)+a[1][1:])+tuple(a[2:])
        elif n in ('burst','ring','shards'): a=(a[0]*_k,)+tuple(a[1:])
        _fx.append((n,a))
    f['fx']=_fx
W=H=900; CX=CY=450      # 늘어난 선이 잘리지 않게 작업 판을 넓힌다
OUT=os.path.normpath(os.path.join(HERE,'..','..','..','..','Assets','03.Art','Resources','Weapons','TravelerSword'))
os.makedirs(OUT,exist_ok=True)
BW,BH,BY=120,112,3      # 몸 칸(높이는 56 의 배수: 주인공 톤 셰이더의 세로 음영 주기), 발밑 여백
images=[]; keys={}

# 몸은 게임이 지금 쓰는 8방향 시트에서 그대로 가져온다(색·얼굴 방향이 평소 모습과 같아야 한다). 시트가 바뀌면 다시 내보낸다.
CELL=66; SHEET_FOOT=59; IDLE_COL,WALK_COL,RUN_COL=0,4,36
_res=os.path.join(OUT,'..','..','Player')
SHEETS={k:Image.open(os.path.join(_res,n)).convert('RGBA') for k,n in (('base','player_default.png'),('diag','player_default_diagonal.png'))}
ROWS={270:('base',0),315:('diag',0),0:('base',1),45:('diag',1),90:('base',2),135:('diag',2),180:('base',3),225:('diag',3)}
import importlib.util
_spec=importlib.util.spec_from_file_location('ilseom_rig',os.path.join(HERE,'rig.py'))
rig=importlib.util.module_from_spec(_spec); _spec.loader.exec_module(rig)
def body(aim,b):
    if 'rig' in b:               # 공격 동작: 자세 리그(팔은 망토 안)
        cell,hand=rig.draw(b['aimdir'],b['rig'])
        b['hand']=hand
        out=Image.new('RGBA',(BC,BC)); out.paste(cell,((BC-CELL)//2,BFOOT-SHEET_FOOT))
        return out
    sheet,row=ROWS[round(((aim+90*b['turn'])%360)/45)*45%360]
    pace=max(b['stream'],b['stride'])
    column=RUN_COL+2 if pace>=2 else WALK_COL+2 if pace else IDLE_COL+b['bob']
    im=SHEETS[sheet].crop((column*CELL,row*CELL,(column+1)*CELL,(row+1)*CELL))
    sx,sy=b['sx'],b['sy']; ca=math.cos(math.radians(aim)); sa=math.sin(math.radians(aim))
    shear=b['lean']*ca; sy*=1+0.007*b['lean']*sa
    w,h=round(CELL*sx),round(CELL*sy); im=im.resize((w,h),Image.NEAREST); foot=round(SHEET_FOOT*sy)
    out=Image.new('RGBA',(BC,BC))
    for y in range(h):
        line=im.crop((0,y,w,y+1)); off=round(shear*max(0,foot-y)/55)
        out.paste(line,((BC-w)//2+off,BFOOT-foot+y),line)
    return out
def add(im):
    k=(im.size,im.tobytes())
    if k not in keys: keys[k]=len(images); images.append(im)
    return keys[k]
def trim(layer,ax,ay):
    box=layer.getbbox()
    if not box: return None
    return dict(i=add(layer.crop(box)),x=box[0]-ax,y=ay-box[3],on=True)
clips=[]
# 8방향: 검·이펙트·전진은 그 각도 그대로 계산한다.
FACE.update({'SE':315,'NE':45,'NW':135,'SW':225}); BYANG.update({315:'SE',45:'NE',135:'NW',225:'SW'})
# 배치 규칙은 4방향과 같다: 무기 = 등 뒤쪽, 코어 = 바라보는 쪽.
WPOS.update({315:(-26,10),45:(-26,-10),135:(26,-10),225:(26,10)})
CPOS={a:(-x*0.9,4) for a,(x,_) in WPOS.items()}
class Ctx8(Ctx):
    def __init__(s,d): s.d=d; s.aim=FACE[d]; s.m=-1 if d in ('W','NW','SW') else 1
GAP=40   # 손과 검 가운데 사이의 최소 거리(도트)
def acted(c,name,full,first,last):
    """동작 구간에 자세·뛰어오름·팔 목표(그 프레임의 검 자리)를 붙여 그린다."""
    full=list(full); poses=rig.MOVES[name]
    assert len(poses)==last-first,(name,len(poses),last-first)
    for k,i in enumerate(range(first,last)):
        f=dict(full[i]); pose,hop=poses[k]
        f['b']=dict(f['b'],rig=pose,hop=hop,aimdir=c.d)
        full[i]=f
    out=render(c,full)[first:last]
    for k,i in enumerate(range(first,last)): out[k]['hand']=full[i]['b']['hand']
    return out
# 디렉터 요청(2026-12-21): 속도감, 이어서 무게감. 프레임 시간만 다시 매긴다(준비에 뜸 → 베기는 한순간 → 타격 직후 멈칫 → 복귀는 빠르게). PROVISIONAL(확정 아님).
TEMPO={'Attack1':[75,90,30,130,50,35,35,40],
       'Attack2':[90,30,130,50,35,35,40],
       'Attack3':[200,30,90,40,160,80,50,40,40,45],
       'Special':[60,70,70,80,30,80,40,40,50,130,50,40,40,40]}
for d in ('E','NE','N','NW','W','SW','S','SE'):
    c=Ctx8(d)
    idle=render(c,[I(110,i) for i in range(8)])
    jobs=[('Idle',idle,False)]
    # 3연속 베기는 클릭마다 한 단계씩 쓰도록 나눈다. 각 단계 끝에는 검이 돌아오는 3프레임이 붙는다.
    for name,a,b in (('Attack1',0,5),('Attack2',5,9),('Attack3',9,len(X_ATK))):
        full,a0,a1=timeline(X_ATK[:b]); jobs.append((name,acted(c,name,full,a0+a,a1),True))
    full,s0,s1=timeline(X_SP); jobs.append(('Special',acted(c,'Special',full,s0,s1),True))
    for name,fr,acting in jobs:
        frames=[]; base=fr[0]['root']
        if name in TEMPO: assert len(TEMPO[name])==len(fr),(name,len(fr))
        for k,f in enumerate(fr):
            if name in TEMPO: f['ms']=TEMPO[name][k]
            rx,rd=f['root']; ax,ay=round(CX+rx), round(CY-rd*SQ+GROUND)
            out=dict(ms=f['ms'],shake=f['shake'],behind=bool(f['behind']),
                     rootX=round(rx-base[0],2),rootY=round(rd-base[1],2))
            for n in ('shadow','after','back','weapon','front'):
                t=trim(f['L'][n],ax,ay)
                if t: out[n]=t
            if acting:
                bx,by,bim=f['body']
                cell=Image.new('RGBA',(BW,BH))
                # 원본 몸 칸(120)의 발 선 96 을 새 칸의 아래에서 BY 위로 옮긴다. hop 은 그대로 남는다.
                hop=ay-(by+BFOOT)
                top=BH-BY-hop-BFOOT
                cell.paste(bim,(0,top),bim)
                out['body']=dict(i=add(cell),x=-BW//2,y=-BY,on=True)
                # 검과 궤적은 뛰어오른 몸과 함께 올라간다. 손 자리는 힘줄기의 시작점이다.
                for n in ('after','back','weapon','front'):
                    if n in out: out[n]['y']+=int(hop)
                hx,hy=f['hand']
                out['hand']=True; out['handX']=round(hx-CELL/2); out['handY']=round(SHEET_FOOT-hy+hop)
                # 검은 손에서 GAP 이상 떨어뜨린다. 쥔 것처럼 보이지 않게(마지막 복귀 3프레임은 대기 자리로 돌아가므로 제외).
                if 'weapon' in out and len(frames)<len(fr)-3:
                    w=out['weapon']; im=images[w['i']]
                    vx=w['x']+im.width/2-out['handX']; vy=w['y']+im.height/2-out['handY']; gap=math.hypot(vx,vy)
                    if gap<GAP:
                        ux,uy=(vx/gap,vy/gap) if gap>1 else (math.cos(math.radians(c.aim)),0.5)
                        dx,dy=round(ux*(GAP-gap)),round(uy*(GAP-gap))
                        for n in ('weapon','back'):
                            if n in out: out[n]['x']+=dx; out[n]['y']+=dy
            frames.append(out)
        clips.append(dict(name=name,direction=d,frames=frames))
check_motion(clips)
MOTION['restHands']=[rest_hand(d) for d in ('E','NE','N','NW','W','SW','S','SE')]
# 선반 채우기
order=sorted(range(len(images)),key=lambda i:-images[i].size[1])
AW=4096; x=y=rowh=0; pos={}
for i in order:
    w,h=images[i].size
    if x+w+2>AW: x=0; y+=rowh+2; rowh=0
    pos[i]=(x,y); x+=w+2; rowh=max(rowh,h)
AH=y+rowh
assert AH<=4096, AH
# 게임은 (동작 이름, 방향)으로 찾는다. 하나라도 빠지면 공격이 멈추므로 내보내기 전에 확인한다.
assert {(c['name'],c['direction']) for c in clips}=={(n,d) for n in ('Idle','Attack1','Attack2','Attack3','Special') for d in ('E','NE','N','NW','W','SW','S','SE')}
atlas=Image.new('RGBA',(AW,AH))
for i,(px,py) in pos.items(): atlas.paste(images[i],(px,py))
atlas.save(f'{OUT}/atlas.png')
rects=[dict(x=pos[i][0],y=AH-pos[i][1]-images[i].size[1],w=images[i].size[0],h=images[i].size[1]) for i in range(len(images))]
json.dump(dict(motion=MOTION,rects=rects,clips=clips),open(f'{OUT}/motion.json','w',encoding='utf-8'),separators=(',',':'))
print('images',len(images),'atlas',AW,AH,'colors ok')
for cl in clips:
    if cl['direction']=='E': print(cl['name'],len(cl['frames']),sum(f['ms'] for f in cl['frames']),'ms root',cl['frames'][-1]['rootX'])
