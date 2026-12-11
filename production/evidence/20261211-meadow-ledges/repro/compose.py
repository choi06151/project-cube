# 전후·확대 비교 그림을 만든다. 증거 폴더에서 실행.
from PIL import Image
o=lambda n:Image.open(n).convert('RGB'); c=(540,170,1060,690)
for k in 'AB':
    w=Image.new('RGB',(1280,1440)); w.paste(o(f'01-before-{k}.png'),(0,0)); w.paste(o(f'02-after-{k}.png'),(0,720)); w.save(f'compare-{k}-before-top-after-bottom.png')
w=Image.new('RGB',(1560,780)); w.paste(o('01-before-B.png').crop(c).resize((780,780),0),(0,0)); w.paste(o('02-after-B.png').crop(c).resize((780,780),0),(780,0)); w.save('compare-B-ledge-crop.png')
w=Image.new('RGB',(1440,720))
for i,n in enumerate(['03-beside-below.png','04-beside-on-tread.png']): w.paste(o(n).crop((460,220,820,580)).resize((720,720),0),(720*i,0))
w.save('beside-crop-x2.png')
