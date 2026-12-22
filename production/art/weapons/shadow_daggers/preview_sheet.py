# 확인용: 한 방향의 대기·6연 콤보 프레임을 한 장에 모은다(게임에 넣지 않음). 실행: python preview_sheet.py E out.png
import os, sys
src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'export_game.py'),encoding='utf-8').read().split("add=PIECES.add")[0]
exec(src)
FACE.update({'SE':315,'NE':45,'NW':135,'SW':225}); BYANG.update({315:'SE',45:'NE',135:'NW',225:'SW'})
WPOS.update({315:(-26,10),45:(-26,-10),135:(26,-10),225:(26,10)})
class C8(Ctx):
    def __init__(s,d): s.d=d; s.aim=FACE[d]; s.m=-1 if d in ('W','NW','SW') else 1
def comp(f):
    im=Image.new('RGBA',(W,H),(60,70,60,255))
    bx,by,bim=f['body']
    for n in ('shadow','after','back'): im.alpha_composite(f['L'][n])
    im.alpha_composite(bim,(bx,by))
    for n in ('weapon','front'): im.alpha_composite(f['L'][n])
    return im.crop((CX-130,CY-150,CX+190,CY+110))
d=sys.argv[1]; c=C8(d)
rows=[render(c,[I2(110,i) for i in range(8)])]+[render(c,hit_clip(s)) for s in HITS]
cw,ch=160,130; mx=max(len(r) for r in rows)
sheet=Image.new('RGBA',(cw*mx,ch*len(rows)),(0,0,0,255))
for ri,r in enumerate(rows):
    for fi,f in enumerate(r): sheet.alpha_composite(comp(f).resize((cw,ch),Image.NEAREST),(fi*cw,ri*ch))
sheet.save(sys.argv[2])
if len(sys.argv)>3:   # 확대 확인: 행:프레임들, 예) 0:0,2,4,6
    row,fr=sys.argv[3].split(':'); fr=[int(x) for x in fr.split(',')]
    z=Image.new('RGBA',(320*len(fr),260),(0,0,0,255))
    for k,i in enumerate(fr): z.alpha_composite(comp(rows[int(row)][i]),(k*320,0))
    z.save(sys.argv[2].replace('.png','_zoom.png'))
