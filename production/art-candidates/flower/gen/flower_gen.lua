-- 평원 씨앗꽃 도트 후보. 행 = 방향(S,E,N,W = PlayerFacing 순서), 열 = 자세(슬라임 시트와 같은 열 구성). 28px = 1m.
-- 실행: aseprite -b --script-param out=<폴더> --script flower_gen.lua
local out = app.params["out"]
local SIZE, COLS, ROWS = 56, 12, 4
local CX, FOOT = 28, 46          -- 뿌리 발 아래쪽. 피벗은 아래에서 14px(y=42).
local rgba = app.pixelColor.rgba

local function col(r, g, b, a) return rgba(r, g, b, a or 255) end
local OUT   = col(62, 34, 48)
local WHITE = col(255, 255, 255)
local PUPIL = col(40, 24, 40)
local STEM, STEM2 = col(86, 168, 66), col(52, 120, 54)
local LEAF, LEAF2 = col(124, 204, 80), col(66, 142, 58)
local ROOT, ROOT2 = col(176, 126, 74), col(128, 86, 56)

local PAL = {
  normal = { petal = col(244, 120, 160), petal2 = col(206, 82, 134), face = col(255, 222, 106), face2 = col(226, 174, 66) },
  warm   = { petal = col(250, 132, 100), petal2 = col(214, 90, 76),  face = col(255, 232, 118), face2 = col(232, 184, 66) },
  yellow = { petal = col(255, 214, 64),  petal2 = col(228, 150, 40), face = col(255, 250, 190), face2 = col(250, 218, 110) },
  tired  = { petal = col(176, 126, 160), petal2 = col(136, 94, 132), face = col(206, 180, 122), face2 = col(166, 140, 98) },
}

-- 자세: hx = 앞으로 숙인 px(음수면 젖힘), hy = 발에서 머리 중심까지 높이, r = 얼굴 반지름
local POSES = {
  { hx = 0,  hy = 24, r = 9,  eyes = "open",   mouth = "small", pal = "normal" },             -- 0 대기
  { hx = 0,  hy = 23, r = 9,  eyes = "open",   mouth = "small", pal = "normal" },             -- 1 대기(눌림)
  { hx = 1,  hy = 25, r = 9,  eyes = "open",   mouth = "small", pal = "normal", step = 1 },   -- 2 걸음
  { hx = -3, hy = 25, r = 10, eyes = "angry",  mouth = "puff",  pal = "warm" },               -- 3 예고 시작
  { hx = -6, hy = 24, r = 11, eyes = "angry",  mouth = "puff",  pal = "yellow" },             -- 4 예고(노랑)
  { hx = -6, hy = 24, r = 11, eyes = "angry",  mouth = "puff",  pal = "warm" },               -- 5 예고(깜빡)
  { hx = 7,  hy = 21, r = 10, eyes = "angry",  mouth = "open",  pal = "normal" },             -- 6 뱉기
  { hx = 7,  hy = 9,  r = 8,  eyes = "closed", mouth = "open",  pal = "tired", wilt = true }, -- 7 시듦
  { hx = 9,  hy = 9,  r = 8,  eyes = "closed", mouth = "small", pal = "tired", wilt = true }, -- 8 시듦(흔들)
  { hx = 3,  hy = 18, r = 9,  eyes = "closed", mouth = "small", pal = "normal" },             -- 9 일어남
  { hx = 8,  hy = 7,  r = 7,  eyes = "closed", mouth = "small", pal = "tired", wilt = true, death = 1 }, -- 10 사망
  { death = 2, pal = "tired" },                                                               -- 11 사망(흩어짐)
}

local img = Image(SIZE * COLS, SIZE * ROWS, ColorMode.RGB)
local ox, oy = 0, 0
local function px(x, y, c)
  if x >= 0 and y >= 0 and x < SIZE and y < SIZE then img:drawPixel(ox + x, oy + y, c) end
end
local function rect(x, y, w, h, c)
  for j = y, y + h - 1 do for i = x, x + w - 1 do px(i, j, c) end end
end
local function ellipse(cx, cy, rx, ry, c)
  for y = math.floor(cy - ry), math.ceil(cy + ry) do
    for x = math.floor(cx - rx), math.ceil(cx + rx) do
      if ((x - cx) / (rx + 0.35)) ^ 2 + ((y - cy) / (ry + 0.35)) ^ 2 <= 1 then px(x, y, c) end
    end
  end
end
local function blob(cx, cy, rx, ry, c) ellipse(cx, cy, rx + 1, ry + 1, OUT); ellipse(cx, cy, rx, ry, c) end

-- 바닥에서 머리까지 휘는 줄기
local function stem(tx, ty, wilt)
  local sx, sy = CX, FOOT - 3
  local mx, my = CX + (wilt and 0 or math.floor((tx - CX) * 0.1)), wilt and (ty - 9) or math.floor((sy + ty) / 2)
  local points = {}
  for i = 0, 40 do
    local t = i / 40
    local x = (1 - t) ^ 2 * sx + 2 * (1 - t) * t * mx + t ^ 2 * tx
    local y = (1 - t) ^ 2 * sy + 2 * (1 - t) * t * my + t ^ 2 * ty
    points[#points + 1] = { math.floor(x + 0.5), math.floor(y + 0.5) }
  end
  for _, p in ipairs(points) do rect(p[1] - 2, p[2] - 1, 5, 3, OUT) end
  for _, p in ipairs(points) do rect(p[1] - 1, p[2], 3, 1, STEM); px(p[1] + 1, p[2], STEM2) end
end

local function feet(step)
  local lift = step and 2 or 0
  blob(CX - 7, FOOT - 1 - lift, 4, 2, ROOT)
  blob(CX + 7, FOOT - 1, 4, 2, ROOT)
  blob(CX, FOOT - 2, 5, 3, ROOT2)
end

local function leaves(wilt)
  local y = wilt and FOOT - 5 or FOOT - 9
  blob(CX - 9, y, 7, 3, LEAF); rect(CX - 13, y, 9, 1, LEAF2)
  blob(CX + 9, y, 7, 3, LEAF); rect(CX + 5, y, 9, 1, LEAF2)
end

-- 꽃잎 여섯 장. sx = 가로 압축(옆모습)
local function petals(cx, cy, r, sx, p, wilt)
  local list = {}
  for i = 0, 5 do
    local a = math.rad(i * 60 - 90)
    local dx, dy = math.cos(a) * (r + 1) * sx, math.sin(a) * (r + 1)
    if wilt then dy = math.abs(dy) * 0.6 end
    list[#list + 1] = { cx + math.floor(dx + 0.5), cy + math.floor(dy + 0.5) }
  end
  local pr = math.floor(r * 0.62)
  local prx = math.max(3, math.floor(pr * (sx < 1 and 0.75 or 1)))
  for _, q in ipairs(list) do ellipse(q[1], q[2], prx + 1, pr + 1, OUT) end
  for _, q in ipairs(list) do ellipse(q[1], q[2], prx, pr, p.petal2); ellipse(q[1], q[2] - 1, prx - 1, pr - 1, p.petal) end
end

local function eye(x, y, kind, inner)
  if kind == "closed" then rect(x - 2, y + 1, 5, 1, PUPIL); return end
  rect(x - 1, y - 2, 3, 5, PUPIL); px(x - 1, y - 2, WHITE)
  if kind == "angry" then
    for i = -2, 2 do px(x + i, y - 3 + math.floor((inner > 0 and (i + 2) or (2 - i)) / 2), PUPIL) end
  end
end

local function mouth(x, y, kind)
  if kind == "puff" then blob(x, y, 2, 2, col(120, 60, 40)); px(x, y, col(236, 200, 120))
  elseif kind == "open" then blob(x, y, 3, 3, col(86, 30, 42))
  else rect(x - 1, y, 3, 2, PUPIL) end
end

local function draw(pose, facing)
  if pose.death == 2 then return end
  local p = PAL[pose.pal]
  local r, hx, hy = pose.r, pose.hx, pose.hy
  local tx, ty = CX, FOOT - hy
  if facing == "S" then ty = ty + math.floor(hx * 0.6)
  elseif facing == "N" then ty = ty - math.floor(hx * 0.6)
  else tx = tx + math.floor(hx * 1.2) end

  feet(pose.step)
  -- 뒤로 숙이면(N) 머리가 줄기·잎 뒤가 아니라 위에 보인다.
  leaves(pose.wilt)
  stem(tx, ty + 3, pose.wilt)

  if facing == "S" then
    petals(tx, ty, r, 1, p, pose.wilt)
    blob(tx, ty, r, r, p.face); ellipse(tx, ty + r - 3, r - 3, 2, p.face2)
    if pose.mouth == "puff" then blob(tx - r + 3, ty + 3, 3, 3, p.face); blob(tx + r - 3, ty + 3, 3, 3, p.face) end
    eye(tx - 4, ty - 2, pose.eyes, 1); eye(tx + 4, ty - 2, pose.eyes, -1)
    mouth(tx, ty + 4, pose.mouth)
  elseif facing == "N" then
    -- 뒤통수: 얼굴 대신 초록 꽃받침
    petals(tx, ty, r, 1, p, pose.wilt)
    blob(tx, ty, r - 2, r - 2, STEM)
    for i = 0, 4 do
      local a = math.rad(i * 72 + 90)
      blob(tx + math.floor(math.cos(a) * (r - 3)), ty + math.floor(math.sin(a) * (r - 3)), 2, 2, LEAF)
    end
    blob(tx, ty, 3, 3, STEM2)
  else
    -- 옆모습(동쪽 기준): 꽃잎 원판이 세로로 서 있고 얼굴과 주둥이가 앞으로 나온다.
    petals(tx - 3, ty, r, 0.42, p, pose.wilt)
    blob(tx + 2, ty, math.floor(r * 0.72), r - 1, p.face); ellipse(tx + 1, ty + r - 4, math.floor(r * 0.5), 2, p.face2)
    local front = tx + 2 + math.floor(r * 0.72)
    if pose.mouth == "puff" then blob(tx + 2, ty + 3, 4, 4, p.face); blob(front + 1, ty + 3, 2, 3, p.face)
    elseif pose.mouth == "open" then blob(front + 1, ty + 3, 3, 4, p.face) end
    eye(tx + 4, ty - 2, pose.eyes, -1)
    mouth(front + (pose.mouth == "small" and -2 or 2), ty + 4, pose.mouth)
  end
end

local function debris(stage, p)
  local spots = { { -17, -8 }, { -11, -19 }, { 12, -18 }, { 18, -7 }, { -2, -23 }, { 6, -11 }, { -6, -5 } }
  local k = stage == 2 and 1.1 or 0.8
  for i, s in ipairs(spots) do
    local y = stage == 2 and math.floor(s[2] * 0.35) or math.floor(s[2] * k)
    blob(CX + math.floor(s[1] * k), FOOT - 2 + y, 3, 2, i % 3 == 0 and LEAF or p.petal)
  end
  if stage == 2 then blob(CX, FOOT - 2, 6, 2, ROOT2) end
end

local names = { "S", "E", "N", "W" }
for r = 1, ROWS do
  for c = 1, COLS do
    ox, oy = (c - 1) * SIZE, (r - 1) * SIZE
    local pose = POSES[c]
    local facing = names[r] == "W" and "E" or names[r]
    draw(pose, facing)
    if pose.death then debris(pose.death, PAL[pose.pal]) end
  end
end
-- 서쪽 행 = 동쪽 모습의 좌우 반전
for c = 0, COLS - 1 do
  local cell = Image(img, Rectangle(c * SIZE, 3 * SIZE, SIZE, SIZE))
  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    img:drawPixel(c * SIZE + (SIZE - 1 - x), 3 * SIZE + y, cell:getPixel(x, y))
  end end
end
img:saveAs(out .. "/flower_sheet.png")

-- 피격 섬광용: 같은 실루엣의 흰색
local flash = img:clone()
for it in flash:pixels() do
  if app.pixelColor.rgbaA(it()) > 0 then it(it() == OUT and col(214, 214, 232) or WHITE) end
end
flash:saveAs(out .. "/flower_sheet_flash.png")

-- 씨앗: 초록 바닥 위에서 보이게 밝은 테두리
img, ox, oy = Image(14, 14, ColorMode.RGB), 0, 0
ellipse(6.5, 6.5, 6, 6, OUT)
ellipse(6.5, 6.5, 5, 5, col(255, 226, 120))
ellipse(6.5, 6.5, 3, 3, col(140, 82, 46))
rect(5, 5, 2, 2, WHITE)
img:saveAs(out .. "/seed.png")
