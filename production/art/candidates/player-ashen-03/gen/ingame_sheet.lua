-- 인게임 시험용 시트: 35열 x 4행(남·동·북·서), 56px. idle(열 0~3)만 그리고 나머지 열은 idle 0 프레임을 유지한다. 원본은 왼쪽을 본다.
local OUT=app.params["out"]; local DEST=app.params["dest"]
local pc=app.pixelColor
local W,H,COLS=56,56,35
local frames={}
for i=0,3 do local s=app.open(OUT.."/idle-"..i..".png"); frames[i]=Image(s.cels[1].image) end
local function flipped(im) local o=Image(W,H,ColorMode.RGB); o:clear(pc.rgba(0,0,0,0))
  for y=0,H-1 do for x=0,W-1 do o:putPixel(W-1-x,y,im:getPixel(x,y)) end end return o end
local mir={} for i=0,3 do mir[i]=flipped(frames[i]) end
local sheet=Image(W*COLS,H*4,ColorMode.RGB); sheet:clear(pc.rgba(0,0,0,0))
for row=0,3 do
  local src = (row==1) and mir or frames   -- East 만 좌우 반전. South/North 는 전용 그림이 없어 같은 그림.
  for col=0,COLS-1 do
    local f = col<4 and src[col] or src[0]
    sheet:drawImage(f,Point(col*W,row*H))
  end
end
sheet:saveAs(DEST)
print("ok")
