-- 28x28 로 딴 레이어를 2배(최근접)로 키워 56x56 으로 만든다. 도트 한 점 = 2x2. 눈은 도트 단위로 찍는다. PROVISIONAL(확정 아님)
local OUT=app.params["out"]
local pc=app.pixelColor
local function hex(s) return pc.rgba(tonumber(s:sub(1,2),16),tonumber(s:sub(3,4),16),tonumber(s:sub(5,6),16),255) end
local R1,EW,EV=hex("241e33"),hex("f4f0ff"),hex("b8a6ff")
for _,n in ipairs({"body","sword","core"}) do
  local s=app.open(OUT.."/lo/"..n..".png"); local im=Image(s.cels[1].image)
  if n=="body" then
    for y=9,11 do for x=12,15 do if pc.rgbaA(im:getPixel(x,y))>0 then im:putPixel(x,y,R1) end end end
    im:putPixel(13,10,EW); im:putPixel(12,10,EV)
  end
  local o=Image(56,56,ColorMode.RGB); o:clear(pc.rgba(0,0,0,0))
  for y=0,27 do for x=0,27 do local c=im:getPixel(x,y); if pc.rgbaA(c)>0 then
    for dy=0,1 do for dx=0,1 do o:putPixel(x*2+dx,y*2+dy,c) end end end end end
  o:saveAs(OUT.."/"..n..".png")
end
print("ok")
