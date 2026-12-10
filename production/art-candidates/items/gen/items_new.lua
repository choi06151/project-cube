-- 003 산양의 마디뼈 / 013 제비꼬리 매듭 / 020 종이 풍차 / 021 화살고슴 밤송이 후보 (각 A, B).
-- 외형은 도감 "외관 프롬프트" 칸만 그린다. 효과(밀려남, 투척 궤적, 바람, 파편)는 그리지 않는다.
-- 실행: aseprite -b --script-param gen=<gen 폴더> --script-param out=<폴더> --script items_new.lua
local gen = app.params["gen"]
local out = app.params["out"]
local L = dofile(gen .. "/lib.lua")
local P = L.pal
local items = {}

-- ───────── 003 산양의 마디뼈: 앞면만 반질반질한 두꺼운 관절뼈, 이마처럼 넓은 끝 ─────────
do
  local BONE = P({ 78, 52, 40 }, { 168, 132, 100 }, { 218, 192, 154 }, { 242, 226, 192 }, { 255, 249, 228 })
  local function speck(img, info, pts)   -- 뒷면(거친 쪽)의 마모 점
    for _, p in ipairs(pts) do L.put(img, info, p[1], p[2], BONE.low) end
  end
  local function bone(variant)
    local img = L.newImage()
    local big, small, shaft, bumps
    -- 양 끝이 두 덩이로 갈라진 짧고 굵은 뼈(관절 마디). 큰 끝은 이마처럼 넓은 한 덩이가 더해진다.
    if variant == "A" then
      big = L.ellipse(10.5, 9.5, 8.4, 5.6, -35)
      small = L.union(L.ellipse(21.5, 26, 3.9, 3.9), L.ellipse(26.5, 21, 3.9, 3.9))
      shaft = L.cap({ { 11, 10 }, { 23.5, 23.5 } }, 5.0, 4.0)
      bumps = { L.ellipse(5.5, 12.5, 4.2, 4.0), L.ellipse(14.5, 4.8, 4.2, 4.0) }
    else
      big = L.ellipse(20.5, 9.5, 8.6, 5.6, 35)
      small = L.union(L.ellipse(10.5, 26, 3.9, 3.9), L.ellipse(5.5, 21, 3.9, 3.9))
      shaft = L.cap({ { 20, 10 }, { 8, 23.5 } }, 5.0, 4.0)
      bumps = { L.ellipse(26.5, 12.5, 4.2, 4.0), L.ellipse(17.5, 4.8, 4.2, 4.0) }
    end
    -- 뒤: 작은 끝, 축, 큰 끝 순
    local sInfo = L.shade(img, small, BONE)
    local aInfo = L.shade(img, shaft, BONE)
    local bInfo = L.shade(img, L.union(big, bumps[1], bumps[2]), BONE)
    -- 앞면의 반질반질한 면: 큰 끝 한가운데의 넓고 밝은 이마, 축을 따라 번지는 띠
    L.gloss(img, bInfo, BONE, 0.30, 0.22, true)
    if variant == "A" then
      for i = 0, 8 do L.put(img, aInfo, 13 + i, 13 + i, BONE.hi); L.put(img, aInfo, 14 + i, 13 + i, BONE.top) end
      speck(img, aInfo, { { 20, 21 }, { 23, 18 }, { 18, 22 } })
      speck(img, sInfo, { { 24, 25 }, { 27, 22 } })
    else
      for i = 0, 8 do L.put(img, aInfo, 19 - i, 13 + i, BONE.hi); L.put(img, aInfo, 20 - i, 13 + i, BONE.top) end
      speck(img, aInfo, { { 12, 21 }, { 9, 18 }, { 14, 22 } })
      speck(img, sInfo, { { 8, 25 }, { 5, 22 } })
    end
    -- 큰 끝과 축 사이의 관절 마디 줄
    if variant == "A" then L.line(img, 9, 15, 15, 9, BONE.low) else L.line(img, 22, 15, 16, 9, BONE.low) end
    return img
  end
  items["003"] = { bone("A"), bone("B") }
end

-- ───────── 013 제비꼬리 매듭: 갈라진 남색 리본 꼬리, 활처럼 휜 버드나무 매듭 ─────────
do
  local NAVY = P({ 12, 18, 50 }, { 28, 46, 108 }, { 44, 74, 156 }, { 80, 116, 202 }, { 150, 182, 238 })
  local DEEP = P({ 10, 14, 40 }, { 22, 36, 90 }, { 34, 58, 130 }, { 60, 92, 176 }, { 120, 150, 214 })
  local WILLOW = P({ 52, 38, 20 }, { 110, 84, 44 }, { 156, 126, 70 }, { 198, 168, 100 }, { 230, 208, 142 })
  local function knot(variant)
    local img = L.newImage()
    if variant == "A" then
      -- 뒤쪽 꼬리(비스듬), 앞쪽 꼬리(제비꼬리: 아래가 V자로 갈라짐)
      L.shade(img, L.poly({ { 12, 12 }, { 18, 12 }, { 27, 27 }, { 22.5, 25 }, { 21, 30 }, { 14, 17 } }), DEEP)
      local t = L.shade(img, L.poly({ { 11, 12 }, { 20, 12 }, { 21.5, 30 }, { 16, 24 }, { 8.5, 30 } }), NAVY)
      L.line(img, 16, 15, 16, 22, NAVY.low)
      L.put(img, t, 12, 18, NAVY.hi); L.put(img, t, 12, 19, NAVY.hi); L.put(img, t, 12, 20, NAVY.top)
    else
      L.shade(img, L.poly({ { 14, 12 }, { 20, 13 }, { 9, 29 }, { 8, 24 }, { 3, 25 } }), DEEP)
      local t = L.shade(img, L.poly({ { 13, 12 }, { 21, 12 }, { 26.5, 30 }, { 20, 25.5 }, { 14, 29 } }), NAVY)
      L.line(img, 17, 15, 19, 22, NAVY.low)
      L.put(img, t, 15, 17, NAVY.hi); L.put(img, t, 15, 18, NAVY.top)
    end
    -- 버드나무 활: 가는 가지가 위로 휘어 양끝이 아래로 처진다
    local bow = L.shade(img, L.cap({ { 3.5, 13 }, { 8, 7 }, { 16, 4.2 }, { 24, 7 }, { 28.5, 13 } }, 1.9, 1.9), WILLOW)
    for _, p in ipairs({ { 9, 7 }, { 10, 6 }, { 11, 6 } }) do L.put(img, bow, p[1], p[2], WILLOW.hi) end
    L.put(img, bow, 19, 5, WILLOW.low); L.put(img, bow, 24, 8, WILLOW.low)
    -- 매듭 덩이
    local k = L.shade(img, L.ellipse(16, 10.5, 4.4, 3.8), NAVY)
    L.gloss(img, k, NAVY, 0.22, 0.12, false)
    L.line(img, 12, 11, 20, 11, NAVY.low)
    return img
  end
  items["013"] = { knot("A"), knot("B") }
end

-- ───────── 020 종이 풍차: 한 귀퉁이가 뜯긴 네 날개 종이 풍차, 대나무 핀 ─────────
do
  local RED = P({ 96, 22, 36 }, { 176, 44, 56 }, { 224, 74, 70 }, { 244, 116, 100 }, { 255, 176, 150 })
  local CREAM = P({ 110, 84, 60 }, { 196, 170, 130 }, { 238, 220, 180 }, { 252, 242, 212 }, { 255, 252, 236 })
  local TEAL = P({ 20, 66, 72 }, { 40, 124, 132 }, { 70, 170, 168 }, { 124, 208, 196 }, { 190, 240, 224 })
  local BAMBOO = P({ 60, 70, 24 }, { 116, 132, 52 }, { 160, 176, 84 }, { 200, 212, 120 }, { 232, 240, 170 })
  local BRASS = P({ 80, 52, 16 }, { 160, 110, 36 }, { 214, 164, 64 }, { 244, 214, 112 }, { 255, 244, 190 })
  local function wheel(variant)
    local img = L.newImage()
    local cx, cy, s = 16, 12.5, 9.6
    local rot = (variant == "A") and 0 or 14
    local function rotp(x, y)
      local a = math.rad(rot)
      return cx + x * math.cos(a) - y * math.sin(a), cy + x * math.sin(a) + y * math.cos(a)
    end
    -- 대나무 핀(뒤)
    local st = L.shade(img, L.cap({ { 16, 12 }, { 16, 30.5 } }, 1.4, 1.2), BAMBOO)
    L.line(img, 16, 24, 16, 24, BAMBOO.low)
    local corners = { { -s, -s }, { s, -s }, { s, s }, { -s, s } }
    local pals = (variant == "A") and { RED, CREAM, RED, CREAM } or { TEAL, CREAM, TEAL, CREAM }
    for i = 1, 4 do
      local c0, c1 = corners[i], corners[i % 4 + 1]
      local mid = { (c0[1] + c1[1]) / 2, (c0[2] + c1[2]) / 2 }
      local ax, ay = rotp(0, 0)
      local bx, by = rotp(c0[1], c0[2])
      local mx, my = rotp(mid[1], mid[2])
      local pred = L.poly({ { ax, ay }, { bx, by }, { mx, my } })
      if i == 2 then   -- 뜯긴 귀퉁이: 바깥 끝을 톱니로 잘라낸다
        local tx, ty = rotp(c0[1] * 0.92, c0[2] * 0.92)
        local ux, uy = rotp(c0[1] * 0.74, c0[2] * 0.6)
        local vx, vy = rotp(c0[1] * 0.58, c0[2] * 0.9)
        pred = L.sub(pred, L.poly({ { tx + 2.2, ty - 2.2 }, { tx - 2.6, ty - 0.4 }, { ux, uy }, { vx, vy }, { tx + 0.4, ty + 3.6 } }))
      end
      local info = L.shade(img, pred, pals[i])
      -- 접힌 날개 끝의 접힘선
      local fx, fy = rotp(c0[1] * 0.5, c0[2] * 0.5)
      L.put(img, info, math.floor(fx), math.floor(fy), pals[i].hi)
    end
    -- 중심 핀
    local pin = L.shade(img, L.ellipse(cx, cy, 2.2, 2.2), BRASS)
    L.put(img, pin, math.floor(cx - 1), math.floor(cy - 1), BRASS.hi)
    return img
  end
  items["020"] = { wheel("A"), wheel("B") }
end

-- ───────── 021 화살고슴 밤송이: 밤껍질 반쪽, 한 방향으로 빗질한 듯 누운 긴 가시 ─────────
do
  local HUSK = P({ 46, 40, 20 }, { 104, 92, 40 }, { 146, 132, 60 }, { 188, 172, 88 }, { 226, 214, 140 })
  local CUT = P({ 56, 30, 20 }, { 110, 62, 36 }, { 150, 92, 52 }, { 190, 128, 76 }, { 226, 170, 110 })
  local SPINE = L.col(226, 200, 112)
  local SPINE_HI = L.col(255, 238, 168)
  local function husk(variant)
    local img = L.newImage()
    local cx, cyb = 14.5, 23.5
    local rx, ry = 10.5, 11
    local dome = L.inter(L.ellipse(cx, cyb, rx, ry), function(x, y) return y <= cyb end)
    local flat = L.ellipse(cx, cyb, rx, 3.2)
    -- 열린 단면(속): 밤알이 보이는 갈색 타원
    local cutInfo = L.shade(img, flat, CUT)
    L.shade(img, L.ellipse(cx + 1, cyb + 0.5, 4.6, 1.9), P({ 44, 22, 14 }, { 80, 44, 26 }, { 120, 70, 40 }, { 160, 104, 62 }, { 200, 150, 100 }))
    -- 가시: 모두 같은 방향(오른쪽 위)으로 누워 있다
    local dx, dy = 0.86, -0.5
    local len = (variant == "A") and 8 or 10
    local bases = {}
    local gx = (variant == "A") and 5.2 or 6.0
    local gy = (variant == "A") and 3.7 or 4.2
    for r = 0, 3 do
      for c = 0, 4 do
        local bx = cx - rx + 2.2 + c * gx + ((r % 2) * gx * 0.5)
        local by = cyb - 2.0 - r * gy
        if dome(bx, by) then bases[#bases + 1] = { bx, by } end
      end
    end
    local domeInfo = L.shade(img, dome, HUSK)
    L.gloss(img, domeInfo, HUSK, 0.18, 0.2, false)
    -- 가시 외곽(그림자 한 칸 아래) → 본체 → 끝
    for pass = 1, 3 do
      for _, b in ipairs(bases) do
        for t = 0, len, 0.5 do
          local x, y = math.floor(b[1] + dx * t), math.floor(b[2] + dy * t)
          if x >= 0 and y >= 0 and x < 32 and y < 32 then
            if pass == 1 then
              img:drawPixel(x, math.min(31, y + 1), HUSK.out)
              img:drawPixel(x, math.max(0, y - 1), HUSK.out)
            elseif pass == 2 then
              img:drawPixel(x, y, (t < 2.5) and HUSK.mid or SPINE)
            elseif t >= len - 1.5 then
              img:drawPixel(x, y, SPINE_HI)
            end
          end
        end
      end
    end
    -- 밑단의 열린 가장자리 선
    L.line(img, math.floor(cx - rx + 1), math.floor(cyb), math.floor(cx + rx - 1), math.floor(cyb), HUSK.out)
    return img
  end
  items["021"] = { husk("A"), husk("B") }
end

-- ── 저장: 아이템별 폴더 + 전체 컨택트 시트(행=아이템) ──
local order = { "003", "013", "020", "021" }
local names = { ["003"] = "003-goat-knucklebone", ["013"] = "013-swallowtail-knot", ["020"] = "020-paper-windmill", ["021"] = "021-chestnut-burr" }
local sheet = Image(L.SIZE * 2, L.SIZE * #order, ColorMode.RGB)
for r, id in ipairs(order) do
  for c, img in ipairs(items[id]) do
    img:saveAs(out .. "/" .. names[id] .. "/cand_" .. string.char(64 + c) .. ".png")
    sheet:drawImage(img, Point((c - 1) * L.SIZE, (r - 1) * L.SIZE))
  end
end
sheet:saveAs(out .. "/sheet_003-021.png")
