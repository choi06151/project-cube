-- 평원 슬라임 도트 후보. 행 = 방향(S,E,N,W = PlayerFacing 순서), 열 = 자세. 28px = 1m (플레이어 시트와 같은 밀도).
-- 실행: aseprite -b --script-param out=<폴더> --script slime_gen.lua
local out = app.params["out"]
local SIZE, COLS, ROWS = 56, 12, 4
local CX, BASE = 28, 48          -- 발 밑 가운데(시트 칸 좌표). 피벗은 아래에서 8px.
local rgba = app.pixelColor.rgba

local function col(r, g, b, a) return rgba(r, g, b, a or 255) end
local OUT   = col(36, 58, 44)
local WHITE = col(255, 255, 255)
local PUPIL = col(30, 26, 42)
local GRASS, GRASS2, GRASS3 = col(80, 170, 62), col(46, 122, 52), col(126, 204, 82)

local PAL = {
  normal = { top = col(196, 244, 122), face = col(158, 226, 90), shade = col(120, 188, 74) },
  yellow = { top = col(255, 246, 140), face = col(246, 222, 70), shade = col(208, 170, 48) },
  warm   = { top = col(228, 246, 128), face = col(204, 224, 78), shade = col(166, 180, 58) },
  tired  = { top = col(130, 196, 124), face = col(98, 166, 108), shade = col(72, 130, 92) },
}

-- 자세: w 너비, h 앞면 높이, d 윗면 깊이, eyes, pal, lift(바닥에서 뜬 px), lean(앞으로 숙임 px)
local POSES = {
  { w = 28, h = 18, d = 14, eyes = "open",   pal = "normal" },            -- 0 대기
  { w = 30, h = 16, d = 14, eyes = "open",   pal = "normal" },            -- 1 대기(눌림)
  { w = 24, h = 22, d = 14, eyes = "open",   pal = "normal" },            -- 2 폴짝
  { w = 30, h = 14, d = 13, eyes = "angry",  pal = "warm",   lean = 1 },  -- 3 예고 시작
  { w = 34, h = 10, d = 13, eyes = "angry",  pal = "yellow", lean = 3 },  -- 4 예고(노랑)
  { w = 34, h = 10, d = 13, eyes = "angry",  pal = "warm",   lean = 3 },  -- 5 예고(깜빡)
  { w = 24, h = 18, d = 16, eyes = "angry",  pal = "normal", lean = 4 },  -- 6 도약
  { w = 46, h = 5,  d = 14, eyes = "closed", pal = "tired" },             -- 7 퍼짐
  { w = 42, h = 7,  d = 14, eyes = "closed", pal = "tired" },             -- 8 퍼짐(출렁)
  { w = 34, h = 13, d = 14, eyes = "closed", pal = "normal" },            -- 9 일어남
  { w = 36, h = 8,  d = 12, eyes = "closed", pal = "tired",  death = 1 }, -- 10 사망
  { w = 40, h = 3,  d = 10, eyes = "none",   pal = "tired",  death = 2 }, -- 11 사망(흩어짐)
}

local img = Image(SIZE * COLS, SIZE * ROWS, ColorMode.RGB)
local ox, oy = 0, 0
local function px(x, y, c)
  if x >= 0 and y >= 0 and x < SIZE and y < SIZE then img:drawPixel(ox + x, oy + y, c) end
end
local function rect(x, y, w, h, c)
  for j = y, y + h - 1 do for i = x, x + w - 1 do px(i, j, c) end end
end
local function boxed(x, y, w, h, c)
  rect(x - 1, y, w + 2, h, OUT); rect(x, y - 1, w, h + 2, OUT); rect(x, y, w, h, c)
end

-- 윗면 위의 짧은 풀 한 포기(V 자). 외곽선 없이 어두운 날 + 밝은 끝.
local function blade(x, y)
  px(x, y - 1, GRASS3); px(x, y, GRASS2); px(x + 1, y + 1, GRASS2); px(x + 2, y, GRASS2); px(x + 2, y - 1, GRASS3)
end

-- 모서리 밖으로 삐죽 나온 풀(실루엣). 바깥 풀만 외곽선을 둔다.
local function tuft(x, y, height)
  rect(x - 1, y - height - 1, 3, height + 1, OUT); px(x - 1, y - height - 1, 0); px(x + 1, y - height - 1, 0)
  rect(x, y - height, 1, height + 1, GRASS); px(x, y - height, GRASS3)
end

-- 눈 하나. (x, y) = 흰자 왼쪽 위. dir: 눈동자가 쏠리는 가로 방향, inner: 화난 눈썹이 낮아지는 쪽
local function eye(x, y, kind, dir, inner)
  if kind == "closed" then
    boxed(x, y + 3, 7, 2, WHITE); rect(x, y + 4, 7, 1, PUPIL); return
  end
  boxed(x, y, 7, 8, WHITE)
  local qx = x + 2 + dir * 2
  rect(qx, y + 2, 3, 6, PUPIL); px(qx, y + 2, WHITE)
  if kind == "angry" then
    for i = 0, 6 do
      local t = inner > 0 and i or (6 - i)
      local cut = math.floor(t * 4 / 6)
      rect(x + i, y - 1, 1, cut + 1, PUPIL)
    end
  end
end

local function draw(pose, facing)
  local p = PAL[pose.pal]
  local w, h, d, lean = pose.w, pose.h, pose.d, pose.lean or 0
  if facing == "E" or facing == "W" then w = pose.w + (pose.lean and 2 or 0) end
  local left = CX - math.floor(w / 2)
  local faceY = BASE - h
  local topY = faceY - d
  local topShift = 0
  if facing == "S" then topY = topY + lean; d = d - lean; faceY = faceY end
  if facing == "N" then topY = topY - lean; d = d + lean end
  if facing == "E" then topShift = lean end

  -- 몸 (윗면 + 앞면), 모서리 1px 깎기
  rect(left + topShift, topY - 1, w, 1, OUT)
  rect(left - 1 + topShift, topY, w + 2, d, OUT)
  rect(left + topShift, topY, w, d, p.top)
  rect(left - 1, faceY, w + 2, h, OUT)
  rect(left, faceY, w, h, p.face)
  rect(left, faceY + h - math.max(2, math.floor(h / 4)), w, math.max(2, math.floor(h / 4)), p.shade)
  rect(left, BASE, w, 1, OUT)
  if facing == "E" then rect(left, faceY, 3, h, p.shade) end

  -- 등 잔디: 진행 방향의 반대쪽 절반에만
  local gx, gy, gw, gh
  local half = math.floor(d / 2) + 1
  if facing == "S" then gx, gy, gw, gh = left + 1, topY, w - 2, half
  elseif facing == "N" then gx, gy, gw, gh = left + 1, topY + d - half, w - 2, half
  else gx, gy, gw, gh = left + topShift, topY + 1, math.floor(w * 0.55), d - 2 end
  if pose.death ~= 2 then
    rect(gx, gy, gw, gh, GRASS)
    if facing == "N" then rect(left, faceY, w, math.min(3, h), GRASS); rect(left, faceY + math.min(3, h), w, 1, GRASS2) end
    local row = 0
    for by = gy + 2, gy + gh - 2, 4 do
      row = row + 1
      for bx = gx + 1 + (row % 2) * 3, gx + gw - 4, 7 do blade(bx, by) end
    end
    -- 뒤쪽 가장자리의 실루엣. 앞을 보는 S 는 먼 모서리, 옆모습은 윗면 왼쪽 절반.
    if facing == "S" then
      for bx = left + 3, left + w - 4, 5 do tuft(bx, topY - 1, 2 + bx % 3) end
    elseif facing == "E" then
      for bx = left + 3 + topShift, gx + gw - 3, 5 do tuft(bx, topY - 1, 2 + bx % 3) end
    else
      for bx = left + 3, left + w - 4, 6 do tuft(bx, gy + 1, 2 + bx % 2) end
    end
  end

  if pose.eyes == "none" then return end
  local spread = math.max(3, math.floor(w * 0.16))
  if facing == "S" then
    local ey = faceY - 5
    eye(CX - spread - 6, ey, pose.eyes, 0, 1)
    eye(CX + spread - 1, ey, pose.eyes, 0, -1)
    rect(CX - 2, math.min(BASE - 2, ey + 11), 5, 1, PUPIL)
  elseif facing == "N" then
    -- 뒤에서는 먼 쪽 모서리 위로 솟은 눈알의 흰 뒤통수만 보인다.
    for _, ex in ipairs({ CX - spread - 6, CX + spread - 1 }) do
      boxed(ex, topY - 4, 7, 4, WHITE); rect(ex, topY - 1, 7, 1, col(206, 214, 224))
    end
  else
    -- 옆모습(동쪽 기준, 서쪽은 좌우 반전): 앞 모서리에서 눈알이 튀어나온다.
    local right = left + w
    eye(right - 3 + lean, faceY - d + 1, pose.eyes, 1, -1)
    eye(right - 5 + lean, faceY - 3, pose.eyes, 1, -1)
  end
end

local function debris(stage)
  local spots = { { -20, -6 }, { -13, -14 }, { 15, -13 }, { 21, -5 }, { -4, -17 }, { 7, -8 } }
  for i, s in ipairs(spots) do
    local k = stage == 2 and 1.15 or 0.8
    local size = stage == 2 and 3 or 4
    boxed(CX + math.floor(s[1] * k), BASE + math.floor(s[2] * k), size, size, i % 3 == 0 and GRASS or PAL.normal.face)
  end
end

local names = { "S", "E", "N", "W" }
for r = 1, ROWS do
  for c = 1, COLS do
    ox, oy = (c - 1) * SIZE, (r - 1) * SIZE
    local pose = POSES[c]
    local facing = names[r] == "W" and "E" or names[r]
    draw(pose, facing)
    if pose.death then debris(pose.death) end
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

-- 피격 섬광용: 같은 실루엣의 흰색
local flash = img:clone()
for it in flash:pixels() do
  if app.pixelColor.rgbaA(it()) > 0 then it(it() == OUT and col(214, 214, 232) or WHITE) end
end
flash:saveAs(out .. "/slime_sheet_flash.png")

-- 바닥 그림자
local shadow = Image(32, 32, ColorMode.RGB)
for y = 0, 31 do for x = 0, 31 do
  if (x - 15.5) ^ 2 + (y - 15.5) ^ 2 <= 15.5 ^ 2 then shadow:drawPixel(x, y, col(30, 40, 40, 90)) end
end end
shadow:saveAs(out .. "/slime_shadow.png")

-- 바닥 화살표: 위쪽이 진행 방향. 몸통은 세로로 늘려 쓴다.
local ARROW, EDGE = col(255, 112, 52), col(110, 36, 24)
local head = Image(28, 20, ColorMode.RGB)
for y = 0, 19 do
  local half = math.floor((y + 1) * 14 / 20)
  for x = 14 - half, 13 + half do
    local edge = x <= 14 - half + 1 or x >= 13 + half - 1 or y >= 18
    head:drawPixel(x, y, edge and EDGE or ARROW)
  end
end
head:saveAs(out .. "/arrow_head.png")
local shaft = Image(12, 8, ColorMode.RGB)
for y = 0, 7 do for x = 0, 11 do shaft:drawPixel(x, y, (x < 2 or x > 9) and EDGE or ARROW) end end
shaft:saveAs(out .. "/arrow_shaft.png")
