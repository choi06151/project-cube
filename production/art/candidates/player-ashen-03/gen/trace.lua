-- 원화 → 56x56 후보. 마스크 → 면적평균 축소 → 팔레트 매핑. PROVISIONAL(확정 아님)
local OUT = app.params["out"]; local REF = app.params["ref"]
local S = tonumber(app.params["s"] or "0.079")
local TH = tonumber(app.params["th"] or "40")
local spr = app.open(REF); local img = Image(spr.cels[1].image)
local pc = app.pixelColor
local X0,Y0,X1,Y1 = 40,140,672,800
local function lum(c) return 0.3*pc.rgbaR(c)+0.59*pc.rgbaG(c)+0.11*pc.rgbaB(c) end
local w,h = img.width,img.height
-- 가장자리에서 어두운 배경을 flood fill
local bg = {}
local stack = {}
for x=X0,X1 do stack[#stack+1]={x,Y0}; stack[#stack+1]={x,Y1} end
for y=Y0,Y1 do stack[#stack+1]={X0,y}; stack[#stack+1]={X1,y} end
while #stack>0 do
  local p=table.remove(stack); local x,y=p[1],p[2]
  if x>=X0 and x<=X1 and y>=Y0 and y<=Y1 then
    local k=y*w+x
    if not bg[k] and lum(img:getPixel(x,y))<TH then
      bg[k]=true
      stack[#stack+1]={x+1,y};stack[#stack+1]={x-1,y};stack[#stack+1]={x,y+1};stack[#stack+1]={x,y-1}
    end
  end
end
local CW=tonumber(app.params["cw"] or "56"); local CH=CW
local OX,OY=math.floor(3*CW/56+0.5),0
local cells={}
for ty=0,CH-1 do cells[ty]={} end
for ty=0,CH-1 do for tx=0,CW-1 do
  local sx0=X0+(tx-OX)/S; local sy0=Y0+(ty-OY)/S
  local sx1=sx0+1/S; local sy1=sy0+1/S
  local n,fg,r,g,b=0,0,0,0,0
  for y=math.floor(sy0),math.ceil(sy1)-1 do for x=math.floor(sx0),math.ceil(sx1)-1 do
    if x>=X0 and x<=X1 and y>=Y0 and y<=Y1 then
      n=n+1
      if not bg[y*w+x] then local c=img:getPixel(x,y); fg=fg+1; r=r+pc.rgbaR(c);g=g+pc.rgbaG(c);b=b+pc.rgbaB(c) end
    end
  end end
  if n>0 and fg/n>0.45 then
    cells[ty][tx]={r/fg,g/fg,b/fg,(tx-OX)/S+X0,(ty-OY)/S+Y0}
  end
end end
-- 레이어 분류 + 가장 큰 덩어리만 유지(8방향 연결)
local function inCore0(sx,sy) return sx>=105 and sx<=225 and sy>=310 and sy<=440 end
for ty=0,CH-1 do for tx=0,CW-1 do local c=cells[ty][tx]; if c then c.w = inCore0(c[4],c[5]) and "core" or (c[4]>=478 and "sword" or "body") end end end
local seen={}
local best={}
for ty=0,CH-1 do for tx=0,CW-1 do
  local c=cells[ty][tx]
  if c and not seen[ty*100+tx] then
    local comp,st={}, {{tx,ty}}; seen[ty*100+tx]=true
    while #st>0 do
      local p=table.remove(st); comp[#comp+1]=p
      for dy=-1,1 do for dx=-1,1 do
        local nx,ny=p[1]+dx,p[2]+dy
        if nx>=0 and ny>=0 and nx<CW and ny<CH then
          local n=cells[ny][nx]
          if n and n.w==c.w and not seen[ny*100+nx] then seen[ny*100+nx]=true; st[#st+1]={nx,ny} end
        end
      end end
    end
    if not best[c.w] or #comp>#best[c.w] then best[c.w]=comp end
  end
end end
local keep={}
for k,comp in pairs(best) do for _,p in ipairs(comp) do keep[p[2]*100+p[1]]=true end end
for ty=0,CH-1 do for tx=0,CW-1 do if cells[ty][tx] and not keep[ty*100+tx] then cells[ty][tx]=nil end end end
-- 휘도 분위수로 6단 램프 매핑
local ls={}
for ty=0,CH-1 do for tx=0,CW-1 do local c=cells[ty][tx]; if c then ls[#ls+1]=0.3*c[1]+0.59*c[2]+0.11*c[3] end end end
table.sort(ls)
local function q(p) return ls[math.max(1,math.floor(#ls*p))] end
local cuts={q(.12),q(.35),q(.62),q(.85),q(.965)}
local function hex(s) return pc.rgba(tonumber(s:sub(1,2),16),tonumber(s:sub(3,4),16),tonumber(s:sub(5,6),16),255) end
local ramp={"17131f","241e33","352d4b","4d4468","6a6089","8d84ae"}
local R={} for i,hx in ipairs(ramp) do R[i-1]=hex(hx) end
local corePal={"86dd74","55b05c","2f7646","f2a84c","c97732","8c4a27","6fa3f4","4875cc","2d4a8c"}
local CP={} for i,hx in ipairs(corePal) do local c=hex(hx); CP[i]={pc.rgbaR(c),pc.rgbaG(c),pc.rgbaB(c),c} end
local metal={hex("b4aed0"),hex("ddd8ee")}
local function inCore(sx,sy) return sx>=105 and sx<=225 and sy>=310 and sy<=440 end
local function inSword(sx,sy) return sx>=478 end
local layers={body=Image(CW,CH,ColorMode.RGB),sword=Image(CW,CH,ColorMode.RGB),core=Image(CW,CH,ColorMode.RGB)}
for _,im in pairs(layers) do im:clear(pc.rgba(0,0,0,0)) end
local EYEC={hex("f4f0ff"),hex("b8a6ff")}
local mask={body={},sword={},core={}}
for k,_ in pairs(mask) do for y=0,CH-1 do mask[k][y]={} end end
for ty=0,CH-1 do for tx=0,CW-1 do
  local c=cells[ty][tx]
  if c then
    local L=0.3*c[1]+0.59*c[2]+0.11*c[3]
    local which = inCore(c[4],c[5]) and "core" or (inSword(c[4],c[5]) and "sword" or "body")
    local col
    if which=="core" then
      local best,bd=nil,1e9
      for _,p in ipairs(CP) do local d=(p[1]-c[1])^2+(p[2]-c[2])^2+(p[3]-c[3])^2; if d<bd then bd=d;best=p[4] end end
      col=best
    else
      local lv=1 for i,ct in ipairs(cuts) do if L>ct then lv=i+1 end end
      if lv>5 then lv=5 end
      col=R[lv]
      if L>q(.985) then col = (which=="sword") and metal[1] or EYEC[1] end
    end
    layers[which]:putPixel(tx,ty,col); mask[which][ty][tx]=true
  end
end end
-- 외곽선: 각 레이어에서 빈 이웃 칸에 램프 0 (같은 레이어만)
for name,im in pairs(layers) do
  local add={}
  for y=0,CH-1 do for x=0,CW-1 do
    if not mask[name][y][x] then
      local n=(y>0 and mask[name][y-1][x]) or (y<CH-1 and mask[name][y+1][x]) or (x>0 and mask[name][y][x-1]) or (x<CW-1 and mask[name][y][x+1])
      if n then add[#add+1]={x,y} end
    end
  end end
  for _,p in ipairs(add) do im:putPixel(p[1],p[2],R[0]) end
end
local comp=Image(CW,CH,ColorMode.RGB); comp:clear(pc.rgba(0,0,0,0))
comp:drawImage(layers.body,Point(0,0)); comp:drawImage(layers.core,Point(0,0)); comp:drawImage(layers.sword,Point(0,0))
for n,im in pairs(layers) do im:saveAs(OUT.."/"..n..".png") end
comp:saveAs(OUT.."/composite.png")
local k=8; local big=Image(CW*k,CH*k,ColorMode.RGB); big:clear(hex("1c1830"))
for y=0,CH-1 do for x=0,CW-1 do local c=comp:getPixel(x,y); if pc.rgbaA(c)>0 then for dy=0,k-1 do for dx=0,k-1 do big:putPixel(x*k+dx,y*k+dy,c) end end end end end
big:saveAs(OUT.."/composite-x8.png")
-- 마스크 확인용
print("cuts",cuts[1],cuts[2],cuts[3],cuts[4],cuts[5])
