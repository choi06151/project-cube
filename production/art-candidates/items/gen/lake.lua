-- 호수 20종
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring
  local items = {}; local floor = math.floor
  local function add(num, slug, fn) items[#items + 1] = { num = num, slug = slug, fn = fn } end
  local S, line = L.shade, L.line
  local WATER, GREEN, CLAY, WHITE, STEEL, WOOD, PINK, INK = R(90, 160, 230), R(86, 170, 90), R(196, 120, 80), R(240, 244, 250), R(176, 188, 200), R(168, 124, 80), R(244, 150, 150), R(40, 40, 90)

  add("009", "cliff-snail", function(img)
    S(img, Rect(3, 4, 9, 28), R(120, 112, 118)); S(img, E(18, 22, 9, 5), R(216, 196, 150)); S(img, Cir(15, 15, 7), R(190, 150, 90)); line(img, 15, 15, 18, 12, R(190, 150, 90).out)
    S(img, Cap({ { 24, 20 }, { 27, 12 } }, 1.2, 1), R(216, 196, 150))
  end)
  add("019", "ink-squid-bottle", function(img)
    S(img, E(16, 19, 8, 9), INK); S(img, Rect(13, 5, 19, 10), R(120, 80, 50))
    for _, x in ipairs({ 9, 13, 19, 23 }) do S(img, Cap({ { x, 24 }, { x + (x < 16 and -2 or 2), 30 } }, 1.4, 1), INK) end
  end)
  add("023", "tape-tongue", function(img)
    S(img, Cir(14, 16, 10), R(236, 214, 150)); S(img, Cir(14, 16, 4), R(200, 170, 110)); S(img, Cap({ { 22, 20 }, { 29, 24 } }, 1.6, 1.6), R(236, 214, 150)); S(img, Cir(29, 26, 2), STEEL)
  end)
  add("033", "salt-egg", function(img)
    S(img, E(16, 19, 9, 10), R(236, 226, 206)); line(img, 8, 17, 12, 20, R(236, 226, 206).out); line(img, 12, 20, 15, 16, R(236, 226, 206).out)
    for _, p in ipairs({ { 12, 10 }, { 17, 6 }, { 21, 11 } }) do S(img, Pl({ { p[1] - 2, p[2] + 4 }, { p[1], p[2] - 3 }, { p[1] + 2, p[2] + 4 } }), WHITE) end
  end)
  add("038", "husk-raincoat", function(img)
    S(img, Pl({ { 8, 4 }, { 24, 4 }, { 28, 24 }, { 4, 24 } }), R(176, 214, 220)); line(img, 16, 4, 16, 22, R(176, 214, 220).out); S(img, Cir(16, 28, 1.6), WATER)
  end)
  add("049", "salmon-tail", function(img)
    S(img, Pl({ { 16, 28 }, { 4, 8 }, { 12, 12 }, { 16, 4 }, { 20, 12 }, { 28, 8 } }), PINK); line(img, 12, 14, 14, 22, PINK.low); line(img, 20, 14, 18, 22, PINK.low)
  end)
  add("063", "surface-needle", function(img)
    S(img, E(16, 20, 12, 6), WATER); S(img, Cap({ { 6, 18 }, { 26, 18 } }, 1.2, 1.2), R(200, 40, 40)); S(img, Cir(26, 10, 2), WATER)
  end)
  add("067", "dew-spoon", function(img)
    S(img, Cap({ { 6, 28 }, { 16, 14 } }, 1.4, 1.4), STEEL); S(img, E(21, 9, 8, 6, -30), STEEL); S(img, Cir(21, 9, 3), WATER)
  end)
  add("068", "waterwheel-pin", function(img)
    S(img, Ring(14, 14, 10, 5), WOOD)
    for i = 0, 5 do local a = i * math.pi / 3; line(img, floor(14 + math.cos(a) * 5), floor(14 + math.sin(a) * 5), floor(14 + math.cos(a) * 10), floor(14 + math.sin(a) * 10), WOOD.out) end
    S(img, Cap({ { 14, 24 }, { 24, 28 } }, 1.2, 1.2), STEEL); S(img, Cir(26, 29, 2), WATER)
  end)
  add("071", "reed-straw", function(img)
    S(img, Cap({ { 6, 28 }, { 14, 16 }, { 24, 6 } }, 2, 2), R(176, 190, 110)); S(img, Cir(27, 4, 2), WATER)
  end)
  add("072", "kingfisher-quill", function(img)
    S(img, Pl({ { 6, 28 }, { 22, 6 }, { 28, 4 }, { 24, 14 }, { 12, 26 } }), R(60, 150, 210)); S(img, Cap({ { 8, 26 }, { 22, 8 } }, 1, 1), WATER)
  end)
  add("097", "primer-bottle", function(img)
    S(img, E(16, 21, 10, 8), CLAY); S(img, Cap({ { 11, 14 }, { 9, 6 } }, 2.4, 2), CLAY); S(img, Cap({ { 21, 14 }, { 23, 6 } }, 2.4, 2), CLAY); S(img, Cap({ { 9, 6 }, { 16, 3 }, { 23, 6 } }, 1, 1), WATER)
  end)
  add("148", "skipping-thumb", function(img)
    S(img, E(16, 19, 11, 7, -10), R(150, 150, 158)); S(img, Cap({ { 7, 21 }, { 25, 16 } }, 1.2, 1.2), WHITE)
  end)
  add("149", "lotus-fan", function(img)
    for i = 0, 3 do local a = -2.6 + i * 0.55; S(img, Pl({ { 16, 26 }, { 16 + math.cos(a) * 14 - 3, 26 + math.sin(a) * 22 }, { 16 + math.cos(a) * 14 + 3, 26 + math.sin(a) * 22 } }), GREEN) end
    S(img, Cir(16, 27, 3), WATER)
  end)
  add("150", "water-spider-sock", function(img)
    S(img, Pl({ { 10, 4 }, { 20, 4 }, { 20, 18 }, { 28, 26 }, { 12, 28 }, { 10, 18 } }), R(150, 130, 200))
    for _, p in ipairs({ { 14, 29 }, { 20, 29 }, { 26, 28 } }) do S(img, Cir(p[1], p[2], 1.8), WHITE) end
  end)
  add("151", "weed-knot", function(img)
    for i = 0, 2 do S(img, Cap({ { 4 + i * 2, 28 }, { 14, 16 }, { 22 + i * 2, 4 } }, 1.4, 1.4), GREEN) end
    S(img, Cir(14, 16, 3.4), R(60, 130, 70))
  end)
  add("152", "float-bead", function(img)
    S(img, Cap({ { 16, 4 }, { 16, 20 } }, 2, 2), R(120, 30, 40)); S(img, Cir(16, 24, 6), R(180, 250, 190))
  end)
  add("153", "clam-hinge", function(img)
    S(img, Pl({ { 3, 22 }, { 6, 8 }, { 16, 5 }, { 26, 8 }, { 29, 22 }, { 16, 26 } }), R(236, 210, 190)); for i = 0, 4 do line(img, 16, 25, 5 + i * 5.5, 9, R(236, 210, 190).out) end
    S(img, Rect(14, 24, 18, 28), R(214, 164, 60))
  end)
  add("154", "gull-meal-ticket", function(img)
    S(img, Pl({ { 3, 16 }, { 12, 8 }, { 24, 8 }, { 29, 4 }, { 29, 28 }, { 24, 24 }, { 12, 24 } }), R(240, 230, 200)); S(img, Cir(8, 15, 1.4), R(40, 40, 40)); line(img, 14, 16, 22, 16, R(176, 150, 120))
  end)
  add("155", "frog-bladder", function(img)
    S(img, E(16, 18, 11, 10), R(160, 220, 110)); S(img, E(16, 19, 7, 6), R(206, 244, 170)); S(img, Cir(8, 7, 3), R(60, 130, 60)); S(img, Cir(24, 7, 3), R(60, 130, 60))
  end)
  return items
end
