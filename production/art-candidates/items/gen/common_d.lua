-- 공용 G076~G100. 외관 문장만 그린다.
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring, Inter = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring, K.L.inter
  local items = {}
  local function add(num, slug, kor, fn) items[#items + 1] = { num = num, slug = slug, kor = kor, fn = fn } end
  local S = L.shade

  add("G076", "latch-match", "빗장 성냥", function(img)
    local WD, MT, HD = R(150, 104, 66), R(232, 204, 140), R(214, 56, 44)
    S(img, Rect(3, 12, 8, 24), WD); S(img, Rect(24, 12, 29, 24), WD)
    S(img, Rect(8, 16, 24, 20), R(96, 66, 44))
    local m = S(img, Cap({ { 5, 18 }, { 22, 18 } }, 1.7, 1.7), MT); L.gloss(img, m, MT, 0.1, 0.1)
    S(img, Cir(24.5, 18, 3.2), HD)
  end)

  add("G077", "corner-envelope", "귀퉁이 봉투", function(img)
    local PA, RD = R(238, 226, 196), R(206, 50, 52)
    local e = S(img, Pl({ { 3, 7 }, { 29, 7 }, { 29, 26 }, { 3, 26 } }), PA); L.gloss(img, e, PA, 0.1, 0.1)
    L.line(img, 4, 8, 16, 18, PA.low); L.line(img, 28, 8, 16, 18, PA.low)
    S(img, Pl({ { 29, 26 }, { 29, 15 }, { 19, 26 } }), RD)
    S(img, Cir(25, 22, 2), R(150, 24, 34))
  end)

  add("G078", "crossroad-shoe-brush", "교차로 구두솔", function(img)
    local WD, BR = R(176, 120, 70), R(70, 56, 50)
    S(img, Pl({ { 16, 3 }, { 24, 14 }, { 8, 14 } }), WD)
    S(img, Rect(5, 14, 27, 18), WD)
    S(img, Pl({ { 5, 18 }, { 15, 18 }, { 12, 29 }, { 3, 29 } }), BR)
    S(img, Pl({ { 17, 18 }, { 27, 18 }, { 29, 29 }, { 20, 29 } }), R(100, 82, 70))
    for i = 0, 3 do L.line(img, 6 + i * 2, 20, 4 + i * 2, 27, BR.top); L.line(img, 19 + i * 2, 20, 21 + i * 2, 27, BR.top) end
  end)

  add("G079", "die-corner-cap", "주사위 모서리캡", function(img)
    local ME = R(170, 180, 200)
    S(img, Pl({ { 16, 3 }, { 28, 9 }, { 16, 15 }, { 4, 9 } }), R(210, 218, 232))
    S(img, Pl({ { 4, 9 }, { 16, 15 }, { 16, 28 }, { 4, 22 } }), ME)
    S(img, Pl({ { 28, 9 }, { 16, 15 }, { 16, 28 }, { 28, 22 } }), R(120, 130, 156))
    for _, p in ipairs({ { 8, 17 }, { 8, 20 }, { 12, 22 }, { 12, 25 } }) do img:drawPixel(p[1], p[2], ME.out) end
    for _, p in ipairs({ { 20, 19 }, { 24, 17 }, { 22, 23 } }) do img:drawPixel(p[1], p[2], L.WHITE) end
  end)

  add("G080", "six-ear-notebook", "여섯 귀 수첩", function(img)
    local CV, PG = R(80, 120, 170), R(246, 238, 214)
    S(img, Rect(6, 4, 26, 28), CV)
    local p = S(img, Rect(9, 6, 25, 26), PG); L.gloss(img, p, PG, 0.1, 0.1)
    for i = 0, 2 do
      S(img, Pl({ { 25, 7 + i * 7 }, { 29, 7 + i * 7 }, { 25, 11 + i * 7 } }), R(250, 250, 240))
      S(img, Pl({ { 6, 7 + i * 7 }, { 2, 7 + i * 7 }, { 6, 11 + i * 7 } }), R(250, 250, 240))
    end
    for i = 0, 3 do L.line(img, 12, 11 + i * 4, 22, 11 + i * 4, PG.low) end
  end)

  add("G081", "friction-generator", "마찰 발전기", function(img)
    local WD, CU, GR = R(150, 104, 66), R(214, 120, 64), R(150, 156, 172)
    S(img, Cap({ { 6, 27 }, { 15, 18 } }, 3, 3), WD)
    S(img, Rect(14, 6, 28, 16), CU)
    for x = 16, 26, 3 do L.line(img, x, 7, x, 15, CU.out) end
    S(img, Cir(12, 13, 6.2), GR)
    for a = 0, 330, 45 do S(img, Cir(12 + math.cos(math.rad(a)) * 6.4, 13 + math.sin(math.rad(a)) * 6.4, 1.4), GR) end
    S(img, Cir(12, 13, 2), R(60, 62, 76))
  end)

  add("G082", "tin-droplet", "양은 물방울", function(img)
    local TN = R(176, 190, 206)
    local d = S(img, U(Pl({ { 16, 3 }, { 25, 18 }, { 7, 18 } }), E(16, 19, 9.4, 8.4)), TN); L.gloss(img, d, TN, 0.2, 0.3, true)
    for _, p in ipairs({ { 12, 20 }, { 19, 16 }, { 21, 23 }, { 15, 25 } }) do L.put(img, d, p[1], p[2], TN.low); L.put(img, d, p[1] + 1, p[2], TN.top) end
  end)

  add("G083", "safety-pin-spring", "안전핀 튕김쇠", function(img)
    local SV, SP = R(196, 200, 214), R(220, 160, 56)
    S(img, Cap({ { 6, 10 }, { 26, 10 } }, 1.8, 1.8), SV)
    S(img, Cap({ { 6, 22 }, { 26, 22 } }, 1.8, 1.8), SV)
    S(img, Sub(Cir(6, 16, 7), Cir(6, 16, 4.4)), SV)
    S(img, Rect(23, 7, 29, 25), R(120, 126, 146))
    for y = 9, 23, 3 do S(img, E(16, y, 6, 1.5), SP) end
  end)

  add("G084", "heel-stud", "뒤축 징", function(img)
    local LE, ST = R(120, 84, 60), R(200, 204, 216)
    local h = S(img, Pl({ { 4, 6 }, { 22, 6 }, { 22, 22 }, { 28, 24 }, { 28, 26 }, { 4, 26 } }), LE); L.gloss(img, h, LE, 0.1, 0.1)
    S(img, Rect(4, 22, 28, 27), R(70, 50, 40))
    for i = 0, 2 do S(img, Pl({ { 7 + i * 6, 24 }, { 12 + i * 6, 24 }, { 11 + i * 6, 29 }, { 8 + i * 6, 29 } }), ST) end
  end)

  add("G085", "half-brick", "반쪽 벽돌", function(img)
    local BK = R(192, 84, 60)
    local b = S(img, Pl({ { 4, 10 }, { 28, 10 }, { 28, 24 }, { 4, 24 } }), BK); L.gloss(img, b, BK, 0.1, 0.1, true)
    S(img, Pl({ { 4, 10 }, { 8, 5 }, { 28, 5 }, { 28, 10 } }), R(226, 120, 84))
    S(img, E(17, 18, 5, 3.2), BK)
    for _, p in ipairs({ { 8, 20 }, { 22, 13 }, { 25, 21 } }) do L.put(img, b, p[1], p[2], BK.low) end
  end)

  add("G086", "pot-strainer", "항아리 거름망", function(img)
    local CL, MS = R(176, 112, 76), R(200, 206, 214)
    S(img, E(16, 20, 11, 8), CL)
    S(img, E(16, 12, 11.4, 5), CL)
    S(img, E(16, 12, 9.4, 3.4), MS)
    for x = 9, 23, 2 do L.line(img, x, 10, x, 14, MS.low) end
    L.line(img, 8, 12, 24, 12, MS.low)
    S(img, E(23, 25, 1.6, 2.4), R(110, 190, 250)); S(img, E(8, 27, 1.2, 1.8), R(110, 190, 250))
  end)

  add("G087", "lightning-photo-plate", "번갯불 사진판", function(img)
    local GL = R(52, 58, 76)
    S(img, Rect(5, 4, 27, 28), GL)
    local bolt = Pl({ { 18, 6 }, { 10, 18 }, { 15, 18 }, { 12, 27 }, { 22, 14 }, { 17, 14 }, { 21, 6 } })
    for y = 0, 31 do for x = 0, 31 do if bolt(x + .5, y + .5) then img:drawPixel(x, y, L.WHITE) end end end
    L.line(img, 7, 6, 11, 6, GL.top); L.line(img, 7, 6, 7, 10, GL.top)
  end)

  add("G088", "quote-shard-box", "따옴표 파편함", function(img)
    local WD, SH = R(150, 110, 78), R(220, 226, 238)
    local b = S(img, Rect(4, 9, 28, 26), WD); L.gloss(img, b, WD, 0.1, 0.1)
    for _, x0 in ipairs({ 8, 17 }) do
      S(img, Cir(x0 + 2.2, 15, 2.8), R(50, 34, 28)); S(img, Pl({ { x0, 17 }, { x0 + 4, 17 }, { x0 + 1, 23 } }), R(50, 34, 28))
    end
    S(img, Pl({ { 22, 4 }, { 27, 8 }, { 20, 9 } }), SH)
  end)

  add("G089", "broken-spring-board", "부러진 도약판", function(img)
    local WD, SP = R(206, 160, 100), R(190, 196, 210)
    S(img, Pl({ { 3, 20 }, { 15, 15 }, { 16, 19 }, { 5, 25 } }), WD)
    S(img, Pl({ { 15, 15 }, { 28, 8 }, { 30, 12 }, { 16, 19 } }), WD)
    L.line(img, 15, 15, 16, 19, WD.out)
    for y = 20, 28, 2 do S(img, E(20 + (y % 4), y, 4, 1.2), SP) end
  end)

  add("G090", "wet-paste-brush", "물먹은 풀칠솔", function(img)
    local WD, BR = R(190, 138, 84), R(226, 216, 170)
    S(img, Cap({ { 25, 5 }, { 17, 15 } }, 2.4, 3.2), WD)
    S(img, Rect(12, 14, 22, 17), R(170, 176, 190))
    local b = S(img, Pl({ { 12, 17 }, { 22, 17 }, { 24, 24 }, { 15, 29 }, { 8, 24 } }), BR); L.gloss(img, b, BR, 0.2, 0.1)
    for _, p in ipairs({ { 12, 22 }, { 18, 21 }, { 15, 25 } }) do L.put(img, b, p[1], p[2], BR.low) end
    S(img, E(6, 27, 2.4, 3), R(110, 190, 250)); S(img, E(27, 26, 2.4, 3), R(110, 190, 250))
  end)

  add("G091", "tool-belt-pocket", "공구집 덧주머니", function(img)
    local CV = R(176, 148, 100)
    S(img, Rect(3, 4, 29, 28), CV)
    S(img, Pl({ { 6, 12 }, { 17, 12 }, { 17, 26 }, { 6, 26 } }), R(130, 104, 70))
    for x = 7, 16, 2 do img:drawPixel(x, 12, L.WHITE) end
    L.line(img, 20, 8, 20, 22, CV.out); L.line(img, 20, 8, 26, 8, CV.out); L.line(img, 26, 8, 26, 22, CV.out); L.line(img, 20, 22, 26, 22, CV.out)
    for y = 9, 21, 3 do img:drawPixel(20, y, L.WHITE); img:drawPixel(26, y, L.WHITE) end
    L.line(img, 23, 10, 23, 18, L.WHITE); L.line(img, 21, 18, 25, 18, L.WHITE)
  end)

  add("G092", "bitten-apple-core", "한입 사과심", function(img)
    local AP, SD = R(214, 60, 56), R(246, 238, 210)
    S(img, E(16, 16, 5.6, 10.5), SD)
    local t = S(img, Sub(U(E(12, 8, 6, 4.5), E(20, 8, 6, 4.5)), Cir(16, 5, 2)), AP); L.gloss(img, t, AP, 0.15, 0.2)
    S(img, Sub(U(E(16, 25, 8, 5), E(23, 24, 3, 3)), Cir(24, 28, 3.5)), AP)
    S(img, Cap({ { 16, 2 }, { 18, 5 } }, 1.1, 1.1), R(110, 76, 46))
    for _, p in ipairs({ { 14, 13 }, { 17, 13 }, { 15, 18 }, { 18, 18 } }) do S(img, E(p[1], p[2], 1.2, 1.8), R(80, 50, 36)) end
  end)

  add("G093", "museum-tag", "박물관 꼬리표", function(img)
    local IV = R(240, 232, 208)
    local t = S(img, Pl({ { 9, 8 }, { 23, 8 }, { 26, 12 }, { 26, 28 }, { 6, 28 }, { 6, 12 } }), IV); L.gloss(img, t, IV, 0.15, 0.2)
    S(img, Cir(16, 11, 1.6), R(50, 40, 40))
    S(img, Cir(12, 20, 3), R(50, 40, 40)); S(img, Pl({ { 20, 17 }, { 24, 23 }, { 17, 23 } }), R(50, 40, 40))
    S(img, Cap({ { 16, 11 }, { 18, 3 }, { 25, 3 } }, 0.7, 0.7), R(150, 70, 56))
  end)

  add("G094", "coin-return", "동전 반환구", function(img)
    local BR = R(220, 170, 64)
    local p = S(img, Rect(4, 5, 28, 28), BR); L.gloss(img, p, BR, 0.1, 0.1)
    S(img, Rect(11, 7, 21, 20), R(70, 46, 34))
    S(img, E(16, 20, 7, 3), R(70, 46, 34))
    S(img, Cir(16, 18, 3.2), R(120, 230, 150))
    L.line(img, 8, 25, 24, 25, BR.low)
  end)

  add("G095", "bare-hand-ring", "맨손 약속반지", function(img)
    local SV = R(206, 210, 226)
    local r = S(img, Ring(16, 16, 13, 7.2), SV); L.gloss(img, r, SV, 0.2, 0.15)
    for y = 20, 25 do L.put(img, r, 14, y, SV.low); L.put(img, r, 17, y, SV.low) end
    for _, p in ipairs({ { 6, 8 }, { 8, 6 }, { 11, 4 } }) do L.put(img, r, p[1], p[2], SV.low) end
  end)

  add("G096", "ghost-holster", "반투명 홀스터", function(img)
    local LE = R(160, 140, 124)
    S(img, Pl({ { 7, 4 }, { 25, 4 }, { 25, 20 }, { 21, 28 }, { 11, 28 }, { 7, 20 } }), LE)
    S(img, Pl({ { 10, 8 }, { 22, 8 }, { 22, 19 }, { 19, 25 }, { 13, 25 }, { 10, 19 } }), R(210, 200, 190))
    L.line(img, 12, 10, 12, 21, L.WHITE); L.line(img, 12, 10, 20, 10, L.WHITE); L.line(img, 20, 10, 20, 21, L.WHITE); L.line(img, 12, 21, 20, 21, L.WHITE)
  end)

  add("G097", "relay-flag", "교대 깃발", function(img)
    S(img, Cap({ { 6, 29 }, { 6, 3 } }, 1.4, 1.4), R(150, 104, 66))
    S(img, Pl({ { 7, 5 }, { 28, 5 }, { 28, 13 }, { 7, 13 } }), R(220, 60, 56))
    S(img, Pl({ { 17, 5 }, { 28, 5 }, { 28, 13 }, { 17, 13 } }), R(70, 120, 210))
    S(img, Pl({ { 7, 14 }, { 28, 14 }, { 28, 22 }, { 7, 22 } }), R(70, 120, 210))
    S(img, Pl({ { 17, 14 }, { 28, 14 }, { 28, 22 }, { 17, 22 } }), R(220, 60, 56))
  end)

  add("G098", "packing-twine", "포장용 노끈", function(img)
    local TW = R(176, 128, 80)
    local b = S(img, Ring(14, 16, 11, 6), TW); L.gloss(img, b, TW, 0.15, 0.15)
    for a = 20, 340, 40 do L.put(img, b, math.floor(14 + math.cos(math.rad(a)) * 8.5), math.floor(16 + math.sin(math.rad(a)) * 8.5), TW.low) end
    S(img, Cap({ { 22, 22 }, { 27, 26 }, { 26, 29 } }, 1.4, 1.4), TW)
    S(img, Sub(E(27, 28, 3.4, 2.6), E(27, 28, 1.6, 1.0)), TW)
  end)

  add("G099", "repairman-alarm", "수리공의 자명종", function(img)
    local BL, BR, CR = R(90, 140, 190), R(220, 170, 64), R(246, 238, 210)
    S(img, Cir(9, 7, 3.4), BR); S(img, Cir(23, 7, 3.4), BR)
    S(img, Cap({ { 11, 26 }, { 8, 29 } }, 1.5, 1.5), BL); S(img, Cap({ { 21, 26 }, { 24, 29 } }, 1.5, 1.5), BL)
    local c = S(img, Cir(16, 17, 10.6), BL); L.gloss(img, c, BL, 0.15, 0.1)
    S(img, Cir(16, 17, 7.6), CR)
    L.line(img, 16, 17, 16, 12, CR.out); L.line(img, 16, 17, 20, 19, CR.out)
    S(img, Cap({ { 16, 5 }, { 16, 8 } }, 1, 1), BR)
    S(img, Cap({ { 27, 20 }, { 30, 30 } }, 1.2, 1.2), R(150, 156, 172)); S(img, Sub(Cir(27, 18, 3), Cir(27, 18, 1.2)), R(150, 156, 172))
  end)

  add("G100", "last-page-pressed-flower", "마지막 장의 압화", function(img)
    local PG, FL = R(240, 228, 196), R(252, 252, 255)
    local p = S(img, Rect(5, 3, 27, 29), PG); L.gloss(img, p, PG, 0.1, 0.1)
    L.line(img, 8, 6, 8, 26, PG.low)
    for i = 0, 4 do
      local a = math.rad(i * 72 - 90)
      S(img, E(16 + math.cos(a) * 4.6, 13 + math.sin(a) * 4.6, 3, 3), FL)
    end
    S(img, Cir(16, 13, 2.2), R(244, 200, 70))
    S(img, Cap({ { 16, 19 }, { 15, 25 } }, 0.9, 0.9), R(90, 150, 80))
    S(img, Cap({ { 22, 22 }, { 22, 27 } }, 0.9, 0.9), R(236, 226, 200))
    S(img, E(22, 20, 1.6, 2.2), R(252, 200, 80))
  end)

  return items
end
