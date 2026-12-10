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

-- ───────── 초원: 볏단지기 허수왕 ─────────
local function scarecrow(p)
  return function(img)
    local ST, RD, WD, BG, IR = R(228, 188, 86), R(204, 48, 52), R(140, 96, 60), R(206, 176, 128), R(124, 128, 146)
    local cx = 32 + (p == 3 and -2 or 0) + (p == 2 and 3 or 0)
    local dark = L.col(36, 24, 40)
    -- 뒤: 도리깨(자루·줄·추)
    local hx, hy = cx - 12, 31
    local tipx, tipy, bx, by
    if p == 0 then tipx, tipy, bx, by = cx - 19, 43, 9, 57
    elseif p == 1 then tipx, tipy, bx, by = cx - 23, 21, 5, 19
    elseif p == 2 then tipx, tipy, bx, by = cx + 15, 23, 57, 36
    else tipx, tipy, bx, by = cx - 18, 45, 14, 58 end
    S(img, Cap({ { hx, hy }, { tipx, tipy } }, 2.0, 2.0), WD)
    local n = 30
    for i = 0, n do
      local t = i / n
      local sag = (p == 0 or p == 3) and 5 or (p == 2 and -3 or 0)
      dot(img, tipx + (bx - tipx) * t, tipy + (by - tipy) * t + sag * 4 * t * (1 - t), IR.mid)
      if i % 3 == 0 then dot(img, tipx + (bx - tipx) * t, tipy + (by - tipy) * t + sag * 4 * t * (1 - t) + 1, IR.out) end
    end
    local ball = S(img, Cir(bx, by, p == 2 and 6 or 5), IR); L.gloss(img, ball, IR, 0.2, 0.2)
    for _, a in ipairs({ 0, 60, 120, 180, 240, 300 }) do
      local sx, sy = bx + math.cos(math.rad(a)) * (p == 2 and 7.6 or 6.6), by + math.sin(math.rad(a)) * (p == 2 and 7.6 or 6.6)
      dot(img, sx, sy, IR.out); dot(img, (sx + bx) / 2, (sy + by) / 2, IR.top)
    end
    if p == 2 then for i = 0, 3 do L.line(img, cx + 18, 20 + i * 3, cx + 30 - i, 17 + i * 5, IR.hi) end end
    -- 다리
    S(img, Cap({ { cx - 6, 46 }, { cx - 7, 58 } }, 3.4, 3.8), ST)
    S(img, Cap({ { cx + 6, 46 }, { cx + 8, 58 } }, 3.4, 3.8), ST)
    -- 몸통 + 매듭
    local t = S(img, E(cx, 35, 12.5, 14), ST); L.gloss(img, t, ST, 0.15, 0.1, true)
    for i = 0, 4 do L.line(img, cx - 10 + i * 5, 26, cx - 9 + i * 5, 44, ST.low) end
    L.line(img, cx - 12, 39, cx + 12, 39, WD.out)
    -- 오른팔
    if p == 1 then S(img, Cap({ { cx + 10, 28 }, { cx + 22, 20 } }, 2.4, 2.0), WD)
    elseif p == 2 then S(img, Cap({ { cx + 10, 28 }, { cx + 20, 22 } }, 2.4, 2.0), WD)
    else S(img, Cap({ { cx + 10, 28 }, { cx + 18, 38 } }, 2.4, 2.0), WD) end
    -- 머리
    local hd = S(img, Cir(cx, 15, 9), BG); L.gloss(img, hd, BG, 0.2, 0.15)
    local hat = S(img, Pl({ { cx - 12, 9 }, { cx + 12, 9 }, { cx + 7, 2 }, { cx - 7, 2 } }), WD)
    for _, ex in ipairs({ -3.5, 3.5 }) do
      local e = S(img, Cir(cx + ex, 15, 2.3), R(30, 24, 36))
      if p == 3 then L.put(img, e, floor(cx + ex), 15, L.WHITE) end
    end
    for i = -3, 3 do dot(img, cx + i * 1.4, 21 + (i % 2), dark) end
    -- 겨드랑이 붉은 매듭
    local kn = S(img, Cir(cx - 11, 30, 3.6), RD)
    S(img, Cap({ { cx - 11, 32 }, { cx - 14, 38 } }, 1.2, 1.0), RD)
    S(img, Cap({ { cx - 11, 32 }, { cx - 8, 38 } }, 1.2, 1.0), RD)
    if p == 1 or p == 3 then L.put(img, kn, cx - 12, 29, L.WHITE) end
    -- 예고: 위로 솟는 짚 먼지
    if p == 1 then for i = 0, 3 do dot(img, cx - 14 + i * 9, 3 + (i % 2) * 2, ST.hi) end end
  end
end

-- ───────── 숲: 세 줄 재봉거미 ─────────
local function spider(p)
  return function(img)
    local BR, WD, RD, BL, YL = R(104, 76, 52), R(204, 156, 92), R(214, 70, 74), R(84, 132, 214), R(236, 204, 84)
    local dark = L.col(34, 22, 30)
    local gy = 58
    local bodyx = (p == 2) and 4 or 0
    -- 뒷다리(뒤쪽)
    for _, d in ipairs({ { 36, 14 }, { 44, 16 }, { 52, 12 } }) do
      local x0 = d[1] + bodyx
      S(img, Cap({ { x0, 40 }, { x0 + 5, 46 }, { x0 + d[2] - 4, gy } }, 2.0, 1.3), BR)
    end
    -- 실패 배(나무 실패: 가운데 실 감김 + 양 끝 원판)
    local bx0, bx1, by0, by1 = 30 + bodyx, 54 + bodyx, 24, 42
    S(img, Rect(bx0, by0, bx1, by1), RD)
    for x = bx0 + 3, bx1 - 3, 3 do L.line(img, x, by0 + 1, x, by1 - 1, RD.low) end
    L.line(img, bx0 + 2, by0 + 2, bx1 - 2, by0 + 2, YL.mid); L.line(img, bx0 + 2, by1 - 2, bx1 - 2, by1 - 2, BL.mid)
    local f1 = S(img, E(bx0, 33, 3.6, 11.5), WD); L.gloss(img, f1, WD, 0.2, 0.15)
    S(img, E(bx1, 33, 3.6, 11.5), WD)
    if p == 3 then for i = 0, 2 do dot(img, bx1 + 6 + i, 36 + i * 2, RD.mid) end end   -- 풀려 늘어진 실
    -- 머리
    local hy = (p == 1) and 31 or 35
    local hd = S(img, Cir(22 + bodyx * 0.5, hy, 7.2), BR); L.gloss(img, hd, BR, 0.2, 0.15)
    S(img, Cap({ { 27 + bodyx, 34 }, { 30 + bodyx, 34 } }, 2.2, 2.2), BR)
    for _, ex in ipairs({ -2.5, 2.5 }) do local e = S(img, Cir(19 + bodyx * 0.5 + ex, hy - 1, 1.7), RD); L.put(img, e, floor(19 + bodyx * 0.5 + ex), hy - 1, L.WHITE) end
    -- 앞다리 셋(굵기가 다른 실)
    local fx = 20 + bodyx * 0.5
    local legs
    if p == 0 then
      legs = { { { fx, 38 }, { 11, 33 }, { 7, 46 }, { 5, gy } }, { { fx, 39 }, { 14, 44 }, { 12, 54 }, { 12, gy } }, { { fx, 36 }, { 16, 30 }, { 11, 38 }, { 8, 48 } } }
    elseif p == 1 then
      legs = { { { fx, 34 }, { 12, 24 }, { 6, 16 }, { 3, 10 } }, { { fx, 35 }, { 17, 22 }, { 20, 12 }, { 22, 5 } }, { { fx, 39 }, { 12, 45 }, { 9, 53 }, { 9, gy } } }
    elseif p == 2 then
      legs = { { { fx, 34 }, { 12, 24 }, { 6, 16 }, { 2, 8 } }, { { fx, 35 }, { 17, 22 }, { 17, 12 }, { 14, 4 } }, { { fx, 39 }, { 12, 45 }, { 9, 53 }, { 9, gy } } }
    else
      legs = { { { fx, 38 }, { 12, 36 }, { 9, 46 }, { 7, gy } }, { { fx, 39 }, { 15, 46 }, { 14, 54 }, { 14, gy } }, { { fx, 36 }, { 14, 40 }, { 18, 48 }, { 21, 54 } } }
    end
    local cols, rads = { RD, BL, YL }, { 2.4, 1.8, 1.2 }
    for i, lg in ipairs(legs) do
      S(img, Cap(lg, rads[i] + 0.8, rads[i] + 0.2), BR)
      local mid = { lg[2], lg[3] }
      local th = S(img, Cap(mid, rads[i] + 0.7, rads[i] + 0.7), cols[i])
    end
    -- 실: 예고·공격에서 두 앞발 끝 사이에 건다
    if p == 1 then curve(img, legs[1][4], legs[2][4], 6, RD.top); curve(img, legs[1][4], legs[2][4], 7, RD.mid)
    elseif p == 2 then L.line(img, legs[1][4][1], legs[1][4][2], legs[2][4][1], legs[2][4][2], RD.hi); L.line(img, legs[1][4][1], legs[1][4][2] + 1, legs[2][4][1], legs[2][4][2] + 1, RD.mid)
    elseif p == 3 then curve(img, legs[1][4], { 30, 56 }, 5, BL.mid) end
  end
end

-- ───────── 설원: 흰숨 엄니고래 ─────────
local function whale(p)
  return function(img)
    local WH, SN, TK, EY = R(236, 244, 252), R(210, 228, 246), R(44, 40, 62), R(30, 36, 60)
    local rise = ({ 0, -5, -13, 5 })[p + 1]
    local tilt = (p == 3) and 3 or 0
    -- 눈 바닥 둔덕
    local g = S(img, E(32, 62, 34, 9), SN); L.gloss(img, g, SN, 0.15, 0.1)
    -- 고래 등
    local body = S(img, E(32, 49 + rise * 0.6, 23, 12 + (p == 2 and 3 or 0)), WH); L.gloss(img, body, WH, 0.2, 0.1, true)
    for i = 0, 2 do   -- 옆구리에 층층이 쌓인 눈 등선
      curve(img, { 12 + i * 3, 45 + i * 3 + rise * 0.6 }, { 52 - i * 3, 45 + i * 3 + rise * 0.6 }, -3 - i, SN.low)
    end
    -- 엄니 둘
    local ty = 42 + rise
    S(img, Pl({ { 15, ty + 9 }, { 24, ty + 9 }, { 19 + tilt, ty - 18 - (p == 2 and 6 or 0) - (p == 1 and 4 or 0) } }), TK)
    S(img, Pl({ { 26, ty + 9 }, { 35, ty + 9 }, { 30 + tilt, ty - 14 - (p == 2 and 6 or 0) - (p == 1 and 4 or 0) } }), TK)
    L.line(img, 19, ty + 4, 19 + tilt, ty - 8, TK.hi)
    -- 눈
    local e = S(img, Cir(41, 48 + rise * 0.6, 2.2), EY); L.put(img, e, 41, 47 + floor(rise * 0.6), L.WHITE)
    if p == 3 then L.line(img, 39, 46 + rise * 0.6, 44, 50 + rise * 0.6, TK.out) end
    -- 숨구멍과 김
    local hx, hy = 47, 41 + rise * 0.6
    S(img, E(hx, hy + 1, 3.2, 1.8), EY)
    local puffs = ({ { { 47, 36 } }, { { 47, 34 }, { 49, 29 } }, { { 47, 33 }, { 50, 27 }, { 46, 22 } }, { { 47, 37 } } })[p + 1]
    for i, q in ipairs(puffs) do S(img, Cir(q[1], q[2] + rise * 0.3, 2.6 + i * 0.5), R(244, 250, 255)) end
    if p == 2 then   -- 튀는 눈덩이
      for _, q in ipairs({ { 6, 40 }, { 10, 33 }, { 55, 38 }, { 59, 30 }, { 4, 50 } }) do S(img, Cir(q[1], q[2], 2.2), SN) end
    end
  end
end

-- ───────── 코어: 여섯잎 심장 ─────────
local function heart(open)
  return function(img)
    local ST, WARM, PK = R(196, 188, 222), R(255, 190, 96), R(248, 130, 150)
    local off = open and 9 or 1
    local glowc = L.col(255, 214, 120)
    if open then   -- 후광: 반투명 고리
      for y = 0, 63 do for x = 0, 63 do
        local d = math.sqrt((x + 0.5 - 32) ^ 2 + (y + 0.5 - 32) ^ 2)
        if d < 27 and d > 14 and ((x + y) % 2 == 0) then img:drawPixel(x, y, app.pixelColor.rgba(255, 214, 120, 110)) end
      end end
    end
    -- 씨앗 심장(판 뒤)
    local sc = open and WARM or R(150, 80, 100)
    local sd = S(img, E(32, 33, 8.5, 10.5), open and PK or sc)
    S(img, Pl({ { 27, 40 }, { 37, 40 }, { 32, 49 } }), open and PK or sc)
    S(img, E(32, 30, 4, 5), open and WARM or R(240, 170, 90))
    L.gloss(img, sd, open and PK or sc, 0.2, 0.15)
    if open then for _, a in ipairs({ 0, 45, 90, 135, 180, 225, 270, 315 }) do
      local x0, y0 = 32 + math.cos(math.rad(a)) * 15, 33 + math.sin(math.rad(a)) * 15
      L.line(img, x0, y0, 32 + math.cos(math.rad(a)) * 21, 33 + math.sin(math.rad(a)) * 21, glowc)
    end end
    -- 껍질: 둥근 판 네 장(이음매 사이로 따뜻한 빛)
    local P = { { 8, 8, 31, 31 }, { 33, 8, 56, 31 }, { 8, 33, 31, 56 }, { 33, 33, 56, 56 } }
    local dirs = { { -1, -1 }, { 1, -1 }, { -1, 1 }, { 1, 1 } }
    if not open then
      for x = 31, 33 do L.line(img, x, 10, x, 54, glowc) end
      for y = 31, 33 do L.line(img, 10, y, 54, y, glowc) end
    end
    for i, q in ipairs(P) do
      local d = dirs[i]
      local sh = S(img, rr(q[1] + d[1] * off, q[2] + d[2] * off, q[3] + d[1] * off, q[4] + d[2] * off, 6), ST)
      if not open then L.gloss(img, sh, ST, 0.18, 0.18) end
      local cx, cy = (q[1] + q[3]) / 2 + d[1] * off, (q[2] + q[4]) / 2 + d[2] * off
      S(img, Cir(cx, cy, 4.2), R(176, 164, 206))   -- 돋을무늬
      L.put(img, sh, floor(cx), floor(cy), L.col(240, 232, 255))
    end
  end
end

local function gate(img)
  local ST, DK, GL = R(176, 168, 204), R(52, 40, 86), R(255, 206, 110)
  S(img, U(Rect(5, 24, 58, 62), E(31.5, 24, 26.5, 21)), ST)
  S(img, U(Rect(15, 28, 48, 62), E(31.5, 28, 16.5, 16)), DK)
  for _, q in ipairs({ { 31.5, 5 }, { 13, 12 }, { 50, 12 }, { 6, 30 }, { 57, 30 }, { 31.5, 57 } }) do S(img, Cir(q[1], q[2] > 56 and 57 or q[2], 2.4), R(196, 190, 224)) end
  local hex = {}
  for i = 0, 5 do local a = math.rad(60 * i - 90); hex[#hex + 1] = { 31.5 + math.cos(a) * 12.5, 40 + math.sin(a) * 12.5 } end
  local hx = S(img, Pl(hex), GL); L.gloss(img, hx, GL, 0.25, 0.2)
  local inner = {}
  for i = 0, 5 do local a = math.rad(60 * i - 90); inner[#inner + 1] = { 31.5 + math.cos(a) * 6, 40 + math.sin(a) * 6 } end
  S(img, Pl(inner), R(255, 244, 200))
  for i = 0, 5 do local a = math.rad(60 * i - 90); L.line(img, 31.5 + math.cos(a) * 6, 40 + math.sin(a) * 6, 31.5 + math.cos(a) * 12, 40 + math.sin(a) * 12, GL.out) end
end

sheet({ scarecrow(0), scarecrow(1), scarecrow(2), scarecrow(3) }, out .. "/scarecrow_king.png")
sheet({ spider(0), spider(1), spider(2), spider(3) }, out .. "/loom_spider.png")
sheet({ whale(0), whale(1), whale(2), whale(3) }, out .. "/frost_whale.png")
sheet({ heart(false), heart(true) }, out .. "/core_heart.png")
sheet({ gate }, out .. "/core_gate.png")
