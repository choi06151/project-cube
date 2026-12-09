-- 주무기 "나뭇가지" 후보 생성기.
-- 실행: aseprite -b --script-param out=<폴더> --script-param player=<player_sheet_chickxel.png> --script branch_gen.lua
-- 플레이어 시트와 같은 1px 밀도, 같은 외곽선 색(#1f1630), 빛은 왼쪽 위.
local out = app.params.out
local pc = app.pixelColor
local function rgb(h) return pc.rgba((h >> 16) & 255, (h >> 8) & 255, h & 255, 255) end

local OUTLINE = rgb(0x1f1630)
local LIGHT, MID, DARK = rgb(0xd89a62), rgb(0xa5663f), rgb(0x6d3d3b)
local CUT = rgb(0xf3d29c)
local LEAF_L, LEAF_M, LEAF_D = rgb(0xb6e36b), rgb(0x66b857), rgb(0x2f7a58)

local SIZE = 32
-- 쥐는 점(Unity 스프라이트 pivot 후보). 모든 후보가 같다.
local GRIP_X, GRIP_Y = 9, 23

-- 굵기 w 의 선분을 wood 마스크에 찍는다.
local function segment(mask, x0, y0, x1, y1, w)
  local n = math.max(math.abs(x1 - x0), math.abs(y1 - y0))
  for i = 0, n do
    local x = math.floor(x0 + (x1 - x0) * i / n + 0.5)
    local y = math.floor(y0 + (y1 - y0) * i / n + 0.5)
    for dy = 0, w - 1 do
      for dx = 0, w - 1 do
        -- 3px 이상은 모서리를 깎아 대각선이 계단처럼 두꺼워지지 않게 한다.
        if not (w >= 3 and (dx == 0 or dx == w - 1) and (dy == 0 or dy == w - 1)) then
          mask[(y + dy) * SIZE + x + dx] = true
        end
      end
    end
  end
end

local function render(def)
  local img = Image(SIZE, SIZE, ColorMode.RGB)
  local mask = {}
  for _, s in ipairs(def.wood) do segment(mask, table.unpack(s)) end
  local function has(x, y) return x >= 0 and y >= 0 and x < SIZE and y < SIZE and mask[y * SIZE + x] end

  for y = 0, SIZE - 1 do
    for x = 0, SIZE - 1 do
      if has(x, y) then
        local c = MID
        if not has(x - 1, y) or not has(x, y - 1) then c = LIGHT end
        if not has(x + 1, y) or not has(x, y + 1) then c = DARK end
        img:drawPixel(x, y, c)
      end
    end
  end
  for _, p in ipairs(def.bark or {}) do img:drawPixel(p[1], p[2], DARK) end
  for _, p in ipairs(def.cut or {}) do img:drawPixel(p[1], p[2], CUT) end
  for _, leaf in ipairs(def.leaves or {}) do
    local ox, oy = leaf[1], leaf[2]
    for row, line in ipairs(leaf.map) do
      for col = 1, #line do
        local ch = line:sub(col, col)
        local c = ch == "L" and LEAF_L or ch == "M" and LEAF_M or ch == "D" and LEAF_D or nil
        if c then img:drawPixel(ox + col - 1, oy + row - 1, c) end
      end
    end
  end

  -- 4방향 1px 외곽선
  local solid = img:clone()
  local function filled(x, y)
    return x >= 0 and y >= 0 and x < SIZE and y < SIZE and pc.rgbaA(solid:getPixel(x, y)) > 0
  end
  for y = 0, SIZE - 1 do
    for x = 0, SIZE - 1 do
      if not filled(x, y) and (filled(x - 1, y) or filled(x + 1, y) or filled(x, y - 1) or filled(x, y + 1)) then
        img:drawPixel(x, y, OUTLINE)
      end
    end
  end
  return img
end

-- 끝이 뾰족한 잎. 위로 뻗는 것과 왼쪽 위로 뻗는 것.
local LEAF_UP = { "....L", "..LLM", ".LLDM", ".LDMM", ".DMM.", "D...." }
local LEAF_SIDE = { "L.....", ".LLL..", ".LDMM.", "..MDMM", "...MMD" }

local candidates = {
  { name = "branch_a_plain",
    wood = {
      { 5, 26, 11, 20, 3 }, { 11, 20, 15, 18, 3 }, { 15, 18, 23, 9, 3 }, { 23, 9, 25, 5, 2 },
      { 16, 17, 15, 12, 2 },
    },
    bark = { { 12, 21 }, { 18, 16 }, { 19, 15 }, { 22, 12 } },
    cut = { { 6, 27 }, { 15, 12 } },
  },
  { name = "branch_b_fork",
    wood = {
      { 5, 26, 12, 19, 3 }, { 12, 19, 17, 15, 3 },
      { 17, 15, 18, 5, 3 }, { 17, 15, 26, 10, 3 },
      { 18, 9, 14, 6, 2 },
    },
    bark = { { 10, 22 }, { 15, 18 }, { 19, 11 } },
    cut = { { 6, 27 }, { 19, 5 }, { 27, 11 } },
  },
  { name = "branch_c_leaf",
    wood = {
      { 5, 26, 10, 21, 3 }, { 10, 21, 14, 16, 3 }, { 14, 16, 22, 11, 3 }, { 22, 11, 25, 5, 2 },
      { 21, 11, 27, 12, 2 },
    },
    bark = { { 12, 20 }, { 17, 15 }, { 18, 14 } },
    cut = { { 6, 27 } },
    leaves = { { 24, 1, map = LEAF_UP }, { 12, 9, map = LEAF_SIDE } },
  },
}

local sheet = Image{ fromFile = app.params.player }
local BG = rgb(0x86c46a)
local CELL_W, CELL_H = 72, 64
-- 위: 단품 3개(확대 비교용), 아래: 플레이어 정면 대기 프레임의 오른손에 쥔 모습.
local preview = Image(CELL_W * 3, CELL_H * 2, ColorMode.RGB)
preview:clear(BG)

for i, def in ipairs(candidates) do
  local img = render(def)
  local sprite = Sprite(SIZE, SIZE, ColorMode.RGB)
  sprite.cels[1].image = img
  sprite.layers[1].name = "branch"
  local slice = sprite:newSlice(Rectangle(0, 0, SIZE, SIZE))
  slice.name = "grip"
  slice.pivot = Point(GRIP_X, GRIP_Y)
  sprite:saveAs(out .. "/" .. def.name .. ".aseprite")
  sprite:saveCopyAs(out .. "/" .. def.name .. ".png")
  sprite:close()

  local left = (i - 1) * CELL_W
  preview:drawImage(img, Point(left + 20, 16))

  local px, py = left + 4, CELL_H + 6
  local frame = Image(sheet, Rectangle(0, 0, 56, 56))
  preview:drawImage(frame, Point(px, py))
  local handX, handY = 41, 35
  preview:drawImage(img, Point(px + handX - GRIP_X, py + handY - GRIP_Y))
  -- 손을 다시 덮어 그려 "쥔" 것처럼 보이게 한다(손 원형 영역).
  for y = 31, 39 do
    for x = 37, 45 do
      local p = frame:getPixel(x, y)
      if (x - handX) ^ 2 + (y - handY) ^ 2 <= 18 and pc.rgbaA(p) == 255 then
        preview:drawPixel(px + x, py + y, p)
      end
    end
  end
end

preview:resize{ width = preview.width * 6, height = preview.height * 6, method = "nearest" }
preview:saveAs(out .. "/preview.png")
