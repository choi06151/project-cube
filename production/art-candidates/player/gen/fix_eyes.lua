-- Replaces the PixelLab "visor" band with two vertical eyes (reference sheet look).
-- Originals in pl/ stay untouched; results go to pl_fixed/.
local root = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/art-candidates/player/"
local px = app.pixelColor
local Cy, B = px.rgba(0x56, 0xD4, 0xE8, 255), px.rgba(0x41, 0x98, 0xC6, 255)
local Wh, K = px.rgba(0xEC, 0xDC, 0xDC, 255), px.rgba(0x23, 0x1D, 0x37, 255)
local dirs = { "south", "south-east", "east", "north-east", "north", "north-west", "west", "south-west" }

local function isEye(v) return v == Cy or v == B end

-- largest 8-connected cyan blob inside the head rows (ignores core and floating cubes)
local function visor(img)
  local seen, best = {}, {}
  for y = 10, 34 do
    for x = 0, img.width - 1 do
      if not seen[y * 64 + x] and isEye(img:getPixel(x, y)) then
        local blob, stack = {}, { { x, y } }
        seen[y * 64 + x] = true
        while #stack > 0 do
          local p = table.remove(stack)
          blob[#blob + 1] = p
          for dy = -1, 1 do
            for dx = -1, 1 do
              local nx, ny = p[1] + dx, p[2] + dy
              if nx >= 0 and nx < img.width and ny >= 10 and ny <= 34
                and not seen[ny * 64 + nx] and isEye(img:getPixel(nx, ny)) then
                seen[ny * 64 + nx] = true
                stack[#stack + 1] = { nx, ny }
              end
            end
          end
        end
        if #blob > #best then best = blob end
      end
    end
  end
  return best
end

local function fix(img, dir)
  local blob = visor(img)
  local cols, minx, maxx = {}, 999, -1
  for _, p in ipairs(blob) do
    local x, y = p[1], p[2]
    local c = cols[x] or { top = y, bot = y }
    c.top, c.bot = math.min(c.top, y), math.max(c.bot, y)
    cols[x] = c
    minx, maxx = math.min(minx, x), math.max(maxx, x)
  end
  local width = maxx - minx + 1
  if #blob == 0 or width < 5 then return "kept" end

  -- paint the band back with one flat face colour, then erase the band's inner
  -- outline leftovers (silhouette pixels touch transparency and are preserved)
  for _, p in ipairs(blob) do img:drawPixel(p[1], p[2], Wh) end
  local leftovers = {}
  for _, p in ipairs(blob) do
    for _, d in ipairs({ { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } }) do
      local x, y = p[1] + d[1], p[2] + d[2]
      local v = img:getPixel(x, y)
      if px.rgbaA(v) > 0 and v ~= Wh and v ~= px.rgba(0xC0, 0xA0, 0xBB, 255) then
        local inside = true
        for _, e in ipairs({ { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } }) do
          if px.rgbaA(img:getPixel(x + e[1], y + e[2])) == 0 then inside = false end
        end
        if inside then leftovers[#leftovers + 1] = { x, y } end
      end
    end
  end
  for _, p in ipairs(leftovers) do img:drawPixel(p[1], p[2], Wh) end

  local starts
  if dir == "south" then
    starts = { minx + math.floor(width * 0.18), maxx - math.floor(width * 0.18) - 2 }
  elseif dir == "south-east" or dir == "south-west" then
    starts = { minx + math.floor(width * 0.15), maxx - math.floor(width * 0.15) - 2 }
  else
    starts = { minx + math.floor((width - 3) / 2) }
  end
  for _, sx in ipairs(starts) do
    for x = sx, sx + 2 do
      local c = cols[x]
      if c then
        local mid = math.floor((c.top + c.bot) / 2)
        for y = mid - 3, mid + 4 do
          img:drawPixel(x, y, (y >= mid + 3) and B or Cy)
        end
      end
    end
  end
  return "eyes=" .. #starts
end

local sheet = Sprite(64, 64, ColorMode.RGB)
for i, dir in ipairs(dirs) do
  local img = Image { fromFile = root .. "pl/" .. dir .. ".png" }
  print(dir, fix(img, dir))
  img:saveAs(root .. "pl_fixed/" .. dir .. ".png")
  if i > 1 then sheet:newEmptyFrame() end
  sheet:newCel(sheet.layers[1], i, img, Point(0, 0))
end
for i, dir in ipairs(dirs) do
  local tag = sheet:newTag(i, i)
  tag.name = dir
end
sheet:saveAs(root .. "player_pl_fixed.aseprite")
