-- 공용 G026~G050. 외관 문장만 그린다.
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring, Inter = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring, K.L.inter
  local items = {}
  local function add(num, slug, kor, fn) items[#items + 1] = { num = num, slug = slug, kor = kor, fn = fn } end
  local S = L.shade
  local col = L.col

  add("G026", "stitched-chain", "실밥 사슬", function(img)
    local IR, TH = R(140, 148, 168), R(248, 248, 252)
    S(img, Ring(7, 16, 6.4, 3.4), IR)
    S(img, Ring(25, 16, 6.4, 3.4), IR)
    S(img, Rect(11, 13, 21, 18), TH)
    for x = 11, 21, 2 do L.line(img, x, 14, x + 1, 17, TH.low) end
    L.line(img, 11, 13, 21, 13, TH.out)
    L.line(img, 11, 18, 21, 18, TH.out)
  end)

  add("G027", "spring-threshold", "용수철 문턱", function(img)
    local WD, SP = R(150, 110, 70), R(170, 178, 196)
    S(img, Rect(2, 23, 29, 29), WD)
    L.line(img, 3, 26, 28, 26, WD.low)
    S(img, Cap({ { 7, 21 }, { 25, 18 }, { 7, 15 }, { 25, 12 }, { 7, 9 } }, 1.7, 1.7), SP)
    S(img, Cap({ { 7, 21 }, { 7, 22 } }, 1.7, 1.7), SP)
  end)

  add("G028", "creaky-hinge", "삐걱이 경첩", function(img)
    local BR = R(190, 150, 90)
    S(img, Pl({ { 14, 3 }, { 2, 6 }, { 2, 27 }, { 14, 30 } }), BR)
    S(img, Pl({ { 18, 3 }, { 27, 8 }, { 27, 25 }, { 18, 30 } }), BR)
    local p = S(img, Rect(13, 2, 19, 31), BR); L.gloss(img, p, BR, 0.15, 0.05)
    for _, q in ipairs({ { 6, 11 }, { 6, 21 }, { 23, 12 }, { 23, 21 } }) do S(img, Cir(q[1], q[2], 1.4), R(90, 60, 40)) end
    L.line(img, 16, 11, 16, 12, BR.out); L.line(img, 16, 21, 16, 22, BR.out)
  end)

  add("G029", "little-anvil", "꼬마 모루", function(img)
    local IR = R(96, 104, 124)
    S(img, Rect(9, 22, 23, 28), IR)
    S(img, Rect(12, 17, 20, 23), IR)
    local t = S(img, Pl({ { 3, 9 }, { 29, 9 }, { 29, 12 }, { 21, 17 }, { 11, 17 }, { 8, 12 }, { 3, 12 } }), IR)
    L.gloss(img, t, IR, 0.2, 0.1)
    S(img, Cap({ { 22, 19 }, { 29, 19 }, { 29, 23 } }, 1.2, 1.2), R(200, 160, 80))
  end)

  add("G030", "loose-belt", "풀린 벨트", function(img)
    local LE, BU = R(150, 96, 56), R(200, 205, 215)
    S(img, Cap({ { 3, 10 }, { 10, 18 }, { 18, 14 }, { 26, 22 }, { 29, 28 } }, 3.2, 3.2), LE)
    for _, p in ipairs({ { 7, 14 }, { 11, 17 }, { 16, 15 }, { 21, 17 } }) do img:drawPixel(p[1], p[2], LE.top) end
    S(img, Ring(5, 8, 5.2, 2.6), BU)
    S(img, Cap({ { 8, 11 }, { 13, 6 } }, 1.1, 1.1), BU)
  end)

  add("G031", "pedometer", "장거리 만보기", function(img)
    local BD, WN = R(110, 140, 170), R(240, 240, 228)
    local b = S(img, Pl({ { 5, 6 }, { 27, 6 }, { 29, 10 }, { 29, 26 }, { 3, 26 }, { 3, 10 } }), BD); L.gloss(img, b, BD, 0.1, 0.1)
    for i = 0, 2 do
      local x = 6 + i * 7.4
      S(img, Rect(x, 11, x + 5, 20), WN)
      L.line(img, math.floor(x + 1), 17, math.floor(x + 3), 17, WN.out)
      L.line(img, math.floor(x + 3), 13, math.floor(x + 3), 17, WN.out)
      img:drawPixel(math.floor(x + 1), 14, WN.out)
    end
    S(img, Cir(16, 3.5, 2.2), R(200, 205, 215))
    S(img, Rect(8, 22, 24, 24), R(70, 90, 120))
  end)

  add("G032", "swapped-socks", "반전 양말", function(img)
    local A, B = R(210, 70, 70), R(70, 110, 200)
    local shape = Pl({ { 9, 3 }, { 21, 3 }, { 21, 18 }, { 29, 22 }, { 29, 28 }, { 9, 28 } })
    S(img, shape, A)
    S(img, Inter(shape, Rect(0, 22, 32, 32)), B)
    S(img, Inter(shape, Rect(22, 18, 32, 32)), B)
    S(img, Rect(9, 3, 21, 7), B)
    for y = 10, 17, 4 do L.line(img, 10, y, 20, y, A.out); L.line(img, 10, y + 1, 20, y + 1, col(250, 240, 220)) end
  end)

  add("G033", "tailor-chalk-line", "재봉사의 초크선", function(img)
    local CH = R(120, 170, 235)
    L.line(img, 16, 1, 16, 7, col(235, 230, 215)); L.line(img, 15, 1, 15, 7, col(150, 140, 120))
    local c = S(img, Pl({ { 16, 6 }, { 26, 22 }, { 6, 22 } }), CH); L.gloss(img, c, CH, 0.3, 0.3)
    for x = 3, 29, 4 do S(img, Rect(x, 27, x + 2, 28), R(240, 240, 250)) end
  end)

  add("G034", "parachute-needle", "낙하산 바늘", function(img)
    local CL, NE = R(240, 130, 90), R(205, 212, 225)
    local c = S(img, Pl({ { 3, 14 }, { 6, 7 }, { 12, 4 }, { 22, 4 }, { 28, 8 }, { 30, 14 }, { 26, 12 }, { 22, 14 }, { 16, 12 }, { 10, 14 }, { 7, 12 } }), CL); L.gloss(img, c, CL, 0.2, 0.2)
    L.line(img, 16, 5, 16, 12, CL.out); L.line(img, 10, 5, 10, 13, CL.low)
    S(img, Cap({ { 5, 29 }, { 27, 3 } }, 1.0, 1.0), NE)
    S(img, E(6.5, 27, 1.6, 2.4, 40), R(30, 30, 40))
  end)

  add("G035", "marble-heel", "구슬 뒤꿈치", function(img)
    local LE, MB = R(140, 90, 56), R(110, 200, 220)
    S(img, Pl({ { 6, 4 }, { 18, 4 }, { 18, 16 }, { 28, 20 }, { 28, 24 }, { 6, 24 } }), LE)
    S(img, Rect(6, 22, 28, 26), R(80, 54, 38))
    local m = S(img, Cir(11, 24, 4.2), MB); L.gloss(img, m, MB, 0.2, 0.2)
    L.line(img, 8, 9, 15, 9, LE.low); L.line(img, 8, 13, 15, 13, LE.low)
  end)

  add("G036", "window-handle", "창틀 손잡이", function(img)
    local BR = R(224, 176, 64)
    local h = S(img, Pl({ { 6, 5 }, { 26, 5 }, { 26, 27 }, { 6, 27 }, { 6, 22 }, { 20, 22 }, { 20, 10 }, { 6, 10 } }), BR)
    L.gloss(img, h, BR, 0.05, 0.05, true)
    for _, y in ipairs({ 14, 17, 20 }) do S(img, E(23, y, 1.1, 1.1), BR) end
  end)

  add("G037", "odd-shoelace", "짝발 구두끈", function(img)
    local LC = R(230, 120, 60)
    S(img, Cap({ { 3, 24 }, { 9, 12 }, { 16, 22 }, { 23, 10 }, { 29, 20 } }, 2.0, 2.0), LC)
    S(img, Ring(27, 22, 4.4, 2.0), LC)
    S(img, Cap({ { 3, 24 }, { 2, 29 } }, 1.8, 1.8), R(210, 214, 224))
    S(img, Cap({ { 6, 4 }, { 11, 8 } }, 1.5, 1.5), LC)
  end)

  add("G038", "skipping-projector", "건너뛰는 영사기", function(img)
    local BD, FL = R(90, 94, 112), R(250, 244, 200)
    local b = S(img, Pl({ { 3, 9 }, { 20, 9 }, { 20, 25 }, { 3, 25 } }), BD); L.gloss(img, b, BD, 0.1, 0.1)
    S(img, Cir(20, 17, 5.6), R(60, 64, 80))
    S(img, Cir(20, 17, 3.2), R(240, 232, 150))
    S(img, Pl({ { 25, 13 }, { 30, 8 }, { 30, 26 }, { 25, 21 } }), R(255, 244, 190))
    S(img, Rect(5, 12, 13, 16), FL)
    for x = 6, 12, 3 do img:drawPixel(x, 14, FL.out) end
    S(img, Rect(5, 25, 7, 28), BD); S(img, Rect(16, 25, 18, 28), BD)
  end)

  add("G039", "stair-scale", "계단 접시저울", function(img)
    local BR, WD = R(210, 170, 70), R(150, 150, 170)
    S(img, Rect(15, 4, 17, 28), WD)
    S(img, Rect(9, 27, 23, 30), WD)
    S(img, E(7, 25, 5.5, 1.8), BR)
    S(img, E(25, 15, 5.5, 1.8), BR)
    S(img, E(7, 15, 5.5, 1.8), BR)
    S(img, E(25, 6, 5.5, 1.8), BR)
    S(img, E(16, 3.5, 3, 2.2), BR)
  end)

  add("G040", "kelp-skiprope", "다시마 줄넘기", function(img)
    local KP, WD = R(70, 150, 90), R(150, 100, 56)
    S(img, Cap({ { 9, 7 }, { 4, 16 }, { 10, 24 }, { 22, 24 }, { 28, 16 }, { 23, 7 } }, 2.0, 2.0), KP)
    for _, x in ipairs({ 10, 22 }) do
      local h = S(img, Cap({ { x, 1 }, { x, 10 } }, 2.6, 2.6), WD); L.gloss(img, h, WD, 0.1, 0.1)
    end
    L.line(img, 7, 22, 12, 25, KP.top)
  end)

  add("G041", "suture-clip", "봉합 집게핀", function(img)
    local SI, CL = R(190, 198, 214), R(230, 100, 110)
    S(img, Pl({ { 2, 9 }, { 11, 8 }, { 13, 24 }, { 2, 26 } }), CL)
    S(img, Pl({ { 30, 9 }, { 21, 8 }, { 19, 24 }, { 30, 26 } }), CL)
    L.line(img, 11, 14, 14, 15, CL.out); L.line(img, 21, 14, 18, 15, CL.out)
    local c = S(img, Cap({ { 10, 6 }, { 10, 22 } }, 1.9, 1.9), SI); L.gloss(img, c, SI, 0.1, 0.1)
    S(img, Cap({ { 22, 6 }, { 22, 22 } }, 1.9, 1.9), SI)
    S(img, Cap({ { 10, 5 }, { 22, 5 } }, 1.9, 1.9), SI)
  end)

  add("G042", "swallowed-button", "삼킨 단추", function(img)
    local RB, BT = R(220, 120, 160), R(250, 250, 248)
    local r = S(img, Cir(16, 16, 13), RB); L.gloss(img, r, RB, 0.15, 0.15)
    S(img, Inter(Cir(16, 16, 8.6), Rect(0, 0, 32, 17)), BT)
    for _, x in ipairs({ 13, 19 }) do img:drawPixel(x, 11, BT.out) end
    L.line(img, 8, 17, 24, 17, RB.low)
  end)

  add("G043", "debt-coin", "빚진 동전", function(img)
    local GD = R(224, 184, 70)
    local c = S(img, Cir(16, 16, 13), GD)
    S(img, Inter(Cir(16, 16, 13), Rect(16, 0, 32, 32)), R(34, 32, 44))
    S(img, Ring(16, 16, 9, 7.4), GD)
    L.line(img, 16, 4, 16, 28, col(24, 16, 30))
    L.put(img, c, 9, 10, GD.hi)
  end)

  add("G044", "half-bandage", "절반 붕대", function(img)
    local BG, RD = R(244, 232, 205), R(210, 50, 56)
    S(img, Sub(E(16, 16, 11, 11), Rect(0, 0, 14, 32)), BG)
    S(img, Rect(5, 6, 15, 26), BG)
    for y = 9, 24, 4 do L.line(img, 6, y, 14, y, BG.low) end
    S(img, Cap({ { 24, 20 }, { 27, 26 }, { 22, 30 } }, 0.9, 0.9), RD)
  end)

  add("G045", "wax-knee", "밀랍 무릎", function(img)
    local WX = { R(240, 220, 150), R(230, 196, 110), R(220, 170, 80), R(205, 150, 70) }
    for i = 1, 4 do
      S(img, Pl({ { 8 + i, 3 + (i - 1) * 6.4 }, { 24 - i, 3 + (i - 1) * 6.4 }, { 26 - i * 1.5, 9 + (i - 1) * 6.4 }, { 6 + i * 1.5, 9 + (i - 1) * 6.4 } }), WX[i])
    end
  end)

  add("G046", "hand-warmer", "손난로 주머니", function(img)
    local MT, FL = R(220, 140, 70), R(250, 190, 120)
    local b = S(img, Pl({ { 6, 4 }, { 26, 4 }, { 28, 10 }, { 28, 26 }, { 4, 26 }, { 4, 10 } }), MT); L.gloss(img, b, MT, 0.1, 0.1)
    S(img, Pl({ { 6, 4 }, { 26, 4 }, { 28, 12 }, { 4, 12 } }), FL)
    S(img, E(16, 19, 4.4, 5.2), R(240, 170, 100))
    for _, x in ipairs({ 11.5, 14.2, 16.8, 19.4 }) do S(img, E(x, 14.4, 0.9, 1.6), R(240, 170, 100)) end
  end)

  add("G047", "popped-bubble-wrap", "방울 포장지", function(img)
    local PL = R(190, 225, 245)
    S(img, Rect(3, 4, 29, 28), PL)
    for r = 0, 2 do for c = 0, 3 do
      if not (r == 1 and c == 1) then
        local b = S(img, Cir(7.5 + c * 6.2, 9.5 + r * 8, 2.8), R(220, 240, 252)); L.put(img, b, 6 + c * 6, 8 + r * 8, L.WHITE)
      end
    end end
    S(img, Cir(13.7, 17.5, 3), R(150, 190, 215))
    L.line(img, 12, 16, 15, 19, col(40, 60, 90)); L.line(img, 15, 16, 12, 19, col(40, 60, 90))
  end)

  add("G048", "lining-shield", "안감 방패", function(img)
    local CL, IR = R(190, 70, 90), R(160, 170, 190)
    S(img, Pl({ { 6, 3 }, { 26, 3 }, { 29, 12 }, { 25, 29 }, { 7, 29 }, { 3, 12 } }), CL)
    L.line(img, 16, 3, 16, 29, CL.out)
    for y = 6, 27, 3 do img:drawPixel(15, y, CL.hi); img:drawPixel(17, y, CL.hi) end
    local h = S(img, Inter(E(16, 16, 8.5, 8.5), Rect(16, 0, 32, 32)), IR); L.gloss(img, h, IR, 0.1, 0.2)
  end)

  add("G049", "anti-shake-nail", "흔들림 방지못", function(img)
    local IR, WS = R(130, 136, 156), R(190, 196, 210)
    S(img, Cap({ { 16, 8 }, { 16, 29 } }, 2.0, 0.8), IR)
    for _, y in ipairs({ 17, 21, 25 }) do
      S(img, Pl({ { 16, y }, { 12, y - 3 }, { 12, y + 0.5 } }), IR); S(img, Pl({ { 16, y }, { 20, y - 3 }, { 20, y + 0.5 } }), IR)
    end
    local w = S(img, E(16, 8, 12, 4.4), WS); L.gloss(img, w, WS, 0.15, 0.2)
    S(img, E(16, 8, 4.8, 1.8), R(60, 64, 80))
  end)

  add("G050", "crumpled-prescription", "구겨진 처방전", function(img)
    local PP = R(244, 238, 214)
    local p = S(img, Pl({ { 5, 5 }, { 12, 3 }, { 18, 5 }, { 26, 3 }, { 28, 12 }, { 26, 18 }, { 29, 27 }, { 20, 29 }, { 13, 27 }, { 4, 28 }, { 6, 18 }, { 3, 11 } }), PP); L.gloss(img, p, PP, 0.1, 0.1)
    L.line(img, 6, 10, 14, 14, PP.low); L.line(img, 22, 8, 17, 16, PP.low); L.line(img, 8, 24, 16, 19, PP.low)
    for y = 8, 12, 2 do L.line(img, 19, y, 24, y, PP.low) end
    S(img, E(17, 21, 5, 3.2, -20), R(120, 96, 80))
  end)

  return items
end
