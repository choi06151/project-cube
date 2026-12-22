# 이미 게임에 있는 무기와 같은 배율로 나란히 놓는 비교판. 실행: python compare.py out.png 그림...
import json,sys,os
from PIL import Image
R='../../../../Assets/03.Art/Resources/Weapons/'
ims=[]
for k in ('TravelerSword','SunGreatsword','ShadowDaggers'):
    a=Image.open(R+k+'/atlas.png').convert('RGBA'); m=json.load(open(R+k+'/motion.json',encoding='utf-8'))
    i=m['icon'] if m.get('hasIcon') else [c for c in m['clips'] if c['name']=='Idle' and c['direction']=='S'][0]['frames'][0]['weapon']['i']
    r=m['rects'][i]; im=a.crop((r['x'],a.height-r['y']-r['h'],r['x']+r['w'],a.height-r['y']))
    ims.append(im); q=im.getcolors(9999); print(k,im.size,sorted([(n,'%02x%02x%02x'%c[:3]) for n,c in q if c[3]],reverse=True))
ims+=[Image.open(f).convert('RGBA') for f in sys.argv[2:]]
Z=5; o=Image.new('RGBA',(sum(i.width*Z+20 for i in ims),max(i.height for i in ims)*Z+20),(58,66,58,255)); x=10
for i in ims: o.alpha_composite(i.resize((i.width*Z,i.height*Z),0),(x,10)); x+=i.width*Z+20
o.save(sys.argv[1])
