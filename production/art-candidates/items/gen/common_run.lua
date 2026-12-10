-- 공용 100종 실행기: aseprite -b --script-param gen=<gen> --script-param out=<items 폴더> --script-param part=<a|b|c|d> --script common_run.lua
-- 목록은 common_<part>.lua (batch.lua 의 grass.lua 등과 같은 형식, K 도구 사용). 결과: <out>/common/G###-<slug>.png, manifest-common-<part>.tsv
local gen, out, part = app.params["gen"], app.params["out"], app.params["part"]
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
local list = dofile(gen .. "/common_" .. part .. ".lua")(K)
local mf = io.open(out .. "/manifest-common-" .. part .. ".tsv", "w")
for _, it in ipairs(list) do
  local img = L.newImage()
  it.fn(img)
  img:saveAs(out .. "/common/" .. it.num .. "-" .. it.slug .. ".png")
  mf:write("common\t", it.num, "\t", it.slug, "\t", it.kor, "\n")
end
mf:close()
