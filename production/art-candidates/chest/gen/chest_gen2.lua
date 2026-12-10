-- 보물상자 도트 후보(디렉터 요청 2026-12-10). 레퍼런스: 어두운 보라 상자 + 지면 마법진 → 흰 섬광 → 초록 돔 → 뚜껑이 열리며 빛기둥 → 반짝임이 올라감.
-- 슬라임·씨앗꽃과 같은 젤리 결(색 있는 짙은 외곽선, 3~4단 명암, 광택). 정면만 그린다(상자는 좌우 대칭). 28px = 1m.
-- 시트: 한 줄, 칸 64px, 열 = 프레임 18개: 0~3 대기, 4~15 열림, 16~17 열린 뒤 대기. 발 밑 줄 BASE, 피벗은 아래에서 10px.
-- 실행: aseprite -b --script-param out=<폴더> --script chest_gen.lua
local out = app.params["out"]
local SIZE, FRAMES = 64, 18
local CX, BASE = 32, 54
local rgba = app.pixelColor.rgba
local function col(r, g, b, a) return rgba(r, g, b, a or 255) end

local WHITE = col(255, 255, 255)
local T = nil -- 지금 그리는 대상 이미지
local function inb(x, y) return x >= 0 and y >= 0 and x < SIZE and y < SIZE end
local function px(x, y, c) if inb(x, y) then T:drawPixel(x, y, c) end end
local function rect(x, y, w, h, c) for j = y, y + h - 1 do for i = x, x + w - 1 do px(i, j, c) end end end

-- ── 군계 테마: 재질·금속·장식·빛 색. 빛은 원래 초록 기준 값에 채널 배율(GM)을 곱해 군계 색으로 바꾼다. ──
local OUT, WOOD, METAL, INNER, GLOW, GM, DECO
local function G(r, g, b, a) return col(math.min(255, r * GM[1]), math.min(255, g * GM[2]), math.min(255, b * GM[3]), a) end
local function gm3(r, g, b) return math.min(255, r * GM[1]), math.min(255, g * GM[2]), math.min(255, b * GM[3]) end

local GREEN, LEAF, YEL, RED = col(92, 200, 80), col(56, 150, 64), col(255, 224, 90), col(220, 64, 60)
local THEMES = {
  -- 빙판: 푸른 유리 같은 두꺼운 얼음판 + 청동빛 은띠, 위로 솟은 얼음 결정과 갈라진 금
  ice = {
    out = col(18, 52, 92), inner = col(14, 40, 86), gm = { 0.6, 1.1, 1.5 },
    wood = { hi = col(214, 248, 255), top = col(150, 218, 244), mid = col(88, 170, 226), low = col(52, 112, 188) },
    metal = { hi = col(255, 255, 255), mid = col(176, 202, 226), low = col(110, 138, 176) },
    deco = function(cx, x0, x1, top, yTop, lidBottom)
      local CR, CRL = col(236, 252, 255), col(130, 200, 240)
      if yTop then
        for i, h in ipairs({ 5, 8, 4 }) do local bx = x0 + 3 + (i - 1) * 6; for y = 1, h do px(bx, yTop - y, y == h and WHITE or CR); px(bx + 1, yTop - y + 1, CRL) end end
      end
      for y = top + 2, top + 9 do px(x0 + 5 + (y % 3), y, CRL) end
      for _, p in ipairs({ { x0 - 2, BASE }, { x1 + 2, BASE } }) do px(p[1], p[2], CR); px(p[1], p[2] - 1, CRL); px(p[1] + (p[1] < cx and -1 or 1), p[2], CRL) end
    end,
  },
  -- 화산: 검은 현무암 + 식은 쇳물 틈, 붉은 철띠, 뚜껑 위 불씨
  volcano = {
    out = col(20, 10, 12), inner = col(40, 12, 8), gm = { 2.0, 0.75, 0.22 },
    wood = { hi = col(122, 112, 118), top = col(78, 70, 78), mid = col(52, 46, 54), low = col(32, 28, 34) },
    metal = { hi = col(255, 200, 110), mid = col(232, 108, 44), low = col(150, 50, 28) },
    deco = function(cx, x0, x1, top, yTop, lidBottom)
      local EM, EMH = col(255, 120, 40), col(255, 214, 90)
      for _, p in ipairs({ { x0 + 3, top + 4 }, { x0 + 4, top + 5 }, { x0 + 5, top + 6 }, { x1 - 5, top + 8 }, { x1 - 6, top + 9 }, { x1 - 4, top + 7 } }) do px(p[1], p[2], EM) end
      px(x0 + 4, top + 5, EMH)
      if yTop then
        px(x0 + 4, yTop - 2, EM); px(x0 + 4, yTop - 3, EMH); px(x1 - 5, yTop - 1, EM); px(x1 - 5, yTop - 4, EMH); px(cx, yTop - 3, EM)
      end
      for _, p in ipairs({ { x0 - 1, BASE }, { x1 + 1, BASE } }) do px(p[1], p[2], col(70, 62, 72)); px(p[1] + 1, p[2], EM) end
    end,
  },
  -- 호수: 물에 젖어 푸르게 변한 말뚝 판자 + 청동 띠, 늘어진 그물과 조개
  lake = {
    out = col(14, 46, 56), inner = col(12, 52, 62), gm = { 0.45, 1.0, 1.2 },
    wood = { hi = col(150, 206, 196), top = col(100, 162, 156), mid = col(66, 118, 120), low = col(42, 78, 88) },
    metal = { hi = col(236, 222, 160), mid = col(190, 162, 96), low = col(120, 98, 62) },
    deco = function(cx, x0, x1, top, yTop, lidBottom)
      local NET, SH = col(222, 214, 176), col(250, 232, 220)
      for x = x0 + 1, x1 - 1, 3 do for y = top + 2, top + 10, 3 do px(x, y, NET); px(x + 1, y + 1, NET) end end
      if yTop then
        rect(x0 + 2, yTop - 1, 6, 2, NET); px(x1 - 5, yTop - 1, SH); px(x1 - 4, yTop - 2, SH); px(x1 - 3, yTop - 1, SH); px(x1 - 4, yTop, col(230, 150, 170))
      end
      for _, p in ipairs({ { x0 - 1, BASE }, { x1 + 1, BASE } }) do px(p[1], p[2], SH); px(p[1] + 1, p[2] - 1, col(86, 150, 170)) end
    end,
  },
  -- 사막: 모래빛 바랜 판자 + 황동 띠, 뚜껑에 덮인 모래와 접힌 천 조각
  desert = {
    out = col(72, 44, 20), inner = col(84, 50, 24), gm = { 1.9, 1.25, 0.5 },
    wood = { hi = col(252, 230, 170), top = col(232, 198, 128), mid = col(206, 164, 96), low = col(152, 112, 64) },
    metal = { hi = col(255, 250, 190), mid = col(236, 200, 90), low = col(176, 132, 50) },
    deco = function(cx, x0, x1, top, yTop, lidBottom)
      local SD, SDL, CL = col(246, 220, 150), col(212, 172, 100), col(214, 84, 70)
      if yTop then
        rect(x0 + 1, yTop - 1, 10, 2, SD); rect(x0 + 3, yTop - 2, 5, 1, SD); px(x0 + 4, yTop, SDL)
        rect(x1 - 8, yTop - 1, 7, 2, CL); px(x1 - 6, yTop - 2, CL); px(x1 - 2, yTop, col(250, 232, 190))
      end
      for y = top + 3, top + 12, 4 do for x = x0 + 2, x1 - 2, 5 do px(x, y, SDL) end end
      for _, p in ipairs({ { x0 - 1, BASE }, { x1 + 1, BASE } }) do px(p[1], p[2], SD); px(p[1] - 1, p[2], SDL); px(p[1] + 1, p[2], SD); px(p[1], p[2] - 1, SDL) end
    end,
  },
  -- 수정 지대: 보랏빛 수정 판 + 은띠, 뚜껑과 옆에 솟은 수정 조각
  crystal = {
    out = col(48, 24, 86), inner = col(56, 26, 100), gm = { 1.5, 0.6, 1.7 },
    wood = { hi = col(246, 226, 255), top = col(210, 170, 244), mid = col(160, 112, 214), low = col(104, 68, 162) },
    metal = { hi = col(255, 255, 255), mid = col(204, 206, 232), low = col(138, 142, 186) },
    deco = function(cx, x0, x1, top, yTop, lidBottom)
      local C1, C2 = col(248, 214, 255), col(190, 130, 240)
      local function shard(bx, by, h) for y = 0, h - 1 do local w = (y < h - 2) and 1 or 0; for x = -w, w do px(bx + x, by - y, y > h * 0.5 and C1 or C2) end end px(bx, by - h, WHITE) end
      if yTop then shard(x0 + 4, yTop, 6); shard(x1 - 5, yTop, 4) end
      shard(x0 - 3, BASE, 6); shard(x1 + 3, BASE, 5); shard(x1 + 5, BASE, 3)
      for y = top + 3, top + 11 do px(x0 + 3 + (y % 2), y, C1) end
    end,
  },
  -- 버섯 숲: 이끼 낀 자주빛 나무 + 포자 얼룩, 뚜껑 위 붉은 점박이 갓과 작은 버섯
  mushroom = {
    out = col(46, 20, 44), inner = col(54, 24, 52), gm = { 1.25, 0.6, 1.5 },
    wood = { hi = col(214, 160, 190), top = col(168, 108, 150), mid = col(124, 72, 112), low = col(82, 44, 78) },
    metal = { hi = col(255, 236, 200), mid = col(226, 188, 130), low = col(160, 120, 80) },
    deco = function(cx, x0, x1, top, yTop, lidBottom)
      local CAP, DOT, STEM = col(226, 70, 96), col(255, 240, 230), col(244, 226, 204)
      if yTop then
        rect(x0 + 3, yTop - 3, 7, 3, CAP); rect(x0 + 4, yTop - 4, 5, 1, CAP); px(x0 + 5, yTop - 2, DOT); px(x0 + 8, yTop - 3, DOT); px(x0 + 6, yTop, STEM); px(x0 + 6, yTop + 1, col(150, 120, 110))
        rect(x1 - 6, yTop - 2, 4, 2, col(120, 200, 230)); px(x1 - 5, yTop - 1, DOT); px(x1 - 5, yTop, STEM)
      end
      for y = top + 3, top + 12, 4 do px(x0 + 2, y, col(120, 200, 230)); px(x1 - 3, y + 1, col(230, 120, 190)) end
      for _, p in ipairs({ { x0 - 2, BASE }, { x1 + 2, BASE } }) do rect(p[1] - 1, p[2] - 2, 3, 2, CAP); px(p[1], p[2] - 2, DOT); px(p[1], p[2], STEM) end
    end,
  },
}
local ORDER = { "ice", "volcano", "lake", "desert", "crystal", "mushroom" }
local function setTheme(t)
  OUT, INNER, WOOD, METAL, GM, DECO = t.out, t.inner, t.wood, t.metal, t.gm, t.deco
  GLOW = { gm3(110, 255, 160) }
end

local function empty(x, y) return inb(x, y) and app.pixelColor.rgbaA(T:getPixel(x, y)) == 0 end
local function soft(x, y, r, g, b, a) if empty(x, y) then T:drawPixel(x, y, col(r, g, b, a)) end end
local function over(x, y, r, g, b, a)
  if not inb(x, y) then return end
  local e = T:getPixel(x, y)
  local ea = app.pixelColor.rgbaA(e) / 255
  local na = a / 255
  local oa = na + ea * (1 - na)
  if oa <= 0 then return end
  local function mix(n, ev) return (n * na + ev * ea * (1 - na)) / oa end
  T:drawPixel(x, y, col(mix(r, app.pixelColor.rgbaR(e)), mix(g, app.pixelColor.rgbaG(e)), mix(b, app.pixelColor.rgbaB(e)), oa * 255))
end
local function lerp(a, b, t) return a + (b - a) * t end

-- 상자 몸통과 뚜껑. lid 0 = 닫힘 … 1 = 활짝, gemK = 자물쇠 보석 밝기, glowK = 틈에서 새는 빛 세기
local function drawChest(shake, lid, gemK, glowK)
  local cx = CX + shake
  local x0, x1 = cx - 13, cx + 12
  local top = 42
  local gap = math.floor(lid * 6 + 0.5)

  -- 몸통
  rect(x0 - 1, top - 1, 28, BASE - top + 2, OUT)
  for y = top, BASE - 1 do
    local t = (y - top) / (BASE - 1 - top)
    local c = t < 0.22 and WOOD.top or (t < 0.7 and WOOD.mid or WOOD.low)
    rect(x0, y, 26, 1, c)
  end
  rect(x0, top + 5, 26, 1, WOOD.low)
  rect(x0, top + 9, 26, 1, WOOD.low)
  rect(x0, top, 26, 1, WOOD.hi)
  for _, bx in ipairs({ cx - 9, cx + 6 }) do
    rect(bx, top, 3, BASE - top, METAL.mid)
    rect(bx, top, 1, BASE - top, METAL.hi)
    rect(bx + 2, top, 1, BASE - top, METAL.low)
    px(bx + 1, top + 3, METAL.hi); px(bx + 1, BASE - 3, METAL.hi)
  end

  -- 열린 틈의 빛
  local lidBottom = top - 1 - gap
  if gap > 0 then
    local k = 0.55 + 0.45 * glowK
    local r, g, b = lerp(60, 200, k), lerp(200, 255, k), lerp(110, 210, k)
    for y = lidBottom + 1, top - 2 do
      local t = (y - lidBottom - 1) / math.max(1, gap - 1)
      local fade = 1 - 0.35 * t
      rect(x0, y, 26, 1, G(r * fade, g * (0.9 + 0.1 * fade), b * fade))
    end
    rect(x0, top - 1, 26, 1, G(lerp(40, 150, k), lerp(150, 255, k), lerp(90, 180, k)))
    rect(x0 - 1, lidBottom + 1, 1, gap, OUT); rect(x1 + 1, lidBottom + 1, 1, gap, OUT)
  end

  -- 뚜껑
  local lidTopY = nil
  if lid < 0.5 then
    local hl = 7 - math.floor(lid * 6 + 0.5)
    local yTop = lidBottom - hl
    lidTopY = yTop
    rect(x0 - 1, yTop, 28, hl + 1, OUT)
    px(x0 - 1, yTop, 0); px(x1 + 1, yTop, 0)
    for r = 0, hl - 1 do
      local c = r == 0 and WOOD.hi or (r < 3 and WOOD.top or (r < hl - 1 and WOOD.mid or WOOD.low))
      local inset = r == 0 and 1 or 0
      rect(x0 + inset, yTop + 1 + r, 26 - inset * 2, 1, c)
    end
    for _, bx in ipairs({ cx - 9, cx + 6 }) do
      rect(bx, yTop + 1, 3, hl, METAL.mid); rect(bx, yTop + 1, 1, hl, METAL.hi); rect(bx + 2, yTop + 1, 1, hl, METAL.low)
    end
    -- 젤리 광택: 위쪽 왼쪽 흰 점들
    rect(x0 + 3, yTop + 2, 4, 1, WHITE); px(x0 + 3, yTop + 3, WHITE); px(x1 - 3, yTop + 2, WHITE)
  else
    -- 뒤로 젖혀진 뚜껑의 안쪽 면이 몸통 뒤로 솟아 보인다.
    local yTop = lidBottom - 9
    rect(x0, yTop, 26, 10, OUT)
    rect(x0 + 1, yTop + 1, 24, 8, INNER)
    rect(x0 + 1, yTop + 1, 24, 1, WOOD.low)
    for _, bx in ipairs({ cx - 8, cx + 6 }) do rect(bx, yTop + 1, 2, 8, WOOD.mid) end
    rect(x0 + 1, yTop + 8, 24, 1, G(70, 210, 120)) -- 안쪽에 번지는 빛
  end

  -- 자물쇠(뚜껑이 올라가도 몸통 쪽 절반은 남는다)
  local gy = (lid < 0.5) and (lidBottom - 2) or (top)
  rect(cx - 3, gy, 6, 6, OUT)
  rect(cx - 2, gy + 1, 4, 4, METAL.mid); rect(cx - 2, gy + 1, 4, 1, METAL.hi)
  rect(cx - 1, gy + 2, 2, 2, G(lerp(30, 150, gemK), lerp(120, 255, gemK), lerp(70, 190, gemK)))
  if DECO then DECO(cx, x0, x1, top, lidTopY, lidBottom) end
end

local function whiten()
  for it in T:pixels() do
    local v = it()
    if app.pixelColor.rgbaA(v) > 0 then it(v == OUT and col(220, 214, 240) or WHITE) end
  end
end

-- 지면 마법진: 점선 타원 두 겹
local function ring(k)
  if k <= 0 then return end
  local rx = 8 + 18 * k
  local ry = rx * 0.24
  for a = 0, 359, 2 do
    local x = math.floor(CX + math.cos(math.rad(a)) * rx + 0.5)
    local y = math.floor(BASE + 1 + math.sin(math.rad(a)) * ry + 0.5)
    if (a // 2) % 2 == 0 then soft(x, y, GLOW[1], GLOW[2], GLOW[3], 255) end
    local x2 = math.floor(CX + math.cos(math.rad(a)) * rx * 0.62 + 0.5)
    local y2 = math.floor(BASE + 1 + math.sin(math.rad(a)) * ry * 0.62 + 0.5)
    if (a // 2) % 3 == 0 then soft(x2, y2, GLOW[1], GLOW[2], GLOW[3], 170) end
  end
end

-- 초록 돔: 계단식으로 옅어지는 반투명 원
local function dome(radius)
  if radius <= 0 then return end
  local cy = 40
  local alphas = { 22, 40, 62, 90 }
  for y = cy - radius, cy + radius do
    for x = CX - radius, CX + radius do
      local d = math.sqrt((x - CX) ^ 2 + ((y - cy) * 1.1) ^ 2) / radius
      if d <= 1 then
        local band = math.min(4, math.floor((1 - d) * 4) + 1)
        local dr, dg, db = gm3(100, 255, 150)
        soft(x, y, dr, dg, db, alphas[band])
      end
    end
  end
end

-- 빛기둥: 뚜껑 틈에서 위로, 올라갈수록 가늘고 옅어진다
local function beam(height, lid)
  if height <= 0 then return end
  local base = 42 - 1 - math.floor(lid * 6 + 0.5)
  for h = 0, height - 1 do
    local k = h / height
    local half = math.floor(lerp(11, 4, k))
    local a = math.floor(lerp(230, 0, k) / 40) * 40 + 40
    for x = CX - half, CX + half do
      local edge = math.abs(x - CX) / (half + 1)
      local aa = math.max(0, a - math.floor(edge * 3) * 40)
      if aa > 0 then local br, bg, bb = gm3(150, 255, 190); over(x, base - h, br, bg, bb, aa) end
    end
    over(CX, base - h, 235, 255, 245, math.floor(lerp(255, 60, k)))
    over(CX - 1, base - h, 235, 255, 245, math.floor(lerp(220, 40, k)))
  end
end

local SPARKS = {
  { -9, 0.9 }, { -4, 1.3 }, { 2, 1.0 }, { 7, 1.5 }, { 11, 1.1 }, { -12, 0.7 }, { 4, 1.7 }, { -7, 1.9 }, { 0, 1.2 }, { 9, 0.8 },
}
local function sparks(st, startY)
  if st <= 0 then return end
  for i, s in ipairs(SPARKS) do
    local life = st * s[2] - (i % 3) * 0.12
    if life > 0 and life < 1.5 then
      local x = math.floor(CX + s[1] * (1 + life * 0.7) + math.sin(life * 6 + i) * 1.5 + 0.5)
      local y = math.floor(startY - life * (14 + (i % 4) * 5))
      local c = (i % 3 == 0) and WHITE or G(170, 255, 200)
      px(x, y, c)
      if i % 3 == 0 and life < 1.0 then px(x - 1, y, c); px(x + 1, y, c); px(x, y - 1, c); px(x, y + 1, c) end
    end
  end
end

-- 대기용 반짝임: 뚜껑 위를 지나가는 흰 점
local function glint(i)
  local gx = 32 - 10 + i * 7
  local gy = 36
  px(gx, gy, WHITE); px(gx - 1, gy + 1, col(255, 255, 255, 200)); px(gx + 1, gy + 1, col(255, 255, 255, 200))
  px(gx, gy - 1, col(255, 255, 255, 200)); px(gx, gy + 2, col(255, 255, 255, 200))
end

-- 프레임 표: shake, lid, gem, glow, flash, ring, dome, beam, spark
local F = {}
for i = 0, 3 do F[i] = { shake = 0, lid = 0, gem = ({ 0.3, 0.6, 0.3, 0.0 })[i + 1], glint = i } end
F[4]  = { shake = -1, lid = 0,    gem = 1, ring = 0.0 }
F[5]  = { shake = 1,  lid = 0,    gem = 1, ring = 0.35 }
F[6]  = { shake = -1, lid = 0,    gem = 1, ring = 0.6,  dome = 8 }
F[7]  = { shake = 0,  lid = 0,    gem = 1, ring = 0.8,  dome = 14, flash = true }
F[8]  = { shake = 0,  lid = 0.25, gem = 1, glow = 0.6,  ring = 1,   dome = 18, beam = 6 }
F[9]  = { shake = 0,  lid = 0.5,  gem = 1, glow = 0.9,  ring = 1,   dome = 22, beam = 14, spark = 0.15 }
F[10] = { shake = 0,  lid = 0.8,  gem = 1, glow = 1,    ring = 1,   dome = 24, beam = 24, spark = 0.3 }
F[11] = { shake = 0,  lid = 1,    gem = 1, glow = 1,    ring = 1,   dome = 24, beam = 30, spark = 0.45 }
F[12] = { shake = 0,  lid = 1,    gem = 1, glow = 0.9,  ring = 1,   dome = 20, beam = 24, spark = 0.65 }
F[13] = { shake = 0,  lid = 1,    gem = 0.8, glow = 0.8, ring = 0.9, dome = 16, beam = 14, spark = 0.85 }
F[14] = { shake = 0,  lid = 1,    gem = 0.6, glow = 0.6, ring = 0.7, dome = 10, beam = 6,  spark = 1.05 }
F[15] = { shake = 0,  lid = 1,    gem = 0.5, glow = 0.5, ring = 0.4, spark = 1.25 }
F[16] = { shake = 0,  lid = 1,    gem = 0.4, glow = 0.3, spark = 1.4 }
F[17] = { shake = 0,  lid = 1,    gem = 0.7, glow = 0.6, spark = 0.9 }

local function buildSheet()
local sheet = Image(SIZE * FRAMES, SIZE, ColorMode.RGB)
for i = 0, FRAMES - 1 do
  local f = F[i]
  local frame = Image(SIZE, SIZE, ColorMode.RGB)
  T = frame
  dome(f.dome or 0)
  ring(f.ring or 0)

  local chest = Image(SIZE, SIZE, ColorMode.RGB)
  T = chest
  drawChest(f.shake, f.lid, f.gem, f.glow or 0)
  if f.flash then whiten() end
  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    local v = chest:getPixel(x, y)
    if app.pixelColor.rgbaA(v) > 0 then frame:drawPixel(x, y, v) end
  end end

  T = frame
  beam(f.beam or 0, f.lid)
  if f.glint then glint(f.glint) end
  sparks(f.spark or 0, 40)

  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    sheet:drawPixel(i * SIZE + x, y, frame:getPixel(x, y))
  end end
end
return sheet
end

-- 군계마다 <out>/<군계>/chest_sheet.png 와 미리보기 한 장(대기·섬광·열림·열린 뒤 프레임을 군계별로 한 줄씩)을 저장한다.
local PICK = { 0, 7, 9, 11, 16 }
local prev = Image(SIZE * #PICK, SIZE * #ORDER, ColorMode.RGB)
for r, name in ipairs(ORDER) do
  setTheme(THEMES[name])
  local sheet = buildSheet()
  sheet:saveAs(out .. "/" .. name .. "/chest_sheet.png")
  for c, f in ipairs(PICK) do
    prev:drawImage(Image(sheet, Rectangle(f * SIZE, 0, SIZE, SIZE)), Point((c - 1) * SIZE, (r - 1) * SIZE))
  end
end
prev:saveAs(out .. "/preview-biomes.png")
