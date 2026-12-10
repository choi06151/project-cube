-- 설원 신규 20종. 외관 문장만 그린다.
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring, Inter = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring, K.L.inter
  local items = {}
  local function add(num, slug, kor, fn) items[#items + 1] = { num = num, slug = slug, kor = kor, fn = fn } end
  local S = L.shade

  add("005", "echo-stone", "메아리돌", function(img)
    local ST = R(150, 154, 168)
    local s = S(img, E(16, 17, 13.4, 9), ST); L.gloss(img, s, ST, 0.15, 0.15, true)
    for _, r in ipairs({ 3.2, 6.4, 9.6 }) do
      for a = 0, 355, 6 do
        local x, y = 16 + math.cos(math.rad(a)) * r * 1.15, 17 + math.sin(math.rad(a)) * r * 0.76
        L.put(img, s, math.floor(x), math.floor(y), ST.out)
      end
    end
  end)

  add("034", "lightning-rod-whisker", "피뢰침 수염", function(img)
    local CU, BL = R(214, 120, 70), R(110, 190, 250)
    S(img, Cap({ { 5, 28 }, { 8, 18 }, { 15, 11 }, { 23, 7 } }, 1.7, 1.2), CU)
    S(img, Cap({ { 5, 28 }, { 6, 30.5 } }, 1.7, 1.7), CU)
    local b = S(img, Cir(24, 7, 5.2), BL); L.gloss(img, b, BL, 0.2, 0.2)
  end)

  add("037", "winter-hazelnut", "겨울 개암", function(img)
    local HZ, FR = R(170, 116, 66), R(236, 246, 255)
    local n = S(img, Cir(16, 17, 11.4), HZ)
    S(img, Cir(16, 18, 4.6), R(252, 248, 236))
    S(img, Inter(Cir(16, 17, 11.4), function(x, y) return (x + y) < 27 and not (((x - 16) ^ 2 + (y - 18) ^ 2) < 25) end), FR)
    L.put(img, n, 22, 20, HZ.top)
  end)

  add("044", "scented-oil-wick", "향유 심지", function(img)
    local GL, CL = R(244, 184, 60), R(226, 206, 160)
    local b = S(img, E(16, 21, 9, 9), GL); L.gloss(img, b, GL, 0.2, 0.2)
    S(img, Rect(12.5, 8, 19.5, 14), GL)
    S(img, Rect(11.5, 10, 20.5, 14), CL)
    L.line(img, 16, 10, 20, 5, CL.low); L.line(img, 12, 12, 20, 12, CL.low)
    S(img, E(26, 25, 2.2, 3.2), R(252, 220, 80))
  end)

  add("046", "inverted-umbrella-seed", "뒤집힌 우산씨", function(img)
    local PP = R(246, 246, 252)
    for i = -5, 5 do
      local ex, ey = 16 + i * 2.8, 4 + (i * i) * 0.22
      L.line(img, 16, 23, ex, ey, PP.low)
      img:drawPixel(math.floor(ex), math.floor(ey), PP.hi)
    end
    for i = -3, 3 do L.line(img, 16, 23, 16 + i * 1.7, 8 + i * i * 0.3, PP.mid) end
    S(img, E(16, 27, 1.9, 3.6), R(150, 106, 66))
  end)

  add("054", "echo-pouch", "산울림 주머니", function(img)
    local LE, CN = R(170, 116, 70), R(244, 180, 170)
    L.line(img, 12, 6, 20, 6, R(236, 218, 190).mid)
    local p = S(img, E(16, 18, 12.4, 10.6), LE); L.gloss(img, p, LE, 0.2, 0.15)
    S(img, Cap({ { 11, 9 }, { 16, 5 }, { 21, 9 } }, 2, 2), LE)
    for _, x in ipairs({ 8, 24 }) do local c = S(img, Cir(x, 18, 4), CN); L.put(img, c, x, 17, CN.low); L.put(img, c, x + (x < 16 and 1 or -1), 18, CN.low) end
  end)

  add("060", "mole-goggles", "두더지 안경", function(img)
    local BR, LS = R(150, 120, 80), R(210, 170, 120)
    L.line(img, 1, 14, 5, 15, R(110, 76, 50).mid); L.line(img, 27, 15, 31, 14, R(110, 76, 50).mid)
    S(img, Cap({ { 10, 16 }, { 22, 16 } }, 1.6, 1.6), BR)
    for _, x in ipairs({ 10, 22 }) do S(img, Cir(x, 16, 6.8), BR); local l = S(img, Cir(x, 16, 4.8), LS); L.put(img, l, x - 2, 14, L.WHITE); L.put(img, l, x + 1, 18, R(130, 90, 56).low) end
    S(img, Pl({ { 14, 21 }, { 18, 21 }, { 18, 24 }, { 16, 27 }, { 14, 24 } }), R(180, 190, 206))
  end)

  add("083", "silver-bookmark", "은박 책갈피", function(img)
    local SV, IN = R(214, 220, 232), R(70, 80, 170)
    for _, x in ipairs({ 13, 16, 19 }) do S(img, Cap({ { x, 21 }, { x + (x - 16) * 0.5, 30 } }, 1.2, 1.2), IN) end
    local b = S(img, Sub(Rect(8, 2, 24, 24), E(16, 11, 5.6, 3.1)), SV); L.gloss(img, b, SV, 0.15, 0.1, true)
    S(img, Cir(16, 11, 1.8), R(60, 90, 120))
  end)

  add("096", "pearl-alarm", "자개 알람", function(img)
    local PR, FC = R(206, 224, 236), R(246, 240, 226)
    local d = S(img, Cir(16, 17, 12.4), PR); L.gloss(img, d, PR, 0.15, 0.12, true)
    S(img, Cir(16, 17, 8), FC)
    L.line(img, 16, 17, 16, 11, FC.out); L.line(img, 16, 17, 20, 19, FC.out)
    S(img, Pl({ { 6, 8 }, { 16, 3 }, { 26, 8 }, { 16, 7 } }), R(150, 190, 214))
    for _, p in ipairs({ { 4, 20 }, { 28, 22 }, { 27, 11 } }) do img:drawPixel(p[1], p[2], L.col(230, 255, 130)); img:drawPixel(p[1] + 1, p[2], L.col(190, 240, 110)) end
  end)

  add("117", "snowhare-booties", "눈토끼 덧신", function(img)
    local FU = R(246, 246, 250)
    local BT = R(176, 196, 226)
    S(img, Pl({ { 6, 5 }, { 18, 5 }, { 19, 15 }, { 27, 19 }, { 28, 25 }, { 5, 25 }, { 4, 12 } }), BT)
    local s = S(img, E(16, 25, 14.4, 5.2), FU); L.gloss(img, s, FU, 0.12, 0.1)
    S(img, E(12, 6, 8, 3.2), FU)
    for _, t in ipairs({ { 27, 18 }, { 29.5, 22 }, { 27, 26 } }) do S(img, Cir(t[1], t[2], 2.5), FU) end
    L.line(img, 8, 12, 15, 13, BT.low); L.line(img, 7, 17, 15, 18, BT.low)
  end)

  add("118", "snow-eave-bell", "눈처마 종", function(img)
    local CR, SN = R(120, 166, 214), R(250, 252, 255)
    S(img, Cir(16, 26, 2.6), R(120, 100, 90))
    local b = S(img, Pl({ { 9, 10 }, { 23, 10 }, { 26, 24 }, { 6, 24 } }), CR); L.gloss(img, b, CR, 0.2, 0.2)
    S(img, Rect(5, 22, 27, 25), CR)
    local c = S(img, E(16, 9, 12, 5), SN); L.gloss(img, c, SN, 0.2, 0.2)
    S(img, Cap({ { 16, 5 }, { 16, 2 } }, 1.4, 1.4), R(120, 100, 90))
  end)

  add("119", "snowball-mold", "눈뭉치 틀", function(img)
    local IR = R(130, 140, 160)
    S(img, Cap({ { 9, 15 }, { 16, 3 } }, 1.7, 1.7), IR)
    S(img, Cap({ { 23, 15 }, { 16, 3 } }, 1.7, 1.7), IR)
    S(img, Inter(Cir(10, 21, 8), function(x, y) return x <= 13 end), IR)
    S(img, Inter(Cir(22, 21, 8), function(x, y) return x >= 19 end), IR)
    S(img, Rect(13, 18, 19, 24), R(184, 194, 212))
    S(img, Cir(16, 3.5, 2), R(214, 168, 66))
  end)

  add("120", "reindeer-nose-button", "순록 코단추", function(img)
    local RD, AN = R(224, 60, 60), R(190, 150, 100)
    S(img, Cap({ { 9, 11 }, { 7, 4 } }, 1.6, 1.4), AN); S(img, Cap({ { 23, 11 }, { 25, 4 } }, 1.6, 1.4), AN)
    S(img, Ring(16, 8, 8, 5.4), AN)
    local b = S(img, Cir(16, 20, 9), RD); L.gloss(img, b, RD, 0.2, 0.15)
    img:drawPixel(13, 19, RD.out); img:drawPixel(19, 19, RD.out); img:drawPixel(13, 22, RD.out); img:drawPixel(19, 22, RD.out)
    for a = 0, 330, 30 do img:drawPixel(math.floor(16 + math.cos(math.rad(a)) * 9.6), math.floor(20 + math.sin(math.rad(a)) * 9.6), RD.hi) end
  end)

  add("121", "snowshoe-drum", "설피 북판", function(img)
    local WD, SK = R(190, 140, 80), R(244, 232, 206)
    local o = S(img, E(16, 16, 12, 14.4), WD)
    S(img, E(16, 16, 9.4, 11.8), SK)
    for i = -3, 3 do L.line(img, 16 + i * 3, 5, 16 - i * 3, 27, WD.low) end
    for i = -3, 3 do L.line(img, 7, 16 + i * 3, 25, 16 - i * 3, SK.low) end
    S(img, Ring(16, 16, 12, 9.6), WD)
  end)

  add("122", "cotton-snow-quill", "솜눈 깃펜", function(img)
    local FE = R(250, 250, 255)
    S(img, Pl({ { 24, 3 }, { 29, 8 }, { 26, 13 }, { 20, 17 }, { 12, 22 }, { 14, 14 }, { 18, 8 } }), FE)
    S(img, Cap({ { 24, 4 }, { 8, 27 } }, 1.6, 0.8), R(226, 226, 236))
    L.line(img, 20, 10, 24, 14, FE.low); L.line(img, 16, 15, 19, 18, FE.low)
    S(img, Pl({ { 7, 25 }, { 10, 27 }, { 5, 31 }, { 5, 28 } }), R(40, 36, 50))
  end)

  add("123", "hearth-ash-pouch", "난롯재 주머니", function(img)
    local CL = R(150, 148, 156)
    S(img, Pl({ { 20, 9 }, { 26, 7 }, { 28, 12 }, { 24, 15 } }), R(230, 70, 40))
    img:drawPixel(25, 9, L.col(255, 210, 100)); img:drawPixel(26, 10, L.col(255, 190, 80))
    local p = S(img, E(15, 21, 10.5, 9), CL); L.gloss(img, p, CL, 0.2, 0.2)
    S(img, Pl({ { 11, 8 }, { 20, 8 }, { 21, 14 }, { 10, 14 } }), CL)
    L.line(img, 10, 13, 21, 13, R(200, 170, 110).mid)
    for _, q in ipairs({ { 11, 19 }, { 18, 24 }, { 14, 26 } }) do L.put(img, p, q[1], q[2], R(60, 56, 64).mid) end
  end)

  add("124", "snowman-carrot", "눈사람 당근", function(img)
    local OR = R(244, 142, 40)
    local c = S(img, Cap({ { 5, 6 }, { 14, 13 }, { 27, 26 } }, 4.2, 0.8), OR); L.gloss(img, c, OR, 0.1, 0.15)
    for _, l in ipairs({ { 10, 14, 13, 16 }, { 14, 17, 17, 19 }, { 18, 21, 20, 22 } }) do L.line(img, l[1], l[2], l[3], l[4], OR.low) end
    img:drawPixel(8, 8, L.col(40, 30, 30)); img:drawPixel(9, 8, L.col(40, 30, 30)); img:drawPixel(10, 10, L.col(40, 30, 30)); img:drawPixel(11, 10, L.col(40, 30, 30))
  end)

  add("125", "goat-wool-yarn", "산양 털실", function(img)
    local YN = R(246, 242, 232)
    local b = S(img, Cir(13.5, 14.5, 10), YN); L.gloss(img, b, YN, 0.18, 0.12, true)
    for _, l in ipairs({ { 5, 12, 20, 7 }, { 4, 17, 22, 11 }, { 7, 22, 23, 16 }, { 10, 5, 22, 22 }, { 6, 8, 18, 24 } }) do L.line(img, l[1], l[2], l[3], l[4], YN.low) end
    L.line(img, 20, 22, 25, 27, YN.mid); L.line(img, 25, 27, 29, 25, YN.mid)
    S(img, Pl({ { 24, 24 }, { 29, 26 }, { 28, 30 }, { 24, 29 } }), R(60, 50, 50))
  end)

  add("126", "sugar-frost-star", "설탕 서리별", function(img)
    local SG = R(196, 232, 248)
    local t1 = { { 16, 2 }, { 28, 23 }, { 4, 23 } }
    local t2 = { { 16, 30 }, { 4, 9 }, { 28, 9 } }
    local s = S(img, U(Pl(t1), Pl(t2)), SG); L.gloss(img, s, SG, 0.3, 0.2)
    L.line(img, 16, 8, 16, 24, SG.low); L.line(img, 9, 12, 23, 20, SG.mid); L.line(img, 23, 12, 9, 20, SG.mid)
  end)

  add("127", "snowdrift-zipper", "눈더미 지퍼", function(img)
    local CL, TH = R(246, 248, 252), R(36, 34, 44)
    S(img, Pl({ { 3, 3 }, { 14, 3 }, { 14, 29 }, { 3, 29 } }), CL)
    S(img, Pl({ { 18, 3 }, { 29, 3 }, { 29, 29 }, { 18, 29 } }), CL)
    for y = 4, 27, 3 do S(img, Rect(13, y, 16.5, y + 1.8), TH); S(img, Rect(15.5, y + 1.5, 19, y + 3.3), R(110, 110, 124)) end
    S(img, Rect(14, 1, 18, 6), R(214, 168, 66))
  end)

  return items
end
