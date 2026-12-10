-- 아이템 아이콘 공용 라이브러리 (32x32, 투명 배경). 슬라임/고무 심장과 같은 결:
-- 굵은 어두운 외곽선 + 3단 명암 + 왼쪽 위 빛 + 반대쪽 가장자리 반사광 + 흰 반짝임.
-- 부위마다 마스크를 만들어 뒤에서 앞 순서로 shade() 하면 부위 경계가 외곽선으로 구분된다.
local L = {}
L.SIZE = rawget(_G, "LIB_SIZE") or 32
local SIZE = L.SIZE
local rgba = app.pixelColor.rgba
function L.col(r, g, b) return rgba(r, g, b, 255) end
local col = L.col
L.WHITE = col(255, 255, 255)

local function clamp(v, a, b) return math.max(a, math.min(b, v)) end
L.clamp = clamp

function L.pal(o, l, m, t, h) return { out = col(o[1], o[2], o[3]), low = col(l[1], l[2], l[3]), mid = col(m[1], m[2], m[3]), top = col(t[1], t[2], t[3]), hi = col(h[1], h[2], h[3]) } end

function L.newImage() return Image(SIZE, SIZE, ColorMode.RGB) end

-- ── 도형 판정(픽셀 중심 좌표) ──
function L.ellipse(cx, cy, rx, ry, deg)
  local ca, sa = math.cos(math.rad(deg or 0)), math.sin(math.rad(deg or 0))
  return function(x, y)
    local dx, dy = x - cx, y - cy
    local u, v = dx * ca + dy * sa, -dx * sa + dy * ca
    return (u / rx) ^ 2 + (v / ry) ^ 2 <= 1
  end
end
local function segT(px, py, ax, ay, bx, by)
  local vx, vy = bx - ax, by - ay
  local t = clamp(((px - ax) * vx + (py - ay) * vy) / (vx * vx + vy * vy), 0, 1)
  return t, math.sqrt((px - (ax + t * vx)) ^ 2 + (py - (ay + t * vy)) ^ 2)
end
-- 꺾은선 캡슐. r1→r2 로 굵기가 변한다.
function L.cap(pts, r1, r2)
  r2 = r2 or r1
  return function(x, y)
    local n = #pts - 1
    for i = 1, n do
      local t, d = segT(x, y, pts[i][1], pts[i][2], pts[i + 1][1], pts[i + 1][2])
      local f = (i - 1 + t) / n
      if d <= r1 + (r2 - r1) * f then return true end
    end
    return false
  end
end
function L.poly(pts)
  return function(x, y)
    local inside, j = false, #pts
    for i = 1, #pts do
      local xi, yi, xj, yj = pts[i][1], pts[i][2], pts[j][1], pts[j][2]
      if (yi > y) ~= (yj > y) and x < (xj - xi) * (y - yi) / (yj - yi) + xi then inside = not inside end
      j = i
    end
    return inside
  end
end
function L.union(...) local fs = { ... }; return function(x, y) for _, f in ipairs(fs) do if f(x, y) then return true end end return false end end
function L.sub(a, b) return function(x, y) return a(x, y) and not b(x, y) end end
function L.inter(a, b) return function(x, y) return a(x, y) and b(x, y) end end

function L.mask(pred)
  local m = {}
  for y = 0, SIZE - 1 do
    m[y] = {}
    for x = 0, SIZE - 1 do m[y][x] = pred(x + 0.5, y + 0.5) and true or false end
  end
  return m
end

local function distMap(m)
  local dist = {}
  for y = 0, SIZE - 1 do
    dist[y] = {}
    for x = 0, SIZE - 1 do
      if m[y][x] then
        local best = 99
        for yy = math.max(0, y - 6), math.min(SIZE - 1, y + 6) do
          for xx = math.max(0, x - 6), math.min(SIZE - 1, x + 6) do
            if not m[yy][xx] then
              local dd = (x - xx) ^ 2 + (y - yy) ^ 2
              if dd < best then best = dd end
            end
          end
        end
        -- 칸 밖은 비어 있다고 본다(가장자리에 붙은 도형도 외곽선이 생긴다)
        best = math.min(best, (math.min(x + 1, SIZE - x, y + 1, SIZE - y)) ^ 2)
        dist[y][x] = math.sqrt(best)
      else
        dist[y][x] = 0
      end
    end
  end
  return dist
end

-- extra(x, y, color, v, D, lit) 가 색을 돌려주면 덮어쓴다.
function L.shade(img, pred, P, extra)
  local m = L.mask(pred)
  local dist = distMap(m)
  local x0, y0, x1, y1 = SIZE, SIZE, -1, -1
  for y = 0, SIZE - 1 do for x = 0, SIZE - 1 do
    if m[y][x] then x0 = math.min(x0, x); x1 = math.max(x1, x); y0 = math.min(y0, y); y1 = math.max(y1, y) end
  end end
  if x1 < 0 then return { m = m, D = function() return 0 end, x0 = 0, y0 = 0, x1 = 0, y1 = 0, bw = 4, cx = 0, cy = 0 } end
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
        if D(x, y) <= 2.2 and lit < -0.35 and c1 ~= P.low then c1 = P.top end   -- 반사광
        if extra then c1 = extra(x, y, c1, v, D, lit) or c1 end
      end
      img:drawPixel(x, y, c1)
    end
  end end
  return { m = m, D = D, x0 = x0, y0 = y0, x1 = x1, y1 = y1, cx = cx, cy = cy, bw = bw }
end

-- 안쪽(외곽선 한 칸 안)에만 점을 찍는다.
function L.put(img, info, x, y, c1)
  if x >= 0 and y >= 0 and x < SIZE and y < SIZE and info.m[y][x] and info.D(x, y) > 1.4 then img:drawPixel(x, y, c1) end
end

-- 왼쪽 위 하이라이트 덩어리 + 흰 점. fx, fy 는 도형 bbox 비율.
function L.gloss(img, info, P, fx, fy, big)
  local hx = math.floor(info.x0 + info.bw * fx)
  local hy = math.floor(info.y0 + (info.y1 - info.y0) * fy)
  local pat = big and { {0,0},{1,0},{2,0},{3,0},{0,1},{1,1},{2,1},{0,2},{1,2},{0,3} } or { {0,0},{1,0},{2,0},{0,1},{1,1},{0,2} }
  for _, p in ipairs(pat) do L.put(img, info, hx + p[1], hy + p[2], P.hi) end
  if info.m[hy + 1] and info.m[hy + 1][hx + 1] and info.D(hx + 1, hy + 1) > 1.4 then img:drawPixel(hx + 1, hy + 1, L.WHITE) end
end

function L.line(img, x0, y0, x1, y1, c1)
  local n = math.max(math.abs(x1 - x0), math.abs(y1 - y0)) * 2
  for i = 0, n do
    local t = n == 0 and 0 or i / n
    local x, y = math.floor(x0 + (x1 - x0) * t), math.floor(y0 + (y1 - y0) * t)
    if x >= 0 and y >= 0 and x < SIZE and y < SIZE then img:drawPixel(x, y, c1) end
  end
end

return L
