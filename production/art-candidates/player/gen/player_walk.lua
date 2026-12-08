-- Player v3: v1 design kept, idle(4) + walk(8) in 4 directions.
-- Layers: shadow / cubes / body, so particles can be hidden or replaced by VFX later.
-- Run: aseprite -b --script player_walk.lua
local root = "C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/art-candidates/player/"
local W, H = 64, 64
local OX, OY = 8, 8
local px = app.pixelColor

local function hex(s, a)
  return px.rgba(tonumber(s:sub(2, 3), 16), tonumber(s:sub(4, 5), 16), tonumber(s:sub(6, 7), 16), a or 255)
end
local K, N, B, Cy, Wh, W2, L, P =
  hex "#231D37", hex "#342449", hex "#4198C6", hex "#56D4E8",
  hex "#ECDCDC", hex "#F8F0F0", hex "#C0A0BB", hex "#805E8F"

local function rect(img, x, y, w, h, col)
  for j = y, y + h - 1 do
    for i = x, x + w - 1 do
      local X, Y = i + OX, j + OY
      if X >= 0 and Y >= 0 and X < W and Y < H then img:drawPixel(X, Y, col) end
    end
  end
end
local function dot(img, x, y, col) rect(img, x, y, 1, 1, col) end

local function hand(img, x, y, far)
  rect(img, x, y, 5, 5, K)
  rect(img, x + 1, y + 1, 3, 3, far and L or Wh)
  rect(img, x + 1, y + 3, 3, 1, far and P or L)
  rect(img, x + 3, y + 1, 1, 3, far and P or L)
end
local function foot(img, x, y, far)
  rect(img, x, y, 6, 5, K)
  rect(img, x + 1, y + 1, 4, 3, far and L or Wh)
  rect(img, x + 1, y + 3, 4, 1, far and P or L)
end

local function drawFront(img, p, back)
  local bd, hd = p.bd or 0, p.hd or 0
  local lfy, rfy = p.lfy or 0, p.rfy or 0
  rect(img, 19, 35 + bd, 3, 4 - bd + lfy, N); rect(img, 26, 35 + bd, 3, 4 - bd + rfy, N)
  foot(img, 17, 39 + lfy); foot(img, 25, 39 + rfy)
  local by = 26 + bd
  rect(img, 19, by, 10, 10, K); rect(img, 20, by + 1, 8, 8, N)
  rect(img, 21, by - 1, 6, 2, N)
  if back then
    rect(img, 23, by + 3, 2, 3, B); dot(img, 23, by + 4, Cy)
  else
    rect(img, 22, by + 3, 4, 4, B); rect(img, 23, by + 4, 2, 2, Cy)
  end
  hand(img, 13, 28 + bd + (p.lhy or 0)); hand(img, 30, 28 + bd + (p.rhy or 0))
  local hx, hy = 14, 11 + hd
  rect(img, hx, hy, 20, 15, K); rect(img, hx + 1, hy + 1, 18, 13, Wh)
  rect(img, hx + 2, hy + 1, 16, 1, W2)
  rect(img, hx + 17, hy + 1, 2, 13, L); rect(img, hx + 1, hy + 12, 18, 2, L)
  dot(img, hx + 17, hy + 12, P); dot(img, hx + 18, hy + 12, P); dot(img, hx + 18, hy + 11, P)
  if back then
    rect(img, hx + 1, hy + 1, 2, 13, L)
  else
    rect(img, hx + 4, hy + 5, 2, 4, Cy); rect(img, hx + 14, hy + 5, 2, 4, Cy)
    rect(img, hx + 4, hy + 8, 2, 1, B); rect(img, hx + 14, hy + 8, 2, 1, B)
    dot(img, hx + 9, hy + 10, P); dot(img, hx + 10, hy + 10, P)
    dot(img, hx + 8, hy + 9, P); dot(img, hx + 11, hy + 9, P)
  end
end

local function drawSide(img, p)
  local bd, hd = p.bd or 0, p.hd or 0
  local ffx, ffy, nfx, nfy = p.ffx or -1, p.ffy or 0, p.nfx or 1, p.nfy or 0
  local function leg(fx, fy, col)
    -- slanted leg from hip to foot so the foot never detaches
    local top, bottom = 35 + bd, 39 + fy
    for y = top, bottom do
      local t = (y - top) / math.max(1, bottom - top)
      rect(img, math.floor(22.5 + (fx + 1 - 22.5) * t + 0.5), y, 3, 1, col)
    end
  end
  leg(20 + ffx, ffy, K); foot(img, 20 + ffx, 39 + ffy, true)
  hand(img, 21 + (p.fhx or 0), 28 + bd, true)
  local by = 26 + bd
  rect(img, 20, by, 8, 10, K); rect(img, 21, by + 1, 6, 8, N)
  rect(img, 22, by - 1, 5, 2, N)
  rect(img, 25, by + 3, 2, 1, B); rect(img, 25, by + 6, 2, 1, B); rect(img, 25, by + 4, 2, 2, Cy)
  leg(20 + nfx, nfy, N); foot(img, 20 + nfx, 39 + nfy)
  hand(img, 21 + (p.nhx or 0), 28 + bd)
  local hx, hy = 15, 11 + hd
  rect(img, hx, hy, 18, 15, K); rect(img, hx + 1, hy + 1, 16, 13, Wh)
  rect(img, hx + 4, hy + 1, 12, 1, W2)
  rect(img, hx + 1, hy + 1, 3, 13, L); rect(img, hx + 1, hy + 12, 16, 2, L)
  dot(img, hx + 1, hy + 12, P); dot(img, hx + 2, hy + 12, P); dot(img, hx + 1, hy + 11, P)
  rect(img, hx + 11, hy + 5, 2, 4, Cy); rect(img, hx + 11, hy + 8, 2, 1, B)
  dot(img, hx + 13, hy + 10, P); dot(img, hx + 14, hy + 10, P)
end

-- floating cubes: gentle bob in place instead of the fast orbit of v1
local function drawCubes(img, dir, i, n)
  local spots = (dir == "E") and { { 4, 20 }, { 6, 33 }, { 10, 8 } } or { { 39, 25 }, { 6, 32 }, { 8, 12 } }
  for k = 1, 3 do
    local x = spots[k][1]
    local y = spots[k][2] + math.floor(1.4 * math.sin((i - 1) / n * 2 * math.pi + k * 2.1) + 0.5)
    local size, face, edge = 5, Wh, L
    if k == 2 then size, face, edge = 4, Cy, B elseif k == 3 then size, face, edge = 3, L, P end
    rect(img, x, y, size, size, face)
    rect(img, x, y + size - 1, size, 1, edge); rect(img, x + size - 1, y, 1, size, edge)
  end
end

-- poses ---------------------------------------------------------------
local function idlePose(i)
  local d = ({ 0, 0, 1, 1 })[i]
  local h = ({ 0, 1, 1, 0 })[i]
  return { hd = h, lhy = d, rhy = d }
end

local BOB = { 0, -1, -1, 0, 0, -1, -1, 0 }
local function walkPose(dir, i)
  local p = { bd = BOB[i], hd = BOB[(i - 2) % 8 + 1] } -- head lags one frame
  if dir == "E" then
    local x = { 4, 2, -1, -3, -4, -2, 1, 3 }
    p.nfx, p.ffx = x[i], x[(i + 3) % 8 + 1]
    p.nfy = ({ 0, 0, 0, 0, -1, -3, -3, -1 })[i]
    p.ffy = ({ -1, -3, -3, -1, 0, 0, 0, 0 })[i]
    -- near hand stays behind the chest core so the core does not flicker
    p.nhx = ({ -4, -3, -2, -1, 0, -1, -2, -3 })[i]
    p.fhx = ({ 3, 2, 0, -2, -3, -2, 0, 2 })[i]
  else
    p.lfy = ({ -1, -3, -3, -1, 0, 0, 0, 0 })[i]
    p.rfy = ({ 0, 0, 0, 0, -1, -3, -3, -1 })[i]
    p.lhy = ({ 0, -1, -1, 0, 1, 2, 2, 1 })[i]
    p.rhy = ({ 1, 2, 2, 1, 0, -1, -1, 0 })[i]
  end
  return p
end

local function mirror(img)
  local o = Image(W, H, ColorMode.RGB)
  for y = 0, H - 1 do
    for x = 0, W - 1 do o:drawPixel(W - 1 - x, y, img:getPixel(x, y)) end
  end
  return o
end

local function render(dir, action, i, n)
  local d = (dir == "W") and "E" or dir
  local shadow, cubes, body = Image(W, H, ColorMode.RGB), Image(W, H, ColorMode.RGB), Image(W, H, ColorMode.RGB)
  local pose = (action == "idle") and idlePose(i) or walkPose(d, i)
  local half = (pose.bd == -1) and 7 or 8
  rect(shadow, 24 - half, 43, half * 2, 2, hex("#231D37", 110))
  rect(shadow, 26 - half, 45, half * 2 - 4, 1, hex("#231D37", 110))
  drawCubes(cubes, d, i, n)
  if d == "E" then drawSide(body, pose) else drawFront(body, pose, d == "N") end
  if dir == "W" then shadow, cubes, body = mirror(shadow), mirror(cubes), mirror(body) end
  return { shadow, cubes, body }
end

-- build ---------------------------------------------------------------
local spr = Sprite(W, H, ColorMode.RGB)
local layers = { spr.layers[1], spr:newLayer(), spr:newLayer() }
layers[1].name, layers[2].name, layers[3].name = "shadow", "cubes", "body"
local ACTIONS = { { "idle", 4, 0.22 }, { "walk", 8, 0.09 } }
local frameNo, tags, walkFrames = 0, {}, {}
for _, dir in ipairs({ "S", "E", "N", "W" }) do
  for _, a in ipairs(ACTIONS) do
    local first = frameNo + 1
    for i = 1, a[2] do
      frameNo = frameNo + 1
      if frameNo > 1 then spr:newEmptyFrame() end
      local imgs = render(dir, a[1], i, a[2])
      for l = 1, 3 do spr:newCel(layers[l], frameNo, imgs[l], Point(0, 0)) end
      spr.frames[frameNo].duration = a[3]
      if a[1] == "walk" then
        walkFrames[dir] = walkFrames[dir] or {}
        walkFrames[dir][i] = imgs
      end
    end
    tags[#tags + 1] = { dir .. "_" .. a[1], first, frameNo }
  end
end
for _, t in ipairs(tags) do
  local tg = spr:newTag(t[2], t[3])
  tg.name = t[1]
end
spr:saveAs(root .. "player_v3.aseprite")

-- previews: animated gif (S E N W side by side) and a still contact sheet
local gif = Sprite(W * 4, H, ColorMode.RGB)
local contact = Image(W * 8, H * 4, ColorMode.RGB)
contact:clear(hex "#464B64")
for i = 1, 8 do
  if i > 1 then gif:newEmptyFrame() end
  local frame = Image(W * 4, H, ColorMode.RGB)
  frame:clear(hex "#464B64")
  for col, dir in ipairs({ "S", "E", "N", "W" }) do
    for l = 1, 3 do
      frame:drawImage(walkFrames[dir][i][l], Point((col - 1) * W, 0))
      contact:drawImage(walkFrames[dir][i][l], Point((i - 1) * W, (col - 1) * H))
    end
  end
  gif:newCel(gif.layers[1], i, frame, Point(0, 0))
  gif.frames[i].duration = 0.09
end
gif:resize(W * 4 * 5, H * 5)
gif:saveCopyAs(root .. "walk_v3.gif")
contact:resize(W * 8 * 3, H * 4 * 3)
contact:saveAs(root .. "walk_v3_frames.png")
print("frames", frameNo)
