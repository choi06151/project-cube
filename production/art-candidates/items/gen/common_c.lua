-- 공용 G051~G075. 외관 문장만 그린다.
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring, Inter = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring, K.L.inter
  local items = {}
  local function add(num, slug, kor, fn) items[#items + 1] = { num = num, slug = slug, kor = kor, fn = fn } end
  local S = L.shade

  add("G051", "greasy-lantern", "개기름 초롱", function(img)
    local BR, GL, FL = R(190, 140, 70), R(255, 214, 110), R(255, 190, 60)
    S(img, Cap({ { 11, 8 }, { 16, 3.5 }, { 21, 8 } }, 1.2, 1.2), BR)
    local b = S(img, E(16, 19, 11, 7.5), BR); L.gloss(img, b, BR, 0.15, 0.1)
    S(img, E(16, 18, 7, 4.5), GL)
    S(img, E(16, 18, 2, 2.8), FL)
    local h = S(img, Cap({ { 25, 17 }, { 29, 19 }, { 27, 25 } }, 1.7, 1.7), BR)
    L.put(img, h, 28, 20, L.WHITE); L.put(img, h, 27, 24, BR.hi)
  end)

  add("G052", "light-shutter", "빛가림 셔터", function(img)
    local BK = R(60, 62, 80)
    for i = 0, 4 do
      local a = math.rad(-140 + i * 25)
      local tx, ty = 16 + math.cos(a) * 17, 27 + math.sin(a) * 22
      local a2 = a + math.rad(22)
      local ux, uy = 16 + math.cos(a2) * 17, 27 + math.sin(a2) * 22
      local s = S(img, Pl({ { 16, 27 }, { tx, ty }, { ux, uy } }), BK)
      L.put(img, s, math.floor((16 + tx + ux) / 3), math.floor((27 + ty + uy) / 3), BK.hi)
    end
    S(img, Cir(16, 27, 2.8), R(200, 170, 80))
  end)

  add("G053", "one-eye-reflector", "외눈 반사경", function(img)
    local MT, GL = R(170, 176, 196), R(190, 226, 250)
    S(img, Cir(16, 16, 12.5), MT)
    local g = S(img, Cir(16, 16, 9.5), GL); L.gloss(img, g, GL, 0.2, 0.15, true)
    S(img, Cir(17, 18, 3.6), R(60, 90, 140))
    L.put(img, g, 16, 17, L.WHITE)
    S(img, Pl({ { 3, 3 }, { 29, 3 }, { 29, 15 }, { 16, 11 }, { 3, 15 } }), R(120, 80, 70))
  end)

  add("G054", "floor-probe", "바닥 탐침", function(img)
    local ST, RD = R(150, 158, 176), R(230, 90, 80)
    S(img, Cap({ { 16, 3 }, { 16, 10 } }, 2.2, 2.2), R(190, 140, 70))
    local hs = { { 6, 27 }, { 16, 22 }, { 26, 29 } }
    for _, p in ipairs(hs) do
      S(img, Cap({ { 16, 10 }, { p[1], p[2] } }, 1.5, 0.9), ST)
      local t = S(img, Cir(p[1], p[2], 1.8), RD)
      L.put(img, t, p[1], p[2], RD.hi)
    end
  end)

  add("G055", "ear-behind", "등 뒤의 귀", function(img)
    local CU = R(210, 124, 76)
    local e = S(img, Pl({ { 22, 3 }, { 8, 8 }, { 5, 18 }, { 11, 27 }, { 18, 28 }, { 14, 20 }, { 18, 14 }, { 26, 12 } }), CU)
    L.gloss(img, e, CU, 0.3, 0.1)
    L.line(img, 12, 11, 9, 18, CU.out); L.line(img, 12, 18, 14, 24, CU.low)
    local PL = R(150, 156, 170)
    S(img, Rect(19, 20, 29, 27), PL)
    L.line(img, 21, 23, 27, 23, PL.out); L.line(img, 21, 25, 25, 25, PL.low)
    L.line(img, 16, 12, 12, 16, CU.hi); L.line(img, 14, 14, 11, 19, CU.low)
  end)

  add("G056", "side-slit-flashlight", "옆줄 손전등", function(img)
    local BD, YL = R(70, 80, 110), R(255, 236, 130)
    local b = S(img, Cap({ { 5, 22 }, { 22, 10 } }, 5.2, 5.2), BD); L.gloss(img, b, BD, 0.25, 0.1)
    S(img, Cap({ { 23, 9 }, { 27, 6 } }, 6.2, 6.2), R(160, 168, 186))
    S(img, Cap({ { 9, 19.4 }, { 19, 12.4 } }, 1.2, 1.2), YL)
    for i = 0, 2 do L.line(img, 6 + i, 25, 9 + i, 23, BD.out) end
  end)

  add("G057", "pocket-tripod", "주머니 측량대", function(img)
    local WD, GL = R(190, 140, 80), R(150, 235, 190)
    S(img, Cap({ { 16, 8 }, { 6, 28 } }, 1.5, 1.3), WD)
    S(img, Cap({ { 16, 8 }, { 26, 28 } }, 1.5, 1.3), WD)
    S(img, Cap({ { 16, 8 }, { 16, 28 } }, 1.5, 1.3), WD)
    S(img, Rect(9, 2, 23, 9), R(210, 170, 90))
    S(img, Rect(11, 4, 21, 7), GL)
    S(img, Cir(16, 5.5, 1.5), R(250, 255, 240))
    L.line(img, 16, 4, 16, 7, GL.out)
  end)

  add("G058", "light-eating-ink", "빛 먹는 잉크", function(img)
    local GL, IK, LT = R(150, 200, 220), R(40, 36, 90), R(255, 240, 150)
    S(img, Rect(12, 4, 20, 9), R(110, 80, 60))
    local b = S(img, E(16, 20, 11.5, 9), GL)
    S(img, E(16, 21, 9, 7), IK)
    L.gloss(img, b, GL, 0.15, 0.2)
    S(img, Cir(15, 21, 2.6), LT); S(img, Cir(20, 18, 1.5), LT)
  end)

  add("G059", "knife-cut-map", "칼금 지도", function(img)
    local LE = R(196, 140, 84)
    local a = S(img, Pl({ { 3, 6 }, { 15, 6 }, { 16, 27 }, { 4, 27 } }), LE)
    S(img, Pl({ { 17, 6 }, { 29, 6 }, { 28, 27 }, { 16, 27 } }), R(176, 116, 66))
    L.line(img, 6, 10, 12, 10, LE.out); L.line(img, 6, 15, 11, 16, LE.low)
    L.line(img, 20, 12, 26, 18, LE.out); L.line(img, 20, 18, 25, 12, LE.low)
    L.put(img, a, 13, 22, R(230, 70, 60).mid); L.put(img, a, 12, 22, R(230, 70, 60).mid)
  end)

  add("G060", "single-groove-compass", "외줄 나침반", function(img)
    local BR, FC = R(214, 164, 60), R(240, 232, 200)
    S(img, Cir(16, 16, 13), BR)
    S(img, Cir(16, 16, 10), FC)
    for a = 0, 330, 45 do L.line(img, 16 + math.cos(math.rad(a)) * 8, 16 + math.sin(math.rad(a)) * 8, 16 + math.cos(math.rad(a)) * 9.4, 16 + math.sin(math.rad(a)) * 9.4, FC.low) end
    S(img, Pl({ { 16, 6 }, { 19, 16 }, { 13, 16 } }), R(220, 70, 60))
    S(img, Pl({ { 16, 26 }, { 19, 16 }, { 13, 16 } }), R(90, 100, 130))
    img:drawPixel(16, 16, L.WHITE)
  end)

  add("G061", "button-scarecrow", "단추 달린 허수아비", function(img)
    local WD, CL = R(176, 128, 72), R(230, 200, 140)
    S(img, Cap({ { 16, 4 }, { 16, 30 } }, 1.4, 1.4), WD)
    S(img, Cap({ { 5, 14 }, { 27, 14 } }, 1.4, 1.4), WD)
    local h = S(img, Cir(16, 9, 6.2), CL); L.gloss(img, h, CL, 0.2, 0.15)
    for _, x in ipairs({ 13.5, 18.5 }) do local b = S(img, Cir(x, 8.5, 1.8), R(40, 40, 60)); L.put(img, b, x, 8, L.WHITE) end
    L.line(img, 13, 12, 19, 12, CL.out)
    S(img, Pl({ { 10, 15 }, { 22, 15 }, { 24, 24 }, { 8, 24 } }), R(190, 90, 80))
    S(img, Rect(9, 2, 23, 4.5), R(120, 90, 60))
  end)

  add("G062", "swap-nametag", "바꿔치기 명찰", function(img)
    local CH, TG = R(190, 194, 210), R(240, 220, 160)
    S(img, Cap({ { 7, 2 }, { 16, 10 }, { 25, 2 } }, 1.2, 1.2), CH)
    local f = S(img, Rect(7, 12, 25, 25), TG); L.gloss(img, f, TG, 0.15, 0.15)
    S(img, Rect(9, 14, 23, 23), R(250, 240, 200))
    L.line(img, 11, 17, 21, 17, TG.out); L.line(img, 11, 20, 18, 20, TG.low)
    S(img, Pl({ { 22, 25 }, { 28, 25 }, { 25, 29 } }), R(80, 120, 200))
  end)

  add("G063", "hand-stamp", "손등 도장", function(img)
    local SK, NV = R(240, 190, 150), R(40, 60, 150)
    local h = S(img, Pl({ { 5, 10 }, { 22, 6 }, { 28, 14 }, { 26, 26 }, { 8, 28 }, { 4, 18 } }), SK); L.gloss(img, h, SK, 0.2, 0.15, true)
    S(img, Pl({ { 16, 11 }, { 23, 22 }, { 9, 22 } }), NV)
    L.line(img, 12, 19, 20, 19, NV.hi)
  end)

  add("G064", "paper-actor", "종이 배우", function(img)
    local PP = R(246, 238, 214)
    S(img, Cap({ { 16, 11 }, { 16, 22 } }, 3.6, 3), PP)
    local h = S(img, Cir(16, 6, 4), PP); L.put(img, h, 15, 5, PP.out); L.put(img, h, 18, 5, PP.out)
    S(img, Cap({ { 12, 13 }, { 6, 19 }, { 9, 25 } }, 1.5, 1.3), PP)
    S(img, Cap({ { 20, 13 }, { 26, 19 }, { 23, 25 } }, 1.5, 1.3), PP)
    S(img, Cap({ { 14, 22 }, { 12, 30 } }, 1.5, 1.3), PP)
    S(img, Cap({ { 18, 22 }, { 20, 30 } }, 1.5, 1.3), PP)
    L.line(img, 6, 19, 6, 2, R(200, 70, 70).mid); L.line(img, 26, 19, 26, 2, R(200, 70, 70).mid)
  end)

  add("G065", "fake-hoof", "가짜 발굽", function(img)
    local WD = R(180, 124, 70)
    local a = S(img, Pl({ { 4, 10 }, { 14, 8 }, { 15, 22 }, { 6, 26 }, { 3, 18 } }), WD); L.gloss(img, a, WD, 0.2, 0.15)
    S(img, Pl({ { 7, 14 }, { 11, 13 }, { 11, 20 }, { 8, 21 } }), R(60, 36, 24))
    S(img, Pl({ { 18, 8 }, { 28, 10 }, { 29, 18 }, { 26, 26 }, { 17, 22 } }), R(200, 144, 84))
    S(img, Pl({ { 21, 13 }, { 25, 14 }, { 24, 21 }, { 21, 20 } }), R(60, 36, 24))
  end)

  add("G066", "backwards-hat", "거꾸로 쓴 모자", function(img)
    local FB = R(110, 90, 160)
    S(img, E(16, 24, 14, 4), R(90, 70, 140))
    local c = S(img, Pl({ { 7, 24 }, { 9, 8 }, { 23, 8 }, { 25, 24 } }), FB); L.gloss(img, c, FB, 0.2, 0.1)
    S(img, Cir(16, 5, 2.2), R(240, 200, 80))
    S(img, E(16, 25.5, 4.5, 2.2), R(250, 248, 240))
    img:drawPixel(16, 25, R(50, 50, 80).out); img:drawPixel(16, 26, R(50, 50, 80).out)
  end)

  add("G067", "bell-mappin", "방울 달린 지도핀", function(img)
    local BR, ST = R(224, 170, 64), R(170, 176, 196)
    S(img, Cap({ { 16, 18 }, { 10, 30 } }, 1.4, 0.4), ST)
    local b = S(img, Cir(16, 11, 8.5), BR); L.gloss(img, b, BR, 0.2, 0.15, true)
    L.line(img, 8, 14, 24, 14, BR.out)
    S(img, Cir(16, 17, 1.8), R(60, 40, 24))
  end)

  add("G068", "closed-eye-embroidery", "닫힌 눈 자수", function(img)
    local CL = R(236, 224, 200)
    local c = S(img, Pl({ { 3, 5 }, { 28, 4 }, { 29, 26 }, { 4, 27 } }), CL); L.gloss(img, c, CL, 0.1, 0.1)
    local bk = R(20, 16, 30).out
    L.line(img, 7, 14, 11, 18, bk); L.line(img, 7, 15, 11, 19, bk); L.line(img, 11, 18, 16, 19, bk); L.line(img, 16, 19, 21, 18, bk); L.line(img, 21, 18, 25, 15, bk)
    for _, x in ipairs({ 11, 14, 17, 20 }) do L.line(img, x, 19, x - 1, 23, bk) end
  end)

  add("G069", "tin-megaphone", "양철 확성관", function(img)
    local TN = R(190, 200, 214)
    local c = S(img, Pl({ { 3, 16 }, { 18, 9 }, { 18, 23 } }), TN); L.gloss(img, c, TN, 0.3, 0.2)
    S(img, Pl({ { 3, 12 }, { 8, 12 }, { 8, 20 }, { 3, 20 } }), R(150, 160, 178))
    S(img, E(20, 16, 3.5, 9), R(120, 130, 150))
    S(img, E(20, 16, 1.5, 6.5), R(40, 44, 60))
    S(img, Rect(25, 3, 29, 29), R(150, 120, 100))
  end)

  add("G070", "deflated-doll", "바람 빠진 인형", function(img)
    local CL = R(230, 160, 180)
    local d = S(img, Pl({ { 6, 9 }, { 16, 6 }, { 26, 9 }, { 28, 20 }, { 18, 28 }, { 5, 24 } }), CL); L.gloss(img, d, CL, 0.2, 0.15)
    L.line(img, 8, 17, 14, 15, CL.out); L.line(img, 18, 16, 24, 18, CL.out)
    S(img, Cir(11, 12, 1.4), R(50, 40, 60)); S(img, Cir(20, 11, 1.4), R(50, 40, 60))
    S(img, Cap({ { 16, 20 }, { 20, 20 } }, 1.5, 1.5), R(100, 200, 220))
    L.line(img, 12, 22, 22, 23, CL.low)
  end)

  add("G071", "transfer-ticket", "환승표", function(img)
    local PP = R(244, 226, 170)
    local t = S(img, Pl({ { 3, 7 }, { 29, 7 }, { 29, 14 }, { 27, 16 }, { 29, 18 }, { 29, 25 }, { 3, 25 }, { 3, 18 }, { 5, 16 }, { 3, 14 } }), PP); L.gloss(img, t, PP, 0.1, 0.1)
    local bl = R(60, 90, 170).out
    L.line(img, 9, 13, 22, 13, bl); L.line(img, 22, 13, 19, 10, bl); L.line(img, 22, 13, 19, 16, bl)
    L.line(img, 22, 20, 9, 20, R(200, 70, 60).mid); L.line(img, 9, 20, 12, 17, R(200, 70, 60).mid); L.line(img, 9, 20, 12, 23, R(200, 70, 60).mid)
  end)

  add("G072", "folding-return-lamp", "접이식 귀환등", function(img)
    local BR, GL = R(224, 170, 70), R(255, 220, 120)
    S(img, Pl({ { 16, 5 }, { 3, 12 }, { 5, 25 }, { 16, 28 } }), BR)
    S(img, Pl({ { 16, 5 }, { 29, 12 }, { 27, 25 }, { 16, 28 } }), R(190, 130, 60))
    S(img, Pl({ { 7, 14 }, { 15, 11 }, { 15, 23 }, { 8, 22 } }), GL)
    S(img, Pl({ { 17, 11 }, { 25, 14 }, { 24, 22 }, { 17, 23 } }), R(255, 200, 90))
    S(img, Cap({ { 16, 2 }, { 16, 5 } }, 1.2, 1.2), R(150, 150, 170))
  end)

  add("G073", "legwork-ledger", "발품 장부", function(img)
    local CV = R(120, 90, 160)
    local b = S(img, Rect(5, 3, 26, 28), CV); L.gloss(img, b, CV, 0.1, 0.05)
    S(img, Rect(8, 6, 23, 25), R(246, 240, 220))
    for r = 0, 2 do for c = 0, 1 do
      local x, y = 10 + c * 7, 8 + r * 6
      local dx = (c == 0) and 0 or 1.5
      S(img, E(x + dx, y + 1.2, 1.9, 2.2), R(60, 60, 110)); S(img, E(x + dx, y + 4.4, 1.3, 1.1), R(60, 60, 110))
    end end
    S(img, Rect(5, 3, 8, 28), R(90, 60, 130))
  end)

  add("G074", "razor-plumb", "면도기 수평추", function(img)
    local ST, BR = R(200, 210, 226), R(150, 156, 170)
    S(img, Pl({ { 4, 4 }, { 28, 4 }, { 28, 11 }, { 16, 14 }, { 4, 11 } }), BR)
    S(img, Pl({ { 4, 4 }, { 16, 14 }, { 4, 11 } }), ST)
    S(img, Cap({ { 16, 13 }, { 16, 23 } }, 0.8, 0.8), R(240, 240, 250))
    local w = S(img, Pl({ { 16, 30 }, { 12, 23 }, { 20, 23 } }), R(110, 120, 150)); L.put(img, w, 15, 25, L.WHITE)
  end)

  add("G075", "nameplate-rubbing", "문패 탁본", function(img)
    local PP = R(230, 224, 206)
    local p = S(img, Pl({ { 4, 5 }, { 28, 4 }, { 27, 27 }, { 5, 28 } }), PP)
    for y = 8, 24, 2 do for x = 7, 25 do
      if (x + y) % 3 ~= 0 then L.put(img, p, x, y, R(190, 184, 166).mid) end
    end end
    S(img, Rect(8, 11, 24, 20), R(50, 50, 62))
    L.line(img, 10, 13, 22, 13, PP.top); L.line(img, 10, 16, 18, 16, PP.top); L.line(img, 10, 18, 21, 18, PP.top)
  end)

  return items
end
