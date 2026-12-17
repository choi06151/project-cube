-- 주인공 실루엣 후보 3종(A 모서리 후드 / B 늘어진 후드 / C 절단 후드). 후보이며 Assets 에 넣지 않는다.
-- 실행: aseprite -b --script hero_sil_gen.lua --script-param out=<출력 폴더>
-- 팔레트는 PROVISIONAL(확정 아님): 그림자 4단 + 눈 2색 + 코어 회색 4단.
local OUT = app.params["out"]
local rgba = app.pixelColor.rgba
local function hex(h)
  return rgba(tonumber(h:sub(1, 2), 16), tonumber(h:sub(3, 4), 16), tonumber(h:sub(5, 6), 16), 255)
end

local C = { hex("0b0a14"), hex("1a1730"), hex("2c2850"), hex("453f78") } -- 1 가장 어두움(외곽선·그림자 속) .. 4 림
local E1, E2 = hex("fff3b8"), hex("ffc857")
local G = { hex("5b5b66"), hex("8e8e9a"), hex("c4c4cf"), hex("f0f0f5") }
local W, H = 32, 32

local function newGrid()
  local g = {}
  for y = 0, H - 1 do g[y] = {} end
  return g
end
local function newMask() return newGrid() end

local function put(g, x, y, c)
  if x >= 0 and x < W and y >= 0 and y < H then g[y][x] = c end
end
local function has(m, x, y)
  if x < 0 or y < 0 or x >= W or y >= H then return false end
  return m[y][x] ~= nil
end

local function hline(m, y, x1, x2)
  for x = x1, x2 do
    if x >= 0 and x < W and y >= 0 and y < H then m[y][x] = true end
  end
end

-- 마스크 → 4단 음영 + 바깥 외곽선(C1)
local function shadeMask(m, g)
  for y = 0, H - 1 do
    for x = 0, W - 1 do
      if m[y][x] then
        local c
        if not has(m, x, y - 1) or not has(m, x - 1, y) then
          c = C[4]
        elseif not has(m, x + 1, y) or not has(m, x + 2, y) or not has(m, x, y + 1) then
          c = C[2]
        else
          c = C[3]
        end
        g[y][x] = c
      end
    end
  end
  for y = 0, H - 1 do
    for x = 0, W - 1 do
      if not has(m, x, y) then
        if has(m, x - 1, y) or has(m, x + 1, y) or has(m, x, y - 1) or has(m, x, y + 1) then
          g[y][x] = C[1]
        end
      end
    end
  end
end

local HOOD = { [4] = 1, [5] = 2, [6] = 3, [7] = 3, [8] = 4, [9] = 5, [10] = 5, [11] = 6, [12] = 6, [13] = 6 }
local CLOAK = { [14] = 4, [15] = 4, [16] = 5, [17] = 6, [18] = 6, [19] = 6, [20] = 7, [21] = 7, [22] = 7,
  [23] = 7, [24] = 7, [25] = 7, [26] = 7, [27] = 7 }
local VOID = { [9] = 3, [10] = 4, [11] = 4, [12] = 4, [13] = 3 }

local function copy(t) local r = {} for k, v in pairs(t) do r[k] = v end return r end

-- variant: "A" 모서리 후드, "B" 늘어진 후드, "C" 절단 후드
local function drawHero(variant, pose)
  local dash = pose == "dash"
  local lean = dash and 0.3 or 0
  local cx = dash and 12 or 14
  local sgn = dash and -1 or 1 -- 후드 끝이 휘는 방향(대시는 진행 반대쪽)
  local function sh(y) return math.floor((27 - y) * lean + 0.5) end

  local hood, cloak, extras = copy(HOOD), copy(CLOAK), {}
  local notches = {}
  local shards = {}
  if variant == "A" then
    cloak[25] = 7; cloak[26] = 6; cloak[27] = 5
    extras = { { 3, -1, 0 }, { 2, -1, 1 }, { 1, 0, 4 }, { 0, 2, 5 } }
  elseif variant == "B" then
    extras = { { 3, -1, 0 }, { 2, -1, 0 }, { 2, 3, 4 }, { 1, -1, 4 }, { 3, 3, 4 }, { 4, 3, 4 }, { 5, 3, 4 },
      { 6, 3, 4 }, { 7, 3, 4 } }
    notches = { { 26, -3 }, { 27, -3 }, { 26, 2 }, { 27, 2 } }
    shards = { { 29, -4, -3 }, { 30, -4, -3 }, { 30, 3, 4 }, { 31, 3, 4 } }
  else -- C
    hood[4] = 2; hood[5] = 3
    cloak[14] = 5; cloak[15] = 8; cloak[16] = 8; cloak[17] = 7
    cloak[26] = 7; cloak[27] = 6
  end

  local mBody = newMask()
  for y, hw in pairs(hood) do hline(mBody, y, cx + sh(y) - hw, cx + sh(y) + hw - 1) end
  for y, hw in pairs(cloak) do hline(mBody, y, cx + sh(y) - hw, cx + sh(y) + hw - 1) end
  for _, e in ipairs(extras) do
    local y, x1, x2 = e[1], e[2], e[3]
    if sgn < 0 then x1, x2 = -x2, -x1 end
    hline(mBody, y, cx + sh(y) + x1, cx + sh(y) + x2)
  end
  for _, n in ipairs(notches) do
    local y, dx = n[1], n[2]
    for k = 0, 1 do
      local x = cx + sh(y) + dx + k
      if x >= 0 and x < W then mBody[y][x] = nil end
    end
  end
  local mShard = newMask()
  for _, s in ipairs(shards) do hline(mShard, s[1], cx + s[2], cx + s[3]) end
  for y = 0, H - 1 do for x = 0, W - 1 do if mShard[y][x] then mBody[y][x] = true end end end

  local body = newGrid()
  shadeMask(mBody, body)
  if variant == "C" then
    for x = 0, W - 1 do if mBody[4][x] then body[4][x] = C[4] end end
  end

  -- 후드 속 그림자와 눈
  local face = dash and 1 or 0
  for y, hw in pairs(VOID) do
    for x = cx + sh(y) + face - hw, cx + sh(y) + face + hw - 1 do put(body, x, y, C[1]) end
  end
  local lx, rx = cx - 3, cx + 1
  if dash then lx, rx = cx - 1, cx + 2 end
  for _, ex in ipairs({ lx, rx }) do
    for k = 0, 1 do
      put(body, ex + k + sh(10), 10, E1)
      put(body, ex + k + sh(11), 11, E1)
      put(body, ex + k + sh(12), 12, E2)
    end
  end

  -- 꼬리 천(속도감): 몸과 같은 그림자 색, 군계 색 아님
  local mTail = newMask()
  local nx, ny = cx + sh(15) - 3, 14
  local L = dash and 17 or 8
  for i = 0, L do
    local yc
    if dash then
      yc = ny - math.floor(i * 0.1) + math.floor(math.sin(i * 0.6) * 1.5 + 0.5)
    else
      yc = ny + math.floor(i * 0.5)
    end
    local w = dash and math.max(2, 5 - math.floor(i / 4)) or math.max(2, 4 - math.floor(i / 3))
    for k = 0, w - 1 do put(mTail, nx - i, yc + k, true) end
  end
  local tail = newGrid()
  shadeMask(mTail, tail)

  -- 미니 부유 삼면 코어(군계 색 틴트 전 회색 램프)
  local CUBE = {
    "...44...",
    "..4444..",
    ".444444.",
    "33344222",
    "33332222",
    "33332222",
    ".333222.",
    "..3322..",
  }
  local cx0, cy0 = 22, 8
  if dash then cx0, cy0 = 2, 2 end
  local mCore = newMask()
  for r = 1, #CUBE do
    for c = 1, 8 do
      if CUBE[r]:sub(c, c) ~= "." then mCore[cy0 + r - 1][cx0 + c - 1] = true end
    end
  end
  local core = newGrid()
  for r = 1, #CUBE do
    for c = 1, 8 do
      local ch = CUBE[r]:sub(c, c)
      if ch ~= "." then core[cy0 + r - 1][cx0 + c - 1] = G[tonumber(ch)] end
    end
  end
  for y = 0, H - 1 do
    for x = 0, W - 1 do
      if not has(mCore, x, y) and (has(mCore, x - 1, y) or has(mCore, x + 1, y) or has(mCore, x, y - 1) or has(mCore, x, y + 1)) then
        core[y][x] = C[1]
      end
    end
  end

  return { core = core, tail = tail, body = body }
end

local function flatten(layers)
  local g = newGrid()
  for _, name in ipairs({ "core", "tail", "body" }) do
    for y = 0, H - 1 do for x = 0, W - 1 do if layers[name][y][x] then g[y][x] = layers[name][y][x] end end end
  end
  return g
end

local function toImage(grid)
  local img = Image(W, H)
  for y = 0, H - 1 do for x = 0, W - 1 do if grid[y][x] then img:putPixel(x, y, grid[y][x]) end end end
  return img
end

local variants = { "A", "B", "C" }
local poses = { "idle", "dash" }
local data = {}

for _, v in ipairs(variants) do
  data[v] = {}
  local spr = Sprite(W, H)
  spr:newFrame()
  local l1 = spr.layers[1]; l1.name = "core"
  local l2 = spr:newLayer(); l2.name = "tail"
  local l3 = spr:newLayer(); l3.name = "body"
  for fi, pose in ipairs(poses) do
    local layers = drawHero(v, pose)
    data[v][pose] = layers
    spr:newCel(l1, spr.frames[fi], toImage(layers.core), Point(0, 0))
    spr:newCel(l2, spr.frames[fi], toImage(layers.tail), Point(0, 0))
    spr:newCel(l3, spr.frames[fi], toImage(layers.body), Point(0, 0))
  end
  local t1 = spr:newTag(1, 1); t1.name = "idle"
  local t2 = spr:newTag(2, 2); t2.name = "dash"
  spr:saveAs(OUT .. "/hero-sil-" .. v .. ".aseprite")
  spr:close()
end

-- 비교 시트: 정수 배율 최근접
local S = 6
local cell = W * S
local GAP = 24
local candW = cell * 2
local sheetW = candW * 3 + GAP * 2
local rowH = cell
local realRowH = W * 3 + 16
local sheetH = rowH * 3 + realRowH
local sheet = Image(sheetW, sheetH)

local function fill(ox, oy, w, h, c)
  for y = oy, oy + h - 1 do for x = ox, ox + w - 1 do sheet:putPixel(x, y, c) end end
end
local function blit(grid, ox, oy, s, bg, solid)
  if bg then fill(ox, oy, W * s, H * s, bg) end
  for y = 0, H - 1 do
    for x = 0, W - 1 do
      local c = grid[y][x]
      if c then
        fill(ox + x * s, oy + y * s, s, s, solid or c)
      end
    end
  end
end

fill(0, 0, sheetW, sheetH, hex("888888"))
local grass, cave, silbg, silc = hex("9cc47a"), hex("15131f"), hex("d8d8d8"), hex("20202a")

local function block()
  local g = newGrid()
  local top, left, right = hex("7fb069"), hex("8a6a4a"), hex("6a4f38")
  for x = 0, 7 do
    for y = math.floor(x / 2) + 4, math.floor(x / 2) + 11 do g[y][x] = left end
  end
  for x = 8, 15 do
    for y = math.floor((15 - x) / 2) + 4, math.floor((15 - x) / 2) + 11 do g[y][x] = right end
  end
  local hws = { 2, 4, 6, 8, 8, 6, 4, 2 }
  for y = 0, 7 do
    for x = 8 - hws[y + 1], 7 + hws[y + 1] do g[y][x] = top end
  end
  return g
end
local blockGrid = block()

for i, v in ipairs(variants) do
  local ox = (i - 1) * (candW + GAP)
  for pi, pose in ipairs(poses) do
    local fl = flatten(data[v][pose])
    local cxp = ox + (pi - 1) * cell
    blit(fl, cxp, 0, S, grass)
    blit(fl, cxp, rowH, S, cave)
    blit(fl, cxp, rowH * 2, S, silbg, silc)
    -- 실제 표시 크기(정수 3배): 블록 - idle - dash - 블록
  end
  local ry = rowH * 3 + 8
  fill(ox, ry - 8, candW, realRowH, hex("9cc47a"))
  blit(blockGrid, ox + 4, ry + 24, 3, nil)
  blit(flatten(data[v].idle), ox + 56, ry, 3, nil)
  blit(flatten(data[v].dash), ox + 56 + 96, ry, 3, nil)
  blit(blockGrid, ox + 56 + 192 + 4, ry + 24, 3, nil)
end

sheet:saveAs(OUT .. "/hero-sil-compare.png")
print("done")
