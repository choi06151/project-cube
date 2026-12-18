-- Ashen Manifestation 후보 01 생성기. PROVISIONAL(확정 아님): 모든 팔레트·좌표는 시안 비교 뒤 디렉터가 채택한다.
-- 실행: aseprite -b --script-param out=<폴더> --script ashen.lua
local OUT = app.params["out"] or "."
local W, H = 56, 56

local function hex(s)
  return app.pixelColor.rgba(tonumber(s:sub(1, 2), 16), tonumber(s:sub(3, 4), 16), tonumber(s:sub(5, 6), 16), 255)
end

-- 공통 팔레트 후보 (본체·무기·코어가 어두운 램프를 공유한다)
local PAL = {
  ramp = { "17131f", "241e33", "352d4b", "4d4468", "6a6089", "8d84ae" }, -- 0 외곽선 … 5 최밝음
  eyeW = "f4f0ff", eyeV = "b8a6ff",
  metalL = "b4aed0", metalH = "ddd8ee",
  gT = { "86dd74", "55b05c", "2f7646" }, -- 코어 윗면(초록): 밝음/기본/어두움
  oL = { "f2a84c", "c97732", "8c4a27" }, -- 왼면(주황)
  bR = { "6fa3f4", "4875cc", "2d4a8c" }, -- 오른면(파랑)
}
local R = {}
for i, h in ipairs(PAL.ramp) do R[i - 1] = hex(h) end
local C_EYEW, C_EYEV = hex(PAL.eyeW), hex(PAL.eyeV)
local C_METL, C_METH = hex(PAL.metalL), hex(PAL.metalH)

-- ---------- 도형 도구 ----------
local function newGrid(w, h)
  local g = {}
  for y = 0, h - 1 do g[y] = {} end
  return g
end

local function inPoly(poly, px, py)
  local inside = false
  local j = #poly
  for i = 1, #poly do
    local xi, yi, xj, yj = poly[i][1], poly[i][2], poly[j][1], poly[j][2]
    if (yi > py) ~= (yj > py) and px < (xj - xi) * (py - yi) / (yj - yi) + xi then inside = not inside end
    j = i
  end
  return inside
end

local function fillPoly(g, poly, tone, w, h)
  for y = 0, h - 1 do
    for x = 0, w - 1 do
      if inPoly(poly, x + 0.5, y + 0.5) then g[y][x] = tone end
    end
  end
end

local function line(g, x0, y0, x1, y1, tone, onlyInside)
  local dx, dy = math.abs(x1 - x0), math.abs(y1 - y0)
  local sx, sy = x0 < x1 and 1 or -1, y0 < y1 and 1 or -1
  local err = dx - dy
  while true do
    if g[y0] and (not onlyInside or g[y0][x0] ~= nil) then g[y0][x0] = tone end
    if x0 == x1 and y0 == y1 then break end
    local e2 = 2 * err
    if e2 > -dy then err = err - dy; x0 = x0 + sx end
    if e2 < dx then err = err + dx; y0 = y0 + sy end
  end
end

-- 빛은 오른쪽 위. 가장자리 1px 림은 한 단계 밝게, 반대쪽(왼쪽·아래) 1px는 한 단계 어둡게.
local function autoShade(g, w, h, lo, hi)
  local src = {}
  for y = 0, h - 1 do src[y] = {}; for x = 0, w - 1 do src[y][x] = g[y][x] end end
  local function empty(x, y) return x < 0 or y < 0 or x >= w or y >= h or src[y][x] == nil end
  for y = 0, h - 1 do
    for x = 0, w - 1 do
      local t = src[y][x]
      if t ~= nil and t >= lo and t <= hi then
        if empty(x, y - 1) or empty(x + 1, y) or empty(x + 1, y - 1) then
          g[y][x] = math.min(5, t + 1)
        elseif empty(x - 1, y) or empty(x, y + 1) then
          g[y][x] = math.max(1, t - 1)
        end
      end
    end
  end
end

local function outline(g, w, h, tone)
  local add = {}
  for y = 0, h - 1 do
    for x = 0, w - 1 do
      if g[y][x] == nil then
        local near = (y > 0 and g[y - 1][x] ~= nil) or (y < h - 1 and g[y + 1][x] ~= nil)
          or (x > 0 and g[y][x - 1] ~= nil) or (x < w - 1 and g[y][x + 1] ~= nil)
        if near then add[#add + 1] = { x, y } end
      end
    end
  end
  for _, p in ipairs(add) do g[p[2]][p[1]] = tone end
end

local function toImage(g, w, h, colorOf)
  local img = Image(w, h, ColorMode.RGB)
  img:clear(app.pixelColor.rgba(0, 0, 0, 0))
  for y = 0, h - 1 do
    for x = 0, w - 1 do
      local t = g[y][x]
      if t ~= nil then img:putPixel(x, y, colorOf(t)) end
    end
  end
  return img
end

-- ---------- 본체 (56x56, 오른쪽을 본다) ----------
local body = newGrid(W, H)

-- 망토 뒤쪽으로 흐르는 찢긴 천 (왼쪽)
fillPoly(body, { { 23, 29 }, { 15, 28 }, { 7, 31 }, { 12, 34 }, { 4, 38 }, { 11, 40 }, { 6, 46 }, { 15, 44 }, { 12, 49 }, { 22, 45 } }, 2, W, H)
-- 망토 본체 (좁게, 밑단은 갈라진 톱니)
fillPoly(body, { { 25, 26 }, { 36, 26 }, { 39, 34 }, { 41, 45 }, { 37, 43 }, { 35, 49 }, { 31, 44 }, { 28, 49 }, { 24, 44 }, { 20, 48 }, { 20, 41 }, { 22, 33 } }, 3, W, H)
-- 두 발
fillPoly(body, { { 25, 45 }, { 30, 45 }, { 30, 50 }, { 24, 50 } }, 2, W, H)
fillPoly(body, { { 32, 44 }, { 37, 44 }, { 38, 50 }, { 32, 50 } }, 3, W, H)
-- 목 둘레 천
fillPoly(body, { { 24, 22 }, { 37, 21 }, { 41, 26 }, { 35, 30 }, { 24, 29 }, { 21, 25 } }, 4, W, H)
-- 후드 (뒤로 휘날리는 불꽃 뿔 3개 + 머리)
fillPoly(body, { { 34, 8 }, { 38, 11 }, { 40, 16 }, { 39, 21 }, { 35, 24 }, { 28, 24 }, { 23, 22 }, { 19, 20 }, { 7, 21 }, { 17, 16 }, { 4, 11 }, { 21, 12 }, { 13, 6 }, { 26, 8 } }, 3, W, H)

autoShade(body, W, H, 2, 4)

-- 얼굴 안쪽(그림자) — 후드 안은 가장 어둡다
fillPoly(body, { { 29, 12 }, { 38, 12 }, { 39, 18 }, { 37, 22 }, { 30, 22 }, { 28, 17 } }, 1, W, H)
-- 접힌 주름(손으로)
line(body, 28, 31, 27, 44, 2, true)
line(body, 33, 31, 34, 43, 2, true)
line(body, 21, 32, 11, 41, 1, true)
line(body, 23, 33, 17, 47, 1, true)
line(body, 12, 15, 24, 19, 2, true)
line(body, 20, 11, 27, 14, 2, true)

outline(body, W, H, 0)

-- 눈: 흰 슬릿 + 보라 번짐 (외곽선보다 위)
local eyes = { { 36, 14, "W" }, { 37, 14, "W" }, { 36, 15, "W" }, { 37, 15, "W" }, { 36, 16, "W" }, { 37, 16, "W" }, { 35, 14, "V" }, { 38, 14, "V" }, { 35, 15, "V" }, { 38, 15, "V" }, { 35, 16, "V" }, { 38, 16, "V" }, { 36, 13, "V" }, { 37, 13, "V" }, { 36, 17, "V" }, { 37, 17, "V" } }
local bodyImg = toImage(body, W, H, function(t) return R[t] end)
for _, e in ipairs(eyes) do bodyImg:putPixel(e[1], e[2], e[3] == "W" and C_EYEW or C_EYEV) end

-- ---------- 접지 그림자 (별도 레이어) ----------
local shadow = newGrid(W, H)
fillPoly(shadow, { { 12, 52 }, { 30, 50.5 }, { 48, 52 }, { 30, 55 } }, 1, W, H)
local shadowImg = toImage(shadow, W, H, function(t) return R[1] end)

-- ---------- 삼면 코어 (16x16) ----------
local CW = 16
local core = newGrid(CW, CW)
fillPoly(core, { { 8, 1 }, { 14, 4 }, { 8, 7 }, { 2, 4 } }, "gT", CW, CW)
fillPoly(core, { { 2, 4 }, { 8, 7 }, { 8, 14 }, { 2, 11 } }, "oL", CW, CW)
fillPoly(core, { { 14, 4 }, { 8, 7 }, { 8, 14 }, { 14, 11 } }, "bR", CW, CW)
-- 면 안쪽 명암: 위쪽 가장자리는 밝게, 아래쪽은 어둡게
local coreImg = Image(CW, CW, ColorMode.RGB)
coreImg:clear(app.pixelColor.rgba(0, 0, 0, 0))
local function faceColor(name, lvl) return hex(PAL[name][lvl]) end
for y = 0, CW - 1 do
  for x = 0, CW - 1 do
    local f = core[y][x]
    if f then
      local lvl = 2
      local up = (y > 0 and core[y - 1][x] ~= f)
      local dn = (y < CW - 1 and core[y + 1][x] ~= f)
      if up then lvl = 1 elseif dn then lvl = 3 end
      coreImg:putPixel(x, y, faceColor(f, lvl))
    end
  end
end
-- 외곽선
do
  local g2 = newGrid(CW, CW)
  for y = 0, CW - 1 do for x = 0, CW - 1 do if core[y][x] then g2[y][x] = 1 end end end
  for y = 0, CW - 1 do
    for x = 0, CW - 1 do
      if not g2[y][x] then
        local n = (y > 0 and g2[y - 1][x]) or (y < CW - 1 and g2[y + 1][x]) or (x > 0 and g2[y][x - 1]) or (x < CW - 1 and g2[y][x + 1])
        if n then coreImg:putPixel(x, y, R[0]) end
      end
    end
  end
  -- 세 면이 만나는 안쪽 모서리 선
  for y = 4, 13 do coreImg:putPixel(8, y, R[1]) end
  for i = 0, 5 do coreImg:putPixel(2 + i, 4 + math.floor(i / 2), R[1]); coreImg:putPixel(14 - i, 4 + math.floor(i / 2), R[1]) end
end

-- ---------- 부유 대도 (56x56, 오른쪽 위로 기울어짐) ----------
local sword = newGrid(W, H)
local ang = math.rad(8)
local function rot(px, py) -- 중심(28,28) 기준 회전
  local dx, dy = px - 28, py - 28
  return { 28 + dx * math.cos(ang) - dy * math.sin(ang), 28 + dx * math.sin(ang) + dy * math.cos(ang) }
end
local function P(pts) local o = {} for i, p in ipairs(pts) do o[i] = rot(p[1], p[2]) end return o end
-- 칼날(왼쪽 밝은 면 / 오른쪽 어두운 면), 끝은 뾰족
fillPoly(sword, P({ { 28, 3 }, { 31.5, 11 }, { 31.5, 37 }, { 28, 38 } }), 5, W, H) -- 오른쪽 면
fillPoly(sword, P({ { 28, 3 }, { 28, 38 }, { 24.5, 37 }, { 24.5, 11 } }), 4, W, H) -- 왼쪽 면
fillPoly(sword, P({ { 28, 10 }, { 29.2, 12 }, { 29.2, 35 }, { 28, 36 } }), 3, W, H) -- 중앙 홈(피)
-- 가드
fillPoly(sword, P({ { 23, 38 }, { 33, 38 }, { 34, 41 }, { 22, 41 } }), 3, W, H)
fillPoly(sword, P({ { 26, 41 }, { 30, 41 }, { 30, 49 }, { 26, 49 } }), 2, W, H) -- 손잡이
fillPoly(sword, P({ { 25, 49 }, { 31, 49 }, { 31, 52 }, { 25, 52 } }), 3, W, H) -- 폼멜
autoShade(sword, W, H, 2, 4)
outline(sword, W, H, 0)
local swordImg = toImage(sword, W, H, function(t) return R[t] end)
-- 칼날 중심선 하이라이트(금속 강조색, 무기 전용)
do
  local a = rot(26.2, 9); local b = rot(26.2, 35)
  local g3 = newGrid(W, H)
  line(g3, math.floor(a[1] + .5), math.floor(a[2] + .5), math.floor(b[1] + .5), math.floor(b[2] + .5), 1, false)
  for y = 0, H - 1 do for x = 0, W - 1 do
    if g3[y][x] and sword[y][x] ~= nil and sword[y][x] >= 4 then swordImg:putPixel(x, y, C_METL) end
  end end
  local t = rot(28, 5)
  local tx, ty = math.floor(t[1] + .5), math.floor(t[2] + .5)
  if sword[ty][tx] ~= nil then swordImg:putPixel(tx, ty, C_METH) end
end

-- ---------- 저장 ----------
local function save(img, name) img:saveAs(OUT .. "/" .. name) end
save(bodyImg, "body.png")
save(shadowImg, "shadow.png")
save(coreImg, "core.png")
save(swordImg, "sword.png")

-- 정수 배율 확대 (최근접)
local function scaled(img, k)
  local o = Image(img.width * k, img.height * k, ColorMode.RGB)
  o:clear(app.pixelColor.rgba(0, 0, 0, 0))
  for y = 0, img.height - 1 do for x = 0, img.width - 1 do
    local c = img:getPixel(x, y)
    if app.pixelColor.rgbaA(c) > 0 then
      for dy = 0, k - 1 do for dx = 0, k - 1 do o:putPixel(x * k + dx, y * k + dy, c) end end
    end
  end end
  return o
end

-- 합성: 본체 56x56 위에 코어(어깨 뒤)와 대도(오른쪽)를 얹는다
local comp = Image(W, H, ColorMode.RGB)
comp:clear(app.pixelColor.rgba(0, 0, 0, 0))
comp:drawImage(shadowImg, Point(0, 0))
comp:drawImage(bodyImg, Point(0, 0))
comp:drawImage(coreImg, Point(3, 8))
comp:drawImage(swordImg, Point(15, 0))
save(comp, "composite.png")

local function onBg(img, k, bg)
  local s = scaled(img, k)
  local o = Image(s.width, s.height, ColorMode.RGB)
  o:clear(hex(bg))
  o:drawImage(s, Point(0, 0))
  return o
end
save(onBg(comp, 8, "1c1830"), "composite-x8.png")
save(onBg(bodyImg, 8, "1c1830"), "body-x8.png")
save(onBg(swordImg, 8, "1c1830"), "sword-x8.png")
save(onBg(coreImg, 16, "1c1830"), "core-x16.png")

-- .aseprite (레이어 분리)
local spr = Sprite(W, H, ColorMode.RGB)
spr.layers[1].name = "shadow"
spr:newCel(spr.layers[1], 1, shadowImg, Point(0, 0))
local lb = spr:newLayer(); lb.name = "body"; spr:newCel(lb, 1, bodyImg, Point(0, 0))
local lc = spr:newLayer(); lc.name = "core"; spr:newCel(lc, 1, coreImg, Point(3, 8))
local ls = spr:newLayer(); ls.name = "sword"; spr:newCel(ls, 1, swordImg, Point(15, 0))
spr:saveAs(OUT .. "/player-ashen-01.aseprite")
print("ok")
