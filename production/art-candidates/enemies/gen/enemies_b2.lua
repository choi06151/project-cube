-- 사막·수정 지대·버섯 숲 적 9종 시안. enemies.lua 와 같은 구조(render/shape/ramp), 칸 56px, 발 밑 BASE=50, 동쪽을 본 옆모습.
-- 열 = 대기·이동·예고·고유 행동·회수·처치. 후보이며 채택은 디렉터.
-- 실행: aseprite -b --script-param gen=<items/gen 폴더> --script-param out=<폴더> --script enemies_b2.lua
LIB_SIZE = 56
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local SIZE, BASE = L.SIZE, 50
local floor, cos, sin, rad = math.floor, math.cos, math.sin, math.rad

local function ramp(r, g, b)
  local function toward(t, f) return { floor(r + (t[1] - r) * f), floor(g + (t[2] - g) * f), floor(b + (t[3] - b) * f) } end
  return L.pal(toward({ 24, 12, 8 }, 0.72), toward({ 40, 22, 14 }, 0.34), { r, g, b }, toward({ 255, 240, 214 }, 0.3), toward({ 255, 252, 238 }, 0.66))
end
local EYE = L.col(24, 14, 10)
local function px(img, x, y, c)
  x, y = floor(x), floor(y)
  if x >= 0 and y >= 0 and x < SIZE and y < SIZE then img:drawPixel(x, y, c) end
end
local function eye(x, y, o)
  return { fn = function(img)
    if o and o.dead then
      L.line(img, x - 1, y - 1, x + 1, y + 1, EYE); L.line(img, x - 1, y + 1, x + 1, y - 1, EYE)
    else
      px(img, x, y, EYE); px(img, x + 1, y, EYE)
      if o and o.brow then px(img, x - 1, y - 1, EYE); px(img, x, y - 1, EYE); px(img, x + 1, y - 2, EYE) end
    end
  end }
end
local function shape(pred, pal, extra, gloss) return { pred = pred, pal = pal, extra = extra, gloss = gloss } end
local function dots(list, c) return { fn = function(img) for _, d in ipairs(list) do px(img, d[1], d[2], c) end end } end
local function lines(list, c) return { fn = function(img) for _, l in ipairs(list) do L.line(img, l[1], l[2], l[3], l[4], c) end end } end
local E, Cap, Pl, U = L.ellipse, L.cap, L.poly, L.union

local function render(slug, poses, build)
  local sheet = Image(SIZE * #poses, SIZE, ColorMode.RGB)
  for i, p in ipairs(poses) do
    local cell = Image(SIZE, SIZE, ColorMode.RGB)
    for _, part in ipairs(build(p)) do
      if part.fn then
        part.fn(cell)
      else
        local info = L.shade(cell, part.pred, part.pal, part.extra)
        if part.gloss then L.gloss(cell, info, part.pal, part.gloss[1], part.gloss[2], part.gloss[3]) end
      end
    end
    sheet:drawImage(cell, Point((i - 1) * SIZE, 0))
  end
  sheet:saveAs(out .. "/" .. slug .. "_sheet.png")
end
-- 다리: list = { {엉덩이x, 엉덩이y, 발x, 발 들림} ... }
local function legs(parts, list, pal, r)
  for _, h in ipairs(list) do
    parts[#parts + 1] = shape(Cap({ { h[1], h[2] }, { h[3], BASE - (h[4] or 0) } }, r, r * 0.8), pal)
  end
end
local function wing(sx, sy, ang, len, wid)
  local dx, dy = cos(rad(ang)), sin(rad(ang))
  local qx, qy = -dy, dx
  local function P(a, b) return { sx + dx * len * a + qx * wid * b, sy + dy * len * a + qy * wid * b } end
  return Pl({ P(0, -0.35), P(0.5, -0.8), P(1, -0.2), P(0.92, 0.6), P(0.78, 0.25), P(0.7, 1.0), P(0.52, 0.5), P(0.45, 1.1), P(0, 0.35) })
end

-- ── 모래돛 도마뱀 ──
do
  local SAND, LZ, FIN = ramp(228, 198, 132), ramp(142, 168, 92), ramp(214, 118, 72)
  local poses = { { fin = 1 }, { fin = 2, shift = 3 }, { fin = 8, big = true, shift = 5 }, { fin = -3, arc = true, shift = 8 }, { out = true }, { dead = true } }
  render("sand_lizard", poses, function(p)
    local parts = {}
    if p.out then
      local bx, by = 26, 38
      parts[#parts + 1] = shape(E(28, 49, 18, 3), SAND)
      legs(parts, { { bx + 8, by + 3, bx + 13, 0 }, { bx - 8, by + 3, bx - 13, 0 } }, LZ, 2.2)
      parts[#parts + 1] = shape(Cap({ { bx - 12, by + 1 }, { 4, 45 } }, 3.2, 1.2), LZ)
      parts[#parts + 1] = shape(Cap({ { bx - 12, by + 1 }, { bx, by - 1 }, { bx + 10, by - 2 } }, 5.4, 4.6), LZ, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(Pl({ { bx - 6, by - 4 }, { bx + 4, by - 4 }, { bx + 1, by - 12 } }), FIN)
      parts[#parts + 1] = shape(E(bx + 15, by - 3, 5.2, 4.2), LZ)
      parts[#parts + 1] = eye(bx + 16, by - 4)
    elseif p.dead then
      parts[#parts + 1] = shape(E(28, 49, 20, 3), SAND)
      parts[#parts + 1] = shape(Cap({ { 14, 46 }, { 28, 45 }, { 38, 45 } }, 4.2, 3.6), LZ, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(Cap({ { 14, 46 }, { 4, 47 } }, 3, 1), LZ)
      parts[#parts + 1] = shape(Pl({ { 18, 42 }, { 30, 42 }, { 26, 38 } }), FIN)
      parts[#parts + 1] = shape(E(42, 45, 5, 3.6), LZ)
      legs(parts, { { 24, 47, 20, 0 }, { 34, 47, 38, 0 } }, LZ, 1.6)
      parts[#parts + 1] = eye(43, 44, { dead = true })
    else
      local x = 24 + (p.shift or 0)
      local h = (p.big and 15 or 12)
      parts[#parts + 1] = shape(Pl({ { x - 6, 44 }, { x + 6, 44 }, { x + p.fin, 44 - h } }), FIN)
      if p.arc then
        parts[#parts + 1] = shape(Cap({ { 8, 48 }, { 22, 45 }, { 36, 46 }, { 46, 50 } }, 5, 3.6), SAND)
        parts[#parts + 1] = shape(E(46, 43, 5, 3.6), LZ)
        parts[#parts + 1] = eye(47, 42)
      else
        parts[#parts + 1] = shape(E(x + 1, 48, 14, 5.5), SAND, function(px_, py_, c0, v, D) if (px_ * 7 + py_ * 13) % 9 == 0 and D(px_, py_) > 2 then return SAND.low end end)
        parts[#parts + 1] = shape(E(x + 15, 44, 5, 3.6), LZ)
        parts[#parts + 1] = eye(x + 16, 43)
      end
    end
    return parts
  end)
end

-- ── 물동이 전갈 ──
do
  local SC, CLAY, ST = ramp(176, 104, 62), ramp(228, 156, 96), ramp(92, 52, 64)
  local TAIL = {
    { { 16, 41 }, { 8, 40 }, { 4, 34 }, { 7, 28 } },
    { { 16, 41 }, { 8, 38 }, { 5, 31 }, { 9, 25 } },
    { { 16, 40 }, { 9, 32 }, { 12, 22 }, { 22, 16 }, { 31, 17 } },
    { { 16, 40 }, { 12, 30 }, { 22, 22 }, { 34, 26 }, { 46, 43 } },
    { { 16, 40 }, { 12, 30 }, { 22, 24 }, { 34, 30 }, { 43, 38 } },
    { { 16, 47 }, { 8, 48 }, { 3, 46 } },
  }
  local poses = {
    { legs = { 0, 0, 0, 0 } }, { legs = { 3, -3, 3, -3 } }, { legs = { 0, 0, 0, 0 }, open = true }, { legs = { 0, 0, 0, 0 }, open = true },
    { legs = { 0, 0, 0, 0 }, open = false }, { dead = true },
  }
  render("scorpion", poses, function(p)
    local parts = {}
    local by = p.dead and 46 or 42
    local i = 0
    for k, q in ipairs(poses) do if q == p then i = k end end
    local lg = p.legs or { 2, -2, 2, -2 }
    for n, hx in ipairs({ 18, 24, 30, 35 }) do
      local fx = hx + (p.dead and (n % 2 == 0 and 3 or -3) or lg[n] + 2)
      parts[#parts + 1] = shape(Cap({ { hx, by + 3 }, { fx, p.dead and by - 6 or BASE } }, 1.3, 1.0), SC)
    end
    parts[#parts + 1] = shape(Cap(TAIL[i], 2.6, 1.4), SC, nil, nil)
    local tip = TAIL[i][#TAIL[i]]
    parts[#parts + 1] = shape(E(tip[1], tip[2], 2.2, 2.2), ST)
    parts[#parts + 1] = shape(E(26, by, 11, 6.2), SC, nil, { 0.3, 0.2, true })
    parts[#parts + 1] = shape(Pl({ { 16, by - 4 }, { 24, by - 8 }, { 22, by - 2 } }), CLAY)
    parts[#parts + 1] = shape(Pl({ { 24, by - 5 }, { 31, by - 7 }, { 33, by - 1 }, { 26, by - 1 } }), CLAY)
    parts[#parts + 1] = shape(E(35, by, 5, 4), SC)
    local sp = p.open and 4 or 0
    if p.dead then sp = 1 end
    parts[#parts + 1] = shape(Cap({ { 38, by - 1 }, { 44, by - 3 - sp } }, 1.8, 1.8), SC)
    parts[#parts + 1] = shape(Cap({ { 38, by + 1 }, { 44, by + 3 + sp } }, 1.8, 1.8), SC)
    parts[#parts + 1] = shape(E(48, by - 4 - sp, 3.6, 2.4, 30), SC)
    parts[#parts + 1] = shape(E(48, by + 4 + sp, 3.6, 2.4, -30), SC)
    parts[#parts + 1] = eye(36, by - 2, { dead = p.dead })
    return parts
  end)
end

-- ── 천막 독수리 ──
do
  local BD, WG, HD, BK, WOOD = ramp(120, 92, 78), ramp(176, 132, 98), ramp(226, 176, 152), ramp(240, 200, 90), ramp(150, 110, 70)
  local poses = { { perch = true }, { fly = 1 }, { tuck = true }, { dive = true }, { fly = 2 }, { dead = true } }
  render("vulture", poses, function(p)
    local parts = {}
    if p.perch then
      parts[#parts + 1] = shape(Cap({ { 28, 36 }, { 28, 50 } }, 2.2, 2.6), WOOD)
      parts[#parts + 1] = shape(Cap({ { 22, 32 }, { 17, 44 } }, 2.4, 1.2), WG)
      parts[#parts + 1] = shape(E(28, 26, 8, 10.5, -12), BD, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(wing(27, 18, 105, 17, 5), WG)
      parts[#parts + 1] = shape(Cap({ { 31, 18 }, { 34, 12 } }, 3, 3.2), HD)
      parts[#parts + 1] = shape(E(35, 11, 4.6, 4.2), HD)
      parts[#parts + 1] = shape(Pl({ { 38, 10 }, { 44, 14 }, { 38, 14 } }), BK)
      parts[#parts + 1] = eye(36, 10, { brow = true })
    elseif p.dead then
      parts[#parts + 1] = shape(wing(24, 44, 175, 18, 6), WG)
      parts[#parts + 1] = shape(E(28, 45, 11, 5, 0), BD, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(E(39, 47, 4.4, 3.6), HD)
      parts[#parts + 1] = shape(Pl({ { 42, 46 }, { 47, 49 }, { 42, 49 } }), BK)
      parts[#parts + 1] = shape(Cap({ { 24, 42 }, { 22, 36 } }, 1.4, 1.0), BK)
      parts[#parts + 1] = eye(40, 46, { dead = true })
    elseif p.dive then
      parts[#parts + 1] = shape(wing(24, 22, 215, 20, 6), WG)
      parts[#parts + 1] = shape(E(27, 27, 11, 6.5, 32), BD, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(E(37, 34, 4.6, 4.2), HD)
      parts[#parts + 1] = shape(Pl({ { 40, 36 }, { 47, 44 }, { 41, 40 } }), BK)
      parts[#parts + 1] = shape(Cap({ { 32, 33 }, { 40, 43 }, { 44, 48 } }, 1.5, 1.0), BK)
      parts[#parts + 1] = eye(38, 33, { brow = true })
    else
      local by = p.tuck and 24 or 26
      parts[#parts + 1] = shape(wing(27, by - 3, p.fly == 2 and 8 or -60, p.fly == 2 and 20 or 19, 6), L.pal({ 40, 28, 40 }, { 70, 52, 56 }, { 124, 94, 80 }, { 170, 132, 100 }, { 210, 180, 150 }))
      parts[#parts + 1] = shape(Cap({ { 22, by + 6 }, { 16, by + 10 } }, 2.6, 1.4), WG)
      parts[#parts + 1] = shape(E(28, by, 9, 6.5, 8), BD, nil, { 0.3, 0.2, true })
      if not p.tuck then parts[#parts + 1] = shape(Cap({ { 28, by + 5 }, { 31, by + 9 } }, 1.3, 1.0), BK) end
      parts[#parts + 1] = shape(wing(29, by - 1, p.tuck and 168 or (p.fly == 2 and 165 or 122), p.tuck and 15 or 20, p.tuck and 4 or 6), WG)
      parts[#parts + 1] = shape(E(37, by - 2, 4.4, 4), HD)
      parts[#parts + 1] = shape(Pl({ { 40, by - 3 }, { 46, by + 1 }, { 40, by } }), BK)
      parts[#parts + 1] = eye(38, by - 3, { brow = p.tuck })
    end
    return parts
  end)
end

-- ── 음차 산양 ──
do
  local GT, CR, HOOF = ramp(214, 224, 236), ramp(140, 204, 238), ramp(70, 76, 100)
  local poses = {
    { by = 36, hy = 29, lean = 0 }, { by = 35, hy = 28, lean = 0, step = true }, { by = 37, hy = 34, lean = 4, press = true }, { by = 38, hy = 34, lean = 4, press = true, ripple = true }, { by = 36, hy = 29, lean = -3, shake = true }, { dead = true },
  }
  render("crystal_goat", poses, function(p)
    local parts = {}
    local FAR = ramp(176, 192, 214)
    if p.dead then
      legs(parts, { { 30, 46, 36, 4 }, { 33, 46, 40, 2 }, { 17, 46, 12, 4 }, { 20, 46, 15, 2 } }, GT, 2.2)
      parts[#parts + 1] = shape(E(24, 44, 12, 6), GT, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(E(38, 46, 5, 4), GT)
      parts[#parts + 1] = shape(Cap({ { 37, 43 }, { 46, 36 } }, 1.6, 1.4), CR)
      parts[#parts + 1] = shape(Cap({ { 40, 43 }, { 49, 36 } }, 1.6, 1.4), CR)
      parts[#parts + 1] = eye(39, 45, { dead = true })
      return parts
    end
    local by, hy, ln = p.by, p.hy, p.lean
    local sw = p.step and 3 or 0
    legs(parts, { { 30, by + 4, 30 + sw, 0 }, { 17, by + 4, 17 + sw, 0 } }, FAR, 2.1)
    parts[#parts + 1] = shape(E(24, by, 11, 7), GT, nil, { 0.3, 0.2, true })
    parts[#parts + 1] = shape(Cap({ { 32, by - 2 }, { 37 + ln, hy + 1 } }, 3.4, 3), GT)
    legs(parts, { { 33, by + 4, 33 - sw, 0 }, { 20, by + 4, 20 - sw, 0 } }, GT, 2.2)
    local hx = 38 + ln
    parts[#parts + 1] = shape(U(E(hx, hy, 4.6, 3.8), E(hx + 4.5, hy + 1.5, 3.4, 2.4)), GT)
    local hd = p.press and 7 or (ln < 0 and -6 or 2)
    local hlen = 13
    for _, off in ipairs({ -1, 3 }) do
      parts[#parts + 1] = shape(Cap({ { hx + off, hy - 3 }, { hx + off + hd, hy - 3 - hlen } }, 1.7, 1.3), CR)
      if p.shake or p.ripple then
        parts[#parts + 1] = lines({ { hx + off + 2, hy - 4, hx + off + hd + 2, hy - 3 - hlen + 1 } }, CR.hi)
      end
    end
    parts[#parts + 1] = eye(hx + 2, hy - 1, { brow = p.press })
    if p.ripple then
      parts[#parts + 1] = lines({ { 44, BASE, 47, BASE - 4 }, { 47, BASE - 4, 50, BASE }, { 48, BASE, 51, BASE - 6 }, { 51, BASE - 6, 54, BASE }, { 35, BASE + 1, 38, BASE - 2 } }, CR.top)
    end
    return parts
  end)
end

-- ── 거울날 나방 ──
do
  local MR, BD, STONE = ramp(176, 214, 240), ramp(120, 100, 116), ramp(170, 162, 150)
  local poses = { { perch = true }, { flap = 1 }, { spread = 1 }, { spread = 2 }, { split = true }, { dead = true } }
  render("mirror_moth", poses, function(p)
    local parts = {}
    local function sill() parts[#parts + 1] = shape(Pl({ { 6, 46 }, { 50, 46 }, { 50, 50 }, { 6, 50 } }), STONE) end
    if p.perch or p.split then sill() end
    if p.dead then
      parts[#parts + 1] = shape(E(28, 47, 14, 3.4), MR)
      parts[#parts + 1] = shape(E(28, 44, 3.4, 4.4, 90), BD)
      parts[#parts + 1] = shape(E(34, 44, 2.6, 2.6), BD)
      parts[#parts + 1] = eye(35, 43, { dead = true })
      return parts
    end
    local bx, by = 28, p.perch and 36 or 28
    if p.perch then
      parts[#parts + 1] = shape(Pl({ { 22, 14 }, { 34, 46 }, { 20, 46 } }), MR)
      parts[#parts + 1] = lines({ { 24, 22, 26, 40 }, { 28, 26, 30, 42 } }, MR.hi)
    elseif p.flap then
      parts[#parts + 1] = shape(Pl({ { bx, by - 1 }, { 18, 8 }, { 36, 10 } }), MR)
      parts[#parts + 1] = shape(Pl({ { bx, by + 1 }, { 16, 42 }, { 34, 40 } }), MR)
    elseif p.spread == 1 then
      parts[#parts + 1] = shape(Pl({ { bx, by - 1 }, { 10, 4 }, { 42, 8 } }), MR)
      parts[#parts + 1] = shape(Pl({ { bx, by + 1 }, { 8, 46 }, { 44, 44 } }), MR)
    elseif p.spread == 2 then
      parts[#parts + 1] = shape(Pl({ { 28, 4 }, { 51, 28 }, { 28, 52 }, { 5, 28 } }), MR, nil, { 0.2, 0.15, true })
      parts[#parts + 1] = lines({ { 28, 6, 28, 50 }, { 8, 28, 48, 28 } }, MR.low)
      parts[#parts + 1] = lines({ { 14, 22, 24, 12 }, { 16, 26, 28, 14 } }, MR.hi)
    else
      parts[#parts + 1] = shape(Pl({ { bx, by - 1 }, { 14, 12 }, { 30, 14 } }), MR)
      parts[#parts + 1] = shape(Pl({ { bx, by + 3 }, { 22, 38 }, { 40, 36 } }), MR)
      by = 34
    end
    parts[#parts + 1] = shape(E(bx, by, 3.4, 7.4), BD, nil, { 0.3, 0.2, true })
    parts[#parts + 1] = shape(E(bx + 1, by - 8, 3.2, 3), BD)
    parts[#parts + 1] = lines({ { bx + 2, by - 10, bx + 5, by - 15 }, { bx + 3, by - 10, bx + 9, by - 14 } }, BD.out)
    parts[#parts + 1] = eye(bx + 2, by - 8)
    if p.perch or p.split then parts[#parts + 1] = lines({ { bx, by + 6, bx - 2, 46 }, { bx + 2, by + 6, bx + 4, 46 } }, BD.out) end
    return parts
  end)
end

-- ── 석영 소라 ──
do
  local QZ, FT = ramp(170, 150, 232), ramp(196, 170, 140)
  local poses = { { len = 28 }, { len = 34, dx = -4 }, { len = 12, low = true, mouth = true }, { len = 12, low = true, mouth = true, shard = true, shake = 1 }, { len = 16, dx = -6, tilt = 14 }, { dead = true } }
  render("quartz_snail", poses, function(p)
    local parts = {}
    local dx = p.dx or 0
    if p.dead then
      parts[#parts + 1] = shape(Cap({ { 12, 47 }, { 34, 47 } }, 2.8, 2), FT)
      parts[#parts + 1] = shape(E(24, 42, 13, 9, 75), QZ, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = lines({ { 22, 36, 22, 48 }, { 26, 36, 26, 48 } }, QZ.low)
      parts[#parts + 1] = eye(36, 45, { dead = true })
      return parts
    end
    local sy = p.low and 38 or 34
    local sx = 22 + dx + (p.shake or 0)
    local fl = 12 + (p.len or 28) * 0.45
    parts[#parts + 1] = shape(Cap({ { 12 + dx, 47 }, { fl + 14, 47 } }, 3.2, 2.4), FT)
    if not p.low then
      parts[#parts + 1] = shape(Cap({ { fl + 10, 46 }, { fl + 16, 40 } }, 2.8, 2.4), FT)
      parts[#parts + 1] = shape(Cap({ { fl + 17, 39 }, { fl + 19, 30 } }, 1, 1), FT)
      parts[#parts + 1] = shape(Cap({ { fl + 14, 39 }, { fl + 14, 29 } }, 1, 1), FT)
      parts[#parts + 1] = dots({ { fl + 19, 29 }, { fl + 14, 28 } }, EYE)
    end
    parts[#parts + 1] = shape(E(sx, sy, 13, 12, p.tilt or 0), QZ, nil, { 0.25, 0.15, true })
    parts[#parts + 1] = lines({ { sx - 8, sy - 6, sx + 6, sy - 8 }, { sx - 9, sy, sx + 8, sy - 2 }, { sx - 6, sy + 6, sx + 7, sy + 4 } }, QZ.low)
    parts[#parts + 1] = lines({ { sx - 6, sy - 8, sx - 2, sy - 10 } }, QZ.hi)
    if p.mouth then parts[#parts + 1] = shape(E(sx + 10, sy + 1, 3.4, 5), ramp(70, 50, 110)) end
    if p.shard then
      for _, s in ipairs({ { 41, 36 }, { 46, 40 }, { 50, 35 }, { 45, 31 } }) do
        parts[#parts + 1] = shape(Pl({ { s[1], s[2] - 2 }, { s[1] + 3, s[2] }, { s[1], s[2] + 2 }, { s[1] - 2, s[2] } }), QZ)
      end
    end
    return parts
  end)
end

-- ── 말불 주머니쥐 ──
do
  local PS, PD, STK = ramp(176, 156, 170), ramp(226, 130, 116), ramp(240, 228, 204)
  local poses = {
    { pod = 3 }, { pod = 3, step = true, wob = 1 }, { pod = 6, stop = true }, { pod = 4, crouch = true, spore = true }, { pod = 2, flat = true, step = true }, { dead = true },
  }
  render("puff_possum", poses, function(p)
    local parts = {}
    if p.dead then
      legs(parts, { { 30, 45, 33, 3 }, { 20, 45, 16, 3 } }, PS, 2)
      parts[#parts + 1] = shape(E(26, 44, 12, 6), PS, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(U(E(39, 45, 5, 4), E(44, 46, 3, 2)), PS)
      parts[#parts + 1] = shape(E(24, 38, 3, 2), PD)
      parts[#parts + 1] = shape(Cap({ { 14, 45 }, { 6, 47 } }, 2, 1), PS)
      parts[#parts + 1] = eye(40, 44, { dead = true })
      return parts
    end
    local by = p.crouch and 42 or 40
    local sw = p.step and 3 or 0
    legs(parts, { { 31, by + 5, 31 + sw, 0 }, { 17, by + 5, 17 + sw, 0 } }, ramp(140, 120, 134), 2.2)
    parts[#parts + 1] = shape(Cap({ { 14, by }, { 6, by + 3 }, { 3, by + 8 } }, 2.2, 1), PS)
    parts[#parts + 1] = shape(E(24, by, 12, 8 - (p.crouch and 1 or 0)), PS, nil, { 0.3, 0.2, true })
    local ph = p.flat and 1.5 or p.pod
    for n, pp in ipairs({ { 17, by - 6 }, { 24, by - 8 }, { 31, by - 6 } }) do
      local w = p.flat and 4 or (p.crouch and p.pod + 2 or p.pod)
      local yy = pp[2] - (p.stop and 3 or 0) + ((p.wob and n % 2 == 0) and 1 or 0)
      parts[#parts + 1] = shape(Cap({ { pp[1], pp[2] + 3 }, { pp[1], yy } }, 1.1, 1.1), STK)
      parts[#parts + 1] = shape(E(pp[1], yy - ph * 0.3, w, ph), PD)
    end
    legs(parts, { { 34, by + 5, 34 - sw, 0 }, { 20, by + 5, 20 - sw, 0 } }, PS, 2.2)
    parts[#parts + 1] = shape(U(E(37, by - 1, 5.4, 4.8), E(43, by + 1, 3.6, 2.4)), PS)
    parts[#parts + 1] = shape(E(36, by - 6, 2, 2.4), PS)
    parts[#parts + 1] = shape(E(46, by + 1, 1.4, 1.4), ramp(80, 50, 60))
    parts[#parts + 1] = eye(38, by - 2, { brow = p.stop })
    if p.spore then
      parts[#parts + 1] = dots({ { 12, 24 }, { 18, 20 }, { 25, 17 }, { 32, 21 }, { 38, 25 }, { 22, 26 }, { 29, 14 }, { 8, 30 }, { 42, 31 }, { 16, 14 } }, PD.hi)
      parts[#parts + 1] = dots({ { 14, 28 }, { 28, 22 }, { 35, 17 }, { 20, 20 }, { 40, 21 } }, STK.mid)
    end
    return parts
  end)
end

-- ── 균사 실거미 ──
do
  local SP, WOOD, GLOW = ramp(232, 228, 210), ramp(180, 140, 96), L.col(190, 250, 220)
  local poses = { { thread = "slack" }, { thread = "slack", shift = 4 }, { thread = "lift", up = 5 }, { thread = "taut", up = 2 }, { thread = "snap" }, { dead = true } }
  render("mycelium_spider", poses, function(p)
    local parts = {}
    parts[#parts + 1] = shape(Cap({ { 4, 20 }, { 4, 50 } }, 1.3, 1.6), WOOD)
    parts[#parts + 1] = shape(Cap({ { 52, 20 }, { 52, 50 } }, 1.3, 1.6), WOOD)
    local bx, by = 22 + (p.shift or 0), 34
    if p.dead then
      by = 43
      parts[#parts + 1] = shape(Cap({ { bx, by }, { bx - 4, by - 8 }, { bx - 10, by - 6 } }, 1.3, 0.9), SP)
      parts[#parts + 1] = shape(Cap({ { bx + 12, by }, { bx + 16, by - 9 }, { bx + 22, by - 7 } }, 1.3, 0.9), SP)
      parts[#parts + 1] = shape(U(Cap({ { bx - 4, by }, { bx + 8, by } }, 5, 5), E(bx - 4, by, 2.4, 6), E(bx + 8, by, 2.4, 6)), WOOD)
      parts[#parts + 1] = shape(E(bx + 18, by + 1, 4.6, 4), SP)
      parts[#parts + 1] = eye(bx + 20, by, { dead = true })
      return parts
    end
    local up = p.up or 0
    local function leg(hx, hy, kx, ky, fx, fy, pal) parts[#parts + 1] = shape(Cap({ { hx, hy }, { kx, ky }, { fx, fy } }, 1.5, 0.9), pal or SP) end
    leg(bx + 6, by + 3, bx - 4, by - 6, bx - 12, BASE, ramp(190, 186, 170))
    leg(bx + 10, by + 3, bx + 2, by - 8, bx - 4, BASE, ramp(190, 186, 170))
    leg(bx + 14, by + 3, bx + 20, by - 8, bx + 22, BASE, ramp(190, 186, 170))
    parts[#parts + 1] = shape(U(Cap({ { bx - 2, by }, { bx + 12, by } }, 5.6, 5.6), E(bx - 2, by, 2.6, 7.4), E(bx + 12, by, 2.6, 7.4)), WOOD, nil, { 0.3, 0.2, true })
    parts[#parts + 1] = lines({ { bx, by - 5, bx, by + 5 }, { bx + 5, by - 5, bx + 5, by + 5 }, { bx + 10, by - 5, bx + 10, by + 5 } }, SP.low)
    parts[#parts + 1] = shape(E(bx + 20, by + 1, 4.6, 4), SP)
    leg(bx + 17, by + 3, bx + 26, by - 7 - up, bx + 29, by + 3 - up * 2, SP)
    leg(bx + 18, by + 2, bx + 28, by - 3 - up, bx + 33, by + 5 - up * 2, SP)
    leg(bx + 14, by + 3, bx + 8, by - 8, bx + 10, BASE, SP)
    leg(bx + 6, by + 3, bx - 2, by - 8, bx - 6, BASE, SP)
    parts[#parts + 1] = eye(bx + 22, by)
    local tx, ty = bx + 33, by + 5 - up * 2
    local c = (p.thread == "lift" or p.thread == "taut") and GLOW or SP.low
    parts[#parts + 1] = { fn = function(img)
      local sag = p.thread == "slack" and 10 or (p.thread == "lift" and 4 or 0)
      local n = 36
      local cut = p.thread == "snap" and 0.5 or 2
      for i = 0, n do
        local t = i / n
        if t < cut or t > cut + 0.12 then
          local x, y = tx + (52 - tx) * t, ty + (24 - ty) * t + sag * 4 * t * (1 - t)
          px(img, x, y, c)
          if p.thread == "taut" then px(img, x, y + 1, GLOW) end
        end
      end
      if p.thread ~= "snap" then n = 12 end
    end }
    return parts
  end)
end

-- ── 갓등 달팽이 ──
do
  local SH, FT, GLOWP = ramp(150, 110, 92), ramp(190, 176, 150), ramp(255, 224, 120)
  local poses = { { cap = 1 }, { cap = 1, ripple = true, dx = 2 }, { cap = 0.4, same = true }, { cap = 0.4, len = 12, dark = true }, { cap = 0.8, dx = 4 }, { dead = true } }
  render("lamp_snail", poses, function(p)
    local parts = {}
    local DARK = ramp(96, 76, 90)
    if p.dead then
      parts[#parts + 1] = shape(Cap({ { 12, 47 }, { 38, 47 } }, 2.8, 2), FT)
      parts[#parts + 1] = shape(E(24, 42, 12, 8.5, 75), SH, nil, { 0.3, 0.2, true })
      parts[#parts + 1] = shape(E(42, 46, 5, 2.6), GLOWP)
      parts[#parts + 1] = eye(37, 45, { dead = true })
      return parts
    end
    local dx = p.dx or 0
    local len = p.len and 10 or 0
    parts[#parts + 1] = shape(Cap({ { 11, 47 }, { 34 + dx + len, 47 } }, 3.2, 2.4), FT)
    if p.ripple then parts[#parts + 1] = lines({ { 18, 45, 18, 49 }, { 24, 45, 24, 49 }, { 30, 45, 30, 49 } }, FT.low) end
    parts[#parts + 1] = shape(E(20, 36, 11.5, 11), SH, nil, { 0.25, 0.15, true })
    parts[#parts + 1] = lines({ { 14, 31, 26, 30 }, { 12, 37, 28, 36 }, { 15, 42, 26, 41 } }, SH.low)
    local hx = 36 + dx + len
    parts[#parts + 1] = shape(Cap({ { hx - 3, 46 }, { hx + 1, 38 } }, 3, 2.6), FT)
    local e1, e2 = hx + 4, hx - 1
    if p.same then e1, e2 = hx + 4, hx + 2 end
    parts[#parts + 1] = shape(Cap({ { hx + 2, 38 }, { e1, 31 } }, 1, 1), FT)
    parts[#parts + 1] = shape(Cap({ { hx, 38 }, { e2, 30 } }, 1, 1), FT)
    parts[#parts + 1] = dots({ { e1, 30 }, { e2, 29 } }, EYE)
    local cx, cy = hx + 3, 24
    parts[#parts + 1] = shape(Cap({ { hx + 1, 38 }, { cx, cy + 2 } }, 1.2, 1.2), FT)
    local w = floor(9 * p.cap + 0.5)
    local pal = p.dark and DARK or GLOWP
    parts[#parts + 1] = shape(E(cx, cy, w, 3 + 2 * p.cap), pal, nil, { 0.3, 0.2, false })
    if p.cap >= 0.8 then
      parts[#parts + 1] = dots({ { cx - 11, cy + 3 }, { cx + 11, cy + 4 }, { cx - 6, cy + 8 }, { cx + 5, cy + 9 }, { cx, cy - 7 }, { cx - 10, cy - 3 }, { cx + 11, cy - 2 } }, L.col(255, 244, 170))
    end
    return parts
  end)
end
