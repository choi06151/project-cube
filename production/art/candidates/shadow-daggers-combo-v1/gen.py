# 그림자 쌍단검 6연 콤보(좌클릭 한 번 = 한 타, 짧고 경쾌하게) × 4방향, 현재 주인공·삼면 코어(자리표시)와 함께. 실행: python gen.py
# 도구는 ../shadow-daggers-motion-v2/gen.py 의 정의부를 그대로 쓴다. 시간·거리는 PROVISIONAL(확정 아님).
import os, math
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
v2=open(os.path.join(HERE,'..','shadow-daggers-motion-v2','gen.py'),encoding='utf-8').read()
exec(v2[:v2.index('# ---------- X 교차')],globals())
exec(v2[v2.index('def timeline('):v2.index('allE={}')],globals())

def cr(*a): return ('cres',a)
# ---------- 6연 콤보 ----------
H1=[ # 1타 우측 올려베기: 오른손
 D(30,(8,-20,6,120),(-12,-18,6,200),B(fwd=4,sy=.95,lean=-4)),
 D(30,(52,-10,8,-50),(-12,-18,6,200),B(fwd=12,sx=1.08,sy=.92,lean=8,stream=3,stride=3),[cr(10,0,58,22,110,-50,0,8)],ghost=2,after=1,shake=2),
 D(40,(54,-14,8,-72),(-12,-18,6,200),B(fwd=14,lean=6,stream=2),[cr(10,0,60,20,110,-50,1,8),('burst',(66,-8,8,14))]),
 D(50,(40,-14,8,-80),(-8,-18,6,200),B(fwd=14,stream=1),[cr(10,0,60,20,110,-50,2,8)],ghost=1)]
H2=[ # 2타 좌측 역베기: 왼손
 D(30,(30,-18,6,-100),(10,20,6,150),B(fwd=14,sx=.95,sy=1.04,lean=-4)),
 D(30,(30,-18,6,-100),(52,12,8,55),B(fwd=22,sx=.94,sy=1.08,lean=8,stream=3,stride=3),[cr(14,0,58,22,-110,50,0,8)],ghost=2,after=1,shake=2),
 D(40,(30,-18,6,-100),(54,16,8,78),B(fwd=24,lean=6,stream=2),[cr(14,0,60,20,-110,50,1,8),('burst',(68,8,8,14,1))]),
 D(50,(30,-18,6,-100),(40,16,8,86),B(fwd=24,stream=1),[cr(14,0,60,20,-110,50,2,8)],ghost=1)]
H3=[ # 3타 교차 베기: 두 자루가 X
 D(30,(14,-30,6,-130),(14,30,6,130),B(fwd=24,sx=1.06,sy=.92,lean=-6,bob=1)),
 D(30,(64,10,8,60),(64,-10,8,-60),B(fwd=34,sx=1.1,sy=.9,lean=10,stream=3,stride=3),[('line',((16,-26,8),(92,26,8),8,0)),('line',((16,26,8),(92,-26,8),8,0))],ghost=2,after=1,shake=3),
 D(40,(68,8,8,50),(68,-8,8,-50),B(fwd=36,lean=6,stream=2),[('line',((16,-26,8),(92,26,8),6,1)),('line',((16,26,8),(92,-26,8),6,1)),('burst',(94,0,8,22))]),
 D(50,(50,10,10,40),(50,-10,10,-40),B(fwd=36,stream=1),[('shards',(94,0,8,16,0))],ghost=1)]
H4=[ # 4타 전진 찌르기: 한 걸음 파고든다
 D(30,(-6,16,6,170),(30,-6,8,-10),B(fwd=34,sx=1.08,sy=.9,lean=-8,bob=1)),
 D(30,(-6,16,6,170),(110,-4,8,-4),B(fwd=64,sx=1.18,sy=.84,lean=14,stream=3,stride=3),[('line',((10,-4,8),(150,0,8),9,0)),('dust',(40,0))],ghost=3,after=2,shake=3),
 D(40,(-6,16,6,170),(118,-4,8,-4),B(fwd=68,sy=.92,lean=9,stream=3,stride=3),[('line',((60,-4,8),(156,0,8),6,1)),('burst',(144,0,8,22,1))],after=1),
 D(50,(30,-14,8,-20),(88,-4,8,-4),B(fwd=68,stream=1),[('shards',(144,0,8,14,0))],ghost=1)]
def spin(i,f):
    a=90-i*120; r=34
    return D(30,(f+r*math.cos(math.radians(a)),r*math.sin(math.radians(a)),8,a-30),(f-r*math.cos(math.radians(a)),-r*math.sin(math.radians(a)),8,a+150),
             B(fwd=f,sx=1.06,sy=.94,stream=3,lift=1,turn=-i),[cr(f,6,54,22,a+170,a-10,0,4),cr(f,-6,54,22,a+350,a+170,0,4),('dust',(f,i%3))],ghost=2,after=1,shake=2 if i%2 else 0)
H5=[ # 5타 회전 베기: 한 바퀴
 D(30,(60,-20,6,-60),(40,22,6,60),B(fwd=68,sx=1.06,sy=.9,lean=-4)),
 spin(0,68),spin(1,66),spin(2,64),
 D(50,(56,-16,8,-30),(56,16,8,30),B(fwd=64,stream=1),[('ring',(64,40,1))],ghost=1)]
H6=[ # 6타 마무리: 도약해 두 자루를 X로 내리꽂는다
 D(60,(40,-26,60,-130),(40,26,60,130),B(fwd=66,sx=.9,sy=1.12,hop=22,lift=2,stream=2)),
 D(40,(60,-18,70,-150),(60,18,70,150),B(fwd=72,sx=.88,sy=1.16,hop=34,lift=2,stream=3),charge=.5),
 D(30,(96,-8,-4,-90),(96,8,-4,90),B(fwd=84,sx=.9,sy=1.1,hop=10,lean=10,lift=2,stream=3),[('line',((84,0,96),(96,0,-24),14,0))],ghost=3,after=3,shake=5),
 D(110,(98,-8,-4,-90),(98,8,-4,90),B(fwd=88,sx=1.22,sy=.76,lean=6,stream=3,bob=1),[('line',((90,-18,70),(98,-4,-24),8,1)),('line',((90,18,70),(98,4,-24),8,1)),('burst',(98,0,-14,40)),('ring',(98,34,0)),('dust',(88,0))],shake=7),
 D(70,(98,-8,-2,-90),(98,8,-2,90),B(fwd=88,sx=1.1,sy=.88,stream=2),[('ring',(98,62,0)),('ring',(98,34,1)),('shards',(98,0,-10,36,0)),('dust',(88,1))],shake=4),
 D(80,(96,-8,0,-90),(96,8,0,90),B(fwd=88,sy=.95,stream=1),[('ring',(98,86,1)),('shards',(98,0,-10,36,1)),('dust',(88,2))]),
 D(80,(70,-16,20,-120),(70,16,20,120),B(fwd=88),[('ring',(98,100,2)),('shards',(98,0,-10,36,2))],ghost=2)]
HITS=[H1,H2,H3,H4,H5,H6]
NAMES=['1타 올려베기','2타 역베기','3타 교차','4타 찌르기','5타 회전','6타 마무리']
seq=[f for h in HITS for f in h]
# 피격 효과(맞은 자리의 불꽃·원형 파동·파편)는 따로 추가하기로 해서 뺀다(디렉터 요청)
for f in seq: f['fx']=[x for x in f['fx'] if x[0] not in ('burst','shards','ring')]
full=timeline(seq); final=88; durs=[f['ms'] for f in full]
a0=4; starts=[]; n=a0
for h in HITS: starts.append(n); n+=len(h)
rows={}
for d in 'SENW':
    c=Ctx(d); rows[d]=(c,render(c,full))
# 4방향 GIF
gif=[]
for i in range(len(full)):
    o=Image.new('RGBA',(CW*4,CH))
    for j,d in enumerate('SENW'): o.paste(compose(rows[d][1][i],rows[d][0],final),(CW*j,0))
    dr=ImageDraw.Draw(o)
    for j,d in enumerate('SENW'): dr.text((CW*j+6,6),f'Combo {d}',fill='white')
    gif.append(o.resize((CW*8,CH*2),Image.NEAREST).convert('RGB'))
gif[0].save(f'{HERE}/preview_combo.gif',save_all=True,append_images=gif[1:],duration=durs,loop=0)
# 타마다 따로 재생(클릭 한 번 = 한 타. 앞뒤에 대기 두 칸) + 동쪽 크게
c,fr=rows['E']
for k,h in enumerate(HITS):
    idx=[0,1]+list(range(starts[k],starts[k]+len(h)))+[len(full)-1]
    g=[compose(fr[i],c,final).resize((CW*4,CH*4),Image.NEAREST).convert('RGB') for i in idx]
    d_=[full[i]['ms'] for i in idx]; d_[0]=d_[1]=100; d_[-1]=300
    g[0].save(f'{HERE}/hit{k+1}_E.gif',save_all=True,append_images=g[1:],duration=d_,loop=0)
cols=6; rowsN=len(HITS)
s=Image.new('RGBA',(CW*cols,CH*rowsN),BG); dr=ImageDraw.Draw(s)
for k,h in enumerate(HITS):
    for j in range(len(h)): s.paste(compose(fr[starts[k]+j],c,final),(CW*j,CH*k))
    dr.text((6,CH*k+6),NAMES[k],fill='white')
s.save(f'{HERE}/frames_combo.png')
print('hits',[sum(f['ms'] for f in h) for h in HITS],'ms total',sum(f['ms'] for f in seq))
