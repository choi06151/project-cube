-- 채택된 나뭇가지(branch_gen.lua 의 A안)를 쥐고 휘두를 때 쓰는 8방향 시트와 휘두름 궤적.
-- 실행: aseprite -b --script-param out=<Assets/03.Art/Weapons> --script branch_swing_gen.lua
-- 시트: 열 = 가지 끝이 향하는 각도 0,45,...,315 (화면 반시계, 0 = 오른쪽). 쥐는 점 = 칸 가운데.
local out = app.params.out
local pc = app.pixelColor
local function rgb(h, a) return pc.rgba((h >> 16) & 255, (h >> 8) & 255, h & 255, a or 255) end

local OUTLINE = rgb(0x1f1630)
local LIGHT, MID, DARK = rgb(0xd89a62), rgb(0xa5663f), rgb(0x6d3d3b)
local CUT = rgb(0xf3d29c)
local SIZE, C = 57, 28
local GRIP_X, GRIP_Y = 9, 23

-- branch_gen.lua 의 branch_a_plain 과 같은 좌표.
local WOOD = {
  { 5, 26, 11, 20, 3 }, { 11, 20, 15, 18, 3 }, { 15, 18, 23, 9, 3 }, { 23, 9, 25, 5, 2 },
  { 16, 17, 15, 12, 2 },
}
local BARK = { { 12, 21 }, { 18, 16 }, { 19, 15 }, { 22, 12 } }
local CUTS = { { 6, 27 }, { 15, 12 } }

-- turn(도): 원본을 쥐는 점 둘레로 반시계로 돌린 좌표(칸 좌표).
local function place(x, y, turn)
  local a = math.rad(turn)
  local dx, dy = x - GRIP_X, y - GRIP_Y
  local rx = dx * math.cos(a) + dy * math.sin(a)
  local ry = -dx * math.sin(a) + dy * math.cos(a)
  return math.floor(C + rx + 0.5), math.floor(C + ry + 0.5)
end

local function render(turn)
  local img = Image(SIZE, SIZE, ColorMode.RGB)
  local mask = {}
  local function mark(x, y) mask[y * SIZE + x] = true end
  local function has(x, y) return mask[y * SIZE + x] end
  for _, s in ipairs(WOOD) do
    local x0, y0 = place(s[1], s[2], turn)
    local x1, y1 = place(s[3], s[4], turn)
    local w = s[5]
    local n = math.max(math.abs(x1 - x0), math.abs(y1 - y0), 1)
    for i = 0, n do
      local x = math.floor(x0 + (x1 - x0) * i / n + 0.5)
      local y = math.floor(y0 + (y1 - y0) * i / n + 0.5)
      for dy = 0, w - 1 do for dx = 0, w - 1 do
        if not (w >= 3 and (dx == 0 or dx == w - 1) and (dy == 0 or dy == w - 1)) then mark(x + dx, y + dy) end
      end end
    end
  end
  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    if has(x, y) then
      local c = MID
      if not has(x - 1, y) or not has(x, y - 1) then c = LIGHT end
      if not has(x + 1, y) or not has(x, y + 1) then c = DARK end
      img:drawPixel(x, y, c)
    end
  end end
  for _, p in ipairs(BARK) do local x, y = place(p[1], p[2], turn); img:drawPixel(x, y, DARK) end
  for _, p in ipairs(CUTS) do local x, y = place(p[1], p[2], turn); img:drawPixel(x, y, CUT) end
  return img
end

-- 쥐는 점(칸 가운데) 둘레의 90도 회전은 픽셀이 그대로 유지된다.
local function quarter(img)
  local r = Image(SIZE, SIZE, ColorMode.RGB)
  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    r:drawPixel(C + (y - C), C - (x - C), img:getPixel(x, y))
  end end
  return r
end

local function outline(img)
  local solid = img:clone()
  local function filled(x, y)
    return x >= 0 and y >= 0 and x < SIZE and y < SIZE and pc.rgbaA(solid:getPixel(x, y)) > 0
  end
  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    if not filled(x, y) and (filled(x - 1, y) or filled(x + 1, y) or filled(x, y - 1) or filled(x, y + 1)) then
      img:drawPixel(x, y, OUTLINE)
    end
  end end
  return img
end

local sheet = Image(SIZE * 8, SIZE, ColorMode.RGB)
-- 45도 = 원본 그대로, 90도 = 원본을 42도 더 세운 것. 나머지는 이 둘의 90도 회전.
local diagonal, upright = render(0), render(42)
for quarterTurn = 0, 3 do
  sheet:drawImage(outline(diagonal:clone()), Point((quarterTurn * 2 + 1) * SIZE, 0))
  sheet:drawImage(outline(upright:clone()), Point((((quarterTurn * 2 + 2) % 8)) * SIZE, 0))
  diagonal, upright = quarter(diagonal), quarter(upright)
end
sheet:saveAs(out .. "/weapon_branch_swing.png")

-- 휘두름 궤적: 동쪽을 향한 초승달. 다른 방향은 90도씩 돌려 쓴다. 중심 = 캐릭터 손 높이.
local A = 65
local arc = Image(A, A, ColorMode.RGB)
local mid = 32
for y = 0, A - 1 do for x = 0, A - 1 do
  local dx, dy = x - mid, mid - y
  local d = math.sqrt(dx * dx + dy * dy)
  local angle = math.deg(math.atan(dy, dx))
  if math.abs(angle) <= 75 then
    local taper = 1 - (math.abs(angle) / 75) ^ 2
    local outer, inner = 30, 30 - 8 * taper
    if d <= outer and d >= inner then
      local edge = d > outer - 2
      arc:drawPixel(x, y, edge and rgb(0xffffff, 235) or rgb(0xfff1c4, 150))
    end
  end
end end
arc:saveAs(out .. "/swing_arc.png")
