-- 중간보스 3종 + 코어 보스 도트 (64x64 칸). lib.lua 를 LIB_SIZE=64 로 재사용한다.
-- 실행: aseprite -b --script-param gen=<gen> --script-param out=<출력 폴더> --script boss_gen.lua
LIB_SIZE = 64
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local S, E, Cap, Pl, U, Sub = L.shade, L.ellipse, L.cap, L.poly, L.union, L.sub
local floor = math.floor
local function R(r, g, b)
  local function toward(t, f) return { floor(r + (t[1] - r) * f), floor(g + (t[2] - g) * f), floor(b + (t[3] - b) * f) } end
  return L.pal(toward({ 24, 8, 34 }, 0.78), toward({ 40, 14, 70 }, 0.36), { r, g, b }, toward({ 255, 246, 222 }, 0.32), toward({ 255, 255, 244 }, 0.7))
end
local function Cir(cx, cy, r) return E(cx, cy, r, r) end
local function Rect(x0, y0, x1, y1) return function(x, y) return x >= x0 and x <= x1 and y >= y0 and y <= y1 end end
local function rr(x0, y0, x1, y1, r)
  return function(x, y)
    if x < x0 or x > x1 or y < y0 or y > y1 then return false end
    local cx, cy = math.max(x0 + r, math.min(x1 - r, x)), math.max(y0 + r, math.min(y1 - r, y))
    return (x - cx) ^ 2 + (y - cy) ^ 2 <= r * r
  end
end
local function sheet(frames, path)
  local sh = Image(64 * #frames, 64, ColorMode.RGB)
  for i, f in ipairs(frames) do
    local img = L.newImage()
    f(img)
    sh:drawImage(img, Point((i - 1) * 64, 0))
  end
  sh:saveAs(path)
end
local function dot(img, x, y, c) if x >= 0 and y >= 0 and x < 64 and y < 64 then img:drawPixel(floor(x), floor(y), c) end end
local function curve(img, a, b, sag, c)
  local n = 40
  for i = 0, n do
    local t = i / n
    dot(img, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t + sag * 4 * t * (1 - t), c)
  end
end


-- ───────── 빙판: 쇄빙선 악어 (옆모습, 동쪽 보기: 머리 오른쪽) ─────────
local function croc(p)
  return function(img)
    local GR, BE, IC, TH = R(86, 138, 150), R(196, 226, 240), R(200, 236, 252), R(250, 252, 255)
    local lunge = (p == 2) and 8 or 0
    local up = (p == 1) and 5 or 0
    local by = 44 - up
    -- 먼 다리
    S(img, Cap({ { 24, by + 4 }, { 22 - lunge * 0.3, 57 } }, 2.6, 2.2), GR)
    S(img, Cap({ { 40, by + 4 }, { 44 + lunge * 0.3, 57 } }, 2.6, 2.2), GR)
    -- 꼬리(방향타)
    local ty = (p == 3) and 54 or 46
    S(img, Pl({ { 6 + lunge * 0.2, by - 2 }, { 20, by - 5 }, { 20, by + 7 }, { 3, ty + 4 - up * 0.5 }, { 2, ty - 6 } }), GR)
    -- 몸통과 배비늘
    local b = S(img, E(32 + lunge * 0.4, by, 20, 9), GR); L.gloss(img, b, GR, 0.25, 0.1, true)
    S(img, E(32 + lunge * 0.4, by + 6, 17, 3.2), BE)
    for x = 18, 46, 4 do L.line(img, x + lunge * 0.4, by + 4, x + 2 + lunge * 0.4, by + 8, BE.low) end
    for x = 20, 44, 6 do dot(img, x + lunge * 0.4, by - 8, GR.out); dot(img, x + 1 + lunge * 0.4, by - 9, GR.top) end
    -- 머리: 선수처럼 갈라진 주둥이
    local hx = 50 + lunge
    local hy = by - 1 + ((p == 1) and 5 or 0)
    S(img, Pl({ { hx - 6, hy - 6 }, { hx + 10, hy - 3 }, { hx + 14, hy - 1 }, { hx + 13, hy + 1 }, { hx - 6, hy + 6 } }), GR)
    S(img, Pl({ { hx + 14, hy - 1 }, { hx + 5, hy + 1 }, { hx + 5, hy + 3 }, { hx + 13, hy + 3 } }), BE)
    L.line(img, hx + 4, hy + 1, hx + 14, hy + 1, GR.out)
    for i = 0, 3 do dot(img, hx + 6 + i * 2, hy + 2, TH.hi) end
    local e = S(img, Cir(hx - 2, hy - 3, 1.8), R(250, 210, 80)); L.put(img, e, floor(hx - 2), floor(hy - 3), L.col(20, 20, 30))
    if p == 3 then L.line(img, hx - 5, hy - 5, hx, hy - 2, GR.out) end
    -- 가까운 다리
    S(img, Cap({ { 28, by + 5 }, { 26 - lunge * 0.3, 58 } }, 3.0, 2.6), GR)
    S(img, Cap({ { 44, by + 5 }, { 49 + lunge * 0.3, 58 } }, 3.0, 2.6), GR)
    -- 바닥 얼음과 활주 파편
    S(img, E(32, 62, 30, 3), IC)
    if p == 2 then for i = 0, 4 do dot(img, 6 + i * 4, 58 - (i % 2) * 2, TH.mid) end end
    if p == 1 then for i = 0, 2 do L.line(img, hx + 16, hy + i * 3 - 2, hx + 22, hy + i * 3 - 2, IC.hi) end end
  end
end

-- ───────── 화산: 세 발 주물솥 ─────────
local function cauldron(p)
  return function(img)
    local BS, MT, LV = R(72, 68, 84), R(150, 140, 154), R(255, 128, 44)
    local crouch = (p == 1) and 5 or 0
    local tilt = (p == 2) and 6 or 0
    local cy = 28 + crouch
    -- 세 다리(길이가 다름)
    local legs = { { 18, 56 + 0 }, { 32, 58 }, { 46, 53 } }
    if p == 2 then legs = { { 18, 58 }, { 32, 58 }, { 46, 58 } } end
    if p == 1 then legs[1] = { 18, 49 } end
    for _, lg in ipairs(legs) do S(img, Cap({ { lg[1] * 0.6 + 13, cy + 18 }, lg }, 3.2, 2.4), BS) end
    -- 솥 몸통
    local body = S(img, E(32, cy + 4, 21, 18), BS); L.gloss(img, body, BS, 0.2, 0.1, true)
    -- 균열 속 쇳물 높이
    local lvl = (p == 3) and 0 or 1
    for _, c in ipairs({ { 22, 12 }, { 36, 15 }, { 44, 10 } }) do
      L.line(img, c[1], cy + c[2], c[1] + 3, cy + c[2] + 7, LV.mid); L.line(img, c[1] + 1, cy + c[2], c[1] + 4, cy + c[2] + 7, LV.hi)
    end
    -- 두 주둥이
    S(img, Cap({ { 13, cy }, { 5, cy - 4 + tilt } }, 4.0, 3.0), BS)
    S(img, Cap({ { 51, cy }, { 59, cy - 4 - tilt } }, 4.0, 3.0), BS)
    dot(img, 5, cy - 3 + tilt, LV.hi)
    if p == 2 then for i = 0, 5 do dot(img, 3, cy + 2 + i * 3, LV.mid); dot(img, 2, cy + 3 + i * 3, LV.hi) end end
    -- 테두리와 뚜껑
    S(img, E(32, cy - 12, 17, 4), MT)
    local lidy = (p == 1) and cy - 20 or ((p == 2) and cy - 24 or cy - 16)
    local lid = S(img, E(32 + (p == 1 and 3 or 0), lidy, 14, 5), BS); L.gloss(img, lid, BS, 0.2, 0.2)
    S(img, Cir(32 + (p == 1 and 3 or 0), lidy - 6, 2.6), MT)
    if p == 1 or p == 2 then for i = 0, 2 do dot(img, 24 + i * 8, cy - 12, LV.hi) end end
    if p == 3 then S(img, E(32, cy - 12, 11, 2), R(120, 70, 50)) end
  end
end

-- ───────── 호수: 그물할미 문어 ─────────
local function octopus(p)
  return function(img)
    local OC, NT, WD, EY = R(176, 106, 160), R(226, 214, 178), R(150, 106, 66), R(252, 232, 120)
    local hy = 25 + ((p == 3) and 5 or 0)
    -- 말뚝
    if p >= 1 and p <= 2 then S(img, Rect(3, 12, 7, 58), WD); S(img, Rect(56, 12, 60, 58), WD) end
    -- 팔 여덟 개: 앞 둘은 그물추 달림
    local arms = { { 12, 30, 4, 54 }, { 18, 34, 14, 58 }, { 26, 36, 28, 58 }, { 38, 36, 36, 58 }, { 46, 34, 50, 58 }, { 52, 30, 60, 54 } }
    if p == 1 then arms[1] = { 12, 28, 5, 16 }; arms[6] = { 52, 28, 59, 16 }
    elseif p == 2 then arms[1] = { 12, 30, 6, 46 }; arms[6] = { 52, 30, 58, 46 } end
    for i, a in ipairs(arms) do
      S(img, Cap({ { a[1], a[2] }, { (a[1] + a[3]) / 2 + ((i % 2 == 0) and 3 or -3), (a[2] + a[4]) / 2 }, { a[3], a[4] } }, 3.8, 1.8), OC)
    end
    for _, i in ipairs({ 1, 6 }) do
      local a = arms[i]
      local w = S(img, Cir(a[3], a[4], 3.8), WD); L.gloss(img, w, WD, 0.2, 0.2)
    end
    if p == 1 or p == 2 then
      local a, b = arms[1], arms[6]
      for i = 0, 24 do local t = i / 24; dot(img, a[3] + (b[3] - a[3]) * t, a[4] + (b[4] - a[4]) * t + 6 * math.sin(math.pi * t) * (p == 1 and 1 or 0.3) - 8 * (p == 1 and 1 or 0), NT.hi) end
    end
    -- 머리와 그물 흉터
    local hd = S(img, E(32, hy, 15, 14), OC); L.gloss(img, hd, OC, 0.2, 0.1, true)
    for i = -2, 2 do L.line(img, 32 + i * 5 - 5, hy - 10, 32 + i * 5 + 5, hy + 10, NT.mid) end
    for i = -2, 2 do L.line(img, 32 + i * 5 + 5, hy - 10, 32 + i * 5 - 5, hy + 10, NT.low) end
    for _, ex in ipairs({ -6, 6 }) do
      local e = S(img, E(32 + ex, hy + 4, 3, 3.4), EY)
      if p == 3 then L.line(img, 29 + ex, hy + 2, 35 + ex, hy + 6, EY.out) else L.put(img, e, 32 + ex, hy + 4, L.col(30, 20, 40)) end
    end
  end
end

-- ───────── 사막: 차양등 낙타 ─────────
local function camel(p)
  return function(img)
    local SK, CL, RP = R(206, 160, 98), R(222, 84, 70), R(120, 82, 54)
    local drop = (p == 1) and 4 or 0
    local hx, hy = 54, 22 + (p == 3 and 8 or 0) + ((p == 2) and 8 or 0)
    local by = 32 + drop
    -- 먼 다리, 가까운 다리(긴 다리)
    local sw = (p == 2) and 4 or 0
    for _, lx in ipairs({ 18, 42 }) do S(img, Cap({ { lx, by + 8 }, { lx - 1 - sw, 57 } }, 2.6, 2.0), R(176, 132, 80)) end
    for _, lx in ipairs({ 22, 46 }) do
      local up = (p == 1 and lx == 46) and 7 or 0
      S(img, Cap({ { lx, by + 8 }, { lx + 1 + sw, 57 - up } }, 3.0, 2.2), SK)
      S(img, Rect(lx - 2 + sw, 56 - up, lx + 4 + sw, 59 - up), R(110, 76, 50))
    end
    -- 몸통, 혹 둘, 차양
    local b = S(img, E(32, by, 22, 10), SK); L.gloss(img, b, SK, 0.2, 0.1, true)
    S(img, E(22, by - 9, 6, 6), SK); S(img, E(42, by - 9, 6, 6), SK)
    local aw = S(img, Pl({ { 14, by - 8 }, { 50, by - 8 }, { 54 + (p == 2 and 6 or 0), by - 1 }, { 10 - (p == 2 and 2 or 0), by - 1 } }), CL)
    for x = 18, 48, 6 do L.line(img, x, by - 7, x + 1, by - 2, CL.low) end
    S(img, Rect(31, by - 15, 33, by - 8), RP)
    S(img, Cap({ { 6, by }, { 3, by + 8 } }, 1.6, 1.2), SK)
    -- 목과 머리
    S(img, Cap({ { 48, by - 2 }, { hx - 3, hy + 6 }, { hx, hy } }, 4.2, 3.4), SK)
    local hd = S(img, E(hx + 2, hy, 6, 4.2), SK); L.gloss(img, hd, SK, 0.2, 0.2)
    S(img, E(hx + 7, hy + 2, 3, 2.4), R(226, 196, 150))
    dot(img, hx + 1, hy - 1, L.col(30, 20, 20))
    if p == 3 then L.line(img, hx - 1, hy - 2, hx + 3, hy, L.col(30, 20, 20)) end
    -- 짐끈
    if p == 2 then for i = 0, 10 do dot(img, 24 + i * 2, by + 6 + (i % 3), RP.mid) end S(img, Cir(8, by + 10, 2.6), RP) end
    if p == 1 then for i = 0, 4 do dot(img, 6 - i, 56 - (i % 2), SK.hi) end end
  end
end

-- ───────── 수정 지대: 엇박 종지기 ─────────
local function bellkeeper(p)
  return function(img)
    local CR, FK, BL = R(168, 130, 224), R(206, 214, 238), R(236, 196, 90)
    local cx = 32
    local sy = (p == 3) and 3 or 0
    S(img, Cap({ { cx - 7, 46 + sy }, { cx - 8, 58 } }, 4.4, 4.8), CR)
    S(img, Cap({ { cx + 7, 46 + sy }, { cx + 8, 58 } }, 4.4, 4.8), CR)
    local t = S(img, Pl({ { cx - 13, 24 + sy }, { cx + 13, 24 + sy }, { cx + 16, 40 + sy }, { cx + 9, 50 + sy }, { cx - 9, 50 + sy }, { cx - 16, 40 + sy } }), CR)
    L.gloss(img, t, CR, 0.2, 0.1, true)
    L.line(img, cx - 6, 28 + sy, cx - 2, 46 + sy, CR.hi); L.line(img, cx + 5, 28 + sy, cx + 9, 44 + sy, CR.low)
    -- 머리(빈 종)
    local hy = 16 + sy - ((p == 2) and 6 or 0)
    local bell = S(img, Pl({ { cx - 10, hy + 6 }, { cx - 6, hy - 6 }, { cx + 6, hy - 6 }, { cx + 10, hy + 6 } }), BL); L.gloss(img, bell, BL, 0.2, 0.15)
    S(img, E(cx, hy + 6, 10, 2.4), R(120, 80, 50))
    S(img, Cir(cx, hy - 8, 2.2), BL)
    for _, ex in ipairs({ -3.5, 3.5 }) do dot(img, cx + ex, hy, L.col(40, 24, 50)); dot(img, cx + ex, hy + 1, L.col(40, 24, 50)) end
    -- 왼팔: 짧은 종채, 오른팔: 길고 속 빈 소리굽쇠
    local la, ra
    if p == 0 then la = { { cx - 13, 28 + sy }, { cx - 22, 36 } }; ra = { { cx + 13, 28 }, { cx + 25, 50 } }
    elseif p == 1 then la = { { cx - 13, 28 }, { cx - 20, 18 } }; ra = { { cx + 13, 28 }, { cx + 24, 46 } }
    elseif p == 2 then la = { { cx - 13, 28 }, { cx - 24, 40 } }; ra = { { cx + 13, 28 }, { cx + 27, 12 } }
    else la = { { cx - 13, 30 + sy }, { cx - 20, 42 } }; ra = { { cx + 13, 30 + sy }, { cx + 22, 55 } } end
    S(img, Cap(la, 2.8, 2.4), CR); S(img, Cir(la[2][1], la[2][2], 3.2), BL)
    S(img, Cap(ra, 2.6, 2.2), CR)
    local ex, ey = ra[2][1], ra[2][2]
    local dx, dy = ra[2][1] - ra[1][1], ra[2][2] - ra[1][2]
    local len = math.sqrt(dx * dx + dy * dy); local nx, ny = -dy / len, dx / len
    S(img, Cap({ { ex + nx * 3, ey + ny * 3 }, { ex + nx * 3 + dx * 0.5, ey + ny * 3 + dy * 0.5 } }, 1.6, 1.6), FK)
    S(img, Cap({ { ex - nx * 3, ey - ny * 3 }, { ex - nx * 3 + dx * 0.5, ey - ny * 3 + dy * 0.5 } }, 1.6, 1.6), FK)
    if p == 2 then for i = 1, 3 do dot(img, ex + i * 2, ey + 6 + i, FK.hi) end for i = 1, 3 do dot(img, la[2][1] - i * 2, la[2][2] + 6, BL.hi) end end
    if p == 1 then dot(img, la[2][1] - 3, la[2][2] - 5, BL.hi); dot(img, la[2][1] - 5, la[2][2] - 3, BL.hi) end
  end
end

-- ───────── 버섯 숲: 접갓 무희 ─────────
local function dancer(p)
  return function(img)
    local C1, C2, C3, ST, SP = R(210, 70, 110), R(236, 120, 150), R(250, 170, 190), R(236, 226, 204), R(250, 244, 230)
    local cx = 32 + ((p == 2) and 2 or 0)
    local hop = (p == 1) and 5 or 0
    local flip = (p == 2)
    -- 균사 다리
    local kn = (p == 3) and 6 or 0
    for _, d in ipairs({ -7, 7 }) do S(img, Cap({ { cx + d * 0.5, 40 - hop }, { cx + d + (p == 3 and 3 or 0), 58 - hop * 0.3 } }, 1.8, 1.2), ST) end
    S(img, Cap({ { cx, 36 - hop }, { cx + 1, 50 - hop } }, 2.2, 1.8), ST)
    local function cap(cy, rx, ry, pal, up)
      local sh = S(img, E(cx, cy - hop, rx, ry), pal)
      L.gloss(img, sh, pal, 0.2, 0.1)
      for i = -1, 1 do dot(img, cx + i * rx * 0.5, cy - hop - ry * 0.3, SP) end
      -- 치맛단 주름
      for i = -3, 3 do L.line(img, cx + i * rx / 3.3, cy - hop + ry * 0.4, cx + i * rx / 3.1, cy - hop + ry, pal.low) end
    end
    if p == 2 then
      -- 뒤집힌 갓: 안쪽 주름이 보인다
      S(img, Pl({ { cx - 20, 24 }, { cx + 20, 24 }, { cx + 12, 36 }, { cx - 12, 36 } }), C3)
      for i = -4, 4 do L.line(img, cx + i * 4, 25, cx + i * 2.4, 35, C1.mid) end
      S(img, Pl({ { cx - 14, 14 }, { cx + 14, 14 }, { cx + 9, 24 }, { cx - 9, 24 } }), C2)
      for i = -3, 3 do L.line(img, cx + i * 4, 15, cx + i * 2.4, 23, C1.low) end
      for i = 0, 5 do dot(img, cx - 22 + i * 9, 40 + (i % 2) * 3, SP) end
    else
      local sway = (p == 3) and 3 or 0
      cap(34 + sway, 19, 6, C1)
      cap(25 + sway, 15, 6, C2)
      cap(16 + sway, 11, 6, C3)
      if p == 1 then S(img, Cap({ { cx - 18, 37 }, { cx - 22, 30 } }, 2, 2), C1) end
    end
    -- 얼굴 없는 균사 머리: 작은 눈
    if p ~= 2 then
      local fy = 20 + ((p == 3) and 3 or 0)
      dot(img, cx - 3, fy - hop + 2, L.col(50, 24, 40)); dot(img, cx + 3, fy - hop + 2, L.col(50, 24, 40))
    end
    -- 포자
    if p == 1 then for i = 0, 3 do dot(img, cx - 20 + i * 4, 6 + (i % 2) * 2, SP) end end
    if p == 2 then for i = 0, 6 do dot(img, 8 + i * 8, 48 + (i % 3) * 3, SP); dot(img, 8 + i * 8 + 1, 48 + (i % 3) * 3, C3.hi) end end
  end
end

local O = out
sheet({ croc(0), croc(1), croc(2), croc(3) }, O .. "/icebreaker_croc.png")
sheet({ cauldron(0), cauldron(1), cauldron(2), cauldron(3) }, O .. "/tripod_cauldron.png")
sheet({ octopus(0), octopus(1), octopus(2), octopus(3) }, O .. "/net_octopus.png")
sheet({ camel(0), camel(1), camel(2), camel(3) }, O .. "/awning_camel.png")
sheet({ bellkeeper(0), bellkeeper(1), bellkeeper(2), bellkeeper(3) }, O .. "/offbeat_bellkeeper.png")
sheet({ dancer(0), dancer(1), dancer(2), dancer(3) }, O .. "/cap_dancer.png")
