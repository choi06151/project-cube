-- 숲 신규 20종. 외관 문장만 그린다.
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring
  local items = {}
  local function add(num, slug, kor, fn) items[#items + 1] = { num = num, slug = slug, kor = kor, fn = fn } end
  local S = L.shade
  local DARK = R(50, 40, 56)

  add("002", "broken-tusk", "깨진 어금니", function(img)
    local IV = R(240, 228, 196)
    -- 부채꼴로 벌어진 검은 조각 세 개(깨진 면에서 튀어나옴)
    for _, t in ipairs({ { { 22, 11 }, { 27, 1.5 }, { 30, 8 } }, { { 24, 14 }, { 31, 12 }, { 30, 19 } }, { { 21, 16 }, { 27, 26 }, { 20, 24 } } }) do S(img, Pl(t), DARK) end
    -- 굵은 뿌리에서 위로 휘어 끝이 뾰족한 큰 곡선 어금니, 끝은 비스듬히 깨져 있다
    local t = S(img, Cap({ { 5, 29 }, { 5.5, 22 }, { 8, 15 }, { 13, 10 }, { 19, 8 }, { 22, 9 } }, 5.8, 3.0), IV); L.gloss(img, t, IV, 0.12, 0.4)
    L.line(img, 21, 6, 22, 12, IV.out)
    for _, y in ipairs({ 18, 22, 26 }) do L.line(img, 3, y, 7, y + 1, IV.low) end
  end)

  add("014", "twin-coins", "쌍둥이 동전", function(img)
    local SV = R(214, 220, 232)
    L.line(img, 14, 17, 18, 15, SV.low); L.line(img, 15, 18, 19, 16, SV.mid)
    for _, c in ipairs({ { 10, 10, 1 }, { 22, 21, -1 } }) do
      local d = S(img, Cir(c[1], c[2], 7.6), SV); L.gloss(img, d, SV, 0.2, 0.2)
      for dy = -2, 2 do img:drawPixel(c[1] + c[3] * (3 - math.abs(dy)) * 0 + (c[3] > 0 and 1 or -1), c[2] + dy, SV.low) end
      img:drawPixel(c[1] + (c[3] > 0 and 2 or -2), c[2] - 1, SV.out); img:drawPixel(c[1] + (c[3] > 0 and 2 or -2), c[2] + 1, SV.out)
    end
    S(img, Ring(10, 10, 7.6, 5.8), SV)
    S(img, Ring(22, 21, 7.6, 5.8), SV)
  end)

  add("015", "seamstress-bird-beak", "재봉새 부리", function(img)
    local ST, TH = R(170, 184, 206), R(214, 60, 70)
    local b = S(img, Cap({ { 8, 24 }, { 28, 4 } }, 3.6, 0.7), ST); L.gloss(img, b, ST, 0.2, 0.5)
    L.put(img, b, 12, 20, ST.out)
    local sp = S(img, E(8, 24, 5, 5), TH)
    L.line(img, 4, 22, 11, 27, TH.out); L.line(img, 4, 25, 12, 24, TH.low); L.line(img, 5, 28, 9, 20, TH.out)
    L.line(img, 12, 26, 20, 28, TH.mid)
  end)

  add("018", "beehive-die", "벌집 주사위", function(img)
    local WX, HL = R(238, 184, 64), R(96, 58, 24)
    local c = S(img, Pl({ { 6, 7 }, { 25, 7 }, { 27, 9 }, { 27, 27 }, { 25, 29 }, { 6, 29 }, { 4, 27 }, { 4, 9 } }), WX); L.gloss(img, c, WX, 0.12, 0.1, true)
    for _, p in ipairs({ { 9, 12 }, { 22, 12 }, { 15.5, 18 }, { 9, 24 }, { 22, 24 } }) do
      S(img, E(p[1], p[2], 3.1, 3.3), HL)
    end
    S(img, Pl({ { 25, 6 }, { 30, 2 }, { 27, 8 } }), R(60, 50, 40))
  end)

  add("022", "conch-megaphone", "소라 확성기", function(img)
    local CN, PK = R(246, 214, 190), R(236, 140, 130)
    local b = S(img, Cap({ { 5, 26 }, { 19, 15 } }, 2.4, 8), CN); L.gloss(img, b, CN, 0.2, 0.4)
    S(img, E(23, 12, 5.6, 9, 35), CN)
    S(img, E(23.5, 12, 3.2, 6.4, 35), PK)
    for _, p in ipairs({ { 9, 22 }, { 12, 20 }, { 15, 18 } }) do L.line(img, p[1], p[2] - 3, p[1] + 2, p[2] + 3, CN.low) end
  end)

  add("025", "locked-jaw", "잠긴 턱관절", function(img)
    local BN, BR = R(240, 230, 204), R(214, 168, 66)
    S(img, Cap({ { 5, 21 }, { 23, 21 } }, 3.8, 3.8), BN)
    for x = 7, 20, 3.4 do S(img, Pl({ { x, 18 }, { x + 3, 18 }, { x + 1.5, 13.5 } }), BN) end
    local u = S(img, Cap({ { 5, 9 }, { 23, 9 } }, 3.8, 3.8), BN); L.gloss(img, u, BN, 0.15, 0.2)
    for x = 7, 20, 3.4 do S(img, Pl({ { x, 12 }, { x + 3, 12 }, { x + 1.5, 16.5 } }), BN) end
    S(img, Cap({ { 26, 4 }, { 26, 26 } }, 3.2, 3.2), BR)
    img:drawPixel(26, 9, BR.out); img:drawPixel(26, 21, BR.out)
  end)

  add("040", "stitching-crab", "바느질 게", function(img)
    local RD, ST, TH = R(220, 70, 60), R(180, 194, 212), R(240, 226, 190)
    for i = 0, 2 do L.line(img, 9 + i * 2, 21, 5 + i * 1, 24 + i * 2, RD.out); L.line(img, 23 - i * 2, 21, 27 - i * 1, 24 + i * 2, RD.out) end
    S(img, Cap({ { 10, 17 }, { 5, 9 } }, 1.8, 1.4), RD)
    S(img, Cap({ { 5, 9 }, { 4, 3 } }, 0.9, 0.5), ST)
    S(img, Cap({ { 22, 17 }, { 26, 11 } }, 1.8, 1.4), RD)
    S(img, Cir(26.5, 8, 4.3), TH); L.line(img, 23, 8, 30, 8, TH.low); L.line(img, 24, 6, 29, 10, TH.low)
    local b = S(img, E(16, 19.5, 9.5, 6), RD); L.gloss(img, b, RD, 0.2, 0.15)
    L.line(img, 12, 14, 12, 12, RD.out); L.line(img, 20, 14, 20, 12, RD.out)
    img:drawPixel(12, 11, L.WHITE); img:drawPixel(20, 11, L.WHITE)
  end)

  add("042", "black-lotus-seed", "검은 연씨", function(img)
    local PD, MD = R(86, 100, 78), R(96, 66, 44)
    local p = S(img, Cir(15, 14, 11.5), PD); L.gloss(img, p, PD, 0.2, 0.12)
    for _, h in ipairs({ { 15, 14 }, { 9.5, 10 }, { 20.5, 10 }, { 10, 18.5 }, { 20, 18.5 } }) do S(img, Cir(h[1], h[2], 2.3), R(30, 36, 30)) end
    S(img, E(24, 26, 4.8, 4, 20), MD)
  end)

  add("053", "root-footprint", "뿌리 발도장", function(img)
    local RT, DT = R(142, 96, 56), R(86, 60, 40)
    for _, t in ipairs({ { 9, 8, 2.2 }, { 14, 5.5, 2.4 }, { 19.5, 5.5, 2.4 }, { 24.5, 8, 2.2 }, { 27, 12.5, 1.8 } }) do S(img, Cir(t[1], t[2], t[3]), RT) end
    local s = S(img, E(17, 16.5, 9, 7.5, 10), RT)
    S(img, E(16, 26, 6, 4), DT)
    for _, l in ipairs({ { 9, 12, 24, 20 }, { 10, 20, 25, 13 }, { 14, 10, 17, 24 }, { 20, 10, 15, 24 }, { 12, 15, 24, 17 } }) do L.line(img, l[1], l[2], l[3], l[4], RT.low) end
    L.line(img, 11, 13, 20, 18, RT.hi)
  end)

  add("058", "heel-chalk", "뒤꿈치 분필", function(img)
    local CH, CL = R(244, 244, 250), R(96, 130, 170)
    local c = S(img, Cap({ { 8, 23 }, { 21, 10 } }, 4.8, 4.6), CH); L.gloss(img, c, CH, 0.2, 0.3)
    S(img, Pl({ { 3, 26 }, { 10, 29 }, { 12, 22 }, { 6, 20 } }), CH)
    local w = S(img, Cap({ { 19.5, 12 }, { 26, 5.5 } }, 5.6, 5.6), CL)
    for i = 0, 3 do L.line(img, 18 + i * 2.2, 15 - i * 0.2, 22 + i * 2.2, 8 - i * 0.1, CL.low) end
  end)

  add("081", "hollow-perch", "속 빈 횃대", function(img)
    local PE, GL = R(60, 46, 50), R(190, 224, 240)
    S(img, Cap({ { 2.5, 24 }, { 29.5, 24 } }, 2.7, 2.7), PE)
    for i = 0, 2 do L.line(img, 18 + i * 3, 22, 20 + i * 3, 26, R(190, 170, 140).mid) end
    S(img, Pl({ { 9, 14 }, { 3, 9 }, { 5, 14 } }), GL)
    local b = S(img, E(15, 15, 7, 5.2, -10), GL); L.gloss(img, b, GL, 0.2, 0.15)
    S(img, Cir(21.5, 9.5, 3.4), GL)
    S(img, Pl({ { 24, 9 }, { 28, 10.5 }, { 24, 12 } }), R(240, 200, 120))
    img:drawPixel(21, 9, GL.out)
    S(img, E(14.5, 16, 3.2, 2.2), R(230, 244, 252))
  end)

  add("084", "dawn-awl", "새벽 송곳", function(img)
    local GL, CL, BR = R(226, 238, 248), R(184, 230, 244), R(214, 168, 66)
    local h = S(img, Cap({ { 5.5, 5.5 }, { 13, 13 } }, 4.8, 3.6), GL); L.gloss(img, h, GL, 0.2, 0.2)
    S(img, Cap({ { 12, 12 }, { 15, 15 } }, 4.2, 4.2), BR)
    local s = S(img, Cap({ { 15, 15 }, { 29, 29 } }, 2.1, 0.5), CL)
    L.line(img, 16, 16, 24, 24, L.WHITE)
  end)

  add("109", "pinecone-hinge", "솔방울 경첩", function(img)
    local PC = R(160, 106, 58)
    -- 비늘을 한 장씩 겹쳐 그린다(위에서 아래로, 아래 줄이 위 줄을 덮는다)
    S(img, E(15, 15, 6, 10), R(96, 62, 36))
    local rows = { 2, 3, 4, 4, 4, 3, 2 }
    for r, n in ipairs(rows) do
      for c = 1, n do
        local x = 15 + (c - (n + 1) / 2) * 5.4
        local y = 4.5 + (r - 1) * 3.8
        S(img, E(x, y + 1.2, 3.5, 2.9), PC)
      end
    end
    -- 열려 들린 비늘 한 장(경첩)
    S(img, E(25.5, 15, 3.9, 2.6, -35), R(226, 168, 100))
    L.line(img, 22, 16, 24, 17, PC.out)
  end)

  add("110", "knot-peep-window", "옹이 엿보기창", function(img)
    local WD, LN = R(150, 106, 64), R(180, 224, 196)
    local p = S(img, Rect(4, 3, 28, 29), WD)
    for _, y in ipairs({ 7, 12, 22, 26 }) do L.line(img, 6, y, 26, y + 1, WD.low) end
    S(img, E(16, 16, 9, 10.5), R(70, 46, 30))
    local l = S(img, E(16, 16, 6.6, 8), LN); L.gloss(img, l, LN, 0.2, 0.15)
    L.line(img, 18, 20, 21, 17, LN.mid)
  end)

  add("111", "sap-glove", "수액 장갑", function(img)
    local LE, SP = R(190, 140, 80), R(250, 190, 60)
    for i, x in ipairs({ 10.5, 14.5, 18.5, 22.5 }) do S(img, Cap({ { x, 17 }, { x - 0.5, 7 + (i == 2 and -2 or (i == 3 and -1 or 1)) } }, 2.2, 2.2), LE) end
    S(img, Cap({ { 8, 22 }, { 3.5, 15 } }, 2.6, 2.4), LE)
    local p = S(img, Pl({ { 7, 14 }, { 25, 14 }, { 25, 26 }, { 22, 30 }, { 10, 30 }, { 7, 26 } }), LE); L.gloss(img, p, LE, 0.2, 0.2)
    L.line(img, 8, 27, 24, 27, LE.low)
    for _, d in ipairs({ { 10, 6 }, { 22.5, 5 }, { 3.5, 13 } }) do S(img, E(d[1], d[2], 1.7, 2.2), SP) end
  end)

  add("112", "acorn-detonator", "도토리 뇌관", function(img)
    local AC, CP = R(196, 140, 76), R(214, 112, 60)
    local b = S(img, E(16, 20, 8.6, 9.4), AC); L.gloss(img, b, AC, 0.2, 0.2)
    L.line(img, 16, 12, 15, 20, AC.out); L.line(img, 15, 20, 17, 27, AC.out)
    local c = S(img, E(16, 11.5, 10, 5.6), CP); L.gloss(img, c, CP, 0.2, 0.2)
    S(img, Cap({ { 16, 8 }, { 16, 3.5 } }, 2, 1.6), CP)
  end)

  add("113", "owl-mask", "올빼미 가면", function(img)
    local BK = R(160, 112, 66)
    S(img, Pl({ { 4, 8 }, { 10, 5 }, { 12, 8 } }), BK); S(img, Pl({ { 28, 8 }, { 22, 5 }, { 20, 8 } }), BK)
    local m = S(img, E(16, 17, 12, 12.5), BK); L.gloss(img, m, BK, 0.2, 0.15)
    for _, x in ipairs({ 10.5, 21.5 }) do S(img, Cir(x, 15, 5.2), R(110, 70, 40)); S(img, Cir(x, 15, 3.2), R(24, 18, 22)) end
    S(img, Pl({ { 14.5, 20 }, { 17.5, 20 }, { 16, 25 } }), R(214, 168, 66))
    L.line(img, 9, 25, 12, 28, BK.low); L.line(img, 23, 25, 20, 28, BK.low)
  end)

  add("114", "vine-suspenders", "넝쿨 멜빵", function(img)
    local VN = R(90, 170, 80)
    S(img, Cap({ { 5, 4 }, { 27, 28 } }, 2.7, 2.7), VN)
    S(img, Cap({ { 27, 4 }, { 5, 28 } }, 2.7, 2.7), R(70, 140, 70))
    local bk = S(img, Ring(16, 16, 5.8, 3), R(210, 168, 70))
    for _, t in ipairs({ { { 11, 11 }, { 8, 9 }, { 11, 14 } }, { { 21, 21 }, { 24, 23 }, { 21, 18 } }, { { 21, 11 }, { 24, 9 }, { 21, 14 } } }) do S(img, Pl(t), R(60, 50, 40)) end
  end)

  add("115", "wood-ear-lobe", "목이버섯 귓불", function(img)
    local EAR = R(150, 98, 70)
    -- 물결진 갓 가장자리를 가진 귓불 모양(여러 덩이를 합쳐 주름 윤곽을 만든다)
    local e = S(img, U(E(14, 16, 8.6, 11.5, -8), Cir(21, 9, 4.6), Cir(22.5, 18, 4.4), Cir(9, 7, 3.8), Cir(6.5, 20, 3.6)), EAR); L.gloss(img, e, EAR, 0.2, 0.12)
    S(img, Sub(E(14, 17, 5.6, 8.2, -8), E(19, 14, 4, 6, 20)), R(110, 66, 50))
    L.line(img, 15, 8, 18, 12, EAR.out)
    S(img, Pl({ { 26, 3 }, { 29, 8 }, { 26.5, 11 }, { 24, 8 } }), R(90, 170, 232))
  end)

  add("116", "wild-berry-paint", "산딸기 물감", function(img)
    local SH, BR = R(236, 218, 182), R(214, 40, 70)
    local s = S(img, E(16, 19, 13.4, 10, 0), SH); L.gloss(img, s, SH, 0.15, 0.15, true)
    S(img, E(24, 17, 2.6, 2.2), R(120, 90, 60))
    for _, b in ipairs({ { 9, 17 }, { 14, 15 }, { 19, 18 }, { 11, 22 }, { 17, 23 } }) do
      local k = S(img, Cir(b[1], b[2], 3), BR); L.put(img, k, b[1] - 1, b[2] - 1, BR.hi)
    end
    S(img, E(19, 22, 5, 1.8), R(150, 20, 56))
  end)

  return items
end
