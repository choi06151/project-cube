-- 군계별 적 시안(초원·숲·설원 8종, 들소는 bison.lua). 상자·아이템과 같은 lib.lua 쉐이딩(외곽선 + 3단 명암 + 왼쪽 위 빛).
-- 칸 56px, 28px = 1m, 발 밑 줄 BASE=50, 동쪽을 본 옆모습. 열 = 자세(대기·이동·예고·고유 행동·회수·처치). 후보이며 채택은 디렉터.
-- 실행: aseprite -b --script-param gen=<items/gen 폴더> --script-param out=<폴더> --script enemies.lua
LIB_SIZE = 56
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local SIZE, BASE = L.SIZE, 50
local floor = math.floor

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
local function speckle(c, mod, thr)
  return function(x, y, c0, v, D)
    if (x * 31 + y * 17 + ((x * y) % 13) * 7 + (x // 3) * 5) % mod < thr and D(x, y) > 2.0 then return c end
  end
end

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

-- 네발 공용: o.hips = 먼앞·가까운앞·먼뒤·가까운뒤 엉덩이 좌표, p.legs = 같은 순서의 {발 dx, 들어올림}
local function quad(o, p)
  local parts = {}
  local lean = p.lean or 0
  local function foot(i) local d = p.legs[i]; return { o.hips[i][1] + d[1] + lean * 0.3, BASE - d[2] } end
  local function legs(ids, pal)
    for _, i in ipairs(ids) do
      local f = foot(i)
      parts[#parts + 1] = shape(L.cap({ o.hips[i], f }, o.legR, o.legR * 0.82), pal)
      parts[#parts + 1] = shape(L.ellipse(f[1], f[2] - 0.5, o.legR, 1.6), o.hoof)
    end
  end
  legs({ 1, 3 }, o.farPal)
  parts[#parts + 1] = shape(o.body, o.pal, o.extra, { 0.4, 0.2, true })
  if o.tail then parts[#parts + 1] = shape(o.tail, o.tailPal or o.farPal) end
  legs({ 2, 4 }, o.pal)
  parts[#parts + 1] = shape(o.head, o.headPal or o.pal)
  return parts
end
local function add(parts, more) for _, m in ipairs(more) do parts[#parts + 1] = m end return parts end
local DEADLEGS = { { 5, -2 }, { 3, -2 }, { -6, -2 }, { -4, -2 } }

-- ── 콩깍지 참새 ──
do
  local BODY, WING, BEAK, POD, PEA = ramp(196, 150, 96), ramp(150, 104, 64), ramp(240, 170, 60), ramp(150, 176, 92), ramp(120, 190, 70)
  local poses = {
    { }, { bob = -4, tuck = true }, { back = true, pod = "up" }, { down = true, pea = true }, { droop = true }, { dead = true },
  }
  render("sparrow", poses, function(p)
    local bob = p.bob or 0
    local bx, by = 27, 35 + bob
    if p.dead then by = 42 end
    local hx, hy = 34, 25 + bob
    if p.back then hx, hy = 30, 22 end
    if p.down then hx, hy = 36, 31 end
    if p.dead then hx, hy = 36, 38 end
    local parts = {}
    local lift = p.tuck and 5 or 0
    if p.dead then lift = -3 end
    for _, lx in ipairs({ bx - 2, bx + 3 }) do
      parts[#parts + 1] = shape(L.cap({ { lx, by + 8 }, { lx + (p.dead and 3 or 0), BASE - lift } }, 1.7, 1.3), BEAK)
    end
    parts[#parts + 1] = shape(L.cap({ { bx - 10, by + 2 }, { bx - 17, by + 6 } }, 2.6, 1.5), WING)
    parts[#parts + 1] = shape(L.ellipse(bx, by, 12, 10.5), BODY, nil, { 0.3, 0.15, true })
    parts[#parts + 1] = shape(L.ellipse(bx - 3, by + 1, 7, 5, -25 + (p.droop and 20 or 0)), WING)
    parts[#parts + 1] = shape(L.ellipse(hx, hy, 7, 6.3), BODY, nil, { 0.3, 0.2, false })
    parts[#parts + 1] = shape(L.cap({ { hx + 6, hy + 1 }, { hx + 10, hy + 1.5 } }, 2.0, 1.0), BEAK)
    local podEnd = p.pod == "up" and { hx + 6, hy - 5 } or (p.droop and { hx + 3, hy + 7 } or { hx + 4, hy + 8 })
    parts[#parts + 1] = shape(L.cap({ { hx + 3, hy + 3 }, podEnd }, 2.4, 1.8), POD)
    if p.pea then parts[#parts + 1] = shape(L.ellipse(hx + 9, hy + 10, 1.8, 1.8), PEA) end
    parts[#parts + 1] = eye(hx + 2, hy - 1, { dead = p.dead, brow = p.back })
    return parts
  end)
end

-- ── 멍석 족제비 ──
do
  local FUR, FAR, STRAW, HOOF = ramp(176, 128, 78), ramp(138, 96, 58), ramp(214, 184, 96), ramp(70, 52, 44)
  local poses = {
    { by = 39, legs = { { 0, 0 }, { 0, 0 }, { 0, 0 }, { 0, 0 } } },
    { by = 38, legs = { { 4, 0 }, { -3, 2 }, { -4, 0 }, { 3, 2 } } },
    { by = 37, rear = 5, tailUp = 5, legs = { { 1, 0 }, { 2, 0 }, { -3, 0 }, { -2, 0 } } },
    { by = 27, air = true, legs = { { 8, 3 }, { 6, 5 }, { -9, 4 }, { -7, 6 } }, lean = 3 },
    { by = 38, legs = { { 5, 0 }, { 3, 0 }, { -7, 1 }, { -5, 0 } }, open = true },
    { by = 44, legs = DEADLEGS, dead = true },
  }
  render("weasel", poses, function(p)
    local bx, by = 24, p.by
    local rear = p.rear or 0
    local hx, hy = bx + 18, by - 1 + (p.air and -3 or 0)
    local body = L.cap({ { bx - 14, by + 1 - rear }, { bx, by }, { bx + 12, by - 1 } }, 5.6, 5.0)
    local o = {
      hips = { { bx + 10, by + 4 }, { bx + 12, by + 5 }, { bx - 10, by + 4 - rear }, { bx - 8, by + 5 - rear } },
      legR = 2.4, farPal = FAR, pal = FUR, hoof = HOOF, body = body,
      tail = L.cap({ { bx - 14, by - rear }, { bx - 21, by - 3 - (p.tailUp or 0) } }, 2.8, 1.5), tailPal = STRAW,
      head = L.union(L.ellipse(hx, hy, 5.4, 4.5), L.ellipse(hx + 5, hy + 1.5, 3.2, 2.4)),
    }
    local parts = quad(o, p)
    local matBottom = p.open and by - 1 or by + 2
    parts[#parts + 1] = shape(L.poly({ { bx - 16, by - 6 - rear }, { bx + 8, by - 7 }, { bx + 10, matBottom - 1 }, { bx - 15, matBottom - rear + 1 } }), STRAW,
      function(x, y, c, v, D) if y % 3 == 0 and D(x, y) > 1.6 then return STRAW.low end end)
    parts[#parts + 1] = shape(L.ellipse(hx - 2, hy - 4, 1.8, 2.3), FAR)
    parts[#parts + 1] = eye(hx + 2, hy - 1, { dead = p.dead, brow = p.air or p.rear })
    return parts
  end)
end

-- ── 매듭원숭이 ──
do
  local FUR, FACE, KNOT, ROPE = ramp(120, 86, 60), ramp(236, 214, 184), ramp(200, 160, 92), ramp(196, 160, 104)
  local poses = {
    { },
    { rope = 24, arm = { 33, 22 } },
    { rope = 28, arm = { 34, 34 }, brow = true, tail = "free" },
    { air = true, arm = { 40, 20 }, brow = true },
    { rope = 24, arm = { 33, 24 }, hang = true },
    { dead = true },
  }
  render("monkey", poses, function(p)
    local parts = {}
    local bx, by = 27, 34
    if p.air then by = 28 end
    if p.hang then by = 38 end
    if p.dead then by = 42 end
    if p.rope then
      local ry = p.rope
      parts[#parts + 1] = { fn = function(img)
        L.line(img, 2, ry, 53, ry + 1, ROPE.mid); L.line(img, 2, ry - 1, 53, ry, ROPE.top); L.line(img, 2, ry + 1, 53, ry + 2, ROPE.low)
      end }
    end
    local tail = { { bx - 8, by + 7 }, { bx - 16, by + 10 }, { bx - 19, by + 2 }, { bx - 14, by - 4 } }
    if p.tail == "free" then tail = { { bx - 8, by + 7 }, { bx - 17, by + 11 }, { bx - 22, by + 8 }, { bx - 24, by + 14 } } end
    parts[#parts + 1] = shape(L.cap(tail, 2.1, 1.7), FUR)
    parts[#parts + 1] = shape(L.ellipse(tail[4][1], tail[4][2], 4.2, 4.2), KNOT, speckle(KNOT.low, 7, 2))
    local legBase = p.dead and BASE - 1 or (p.air and by + 14 or (p.hang and by + 12 or BASE))
    for _, lx in ipairs({ bx - 3, bx + 4 }) do
      parts[#parts + 1] = shape(L.cap({ { lx, by + 7 }, { lx + (p.air and 4 or 0), legBase } }, 2.6, 2.1), FUR)
    end
    parts[#parts + 1] = shape(L.ellipse(bx, by, 8.5, 10), FUR, nil, { 0.3, 0.15, true })
    local hx, hy = bx + 4, by - 13
    parts[#parts + 1] = shape(L.ellipse(hx, hy, 6.5, 6), FUR)
    parts[#parts + 1] = shape(L.ellipse(hx + 2, hy + 1, 4.2, 3.8), FACE)
    local hand = p.arm or { bx + 8, by + 8 }
    parts[#parts + 1] = shape(L.cap({ { bx + 4, by - 5 }, hand }, 2.5, 2.2), FUR)
    parts[#parts + 1] = shape(L.ellipse(hand[1], hand[2], 2.7, 2.7), FACE)
    parts[#parts + 1] = eye(hx + 3, hy, { dead = p.dead, brow = p.brow })
    return parts
  end)
end

-- ── 껍질 사슴벌레 ──
do
  local BARK, JAW, LEG = ramp(110, 84, 56), ramp(150, 118, 78), ramp(70, 52, 38)
  local poses = {
    { jaws = "open" }, { jaws = "open", step = 1 }, { jaws = "close" }, { jaws = "shield" }, { jaws = "open", step = 2 }, { dead = true },
  }
  render("beetle", poses, function(p)
    local parts = {}
    local bx, by = 24, 37
    if p.dead then by = 41 end
    local step = p.step or 0
    for i, lx in ipairs({ bx - 8, bx, bx + 8 }) do
      local dx = (step == 1 and (i % 2 == 0 and 3 or -3)) or (step == 2 and (i % 2 == 0 and -2 or 2)) or 0
      if p.dead then
        parts[#parts + 1] = shape(L.cap({ { lx, by - 4 }, { lx + dx + 2, by - 14 } }, 1.5, 1.1), LEG)
      else
        parts[#parts + 1] = shape(L.cap({ { lx, by + 5 }, { lx + dx + (i - 2) * 2, BASE } }, 1.6, 1.2), LEG)
      end
    end
    parts[#parts + 1] = shape(L.ellipse(bx, by, 14, 9), BARK, function(x, y, c, v, D)
      if (x + (y // 3) * 2) % 6 == 0 and D(x, y) > 2.0 then return BARK.low end
    end, { 0.3, 0.2, true })
    parts[#parts + 1] = shape(L.ellipse(bx + 14, by - 1, 5.5, 6), BARK)
    local hx, hy = bx + 19, by - 1
    parts[#parts + 1] = shape(L.ellipse(hx, hy, 4.2, 4.2), BARK)
    if p.jaws == "shield" then
      parts[#parts + 1] = shape(L.poly({ { hx + 2, hy - 10 }, { hx + 10, hy - 7 }, { hx + 10, hy + 9 }, { hx + 2, hy + 12 } }), JAW,
        function(x, y, c, v, D) if (x + y) % 5 == 0 and D(x, y) > 1.6 then return JAW.low end end)
    elseif p.jaws == "close" then
      parts[#parts + 1] = shape(L.cap({ { hx + 2, hy - 3 }, { hx + 9, hy - 2 } }, 2.0, 1.2), JAW)
      parts[#parts + 1] = shape(L.cap({ { hx + 2, hy + 3 }, { hx + 9, hy + 1 } }, 2.0, 1.2), JAW)
    elseif not p.dead then
      parts[#parts + 1] = shape(L.cap({ { hx + 2, hy - 2 }, { hx + 6, hy - 9 }, { hx + 9, hy - 8 } }, 2.0, 1.2), JAW)
      parts[#parts + 1] = shape(L.cap({ { hx + 2, hy + 2 }, { hx + 7, hy + 8 }, { hx + 9, hy + 6 } }, 2.0, 1.2), JAW)
    else
      parts[#parts + 1] = shape(L.cap({ { hx + 2, hy - 2 }, { hx + 8, hy - 7 } }, 1.8, 1.0), JAW)
    end
    parts[#parts + 1] = eye(hx, hy - 1, { dead = p.dead })
    return parts
  end)
end

-- ── 휘파람 담비 ──
do
  local FUR, FAR, WHITE, HOOF = ramp(150, 104, 66), ramp(114, 78, 50), ramp(244, 238, 226), ramp(60, 44, 38)
  local poses = {
    { legs = { { 0, 0 }, { 0, 0 }, { 0, 0 }, { 0, 0 } } },
    { legs = { { 4, 0 }, { -3, 2 }, { -4, 0 }, { 3, 2 } } },
    { rise = 4, legs = { { 1, 0 }, { 2, 0 }, { -3, 0 }, { -2, 0 } }, brow = true },
    { rise = 9, call = true, legs = { { 1, 0 }, { 2, 0 }, { -3, 0 }, { -2, 0 } }, brow = true },
    { rise = 1, legs = { { 2, 0 }, { 3, 0 }, { -3, 0 }, { -2, 0 } } },
    { dead = true, legs = DEADLEGS },
  }
  render("marten", poses, function(p)
    local bx, by = 24, 36 + (p.dead and 6 or 0)
    local rise = p.rise or 0
    local hx, hy = bx + 17, by - 2 - rise
    local o = {
      hips = { { bx + 9, by + 5 }, { bx + 11, by + 6 }, { bx - 10, by + 5 }, { bx - 8, by + 6 } },
      legR = 2.6, farPal = FAR, pal = FUR, hoof = HOOF,
      body = L.union(L.cap({ { bx - 13, by + 1 }, { bx, by }, { bx + 10, by - 1 } }, 6.6, 6.0), L.cap({ { bx + 10, by - 1 }, { hx - 2, hy + 1 } }, 4.6, 4.0)),
      tail = L.cap({ { bx - 13, by }, { bx - 21, by - 2 }, { bx - 25, by + 3 } }, 3.4, 2.2),
      head = L.union(L.ellipse(hx, hy, 5.2, 4.6), L.ellipse(hx + 5, hy + 1.5, 3.2, 2.4)),
    }
    local parts = quad(o, p)
    parts[#parts + 1] = shape(L.cap({ { hx - 1, hy + 4 }, { bx + 12, by + 2 } }, 2.4, 2.8), WHITE)
    parts[#parts + 1] = shape(L.poly({ { hx - 3, hy - 3 }, { hx - 1, hy - 10 }, { hx + 2, hy - 3 } }), FAR)
    if p.call then parts[#parts + 1] = shape(L.ellipse(hx + 8, hy + 2, 1.5, 1.2), HOOF) end
    parts[#parts + 1] = eye(hx + 2, hy - 1, { dead = p.dead, brow = p.brow })
    return parts
  end)
end

-- ── 눈삽 토끼 ──
do
  local FUR, SNOW, EAR = ramp(226, 228, 236), ramp(220, 236, 250), ramp(30, 26, 34)
  local poses = {
    { }, { mound = 1 }, { mound = 2 }, { burst = true }, { fall = true }, { dead = true },
  }
  render("hare", poses, function(p)
    local parts = {}
    if p.mound then
      local r = p.mound == 1 and 5.5 or 6
      parts[#parts + 1] = shape(L.union(L.ellipse(27, 46, 14, r), L.ellipse(22, 45, 7, r + 2)), SNOW, speckle(SNOW.hi, 9, 2), { 0.3, 0.15, false })
      return parts
    end
    local bx, by = 25, 38
    local hx, hy = bx + 9, by - 9
    if p.burst then bx, by, hx, hy = 27, 30, 33, 20 end
    if p.fall then bx, by, hx, hy = 26, 42, 36, 38 end
    if p.dead then bx, by, hx, hy = 26, 43, 36, 41 end
    local lowEars = p.fall or p.dead
    parts[#parts + 1] = shape(L.ellipse(bx - 2, by + 6, 6, 4), FUR)
    parts[#parts + 1] = shape(L.ellipse(bx, by, 11, 10), FUR, nil, { 0.35, 0.2, true })
    parts[#parts + 1] = shape(L.ellipse(hx, hy, 6.5, 6), FUR)
    local e1 = lowEars and { { hx - 3, hy - 3 }, { hx - 9, hy - 5 } } or { { hx - 2, hy - 4 }, { hx - 3, hy - 15 } }
    local e2 = lowEars and { { hx - 1, hy - 4 }, { hx - 8, hy - 8 } } or { { hx + 1, hy - 4 }, { hx + 3, hy - 14 } }
    parts[#parts + 1] = shape(L.cap(e1, 2.3, 1.7), FUR)
    parts[#parts + 1] = shape(L.cap(e2, 2.3, 1.7), FUR)
    parts[#parts + 1] = shape(L.ellipse(e1[2][1], e1[2][2], 1.8, 1.8), EAR)
    parts[#parts + 1] = shape(L.ellipse(e2[2][1], e2[2][2], 1.8, 1.8), EAR)
    -- 삽날처럼 넓은 앞발
    local pw = p.burst and { hx + 3, hy - 8 } or { hx + 2, hy + 8 }
    if p.fall or p.dead then pw = { hx + 3, hy + 6 } end
    parts[#parts + 1] = shape(L.ellipse(pw[1], pw[2], 5.2, 3.2, p.burst and 80 or 0), FUR)
    for _, f in ipairs({ { bx - 4, BASE }, { bx + 5, BASE } }) do
      if not (p.burst or p.fall or p.dead) then parts[#parts + 1] = shape(L.ellipse(f[1], f[2] - 1, 4, 2), FUR) end
    end
    parts[#parts + 1] = eye(hx + 2, hy - 1, { dead = p.dead, brow = p.burst })
    if p.burst then
      parts[#parts + 1] = shape(L.union(L.ellipse(27, 47, 15, 5), L.ellipse(14, 41, 2.5, 2.5), L.ellipse(41, 40, 2.5, 2.5)), SNOW, speckle(SNOW.hi, 9, 2))
    end
    return parts
  end)
end

-- ── 굴뚝 눈올빼미 ──
do
  local BODY, SOOT, BEAK, FACE = ramp(232, 234, 238), ramp(84, 76, 80), ramp(240, 176, 64), ramp(246, 246, 250)
  local YELLOW = ramp(244, 210, 70)
  local poses = {
    { }, { wing = "up" }, { wing = "half", frozen = true }, { wing = "glide" }, { wing = "up", lift = 2 }, { dead = true },
  }
  render("owl", poses, function(p)
    local parts = {}
    local bx, by = 27, 34
    if p.wing == "glide" then bx, by = 27, 30 end
    if p.dead then bx, by = 27, 41 end
    local hx, hy = bx + (p.wing == "glide" and 5 or 0), by - 15
    if p.dead then hx, hy = bx + 9, by - 3 end
    local function wing(a, b, r1, r2, pal) parts[#parts + 1] = shape(L.cap({ a, b }, r1, r2), pal) end
    if p.wing == "up" then
      wing({ bx - 3, by - 6 }, { bx - 14, by - 22 }, 5, 2.4, BODY)
      parts[#parts + 1] = shape(L.ellipse(bx - 14, by - 22, 2.6, 3), SOOT)
    elseif p.wing == "half" then
      wing({ bx - 3, by - 4 }, { bx - 15, by - 8 }, 5, 3, BODY)
      parts[#parts + 1] = shape(L.ellipse(bx - 15, by - 8, 3, 2.6), SOOT)
    elseif p.wing == "glide" then
      wing({ bx, by - 4 }, { bx - 22, by - 6 }, 5, 3, BODY)
      parts[#parts + 1] = shape(L.ellipse(bx - 22, by - 6, 3.2, 2.6), SOOT)
    end
    if not p.dead and not p.wing then
      for _, lx in ipairs({ bx - 3, bx + 3 }) do parts[#parts + 1] = shape(L.cap({ { lx, by + 11 }, { lx, BASE } }, 1.8, 1.4), BEAK) end
    elseif p.wing == "up" and p.lift then
      for _, lx in ipairs({ bx - 3, bx + 3 }) do parts[#parts + 1] = shape(L.cap({ { lx, by + 11 }, { lx + 1, BASE - 3 } }, 1.8, 1.4), BEAK) end
    elseif p.dead then
      for _, lx in ipairs({ bx - 3, bx + 3 }) do parts[#parts + 1] = shape(L.cap({ { lx, by + 8 }, { lx + 1, by + 12 } }, 1.5, 1.2), BEAK) end
    end
    parts[#parts + 1] = shape(p.wing == "glide" and L.ellipse(bx, by, 12, 9) or L.ellipse(bx, by, 10, 13), BODY, nil, { 0.3, 0.2, true })
    parts[#parts + 1] = shape(L.ellipse(bx - 3, by + 2, 6, 10, -10), BODY, function(x, y, c, v, D)
      if y > by + 4 and (x + y) % 4 == 0 and D(x, y) > 1.8 then return SOOT.mid end
    end)
    parts[#parts + 1] = shape(L.ellipse(hx, hy, 9, 8), BODY, nil, { 0.3, 0.2, false })
    parts[#parts + 1] = shape(L.ellipse(hx + 3, hy, 5.5, 5), FACE)
    parts[#parts + 1] = shape(L.cap({ { hx + 8, hy + 1 }, { hx + 11, hy + 3 } }, 1.8, 1.0), BEAK)
    if p.dead then
      parts[#parts + 1] = eye(hx + 3, hy - 1, { dead = true })
    else
      parts[#parts + 1] = shape(L.ellipse(hx + 3, hy - 1, 2.2, 2.2), YELLOW)
      parts[#parts + 1] = eye(hx + 3, hy - 1, { brow = p.frozen })
    end
    return parts
  end)
end

-- ── 서릿발 사냥개 ──
do
  local FUR, FAR, FROST, NOSE, HOOF = ramp(152, 156, 168), ramp(112, 116, 130), ramp(206, 232, 248), ramp(30, 28, 34), ramp(54, 50, 58)
  local poses = {
    { head = 0, legs = { { 0, 0 }, { 0, 0 }, { 0, 0 }, { 0, 0 } } },
    { head = 0, legs = { { 5, 0 }, { -4, 3 }, { -5, 0 }, { 4, 3 } } },
    { head = 1, legs = { { 6, 5 }, { 1, 0 }, { -2, 0 }, { -1, 0 } }, sniff = true },
    { head = 1, legs = { { 3, 0 }, { 2, 0 }, { -3, 0 }, { -2, 0 } }, sniff = true, brow = true },
    { head = 0, legs = { { 1, 0 }, { 2, 0 }, { -3, 0 }, { -2, 0 } }, circle = true },
    { dead = true, legs = DEADLEGS },
  }
  render("hound", poses, function(p)
    local bx, by = 24, 33 + (p.dead and 8 or 0)
    local hx, hy = bx + 18, by - 7
    if p.head == 1 then hx, hy = bx + 19, by + 3 end
    if p.dead then hx, hy = bx + 19, by + 1 end
    local o = {
      hips = { { bx + 10, by + 6 }, { bx + 12, by + 7 }, { bx - 10, by + 6 }, { bx - 8, by + 7 } },
      legR = 2.6, farPal = FAR, pal = FUR, hoof = HOOF,
      body = L.union(L.cap({ { bx - 12, by }, { bx + 10, by - 1 } }, 7.4, 7.0), L.cap({ { bx + 10, by - 2 }, { hx - 2, hy + 1 } }, 5, 4)),
      tail = L.cap({ { bx - 12, by - 2 }, { bx - 19, by - 9 } }, 2.4, 1.4),
      head = L.union(L.ellipse(hx, hy, 5.4, 4.6), L.ellipse(hx + 6, hy + 1.5, 4.6, 2.8)),
    }
    local parts = quad(o, p)
    parts[#parts + 1] = shape(L.poly({ { hx - 3, hy - 3 }, { hx - 2, hy - 10 }, { hx + 2, hy - 3 } }), FAR)
    parts[#parts + 1] = shape(L.ellipse(hx + 10, hy + 1.5, 2, 1.8), NOSE)
    parts[#parts + 1] = { fn = function(img)
      L.line(img, hx + 8, hy + 5, hx + 4, hy + 10, FROST.mid); L.line(img, hx + 9, hy + 5, hx + 7, hy + 11, FROST.top)
    end }
    parts[#parts + 1] = eye(hx + 2, hy - 1, { dead = p.dead, brow = p.brow })
    return parts
  end)
end
