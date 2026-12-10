-- 일괄 실행기: 군계별 신규 아이템을 그려 out/<군계>/<번호>-<slug>.png 로 저장하고 manifest.tsv 를 쓴다.
-- 실행: aseprite -b --script-param gen=<gen 폴더> --script-param out=<폴더> --script batch.lua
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

local biomes = { { "grass", "초원", "grass.lua" }, { "forest", "숲", "forest.lua" }, { "snow", "설원", "snow.lua" } }
local only = app.params["only"]
local mf = io.open(out .. "/manifest.tsv", "w")
for _, b in ipairs(biomes) do
  local list = dofile(gen .. "/" .. b[3])(K)
  for _, it in ipairs(list) do
    local img = L.newImage()
    it.fn(img)
    img:saveAs(out .. "/" .. b[1] .. "/" .. it.num .. "-" .. it.slug .. ".png")
    mf:write(b[1], "\t", it.num, "\t", it.slug, "\t", it.kor, "\n")
  end
end
mf:close()
