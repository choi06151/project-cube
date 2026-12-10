-- 9군계 확장: 주무기 W016~W027(32x32). weapons.lua 와 같은 쉐이딩. 실행: aseprite -b --script-param gen=<items/gen> --script-param out=<폴더> --script weapons2.lua
local gen, out = app.params["gen"], app.params["out"]
local L = dofile(gen .. "/lib.lua")
local floor = math.floor
local function ramp(r, g, b)
  local function toward(t, f) return { floor(r + (t[1] - r) * f), floor(g + (t[2] - g) * f), floor(b + (t[3] - b) * f) } end
  return L.pal(toward({ 24, 12, 8 }, 0.72), toward({ 40, 22, 14 }, 0.34), { r, g, b }, toward({ 255, 240, 214 }, 0.3), toward({ 255, 252, 238 }, 0.66))
end
local E, Cap, Pl, U, Sub = L.ellipse, L.cap, L.poly, L.union, L.sub
local function Cir(x, y, r) return E(x, y, r, r) end
local S, line = L.shade, L.line
local IRON, WOOD, STEEL, ROCK, ICE, WHITE = ramp(110, 116, 128), ramp(168, 124, 80), ramp(176, 188, 200), ramp(66, 62, 70), ramp(170, 220, 245), ramp(240, 240, 246)
local AM, BRASS, SAND, ROPE, LEATHER = ramp(160, 110, 210), ramp(214, 164, 60), ramp(220, 176, 116), ramp(200, 168, 104), ramp(150, 100, 60)
local W = {}
W.W016 = function(i) S(i, Cap({ { 16, 4 }, { 16, 20 } }, 1.4, 2.2), STEEL); S(i, Pl({ { 14, 18 }, { 18, 18 }, { 16, 27 } }), IRON); S(i, L.sub(Cir(16, 26, 4.6), Cir(16, 26, 2.2)), STEEL) end
W.W017 = function(i) S(i, E(16, 18, 13, 7), WHITE); S(i, E(16, 16, 9, 3.4), ICE); line(i, 5, 24, 27, 24, IRON.out); line(i, 7, 26, 25, 26, IRON.out) end
W.W018 = function(i) S(i, Pl({ { 4, 4 }, { 11, 3 }, { 16, 18 }, { 12, 22 } }), ROCK); S(i, Pl({ { 28, 4 }, { 21, 3 }, { 16, 18 }, { 20, 22 } }), ROCK); S(i, Cap({ { 14, 20 }, { 12, 29 } }, 2, 1.6), ROCK); S(i, Cap({ { 18, 20 }, { 20, 29 } }, 2, 1.6), ROCK); S(i, Cir(16, 20, 2.4), ramp(240, 130, 40)) end
W.W019 = function(i) S(i, U(Cir(14, 17, 10), Cir(22, 13, 6)), ROCK, function(x, y, c, v, D) if (x * 7 + y * 3) % 11 == 0 and D(x, y) > 1.5 then return ROCK.out end end, nil); S(i, Pl({ { 20, 18 }, { 26, 24 }, { 18, 26 } }), AM) end
W.W020 = function(i) S(i, Cap({ { 4, 4 }, { 20, 20 } }, 1.4, 1.4), WOOD); S(i, E(24, 24, 8, 4.4, 45), WOOD); line(i, 20, 24, 26, 30, WOOD.low) end
W.W021 = function(i) S(i, Cap({ { 8, 8 }, { 16, 18 }, { 24, 10 } }, 1, 1), ROPE); S(i, Cir(7, 7, 4.4), ramp(130, 130, 140)); S(i, Cir(25, 9, 3.2), ramp(130, 130, 140)); line(i, 10, 10, 16, 22, ROPE.out); line(i, 22, 12, 16, 22, ROPE.out) end
W.W022 = function(i) S(i, Cap({ { 5, 28 }, { 24, 6 } }, 3.4, 3.4), SAND, function(x, y, c, v, D) if (x + y) % 5 == 0 and D(x, y) > 1.5 then return SAND.low end end); S(i, Cap({ { 5, 28 }, { 9, 23 } }, 3.6, 3.6), LEATHER) end
W.W023 = function(i) S(i, Cir(16, 14, 9), BRASS); for k = 0, 2 do S(i, Cir(11 + k * 5, 15, 1.4), ramp(80, 60, 30)) end; S(i, Cap({ { 16, 22 }, { 16, 29 } }, 2.2, 1.2), ramp(200, 60, 60)) end
W.W024 = function(i) S(i, Cap({ { 16, 28 }, { 16, 22 } }, 3, 3), ROCK); S(i, Pl({ { 9, 22 }, { 8, 6 }, { 12, 3 }, { 14, 22 } }), AM); S(i, Pl({ { 18, 22 }, { 19, 11 }, { 22, 8 }, { 25, 22 } }), AM) end
W.W025 = function(i) S(i, Pl({ { 6, 24 }, { 16, 4 }, { 26, 24 } }), ramp(220, 240, 250)); line(i, 16, 22, 16, 14, ramp(220, 240, 250).out); line(i, 16, 14, 11, 9, ramp(220, 240, 250).out); line(i, 16, 14, 21, 9, ramp(220, 240, 250).out) end
W.W026 = function(i) S(i, Cap({ { 6, 28 }, { 18, 14 } }, 1.8, 1.6), WOOD); S(i, U(Cir(22, 10, 7), E(24, 12, 7, 5)), ramp(232, 222, 196)); S(i, Cir(22, 8, 2), ramp(190, 170, 130)) end
W.W027 = function(i) S(i, Cap({ { 16, 28 }, { 16, 16 } }, 2.4, 2.4), ramp(190, 250, 120)); S(i, Sub(E(16, 12, 10, 8), L.poly({ { 0, 12 }, { 31, 12 }, { 31, 31 }, { 0, 31 } })), ramp(200, 250, 140)); for k = 0, 3 do line(i, 7 + k * 6, 12, 9 + k * 4, 6, ramp(200, 250, 140).out) end end
for id = 16, 27 do
  local img = L.newImage()
  W[string.format("W%03d", id)](img)
  img:saveAs(out .. "/" .. string.format("W%03d", id) .. ".png")
end
