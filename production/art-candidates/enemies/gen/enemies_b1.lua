-- 빙판·화산·호수 적 9종 후보 (enemies.lua 와 같은 구조). 칸 56px, BASE=50, 동쪽을 본 옆모습.
-- 열 = 대기·이동·예고·고유 행동·회수·처치. 실행: aseprite -b --script-param gen=<items/gen> --script-param out=<폴더> --script enemies_b1.lua
LIB_SIZE = 56
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local SIZE, BASE = L.SIZE, 50
local floor = math.floor
local E, Cap, Pl, U = L.ellipse, L.cap, L.poly, L.union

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
    if o and o.dead then L.line(img, x - 1, y - 1, x + 1, y + 1, EYE); L.line(img, x - 1, y + 1, x + 1, y - 1, EYE)
    else px(img, x, y, EYE); px(img, x + 1, y, EYE) end
  end }
end
local function shape(pred, pal, extra, gloss) return { pred = pred, pal = pal, extra = extra, gloss = gloss } end
local function line(x0, y0, x1, y1, c) return { fn = function(img) L.line(img, x0, y0, x1, y1, c) end } end
local function dots(pts, c) return { fn = function(img) for _, p in ipairs(pts) do px(img, p[1], p[2], c) end end } end

local function render(slug, poses, build)
  local sheet = Image(SIZE * #poses, SIZE, ColorMode.RGB)
  for i, p in ipairs(poses) do
    local cell = Image(SIZE, SIZE, ColorMode.RGB)
    for _, part in ipairs(build(p)) do
      if part.fn then part.fn(cell)
      else
        local info = L.shade(cell, part.pred, part.pal, part.extra)
        if part.gloss then L.gloss(cell, info, part.pal, part.gloss[1], part.gloss[2], part.gloss[3]) end
      end
    end
    sheet:drawImage(cell, Point((i - 1) * SIZE, 0))
  end
  sheet:saveAs(out .. "/" .. slug .. "_sheet.png")
end
local G = { 0.4, 0.2, true }

-- ── 썰매턱 물범 ──
do
  local FUR, DARK, JAW, FL = ramp(206, 208, 214), ramp(120, 126, 142), ramp(150, 214, 236), ramp(150, 156, 172)
  local poses = {
    { }, { bx = 25, fl = 3 }, { rise = 9 }, { slide = true, bx = 32 }, { bx = 30, fl = -3, hx = 2 }, { dead = true },
  }
  render("seal", poses, function(p)
    local bx = p.bx or 24
    local by = p.dead and 44 or 43
    local rise = p.rise or 0
    local hx, hy = bx + 16, by - 2 - rise + (p.hx or 0) * 0
    if p.slide then hy = by + 1 end
    local ang = rise > 0 and -22 or 0
    local parts = {}
    parts[#parts + 1] = shape(Pl({ { bx - 14, by + 2 }, { bx - 22, by - 3 }, { bx - 22, by + 6 } }), FL)
    parts[#parts + 1] = shape(E(bx, by, 15, 7, ang), FUR, function(x, y, c0, v, D) if (x * 7 + y * 13) % 11 < 2 and D(x, y) > 2 then return DARK.mid end end, G)
    parts[#parts + 1] = shape(E(hx, hy, 6.5, 5.5), FUR, nil, { 0.3, 0.2, false })
    parts[#parts + 1] = shape(Cap({ { hx + 1, hy + 3.5 }, { hx + (p.slide and 15 or 13), hy + 5.5 } }, 1.9, 1.5), JAW)
    parts[#parts + 1] = shape(E(hx + 7, hy - 1, 2, 1.6), DARK)
    local fy = p.dead and by + 5 or by + 5
    local sp = p.fl or 0
    parts[#parts + 1] = shape(Cap({ { bx + 7, by + 3 }, { bx + 12 + sp, fy + 2 } }, 2.4, 1.6), FL)
    parts[#parts + 1] = line(hx + 8, hy + 1, hx + 13, hy, DARK.low)
    parts[#parts + 1] = line(hx + 8, hy + 2, hx + 13, hy + 3, DARK.low)
    parts[#parts + 1] = eye(hx + 3, hy - 1.5, { dead = p.dead })
    if p.slide then parts[#parts + 1] = line(bx - 26, by + 7, bx - 14, by + 7, ramp(236, 248, 255).hi) end
    return parts
  end)
end

-- ── 얼음송곳 왜가리 ──
do
  local FE, DK, BK, LG = ramp(150, 170, 200), ramp(80, 96, 132), ramp(120, 190, 246), ramp(170, 130, 90)
  local poses = {
    { neck = { { 28, 28 }, { 33, 22 }, { 29, 17 }, { 34, 12 } }, beak = { 42, 14 } },
    { lg = 3, neck = { { 28, 28 }, { 33, 22 }, { 29, 17 }, { 34, 12 } }, beak = { 42, 14 } },
    { neck = { { 29, 28 }, { 33, 24 }, { 28, 20 }, { 35, 21 } }, beak = { 42, 30 } },
    { neck = { { 30, 28 }, { 37, 33 }, { 42, 40 }, { 46, 45 } }, beak = { 48, 52 }, lean = 3 },
    { neck = { { 28, 28 }, { 32, 23 }, { 27, 19 }, { 32, 15 } }, beak = { 33, 8 } },
    { dead = true },
  }
  render("heron", poses, function(p)
    local parts = {}
    if p.dead then
      parts[#parts + 1] = shape(Cap({ { 18, 40 }, { 12, 31 } }, 1.2, 1.0), LG)
      parts[#parts + 1] = shape(Cap({ { 22, 41 }, { 17, 33 } }, 1.2, 1.0), LG)
      parts[#parts + 1] = shape(E(28, 43, 11, 6, -5), FE, nil, G)
      parts[#parts + 1] = shape(Cap({ { 35, 44 }, { 42, 46 }, { 46, 48 } }, 1.7, 1.4), FE)
      parts[#parts + 1] = shape(Cap({ { 47, 48 }, { 54, 49 } }, 1.2, 0.8), BK)
      parts[#parts + 1] = eye(46, 47, { dead = true })
      return parts
    end
    local lean = p.lean or 0
    local lg = p.lg or 0
    parts[#parts + 1] = shape(Cap({ { 22, 33 }, { 20 - lg, BASE } }, 1.2, 1.0), LG)
    parts[#parts + 1] = shape(Cap({ { 26, 33 }, { 27 + lg, BASE } }, 1.2, 1.0), LG)
    parts[#parts + 1] = shape(Pl({ { 14, 26 }, { 8, 33 }, { 18, 31 } }), DK)
    parts[#parts + 1] = shape(E(24 + lean, 29, 10, 6, -15), FE, nil, G)
    parts[#parts + 1] = shape(E(22 + lean, 29, 6, 3, -15), DK)
    local pts = { { 28 + lean, 28 } }
    for _, q in ipairs(p.neck) do pts[#pts + 1] = { q[1] + (q == p.neck[1] and 0 or lean), q[2] } end
    parts[#parts + 1] = shape(Cap(pts, 1.8, 1.5), FE)
    local h = pts[#pts]
    parts[#parts + 1] = shape(E(h[1], h[2], 3, 2.4), FE)
    parts[#parts + 1] = shape(Cap({ { h[1] + 1, h[2] + 0.5 }, p.beak }, 1.4, 0.6), BK)
    parts[#parts + 1] = eye(h[1] - 0.5, h[2] - 1)
    if p.beak[2] > 45 then parts[#parts + 1] = dots({ { p.beak[1] - 1, 53 }, { p.beak[1] + 1, 53 }, { p.beak[1] + 3, 52 } }, ramp(236, 248, 255).hi) end
    return parts
  end)
end

-- ── 닻집게 가재 ──
do
  local BK, SM, ANCH, RP = ramp(70, 74, 96), ramp(150, 90, 84), ramp(46, 48, 66), ramp(196, 160, 96)
  local poses = {
    { open = 0.5 }, { side = true, open = 0.5 }, { open = 1.5, up = 4 }, { open = 0, close = true, up = 2 }, { open = 0.4, drop = 5 }, { dead = true },
  }
  render("crayfish", poses, function(p)
    local parts = {}
    local by = p.dead and 44 or 42
    local bx = 22
    local o = p.open or 0
    for i = 0, 3 do
      local lx = bx - 4 + i * 4
      parts[#parts + 1] = shape(Cap({ { lx, by + 3 }, { lx + (p.dead and 3 or (p.side and ((i % 2) * 4 - 2) or 0)), BASE } }, 1.0, 0.8), SM)
    end
    parts[#parts + 1] = shape(Pl({ { bx - 12, by - 2 }, { bx - 21, by - 6 }, { bx - 21, by + 5 }, { bx - 12, by + 4 } }), SM)
    parts[#parts + 1] = shape(Cap({ { bx - 14, by + 1 }, { bx, by }, { bx + 9, by - 1 } }, 5.2, 5.8), SM, nil, { 0.3, 0.2, true })
    parts[#parts + 1] = shape(E(bx + 11, by - 1, 4.5, 4), SM)
    -- 작은 집게와 밧줄
    parts[#parts + 1] = line(bx + 12, by - 6, bx + 12, 4, RP.mid)
    parts[#parts + 1] = shape(Cap({ { bx + 9, by - 2 }, { bx + 12, by - 7 } }, 1.2, 1.0), SM)
    -- 큰 닻 집게
    local ax, ay = bx + 14, by + 2 - (p.up or 0) + (p.drop or 0)
    if p.dead then ay = by + 4 end
    parts[#parts + 1] = shape(Cap({ { bx + 9, by + 2 }, { ax, ay } }, 2.4, 2.0), BK)
    local sp = p.dead and 0 or o * 5
    parts[#parts + 1] = shape(Cap({ { ax, ay }, { ax + 10, ay - 3 - sp } }, 2.6, 1.0), ANCH)
    parts[#parts + 1] = shape(Cap({ { ax, ay }, { ax + 10, ay + 4 + (p.close and -3 or 0) + sp * 0.3 } }, 2.6, 1.0), ANCH)
    parts[#parts + 1] = shape(E(ax, ay, 3.6, 3.6), ANCH)
    parts[#parts + 1] = eye(bx + 12, by - 3, { dead = p.dead })
    return parts
  end)
end

-- ── 풀무 두꺼비 ──
do
  local SK, BEL, ASH, SOOT = ramp(150, 110, 84), ramp(236, 168, 120), ramp(170, 168, 176), ramp(52, 44, 48)
  local poses = {
    { puff = 0 }, { puff = 0, hop = 4, step = 3 }, { puff = 1.6, wide = true }, { puff = 0.6, head = 7, ash = true }, { puff = -0.5, crouch = true }, { dead = true },
  }
  render("toad", poses, function(p)
    local parts = {}
    local by = (p.dead and 43 or (p.crouch and 40 or 38)) - (p.hop or 0)
    local bx = 24
    local hx, hy = bx + 11, by - 5 + (p.head or 0) * 0.5
    if p.dead then hx, hy = bx + 12, by - 1 end
    local st = p.step or 0
    -- 뒷다리
    parts[#parts + 1] = shape(Cap({ { bx - 8, by + 5 }, { bx - 12 - st, BASE - 2 + (p.hop and -3 or 0) }, { bx - 5, BASE - (p.hop or 0) * 0 } }, 3.4, 2.2), SOOT)
    parts[#parts + 1] = shape(E(bx, by, 15, 11), SK, function(x, y, c0, v, D) if (x * 11 + y * 7) % 9 < 2 and D(x, y) > 2.4 then return SK.low end end, G)
    parts[#parts + 1] = shape(E(bx + 1, by + 5, 9, 5), BEL)
    -- 앞다리
    local w = p.wide and 4 or 0
    parts[#parts + 1] = shape(Cap({ { bx + 10, by + 5 }, { bx + 12 + w, BASE - 1 } }, 2.8, 2.2), SOOT)
    parts[#parts + 1] = shape(E(hx, hy, 8, 6), SK, nil, { 0.3, 0.2, false })
    -- 목주머니
    local pr = 3.6 + (p.puff or 0) * 3
    if not p.dead then parts[#parts + 1] = shape(E(hx + 1, hy + 6, pr + 1.5, pr), BEL, function(x, y, c0, v, D) if (x + y) % 4 == 0 and D(x, y) > 2 then return BEL.low end end) end
    parts[#parts + 1] = line(hx + 4, hy + 2, hx + 10, hy + 2 + (p.ash and 2 or 0), SOOT.out)
    parts[#parts + 1] = eye(hx + 2, hy - 3, { dead = p.dead })
    if p.ash then
      local pts = {}
      for i = 0, 9 do pts[#pts + 1] = { hx + 10 + i * 1.8 + (i % 2), hy + 7 + i * 1.5 } end
      parts[#parts + 1] = dots(pts, ASH.mid)
      parts[#parts + 1] = dots({ { hx + 12, hy + 6 }, { hx + 15, hy + 10 }, { hx + 19, hy + 12 }, { hx + 23, hy + 16 } }, ASH.hi)
    end
    return parts
  end)
end

-- ── 슬래그 갑충 ──
do
  local SH, GL, LEG, HD = ramp(120, 90, 86), ramp(124, 216, 220), ramp(60, 46, 54), ramp(90, 66, 64)
  local HOT = ramp(246, 110, 50)
  local poses = {
    { tilt = 12 }, { tilt = 12, step = 3 }, { tilt = 40, bend = true }, { tilt = 32, low = true, step = 2 }, { tilt = -8, turn = true }, { dead = true },
  }
  render("slag_beetle", poses, function(p)
    local parts = {}
    local by = p.dead and 42 or (p.low and 41 or 39)
    local bx = 25
    local st = p.step or 0
    for i = 0, 2 do
      local lx = bx - 8 + i * 8
      local sgn = (i % 2 == 0) and 1 or -1
      local fx = lx + (p.dead and 4 or sgn * st) + (p.bend and i == 2 and 4 or 0)
      parts[#parts + 1] = shape(Cap({ { lx, by + 4 }, { fx + 2, BASE - 1 + (p.dead and -5 or 0) } }, 1.6, 1.1), LEG)
    end
    parts[#parts + 1] = shape(E(bx + 15, by + 3, 5, 4), HD)
    parts[#parts + 1] = shape(E(bx, by + 2, 15, 8), HD)
    -- 등판: 한쪽은 유리질(녹은 슬래그), 바깥쪽 한 줄은 뜨겁게 달아 있다
    local t = p.tilt or 0
    local shell = E(bx - 1, by - 3 - (p.dead and 0 or t * 0.12), 16, 10, -t * 0.4)
    parts[#parts + 1] = shape(shell, SH, function(x, y, c0, v, D)
      if x > bx + 1 and D(x, y) > 1.5 then return (v > 0.55) and GL.top or GL.mid end
      if p.bend and x < bx - 8 and D(x, y) < 3.2 then return HOT.mid end
    end, G)
    parts[#parts + 1] = line(bx + 1, by - 12, bx + 1, by + 4, SH.out)
    parts[#parts + 1] = shape(Cap({ { bx + 17, by + 1 }, { bx + 22, by - 3 } }, 1.0, 0.7), LEG)
    parts[#parts + 1] = eye(bx + 17, by + 1, { dead = p.dead })
    return parts
  end)
end

-- ── 불티 제비 ──
do
  local BD, WG, TL, EM = ramp(70, 62, 86), ramp(46, 44, 66), ramp(250, 130, 50), ramp(255, 214, 90)
  local poses = {
    { perch = true, fork = 3 }, { fly = 1 }, { dive = false, fold = true, fork = 0, pitch = 30, y = 24 }, { dive = true }, { fly = 2, y = 40 }, { dead = true },
  }
  render("ember_swallow", poses, function(p)
    local parts = {}
    local bx, by = 28, p.y or 30
    if p.perch then by = 40 end
    if p.dead then by = 44 end
    local pitch = p.pitch or (p.perch and 10 or 0)
    if p.dive then bx, by, pitch = 30, 36, 65 end
    if p.dead then pitch = 90 end
    local ca, sa = math.cos(math.rad(pitch)), math.sin(math.rad(pitch))
    local function rot(dx, dy) return { bx + dx * ca - dy * sa, by + dx * sa + dy * ca } end
    if p.perch then parts[#parts + 1] = line(8, 50, 48, 50, ramp(120, 92, 70).mid); parts[#parts + 1] = shape(Cap({ { 26, by + 5 }, { 26, 49 } }, 0.9, 0.9), TL) end
    -- 갈라진 꼬리
    local f = p.fork or 3
    for _, s in ipairs({ -1, 1 }) do
      local a, b = rot(-10, 0), rot(-20, s * f * (p.dive and 0.6 or 1.2) + (p.dive and 0 or 0))
      parts[#parts + 1] = shape(Cap({ a, b }, 1.6, 0.8), TL)
      parts[#parts + 1] = dots({ { b[1] - 1, b[2] + 1 }, { b[1] - 2, b[2] + 3 } }, EM.hi)
    end
    -- 날개
    local wing
    if p.fold or p.dive or p.dead or p.perch then
      local a, b = rot(2, -2), rot(-11, 2)
      wing = Cap({ a, b }, 3, 1.4)
    elseif p.fly == 2 then wing = Cap({ rot(2, -2), rot(-3, 12), rot(-9, 16) }, 3.2, 1.2)
    else wing = Cap({ rot(2, -2), rot(-3, -12), rot(-9, -16) }, 3.2, 1.2) end
    parts[#parts + 1] = shape(wing, WG)
    local c = rot(0, 0)
    parts[#parts + 1] = shape(E(c[1], c[2], 9, 5, pitch), BD, nil, G)
    local h = rot(9, -1)
    parts[#parts + 1] = shape(E(h[1], h[2], 4.4, 4), BD)
    local bk = rot(14, 0)
    parts[#parts + 1] = shape(Cap({ rot(11, 0), bk }, 1.3, 0.5), EM)
    parts[#parts + 1] = shape(E(h[1] + 1, h[2] + 2, 2.4, 1.6), TL)
    local e = rot(10, -1.5)
    parts[#parts + 1] = eye(e[1] - 1, e[2], { dead = p.dead })
    if p.dive then parts[#parts + 1] = dots({ { 8, 48 }, { 12, 50 }, { 16, 49 }, { 20, 51 } }, EM.mid) end
    return parts
  end)
end

-- ── 물총 망둑이 ──
do
  local FI, SP, FN, WT, CH = ramp(150, 156, 110), ramp(64, 70, 60), ramp(120, 150, 140), ramp(90, 170, 226), ramp(220, 190, 130)
  local poses = {
    { }, { sway = 3 }, { puff = 1, nose = true }, { puff = 1.4, jet = true }, { puff = 0, dip = 8 }, { dead = true },
  }
  render("mudskipper", poses, function(p)
    local parts = {}
    local wy = 42
    local by = (p.dead and 40 or 38) + (p.dip or 0)
    local bx = 22
    local sw = p.sway or 0
    parts[#parts + 1] = shape(Pl({ { bx - 13, by - 1 }, { bx - 22, by - 7 + sw }, { bx - 22, by + 5 + sw }, { bx - 13, by + 3 } }), FN)
    parts[#parts + 1] = shape(Cap({ { bx - 12, by + 1 }, { bx, by - 1 }, { bx + 12, by - 2 } }, 5.0, 5.6), FI, function(x, y, c0, v, D) if (x * 5 + y * 9) % 10 < 2 and D(x, y) > 2.2 then return SP.mid end end, G)
    local hx, hy = bx + 14, by - 4
    parts[#parts + 1] = shape(E(hx, hy + 1, 5.4, 4.6), FI)
    local cr = 3 + (p.puff or 0) * 2
    parts[#parts + 1] = shape(E(hx + 2, hy + 4, cr + 1.5, cr), CH)
    parts[#parts + 1] = shape(Pl({ { bx - 2, by - 5 }, { bx + 2, by - 11 }, { bx + 7, by - 5 } }), FN)
    parts[#parts + 1] = shape(E(hx + 1, hy - 4, 2.3, 2.3), FI)
    parts[#parts + 1] = eye(hx + 1, hy - 4.5, { dead = p.dead })
    if p.jet then
      parts[#parts + 1] = shape(Cap({ { hx + 8, hy + 4 }, { hx + 22, hy + 6 } }, 1.4, 0.8), WT)
      parts[#parts + 1] = shape(E(hx + 24, hy + 7, 1.6, 1.6), WT)
    end
    -- 수면과 말뚝 쪽 파문
    parts[#parts + 1] = shape(E(28, 49, 27, 7), WT, function(x, y, c0, v, D) if y < 46 then return nil end end)
    parts[#parts + 1] = line(2, 43, 53, 43, WT.hi)
    if p.nose then parts[#parts + 1] = dots({ { hx + 8, 42 }, { hx + 13, 43 }, { hx + 17, 42 } }, WT.hi) end
    return parts
  end)
end

-- ── 통발 소라게 ──
do
  local SH, BK, CL, LG = ramp(224, 150, 120), ramp(176, 132, 80), ramp(230, 100, 80), ramp(200, 120, 100)
  local poses = {
    { }, { step = 3, lag = 2 }, { wide = 3, claws = 2 }, { wide = 3, claws = 3, open = 1 }, { turn = true, lag = -3 }, { dead = true },
  }
  render("hermit_crab", poses, function(p)
    local parts = {}
    local by = p.dead and 44 or 41
    local bx = 22
    local w = p.wide or 0
    local st = p.step or 0
    for i = 0, 2 do
      local lx = bx + 2 + i * 5
      parts[#parts + 1] = shape(Cap({ { lx, by + 3 }, { lx + (i % 2 == 0 and -st or st) + (i - 1) * w * 0.6, BASE } }, 1.2, 0.9), LG)
    end
    local lag = p.lag or 0
    -- 찌그러진 대바구니
    local bk = E(bx - 4 + lag, by - 6, 12, 11, p.dead and 30 or -10)
    parts[#parts + 1] = shape(bk, BK, function(x, y, c0, v, D) if ((x + y) % 5 == 0 or (x - y) % 7 == 0) and D(x, y) > 1.6 then return BK.low end end, G)
    parts[#parts + 1] = shape(E(bx + 8, by + 1, 6, 5), CL)
    -- 눈자루
    local es = p.turn and -3 or 3
    for _, dx in ipairs({ 6, 10 }) do
      parts[#parts + 1] = shape(Cap({ { bx + dx, by - 2 }, { bx + dx + es * 0.3, by - 8 } }, 0.9, 0.9), LG)
      parts[#parts + 1] = eye(bx + dx + es * 0.3 - 0.5, by - 9, { dead = p.dead })
    end
    -- 집게
    local c = p.claws or 0
    local op = p.open or 0
    for k, dy in ipairs({ 0, 5 }) do
      local sx, sy = bx + 12, by + dy
      local ex, ey = sx + 7 + c, sy - 1 - c * 0.6
      parts[#parts + 1] = shape(Cap({ { bx + 8, by + 3 }, { sx, sy } }, 1.6, 1.4), CL)
      parts[#parts + 1] = shape(Cap({ { sx, sy }, { ex, ey - op * 3 } }, 2.4, 0.9), CL)
      parts[#parts + 1] = shape(Cap({ { sx, sy + 1 }, { ex, ey + 2 + op * 2 } }, 2.2, 0.9), CL)
    end
    return parts
  end)
end

-- ── 그물코 수달 ──
do
  local FUR, DK, NET, WT = ramp(150, 108, 74), ramp(100, 70, 50), ramp(214, 204, 170), ramp(90, 170, 226)
  local poses = {
    { }, { st = 3, bob = 1 }, { net = 1 }, { net = 2, pull = true }, { net = 0, lean = 4 }, { dead = true },
  }
  render("otter", poses, function(p)
    local parts = {}
    local by = (p.dead and 43 or 36) + (p.bob or 0)
    local bx = 22 + (p.lean or 0) * 0.3
    local hx, hy = bx + 14, by - 6
    if p.dead then hx, hy = bx + 16, by - 1 end
    local st = p.st or 0
    parts[#parts + 1] = shape(Cap({ { bx - 12, by + 1 }, { bx - 24, by + 4 } }, 3.2, 1.2), DK)
    parts[#parts + 1] = shape(Cap({ { bx - 8, by + 5 }, { bx - 8 - st, BASE } }, 3, 2), DK)
    parts[#parts + 1] = shape(Cap({ { bx - 12, by + 1 }, { bx, by }, { bx + 9, by - 3 } }, 6.6, 6.2), FUR, nil, G)
    parts[#parts + 1] = shape(E(bx + 2, by + 4, 8, 3.4), ramp(206, 176, 138))
    parts[#parts + 1] = shape(Cap({ { bx + 5, by + 5 }, { bx + 5 + st, BASE } }, 3, 2), DK)
    parts[#parts + 1] = shape(E(hx, hy, 6, 5), FUR, nil, { 0.3, 0.2, false })
    parts[#parts + 1] = shape(E(hx + 5, hy + 2, 3.4, 2.6), ramp(206, 176, 138))
    parts[#parts + 1] = shape(E(hx + 8, hy + 1, 1.2, 1.0), DK)
    parts[#parts + 1] = shape(E(hx - 3, hy - 4, 1.8, 1.8), DK)
    parts[#parts + 1] = eye(hx + 2, hy - 1.5, { dead = p.dead })
    if not p.dead then
      local n = p.net or 0
      local ax, ay = hx + 4, by + 3
      local sp = {
        [0] = { w = 7, h = 7 }, [1] = { w = 12, h = 12 }, [2] = { w = 16, h = 3 },
      }
      local s = sp[n]
      local x0, y0 = ax + 2, ay - s.h * 0.5
      local poly = Pl({ { x0, y0 }, { x0 + s.w, y0 + 1 }, { x0 + s.w - 1, y0 + s.h }, { x0 + 1, y0 + s.h } })
      parts[#parts + 1] = { fn = function(img)
        local m = L.mask(poly)
        for yy = 0, SIZE - 1 do for xx = 0, SIZE - 1 do
          if m[yy][xx] and ((xx + yy) % 3 == 0 or (xx - yy) % 3 == 0) then img:drawPixel(xx, yy, NET.top) end
        end end
        L.line(img, x0, y0, x0 + s.w, y0 + 1, NET.out)
      end }
      parts[#parts + 1] = shape(E(x0 + 1, y0 + s.h, 1.6, 1.6), DK)
      parts[#parts + 1] = shape(E(x0 + s.w - 1, y0 + s.h, 1.6, 1.6), DK)
    end
    -- 얕은 물결
    parts[#parts + 1] = line(2, 51, 54, 51, WT.hi)
    return parts
  end)
end
