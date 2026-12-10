-- 젤리 슬라임 도트(디렉터 레퍼런스 2026-12-10: 반투명 젤리, 짙은 초록 외곽선, 위쪽 하이라이트, 점 눈, 바닥 웅덩이).
-- slime_gen.lua(큐브형)와 같은 시트 배치: 행 = 방향(S,E,N,W), 열 = 자세 12개, 칸 56px, 28px = 1m. 발 밑 줄은 BASE.
-- 실행: aseprite -b --script-param out=<폴더> --script slime_jelly_gen.lua
local out = app.params["out"]
local SIZE, COLS, ROWS = 56, 12, 4
local CX, BASE = 28, 48
local rgba = app.pixelColor.rgba
local function col(r, g, b, a) return rgba(r, g, b, a or 255) end

local WHITE = col(255, 255, 255)
local EYE = col(20, 64, 46)
local SPARK = col(200, 255, 176)

local PAL = {
  normal = { hi = col(210, 250, 164), top = col(150, 236, 120), mid = col(84, 208, 104), low = col(46, 168, 92),
             rim = col(118, 228, 124), out = col(18, 96, 66) },
  yellow = { hi = col(255, 250, 176), top = col(250, 238, 112), mid = col(232, 204, 72), low = col(190, 152, 52),
             rim = col(250, 228, 112), out = col(112, 84, 28) },
  warm   = { hi = col(236, 250, 164), top = col(204, 236, 112), mid = col(166, 208, 82), low = col(126, 168, 62),
             rim = col(198, 228, 102), out = col(68, 92, 36) },
  tired  = { hi = col(172, 226, 172), top = col(122, 200, 152), mid = col(84, 170, 132), low = col(56, 134, 110),
             rim = col(102, 186, 142), out = col(30, 84, 70) },
}

-- w 너비, H 높이, n 윗부분 둥글기(클수록 각짐), eyes, pal, lean(옆모습에서 앞으로 쏠림 px)
local POSES = {
  { w = 28, H = 20, eyes = "open",   pal = "normal" },                    -- 0 대기
  { w = 31, H = 17, eyes = "open",   pal = "normal" },                    -- 1 대기(눌림)
  { w = 24, H = 25, eyes = "open",   pal = "normal", n = 3.2 },           -- 2 폴짝
  { w = 31, H = 14, eyes = "angry",  pal = "warm",   lean = 1 },          -- 3 예고 시작
  { w = 35, H = 11, eyes = "angry",  pal = "yellow", lean = 2 },          -- 4 예고(노랑)
  { w = 35, H = 11, eyes = "angry",  pal = "warm",   lean = 2 },          -- 5 예고(깜빡)
  { w = 25, H = 21, eyes = "angry",  pal = "normal", lean = 3, n = 2.8 }, -- 6 도약
  { w = 46, H = 6,  eyes = "closed", pal = "tired" },                     -- 7 퍼짐
  { w = 42, H = 8,  eyes = "closed", pal = "tired" },                     -- 8 퍼짐(출렁)
  { w = 33, H = 14, eyes = "closed", pal = "normal" },                    -- 9 일어남
  { w = 36, H = 9,  eyes = "closed", pal = "tired", death = 1 },          -- 10 사망
  { w = 34, H = 4,  eyes = "none",   pal = "tired", death = 2 },          -- 11 사망(흩어짐)
}

local img = Image(SIZE * COLS, SIZE * ROWS, ColorMode.RGB)
local ox, oy = 0, 0
local function px(x, y, c)
  if x >= 0 and y >= 0 and x < SIZE and y < SIZE then img:drawPixel(ox + x, oy + y, c) end
end
local function hline(x1, x2, y, c) for x = x1, x2 do px(x, y, c) end end

local function draw(pose, facing, column)
  local p = PAL[pose.pal]
  local w, H, n = pose.w, pose.H, pose.n or 2.3
  local lean = (facing == "E") and (pose.lean or 0) or 0
  local cx = CX + lean

  -- 바닥 웅덩이: 몸보다 넓은 납작한 띠
  local pw = math.min(SIZE - 4, w + 8)
  hline(cx - pw // 2, cx + pw // 2 - 1, BASE, p.low)
  hline(cx - pw // 2 + 2, cx + pw // 2 - 3, BASE + 1, p.out)

  -- 몸 마스크: k = 아래에서부터의 줄(0 이 바닥)
  local mask = {}
  for k = 0, H - 1 do
    local u = (k + 0.5) / H
    local half = (w / 2) * (1 - u ^ n) ^ (1 / n)
    mask[k] = {}
    for x = cx - w // 2 - 1, cx + w // 2 + 1 do
      if math.abs(x + 0.5 - cx) <= half then mask[k][x] = true end
    end
  end
  local function filled(x, k) return k >= 0 and k < H and mask[k][x] == true end

  local hix, hik = cx - w * 0.14, H * 0.74
  local hrx, hrk = w * 0.2, math.max(1.2, H * 0.14)
  for k = 0, H - 1 do
    for x = cx - w // 2 - 1, cx + w // 2 + 1 do
      if mask[k][x] then
        local c
        if not (filled(x - 1, k) and filled(x + 1, k) and filled(x, k - 1) and filled(x, k + 1)) then
          c = p.out
        else
          local t = k / math.max(1, H - 1)
          if k == 1 then c = p.rim
          elseif t < 0.28 then c = p.low
          elseif t > 0.62 then c = p.top
          else c = p.mid end
          -- 오른쪽 가장자리 안쪽은 한 칸 어둡게(부피감)
          if not filled(x + 1, k) or (filled(x + 1, k) and not filled(x + 2, k) and t < 0.8 and k > 1) then
            if c ~= p.low then c = p.mid end
          end
          if H >= 8 and ((x + 0.5 - hix) / hrx) ^ 2 + ((k - hik) / hrk) ^ 2 <= 1 then c = p.hi end
        end
        px(x, BASE - 1 - k, c)
      end
    end
  end

  -- 반짝임 한두 점
  if H >= 10 then
    px(math.floor(cx - w * 0.3), BASE - 1 - math.floor(H * 0.78), WHITE)
    px(math.floor(cx - w * 0.3) + 1, BASE - 1 - math.floor(H * 0.78) + 1, WHITE)
    if H >= 16 then px(math.floor(cx + w * 0.2), BASE - 1 - math.floor(H * 0.82), WHITE) end
  end

  -- 얼굴
  if pose.eyes ~= "none" and facing ~= "N" and H >= 6 then
    local ey = BASE - 1 - math.floor(H * 0.5)
    local eh = H >= 16 and 3 or 2
    local xs
    if facing == "S" then
      local sp = math.max(3, math.floor(w * 0.2))
      xs = { cx - sp - 1, cx + sp - 1 }
    else
      xs = { cx + math.floor(w * 0.1), cx + math.floor(w * 0.28) }
    end
    for i, x in ipairs(xs) do
      if pose.eyes == "closed" then
        hline(x, x + 2, ey + 1, EYE)
      else
        for j = 0, eh - 1 do px(x, ey + j, EYE); px(x + 1, ey + j, EYE) end
        if pose.eyes == "angry" then
          local outward = (i == 1) and -1 or 1
          if facing ~= "S" then outward = 1 end
          hline(x - 1, x + 2, ey - 1, EYE)
          px(x + (outward < 0 and -1 or 2), ey - 2, EYE)
        end
      end
    end
    if facing == "S" and pose.eyes == "open" and H >= 14 then hline(cx - 1, cx, ey + eh + 2, EYE) end
  end

  -- 둘레의 작은 반짝임(걸어 다니는 느낌용, 자세마다 위치가 바뀐다)
  if pose.eyes ~= "none" and not pose.death then
    local spots = { { -w // 2 - 5, 0.45 }, { w // 2 + 4, 0.7 }, { -w // 2 - 2, 0.9 } }
    for i, s in ipairs(spots) do
      if (i + column) % 2 == 0 then px(cx + s[1], BASE - 1 - math.floor(H * s[2]), SPARK) end
    end
  end
end

-- 사망 자세의 튄 물방울
local function droplets(stage)
  local p = PAL.tired
  local spots = { { -20, -5 }, { -13, -10 }, { 15, -9 }, { 21, -4 }, { -4, -13 }, { 7, -7 } }
  for _, s in ipairs(spots) do
    local k = stage == 2 and 1.15 or 0.8
    local x, y = CX + math.floor(s[1] * k), BASE + math.floor(s[2] * k)
    px(x, y, p.mid); px(x + 1, y, p.mid); px(x, y + 1, p.low); px(x + 1, y + 1, p.low)
    px(x - 1, y, p.out); px(x + 2, y, p.out); px(x, y - 1, p.out); px(x + 1, y + 2, p.out)
  end
end

local names = { "S", "E", "N", "W" }
for r = 1, ROWS do
  for c = 1, COLS do
    ox, oy = (c - 1) * SIZE, (r - 1) * SIZE
    local pose = POSES[c]
    local facing = names[r] == "W" and "E" or names[r]
    draw(pose, facing, c)
    if pose.death then droplets(pose.death) end
  end
end
-- 서쪽 행 = 동쪽 모습의 좌우 반전
for c = 0, COLS - 1 do
  local cell = Image(img, Rectangle(c * SIZE, 3 * SIZE, SIZE, SIZE))
  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    img:drawPixel(c * SIZE + (SIZE - 1 - x), 3 * SIZE + y, cell:getPixel(x, y))
  end end
end
img:saveAs(out .. "/slime_sheet.png")

-- 피격 섬광용: 같은 실루엣의 흰색(외곽선은 살짝 어둡게 남겨 모양이 뭉개지지 않게)
local flash = img:clone()
local outlines = {}
for _, p in pairs(PAL) do outlines[p.out] = true end
for it in flash:pixels() do
  local v = it()
  if app.pixelColor.rgbaA(v) > 0 then it(outlines[v] and col(214, 226, 232) or WHITE) end
end
flash:saveAs(out .. "/slime_sheet_flash.png")
