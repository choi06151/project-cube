# 직검 v8: 몸 기준 검 위치(방향을 돌면 함께 돈다) + 공격에 맞춘 캐릭터 동작. 실행: python gen.py
import os, math, json, importlib.util
from PIL import Image, ImageDraw
HERE=os.path.dirname(os.path.abspath(__file__))
v7=open(os.path.join(HERE,'..','traveler-sword-v7','gen.py'),encoding='utf-8').read()
exec(v7[:v7.index("SHEET=Image.open")])          # 검·효과·공격 키 정의(v7과 동일)
spec=importlib.util.spec_from_file_location('psheet',os.path.join(HERE,'..','player-sheet-v5','gen','sheet.py'))
ps=importlib.util.module_from_spec(spec); spec.loader.exec_module(ps)   # main()은 실행하지 않는다

views=ps.cut(); MIR=Image.Transpose.FLIP_LEFT_RIGHT
_w=max(x for x,_ in views['left']); flipped={(_w-x,y):col for (x,y),col in views['left'].items()}
FACE={'S':270,'E':0,'N':90,'W':180}
def base_body(d,p):
    if d=='S': return ps.frame(views['front'],False,p)
    if d=='E': return ps.frame(views['right'],True,p)
    if d=='N': return ps.frame(views['back'],False,p)
    return ps.frame(flipped,True,p).transpose(MIR)

CELL_B=84; PAD=(CELL_B-ps.N)//2; FOOT=ps.FOOT_LINE+PAD
def _near(rgb):
    cols=[col for col in {c for v in views.values() for c in v.values()}]
    return min(cols,key=lambda c:sum((a-b)**2 for a,b in zip(c,rgb)))
def draw_arm(im,d,fwd,up):
    """검을 조종하는 팔: 어깨에서 손끝까지 소매·소맷단·손을 시트의 색으로 찍고 1px 외곽선."""
    side={'S':1,'E':1,'N':-1,'W':-1}[d]; mid=CELL_B//2
    sx,sy=mid+side*(3 if d in 'EW' else 7), FOOT-25
    if d in 'EW': hx,hy=sx+side*(8+fwd*0.6), sy-up*0.9
    else:         hx,hy=sx+side*(9+abs(fwd)*0.2), sy+3-up+(fwd if d=='S' else -fwd)*0.35
    arm=Image.new('RGBA',im.size); dr=ImageDraw.Draw(arm)
    ex,ey=(sx+hx)/2+side*1, (sy+hy)/2+2          # 팔꿈치를 살짝 처지게
    sleeve,shade_,cuff,skin=_near((126,98,138)),_near((88,64,100)),_near((232,206,156)),_near((240,196,110))
    dr.line((sx,sy+1,ex,ey+1,hx,hy+1),fill=shade_,width=5,joint='curve')
    dr.line((sx,sy,ex,ey,hx,hy),fill=sleeve,width=3,joint='curve')
    ux,uy=hx-ex,hy-ey; L=math.hypot(ux,uy) or 1; ux,uy=ux/L,uy/L
    dr.line((hx-uy*3,hy+ux*3,hx+uy*3,hy-ux*3),fill=cuff,width=2)
    dr.rectangle((round(hx+ux*2)-1,round(hy+uy*2)-1,round(hx+ux*2)+1,round(hy+uy*2)+1),fill=skin)
    src=arm.copy().load(); px=arm.load(); w,h=arm.size
    for y in range(1,h-1):
        for x in range(1,w-1):
            if not src[x,y][3] and any(src[x+i,y+j][3] for i,j in((1,0),(-1,0),(0,1),(0,-1))): px[x,y]=(35,30,42,255)
    im.alpha_composite(arm)

def body(d,bob=0,lean=0,stream=0,lift=0,hand=(0,0),head=0):
    """hand=(앞으로 px, 위로 px): 검을 조종하는 쪽 소매. 프레임을 새로 찍는 방식이며 런타임 변형 없음."""
    im=base_body(d,ps.pose(bob=bob,lean=lean,stream=stream,lift_a=lift))
    big=Image.new('RGBA',(CELL_B,CELL_B)); big.paste(im,(PAD,PAD)); src=big.copy().load(); px=big.load()
    fwd,up=hand
    if fwd or up: draw_arm(big,d,fwd,up)
    if head:   # 고개: 머리(위 30px)만 앞뒤로
        top=big.crop((0,0,CELL_B,FOOT-35)); big.paste((0,0,0,0),(0,0,CELL_B,FOOT-35))
        hx=head*(1 if d=='E' else -1 if d=='W' else 0); hy=0 if d in 'EW' else (1 if (d=='S')==(head>0) else -1)
        big.alpha_composite(top,(max(0,hx),max(0,hy)),(max(0,-hx),max(0,-hy)))
    return big

# 타격별 몸동작: (모으기, 치기, 흘리기)
def P(bob=0,lean=0,stream=0,lift=0,hand=(0,0),head=0): return dict(bob=bob,lean=lean,stream=stream,lift=lift,hand=hand,head=head)
ACT={
 'G1':[(P(hand=(-2,8),lean=-1),P(hand=(6,-2),lean=1,bob=1,stream=1),P(hand=(3,-5),stream=1)),
       (P(hand=(-3,-3),bob=1),P(hand=(4,10),lean=1,stream=2),P(hand=(-2,8),stream=1)),
       (P(hand=(-5,3),lean=-2,bob=1,head=-1),P(hand=(9,5),lean=2,stream=3,lift=1,head=1),P(hand=(7,3),lean=1,stream=2,head=1))],
 'G2':[(P(hand=(-3,12),lean=-2,head=-1),P(hand=(8,-4),lean=2,bob=1,stream=2,head=1),P(hand=(5,-6),lean=2,bob=1,stream=1)),
       (P(hand=(-4,-5),lean=-1,bob=1),P(hand=(6,12),lean=2,stream=3),P(hand=(1,13),lean=1,stream=2)),
       (P(hand=(-7,4),lean=-2,bob=1,head=-1),P(hand=(10,6),lean=3,stream=3,lift=1,head=1),P(hand=(8,4),lean=2,stream=2,head=1))],
 'G3':[(P(hand=(2,12),head=-1),P(hand=(7,-7),bob=1,lean=1,stream=2,head=1),P(hand=(6,-7),bob=1,head=1)),
       (P(hand=(3,-6),bob=1),P(hand=(3,13),stream=2,head=-1),P(hand=(2,12),head=-1)),
       (P(hand=(0,10),lean=-1,bob=-1,head=-1),P(hand=(11,4),lean=3,bob=1,stream=3,lift=1,head=1),P(hand=(9,3),lean=2,stream=2,head=1))],
}
IDLE_BOB=[0,0,1,1]
def body_at(v,d,t):
    for k,h in enumerate(MID[v][2]):
        wind,hit,follow=ACT[v][k]; q=t-h
        if -160<=q<-40:
            a=dict(wind); 
            if v=='G3' and k==2 and (t//40)%2: a['hand']=(a['hand'][0],a['hand'][1]-1)   # 힘을 모으며 손끝 떨림
            return body(d,**a)
        if -40<=q<80: return body(d,**hit)
        if 80<=q<160: return body(d,**follow)
    return body(d,bob=IDLE_BOB[(t//180)%4])

# 검 대기 위치: 캐릭터 몸 기준(왼쪽 SIDE, 뒤 BACK). 방향이 바뀌면 함께 돈다
SIDE,BACK=27,16
def idle_at(face,i):
    L=math.radians(face+90); B=math.radians(face+180)
    X=SIDE*math.cos(L)+BACK*math.cos(B); D=SIDE*math.sin(L)+BACK*math.sin(B)
    BOB=[0,0,1,2,2,2,1,0]; TILT=[0,0,1,1,1,0,0,0]
    return (round(X),round(D),3+BOB[i%8]*2-2, 270-12*math.cos(L)+TILT[i%8]*(1 if math.cos(L)>=0 else -1))
def keys_for(v,d):
    mids,end,_=MID[v]; aim=FACE[d]; mirror=d=='W'; a=math.radians(aim)
    start=idle_at(aim,0); out=[K(0,*start)]
    for t,X,D,Z,ang,e,fx in mids:
        if mirror: out.append((t,-X,D,Z,180-ang,e,fx))
        else: out.append((t,X*math.cos(a)-D*math.sin(a),X*math.sin(a)+D*math.cos(a),Z,ang+aim,e,fx))
    near=lambda x,ref: x-360*round((x-ref)/360)
    out[0]=K(0,*start[:3],near(start[3],out[1][4])); out.append(K(end,*start[:3],near(start[3],out[-1][4])))
    return out
def layers(keys,end,t):
    p,_=pose(keys,t); side=1 if math.cos(math.radians(p[3]))<=0 else -1
    amount=max(0,1-t/120) if t<end/2 else max(0,min(1,(t-(end-160))/160))
    back,front=aura(p,t//130,side,amount)
    return {'weapon':weapon(p),'fx':effects(keys,t),'back':back,'front':front,'shadow':shade(p)}, p[1]>4
def idle_layers(face,i):
    p=idle_at(face,i); side=1 if p[3]<=270 else -1; back,front=aura(p,i,side,1)
    return {'weapon':weapon(p),'fx':blank(),'back':back,'front':front,'shadow':shade(p)}, p[1]>4

CELL=272; BG=(74,90,46,255)
def compose(ls,behind,who):
    g=Image.new('RGBA',(W,H),BG)
    sh=ls['shadow'].copy(); sh.putalpha(sh.getchannel('A').point(lambda v:v*40//100)); g.alpha_composite(sh)
    ImageDraw.Draw(g).ellipse((CX-11,CY+GROUND-3,CX+11,CY+GROUND+3),fill=(48,58,32,255))
    if not behind: g.alpha_composite(who,(CX-CELL_B//2,CY+GROUND-FOOT))
    for n in ('back','weapon','front','fx'): g.alpha_composite(ls[n])
    if behind: g.alpha_composite(who,(CX-CELL_B//2,CY+GROUND-FOOT))
    m=(W-CELL)//2; return g.crop((m,m,m+CELL,m+CELL))
def save_gif(frames,name):
    frames[0].save(f'{HERE}/{name}.gif',save_all=True,append_images=frames[1:],duration=DT,loop=0)

# 1) 방향 전환: S→E→N→W. 몸은 중간에 바뀌고 검은 궤도를 따라 돈다
turn=[]; t=0
for i,face in enumerate((270,360,450,540)):
    for hold in range(0,800,DT):
        ls,beh=idle_layers(face,t//130); d='SENW'[i]
        turn.append(compose(ls,beh,body(d,bob=IDLE_BOB[(t//180)%4]))); t+=DT
    for s in range(1,7):
        f=face+90*(3*(s/7)**2-2*(s/7)**3); ls,beh=idle_layers(f,t//130)
        turn.append(compose(ls,beh,body('SENW'[(i+(s>3))%4]))); t+=DT
save_gif([f.resize((CELL*2,CELL*2),Image.NEAREST).convert('RGB') for f in turn],'preview_turn')
still=Image.new('RGBA',(CELL*4,CELL),BG)
for i,d in enumerate('SENW'):
    ls,beh=idle_layers(FACE[d],0); still.paste(compose(ls,beh,body(d)),(CELL*i,0))
still.save(f'{HERE}/idle_4dir.png')

# 2) 공격 3안
for v in MID:
    end=MID[v][1]; n=end//DT+1; atk={}
    for d in 'SENW':
        keys=keys_for(v,d); frames=[layers(keys,end,i*DT) for i in range(n)]; bodies=[body_at(v,d,i*DT) for i in range(n)]; atk[d]=(frames,bodies)
        sheet=Image.new('RGBA',(CELL_B*n,CELL_B))
        for i,b in enumerate(bodies): sheet.paste(b,(CELL_B*i,0))
        sheet.save(f'{HERE}/CHR_Player_Attack_{d}_{v}.png')
        for nm,prefix,tag in (('weapon','WPN',''),('shadow','WPN','_Shadow'),('fx','VFX','_Slash'),('back','VFX','_AuraBack'),('front','VFX','_AuraFront')):
            s=Image.new('RGBA',(W*n,H))
            for i,(ls,_) in enumerate(frames):
                assert {q for q in ls[nm].get_flattened_data() if q[3]}<=ALLOWED
                bb=ls[nm].getbbox(); assert not bb or (bb[0]>0 and bb[1]>0 and bb[2]<W and bb[3]<H),(v,d,nm,i,bb)
                s.paste(ls[nm],(W*i,0))
            s.save(f'{HERE}/{prefix}_TravelerSword_Attack_{d}{tag}_{v}.png')
    gif=[]
    for t in range(-520,end+520,DT):
        out=Image.new('RGBA',(CELL*4,CELL))
        for k,d in enumerate('SENW'):
            if 0<=t<=end:
                frames,bodies=atk[d]; (ls,beh),who=frames[t//DT],bodies[t//DT]
            else:
                ls,beh=idle_layers(FACE[d],(t+520)//130); who=body(d,bob=IDLE_BOB[((t+520)//180)%4])
            out.paste(compose(ls,beh,who),(CELL*k,0))
        dr=ImageDraw.Draw(out)
        for k,d in enumerate('SENW'): dr.text((CELL*k+6,6),f'{v} {d}',fill='white')
        gif.append(out.resize((CELL*8,CELL*2),Image.NEAREST).convert('RGB'))
    save_gif(gif,f'preview_{v}')
    # 타격 순간 확인 시트: 행=방향, 열=타격별 (모으기, 치기)
    chk=Image.new('RGBA',(130*6,130*4))
    for r,d in enumerate('SENW'):
        frames,bodies=atk[d]; col=0
        for h in MID[v][2]:
            for q in (h-80,h+20):
                i=min(q//DT,n-1); ls,beh=frames[i]
                chk.paste(compose(ls,beh,bodies[i]).crop((71,71,201,201)),(130*col,130*r)); col+=1
    chk.resize((chk.width*2,chk.height*2),Image.NEAREST).save(f'{HERE}/frames_{v}.png')
    print(v,end,'ms')
json.dump({'weapon_frame':[W,H],'weapon_pivot':[CX,CY],'body_frame':[CELL_B,CELL_B],'body_foot_y':FOOT,'frame_ms':DT,
           'idle_local':{'left':SIDE,'back':BACK},'behind_body_when_depth_over':4},open(f'{HERE}/timing.json','w'))
