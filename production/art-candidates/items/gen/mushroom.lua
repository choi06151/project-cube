-- 버섯 숲 20종
return function(K)
  local L, R, E, Cap, Pl, U, Sub, Cir, Rect, Ring = K.L, K.ramp, K.L.ellipse, K.L.cap, K.L.poly, K.L.union, K.L.sub, K.circ, K.rect, K.ring
  local items = {}; local floor = math.floor
  local function add(num, slug, fn) items[#items + 1] = { num = num, slug = slug, fn = fn } end
  local S, line = L.shade, L.line
  local AMBER, CAP, STEM, STEEL, BRASS, WOOD, PAPER, GLOW = R(236, 170, 50), R(200, 50, 60), R(240, 232, 210), R(176, 188, 200), R(214, 164, 60), R(168, 124, 80), R(240, 230, 200), R(190, 250, 120)
  local function cap(img, x, y, rx, ry, pal) S(img, Sub(E(x, y, rx, ry), Rect(0, y, 31, 31)), pal) end

  add("007", "firefly-amber", function(img)
    S(img, Pl({ { 16, 3 }, { 25, 18 }, { 16, 29 }, { 7, 18 } }), AMBER); S(img, E(16, 18, 3, 5), GLOW); line(img, 15, 12, 12, 9, R(40, 30, 20).low); line(img, 17, 12, 20, 9, R(40, 30, 20).low)
  end)
  add("012", "wick-eater-flower", function(img)
    for i = 0, 3 do local a = i * math.pi / 2 + 0.78; S(img, E(16 + math.cos(a) * 7, 14 + math.sin(a) * 7, 5, 3.4, a * 57), R(240, 170, 200)) end
    S(img, Cir(16, 14, 3), R(30, 26, 30)); S(img, Cap({ { 16, 18 }, { 16, 29 } }, 1.6, 1.2), R(236, 226, 190))
  end)
  add("062", "paper-well", function(img)
    S(img, Pl({ { 4, 12 }, { 28, 12 }, { 24, 28 }, { 8, 28 } }), PAPER); S(img, E(16, 12, 12, 4), R(80, 70, 56)); line(img, 10, 16, 12, 26, PAPER.out); line(img, 22, 16, 20, 26, PAPER.out)
  end)
  add("066", "mist-brush", function(img)
    S(img, Pl({ { 3, 4 }, { 14, 4 }, { 16, 14 }, { 12, 22 }, { 6, 22 } }), R(200, 214, 226)); S(img, Cap({ { 16, 18 }, { 28, 28 } }, 1.8, 2.8), R(100, 70, 50))
  end)
  add("069", "stormcloud-jelly", function(img)
    S(img, U(E(16, 12, 11, 7), E(9, 14, 6, 5), E(23, 14, 6, 5)), R(150, 156, 170)); for _, x in ipairs({ 9, 16, 23 }) do S(img, Pl({ { x - 2, 18 }, { x + 2, 18 }, { x, 28 } }), R(110, 170, 230)) end
  end)
  add("075", "sunlit-abacus", function(img)
    S(img, Ring(16, 16, 14, 12), WOOD); for i = 0, 2 do line(img, 3, 9 + i * 7, 28, 9 + i * 7, WOOD.out); S(img, Cir(8 + i * 8, 9 + i * 7, 3), AMBER) end
  end)
  add("082", "carpenter-shadow", function(img)
    S(img, Cap({ { 16, 4 }, { 16, 14 } }, 3, 3), WOOD); S(img, E(16, 14, 6, 3), WOOD); S(img, E(18, 25, 8, 3), R(40, 36, 46))
  end)
  add("085", "ratstail-wick", function(img)
    S(img, E(8, 21, 6, 4.5), STEEL); S(img, Cap({ { 13, 21 }, { 20, 16 }, { 18, 8 }, { 26, 5 } }, 1.2, 1), R(200, 180, 130))
  end)
  add("088", "fork-cane", function(img)
    S(img, Cap({ { 16, 30 }, { 16, 16 } }, 1.8, 1.8), BRASS); S(img, Cap({ { 16, 16 }, { 8, 5 } }, 1.8, 1.4), BRASS); S(img, Cap({ { 16, 16 }, { 24, 5 } }, 1.8, 1.4), R(246, 230, 150))
  end)
  add("092", "pocket-anchor", function(img)
    S(img, Cap({ { 16, 4 }, { 16, 24 } }, 2, 2), R(50, 50, 58)); S(img, Cap({ { 5, 18 }, { 16, 28 }, { 27, 18 } }, 2, 2), R(50, 50, 58)); S(img, Ring(16, 5, 3.4, 1.6), R(200, 60, 60))
  end)
  add("093", "clay-footprint", function(img)
    S(img, Rect(4, 6, 28, 26), R(190, 100, 70)); for _, x in ipairs({ 10, 16, 22 }) do S(img, E(x, 14, 2.4, 4), R(120, 60, 44)) end; S(img, E(16, 21, 5, 2.6), R(120, 60, 44))
  end)
  add("098", "inhale-bellows", function(img)
    S(img, Pl({ { 4, 6 }, { 24, 10 }, { 24, 22 }, { 4, 26 } }), R(150, 100, 60)); for i = 0, 3 do line(img, 8 + i * 4.5, 8, 8 + i * 4.5, 24, R(150, 100, 60).out) end; S(img, Pl({ { 24, 12 }, { 30, 10 }, { 30, 22 }, { 24, 20 } }), R(244, 170, 190))
  end)
  add("173", "spore-pouch", function(img)
    S(img, E(16, 20, 11, 9), R(176, 120, 70)); cap(img, 16, 12, 10, 6, R(226, 160, 110)); for i = 0, 4 do line(img, 8 + i * 4, 12, 9 + i * 4, 8, R(226, 160, 110).out) end
  end)
  add("174", "stinkhorn-net", function(img)
    S(img, Cap({ { 16, 3 }, { 16, 10 } }, 3, 3), STEM)
    S(img, Pl({ { 12, 10 }, { 20, 10 }, { 28, 28 }, { 4, 28 } }), R(246, 190, 150)); for i = 0, 4 do line(img, 12 + i * 1.6, 11, 6 + i * 4.8, 28, R(246, 190, 150).out) end
  end)
  add("175", "night-hyphae", function(img)
    S(img, Cap({ { 3, 24 }, { 10, 20 }, { 16, 24 }, { 28, 14 } }, 1.6, 1.4), GLOW); S(img, Cap({ { 10, 20 }, { 12, 12 } }, 1.2, 1), GLOW); S(img, Cap({ { 16, 24 }, { 20, 29 } }, 1.2, 1), GLOW)
  end)
  add("176", "puffball-cushion", function(img)
    S(img, E(16, 20, 12, 8), R(236, 226, 190)); S(img, Cir(16, 13, 2.2), R(60, 50, 40)); S(img, Cap({ { 16, 11 }, { 16, 5 } }, 1, 1), R(190, 180, 150))
  end)
  add("177", "hyphae-drum-thread", function(img)
    S(img, E(16, 16, 11, 11), R(236, 226, 200)); S(img, E(16, 16, 8, 8), R(170, 110, 70)); for i = 0, 7 do local a = i * math.pi / 4; line(img, floor(16 + math.cos(a) * 8), floor(16 + math.sin(a) * 8), floor(16 + math.cos(a) * 12), floor(16 + math.sin(a) * 12), R(236, 226, 200).out) end
  end)
  add("178", "umbrella-skiff", function(img)
    S(img, Sub(E(16, 14, 14, 11), Rect(0, 0, 31, 13)), CAP); for i = 0, 3 do line(img, 6 + i * 6, 14, 8 + i * 4, 24, CAP.out) end; S(img, Pl({ { 12, 24 }, { 20, 24 }, { 16, 29 } }), R(150, 40, 50))
  end)
  add("179", "blue-mold-bandage", function(img)
    S(img, Pl({ { 3, 12 }, { 29, 8 }, { 29, 22 }, { 3, 24 } }), R(236, 230, 214)); for _, p in ipairs({ { 9, 16 }, { 16, 14 }, { 22, 18 }, { 13, 20 } }) do S(img, Cir(p[1], p[2], 2.2), R(60, 160, 150)) end
  end)
  add("180", "mushroom-lamp-heart", function(img)
    S(img, U(Cir(10, 11, 8), Cir(22, 11, 8), Pl({ { 3, 14 }, { 29, 14 }, { 16, 29 } })), R(230, 90, 120)); line(img, 8, 12, 12, 12, R(230, 90, 120).out); S(img, Cir(16, 14, 2.6), GLOW)
  end)
  return items
end
