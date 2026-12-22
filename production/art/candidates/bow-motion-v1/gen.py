# 바람 사냥활 모션 후보 3종 GIF(4방향). 몸은 게임 시트를 그대로 쓴다. 실행: python gen.py  시간·거리는 PROVISIONAL(확정 아님).
import os, sys, math
OUTD=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,OUTD)
import bowart as ba
WD=os.path.normpath(os.path.join(OUTD,'..','..','weapons','shadow_daggers'))
__file__=os.path.join(WD,'export_game.py'); exec(open(__file__,encoding='utf-8').read().split("add=PIECES.add")[0])
_w=ba.WIND; M3,G2,G1,M2,M1,M0=ba.WHITE,_w[2],_w[1],_w[2],_w[1],_w[0]     # 효과 색 = 바람
FORE=12             # 활을 몸에서 이만큼 더 앞에 띄운다
PW,PH=190,135       # 미리보기 한 칸의 반폭·반높이
SPEED=.95           # 화살 속도(도트/ms)
Z=8                 # 활 높이
WALK=[4,5,6,7,8,9,10,11]; RUN=[36,37,38,39,40,41,42,43]
def pbody(aim,b,col):
    """몸 한 칸. col 을 주면 그 걸음 칸을 쓴다."""
    sheet,row=ROWS[round((aim%360)/45)*45%360]; column=col if col is not None else IDLE_COL+b['bob']
    im=SHEETS[sheet].crop((column*CELL,row*CELL,(column+1)*CELL,(row+1)*CELL)); sx,sy=b['sx'],b['sy']; ca=math.cos(math.radians(aim)); sa=math.sin(math.radians(aim))
    shear=b['lean']*ca; sy*=1+.007*b['lean']*sa; w,h=round(CELL*sx),round(CELL*sy); im=im.resize((w,h),Image.NEAREST); foot=round(SHEET_FOOT*sy); out=Image.new('RGBA',(BC,BC))
    for y in range(h): ln=im.crop((0,y,w,y+1)); out.paste(ln,((BC-w)//2+round(shear*max(0,foot-y)/55),BFOOT-foot+y),ln)
    return out
# 활 하나: (앞, 왼쪽, 높이, 조준 기준 각, 당김, 화살을 걸었나, 분신인가)
def bw(f,l=0,z=Z,a=0,pull=0,nk=0,ph=0): return (f,l,z,a,pull,nk,ph)
def fr(ms,bows,b=None,col=None,fx=(),shots=(),ghost=0,shake=0,after=0): return dict(ms=ms,bows=bows,b=b or B(),col=col,fx=list(fx),shots=list(shots),ghost=ghost,shake=shake,after=after)
def shot(f,l=0,a=0,big=0,z=Z): return (f+FORE,l,z,a,big)
# ---------- 효과 ----------
def gust(c,L,f,l,z,a,stage,r=13):
    """시위를 놓은 자리의 바람: 앞으로 벌어지는 세 갈래."""
    d=ImageDraw.Draw(L['front'])
    for i,da in enumerate((-34,0,34)):
        q=math.radians(a+da); r0=4+stage*7; r1=r0+(r if i==1 else r*.7)*(1,.7,.35)[stage]
        p=[c.pt(f+rr*math.cos(q+dd),l+rr*math.sin(q+dd),z) for rr,dd in ((r0,-.10),(r1,0),(r0,.10))]; d.polygon(p,fill=(M3,G2,G1)[stage])
def wring(c,L,f,z,r,stage,l=0):
    """화살길에 수직으로 선 바람 고리(화면 기준). 뒤쪽 반은 화살 뒤에 그린다."""
    col=(M3,G2,G1)[stage]; w=(3,2,1)[stage]; x,y=c.pt(f,l,z); a=math.radians(scr(c.aim)); u=(math.cos(a),-math.sin(a)); v=(-u[1],u[0]); pts=[]
    for i in range(29): q=2*math.pi*i/28; m,n=r*.32*math.cos(q),r*math.sin(q); pts.append((x+u[0]*m+v[0]*n,y+u[1]*m+v[1]*n))
    for i,(p,q) in enumerate(zip(pts,pts[1:])):
        if stage==2 and i%3==2: continue
        ImageDraw.Draw(L['back' if 7<=i<21 else 'front']).line([p,q],fill=col,width=w)
def spiral(c,L,f0,f1,z,r,ph,stage):
    """화살길을 감는 바람 두 가닥."""
    for s in (0,math.pi):
        prev=None
        for i in range(61):
            t=i/60; q=t*12+ph+s; rr=r*(1-t*.55); x,y=c.pt(f0+(f1-f0)*t,0,z); ex,ey=c.pt(f0+(f1-f0)*t+1,0,z); dx,dy=ex-x,ey-y; n=math.hypot(dx,dy) or 1
            p=(x-dy/n*rr*math.sin(q),y+dx/n*rr*math.sin(q))
            if prev and not(stage and i%4==3): ImageDraw.Draw(L['front' if math.cos(q)>0 else 'back']).line([prev,p],fill=(M3 if math.cos(q)>.5 else G2) if not stage else G1,width=2 if not stage else 1)
            prev=p
def gather(c,L,f,l,z,k,ph):
    """당기는 동안 화살촉으로 빨려드는 바람 줄기."""
    x,y=c.pt(f,l,z)
    for i in range(8):
        q=(ph+i/8)%1; a=i*2.4+ph*2; r=(16+34*k)*(1-q)+5; a2=a+.5; r2=r+7+8*k
        p=[(x+math.cos(a)*r,y+math.sin(a)*r*.8),(x+math.cos((a+a2)/2)*(r+r2)/2,y+math.sin((a+a2)/2)*(r+r2)/2*.8),(x+math.cos(a2)*r2,y+math.sin(a2)*r2*.8)]
        ImageDraw.Draw(L['front']).line(p,fill=M3 if q>.6 else G2 if i%2 else G1,width=2 if k>.6 and i%2 else 1)
    R=2+int(5*k); d=ImageDraw.Draw(L['front']); d.polygon([(x-R*2,y),(x,y-R),(x+R*2,y),(x,y+R)],fill=M3)
FX2={'gust':gust,'wring':wring,'spiral':spiral,'gather':gather,'line':spindle,'dust':dust,'ring':ring}
def idle_bow(c,i,root):
    x,dp=WPOS[c.aim]; rx,rd=c.g(root,0); a=2*math.pi*(i%8)/8; left=x<0
    return (x*1.05+rx,dp+rd,8+3*math.sin(a),(22 if left else 158)+5*math.sin(a+1))
def place(c,b,i):
    """→ (화면 기준 x, 깊이, 높이, 화면각, 당김, 화살, 분신)"""
    if b[0]=='idle': return idle_bow(c,b[2],b[1])+(0,0,0)
    if b[0]=='ret':
        _,last,root,k=b; u=place(c,last,i); v=idle_bow(c,0,root); q=((v[3]-u[3]+180)%360)-180
        return tuple(u[j]+(v[j]-u[j])*k for j in (0,1))+(u[2]+(v[2]-u[2])*k+10*math.sin(math.pi*min(1,k)),u[3]+q*k,0,0,0)
    f,l,z,a,p,n,ph=b; x,dp=c.g(f+FORE,l); return (x,dp,z,c.aim+a*c.m,p,n,ph)
def scr(ang):   # 지면 각 → 화면 각(깊이가 눌린 만큼)
    a=math.radians(ang); return math.degrees(math.atan2(math.sin(a)*(SQ if abs(math.sin(a))<.95 else 1),math.cos(a)))
def put_img(layer,im,x,y): layer.alpha_composite(im,(round(x)-48,round(y)-48))
GROUNDIMG=Image.new('RGBA',(W,H),(62,72,62,255)); _d=ImageDraw.Draw(GROUNDIMG)      # 이동이 보이게 바닥에 옅은 표식
for _y in range(0,H,45):
    for _x in range((_y//45%2)*30,W,60): _d.line((_x,_y,_x+5,_y),fill=(76,88,72,255),width=2)
def render2(c,seq):
    out=[]; hist=[]; fly=[]; t=0; bh=[]; cam=0
    for i,f in enumerate(seq):
        L={k:blank() for k in ('shadow','after','back','weapon','front')}; b=f['b']; rx,rd=c.g(b['fwd'],0)
        bim=pbody(c.aim,b,f['col']); bx,by=round(CX+rx-BC/2),round(CY-rd*SQ+GROUND-BFOOT-b['hop'])
        if f['after'] and bh:
            px,py,pim=bh[-1]
            for k in range(f['after'],0,-1): q=k/(f['after']+1); L['after'].alpha_composite(silhouette(pim,M0 if k==1 else INK2),(round(bx+(px-bx)*q),round(by+(py-by)*q)))
        cur=[]; front=[]
        for wi,raw in enumerate(f['bows']):
            x,dp,z,ang,pull,nk,ph=place(c,raw,i); sx,sy=CX+x,CY-dp*SQ-z; an=scr(ang) if raw[0] not in('idle','ret') else ang; cur.append((sx,sy,an))
            if f['ghost'] and hist and wi<len(hist[-1]):
                px,py,pa=hist[-1][wi]
                for k in range(f['ghost'],0,-1): q=k/(f['ghost']+1); put_img(L['back'],silhouette(ba.bow_img(an+(((pa-an+180)%360)-180)*q),M0 if k>1 else M1),sx+(px-sx)*q,sy+(py-sy)*q)
            im=ba.bow_img(an,pull,i//2)
            if ph: im=silhouette(im,G1 if ph==1 else G2); inner=ba.bow_img(an,pull,i//2)
            dst=L['back'] if (dp-rd)>4 and raw[0]!='idle' else L['weapon']; put_img(dst,im,sx,sy)
            if nk:
                a=math.radians(an); n=ba.nock(pull)*ba.S; ar=ba.arrow_img(an,1 if nk==2 else 0); ar=silhouette(ar,M3) if ph else ar; put_img(dst,ar,sx+n*math.cos(a),sy-n*math.sin(a))
            if not ph: hx=8+8*abs(math.cos(math.radians(an+90))); ImageDraw.Draw(L['shadow']).ellipse((CX+x-hx,CY+GROUND-dp*SQ-2,CX+x+hx,CY+GROUND-dp*SQ+2),fill=INK)
        br=max(6,13-b['hop']/8); ImageDraw.Draw(L['shadow']).ellipse((CX+rx-br,CY-rd*SQ+GROUND-br*.3,CX+rx+br,CY-rd*SQ+GROUND+br*.3),fill=INK)
        for s in f['shots']: fly.append((t,s))
        for t0,(sf,sl,sz,sa,big) in fly:
            d=(t+f['ms']/2-t0)*SPEED*(1.5 if big else 1)
            if d>520: continue
            q=math.radians(sa); g=lambda r:(sf+r*math.cos(q),sl+r*math.sin(q)); p=c.pt(*g(d),sz); an=scr(c.aim+sa*c.m); tail=min(d,90 if big else 46); e=c.pt(*g(d-tail),sz); m=c.pt(*g(d-tail*.5),sz); dr=ImageDraw.Draw(L['back'])
            dr.line([e,m],fill=G1,width=2 if big else 1); dr.line([m,p],fill=G2,width=4 if big else 2)
            put_img(L['front'],ba.arrow_img(an,1 if big else 0),*p); gx,gy=c.pt(*g(d+12),-GROUND); ImageDraw.Draw(L['shadow']).ellipse((gx-9,gy-2,gx+9,gy+2),fill=INK)
        for kind,args in f['fx']: FX2[kind](c,L,*args)
        im=GROUNDIMG.copy(); sh=(0,0) if not f['shake'] else ((-1)**i*f['shake'],(i%3-1)*f['shake'])
        for n in ('shadow','after','back'): im.alpha_composite(L[n])
        im.alpha_composite(bim,(bx,by))
        for n in ('weapon','front'): im.alpha_composite(L[n])
        cam+=(b['fwd']-cam)*.5; ox,oy=c.g(cam,0); ox=round(ox)+sh[0]; oy=round(-oy*SQ)+sh[1]; out.append(im.crop((CX-PW+ox,CY-PH+oy,CX+PW+ox,CY+PH+oy))); hist.append(cur); bh.append((bx,by,bim)); t+=f['ms']
    return out
def idle(i,root=0): return fr(110,[('idle',root,i)],B(fwd=root,bob=(i//2)%2))
def ret(last,root,n=4): return [fr(35,[('ret',last,root,smooth((k+1)/n))],B(fwd=root),ghost=2 if k==0 else 0) for k in range(n)]
# ================= A. 걸으며 연사 =================
STEP=5; RUNNING=[0]
def runner():
    """부를 때마다 한 걸음 칸 전진. (앞 거리, 걸음 칸)"""
    n=RUNNING[0]; RUNNING[0]+=1; return 4*n,RUN[(n*3//4)%8]
def quick(l,a=0,fan=(0,),heavy=0):
    """당김 → 놓음 → 되튐. 걷는 다리는 멈추지 않는다."""
    o=[]; k=1+heavy
    for j,(ms,df,pull,nk) in enumerate(((35,26,.5,1),(35*k,23,1,1),(30,31,0,0),(35,24,0,0),(35,27,.1,1))):
        r,col=runner(); f=r+df; fx=[]; sh=[]
        if j==2: sh=[shot(f+4,l,x) for x in fan]; fx=[('gust',(f+FORE+10,l,Z,0,0,13+5*heavy))]
        if j==3: fx=[('gust',(f+FORE+16,l,Z,0,1,13+5*heavy))]
        if j==4: fx=[('gust',(f+FORE+14,l,Z,0,2,13+5*heavy))]
        o.append(fr(ms,[bw(f,l,Z+(2 if j==3 else 0),a+(10 if j==3 else 0),pull,nk)],B(fwd=r,lean=(2,-2,6,4,3)[j]),col,fx,sh,shake=1+heavy if j==2 else 0,ghost=1 if j==2 else 0))
    return o
def pierce(root,n=4):
    """공통 마무리: 강풍 관통샷이 지나간 길의 고리·나선."""
    return
def seqA():
    RUNNING[0]=0; s=[]
    for r in range(2): s+=quick(0)+quick(0)+quick(0,fan=(-9,0,9),heavy=1)
    root=s[-1]['b']['fwd']; s+=ret(s[-1]['bows'][0],root)+[idle(i,root) for i in range(3)]
    # 홀드: 웅크리며 활을 끝까지 당기고, 고리를 꿰뚫는 한 발
    for k,p in enumerate((.3,.6,.9,1,1)): s.append(fr(85,[bw(root+24-k,0,Z+(k%2 if k>2 else 0),0,p,2)],B(fwd=root-k,sy=.95-.015*k,sx=1+.02*k,lean=-3-k),None,[('gather',(FORE+root+50-6*k,0,Z,.2*k+.2,k*.27))],shake=1 if k>2 else 0))
    return s+gale(root,0)+[idle(i,root-10) for i in range(3)]
def gale(root,style):
    s=[]; r=root-4; far=250
    for k in range(6):
        ms=(35,40,45,50,55,60)[k]; st=min(2,k//2); fx=[]
        if k<4: fx.append(('line',((r+34+k*30,0,Z),(r+far+40,0,Z),(12,9,7,5)[k],0 if k<2 else 1)))
        for j,df in enumerate((62,108,160)):
            q=k-j
            if 0<=q<4: fx.append(('wring',(r+df+q*4,Z,(14,20,25,28)[q]+j*3,min(2,q))))
        if style!=2 and k<3: fx.append(('spiral',(r+36+k*14,r+far,Z,15+2*k,k*1.3,0 if k<2 else 1)))
        if k<3: fx.append(('dust',(r+12,k)))
        s.append(fr(ms,[bw(r+(34,28,25,26,27,27)[k],0,Z,(0,14,18,12,6,0)[k],0,0)],B(fwd=r-min(6,k*3),sx=(1.1,1.08,1.05,1.02,1,1)[k],sy=(.9,.92,.94,.97,1,1)[k],lean=(9,-6,-7,-4,-2,0)[k]),None,fx,[shot(r+40,0,0,1)] if k==0 else [],ghost=2 if k==0 else 0,shake=(6,4,3,1,0,0)[k],after=1 if k==0 else 0))
    return s+ret(s[-1]['bows'][0],r-6)
# ================= B. 돌려 쏘기 =================
def twirl(l0,l1,spin,fan=(0,)):
    """활이 앞에서 한 바퀴 돌며 반대쪽 어깨 앞으로 넘어가고, 도는 힘으로 시위를 건다."""
    o=[]; n=4
    for j in range(n):
        r,col=runner(); u=(j+1)/n; f=r+30+8*math.sin(math.pi*u); l=l0+(l1-l0)*u; ang=spin*360*u
        o.append(fr(28,[bw(f,l,Z+6*math.sin(math.pi*u),ang,.3*u,0)],B(fwd=r,lean=3),col,[('line',((FORE+f-18*math.cos(j*1.5),l-18*math.sin(j*1.5),Z+4),(FORE+f+18*math.cos(j*1.5),l+18*math.sin(j*1.5),Z+4),3,1))] if j in(1,2) else [],ghost=3))
    for j,(ms,df,p,nk) in enumerate(((40,24,1,1),(30,32,0,0),(40,26,0,0))):
        r,col=runner(); f=r+df; o.append(fr(ms,[bw(f,l1,Z,spin*(12 if j==2 else 0),p,nk)],B(fwd=r,lean=(-3,7,4)[j]),col,[('gust',(f+FORE+10,l1,Z,0,j-1,16))] if j else [],[shot(f+4,l1,a) for a in fan] if j==1 else [],ghost=1 if j==1 else 0,shake=1 if j==1 else 0))
    return o
def seqB():
    RUNNING[0]=0; s=[]
    for r in range(2): s+=twirl(-13,13,1)+twirl(13,-13,-1)+twirl(-13,0,2,(-8,8) if r==0 else (-8,8))
    root=s[-1]['b']['fwd']; s+=ret(s[-1]['bows'][0],root)+[idle(i,root) for i in range(3)]
    for k in range(8):       # 홀드: 활이 팽이처럼 돌며 바람을 감다가 딱 멈춰 끝까지 당긴다
        spin=k<5; a=k*k*36 if spin else 0; s.append(fr(45 if spin else 70,[bw(root+34-(0 if spin else 6),0,Z+2,a,0 if spin else 1,0 if spin else 2)],B(fwd=root-k*.6,sy=.97-.01*k,lean=-2-k*.7),None,[('wring',(FORE+root+34,Z+2,16+3*k,0 if k%2 else 1))] if spin else [('gather',(FORE+root+42,0,Z+2,.8,k*.3))],ghost=3 if 0<k<5 else 0,shake=0 if spin else 1))
    return s+gale(root,1)+[idle(i,root-10) for i in range(3)]
# ================= C. 바람 분신 =================
def volley(n):
    """n 자루가 부채꼴로 떠서 함께 쏜다. 가운데가 본체, 나머지는 바람 분신."""
    side={1:(0,),2:(0,24),3:(0,26,-26)}[n]; o=[]
    for j,(ms,df,p,nk) in enumerate(((35,26,.5,1),(40,22,1,1),(30,32,0,0),(35,25,0,0),(35,27,0,0))):
        r,col=runner(); bows=[]; sh=[]; fx=[]
        for i,l in enumerate(side):
            if i and j==4: continue
            f=r+df-(8 if i else 0); ll=l*(.55 if j==0 else 1); bows.append(bw(f,ll,Z+(4 if i else 0),0,p,nk,0 if i==0 else (2 if j in(1,2) else 1)))
            if j==2: sh.append(shot(f+4,ll))
            if j>=2: fx.append(('gust',(f+FORE+10,ll,Z,0,j-2,13)))
        o.append(fr(ms,bows,B(fwd=r,lean=(2,-2,6,4,3)[j]),col,fx,sh,shake=n-1 if j==2 else 0,ghost=1 if j==2 else 0))
    return o
def seqC():
    RUNNING[0]=0; s=[]
    for r in range(2): s+=volley(1)+volley(2)+volley(3)
    root=s[-1]['b']['fwd']; s+=ret(s[-1]['bows'][0],root)+[idle(i,root) for i in range(3)]
    for k in range(6):       # 홀드: 분신 넷이 화살길에 늘어섰다가 한 발에 겹쳐진다
        gap=(0,14,24,30,30,12)[k]; p=min(1,.25+k*.2); bows=[bw(root+24+gap*j,0,Z,0,p,2 if j==0 else 0,0 if j==0 else 1+(j+k)%2) for j in (3,2,1,0)] if k else [bw(root+24,0,Z,0,p,2)]
        s.append(fr(75,bows,B(fwd=root-k*.8,sy=.97-.012*k,lean=-2-k),None,[('gather',(FORE+root+48,0,Z,.15*k+.2,k*.27))],shake=1 if k>3 else 0))
    return s+gale(root,2)+[idle(i,root-10) for i in range(3)]
if __name__=='__main__':
    only=sys.argv[1:] or 'ABC'
    for key,mk in (('A',seqA),('B',seqB),('C',seqC)):
        if key not in only: continue
        seq=[idle(i) for i in range(4)]+mk(); durs=[f['ms']//10*10 for f in seq]; shift=max(f['b']['fwd'] for f in seq)
        cols=[]
        for d in 'ESWN':
            c=Ctx(d)
            cols.append(render2(c,seq))
        fs=[]
        for i in range(len(seq)):
            o=Image.new('RGBA',(PW*4,PH*4)); [o.paste(cols[j][i],((j%2)*PW*2,(j//2)*PH*2)) for j in range(4)]; fs.append(o.resize((PW*8,PH*8),0).convert('RGB').quantize(96,dither=0))
        fs[0].save(os.path.join(OUTD,f'bow_{key}.gif'),save_all=True,append_images=fs[1:],duration=durs,loop=0)
        for j,d in enumerate('ESWN'):
            n=len(seq); cc=8; w,h=250,190; sh=Image.new('RGB',(w*cc,h*((n+cc-1)//cc)))
            for i in range(n): sh.paste(cols[j][i].convert('RGB').crop((PW-(75 if d in 'E' else 125 if d in 'SN' else 175),PH-95,PW+300,PH+95)).crop((0,0,w,h)),((i%cc)*w,(i//cc)*h))
            if d!='W': sh.save(os.path.join(OUTD,f'frames_{key}_{d}.png'))
        print(key,len(seq),'frames',sum(durs),'ms')
