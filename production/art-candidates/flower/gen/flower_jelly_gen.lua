-- 젤리 결 씨앗꽃 도트(디렉터 레퍼런스 2026-12-10, slime_jelly_gen.lua 와 같은 결):
-- 색 있는 짙은 외곽선 + 3~4단 명암 + 위쪽 하이라이트와 반짝임 + 점 눈. 시트 배치는 flower_gen.lua 와 같다.
-- 행 = 방향(S,E,N,W), 열 = 자세 12개, 칸 56px, 28px = 1m. 피벗은 아래에서 14px(y=42), 뿌리 밑은 FOOT.
-- 실행: aseprite -b --script-param out=<폴더> --script flower_jelly_gen.lua
local out = app.params["out"]
local SIZE, COLS, ROWS = 56, 12, 4
local CX, FOOT = 28, 46
local rgba = app.pixelColor.rgba
local function col(r, g, b, a) return rgba(r, g, b, a or 255) end

local WHITE = col(255, 255, 255)
local EYE = col(58, 22, 50)
local OUTG = col(18, 78, 54)           -- 초록(잎·줄기) 외곽선
local OUTR = col(74, 44, 40)           -- 뿌리 외곽선
local STEM, STEM2, STEM3 = col(70, 190, 96), col(40, 140, 76), col(150, 238, 130)
local LEAF, LEAF2, LEAF3 = col(96, 208, 100), col(48, 150, 78), col(170, 246, 140)
local ROOT, ROOT2, ROOT3 = col(190, 134, 82), col(138, 90, 60), col(220, 170, 110)

-- petal 윗면 / petal2 그늘 / hi 하이라이트 / out 꽃잎 외곽선, face 얼굴 / face2 얼굴 그늘 / fhi 얼굴 하이라이트 / fout 얼굴 외곽선
local PAL = {
  normal = { petal = col(250, 136, 178), petal2 = col(210, 80, 144), hi = col(255, 206, 222), out = col(118, 30, 84),
             face = col(255, 228, 120), face2 = col(236, 182, 74), fhi = col(255, 250, 196), fout = col(150, 90, 44) },
  warm   = { petal = col(252, 146, 110), petal2 = col(216, 92, 78), hi = col(255, 214, 186), out = col(122, 40, 44),
             face = col(255, 236, 128), face2 = col(236, 188, 70), fhi = col(255, 252, 200), fout = col(150, 92, 40) },
  yellow = { petal = col(255, 222, 76), petal2 = col(232, 154, 42), hi = col(255, 250, 176), out = col(128, 76, 20),
             face = col(255, 252, 200), face2 = col(252, 222, 116), fhi = col(255, 255, 240), fout = col(160, 110, 40) },
  tired  = { petal = col(184, 136, 170), petal2 = col(140, 98, 138), hi = col(220, 186, 214), out = col(78, 50, 84),
             face = col(212, 186, 130), face2 = col(170, 144, 102), fhi = col(236, 218, 170), fout = col(104, 84, 62) },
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
local function blob(cx, cy, rx, ry, c, o)
  ellipse(cx, cy, rx + 1, ry + 1, o or OUTR); ellipse(cx, cy, rx, ry, c)
end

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
  for _, p in ipairs(points) do rect(p[1] - 2, p[2] - 1, 5, 3, OUTG) end
  for _, p in ipairs(points) do rect(p[1] - 1, p[2], 3, 1, STEM); px(p[1] + 1, p[2], STEM2); px(p[1] - 1, p[2], STEM3) end
end

local function feet(step)
  local lift = step and 2 or 0
  blob(CX - 7, FOOT - 1 - lift, 4, 2, ROOT)
  blob(CX + 7, FOOT - 1, 4, 2, ROOT)
  blob(CX, FOOT - 2, 5, 3, ROOT2)
  px(CX - 9, FOOT - 2 - lift, ROOT3); px(CX + 5, FOOT - 2, ROOT3); px(CX - 2, FOOT - 3, ROOT3)
end

local function leaves(wilt)
  local y = wilt and FOOT - 5 or FOOT - 9
  blob(CX - 9, y, 7, 3, LEAF, OUTG); rect(CX - 13, y, 9, 1, LEAF2); rect(CX - 13, y - 2, 4, 1, LEAF3)
  blob(CX + 9, y, 7, 3, LEAF, OUTG); rect(CX + 5, y, 9, 1, LEAF2); rect(CX + 5, y - 2, 4, 1, LEAF3)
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
  for _, q in ipairs(list) do ellipse(q[1], q[2], prx + 1, pr + 1, p.out) end
  for _, q in ipairs(list) do
    ellipse(q[1], q[2], prx, pr, p.petal2); ellipse(q[1], q[2] - 1, prx - 1, pr - 1, p.petal)
  end
  -- 꽃잎마다 위쪽 하이라이트 두 점
  for _, q in ipairs(list) do
    px(q[1] - 1, q[2] - pr + 1, p.hi); px(q[1], q[2] - pr + 1, p.hi); px(q[1] - 1, q[2] - pr + 2, p.hi)
  end
end

local function eye(x, y, kind, inner)
  if kind == "closed" then rect(x - 1, y + 1, 3, 1, EYE); return end
  rect(x - 1, y - 1, 2, 3, EYE)
  if kind == "angry" then
    for i = -2, 2 do px(x + i, y - 3 + math.floor((inner > 0 and (i + 2) or (2 - i)) / 2), EYE) end
  end
end

local function mouth(x, y, kind, p)
  if kind == "puff" then blob(x, y, 2, 2, col(150, 70, 50), p.fout); px(x, y, col(244, 208, 128))
  elseif kind == "open" then blob(x, y, 3, 3, col(96, 32, 48), p.fout)
  else rect(x - 1, y, 2, 1, EYE) end
end

-- 얼굴 하이라이트(위쪽 왼쪽 광택)와 반짝임
local function gloss(cx, cy, r, p)
  ellipse(cx - r * 0.3, cy - r * 0.45, math.max(1.5, r * 0.3), math.max(1, r * 0.2), p.fhi)
  px(math.floor(cx - r * 0.5), math.floor(cy - r * 0.6), WHITE)
  px(math.floor(cx - r * 0.5) + 1, math.floor(cy - r * 0.6) + 1, WHITE)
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
  leaves(pose.wilt)
  stem(tx, ty + 3, pose.wilt)

  if facing == "S" then
    petals(tx, ty, r, 1, p, pose.wilt)
    blob(tx, ty, r, r, p.face, p.fout); ellipse(tx, ty + r - 3, r - 3, 2, p.face2)
    if pose.mouth == "puff" then
      blob(tx - r + 3, ty + 3, 3, 3, p.face, p.fout); blob(tx + r - 3, ty + 3, 3, 3, p.face, p.fout)
    end
    gloss(tx, ty, r, p)
    eye(tx - 4, ty - 2, pose.eyes, 1); eye(tx + 4, ty - 2, pose.eyes, -1)
    mouth(tx, ty + 4, pose.mouth, p)
  elseif facing == "N" then
    -- 뒤통수: 얼굴 대신 초록 꽃받침
    petals(tx, ty, r, 1, p, pose.wilt)
    blob(tx, ty, r - 2, r - 2, STEM, OUTG)
    for i = 0, 4 do
      local a = math.rad(i * 72 + 90)
      blob(tx + math.floor(math.cos(a) * (r - 3)), ty + math.floor(math.sin(a) * (r - 3)), 2, 2, LEAF, OUTG)
    end
    blob(tx, ty, 3, 3, STEM2, OUTG); px(tx - 1, ty - 1, STEM3)
  else
    -- 옆모습(동쪽 기준): 꽃잎 원판이 세로로 서 있고 얼굴과 주둥이가 앞으로 나온다.
    petals(tx - 3, ty, r, 0.42, p, pose.wilt)
    blob(tx + 2, ty, math.floor(r * 0.72), r - 1, p.face, p.fout)
    ellipse(tx + 1, ty + r - 4, math.floor(r * 0.5), 2, p.face2)
    local front = tx + 2 + math.floor(r * 0.72)
    if pose.mouth == "puff" then
      blob(tx + 2, ty + 3, 4, 4, p.face, p.fout); blob(front + 1, ty + 3, 2, 3, p.face, p.fout)
    elseif pose.mouth == "open" then blob(front + 1, ty + 3, 3, 4, p.face, p.fout) end
    gloss(tx + 2, ty, math.floor(r * 0.8), p)
    eye(tx + 4, ty - 2, pose.eyes, -1)
    mouth(front + (pose.mouth == "small" and -2 or 2), ty + 4, pose.mouth, p)
  end
end

local function debris(stage, p)
  local spots = { { -17, -8 }, { -11, -19 }, { 12, -18 }, { 18, -7 }, { -2, -23 }, { 6, -11 }, { -6, -5 } }
  local k = stage == 2 and 1.1 or 0.8
  for i, s in ipairs(spots) do
    local y = stage == 2 and math.floor(s[2] * 0.35) or math.floor(s[2] * k)
    local leaf = i % 3 == 0
    blob(CX + math.floor(s[1] * k), FOOT - 2 + y, 3, 2, leaf and LEAF or p.petal, leaf and OUTG or p.out)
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

-- 피격 섬광용: 같은 실루엣의 흰색(외곽선은 살짝 어둡게 남겨 모양이 뭉개지지 않게)
local outlines = { [OUTG] = true, [OUTR] = true }
for _, p in pairs(PAL) do outlines[p.out] = true; outlines[p.fout] = true end
local flash = img:clone()
for it in flash:pixels() do
  local v = it()
  if app.pixelColor.rgbaA(v) > 0 then it(outlines[v] and col(222, 218, 232) or WHITE) end
end
flash:saveAs(out .. "/flower_sheet_flash.png")
