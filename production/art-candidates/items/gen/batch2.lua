-- 6군계 신규 아이템 120종 일괄 실행기(프로토타입). 실행:
-- aseprite -b --script-param gen=<gen> --script-param out=<items 폴더> --script batch2.lua
-- 결과: out/<군계>/<번호>-<slug>.png, out/manifest-rest6.tsv
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local K = { L = L }
local floor = math.floor
function K.ramp(r, g, b)
  local function toward(t, f) return { floor(r + (t[1] - r) * f), floor(g + (t[2] - g) * f), floor(b + (t[3] - b) * f) } end
  return L.pal(toward({ 24, 8, 34 }, 0.78), toward({ 40, 14, 70 }, 0.36), { r, g, b }, toward({ 255, 246, 222 }, 0.32), toward({ 255, 255, 244 }, 0.7))
end
function K.circ(cx, cy, r) return L.ellipse(cx, cy, r, r) end
function K.rect(x0, y0, x1, y1) return function(x, y) return x >= x0 and x <= x1 and y >= y0 and y <= y1 end end
function K.ring(cx, cy, ro, ri) return L.sub(K.circ(cx, cy, ro), K.circ(cx, cy, ri)) end
local biomes = { { "ice", "ice.lua" }, { "volcano", "volcano.lua" }, { "lake", "lake.lua" }, { "desert", "desert.lua" }, { "crystal", "crystal.lua" }, { "mushroom", "mushroom.lua" } }
local mf = io.open(out .. "/manifest-rest6.tsv", "w")
for _, b in ipairs(biomes) do
  for _, it in ipairs(dofile(gen .. "/" .. b[2])(K)) do
    local img = L.newImage()
    it.fn(img)
    img:saveAs(out .. "/" .. b[1] .. "/" .. it.num .. "-" .. it.slug .. ".png")
    mf:write(b[1], "\t", it.num, "\t", it.slug, "\n")
  end
end
mf:close()
