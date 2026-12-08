-- Player v4: v3 design + attack(6), dashStart(5), cloud(6), dashEnd(6) in 4 directions.
-- Layers: shadow / cubes / body / smear, plus per-frame hand anchors, so particles can be hidden or replaced by VFX later.
-- Run: aseprite -b --script player_v4.lua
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

local function hand(img, x, y, far, big)
  local n = big and 5 or 3
  if big then x, y = x - 1, y - 1 end
  rect(img, x, y, n + 2, n + 2, K)
  rect(img, x + 1, y + 1, n, n, far and L or Wh)
  rect(img, x + 1, y + n, n, 1, far and P or L)
  rect(img, x + n, y + 1, 1, n, far and P or L)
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
  local by, ln = 26 + bd, p.lean or 0
  local handX, handY = 30 + (p.rhx or 0) + ln, 28 + bd + (p.rhy or 0)
  rect(img, 19 + ln, by, 10, 10, K); rect(img, 20 + ln, by + 1, 8, 8, N)
  rect(img, 21 + ln, by - 1, 6, 2, N)
  if back then
    rect(img, 23 + ln, by + 3, 2, 3, B); dot(img, 23 + ln, by + 4, Cy)
  else
    rect(img, 22 + ln, by + 3, 4, 4, B); rect(img, 23 + ln, by + 4, 2, 2, Cy)
  end
  hand(img, 13 + ln, 28 + bd + (p.lhy or 0))
  if p.behind or not p.swing then hand(img, handX, handY, false, p.big) end
  local hx, hy = 14 + ln, 11 + hd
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
  if p.swing and not p.behind then hand(img, handX, handY, false, p.big) end
  return handX + 2, handY + 2
end

local function drawSide(img, p)
  local bd, hd, ln = p.bd or 0, p.hd or 0, p.lean or 0
  local handX, handY = 21 + ln + (p.nhx or 0), 28 + bd + (p.nhy or 0)
  local ffx, ffy, nfx, nfy = p.ffx or -1, p.ffy or 0, p.nfx or 1, p.nfy or 0
  local function leg(fx, fy, col)
    -- slanted leg from hip to foot so the foot never detaches
    local top, bottom = 35 + bd, 39 + fy
    for y = top, bottom do
      local t = (y - top) / math.max(1, bottom - top)
      rect(img, math.floor(22.5 + ln + (fx + 1 - 22.5 - ln) * t + 0.5), y, 3, 1, col)
    end
  end
  leg(20 + ffx, ffy, K); foot(img, 20 + ffx, 39 + ffy, true)
  hand(img, 21 + ln + (p.fhx or 0), 28 + bd, true)
  local by = 26 + bd
  rect(img, 20 + ln, by, 8, 10, K); rect(img, 21 + ln, by + 1, 6, 8, N)
  rect(img, 22 + ln, by - 1, 5, 2, N)
  rect(img, 25 + ln, by + 3, 2, 1, B); rect(img, 25 + ln, by + 6, 2, 1, B); rect(img, 25 + ln, by + 4, 2, 2, Cy)
  leg(20 + nfx, nfy, N); foot(img, 20 + nfx, 39 + nfy)
  if not p.swing then hand(img, handX, handY) end
  local hx, hy = 15 + ln, 11 + hd
  rect(img, hx, hy, 18, 15, K); rect(img, hx + 1, hy + 1, 16, 13, Wh)
  rect(img, hx + 4, hy + 1, 12, 1, W2)
  rect(img, hx + 1, hy + 1, 3, 13, L); rect(img, hx + 1, hy + 12, 16, 2, L)
  dot(img, hx + 1, hy + 12, P); dot(img, hx + 2, hy + 12, P); dot(img, hx + 1, hy + 11, P)
  rect(img, hx + 11, hy + 5, 2, 4, Cy); rect(img, hx + 11, hy + 8, 2, 1, B)
  dot(img, hx + 13, hy + 10, P); dot(img, hx + 14, hy + 10, P)
  if p.swing then hand(img, handX, handY, false, p.big) end
  return handX + 2, handY + 2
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

-- attack: open-hand swing. Offsets are for the swinging hand. ------------
local ATTACK = {
  S = {
    { rhx = 4, rhy = -4, lean = 1 },
    { rhx = 5, rhy = -11, lean = 1, bd = -1, hd = -1 },
    { rhx = -7, rhy = 2, lean = -1, rfy = -1 },
    { rhx = -14, rhy = 5, lean = -2, bd = 1, hd = 2 },
    { rhx = -13, rhy = 6, lean = -2, bd = 1, hd = 1 },
    { rhx = -3, rhy = 2 },
  },
  N = {
    { rhx = 4, rhy = 3, lean = 1, bd = 1, hd = 1 },
    { rhx = 6, rhy = 0, lean = 1, bd = 1, hd = 2 },
    { rhx = 7, rhy = -13, lean = -1, bd = -1, hd = -1, behind = true },
    { rhx = -3, rhy = -23, lean = -2, behind = true },
    { rhx = -7, rhy = -22, lean = -2, behind = true },
    { rhx = -2, rhy = -2 },
  },
  E = {
    { nhx = -6, nhy = -4, fhx = 1, lean = -1 },
    { nhx = -8, nhy = -12, fhx = 3, lean = -2, hd = -1, nfx = 0 },
    { nhx = 10, nhy = -6, fhx = -2, lean = 2, nfx = 4, ffx = -3 },
    { nhx = 12, nhy = 2, fhx = -3, lean = 3, bd = 1, hd = 1, nfx = 5, ffx = -3 },
    { nhx = 10, nhy = 4, fhx = -2, lean = 2, bd = 1, hd = 1, nfx = 5, ffx = -3 },
    { nhx = 2, nhy = 1, nfx = 2 },
  },
}
local function attackPose(dir, i)
  local p = { swing = true }
  for k, v in pairs(ATTACK[dir][i]) do p[k] = v end
  p.big = (i >= 3 and i <= 5)
  return p
end

-- motion smear on the two fast frames: quadratic curve {start, control, end}
local SMEAR = {
  S = { { { 39, 19 }, { 40, 34 }, { 25, 32 } }, { { 32, 34 }, { 25, 38 }, { 18, 35 } } },
  N = { { { 38, 30 }, { 46, 22 }, { 38, 16 } }, { { 38, 13 }, { 36, 2 }, { 27, 5 } } },
  E = { { { 15, 18 }, { 30, 6 }, { 33, 24 } }, { { 34, 20 }, { 39, 27 }, { 35, 32 } } },
}
local function drawSmear(img, curve, strong)
  local a, c, b = curve[1], curve[2], curve[3]
  for s = 0, 40 do
    local t = s / 40
    local x = (1 - t) * (1 - t) * a[1] + 2 * (1 - t) * t * c[1] + t * t * b[1]
    local y = (1 - t) * (1 - t) * a[2] + 2 * (1 - t) * t * c[2] + t * t * b[2]
    local size = (t > 0.66) and 4 or ((t > 0.33) and 3 or 2)
    local alpha = math.floor((strong and 220 or 130) * (0.35 + 0.65 * t))
    local col = (t > 0.66) and "#F8F0F0" or ((t > 0.33) and "#C0A0BB" or "#56D4E8")
    rect(img, math.floor(x + 0.5), math.floor(y + 0.5), size, size, hex(col, alpha))
  end
end

-- rendering --------------------------------------------------------------
local function blank() return Image(W, H, ColorMode.RGB) end

local function mirror(img)
  local o = blank()
  for y = 0, H - 1 do
    for x = 0, W - 1 do o:drawPixel(W - 1 - x, y, img:getPixel(x, y)) end
  end
  return o
end

local function drawShadow(img, half)
  rect(img, 24 - half, 43, half * 2, 2, hex("#231D37", 110))
  if half > 3 then rect(img, 26 - half, 45, half * 2 - 4, 1, hex("#231D37", 110)) end
end

-- particle transform ------------------------------------------------------
local FWD = { S = { 0, 1 }, E = { 1, 0 }, N = { 0, -1 } }

local function rnd(i, k)
  local v = math.sin(i * 12.9898 + k * 78.233) * 43758.5453
  return v - math.floor(v)
end

-- t: 0 = solid body, 1 = full swarm. phase: swarm loop position 0..1
local function swarm(src, dir, t, phase)
  local out = blank()
  if t <= 0 then out:drawImage(src, Point(0, 0)); return out end
  local f = FWD[dir]
  local sx, sy = -f[2], f[1]
  local idx = 0
  for by = 0, H - 2, 2 do
    for bx = 0, W - 2, 2 do
      idx = idx + 1
      local block, best = {}, nil
      for j = 0, 1 do
        for i = 0, 1 do
          local v = src:getPixel(bx + i, by + j)
          if px.rgbaA(v) > 0 then
            block[#block + 1] = { i, j, v }
            if best == nil or best == K then best = v end
          end
        end
      end
      if best ~= nil then
        local r1, r2, r3 = rnd(idx, 1), rnd(idx, 2), rnd(idx, 3)
        -- the leading side of the body breaks up first
        local lead = ((bx - 32) * f[1] + (by - 33) * f[2]) / 32
        local delay = math.max(0, math.min(1, 0.5 - lead + (r3 - 0.5) * 0.7))
        local tt = math.max(0, math.min(1, (t - delay * 0.45) / 0.55))
        if tt <= 0 then
          for _, c in ipairs(block) do out:drawPixel(bx + c[1], by + c[2], c[3]) end
        else
          local u = (r1 + phase) % 1 -- 0 = front of the comet, 1 = tail tip
          local width = 11 * math.sin(math.pi * (0.12 + 0.8 * u)) * (1 - 0.35 * u)
          local side = (r2 - 0.5) * 2 * width + 1.8 * math.sin(2 * math.pi * (phase + r3))
          local along = 11 - 27 * u
          local tx = 32 + f[1] * along + sx * side
          local ty = 34 + f[2] * along + sy * side
          local e = tt * tt * (3 - 2 * tt)
          local burst = math.sin(math.pi * tt) * (r3 - 0.5) * 12
          local X = math.floor(bx + (tx - bx) * e + sx * burst + 0.5)
          local Y = math.floor(by + (ty - by) * e + sy * burst + 0.5)
          local col = (best == K or best == N) and ((r2 < 0.5) and P or N) or best
          local size = (u > 0.65 or r3 < 0.25) and 1 or 2
          for j = 0, size - 1 do
            for i = 0, size - 1 do
              if X + i >= 0 and Y + j >= 0 and X + i < W and Y + j < H then out:drawPixel(X + i, Y + j, col) end
            end
          end
        end
      end
    end
  end
  -- the core stays readable inside the swarm
  if t > 0.55 then
    local cx, cy = 24 + f[1] * 6, 26 + f[2] * 6 + math.floor(math.sin(2 * math.pi * phase) + 0.5)
    rect(out, cx - 2, cy - 2, 4, 4, B); rect(out, cx - 1, cy - 1, 2, 2, Cy); dot(out, cx - 1, cy - 1, W2)
  end
  return out
end

local function bodyAndCubes(dir)
  local cubes, body = blank(), blank()
  drawCubes(cubes, dir, 1, 4)
  if dir == "E" then drawSide(body, idlePose(1)) else drawFront(body, idlePose(1), dir == "N") end
  local all = blank()
  all:drawImage(cubes, Point(0, 0)); all:drawImage(body, Point(0, 0))
  return all
end

-- returns {shadow, cubes, body, smear}, handAnchor (or nil while particles)
local function render(dir, action, i, n)
  local d = (dir == "W") and "E" or dir
  local shadow, cubes, body, smear = blank(), blank(), blank(), blank()
  local anchor
  if action == "idle" or action == "walk" or action == "attack" then
    local pose
    if action == "idle" then pose = idlePose(i)
    elseif action == "walk" then pose = walkPose(d, i)
    else pose = attackPose(d, i) end
    drawShadow(shadow, (pose.bd == -1) and 7 or 8)
    drawCubes(cubes, d, i, n)
    local hx, hy
    if d == "E" then hx, hy = drawSide(body, pose) else hx, hy = drawFront(body, pose, d == "N") end
    anchor = { x = hx + OX, y = hy + OY, behind = pose.behind == true }
    if action == "attack" and (i == 3 or i == 4) then drawSmear(smear, SMEAR[d][i - 2], i == 3) end
  elseif action == "dashStart" then
    if i == 1 then
      local squash = { bd = 1, hd = 3, lhy = 1, rhy = 1, nhy = 1 }
      drawShadow(shadow, 9)
      drawCubes(cubes, d, 1, 4)
      if d == "E" then drawSide(body, squash) else drawFront(body, squash, d == "N") end
    else
      local t = ({ 0.28, 0.52, 0.76, 1.0 })[i - 1]
      drawShadow(shadow, math.floor(8 - 4 * t))
      body = swarm(bodyAndCubes(d), d, t, 0)
    end
  elseif action == "cloud" then
    drawShadow(shadow, 4)
    body = swarm(bodyAndCubes(d), d, 1, (i - 1) / n)
  else -- dashEnd
    if i <= 4 then
      local t = ({ 0.82, 0.6, 0.4, 0.2 })[i]
      drawShadow(shadow, math.floor(8 - 4 * t))
      body = swarm(bodyAndCubes(d), d, t, 0)
    else
      local pose = (i == 5) and { bd = 1, hd = 3, lhy = 1, rhy = 1, nhy = 1 } or idlePose(1)
      drawShadow(shadow, (i == 5) and 9 or 8)
      drawCubes(cubes, d, 1, 4)
      if d == "E" then drawSide(body, pose) else drawFront(body, pose, d == "N") end
      if i == 5 then
        for _, s in ipairs({ { 9, 18 }, { 38, 15 }, { 8, 40 }, { 40, 38 }, { 24, 6 } }) do
          rect(smear, s[1], s[2], 2, 2, Cy)
        end
      end
    end
  end
  if dir == "W" then
    shadow, cubes, body, smear = mirror(shadow), mirror(cubes), mirror(body), mirror(smear)
    if anchor then anchor.x = W - 1 - anchor.x end
  end
  return { shadow, cubes, body, smear }, anchor
end

-- build ---------------------------------------------------------------
local ACTIONS = {
  { "idle", { 0.22, 0.22, 0.22, 0.22 } },
  { "walk", { 0.09, 0.09, 0.09, 0.09, 0.09, 0.09, 0.09, 0.09 } },
  { "attack", { 0.07, 0.11, 0.04, 0.07, 0.09, 0.07 } },
  { "dashStart", { 0.05, 0.04, 0.04, 0.04, 0.04 } },
  { "cloud", { 0.05, 0.05, 0.05, 0.05, 0.05, 0.05 } },
  { "dashEnd", { 0.04, 0.04, 0.04, 0.04, 0.07, 0.08 } },
}
local DIRS = { "S", "E", "N", "W" }
local spr = Sprite(W, H, ColorMode.RGB)
local layers = { spr.layers[1], spr:newLayer(), spr:newLayer(), spr:newLayer() }
layers[1].name, layers[2].name, layers[3].name, layers[4].name = "shadow", "cubes", "body", "smear"
local frameNo, tags, store, anchors = 0, {}, {}, {}
for _, dir in ipairs(DIRS) do
  for _, a in ipairs(ACTIONS) do
    local name, durs = a[1], a[2]
    local first = frameNo + 1
    for i = 1, #durs do
      frameNo = frameNo + 1
      if frameNo > 1 then spr:newEmptyFrame() end
      local imgs, anchor = render(dir, name, i, #durs)
      for l = 1, 4 do spr:newCel(layers[l], frameNo, imgs[l], Point(0, 0)) end
      spr.frames[frameNo].duration = durs[i]
      local flat = blank()
      for l = 1, 4 do flat:drawImage(imgs[l], Point(0, 0)) end
      store[dir .. name .. i] = flat
      if anchor then
        anchors[#anchors + 1] = string.format('  {"tag": "%s_%s", "frame": %d, "x": %d, "y": %d, "behindBody": %s}',
          dir, name, i - 1, anchor.x, anchor.y, tostring(anchor.behind))
      end
    end
    tags[#tags + 1] = { dir .. "_" .. name, first, frameNo }
  end
end
for _, t in ipairs(tags) do
  local tg = spr:newTag(t[2], t[3])
  tg.name = t[1]
end
spr:saveAs(root .. "player_v4.aseprite")

local f = io.open(root .. "hand_anchors_v4.json", "w")
f:write('{"note": "swinging-hand centre in 64x64 frame pixels, origin top-left", "anchors": [\n')
f:write(table.concat(anchors, ",\n"))
f:write("\n]}\n")
f:close()

-- previews --------------------------------------------------------------
-- seq: list of {action, index, seconds, offset} where offset moves along the facing
local function preview(name, seq, cellW, cellH)
  local gif = Sprite(cellW * 4, cellH, ColorMode.RGB)
  for n, s in ipairs(seq) do
    if n > 1 then gif:newEmptyFrame() end
    local frame = Image(cellW * 4, cellH, ColorMode.RGB)
    frame:clear(hex "#464B64")
    for col, dir in ipairs(DIRS) do
      local fx = ({ S = 0, E = 1, N = 0, W = -1 })[dir]
      local fy = ({ S = 1, E = 0, N = -1, W = 0 })[dir]
      local x = (col - 1) * cellW + (cellW - W) // 2 + fx * (s[4] or 0)
      local y = (cellH - H) // 2 + fy * (s[4] or 0)
      frame:drawImage(store[dir .. s[1] .. s[2]], Point(x, y))
    end
    gif:newCel(gif.layers[1], n, frame, Point(0, 0))
    gif.frames[n].duration = s[3]
  end
  gif:resize(cellW * 4 * 4, cellH * 4)
  gif:saveCopyAs(root .. name)
  gif:close()
end

local atk = { { "idle", 1, 0.4 } }
for i, d in ipairs(ACTIONS[3][2]) do atk[#atk + 1] = { "attack", i, d } end
atk[#atk + 1] = { "idle", 1, 0.4 }
preview("attack_v4.gif", atk, 64, 64)

-- dash preview travels 40px so the transform reads as movement
local dash = { { "idle", 1, 0.4, -20 } }
for i, d in ipairs(ACTIONS[4][2]) do dash[#dash + 1] = { "dashStart", i, d, -20 } end
for k = 1, 8 do dash[#dash + 1] = { "cloud", (k - 1) % 6 + 1, 0.05, -20 + k * 5 } end
for i, d in ipairs(ACTIONS[6][2]) do dash[#dash + 1] = { "dashEnd", i, d, 20 } end
dash[#dash + 1] = { "idle", 1, 0.5, 20 }
preview("dash_v4.gif", dash, 112, 112)

local function contact(name, action, count)
  local img = Image(W * count, H * 4, ColorMode.RGB)
  img:clear(hex "#464B64")
  for row, dir in ipairs(DIRS) do
    for i = 1, count do img:drawImage(store[dir .. action .. i], Point((i - 1) * W, (row - 1) * H)) end
  end
  img:resize(W * count * 3, H * 4 * 3)
  img:saveAs(root .. name)
end
contact("attack_v4_frames.png", "attack", 6)
contact("dashStart_v4_frames.png", "dashStart", 5)
contact("cloud_v4_frames.png", "cloud", 6)
contact("dashEnd_v4_frames.png", "dashEnd", 6)
print("frames", frameNo)
