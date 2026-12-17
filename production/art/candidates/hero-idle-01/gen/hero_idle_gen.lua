-- 주인공 idle 후보 01 (참고 스타일: 큰 면 + 위 밝고 아래 어두운 분할 + 포인트색 하나).
-- 후보이며 게임 에셋이 아니다. 팔레트·크기는 PROVISIONAL(확정 아님).
-- 규격: 현재 게임 플레이어와 같은 56×56 프레임, PPU 28, 발 피벗 6px.
-- 실행: aseprite -b --script-param out=<폴더> --script hero_idle_gen.lua
local OUT = app.params["out"]
local rgba = app.pixelColor.rgba
local function hex(h)
  return rgba(tonumber(h:sub(1, 2), 16), tonumber(h:sub(3, 4), 16), tonumber(h:sub(5, 6), 16), 255)
end

local W, H = 56, 56
local CX = 28
local LINE = hex("0d0c16")
-- 램프: [1]=그늘, [2]=면, [3]=림(왼쪽 위 빛)
local PALE = { hex("8e8ba8"), hex("b9b6cc"), hex("e4e2ee") }
local DARK = { hex("1b1a2b"), hex("2b2842"), hex("3f3a63") }
local EYE1, EYE2 = hex("fff3b8"), hex("ffc857")
local ACC = { hex("5a3f99"), hex("8f6bd6"), hex("c9b2f5") } -- 코어 포인트색(런타임 틴트 예정, 시험용 보라)

local function grid()
  local g = {}
  for y = 0, H - 1 do g[y] = {} end
  return g
end
local function put(g, x, y, c)
  if x >= 0 and x < W and y >= 0 and y < H then g[y][x] = c end
end
local function has(m, x, y)
  return x >= 0 and y >= 0 and x < W and y < H and m[y][x] ~= nil
end
local function hline(m, y, x1, x2)
  for x = x1, x2 do if x >= 0 and x < W and y >= 0 and y < H then m[y][x] = true end end
end

-- 마스크를 램프로 칠하고 바깥 1px 외곽선을 둔다. topLit 이면 맨 윗줄을 림으로.
local function paint(m, g, ramp)
  for y = 0, H - 1 do
    for x = 0, W - 1 do
      if m[y][x] then
        local c
        if not has(m, x, y - 1) or not has(m, x - 1, y) then
          c = ramp[3]
        elseif not has(m, x + 1, y) or not has(m, x + 2, y) or not has(m, x, y + 1) then
          c = ramp[1]
        else
          c = ramp[2]
        end
        g[y][x] = c
      end
    end
  end
  for y = 0, H - 1 do
    for x = 0, W - 1 do
      if not has(m, x, y) and (has(m, x - 1, y) or has(m, x + 1, y) or has(m, x, y - 1) or has(m, x, y + 1)) then
        g[y][x] = LINE
      end
    end
  end
end

-- 후드: 끝이 꺾여 접히는 날카로운 삼각형
local HOOD = { [9] = 1, [10] = 2, [11] = 2, [12] = 3, [13] = 3, [14] = 4, [15] = 4, [16] = 5, [17] = 5, [18] = 6,
  [19] = 6, [20] = 7, [21] = 7, [22] = 7, [23] = 7, [24] = 7, [25] = 7 }
local FOLD = { { 8, -1, 0 }, { 7, -1, 0 }, { 6, -1, 1 }, { 5, 0, 3 }, { 4, 2, 5 } }
-- 몸통: 어깨에서 아래로 가늘어지는 망토
local CLOAK = { [26] = 4, [27] = 4, [28] = 5, [29] = 6, [30] = 6, [31] = 6, [32] = 6, [33] = 5, [34] = 5, [35] = 5,
  [36] = 5, [37] = 4, [38] = 4, [39] = 4, [40] = 4, [41] = 4, [42] = 3, [43] = 3, [44] = 3, [45] = 3, [46] = 3,
  [47] = 2, [48] = 2, [49] = 2 }
local VOID = { [16] = 3, [17] = 4, [18] = 5, [19] = 5, [20] = 5, [21] = 5, [22] = 5, [23] = 4, [24] = 3 }

local layers = { core = grid(), tail = grid(), cloak = grid(), hood = grid() }

-- 망토
local mCloak = grid()
for y, hw in pairs(CLOAK) do hline(mCloak, y, CX - hw, CX + hw - 1) end
paint(mCloak, layers.cloak, DARK)

-- 후드
local mHood = grid()
for y, hw in pairs(HOOD) do hline(mHood, y, CX - hw, CX + hw - 1) end
for _, f in ipairs(FOLD) do hline(mHood, f[1], CX + f[2], CX + f[3]) end
paint(mHood, layers.hood, PALE)
-- 접힌 끝의 3면: 윗면 가장 밝게, 옆면 그늘
for x = CX + 2, CX + 5 do put(layers.hood, x, 4, PALE[3]) end
for x = CX, CX + 3 do put(layers.hood, x, 5, PALE[3]) end
for x = CX + 4, CX + 5 do put(layers.hood, x, 5, PALE[1]) end

-- 후드 속 그림자 + 눈
for y, hw in pairs(VOID) do
  for x = CX - hw, CX + hw - 1 do put(layers.hood, x, y, LINE) end
end
local function mx(x) return 2 * CX - 1 - x end
local eyes = { { CX - 5, 19, EYE1 }, { CX - 4, 19, EYE1 }, { CX - 3, 20, EYE1 }, { CX - 2, 20, EYE2 } }
for _, e in ipairs(eyes) do
  put(layers.hood, e[1], e[2], e[3])
  put(layers.hood, mx(e[1]), e[2], e[3])
end

-- 꼬리 천: 어깨 뒤에서 왼쪽 아래로 길게 휘어 내려간다(몸과 같은 어두운 램프)
local mTail = grid()
for i = 0, 26 do
  local x = CX - 6 - math.floor(i * 0.75)
  local y = 29 + math.floor(i * 0.62 + (i * i) * 0.006)
  local w = math.max(1, 4 - math.floor(i / 7))
  for k = 0, w - 1 do
    if x >= 0 then mTail[y + k] = mTail[y + k] or {}; mTail[y + k][x] = true end
  end
end
paint(mTail, layers.tail, DARK)

-- 미니 부유 코어
local CUBE = { "...33...", "..3333..", ".333333.", "22233111", "22221111", "22221111", ".222111.", "..2211.." }
local ox, oy = CX + 11, 17
local mCore = grid()
for r = 1, #CUBE do
  for c = 1, 8 do
    local ch = CUBE[r]:sub(c, c)
    if ch ~= "." then
      mCore[oy + r - 1][ox + c - 1] = true
      layers.core[oy + r - 1][ox + c - 1] = ACC[tonumber(ch)]
    end
  end
end
for y = 0, H - 1 do
  for x = 0, W - 1 do
    if not has(mCore, x, y) and (has(mCore, x - 1, y) or has(mCore, x + 1, y) or has(mCore, x, y - 1) or has(mCore, x, y + 1)) then
      layers.core[y][x] = LINE
    end
  end
end

local order = { "core", "tail", "cloak", "hood" }
local function toImage(g)
  local img = Image(W, H)
  for y = 0, H - 1 do for x = 0, W - 1 do if g[y][x] then img:putPixel(x, y, g[y][x]) end end end
  return img
end

local spr = Sprite(W, H)
local lays = { spr.layers[1] }
for i = 2, #order do lays[i] = spr:newLayer() end
local flat = Image(W, H)
for i, name in ipairs(order) do
  lays[i].name = name
  local img = toImage(layers[name])
  spr:newCel(lays[i], spr.frames[1], img, Point(0, 0))
  flat:drawImage(img, Point(0, 0))
end
spr:saveAs(OUT .. "/hero-idle-01.aseprite")
spr:close()
flat:saveAs(OUT .. "/hero-idle-01.png")

-- 확대 미리보기(정수 4배, 최근접)
local S = 4
local big = Image(W * S, H * S)
for y = 0, H - 1 do
  for x = 0, W - 1 do
    local c = flat:getPixel(x, y)
    if app.pixelColor.rgbaA(c) > 0 then
      for dy = 0, S - 1 do for dx = 0, S - 1 do big:putPixel(x * S + dx, y * S + dy, c) end end
    end
  end
end
big:saveAs(OUT .. "/hero-idle-01-x4.png")
print("done")
