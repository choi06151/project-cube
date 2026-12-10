-- 체력 표시용 하트 도트(디렉터 요청 2026-12-10, 좌측 상단 HP UI). 젤리 결: 색 있는 짙은 외곽선, 3~4단 명암, 위쪽 왼쪽 광택.
-- 시트: 한 줄, 칸 18×16px, 열 = 0 꽉 찬 하트, 1 빈 하트, 2 피격 번쩍임(흰색), 3 반 칸 하트(0.5 피해용: 왼쪽 반은 꽉 참, 오른쪽 반은 빔). UI 에서는 정수 배율(3~4배)로 쓴다.
-- 실행: aseprite -b --script-param out=<폴더> --script heart_gen.lua
local out = app.params["out"]
local W, H, FRAMES = 18, 16, 4
local rgba = app.pixelColor.rgba
local function col(r, g, b, a) return rgba(r, g, b, a or 255) end

-- 하트 모양(16×14). # = 몸
local MASK = {
  "..####....####..",
  ".######..######.",
  "################",
  "################",
  "################",
  "################",
  ".##############.",
  ".##############.",
  "..############..",
  "...##########...",
  "....########....",
  ".....######.....",
  "......####......",
  ".......##.......",
}

local SKIN = {
  full  = { hi = col(255, 176, 190), top = col(255, 108, 136), mid = col(240, 66, 102), low = col(196, 40, 86),
            rim = col(255, 128, 148), out = col(92, 16, 54) },
  empty = { hi = col(132, 110, 134), top = col(92, 68, 90), mid = col(70, 50, 70), low = col(52, 36, 58),
            rim = col(88, 68, 92), out = col(36, 22, 40) },
}
local WHITE = col(255, 255, 255)

local sheet = Image(W * FRAMES, H, ColorMode.RGB)

local function body(x, y) -- 마스크 좌표(0 기준)
  return y >= 0 and y < #MASK and x >= 0 and x < 16 and MASK[y + 1]:sub(x + 1, x + 1) == "#"
end

local function draw(frame, skinName, flash)
  local s = SKIN[skinName]
  local ox = frame * W
  for y = -1, #MASK do
    for x = -1, 16 do
      local px, py = ox + x + 1, y + 1
      if body(x, y) then
        local edge = not (body(x - 1, y) and body(x + 1, y) and body(x, y - 1) and body(x, y + 1))
        local c
        if edge then
          c = s.out
        else
          local t = y / (#MASK - 1)
          if t < 0.2 then c = s.top
          elseif t < 0.62 then c = s.mid
          else c = s.low end
          -- 아래쪽 바로 위 한 줄: 안쪽에서 번지는 빛, 오른쪽 가장자리 안쪽은 한 단 어둡게
          if not body(x, y + 2) and y > 6 then c = s.rim end
          if not body(x + 2, y) and t < 0.8 then c = s.low end
        end
        if flash then c = edge and col(255, 214, 224) or WHITE end
        sheet:drawPixel(px, py, c)
      end
    end
  end
  if flash then return end
  -- 광택: 왼쪽 불룩한 곳에 3~4점 + 반짝임
  local g = skinName == "full" and WHITE or s.hi
  for _, p in ipairs({ { 3, 3 }, { 4, 3 }, { 3, 4 }, { 5, 2 } }) do sheet:drawPixel(ox + p[1] + 1, p[2] + 1, g) end
  if skinName == "full" then
    sheet:drawPixel(ox + 4 + 1, 4 + 1 + 1, s.hi)
    sheet:drawPixel(ox + 11 + 1, 3 + 1, s.hi)
  end
end

draw(0, "full", false)
draw(1, "empty", false)
draw(2, "full", true)
-- 반 칸: 가운데 세로선(칸 안 x=9)을 경계로 왼쪽은 꽉 찬 하트, 오른쪽은 빈 하트
for y = 0, H - 1 do
  for x = 0, W - 1 do
    local from = x < 9 and 0 or 1
    sheet:drawPixel(3 * W + x, y, sheet:getPixel(from * W + x, y))
  end
end
sheet:saveAs(out .. "/heart_sheet.png")
