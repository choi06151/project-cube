-- Player body sprite generator (candidate art, outside Assets). Run:
--   aseprite -b --script player_gen.lua
-- Frame 64x64, character feet bottom at y=51 (center x=32). All sizes PROVISIONAL.
local W, H = 64, 64
local OX, OY = 8, 8
local px = app.pixelColor

local function hex(s)
  return px.rgba(tonumber(s:sub(2, 3), 16), tonumber(s:sub(4, 5), 16), tonumber(s:sub(6, 7), 16), 255)
end
local K, N, B, Cy, Wh, W2, L, P =
  hex "#231D37", hex "#342449", hex "#4198C6", hex "#56D4E8",
  hex "#ECDCDC", hex "#F8F0F0", hex "#C0A0BB", hex "#805E8F"

local function newImg() return Image(W, H, ColorMode.RGB) end

local function rect(img, x, y, w, h, col)
  for j = y, y + h - 1 do
    for i = x, x + w - 1 do
      local X, Y = i + OX, j + OY
      if X >= 0 and Y >= 0 and X < W and Y < H then img:drawPixel(X, Y, col) end
    end
  end
end
local function dot(img, x, y, col) rect(img, x, y, 1, 1, col) end

local function rnd(i, k)
  local v = math.sin(i * 12.9898 + k * 78.233) * 43758.5453
  return v - math.floor(v)
end

-- parts ---------------------------------------------------------------
local function hand(img, x, y, s, far)
  rect(img, x, y, s + 2, s + 2, K)
  rect(img, x + 1, y + 1, s, s, far and L or Wh)
  rect(img, x + 1, y + s, s, 1, far and P or L)
  rect(img, x + s, y + 1, 1, s, far and P or L)
end
local function foot(img, x, y, far)
  rect(img, x, y, 6, 5, K)
  rect(img, x + 1, y + 1, 4, 3, far and L or Wh)
  rect(img, x + 1, y + 3, 4, 1, far and P or L)
end

local function orbit(img, phase)
  for k = 0, 2 do
    local a = phase + k * 2.0944
    local x = 22 + math.floor(19 * math.cos(a) + 0.5)
    local y = 24 + math.floor(11 * math.sin(a) + 0.5)
    if k == 0 then
      rect(img, x, y, 5, 5, Wh); rect(img, x, y + 4, 5, 1, L); rect(img, x + 4, y, 1, 5, L)
    elseif k == 1 then
      rect(img, x, y, 4, 4, Cy); rect(img, x, y + 3, 4, 1, B); rect(img, x + 3, y, 1, 4, B)
    else
      rect(img, x, y, 3, 3, L); rect(img, x, y + 2, 3, 1, P); rect(img, x + 2, y, 1, 3, P)
    end
  end
end

local function g(p, k, d) local v = p[k]; if v == nil then return d end; return v end

local function drawFront(img, p, back)
  local lean, bd, hd = g(p, "lean", 0), g(p, "bd", 0), g(p, "hd", 0)
  rect(img, 19, 35, 3, 5, N); rect(img, 26, 35, 3, 5, N)
  foot(img, 17 + g(p, "lfx", 0), 39 + g(p, "lfy", 0))
  foot(img, 25 + g(p, "rfx", 0), 39 + g(p, "rfy", 0))
  local bx, by = 19 + lean, 26 + bd
  rect(img, bx, by, 10, 10, K); rect(img, bx + 1, by + 1, 8, 8, N)
  if back then
    rect(img, bx + 4, by + 3, 2, 3, B); dot(img, bx + 4, by + 4, Cy)
  else
    rect(img, bx + 3, by + 3, 4, 4, B); rect(img, bx + 4, by + 4, 2, 2, Cy)
  end
  local ls, rs = g(p, "lfs", 3), g(p, "rfs", 3)
  hand(img, 13 + lean + g(p, "lhx", 0) - (ls - 3), 28 + bd + g(p, "lhy", 0), ls)
  hand(img, 30 + lean + g(p, "rhx", 0), 28 + bd + g(p, "rhy", 0), rs)
  local hx, hy = 14 + lean, 11 + hd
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
  local lean, bd, hd = g(p, "lean", 0), g(p, "bd", 0), g(p, "hd", 0)
  rect(img, 21, 35, 3, 5, N); rect(img, 25, 35, 3, 5, N)
  foot(img, 18 + g(p, "ffx", 0), 39 + g(p, "ffy", 0), true)
  local bx, by = 20 + lean, 26 + bd
  hand(img, bx + 1 + g(p, "fhx", 0), 28 + bd + g(p, "fhy", 0), 3, true)
  rect(img, bx, by, 8, 10, K); rect(img, bx + 1, by + 1, 6, 8, N)
  rect(img, bx + 5, by + 3, 2, 1, B); rect(img, bx + 5, by + 6, 2, 1, B)
  rect(img, bx + 5, by + 4, 2, 2, Cy)
  foot(img, 23 + g(p, "nfx", 0), 39 + g(p, "nfy", 0))
  local ns = g(p, "nfs", 3)
  hand(img, bx + 1 + g(p, "nhx", 0), 28 + bd + g(p, "nhy", 0), ns)
  local hx, hy = 15 + lean, 11 + hd
  rect(img, hx, hy, 18, 15, K); rect(img, hx + 1, hy + 1, 16, 13, Wh)
  rect(img, hx + 4, hy + 1, 12, 1, W2)
  rect(img, hx + 1, hy + 1, 3, 13, L); rect(img, hx + 1, hy + 12, 16, 2, L)
  dot(img, hx + 1, hy + 12, P); dot(img, hx + 2, hy + 12, P); dot(img, hx + 1, hy + 11, P)
  rect(img, hx + 11, hy + 5, 2, 4, Cy); rect(img, hx + 11, hy + 8, 2, 1, B)
  dot(img, hx + 13, hy + 10, P); dot(img, hx + 14, hy + 10, P)
end

-- poses ---------------------------------------------------------------
local function idlePose(i)
  local hd = ({ 0, 1, 1, 0 })[i]
  local hy = ({ 0, 1, 1, 0 })[i]
  return { hd = hd, lhy = hy, rhy = hy, nhy = hy, fhy = hy }
end

local function walkPose(dir, i)
  local bob = ({ 0, -1, 0, 0, -1, 0 })[i]
  local a = (i - 1) * math.pi * 2 / 6
  if dir == "E" then
    local c = math.floor(3 * math.cos(a) + 0.5)
    local lift = (math.sin(a) > 0.3) and -2 or 0
    local lift2 = (math.sin(a) < -0.3) and -2 or 0
    return { bd = bob, hd = bob, nfx = c, nfy = lift, ffx = -c, ffy = lift2, nhx = -c, fhx = c }
  end
  local lf = ({ -2, -3, -1, 0, 0, 0 })[i]
  local rf = ({ 0, 0, 0, -2, -3, -1 })[i]
  local lh = ({ -1, -1, 0, 1, 1, 0 })[i]
  local rh = ({ 1, 1, 0, -1, -1, 0 })[i]
  return { bd = bob, hd = bob, lfy = lf, rfy = rf, lhy = lh + bob, rhy = rh + bob }
end

local ATTACK = {
  S = {
    { rhx = 2, rhy = -5 },
    { rhx = 3, rhy = -9, lean = -1, bd = -1, hd = -1 },
    { rhx = -1, rhy = 3, rfs = 5, lean = 1, bd = 1, hd = 1 },
    { rhx = -3, rhy = 4, rfs = 5, hd = 1, bd = 1 },
    { rhx = 0, rhy = 0 },
  },
  N = {
    { rhx = 2, rhy = 2 },
    { rhx = 3, rhy = 4, lean = 1, bd = 1 },
    { rhx = -1, rhy = -9, lean = -1, bd = -1, hd = -1 },
    { rhx = -3, rhy = -10, hd = -1 },
    { rhx = 0, rhy = 0 },
  },
  E = {
    { nhx = -3, nhy = -1, fhx = 1 },
    { nhx = -6, nhy = -3, lean = -1, fhx = 2 },
    { nhx = 9, nhy = -1, nfs = 5, lean = 2, fhx = -2 },
    { nhx = 8, nhy = 0, nfs = 5, lean = 2, fhx = -2 },
    { nhx = 0, nhy = 0 },
  },
}

-- generic particle scatter (dissolve / reform) -------------------------
local function scatter(src, t, phase, dvx, dvy)
  local out = newImg()
  local bs, idx = 2, 0
  for by = 0, H - 1, bs do
    for bx = 0, W - 1, bs do
      idx = idx + 1
      local any = false
      for j = 0, bs - 1 do
        for i = 0, bs - 1 do
          if px.rgbaA(src:getPixel(bx + i, by + j)) > 0 then any = true end
        end
      end
      if any then
        local r1, r2, r3 = rnd(idx, 1), rnd(idx, 2), rnd(idx, 3)
        -- each block starts leaving at its own moment so the silhouette fades out progressively
        local tt = math.max(0, math.min(1, (t - r3 * 0.6) / 0.4))
        if r3 < 1 - 0.3 * tt then
          local m = (r2 < 0.5) and 1 or 2
          local ang = r1 * 6.2832 + phase * m
          local rad = (3 + 15 * r2) * tt
          local ox = math.cos(ang) * rad - dvx * 9 * r2 * tt
          local oy = math.sin(ang) * rad * 0.75 - dvy * 9 * r2 * tt
          local X, Y = bx + math.floor(ox + 0.5), by + math.floor(oy + 0.5)
          for j = 0, bs - 1 do
            for i = 0, bs - 1 do
              local v = src:getPixel(bx + i, by + j)
              if px.rgbaA(v) > 0 and X + i >= 0 and Y + j >= 0 and X + i < W and Y + j < H then
                if v == K and tt > 0.35 then v = P end
                out:drawPixel(X + i, Y + j, v)
              end
            end
          end
        end
      end
    end
  end
  return out
end

-- frame factory -------------------------------------------------------
local function mirror(img)
  local o = newImg()
  for y = 0, H - 1 do
    for x = 0, W - 1 do o:drawPixel(W - 1 - x, y, img:getPixel(x, y)) end
  end
  return o
end

local function renderBase(dir, pose, orbitPhase)
  local img = newImg()
  orbit(img, orbitPhase)
  if dir == "S" then drawFront(img, pose, false)
  elseif dir == "N" then drawFront(img, pose, true)
  else drawSide(img, pose) end
  return img
end

local function render(dir, action, i)
  local d = (dir == "W") and "E" or dir
  local img
  if action == "idle" then
    img = renderBase(d, idlePose(i), (i - 1) * math.pi / 2)
  elseif action == "walk" then
    img = renderBase(d, walkPose(d, i), (i - 1) * math.pi / 3)
  elseif action == "attack" then
    img = renderBase(d, ATTACK[d][i], (i - 1) * math.pi / 2.5)
  else
    local base = renderBase(d, idlePose(1), 0)
    local v = ({ S = { 0, 1 }, N = { 0, -1 }, E = { 1, 0 } })[d]
    local t = (action == "dashStart") and ({ 0.3, 0.65, 1.0 })[i] or ({ 0.7, 0.35, 0.0 })[i]
    img = scatter(base, t, 0, v[1], v[2])
  end
  if dir == "W" then
    img = mirror(img)
  end
  return img
end

-- build sprite --------------------------------------------------------
local spr = Sprite(W, H, ColorMode.RGB)
app.sprite = spr
local layer = spr.layers[1]
layer.name = "body"
local frameNo = 0
local function addFrame(img, dur)
  frameNo = frameNo + 1
  if frameNo > 1 then spr:newFrame() end
  local cel = layer:cel(frameNo)
  cel.image:clear()
  cel.image:drawImage(img, Point(0, 0))
  spr.frames[frameNo].duration = dur
end

local ACTIONS = {
  { "idle", 4, 0.25 }, { "walk", 6, 0.1 }, { "attack", 5, 0.07 },
  { "dashStart", 3, 0.05 }, { "dashEnd", 3, 0.06 },
}
local tags = {}
for _, dir in ipairs({ "S", "E", "N", "W" }) do
  for _, a in ipairs(ACTIONS) do
    local first = frameNo + 1
    for i = 1, a[2] do addFrame(render(dir, a[1], i), a[3]) end
    tags[#tags + 1] = { dir .. "_" .. a[1], first, frameNo }
  end
end
-- omni particle-cloud loop used while the dash travels
local cloudBase = renderBase("S", idlePose(1), 0)
local cfirst = frameNo + 1
for k = 0, 3 do addFrame(scatter(cloudBase, 1.0, k * math.pi / 2, 0, 0), 0.06) end
tags[#tags + 1] = { "cloud_loop", cfirst, frameNo }

for _, t in ipairs(tags) do
  local tg = spr:newTag(t[2], t[3])
  tg.name = t[1]
end
spr:saveAs("C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/art-candidates/player/player_v1.aseprite")
print("frames", frameNo)
