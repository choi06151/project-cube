# 그림자 쌍단검을 게임용 아틀라스 1장 + JSON 으로 내보낸다. 실행: python export_game.py
# 좌표: 각 조각의 위치는 "그 프레임의 몸 발밑 지면점" 기준 픽셀(위가 +). 전진(root)은 게임이 플레이어를 옮긴다.
import os, json, sys
from PIL import Image
HERE=os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', 'common'))
from atlas import Pieces, write_atlas
exec(open(os.path.join(HERE,'engine.py'),encoding='utf-8').read())
exec(open(os.path.join(HERE,'weapon.py'),encoding='utf-8').read())
# 맞은 자리 효과(불꽃·고리·파편)는 따로 추가하기로 해서 굽지 않는다(디렉터 2026-12-22).
for k in ('burst','ring','shards'): FX[k]=lambda *a,**kw: None
W=H=900; CX=CY=450      # 늘어난 선이 잘리지 않게 작업 판을 넓힌다
OUT=os.path.normpath(os.path.join(HERE,'..','..','..','..','Assets','03.Art','Resources','Weapons','ShadowDaggers'))
os.makedirs(OUT,exist_ok=True)
BW,BH,BY=120,112,3      # 몸 칸(높이는 56 의 배수: 주인공 톤 셰이더의 세로 음영 주기), 발밑 여백
PIECES=Pieces(); images=PIECES.images
# 몸은 게임이 지금 쓰는 8방향 시트에서 그대로 가져온다(색·얼굴 방향이 평소 모습과 같아야 한다). 시트가 바뀌면 다시 내보낸다.
CELL=66; SHEET_FOOT=59; IDLE_COL,WALK_COL,RUN_COL=0,4,36
_res=os.path.join(OUT,'..','..','Player')
SHEETS={k:Image.open(os.path.join(_res,n)).convert('RGBA') for k,n in (('base','player_default.png'),('diag','player_default_diagonal.png'))}
ROWS={270:('base',0),315:('diag',0),0:('base',1),45:('diag',1),90:('base',2),135:('diag',2),180:('base',3),225:('diag',3)}
def body(aim,b):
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
add=PIECES.add
def trim(layer,ax,ay):
    box=layer.getbbox()
    if not box: return None
    return dict(i=add(layer.crop(box)),x=box[0]-ax,y=ay-box[3],on=True)
clips=[]
# 8방향: 단검·이펙트·전진은 그 각도 그대로 계산한다.
FACE.update({'SE':315,'NE':45,'NW':135,'SW':225}); BYANG.update({315:'SE',45:'NE',135:'NW',225:'SW'})
# 배치 규칙은 4방향과 같다: 무기 = 등 뒤쪽.
WPOS.update({315:(-26,10),45:(-26,-10),135:(26,-10),225:(26,10)})
class Ctx8(Ctx):
    def __init__(s,d): s.d=d; s.aim=FACE[d]; s.m=-1 if d in ('W','NW','SW') else 1
for d in ('E','NE','N','NW','W','SW','S','SE'):
    c=Ctx8(d)
    idle=render(c,[I2(110,i) for i in range(8)])
    jobs=[('Idle',idle,False)]
    for k,seq in enumerate(HITS):
        jobs.append((f'Attack{k+1}',render(c,hit_clip(seq)),True))
    jobs.append(('Special',render(c,hit_clip(nando_seq())),True))
    for name,fr,acting in jobs:
        frames=[]; base=fr[0]['root']
        for f in fr:
            rx,rd=f['root']; ax,ay=round(CX+rx), round(CY-rd*SQ+GROUND)
            out=dict(ms=f['ms'],angle=round(f['ang'],1),shake=f['shake'],behind=bool(f['behind']),
                     rootX=round(rx-base[0],2),rootY=round(rd-base[1],2))
            for n in ('shadow','after','back','weapon','front'):
                t=trim(f['L'][n],ax,ay)
                if t: out[n]=t
            if acting:
                bx,by,bim=f['body']
                cell=Image.new('RGBA',(BW,BH))
                # 원본 몸 칸(120)의 발 선 96 을 새 칸의 아래에서 BY 위로 옮긴다. hop 은 그대로 남는다.
                hop=ay-(by+BFOOT)
                cell.paste(bim,(0,BH-BY-hop-BFOOT),bim)
                out['body']=dict(i=add(cell),x=-BW//2,y=-BY,on=True)
                # 단검과 궤적은 뛰어오른 몸과 함께 올라간다.
                for n in ('after','back','weapon','front'):
                    if n in out: out[n]['y']+=int(hop)
            frames.append(out)
        clips.append(dict(name=name,direction=d,frames=frames))
# 판정 프레임이 클립 안에 있는지 확인한다.
steps={f'Attack{i+1}':s for i,s in enumerate(MOTION['combo'])}
steps['Special']=MOTION['special']
for clip in clips:
    for hit in steps.get(clip['name'],{}).get('hits',[]): assert 0<=hit['frame']<len(clip['frames'])-RETURN,(clip['name'],hit)
# 주무기 칸 그림: X 로 교차한 두 자루(디렉터 선택 2026-12-22). 게임이 이 조각을 그대로 보여 준다.
icon=add(dg.make_icon())
# 대기 몸의 손 자리는 직검과 같은 몸이라 같은 값을 쓴다.
_travel=json.load(open(os.path.join(OUT,'..','TravelerSword','motion.json'),encoding='utf-8'))
MOTION['restHands']=_travel['motion']['restHands']
AH=write_atlas(OUT,images,4096,MOTION,clips,clip_names=CLIP_NAMES,hasIcon=True,icon=icon)
print('images',len(images),'atlas',4096,AH)
for cl in clips:
    if cl['direction']=='E': print(cl['name'],len(cl['frames']),sum(f['ms'] for f in cl['frames']),'ms root',cl['frames'][-1]['rootX'])
