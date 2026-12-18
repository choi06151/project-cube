-- idle 4프레임 + 인게임 크기 비교. PROVISIONAL(확정 아님)
local OUT=app.params["out"]; local HOOD=app.params["hood"]
local pc=app.pixelColor
local function hex(s) return pc.rgba(tonumber(s:sub(1,2),16),tonumber(s:sub(3,4),16),tonumber(s:sub(5,6),16),255) end
local R={[0]=hex("17131f"),hex("241e33"),hex("352d4b"),hex("4d4468"),hex("6a6089"),hex("8d84ae")}
local EW,EV=hex("f4f0ff"),hex("b8a6ff")
local function load(n) local s=app.open(OUT.."/"..n..".png"); return Image(s.cels[1].image), s.cels[1].position end
local body,bp=load("body"); local sword,sp=load("sword"); local core,cp=load("core")
local W,H=56,56
local function opaque(im,x,y) return x>=0 and y>=0 and x<W and y<H and pc.rgbaA(im:getPixel(x,y))>0 end
-- 얼굴 안쪽: 후드 속 가장 어두운 그림자 + 작은 눈
for y=17,21 do for x=23,31 do if opaque(body,x,y) then body:putPixel(x,y,R[1]) end end end
local eye={{27,19,EW},{28,19,EW},{26,19,EV},{29,19,EV}}
for _,e in ipairs(eye) do body:putPixel(e[1],e[2],e[3]) end
body:saveAs(OUT.."/body-final.png")

local function shifted(im,dx,dy,pred)
  local o=Image(W,H,ColorMode.RGB); o:clear(pc.rgba(0,0,0,0))
  for y=0,H-1 do for x=0,W-1 do
    local c=im:getPixel(x,y)
    if pc.rgbaA(c)>0 then
      local mx,my=0,0
      if pred(x,y) then mx,my=dx,dy end
      local nx,ny=x+mx,y+my
      if nx>=0 and ny>=0 and nx<W and ny<H then o:putPixel(nx,ny,c) end
    end
  end end
  return o
end
local all=function() return true end
local frames={
  {head=0,tat=0,sw=0,co=0},
  {head=1,tat=0,sw=1,co=0},
  {head=1,tat=-1,sw=1,co=-1},
  {head=0,tat=-1,sw=0,co=-1},
}
local comps={}
for i,f in ipairs(frames) do
  local b=shifted(body,0,f.head,function(x,y) return y<30 end)
  -- 아래 몸통은 그대로, 머리만 숨쉬며 내려감. 왼쪽 찢긴 자락은 좌우로 흔들림
  local lower=shifted(body,f.tat,0,function(x,y) return y>=30 and x<22 end)
  local base=Image(W,H,ColorMode.RGB); base:clear(pc.rgba(0,0,0,0))
  base:drawImage(lower,Point(0,0))
  -- 아래쪽(y>=30, x>=22)은 원본 유지
  for y=30,H-1 do for x=22,W-1 do local c=body:getPixel(x,y); if pc.rgbaA(c)>0 then base:putPixel(x,y,c) end end end
  base:drawImage(b,Point(0,0),255,BlendMode.NORMAL) -- 머리 윗부분
  local sw=shifted(sword,0,f.sw,all); local co=shifted(core,0,f.co,all)
  local comp=Image(W,H,ColorMode.RGB); comp:clear(pc.rgba(0,0,0,0))
  comp:drawImage(base,Point(0,0)); comp:drawImage(co,Point(0,0)); comp:drawImage(sw,Point(0,0))
  comps[i]=comp
  comp:saveAs(OUT.."/idle-"..(i-1)..".png")
end
-- 시트 + aseprite
local sheet=Image(W*4,H,ColorMode.RGB); sheet:clear(pc.rgba(0,0,0,0))
for i,c in ipairs(comps) do sheet:drawImage(c,Point((i-1)*W,0)) end
sheet:saveAs(OUT.."/idle-sheet.png")
local spr=Sprite(W,H,ColorMode.RGB)
spr:newCel(spr.layers[1],1,comps[1],Point(0,0))
for i=2,4 do spr:newFrame(); spr:newCel(spr.layers[1],i,comps[i],Point(0,0)) end
for _,fr in ipairs(spr.frames) do fr.duration=0.18 end
spr:saveAs(OUT.."/idle.aseprite")
-- 비교: 현재 인게임 탐험가(PPU28, 56px 프레임) vs 후보(32PPU 가정). 같은 월드 크기로 맞추려면 후보 ×(28/32)가 아니라 56px 프레임이 같은 56px이므로 1:1 → 유닛 높이만 다름. 배율 4배 나란히.
local hs=app.open(HOOD); local hi=Image(hs.cels[1].image)
local hood=Image(W,H,ColorMode.RGB); hood:clear(pc.rgba(0,0,0,0)); hood:drawImage(hi,Point(0,0),255,BlendMode.NORMAL)
local k=6; local cmp=Image((W*2+8)*k,H*k,ColorMode.RGB); cmp:clear(hex("5a8f4e"))
local function blit(im,ox)
  for y=0,H-1 do for x=0,W-1 do local c=im:getPixel(x,y); if pc.rgbaA(c)>0 then for dy=0,k-1 do for dx=0,k-1 do cmp:putPixel(ox+x*k+dx,y*k+dy,c) end end end end end
end
blit(hood,0); blit(comps[1],(W+8)*k)
cmp:saveAs(OUT.."/compare-hood-vs-ashen-x6.png")
print("ok")
