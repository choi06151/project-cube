-- 초원 신규 15종 (001·003·013·020·021 은 이미 완성). 외관 문장만 그린다.
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring
  local items = {}
  local function add(num, slug, kor, fn) items[#items + 1] = { num = num, slug = slug, kor = kor, fn = fn } end
  local S = L.shade

  add("026", "reverse-weight-clock", "역추 시계", function(img)
    local LEAD, BR, CR = R(124, 130, 150), R(214, 164, 60), R(246, 238, 208)
    local w = S(img, Cap({ { 16, 12 }, { 16, 3.5 } }, 4.4, 2.2), LEAD); L.gloss(img, w, LEAD, 0.2, 0.2)
    S(img, Cir(16, 20.5, 10.5), BR)
    local f = S(img, Cir(16, 20.5, 7.6), CR)
    L.line(img, 16, 20, 16, 15, CR.out); L.line(img, 16, 20, 20, 22, CR.out)
    L.line(img, 10, 15, 16, 21, BR.out); L.line(img, 16, 21, 15, 27, BR.out); L.line(img, 17, 21, 23, 24, BR.out)
    L.put(img, f, 11, 16, L.WHITE)
  end)

  add("035", "golden-silkworm", "황금 누에", function(img)
    local GOLD, THR = R(236, 188, 58), R(252, 228, 140)
    for i = 0, 3 do S(img, Cir(6.5 + i * 4.8, 19 - (i % 2), 5.0 + i * 0.2), GOLD) end
    local h = S(img, Cir(25, 17, 6.2), GOLD); L.gloss(img, h, GOLD, 0.2, 0.15)
    img:drawPixel(27, 15, GOLD.out); img:drawPixel(27, 18, GOLD.out); img:drawPixel(28, 15, GOLD.out); img:drawPixel(28, 18, GOLD.out)
    S(img, Sub(E(15.5, 17.5, 3.6, 10.5), E(15.5, 17.5, 1.8, 8.8)), THR)
  end)

  add("041", "shepherd-whistle", "양치기 호각", function(img)
    local BONE, WOOL = R(238, 228, 200), R(252, 252, 255)
    local b = S(img, Cap({ { 6, 23 }, { 21, 12 } }, 4.4, 4.0), BONE); L.gloss(img, b, BONE, 0.2, 0.3)
    S(img, E(13.5, 15.5, 2.2, 1.5, -35), R(60, 40, 30))
    L.line(img, 22, 14, 25, 17, BONE.out)
    for _, p in ipairs({ { 25, 14 }, { 27, 18 }, { 24, 21 } }) do S(img, Cir(p[1], p[2], 2.5), WOOL) end
  end)

  add("055", "weathervane-feather", "풍향계 깃", function(img)
    local BR, FE = R(214, 168, 66), R(236, 216, 170)
    S(img, Cap({ { 16, 29.5 }, { 16, 10 } }, 1.4, 1.4), BR)
    S(img, Pl({ { 3, 5 }, { 11, 4 }, { 13, 9 }, { 11, 14 }, { 3, 13 }, { 6, 9 } }), FE)
    L.line(img, 5, 9, 12, 9, FE.out); L.line(img, 6, 6, 10, 8, FE.low); L.line(img, 6, 12, 10, 10, FE.low)
    local a = S(img, Pl({ { 11, 7.5 }, { 22, 7.5 }, { 22, 4.5 }, { 29, 9 }, { 22, 13.5 }, { 22, 10.5 }, { 11, 10.5 } }), BR)
    L.put(img, a, 16, 8, BR.hi); L.put(img, a, 17, 8, BR.hi)
    S(img, Cir(16, 9, 2.2), R(180, 130, 40))
  end)

  add("056", "bent-candle", "허리 굽은 초", function(img)
    local WAX, FL = R(246, 238, 210), R(255, 170, 50)
    S(img, Pl({ { 19, 4 }, { 27, 3 }, { 31, 9 }, { 27, 15 }, { 19, 14 } }), FL)
    S(img, Pl({ { 21, 7 }, { 26, 6 }, { 29, 9 }, { 26, 12 }, { 21, 11.5 } }), R(255, 238, 140))
    local c = S(img, Cap({ { 11, 29.5 }, { 11, 20 }, { 13.5, 13 }, { 19, 9.5 } }, 4.6, 4.0), WAX); L.gloss(img, c, WAX, 0.15, 0.35)
    L.line(img, 18, 7, 20, 11, WAX.out)
    for i = 0, 2 do L.line(img, 7 + i, 23 + i * 2, 9 + i, 24 + i * 2, WAX.low) end
  end)

  add("076", "pinwheel-shield", "바람개비 방패", function(img)
    local ST, BL, WH = R(150, 160, 180), R(86, 124, 176), R(236, 244, 252)
    S(img, Cir(16, 16, 13), ST)
    S(img, Cir(16, 16, 10), BL)
    local bl = { { { 16, 16 }, { 16, 7 }, { 21, 11 } }, { { 16, 16 }, { 25, 16 }, { 21, 21 } }, { { 16, 16 }, { 16, 25 }, { 11, 21 } }, { { 16, 16 }, { 7, 16 }, { 11, 11 } } }
    for _, t in ipairs(bl) do S(img, Pl(t), WH) end
    local r = S(img, Cir(16, 16, 2.6), R(214, 168, 66)); L.put(img, r, 15, 15, L.WHITE)
  end)

  add("099", "carousel-horseshoe", "회전목마 말굽", function(img)
    local POLE, GD = R(246, 240, 236), R(236, 192, 70)
    local p = S(img, Cap({ { 16, 1.5 }, { 16, 30.5 } }, 1.9, 1.9), POLE)
    for y = 4, 28, 4 do L.line(img, 15, y, 17, y + 2, R(220, 60, 70).mid) end
    S(img, Sub(Sub(E(16, 18, 10, 10), E(16, 18, 5.4, 5.4)), Rect(4, 0, 28, 14)), GD, function(x, y, c1, v, D, lit) return nil end)
    for _, q in ipairs({ { 8, 19 }, { 9, 24 }, { 24, 19 }, { 23, 24 } }) do img:drawPixel(q[1], q[2], GD.out) end
    L.put(img, p, 16, 14, POLE.hi)
  end)

  add("101", "dandelion-balloon", "민들레 풍선", function(img)
    local FL, PB = R(246, 246, 252), R(140, 134, 140)
    L.line(img, 16, 17, 16, 24, R(110, 150, 70).mid)
    S(img, E(16, 27, 3.2, 2.6), PB)
    local f = S(img, Cir(16, 10.5, 9.2), FL); L.gloss(img, f, FL, 0.2, 0.15, true)
    for a = 0, 330, 30 do
      local x, y = 16 + math.cos(math.rad(a)) * 6.4, 10.5 + math.sin(math.rad(a)) * 6.4
      L.put(img, f, math.floor(x), math.floor(y), FL.low)
    end
  end)

  add("102", "grasshopper-spring", "메뚜기 용수철", function(img)
    local GR = R(110, 190, 70)
    S(img, Cap({ { 5, 25 }, { 11, 11 }, { 19, 24 }, { 27, 8 } }, 2.4, 2.4), GR)
    for _, p in ipairs({ { 11, 11 }, { 19, 24 } }) do S(img, Cir(p[1], p[2], 3.1), R(80, 150, 50)) end
    S(img, Pl({ { 26, 8 }, { 31, 4 }, { 30, 10 } }), GR)
  end)

  add("103", "fieldmouse-key", "들쥐 창고열쇠", function(img)
    local BR, GR = R(214, 166, 62), R(244, 226, 150)
    S(img, Cap({ { 14, 14 }, { 27, 27 } }, 1.8, 1.8), BR)
    S(img, Rect(23, 26, 26, 29), BR); S(img, Rect(20, 23, 23, 26.5), BR)
    S(img, Cir(5.5, 5.5, 3), BR); S(img, Cir(13.5, 4.5, 3), BR)
    local h = S(img, E(10, 11, 7.5, 6.5), BR); L.gloss(img, h, BR, 0.2, 0.15)
    img:drawPixel(7, 10, BR.out); img:drawPixel(7, 11, BR.out); img:drawPixel(4, 13, BR.out)
    S(img, E(12.5, 15.5, 2.8, 1.5, 20), GR)
  end)

  add("104", "burr-bracelet", "도깨비풀 고리", function(img)
    local BR, HK = R(150, 100, 56), R(200, 150, 90)
    for a = 0, 345, 15 do
      local ca, sa = math.cos(math.rad(a)), math.sin(math.rad(a))
      L.line(img, 16 + ca * 10, 16 + sa * 10, 16 + ca * 13.8, 16 + sa * 13.8 + ((a % 30 == 0) and 0 or 0), HK.mid)
    end
    S(img, Ring(16, 16, 11.5, 7), BR)
    for a = 0, 345, 30 do
      local ca, sa = math.cos(math.rad(a)), math.sin(math.rad(a))
      img:drawPixel(math.floor(16 + ca * 14), math.floor(16 + sa * 14), HK.hi)
    end
  end)

  add("105", "lark-throat", "종달새 목청", function(img)
    local EG, FE = R(240, 226, 190), R(150, 108, 66)
    local e = S(img, E(14.5, 20, 8, 9.6), EG); L.gloss(img, e, EG, 0.2, 0.2)
    for _, p in ipairs({ { 12, 14 }, { 16, 16 }, { 13, 19 }, { 17, 22 } }) do L.put(img, e, p[1], p[2], R(70, 50, 40).mid) end
    L.put(img, e, 18, 17, EG.low); L.put(img, e, 11, 24, EG.low)
    S(img, Cap({ { 15, 12 }, { 24, 3.5 } }, 1.6, 0.9), FE)
    S(img, Pl({ { 17, 9 }, { 26, 2.5 }, { 25, 8 }, { 19, 12 } }), FE)
    L.line(img, 18, 10, 25, 4, FE.low)
  end)

  add("106", "hay-pillow", "건초 베개", function(img)
    local HY = R(228, 190, 88)
    local p = S(img, E(16, 18, 13.5, 9), HY); L.gloss(img, p, HY, 0.2, 0.15, true)
    S(img, E(17, 17.5, 8, 4.6), R(180, 140, 60))
    for i = 0, 5 do L.line(img, 6 + i * 4, 21, 8 + i * 4, 15, HY.low) end
    L.line(img, 6, 26, 4, 30, R(150, 100, 60).mid); L.line(img, 8, 26, 8, 30, R(150, 100, 60).mid)
  end)

  add("107", "wolf-fang", "이리 송곳니", function(img)
    local FG, LF = R(206, 206, 214), R(110, 190, 90)
    local f = S(img, Cap({ { 11, 6 }, { 13, 17 }, { 21, 29.5 } }, 7.2, 0.8), FG); L.gloss(img, f, FG, 0.15, 0.15)
    S(img, E(11, 10, 4.2, 2.0, 55), LF)
    L.line(img, 9, 8, 13, 12, LF.low)
  end)

  add("108", "sundial-seed", "해시계 씨앗", function(img)
    local SD, SP = R(170, 118, 66), R(120, 86, 56)
    S(img, Cap({ { 16, 15 }, { 16, 2 } }, 2.6, 0.6), SP)
    local b = S(img, E(16, 22, 10.5, 8), SD); L.gloss(img, b, SD, 0.18, 0.2)
    L.line(img, 10, 20, 12, 28, SD.low); L.line(img, 16, 16, 16, 29, SD.low); L.line(img, 22, 20, 20, 28, SD.low)
    L.line(img, 17, 15, 28, 21, SD.out)
  end)

  return items
end
