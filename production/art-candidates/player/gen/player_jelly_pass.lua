-- 플레이어 시트를 젤리 결로 맞추는 후처리(디렉터 요청 2026-12-10, slime_jelly_gen.lua·flower_jelly_gen.lua 와 같은 결).
-- 모양·위치는 한 픽셀도 옮기지 않는다(무기 손 위치 PlayerWeaponView 가 이 시트 좌표에 묶여 있다). 색만 바꾼다:
--   1) 짙은 외곽선을 닿은 면의 색조를 띤 짙은 색으로(크림색 면 → 짙은 자주, 파란 면 → 짙은 남색)
--   2) 머리 같은 큰 밝은 면에 위쪽 왼쪽 광택과 반짝임, 아래쪽 안쪽에 한 줄 번지는 빛(rim)
-- 실행: aseprite -b --script-param src=<원본 png> --script-param out=<저장 png> --script player_jelly_pass.lua
local src, outPath = app.params["src"], app.params["out"]
local rgba, A = app.pixelColor.rgba, app.pixelColor.rgbaA
local R, G, B = app.pixelColor.rgbaR, app.pixelColor.rgbaG, app.pixelColor.rgbaB

local SIZE, COLS, ROWS = 56, 35, 4
local img = Image{ fromFile = src }
local out = img:clone()

local OUTLINE_RGB = { 31, 22, 48 }
local CREAM_OUT = { 62, 36, 88 }      -- 크림색 면에 닿은 외곽선
local BLUE_OUT = { 16, 54, 116 }      -- 파란 면에 닿은 외곽선
local WHITE = { 255, 255, 255 }
local RIM = { 248, 214, 238 }         -- 아래쪽 안쪽에 번지는 분홍빛

local function get(x, y)
  if x < 0 or y < 0 or x >= img.width or y >= img.height then return 0 end
  return img:getPixel(x, y)
end
local function isOutline(c) return A(c) > 0 and R(c) == OUTLINE_RGB[1] and G(c) == OUTLINE_RGB[2] and B(c) == OUTLINE_RGB[3] end
local function luma(c) return (R(c) * 3 + G(c) * 6 + B(c)) / 10 end
local function isCream(c)
  return A(c) == 255 and luma(c) > 195 and math.abs(R(c) - B(c)) < 30 and not isOutline(c)
end
local function isBlue(c) return A(c) == 255 and B(c) > 150 and R(c) < 110 end

-- 1) 외곽선 색조
for y = 0, img.height - 1 do
  for x = 0, img.width - 1 do
    local c = get(x, y)
    if isOutline(c) then
      local cream, blue = false, false
      for dy = -1, 1 do for dx = -1, 1 do
        local n = get(x + dx, y + dy)
        if isCream(n) then cream = true elseif isBlue(n) then blue = true end
      end end
      local t = cream and CREAM_OUT or (blue and BLUE_OUT or nil)
      if t then out:drawPixel(x, y, rgba(t[1], t[2], t[3], A(c))) end
    end
  end
end

-- 2) 칸마다 큰 밝은 면(머리)을 찾아 광택을 얹는다. 흩어진 조각(구름 프레임)은 작아서 걸러진다.
local function paint(x, y, t) -- 크림색인 자리에만 칠해 눈·외곽선을 덮지 않는다
  if isCream(get(x, y)) then out:drawPixel(x, y, rgba(t[1], t[2], t[3], 255)) end
end

for row = 0, ROWS - 1 do
  for col = 0, COLS - 1 do
    local ox, oy = col * SIZE, row * SIZE
    local seen = {}
    for y0 = 0, SIZE - 1 do
      for x0 = 0, SIZE - 1 do
        local key = y0 * SIZE + x0
        if not seen[key] and isCream(get(ox + x0, oy + y0)) then
          -- 4방향 연결 성분
          local stack, cells = { { x0, y0 } }, {}
          seen[key] = true
          while #stack > 0 do
            local p = table.remove(stack)
            cells[#cells + 1] = p
            for _, d in ipairs({ { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } }) do
              local nx, ny = p[1] + d[1], p[2] + d[2]
              if nx >= 0 and ny >= 0 and nx < SIZE and ny < SIZE and not seen[ny * SIZE + nx]
                  and isCream(get(ox + nx, oy + ny)) then
                seen[ny * SIZE + nx] = true
                stack[#stack + 1] = { nx, ny }
              end
            end
          end
          if #cells >= 180 then
            local minX, minY, maxX = SIZE, SIZE, 0
            local bottom = {}
            for _, p in ipairs(cells) do
              minX, minY, maxX = math.min(minX, p[1]), math.min(minY, p[2]), math.max(maxX, p[1])
              if not bottom[p[1]] or p[2] > bottom[p[1]] then bottom[p[1]] = p[2] end
            end
            -- 아래쪽 안쪽 한 줄 번지는 빛
            for x, yb in pairs(bottom) do
              if yb - 1 >= minY + 3 then paint(ox + x, oy + yb - 1, RIM) end
            end
            -- 위쪽 왼쪽 광택: 윗줄 가까이 가로 4칸 + 세로 2칸, 그리고 반짝임 한 점
            for i = 0, 3 do paint(ox + minX + 3 + i, oy + minY + 2, WHITE) end
            paint(ox + minX + 3, oy + minY + 3, WHITE)
            paint(ox + minX + 3, oy + minY + 4, WHITE)
            paint(ox + maxX - 3, oy + minY + 3, WHITE)
          end
        end
      end
    end
  end
end

out:saveAs(outPath)
