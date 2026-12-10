-- 3군계 프로토타입 주무기 14종 아이콘(32x32, 투명). docs/design/주무기-도감.md 의 외관 프롬프트 기준.
-- 아이템 아이콘과 같은 lib.lua 쉐이딩을 재사용한다. 후보이며 채택은 디렉터. W002 는 기존 weapon_branch.png 를 복사해 쓴다.
-- 실행: aseprite -b --script-param gen=<items/gen 폴더> --script-param out=<폴더> --script weapons.lua
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local floor, sin, cos, atan = math.floor, math.sin, math.cos, math.atan

local function ramp(r, g, b)
  local function toward(t, f) return { floor(r + (t[1] - r) * f), floor(g + (t[2] - g) * f), floor(b + (t[3] - b) * f) } end
  return L.pal(toward({ 24, 12, 8 }, 0.72), toward({ 40, 22, 14 }, 0.34), { r, g, b }, toward({ 255, 240, 214 }, 0.3), toward({ 255, 252, 238 }, 0.66))
end
local function circ(cx, cy, r) return L.ellipse(cx, cy, r, r) end
local function sh(img, pred, pal, extra, gloss)
  local info = L.shade(img, pred, pal, extra)
  if gloss then L.gloss(img, info, pal, gloss[1], gloss[2], gloss[3]) end
  return info
end
local function dots(c, mod, thr)
  return function(x, y, c0, v, D)
    if (x * 31 + y * 17 + ((x * y) % 13) * 7) % mod < thr and D(x, y) > 1.8 then return c end
  end
end

local WOOD, TAN, GRAY, WHITE, CLAY = ramp(168, 128, 80), ramp(208, 176, 112), ramp(150, 150, 158), ramp(240, 238, 228), ramp(196, 120, 80)
local IRON, SILVER, ROPE, CREAM = ramp(120, 126, 136), ramp(176, 188, 200), ramp(200, 168, 104), ramp(240, 224, 190)
local BLUE = L.col(70, 120, 210)

local W = {}

W.W001 = function(img) -- 돌: 비대칭 회색 조약돌, 손가락 자국만 한 밝은 면
  sh(img, L.union(L.ellipse(16, 18, 10, 7.5, -15), L.ellipse(20, 14, 6, 5.5)), GRAY, nil, { 0.3, 0.2, true })
end

W.W003 = function(img) -- 긴 장대: 마디 셋, 끝의 흰 삼실 감개
  sh(img, L.cap({ { 4, 28 }, { 25, 7 } }, 1.7, 1.5), WOOD, function(x, y, c, v, D)
    local s = (x + (31 - y)) // 1
    if (s == 14 or s == 22 or s == 30) and D(x, y) > 1.0 then return WOOD.low end
  end)
  sh(img, L.cap({ { 24, 8 }, { 27, 5 } }, 2.8, 2.8), WHITE, function(x, y, c, v, D) if (x + y) % 3 == 0 then return WHITE.mid end end)
end

W.W004 = function(img) -- 양철 대야: 한쪽 찌그러진 얕은 은빛 대야
  sh(img, L.ellipse(16, 18, 13, 9.5, -5), SILVER, function(x, y, c, v, D)
    if (x * 7 + y * 5) % 23 == 0 and D(x, y) > 1.6 then return SILVER.low end
  end, { 0.28, 0.2, true })
  sh(img, L.ellipse(16, 17, 9.5, 5.6, -5), ramp(120, 132, 148), nil, nil)
  sh(img, L.ellipse(14, 16.4, 4, 1.8, -5), ramp(176, 188, 200), nil, nil)
end

W.W005 = function(img) -- 헌 작업망치: 짧은 나무 자루, 모서리 닳은 사각 머리
  sh(img, L.cap({ { 6, 28 }, { 20, 13 } }, 2.0, 1.8), WOOD, nil, nil)
  sh(img, L.poly({ { 14, 10 }, { 23, 2 }, { 29, 9 }, { 20, 17 } }), IRON, function(x, y, c, v, D)
    if (x * 7 + y * 3) % 17 == 0 and D(x, y) > 1.6 then return IRON.low end
  end, { 0.3, 0.2, true })
end

W.W006 = function(img) -- 물 남은 단지: 마개 빠진 배부른 도기, 입구 아래 물자국
  sh(img, L.sub(circ(25, 18, 4.6), circ(25, 18, 2.2)), CLAY, nil, nil)
  sh(img, L.union(L.ellipse(15, 20, 9.5, 9.5), L.cap({ { 15, 12 }, { 15, 7 } }, 4, 3.6)), CLAY, function(x, y, c, v, D)
    if x >= 11 and x <= 14 and y >= 10 and y <= 15 and D(x, y) > 1.4 then return BLUE end
  end, { 0.3, 0.3, true })
  sh(img, L.ellipse(15, 6, 4.8, 2.2), ramp(120, 70, 44), nil, nil)
end

W.W007 = function(img) -- 감긴 줄돌: 손목 고리와 굵은 줄, 납작한 타원 돌
  sh(img, L.cap({ { 9, 10 }, { 14, 15 }, { 18, 18 } }, 1.5, 1.5), ROPE, nil, nil)
  sh(img, L.sub(circ(7, 8, 5), circ(7, 8, 2.6)), ROPE, nil, nil)
  sh(img, L.ellipse(22, 21, 8.5, 6, -20), GRAY, nil, { 0.3, 0.2, true })
end

W.W008 = function(img) -- 깨진 접시: 반달 한 귀가 떨어진 흰 접시, 파란 띠
  sh(img, L.sub(circ(16, 17, 12.5), circ(27, 8, 6.5)), WHITE, function(x, y, c, v, D)
    if D(x, y) >= 3.0 and D(x, y) <= 4.4 then return BLUE end
  end, { 0.3, 0.25, true })
end

W.W009 = function(img) -- 접이 부채: 굵은 대나무 살과 꿰맨 천
  sh(img, L.cap({ { 9, 25 }, { 5, 30 } }, 1.6, 1.4), ramp(190, 150, 90), nil, nil)
  sh(img, L.inter(circ(9, 26, 22), L.poly({ { 9, 26 }, { 2, 6 }, { 17, 1 }, { 31, 11 } })), CREAM, function(x, y, c, v, D)
    local a = atan(y - 26, x - 9)
    if math.abs(sin(a * 9)) < 0.18 and D(x, y) > 1.2 then return ramp(190, 150, 90).mid end
    if (x + y) % 6 == 0 and D(x, y) <= 3 then return CREAM.low end
  end)
end

W.W010 = function(img) -- 보리 도리깨: 긴 자루, 밧줄로 매달린 짧은 타격목
  sh(img, L.cap({ { 4, 28 }, { 19, 10 } }, 1.6, 1.4), WOOD, nil, nil)
  sh(img, L.cap({ { 19, 10 }, { 23, 7 }, { 26, 9 } }, 0.9, 0.9), ROPE, nil, nil)
  sh(img, L.cap({ { 25, 8 }, { 28, 18 } }, 2.8, 2.6), ramp(200, 160, 96), function(x, y, c, v, D)
    if y % 3 == 0 and D(x, y) > 1.2 then return ramp(200, 160, 96).low end
  end, nil)
end

W.W011 = function(img) -- 가시풀 뭉치: 갈고리 씨앗이 엉긴 마른 풀뭉치
  local P = ramp(184, 164, 92)
  local info = sh(img, L.union(circ(16, 16, 9.5), circ(11, 20, 5), circ(21, 12, 5.5)), P, dots(P.low, 7, 2), { 0.3, 0.2, true })
  for i = 0, 15 do
    local a = i * math.pi / 8 + 0.3
    local r1, r2 = 9.5, 13 + (i % 3)
    L.line(img, floor(16 + cos(a) * r1), floor(16 + sin(a) * r1), floor(16 + cos(a) * r2), floor(16 + sin(a) * r2), P.out)
  end
end

W.W012 = function(img) -- 갈퀴 뿌리: 두 갈래 중 하나만 안쪽으로 깊게 휜 질긴 뿌리
  local R = ramp(132, 92, 60)
  sh(img, L.cap({ { 5, 28 }, { 12, 19 }, { 19, 11 } }, 2.6, 1.9), R, dots(R.low, 5, 1), nil)
  sh(img, L.cap({ { 19, 11 }, { 23, 5 } }, 1.7, 1.2), R, nil, nil)
  sh(img, L.cap({ { 19, 11 }, { 26, 9 }, { 28, 15 }, { 25, 18 } }, 1.7, 1.2), R, nil, nil)
end

W.W013 = function(img) -- 튕김 솔방울: 비늘 틈에 수지가 밴 단단한 솔방울
  local C = ramp(150, 102, 62)
  sh(img, L.ellipse(16, 16, 8.5, 11.5, 15), C, function(x, y, c, v, D)
    if D(x, y) > 1.4 then
      if (x + (y // 2)) % 4 == 0 then return C.low end
      if (x * 13 + y * 7) % 19 == 0 then return L.col(244, 204, 90) end
    end
  end, { 0.3, 0.2, true })
  sh(img, L.cap({ { 19, 5 }, { 21, 2 } }, 1.4, 1.2), ramp(120, 80, 50), nil, nil)
end

W.W014 = function(img) -- 눈다짐 삽: 반달처럼 닳은 앞날, 흰 털 손잡이
  local FUR = ramp(240, 240, 246)
  sh(img, L.cap({ { 8, 27 }, { 19, 12 } }, 1.5, 1.4), ramp(196, 160, 110), nil, nil)
  sh(img, L.cap({ { 5, 30 }, { 9, 24 } }, 2.8, 2.6), FUR, dots(FUR.mid, 5, 1), nil)
  sh(img, L.sub(L.ellipse(22, 8, 7.5, 6.5, 40), L.ellipse(27, 2, 4.2, 4.2)), ramp(190, 150, 100), nil, { 0.3, 0.2, true })
end

W.W015 = function(img) -- 얼린 눈덩이: 거친 눈껍질 사이로 푸른 속심
  local S = ramp(232, 240, 250)
  sh(img, circ(16, 16, 10), S, function(x, y, c, v, D)
    if (x - 19) ^ 2 + (y - 14) ^ 2 <= 12 then return L.col(120, 180, 240) end
    if (x * 11 + y * 5) % 13 == 0 and D(x, y) > 1.4 then return S.low end
  end, { 0.3, 0.2, true })
end

local order = { "W001", "W003", "W004", "W005", "W006", "W007", "W008", "W009", "W010", "W011", "W012", "W013", "W014", "W015" }
for _, id in ipairs(order) do
  local img = L.newImage()
  W[id](img)
  img:saveAs(out .. "/" .. id .. ".png")
end
