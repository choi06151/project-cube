# 세 상태(원본 / 조명만 / 조명+VFX) 세로 비교와 랜턴 확대.
from PIL import Image
o=lambda n:Image.open(n).convert('RGB')
n=['01-original.png','02-lighting.png','04-lighting-vfx.png']
w=Image.new('RGB',(1280,2160))
for i,f in enumerate(n): w.paste(o(f),(0,720*i))
w.save('compare-3-states.png')
c=(1080,200,1280,400); w=Image.new('RGB',(600*3,600))
for i,f in enumerate(n): w.paste(o(f).crop(c).resize((600,600),Image.NEAREST),(600*i,0))
w.save('compare-3-states-lantern-x3.png')
