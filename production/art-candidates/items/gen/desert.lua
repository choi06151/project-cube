-- 사막 20종
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring
  local items = {}; local floor = math.floor
  local function add(num, slug, fn) items[#items + 1] = { num = num, slug = slug, fn = fn } end
  local S, line = L.shade, L.line
  local SAND, GOLD, STONE, BONE, STEEL, LEATHER, GREEN, GLASS = R(226, 190, 120), R(236, 190, 70), R(184, 140, 100), R(236, 226, 200), R(176, 188, 200), R(176, 120, 70), R(80, 190, 110), R(150, 210, 220)

  add("016", "hourglass-eye", function(img)
    S(img, Pl({ { 6, 4 }, { 26, 4 }, { 18, 16 }, { 26, 28 }, { 6, 28 }, { 14, 16 } }), GLASS); S(img, Pl({ { 9, 26 }, { 23, 26 }, { 16, 19 } }), GOLD); line(img, 16, 7, 16, 15, GOLD.mid)
  end)
  add("017", "crooked-horseshoe", function(img)
    S(img, Cap({ { 8, 28 }, { 5, 14 }, { 12, 5 }, { 22, 5 }, { 26, 14 }, { 20, 22 } }, 3, 3), R(60, 58, 66))
    for _, p in ipairs({ { 6, 18 }, { 8, 9 }, { 17, 5 } }) do S(img, Cir(p[1], p[2], 1.2), R(150, 150, 160)) end
  end)
  add("027", "millstone-notch", function(img)
    S(img, Cir(16, 16, 12), STONE); S(img, Rect(14, 14, 18, 18), R(40, 34, 30))
    for i = 0, 2 do line(img, 26 - i * 0, 10 + i * 5, 29, 10 + i * 5, STONE.out) end
  end)
  add("043", "cold-ladle", function(img)
    S(img, Cap({ { 5, 5 }, { 14, 10 }, { 18, 18 } }, 1.6, 1.6), STEEL); S(img, E(21, 22, 8, 5), STEEL); S(img, E(21, 21, 5, 2.6), R(120, 190, 240))
  end)
  add("050", "mark-pebble", function(img)
    S(img, E(16, 17, 11, 9), R(60, 58, 66)); for i = 0, 2 do line(img, 22, 11 + i * 4, 25 - i, 11 + i * 4, BONE) end
  end)
  add("064", "cat-glass-eye", function(img)
    S(img, Cir(16, 16, 11), GREEN); S(img, E(16, 16, 2, 8), R(20, 40, 30)); S(img, Cir(12, 11, 2), R(220, 250, 220))
  end)
  add("077", "sand-flask", function(img)
    S(img, Pl({ { 6, 12 }, { 26, 12 }, { 26, 28 }, { 6, 28 } }), GLASS); S(img, Pl({ { 6, 28 }, { 26, 28 }, { 26, 22 }, { 16, 17 }, { 6, 24 } }), SAND); S(img, Rect(12, 4, 20, 12), R(190, 140, 90))
  end)
  add("078", "roof-gecko", function(img)
    S(img, E(14, 17, 10, 5), R(150, 140, 126)); S(img, Cap({ { 22, 15 }, { 28, 11 } }, 3, 2), R(150, 140, 126)); S(img, Cap({ { 4, 18 }, { 1, 26 } }, 1.8, 1), R(150, 140, 126))
    for i = 0, 3 do line(img, 8 + i * 3, 13, 8 + i * 3, 20, R(150, 140, 126).out) end
    for _, p in ipairs({ { 8, 22 }, { 16, 22 }, { 10, 11 }, { 18, 11 } }) do S(img, Cap({ { p[1], p[2] }, { p[1] + 2, p[2] + (p[2] > 16 and 4 or -3) } }, 1.4, 1), R(150, 140, 126)) end
  end)
  add("079", "snail-barometer", function(img)
    S(img, Cir(15, 15, 11), STONE); S(img, Cir(15, 15, 6), R(240, 244, 250)); S(img, Pl({ { 15, 9 }, { 18, 15 }, { 12, 15 } }), R(60, 140, 220)); S(img, E(22, 27, 8, 3.5), R(216, 196, 150))
  end)
  add("086", "threshold-stamp", function(img)
    S(img, Rect(4, 14, 28, 24), STONE); S(img, Rect(10, 6, 22, 14), R(120, 80, 50)); for i = 0, 3 do S(img, E(9 + i * 5, 19, 1.5, 2.5), R(140, 100, 70)) end
  end)
  add("091", "ramie-dragonfly", function(img)
    S(img, Cap({ { 6, 16 }, { 26, 16 } }, 1.4, 1), R(80, 160, 190)); S(img, E(14, 8, 7, 2.6, 20), R(220, 240, 244)); S(img, E(14, 24, 7, 2.6, -20), R(220, 240, 244)); S(img, Cir(24, 16, 3), R(60, 130, 160))
  end)
  add("156", "glass-camel-eye", function(img)
    S(img, Cir(16, 16, 8), R(176, 112, 60)); S(img, Cir(16, 16, 3), R(40, 24, 16))
    for i = 0, 6 do local a = -3.0 + i * 0.5; line(img, floor(16 + math.cos(a) * 9), floor(16 + math.sin(a) * 9), floor(16 + math.cos(a) * 13), floor(16 + math.sin(a) * 13), R(40, 30, 20).mid) end
  end)
  add("157", "scorpion-heel", function(img)
    S(img, Cap({ { 6, 28 }, { 5, 14 }, { 12, 5 }, { 22, 6 }, { 24, 14 } }, 2.6, 1.6), STEEL); S(img, Pl({ { 24, 14 }, { 28, 22 }, { 21, 18 } }), R(216, 210, 220))
  end)
  add("158", "dune-comb", function(img)
    S(img, Rect(3, 4, 28, 12), BONE); for i = 0, 6 do S(img, Rect(4 + i * 3.5, 12, 5.5 + i * 3.5, 27), BONE) end
  end)
  add("159", "skull-canteen", function(img)
    S(img, Cir(16, 14, 11), BONE); S(img, Rect(10, 22, 22, 28), BONE); S(img, E(11, 14, 3, 3.6), R(40, 34, 30)); S(img, E(21, 14, 3, 3.6), R(40, 34, 30)); S(img, Rect(13, 2, 19, 5), LEATHER)
  end)
  add("160", "mirage-glasses", function(img)
    S(img, Ring(9, 15, 7, 4), GOLD); S(img, Ring(23, 15, 7, 4), GOLD); S(img, Cap({ { 15, 14 }, { 17, 14 } }, 1.2, 1.2), GOLD); S(img, Cap({ { 3, 14 }, { 1, 24 } }, 1, 1), GOLD); S(img, Cap({ { 29, 14 }, { 31, 24 } }, 1, 1), GOLD)
  end)
  add("161", "sandstorm-kerchief", function(img)
    S(img, Pl({ { 3, 6 }, { 29, 6 }, { 16, 28 } }), R(212, 160, 90)); line(img, 8, 8, 16, 20, R(212, 160, 90).low); line(img, 24, 8, 16, 20, R(212, 160, 90).low)
  end)
  add("162", "camel-kneepad", function(img)
    S(img, E(16, 16, 13, 9), LEATHER); for i = 0, 5 do line(img, 5 + i * 4.4, 9, 6 + i * 4.4, 11, LEATHER.out); line(img, 5 + i * 4.4, 22, 6 + i * 4.4, 24, LEATHER.out) end
  end)
  add("163", "sandstone-flute", function(img)
    S(img, Cap({ { 4, 24 }, { 28, 8 } }, 3.6, 3.6), STONE); for i = 0, 2 do S(img, Cir(10 + i * 6, 20 - i * 3.6, 1.6), R(40, 30, 24)) end
  end)
  add("164", "cactus-button", function(img)
    S(img, Cir(16, 16, 12), GREEN); S(img, Cir(16, 16, 5), R(210, 60, 60)); for i = 0, 7 do local a = i * math.pi / 4; line(img, floor(16 + math.cos(a) * 12), floor(16 + math.sin(a) * 12), floor(16 + math.cos(a) * 15), floor(16 + math.sin(a) * 15), BONE) end
  end)
  return items
end
