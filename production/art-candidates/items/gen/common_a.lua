-- 공용 G001~G025. 외관 문장만 그린다.
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring, Inter = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring, K.L.inter
  local items = {}
  local function add(num, slug, kor, fn) items[#items + 1] = { num = num, slug = slug, kor = kor, fn = fn } end
  local S = L.shade

  add("G001", "piercing-receipt", "관통 영수증", function(img)
    local PA = R(244, 238, 220)
    local shape = Pl({ { 8, 3 }, { 24, 3 }, { 24, 28 }, { 21, 26 }, { 18.5, 28 }, { 16, 26 }, { 13.5, 28 }, { 11, 26 }, { 8, 28 } })
    local p = S(img, Sub(Sub(shape, Cir(16, 10, 3.2)), Cir(16, 19.5, 3.2)), PA); L.gloss(img, p, PA, 0.15, 0.1)
    L.line(img, 11, 5, 20, 5, PA.low); L.line(img, 11, 24, 18, 24, PA.low)
  end)

  add("G002", "one-arm-scale", "외팔 저울", function(img)
    local BR = R(214, 164, 60)
    S(img, Rect(14.5, 8, 17.5, 27), BR); S(img, E(16, 28, 7, 2.2), BR)
    S(img, Cap({ { 5, 7 }, { 27, 11 } }, 1.4, 1.4), BR)
    S(img, Cap({ { 3, 12 }, { 9, 12 } }, 1.2, 1.2), BR)
    L.line(img, 6, 8, 6, 12, BR.out)
    L.line(img, 27, 11, 24, 21, BR.low); L.line(img, 27, 11, 30, 21, BR.low)
    local p = S(img, Sub(E(27, 22, 4.6, 2.6), Rect(0, 0, 32, 20.5)), BR); L.gloss(img, p, BR, 0.2, 0.1)
    S(img, Cir(16, 7, 2.4), BR)
  end)

  add("G003", "curved-stamp-knife", "휘어진 우표칼", function(img)
    local ST, WD = R(190, 200, 214), R(160, 104, 64)
    local b = S(img, Cap({ { 4, 25 }, { 8, 12 }, { 17, 6 }, { 25, 6 } }, 2.6, 1.4), ST); L.gloss(img, b, ST, 0.1, 0.4)
    S(img, Cap({ { 24, 5.5 }, { 29, 4 } }, 2.4, 2.4), WD)
    L.put(img, b, 8, 17, ST.out); L.put(img, b, 8, 18, ST.out)
  end)

  add("G004", "magpie-skewer", "까치 꼬챙이", function(img)
    local BK, SV = R(52, 50, 66), R(216, 224, 236)
    S(img, Cap({ { 4, 28 }, { 26, 5 } }, 1.4, 1.0), BK)
    S(img, Pl({ { 22, 3 }, { 28, 2 }, { 30, 8 }, { 24, 8 } }), BK)
    for _, p in ipairs({ { 12, 20 }, { 18, 13 } }) do
      S(img, Pl({ { p[1], p[2] - 3 }, { p[1] + 4, p[2] }, { p[1] + 1, p[2] + 4 }, { p[1] - 3, p[2] + 1 } }), SV)
    end
    S(img, Pl({ { 24, 20 }, { 28, 22 }, { 25, 26 } }), SV)
  end)

  add("G005", "double-lens-cap", "두 겹 렌즈뚜껑", function(img)
    local CL, SP = R(150, 206, 234), R(120, 124, 140)
    local o = S(img, Cir(16, 16, 12.5), SP)
    S(img, Inter(Cir(16, 16, 9.5), function(x, y) return x < 16 end), CL)
    L.gloss(img, o, SP, 0.12, 0.12)
    for _, p in ipairs({ { 19, 9 }, { 22, 12 }, { 18, 15 }, { 23, 17 }, { 20, 20 }, { 17, 22 }, { 24, 21 }, { 21, 24 }, { 18, 11 } }) do L.put(img, o, p[1], p[2], SP.top) end
    L.line(img, 16, 7, 16, 25, SP.out)
  end)

  add("G006", "pencil-sharpener-collar", "연필깎이 깃", function(img)
    local WD, LD = R(236, 196, 120), R(70, 70, 84)
    S(img, Pl({ { 5, 27 }, { 12, 12 }, { 17, 17 } }), WD)
    S(img, Pl({ { 5, 27 }, { 8.5, 20 }, { 10.5, 22.5 } }), LD)
    S(img, Cap({ { 13, 14 }, { 26, 5 } }, 3.6, 3.6), R(220, 70, 70))
    for i = 0, 3 do
      local cx, cy = 12 + i * 2.5, 20 - i * 2.8
      S(img, Cap({ { cx - 6, cy + 3 }, { cx, cy - 1 }, { cx + 6, cy + 3 } }, 1.5, 1.5), WD)
    end
  end)

  add("G007", "hatched-tag", "빗금 표찰", function(img)
    local IR = R(130, 140, 156)
    local t = S(img, Sub(Pl({ { 5, 9 }, { 22, 9 }, { 28, 16 }, { 22, 23 }, { 5, 23 } }), Cir(23, 16, 1.7)), IR); L.gloss(img, t, IR, 0.1, 0.1)
    L.line(img, 9, 20, 15, 12, IR.out); L.line(img, 12, 21, 18, 13, IR.out)
    L.line(img, 10, 20, 16, 12, IR.low); L.line(img, 13, 21, 19, 13, IR.low)
  end)

  add("G008", "finger-sling", "손가락 투석대", function(img)
    local LE = R(176, 116, 70)
    S(img, Sub(E(10, 22, 6, 5), E(10, 22, 3, 2.4)), LE)
    S(img, Sub(E(22, 22, 6, 5), E(22, 22, 3, 2.4)), LE)
    local p = S(img, E(16, 11, 7, 5), LE); L.gloss(img, p, LE, 0.2, 0.15)
    S(img, Cap({ { 11, 14 }, { 10, 19 } }, 1.2, 1.2), LE); S(img, Cap({ { 21, 14 }, { 22, 19 } }, 1.2, 1.2), LE)
    S(img, Cir(16, 11, 2.2), R(150, 150, 160))
  end)

  add("G009", "tailor-plumb-line", "재단사의 추선", function(img)
    local PB, TH = R(120, 126, 150), R(240, 230, 210)
    S(img, Cap({ { 16, 2 }, { 16, 15 } }, 0.9, 0.9), TH)
    local d = S(img, Pl({ { 16, 29.5 }, { 8, 19 }, { 9.5, 14 }, { 22.5, 14 }, { 24, 19 } }), PB); L.gloss(img, d, PB, 0.2, 0.2)
    S(img, Rect(13, 12, 19, 15), R(214, 164, 60))
  end)

  add("G010", "ear-shell-coal", "귓속 조개탄", function(img)
    local BR, SH = R(206, 150, 64), R(246, 214, 200)
    local c = S(img, Pl({ { 9, 8 }, { 23, 8 }, { 24, 28 }, { 8, 28 } }), BR); L.gloss(img, c, BR, 0.15, 0.1)
    S(img, E(16, 8, 7.5, 2.2), R(80, 56, 30))
    S(img, E(16, 17, 5.5, 4.6, -20), SH)
    for i = -1, 1 do L.line(img, 16 + i * 2, 13, 16 + i * 3, 21, SH.low) end
    S(img, Cir(12, 18, 1.8), SH)
  end)

  add("G011", "joined-ruler", "잇대기 자", function(img)
    local WD = R(210, 160, 96)
    S(img, Cap({ { 3, 22 }, { 14, 22 } }, 3.4, 3.4), WD)
    local j = S(img, Cap({ { 14, 22 }, { 14, 12 } }, 3.2, 3.2), WD)
    S(img, Cap({ { 14, 12 }, { 28, 12 } }, 3.4, 3.4), WD)
    for x = 5, 12, 3 do L.line(img, x, 20, x, 22, WD.out) end
    for x = 17, 26, 3 do L.line(img, x, 10, x, 12, WD.out) end
    L.put(img, j, 14, 17, R(90, 90, 100).mid)
  end)

  add("G012", "missed-beat-drumsticks", "박자 놓친 북채", function(img)
    local WD, BL = R(220, 170, 100), R(250, 244, 230)
    S(img, Cap({ { 4, 28 }, { 12, 16 } }, 1.4, 1.4), WD); S(img, Cap({ { 12, 16 }, { 14, 10 } }, 1.4, 1.4), WD)
    S(img, Cap({ { 15, 29 }, { 24, 16 } }, 1.4, 1.4), WD)
    S(img, Cap({ { 25, 14 }, { 27, 11 } }, 1.4, 1.4), WD)
    S(img, Cir(14.5, 7.5, 3.6), BL); S(img, Cir(27.5, 8, 3.6), BL)
  end)

  add("G013", "double-sided-comb", "양면 빗", function(img)
    local BN = R(238, 226, 190)
    for x = 5, 28, 4.6 do S(img, Rect(x - 1.7, 19, x + 1.7, 28), BN) end
    for x = 7.3, 28, 4.6 do S(img, Rect(x - 1.7, 5, x + 1.7, 13.5), BN) end
    local s = S(img, Rect(3, 13, 29, 19), BN); L.gloss(img, s, BN, 0.1, 0.1)
  end)

  add("G014", "grating-thorn", "거슬린 가시", function(img)
    local BN = R(236, 226, 196)
    for _, p in ipairs({ { 12, 19, 7, 22 }, { 16, 14, 11, 17 }, { 20, 10, 15, 12 } }) do
      S(img, Pl({ { p[1] + 1, p[2] - 1 }, { p[1] - 1, p[2] + 2 }, { p[3], p[4] } }), BN)
    end
    local b = S(img, Cap({ { 6, 26 }, { 24, 6 } }, 3.2, 2.4), BN); L.gloss(img, b, BN, 0.2, 0.3)
    S(img, Cir(26, 5, 3), BN); S(img, Cir(29, 8, 2.4), BN)
  end)

  add("G015", "smith-apron-strap", "대장장이 앞치마끈", function(img)
    local LE, BK = R(120, 80, 54), R(150, 156, 170)
    S(img, Cap({ { 2, 24 }, { 12, 16 } }, 2.6, 2.6), LE)
    S(img, Cap({ { 20, 12 }, { 30, 6 } }, 2.6, 2.6), LE)
    local b = S(img, Sub(Rect(10, 9, 22, 21), Rect(13.5, 12.5, 18.5, 17.5)), BK); L.gloss(img, b, BK, 0.15, 0.1)
    S(img, Cap({ { 11.5, 16 }, { 20, 14 } }, 0.8, 0.8), BK)
  end)

  add("G016", "missing-tooth-zipper", "이 빠진 지퍼", function(img)
    local MT, TP = R(190, 200, 220), R(70, 100, 170)
    S(img, Rect(2, 9, 30, 23), TP)
    for i = 0, 7 do
      local x = 4 + i * 3.4
      if i ~= 4 then
        S(img, Rect(x, 9.5, x + 2.8, 15.5), MT); S(img, Rect(x + 1.6, 16.5, x + 4.4, 22.5), MT)
      end
    end
    S(img, Cap({ { 3, 16 }, { 8, 16 } }, 2.6, 2.6), R(214, 164, 60))
  end)

  add("G017", "clapping-glove", "박수 장갑", function(img)
    local GL, GO = R(200, 150, 96), R(214, 190, 80)
    local g = S(img, U(E(16, 20, 9, 8), Cap({ { 9, 17 }, { 7, 8 } }, 2.2, 2.2), Cap({ { 13, 15 }, { 13, 5 } }, 2.2, 2.2), Cap({ { 18, 15 }, { 19, 5 } }, 2.2, 2.2), Cap({ { 23, 17 }, { 25, 8 } }, 2.2, 2.2), Cap({ { 24, 23 }, { 29, 18 } }, 2.4, 2.4)), GL)
    L.gloss(img, g, GL, 0.25, 0.2)
    S(img, Cir(16, 20, 4.4), GO)
    L.line(img, 13, 18, 18, 22, GO.low)
  end)

  add("G018", "stacked-plates", "포개진 접시", function(img)
    local WH = R(226, 234, 248)
    local sizes = { { 15, 23, 11 }, { 17, 16, 9 }, { 14, 9, 7 } }
    for _, s in ipairs(sizes) do
      S(img, E(s[1], s[2], s[3], 4.4), WH)
      S(img, E(s[1], s[2] - 0.4, s[3] - 3.6, 2), R(150, 172, 214))
    end
  end)

  add("G019", "rewind-spring", "되감기 태엽", function(img)
    local BZ = R(190, 130, 70)
    S(img, Cap({ { 16, 16 }, { 16, 28 } }, 1.6, 1.6), BZ)
    local pts = {}
    for a = 0, 560, 20 do local r = 2 + a / 70; pts[#pts + 1] = { 16 + math.cos(math.rad(a)) * r, 14 + math.sin(math.rad(a)) * r } end
    S(img, Cap(pts, 1.2, 1.2), BZ)
    S(img, Cap({ { 11, 28 }, { 21, 28 } }, 1.6, 1.6), BZ)
    S(img, Pl({ { 24, 5 }, { 29, 8 }, { 24, 11 }, { 25.5, 8 } }), R(240, 220, 120))
  end)

  add("G020", "empty-scabbard", "빈 칼집", function(img)
    local LE = R(140, 92, 60)
    local s = S(img, Cap({ { 6, 27 }, { 22, 11 } }, 3.6, 3.6), LE); L.gloss(img, s, LE, 0.15, 0.3)
    S(img, Cap({ { 22, 11 }, { 26, 7 } }, 2.4, 2.4), R(214, 164, 60))
    S(img, Cap({ { 17, 16 }, { 19, 14 } }, 3.8, 3.8), R(214, 164, 60))
    L.line(img, 9, 24, 21, 12, R(236, 222, 200).top)
  end)

  add("G021", "bracket-string", "묶음표 끈", function(img)
    local RD = R(220, 56, 56)
    S(img, Cap({ { 29, 24 }, { 22, 16 }, { 18, 18 }, { 24, 28 } }, 1.7, 1.7), RD)
    S(img, Cap({ { 3, 8 }, { 10, 13 }, { 13, 17 } }, 1.7, 1.7), RD)
    local k = S(img, E(14, 17, 5, 4.2), RD); L.gloss(img, k, RD, 0.2, 0.2)
    L.line(img, 11, 15, 17, 19, RD.low); L.line(img, 11, 19, 17, 15, RD.low)
  end)

  add("G022", "tilted-sand-weight", "기울어진 모래추", function(img)
    local GL, SD = R(190, 226, 240), R(232, 200, 120)
    local t = S(img, Cap({ { 6, 8 }, { 26, 24 } }, 5.2, 5.2), GL)
    S(img, Inter(Cap({ { 6, 8 }, { 26, 24 } }, 3.6, 3.6), function(x, y) return (x - 6) * 0.8 - (y - 8) * 1 > -5 end), SD)
    S(img, Cap({ { 3, 6 }, { 8, 10 } }, 2.2, 2.2), R(150, 100, 60)); S(img, Cap({ { 24, 22 }, { 29, 26 } }, 2.2, 2.2), R(150, 100, 60))
    L.put(img, t, 8, 9, L.WHITE)
  end)

  add("G023", "navel-top", "배꼽 팽이", function(img)
    local TP, AR = R(214, 96, 70), R(250, 220, 90)
    local t = S(img, Pl({ { 3, 13 }, { 9, 6 }, { 23, 6 }, { 29, 13 }, { 24, 20 }, { 16, 27 }, { 8, 20 } }), TP); L.gloss(img, t, TP, 0.2, 0.15)
    L.line(img, 4, 13, 28, 13, TP.low); L.line(img, 8, 20, 24, 20, TP.low)
    S(img, Cap({ { 16, 27 }, { 16, 30 } }, 1.2, 0.8), R(90, 70, 60))
    S(img, Cap({ { 9, 6 }, { 16, 3 }, { 23, 6 } }, 1.2, 1.2), AR)
    S(img, Pl({ { 22, 2 }, { 28, 6 }, { 21, 8 } }), AR)
  end)

  add("G024", "nailed-ledger", "못 박힌 장부", function(img)
    local LE, PA = R(110, 76, 130), R(240, 226, 190)
    local b = S(img, Rect(6, 3, 26, 29), LE); L.gloss(img, b, LE, 0.1, 0.05)
    S(img, Rect(9, 5, 24, 27), PA)
    for i = 0, 7 do
      local a = math.rad(i * 45)
      S(img, E(16.5 + math.cos(a) * 5.5, 16 + math.sin(a) * 5.5, 1.5, 1.8, i * 45), R(120, 90, 70))
    end
    S(img, Cir(16.5, 16, 1.2), R(214, 164, 60))
  end)

  add("G025", "tuner-tongs", "조율사의 집게", function(img)
    local ST = R(176, 186, 204)
    S(img, Cap({ { 16, 29 }, { 16, 20 } }, 1.8, 1.8), ST)
    S(img, Cap({ { 16, 21 }, { 8, 10 }, { 9, 3 } }, 1.7, 1.4), ST)
    S(img, Cap({ { 16, 21 }, { 24, 10 }, { 23, 3 } }, 1.7, 1.4), ST)
    for _, y in ipairs({ 5, 6, 8 }) do L.line(img, 10, y, 22, y, R(250, 240, 200).hi) end
  end)

  return items
end
