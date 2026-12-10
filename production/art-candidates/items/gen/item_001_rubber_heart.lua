-- 001 고무 심장 아이콘 후보 v2 (32x32, 투명 배경).
-- 도감: "붉은 고무 심장, 한쪽이 눌린 면과 굵은 성형 이음선." → ♥ 모양이 아니라 해부학적 심장(비대칭 몸통,
-- 위로 솟은 굵은 혈관 그루터기, 아래 끝이 비스듬히 뾰족)을 장난감 고무로 만든 모습.
-- 슬라임 젤리 도트와 같은 결: 굵은 어두운 외곽선 + 3~4단 명암 + 왼쪽 위 하이라이트 + 흰 반짝임. 효과(도탄)는 그리지 않는다.
-- 부위마다 따로 칠하고 뒤에서 앞 순서로 겹쳐, 부위 경계가 외곽선으로 구분된다.
-- 실행: aseprite -b --script-param out=<폴더> --script item_001_rubber_heart.lua
local out = app.params["out"]
local SIZE = 32
local rgba = app.pixelColor.rgba
local function col(r, g, b) return rgba(r, g, b, 255) end
local WHITE = col(255, 255, 255)

local PALS = {
  red   = { out = col(74, 14, 38),  low = col(142, 30, 52), mid = col(208, 52, 62), top = col(238, 92, 80),  hi = col(255, 158, 126) },
  deep  = { out = col(58, 10, 34),  low = col(116, 24, 56), mid = col(172, 36, 62), top = col(208, 66, 78),  hi = col(240, 128, 122) },
  warm  = { out = col(84, 22, 28),  low = col(160, 40, 40), mid = col(224, 70, 52), top = col(246, 112, 78), hi = col(255, 176, 120) },
  plum  = { out = col(56, 12, 46),  low = col(110, 28, 78), mid = col(160, 44, 92), top = col(196, 74, 112), hi = col(232, 140, 156) },
}

-- 설계 좌표는 오른쪽 위를 향한 기본형. mir=true 면 좌우를 뒤집어 그린다(빛은 항상 왼쪽 위).
local CANDS = {
  { id = "A", pal = "red", mir = false,
    body = { cx = 14.5, cy = 20, A = 11.2, B = 9.8, t = 25 },
    atrium = { cx = 22, cy = 17.5, r = 5.4, pal = "deep" },
    vessels = {
      { pts = { {22, 14}, {24.5, 11.5}, {25, 8} }, r = 2.0, pal = "deep", front = false },
      { pts = { {12, 12.5}, {10.5, 9}, {8.5, 6.5} }, r = 2.1, pal = "deep", front = false },
      { pts = { {15.5, 13}, {15.5, 9}, {18.5, 6.5}, {21, 7.5} }, r = 2.5, pal = "red", front = true },
    },
    dent = { kind = "dimple", u = -0.05, v = 0.55, r = 4.0 }, seam = true, groove = true },
  { id = "B", pal = "deep", mir = true,
    body = { cx = 14.5, cy = 20, A = 11.2, B = 9.8, t = 15 },
    atrium = { cx = 22, cy = 17.5, r = 5.2, pal = "plum" },
    vessels = {
      { pts = { {12, 12.5}, {10.5, 9}, {8.5, 6} }, r = 2.2, pal = "plum", front = false },
      { pts = { {15.5, 13}, {15.5, 9}, {18.5, 6.5}, {21, 7.5} }, r = 2.5, pal = "deep", front = true },
    },
    dent = { kind = "flat", nx = 0.9, ny = 0.45, d = 5.2 }, seam = true, groove = false },
  { id = "C", pal = "warm", mir = false,
    body = { cx = 14.5, cy = 20, A = 10.4, B = 10.4, t = 30 },
    atrium = nil,
    vessels = {
      { pts = { {23, 15.5}, {25.5, 12}, {26, 8.5} }, r = 2.2, pal = "red", front = false },
      { pts = { {13, 12.5}, {12, 9}, {9.5, 6.5} }, r = 2.2, pal = "red", front = false },
      { pts = { {16.5, 13}, {17, 9}, {19.5, 6.5}, {22, 7.5} }, r = 2.6, pal = "warm", front = true },
    },
    dent = { kind = "dimple", u = 0.3, v = -0.45, r = 4.6 }, seam = true, groove = true },
  { id = "D", pal = "red", mir = false,
    body = { cx = 14, cy = 20, A = 11.2, B = 9.8, t = 20 },
    atrium = { cx = 21.5, cy = 17, r = 5.6, pal = "plum" },
    vessels = {
      { pts = { {21, 14}, {24, 11.5}, {25, 8} }, r = 2.1, pal = "plum", front = false, plug = true },
      { pts = { {12, 12.5}, {10.5, 9}, {8.5, 6.5} }, r = 2.1, pal = "plum", front = false, plug = true },
      { pts = { {14.5, 13}, {14.5, 9}, {17.5, 6.5}, {20.5, 7.5} }, r = 2.5, pal = "red", front = true, plug = true },
    },
    dent = { kind = "flat", nx = -0.3, ny = 0.95, d = 7.6 }, seam = true, groove = true },
}

local function clamp(v, a, b) return math.max(a, math.min(b, v)) end

local function distMap(m)
  local dist = {}
  for y = 0, SIZE - 1 do
    dist[y] = {}
    for x = 0, SIZE - 1 do
      if m[y][x] then
        local best = 99
        for yy = math.max(0, y - 7), math.min(SIZE - 1, y + 7) do
          for xx = math.max(0, x - 7), math.min(SIZE - 1, x + 7) do
            if not m[yy][xx] then
              local dd = (x - xx) ^ 2 + (y - yy) ^ 2
              if dd < best then best = dd end
            end
          end
        end
        dist[y][x] = math.sqrt(best)
      else
        dist[y][x] = 0
      end
    end
  end
  return dist
end

local function render(c)
  local mir = c.mir
  local function mx(x) return mir and (SIZE - x) or x end   -- 설계 x → 그리는 x
  local function dx(x) return mir and (SIZE - x) or x end   -- 그리는 x → 설계 x (같은 식)
  local img = Image(SIZE, SIZE, ColorMode.RGB)

  local function newMask(pred)
    local m = {}
    for y = 0, SIZE - 1 do
      m[y] = {}
      for x = 0, SIZE - 1 do m[y][x] = pred(dx(x + 0.5), y + 0.5) end
    end
    return m
  end

  -- 칠하기: 부위 마스크 하나를 자기 거리장으로 명암 처리해 img 에 덮어쓴다.
  local function shade(m, P, extra)
    local dist = distMap(m)
    local x0, y0, x1, y1 = SIZE, SIZE, -1, -1
    for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
      if m[y][x] then x0 = math.min(x0, x); x1 = math.max(x1, x); y0 = math.min(y0, y); y1 = math.max(y1, y) end
    end end
    local cx, cy, bw = (x0 + x1) / 2, (y0 + y1) / 2, math.max(4, x1 - x0 + 1)
    local function D(x, y) if x < 0 or y < 0 or x >= SIZE or y >= SIZE then return 0 end return dist[y][x] end
    local LX, LY = -0.55, -0.83
    for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
      if m[y][x] then
        local c1
        if D(x, y) <= 1.0 then
          c1 = P.out
        else
          local gx, gy = (D(x + 1, y) - D(x - 1, y)) * 0.5, (D(x, y + 1) - D(x, y - 1)) * 0.5
          local len = math.sqrt(gx * gx + gy * gy)
          local lit = (len > 0.01) and ((-gx * LX - gy * LY) / len) or 0
          local e = clamp(1 - D(x, y) / 5, 0, 1)
          local v = 0.5 + 0.5 * lit * e + 0.16 * ((-(x - cx) * 0.55 - (y - cy) * 0.83) / (bw * 0.5))
          if v < 0.3 then c1 = P.low elseif v < 0.62 then c1 = P.mid else c1 = P.top end
          if extra then c1 = extra(x, y, c1, v, D, lit) or c1 end
        end
        img:drawPixel(x, y, c1)
      end
    end end
    return { m = m, D = D, x0 = x0, y0 = y0, x1 = x1, y1 = y1, cx = cx, cy = cy, bw = bw }
  end

  local function segDist(px, py, ax, ay, bx, by)
    local vx, vy = bx - ax, by - ay
    local t = clamp(((px - ax) * vx + (py - ay) * vy) / (vx * vx + vy * vy), 0, 1)
    local qx, qy = ax + t * vx, ay + t * vy
    return math.sqrt((px - qx) ^ 2 + (py - qy) ^ 2)
  end
  local function tube(v)
    return newMask(function(x, y)
      for i = 1, #v.pts - 1 do
        if segDist(x, y, v.pts[i][1], v.pts[i][2], v.pts[i + 1][1], v.pts[i + 1][2]) <= v.r then return true end
      end
      return false
    end)
  end
  local function drawVessel(v)
    local info = shade(tube(v), PALS[v.pal])
    -- 끝 단면: 속 빈 그루터기(어두운 구멍) 또는 막힌 마개(밝은 원판)
    local e = v.pts[#v.pts]
    local ex, ey = mx(e[1]), e[2]
    local P = PALS[v.pal]
    for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
      local d = math.sqrt((x + 0.5 - ex) ^ 2 + (y + 0.5 - ey) ^ 2)
      if info.m[y][x] and info.D(x, y) > 1.0 then
        if v.plug then
          if d <= v.r * 0.55 then img:drawPixel(x, y, P.top) end
          if d <= v.r * 0.55 and d > v.r * 0.3 then img:drawPixel(x, y, P.mid) end
        else
          if d <= v.r * 0.62 then img:drawPixel(x, y, P.out) end
          local d2 = math.sqrt((x + 0.5 - ex + 0.6) ^ 2 + (y + 0.5 - ey + 0.6) ^ 2)
          if d <= v.r * 0.62 and d2 <= v.r * 0.3 then img:drawPixel(x, y, P.low) end
        end
      end
    end end
  end

  for _, v in ipairs(c.vessels) do if not v.front then drawVessel(v) end end

  if c.atrium then
    local a = c.atrium
    shade(newMask(function(x, y) return (x - a.cx) ^ 2 + (y - a.cy) ^ 2 <= a.r ^ 2 end), PALS[a.pal])
  end

  -- 몸통(심실): 비스듬한 달걀형. 기준 축은 apex(-1)에서 base(+1).
  local b = c.body
  local ax, ay = math.sin(math.rad(b.t)), -math.cos(math.rad(b.t))
  local function bodyUV(x, y)
    local ddx, ddy = x - b.cx, y - b.cy
    return (ddx * ax + ddy * ay) / b.A, (ddx * (-ay) + ddy * ax) / b.B
  end
  local function bodyXY(u, v)   -- 설계 좌표
    return b.cx + u * b.A * ax + v * b.B * (-ay), b.cy + u * b.A * ay + v * b.B * ax
  end
  local dent = c.dent
  local function flatT(x, y) return (x - b.cx) * dent.nx + (y - b.cy) * dent.ny end
  local bodyMask = newMask(function(x, y)
    local u, v = bodyUV(x, y)
    if u < -1 or u > 1 then return false end
    local half = math.sqrt(1 - u * u) * (0.62 + 0.38 * (u + 1) / 2)
    if math.abs(v - 0.1 * u) > half then return false end
    if dent.kind == "flat" and flatT(x, y) > dent.d then return false end
    return true
  end)

  local dcx, dcy
  if dent.kind == "dimple" then dcx, dcy = bodyXY(dent.u, dent.v) end
  local LX, LY = -0.55, -0.83
  local body = shade(bodyMask, PALS[c.pal], function(x, y, c1, v, D, lit)
    local P = PALS[c.pal]
    local gx = dx(x + 0.5)   -- 설계 x
    -- 고무 광택: 빛 반대쪽(오른쪽 아래) 가장자리 안쪽 한 줄을 밝게 해 반사광처럼 보이게 한다
    if D(x, y) <= 2.2 and lit < -0.35 then c1 = P.top end
    if dent.kind == "dimple" then
      local ddx, ddy = x + 0.5 - mx(dcx), y + 0.5 - dcy
      local dd = math.sqrt(ddx * ddx + ddy * ddy)
      if dd <= dent.r then
        local side = -(ddx * LX + ddy * LY) / math.max(0.01, dd)
        if dd > dent.r - 1.3 then
          if side > 0.2 then return P.top elseif side < -0.2 then return P.out else return P.low end
        end
        return (dd < dent.r * 0.55) and P.low or P.mid
      end
    else
      local t = flatT(gx, y + 0.5)
      if t > dent.d - 3.6 then return P.low end
      if t > dent.d - 4.8 then return P.mid end
    end
    return c1
  end)

  -- 성형 이음선: 몸통 축을 따라 달리는 두 픽셀 폭 돌출 띠(왼쪽 밝고 오른쪽 어두움)
  if c.seam then
    local P = PALS[c.pal]
    local function put(px, py, c1)
      if px >= 0 and px < SIZE and py >= 0 and py < SIZE and body.m[py][px] and body.D(px, py) > 1.4 then img:drawPixel(px, py, c1) end
    end
    -- 굵은 돌출 띠: 왼쪽 그늘 홈 1 + 밝은 능선 2 + 오른쪽 그림자 1
    for i = 0, 60 do
      local u = -0.92 + i * 0.03
      local sx, sy = bodyXY(u, 0.3)
      local px, py = math.floor(mx(sx)), math.floor(sy)
      put(px - 1, py, P.low); put(px, py, P.hi); put(px + 1, py, P.top); put(px + 2, py, P.low)
    end
  end

  -- 심방과 심실 사이 홈
  if c.groove then
    local P = PALS[c.pal]
    for i = 0, 24 do
      local u = 0.52 + 0.0 * i
      local v = -0.95 + i * 0.075
      local gx, gy = bodyXY(u + 0.04 * math.sin(i * 0.3), v)
      local px, py = math.floor(mx(gx)), math.floor(gy)
      if px >= 0 and px < SIZE and py >= 0 and py < SIZE and body.m[py][px] and body.D(px, py) > 1.4 then
        img:drawPixel(px, py, P.low)
      end
    end
  end

  -- 하이라이트(몸통 왼쪽 위)와 흰 반짝임
  local P = PALS[c.pal]
  local hx, hy = math.floor(body.x0 + body.bw * 0.22), math.floor(body.y0 + (body.y1 - body.y0) * 0.30)
  for _, p in ipairs({ {0, 0}, {1, 0}, {2, 0}, {3, 0}, {0, 1}, {1, 1}, {2, 1}, {0, 2}, {1, 2}, {0, 3} }) do
    local x, y = hx + p[1], hy + p[2]
    if x >= 0 and x < SIZE and y >= 0 and y < SIZE and body.m[y][x] and body.D(x, y) > 1.4 then img:drawPixel(x, y, P.hi) end
  end
  if body.m[hy + 1][hx + 1] then img:drawPixel(hx + 1, hy + 1, WHITE) end

  for _, v in ipairs(c.vessels) do if v.front then drawVessel(v) end end
  return img
end

local sheet = Image(SIZE * #CANDS, SIZE, ColorMode.RGB)
for i, c in ipairs(CANDS) do
  local img = render(c)
  img:saveAs(out .. "/cand_" .. c.id .. ".png")
  sheet:drawImage(img, Point((i - 1) * SIZE, 0))
end
sheet:saveAs(out .. "/sheet.png")
