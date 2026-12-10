-- 왕겨 들소 시안(초원 · 풍차 마을, docs/design/군계별-적-도감.md). 옆모습(동쪽을 봄) 핵심 자세 시트.
-- 칸 56px, 28px = 1m, 발 밑 줄 BASE. 열 = 자세, 서쪽은 게임에서 뒤집어 쓴다. 후보이며 채택은 디렉터.
-- 실행: aseprite -b --script-param gen=<items/gen 폴더> --script-param out=<폴더> --script bison.lua
LIB_SIZE = 56
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local SIZE, BASE = L.SIZE, 50
local floor = math.floor

local function ramp(r, g, b)
  local function toward(t, f) return { floor(r + (t[1] - r) * f), floor(g + (t[2] - g) * f), floor(b + (t[3] - b) * f) } end
  return L.pal(toward({ 24, 12, 8 }, 0.72), toward({ 40, 22, 14 }, 0.34), { r, g, b }, toward({ 255, 240, 214 }, 0.3), toward({ 255, 252, 238 }, 0.66))
end
local FUR = ramp(148, 98, 62)
local FAR = ramp(112, 74, 48)
local HORN = ramp(236, 216, 168)
local HUSK = ramp(238, 206, 98)
local HOOF = ramp(70, 52, 44)
local EYE = L.col(24, 14, 10)

-- 자세: bob 몸 높이 변화, hdx/hdy 머리 이동, horn 뿔 각(0 위로 휨, 1 수평), legs = 네 다리 {앞먼, 앞가까운, 뒤먼, 뒤가까운} 의 {발 dx, 발 들어올림}
local POSES = {
  { name = "idle",     bob = 0, hdx = 0, hdy = 2, horn = 0, legs = { {0,0}, {0,0}, {0,0}, {0,0} } },
  { name = "idle2",    bob = 0, hdx = 1, hdy = 3, horn = 0, legs = { {0,0}, {0,0}, {0,0}, {0,0} } },
  { name = "walkA",    bob = 0, hdx = 0, hdy = 2, horn = 0, legs = { {4,0}, {-3,2}, {-4,0}, {3,2} } },
  { name = "walkB",    bob = 1, hdx = 0, hdy = 2, horn = 0, legs = { {-3,2}, {4,0}, {3,2}, {-4,0} } },
  { name = "scratch",  bob = 1, hdx = 1, hdy = 4, horn = 0, legs = { {0,0}, {5,5}, {0,0}, {0,0} }, brow = true },
  { name = "lock",     bob = 2, hdx = 1, hdy = 5, horn = 1, legs = { {2,0}, {3,0}, {-3,0}, {-2,0} }, brow = true },
  { name = "charge",   bob = -1, hdx = 3, hdy = 6, horn = 1, legs = { {7,3}, {5,0}, {-7,4}, {-5,0} }, brow = true, lean = 3 },
  { name = "stuck",    bob = 1, hdx = 4, hdy = 4, horn = 1, legs = { {1,0}, {2,0}, {-5,0}, {-3,0} }, brow = true, lean = 2, rump = true },
  { name = "dead",     bob = 7, hdx = 2, hdy = 6, horn = 0, legs = { {5,-2}, {3,-2}, {-6,-2}, {-4,-2} }, dead = true },
}

local COLS = #POSES
local sheet = Image(SIZE * COLS, SIZE, ColorMode.RGB)

local function leg(hip, foot, r)
  return L.cap({ hip, foot }, r, r * 0.82)
end

local function draw(img, p)
  local bob, lean = p.bob, p.lean or 0
  local bx, by = 25 + lean * 0.5, 33 + bob
  local hx, hy = 43 + p.hdx + lean * 0.4, 36 + p.hdy + bob * 0.5
  local lifts = p.legs
  local function legFoot(i, hipx)
    local d = lifts[i]
    return { hipx + d[1] + lean * 0.3, BASE - d[2] }
  end
  -- 먼 쪽 다리(어둡게)
  local hips = { { 36, by + 6 }, { 33, by + 8 }, { 17, by + 6 }, { 20, by + 8 } }
  local order = { 1, 3 }
  for _, i in ipairs(order) do
    local f = legFoot(i, hips[i][1])
    L.shade(img, leg({ hips[i][1] + lean * 0.4, hips[i][2] }, f, 3.4), FAR)
    L.shade(img, L.ellipse(f[1], f[2] - 0.5, 2.8, 1.6), HOOF)
  end
  -- 몸통(등 혹 포함) + 왕겨
  local bodyPred = L.union(L.ellipse(bx, by, 14.5, 9), L.ellipse(bx + 7, by - 3, 9, 9),
    L.cap({ { bx + 12, by - 1 }, { hx - 2, hy - 1 } }, 6.5, 5.5))
  if p.rump then bodyPred = L.union(bodyPred, L.ellipse(bx - 5, by - 1, 10, 9.5)) end
  local info = L.shade(img, bodyPred, FUR, function(x, y, c, v, D, lit)
    local h = (x * 31 + y * 17 + ((x * y) % 13) * 7 + (x // 3) * 5) % 23
    if h < 2 and D(x, y) > 2.2 then return HUSK.top end
    if h == 9 and D(x, y) > 2.2 then return HUSK.mid end
  end)
  L.gloss(img, info, FUR, 0.42, 0.18, true)
  -- 꼬리
  L.shade(img, L.cap({ { bx - 13, by - 2 }, { bx - 17, by + 4 + (p.dead and 2 or 0) } }, 1.6, 1.2), FAR)
  -- 가까운 쪽 다리
  for _, i in ipairs({ 2, 4 }) do
    local f = legFoot(i, hips[i][1])
    L.shade(img, leg({ hips[i][1] + lean * 0.4, hips[i][2] }, f, 3.7), FUR)
    L.shade(img, L.ellipse(f[1], f[2] - 0.5, 3, 1.8), HOOF)
  end
  -- 머리 + 넓적한 뿔(왕겨가 엉김)
  local headInfo = L.shade(img, L.union(L.ellipse(hx, hy, 7, 5.6), L.ellipse(hx + 4, hy + 2, 4.6, 3.4)), FUR)
  local hornPts
  if p.horn == 1 then
    hornPts = { { hx - 1, hy - 3 }, { hx + 5, hy - 5 }, { hx + 11, hy - 5 } }
  else
    hornPts = { { hx - 2, hy - 4 }, { hx + 1, hy - 9 }, { hx + 6, hy - 11 } }
  end
  L.shade(img, L.cap(hornPts, 3.4, 1.6), HORN, function(x, y, c, v, D)
    if ((x * 31 + y * 17 + ((x * y) % 13) * 7) % 9 < 2) and D(x, y) > 1.6 then return HUSK.mid end
  end)
  -- 눈과 콧구멍
  local ex, ey = floor(hx + 2), floor(hy - 1)
  if p.dead then
    L.line(img, ex - 1, ey - 1, ex + 1, ey + 1, EYE); L.line(img, ex - 1, ey + 1, ex + 1, ey - 1, EYE)
  else
    img:drawPixel(ex, ey, EYE); img:drawPixel(ex + 1, ey, EYE)
    if p.brow then img:drawPixel(ex - 1, ey - 1, EYE); img:drawPixel(ex, ey - 1, EYE); img:drawPixel(ex + 1, ey - 2, EYE) end
  end
  L.put(img, headInfo, floor(hx + 8), floor(hy + 3), EYE)
end

for i, p in ipairs(POSES) do
  local cell = Image(SIZE, SIZE, ColorMode.RGB)
  draw(cell, p)
  sheet:drawImage(cell, Point((i - 1) * SIZE, 0))
end
sheet:saveAs(out .. "/bison_sheet.png")
