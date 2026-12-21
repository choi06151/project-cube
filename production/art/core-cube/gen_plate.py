"""HUD 삼면 코어 큐브: 파츠를 끼운 면 도트 = F1 홈 안착(디렉터 선택 2026-12-21). 빈 슬롯(gen_empty.py)의 프레임·클립 위에 군계 색 판이 들어간다.
사용: python gen_plate.py empty.json out.json
 empty.json  = gen_empty.py 출력(프레임·클립 글자 p q r w k n y z)
 out.json    = {'base': 판 글자 a-c 윗면 · d-f 왼면 · g-i 오른면(램프 암·중·명) + 프레임 글자, 'glyph': 문양을 새길 수 있는 판 안쪽 칸(i)}
문양 자체는 파츠마다 다르므로 CoreEmblemArt(emblems.py)가 런타임에 이 안쪽 칸 위에 찍는다."""
import json,sys
exec(open(__file__.replace('gen_plate.py','gen_empty.py'),encoding='utf-8').read().split('DARKW=')[0].replace("import json,sys","import json,sys as _s"))
E=json.load(open(sys.argv[1]))
def L(f,t):return 'abcdefghi'[f*3+t]
base=[];glyph=[]
for y in range(G):
    row=''
    grow=''
    for x in range(G):
        ch=E[y][x];f=F(x,y);g='.'
        if ch!='.' and f>=0 and ch not in 'yz':
            ds=quad(f,x+.5,y+.5);d=min(ds)
            if d>=5:
                tone={0:2,1:1,2:0}[f]
                names=['LU','RU','RL','LL'] if f==0 else ['T','R','B','L']
                near=names[min(range(4),key=lambda i:ds[i])]
                lit=near in('LU','RU','T','L')
                if d<6:
                    if f==0:ch=L(0,2) if lit else L(0,1)
                    elif f==1:ch=L(1,2) if lit else L(1,0)
                    else:ch=L(2,1) if lit else 'n'
                else:
                    ch=L(f,tone)
                    if d>=7:g='i'
        row+=ch;grow+=g
    base.append(row);glyph.append(grow)
json.dump({'base':base,'glyph':glyph},open(sys.argv[2],'w'))
