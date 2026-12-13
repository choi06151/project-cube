# -*- coding: utf-8 -*-
"""일반 적 개편판 36종의 도트 시트 **후보**(절차 생성, 유료 도구 미사용).

docs/design/적-도감-개편.md 의 외관 묘사를 도형 몇 개로 옮긴 자리표시 수준의 후보다. 채택은 디렉터 결정이다.
시트: 한 줄 6칸(대기, 이동, 예고, 공격, 회수, 처치), 동쪽을 본 옆모습. 칸 크기 = 시트 높이(56, 중장은 112).
도트 밀도는 플레이어와 같다(28px = 1m). 발은 칸 아래에서 6px 위.

실행: python production/art/candidates/enemies-36/gen_enemies.py [출력 폴더]
"""
import os
import sys

from PIL import Image, ImageDraw

FOOT = 6
OUTLINE = (26, 20, 35, 255)
GLOW = (255, 250, 214, 255)

C = dict(
    wheat=(214, 170, 96), red=(204, 58, 48), brown=(112, 72, 44), dbrown=(70, 44, 30), gold=(250, 204, 70),
    pink=(240, 150, 170), white=(244, 244, 240), navy=(44, 52, 92), sky=(130, 200, 240), yellow=(246, 206, 50),
    green=(74, 150, 70), dgreen=(40, 96, 56), lgreen=(150, 210, 100), stone=(138, 126, 112), dstone=(92, 84, 80),
    gray=(150, 154, 160), dgray=(84, 88, 98), orange=(240, 136, 40), black=(40, 36, 44), cream=(238, 226, 196),
    ice=(170, 226, 250), blue=(70, 130, 220), purple=(130, 84, 190), dpurple=(74, 50, 120), teal=(60, 200, 190),
    lava=(250, 120, 30), maroon=(140, 60, 50), silver=(190, 200, 210), sand=(226, 196, 140), bandage=(222, 208, 160),
    lilac=(190, 150, 240), crimson=(220, 40, 70), chestnut=(134, 78, 48), moss=(96, 130, 70), coral=(250, 130, 130),
)


def E(cx, cy, rx, ry, col, tag=''):
    return ('e', (cx, cy, rx, ry), col, tag)


def R(x0, y0, x1, y1, col, tag=''):
    return ('r', (x0, y0, x1, y1), col, tag)


def P(pts, col, tag=''):
    return ('p', pts, col, tag)


def L(x0, y0, x1, y1, w, col, tag=''):
    return ('l', (x0, y0, x1, y1, w), col, tag)


def eye(x, y, col='black'):
    return R(x, y, x, y + 1, col, 'h')


# ---- 36종 정의 (x 오른쪽, y 위쪽, 원점 = 발 가운데) -------------------------------------------------------

def swarm_defs():
    d = {}
    d['field_mouse'] = [
        L(-5, 4, -9, 8, 1, 'pink'), L(-5, 3, 9, 19, 1, 'brown'), E(9, 20, 1, 2, 'gold', 'g'),
        E(0, 6, 5, 6, 'wheat'), E(0, 4, 3, 3, 'cream'), R(-3, 0, -2, 1, 'dbrown', 'l1'), R(2, 0, 3, 1, 'dbrown', 'l2'),
        E(3, 13, 4, 4, 'wheat', 'h'), E(0, 17, 2, 2, 'wheat', 'h'), P([(-1, 14), (6, 15), (5, 18), (0, 18)], 'red', 'h'),
        L(-1, 17, -6, 19, 1, 'red', 'h'), eye(5, 12), R(7, 12, 7, 12, 'pink', 'h'),
    ]
    d['fang_wolf'] = [
        P([(-9, 9), (-13, 13), (-9, 12)], 'gray'), E(-12, 13, 1, 1, 'white'), E(-1, 8, 8, 5, 'gray'), E(-1, 6, 6, 3, 'white'),
        R(-6, 0, -4, 4, 'dgray', 'l1'), R(-2, 0, 0, 4, 'gray', 'l2'), R(3, 0, 5, 4, 'dgray', 'l1'), R(6, 0, 7, 4, 'gray', 'l2'),
        E(7, 12, 5, 5, 'gray', 'h'), P([(4, 16), (5, 21), (7, 16)], 'dgray', 'h'), P([(11, 12), (15, 10), (11, 9)], 'gray', 'h'),
        R(12, 8, 12, 9, 'white', 'h'), R(10, 8, 10, 9, 'white', 'h'), R(8, 13, 9, 13, 'yellow', 'g'), R(-3, 13, -1, 13, 'green'),
    ]
    d['snowman'] = [
        E(0, 5, 6, 5, 'white'), E(0, 12, 4, 4, 'white', 'h'), L(-5, 7, -9, 11, 1, 'brown', 'l1'), L(5, 7, 9, 11, 1, 'brown', 'l2'),
        R(-3, 15, 3, 16, 'dgray', 'h'), R(-2, 16, 2, 19, 'gray', 'h'), R(-4, 9, 4, 9, 'red'), R(3, 6, 4, 9, 'red'),
        R(1, 13, 1, 13, 'black', 'g'), R(3, 13, 3, 13, 'black', 'g'), P([(3, 12), (8, 11), (3, 10)], 'orange', 'h'),
    ]
    d['sled_penguin'] = [
        R(-7, 0, 8, 1, 'ice'), E(0, 7, 5, 7, 'navy'), E(1, 6, 3, 5, 'white'), P([(-4, 9), (-8, 5), (-4, 5)], 'navy', 'l1'),
        P([(4, 12), (8, 12), (4, 10)], 'orange', 'h'), R(1, 12, 4, 13, 'orange', 'g'), R(2, 12, 3, 13, 'black', 'h'),
        R(-3, 9, 4, 9, 'red'), L(-3, 9, -6, 8, 1, 'red'), R(-3, 1, -1, 2, 'orange', 'l1'), R(1, 1, 3, 2, 'orange', 'l2'),
    ]
    d['ember_imp'] = [
        P([(-4, 12), (-2, 20), (0, 14), (2, 22), (4, 13)], 'lava', 'g'), P([(-2, 13), (0, 18), (2, 13)], 'yellow', 'g'),
        E(0, 7, 5, 6, 'black'), R(-5, 5, -7, 6, 'black', 'l1'), R(5, 5, 7, 6, 'black', 'l2'),
        R(-3, 0, -2, 2, 'black', 'l1'), R(2, 0, 3, 2, 'black', 'l2'), P([(1, 12), (2, 15), (3, 12)], 'dgray', 'h'),
        R(0, 9, 0, 10, 'white', 'h'), R(3, 9, 3, 10, 'white', 'h'), R(0, 6, 4, 6, 'lava', 'h'), R(1, 5, 3, 5, 'lava', 'h'),
    ]
    d['plump_frog'] = [
        E(0, 6, 7, 6, 'lgreen'), E(1, 4, 5, 3, 'cream', 'g'), P([(-7, 2), (-10, 0), (-3, 0)], 'green', 'l1'),
        P([(3, 1), (7, 0), (2, 0)], 'green', 'l2'), E(1, 12, 2, 2, 'lgreen', 'h'), E(5, 12, 2, 2, 'lgreen', 'h'),
        eye(2, 12), eye(6, 12), R(3, 7, 7, 7, 'dgreen', 'h'), R(5, 8, 6, 8, 'pink', 'h'),
        P([(-8, 13), (-1, 15), (-3, 10), (-8, 10)], 'green'),
    ]
    d['scarab'] = [
        E(0, 4, 6, 4, 'gold'), R(-6, 2, 6, 2, 'teal'), R(0, 2, 0, 7, 'dbrown'), P([(5, 5), (10, 7), (6, 3)], 'dbrown', 'h'),
        R(-4, 0, -4, 1, 'black', 'l1'), R(-1, 0, -1, 1, 'black', 'l2'), R(2, 0, 2, 1, 'black', 'l1'), R(4, 0, 4, 1, 'black', 'l2'),
        R(-3, 6, -1, 6, 'orange', 'g'),
    ]
    d['crystal_bat'] = [
        P([(-2, 12), (-12, 17), (-9, 9), (-3, 9)], 'lilac', 'l1'), P([(2, 12), (12, 17), (9, 9), (3, 9)], 'lilac', 'l2'),
        L(-2, 12, -11, 16, 1, 'purple', 'l1'), L(2, 12, 11, 16, 1, 'purple', 'l2'),
        E(0, 10, 4, 4, 'navy'), P([(-3, 13), (-4, 18), (-1, 14)], 'navy', 'h'), P([(3, 13), (4, 18), (1, 14)], 'navy', 'h'),
        R(-1, 10, -1, 10, 'crimson', 'g'), R(2, 10, 2, 10, 'crimson', 'g'), R(0, 7, 0, 8, 'white', 'h'), R(2, 7, 2, 8, 'white', 'h'),
    ]
    d['mushroom_trooper'] = [
        E(0, 4, 3, 4, 'cream'), R(-2, 0, -1, 1, 'cream', 'l1'), R(1, 0, 2, 1, 'cream', 'l2'),
        E(0, 11, 7, 5, 'red', 'h'), R(-7, 7, 7, 8, 'red', 'h'), R(-4, 12, -3, 13, 'white', 'g'), R(1, 13, 2, 14, 'white', 'g'),
        R(4, 10, 5, 11, 'white', 'g'), eye(1, 5), eye(3, 5),
    ]
    return d


def charger_defs():
    d = {}
    d['gale_ram'] = [
        E(-2, 14, 13, 10, 'white'), E(-6, 19, 6, 5, 'white'), E(4, 20, 6, 4, 'white'),
        R(-9, 0, -7, 6, 'navy', 'l1'), R(-4, 0, -2, 6, 'navy', 'l2'), R(3, 0, 5, 6, 'navy', 'l1'), R(7, 0, 9, 6, 'navy', 'l2'),
        E(12, 16, 5, 6, 'navy', 'h'), E(10, 21, 6, 6, 'sand', 'g'), E(10, 21, 3, 3, 'sky', 'g'), E(10, 21, 1, 1, 'sand', 'g'),
        R(14, 17, 15, 17, 'white', 'h'), R(15, 12, 16, 13, 'pink', 'h'),
    ]
    d['antler_stag'] = [
        E(-2, 20, 11, 6, 'chestnut'), R(-10, 0, -8, 16, 'chestnut', 'l1'), R(-5, 0, -3, 16, 'dbrown', 'l2'),
        R(3, 0, 5, 16, 'chestnut', 'l1'), R(7, 0, 9, 16, 'dbrown', 'l2'), P([(6, 20), (9, 32), (13, 32), (11, 20)], 'chestnut', 'h'),
        E(13, 33, 5, 4, 'chestnut', 'h'), R(17, 31, 18, 32, 'black', 'h'), eye(14, 34),
        L(11, 36, 6, 46, 2, 'cream', 'h'), L(8, 42, 2, 45, 1, 'cream', 'h'), L(12, 36, 16, 47, 2, 'cream', 'h'),
        L(14, 42, 20, 45, 1, 'cream', 'h'), L(7, 45, 9, 50, 1, 'cream', 'h'),
        E(6, 46, 1, 1, 'lgreen', 'g'), E(16, 47, 1, 1, 'lgreen', 'g'), E(20, 45, 1, 1, 'lgreen', 'g'), E(2, 45, 1, 1, 'lgreen', 'g'),
        E(-13, 22, 2, 2, 'white'),
    ]
    d['frost_wolf'] = [
        P([(-14, 16), (-22, 22), (-14, 20)], 'white'), E(-3, 15, 13, 7, 'white'), E(5, 18, 7, 8, 'white'),
        R(-12, 0, -10, 10, 'silver', 'l1'), R(-7, 0, -5, 10, 'white', 'l2'), R(4, 0, 6, 11, 'silver', 'l1'), R(9, 0, 11, 11, 'white', 'l2'),
        P([(0, 22), (-6, 30), (2, 25)], 'ice'), P([(4, 24), (0, 33), (7, 26)], 'ice'), P([(-5, 21), (-12, 26), (-3, 22)], 'ice'),
        E(14, 22, 6, 5, 'white', 'h'), P([(18, 22), (25, 19), (18, 18)], 'white', 'h'), P([(11, 26), (12, 32), (15, 26)], 'white', 'h'),
        R(15, 23, 16, 24, 'blue', 'g'), R(20, 18, 23, 18, 'blue', 'g'), R(21, 17, 21, 17, 'white', 'h'),
    ]
    d['icebreaker_bear'] = [
        E(-3, 15, 15, 12, 'cream'), E(8, 20, 9, 9, 'cream'), R(-13, 0, -8, 8, 'cream', 'l1'), R(-4, 0, 1, 8, 'sand', 'l2'),
        R(6, 0, 11, 9, 'cream', 'l1'), R(12, 0, 16, 8, 'sand', 'l2'),
        P([(4, 12), (14, 14), (15, 22), (6, 22)], 'ice', 'g'), P([(8, 16), (12, 18), (11, 21)], 'white', 'g'),
        E(17, 26, 5, 5, 'cream', 'h'), E(14, 31, 2, 2, 'cream', 'h'), R(21, 25, 22, 26, 'black', 'h'), eye(18, 27),
        R(6, 2, 11, 4, 'ice', 'g'),
    ]
    d['lava_lizard'] = [
        P([(-8, 6), (-26, 9), (-24, 4), (-8, 2)], 'black'), L(-24, 7, -10, 5, 1, 'lava', 'g'),
        E(0, 6, 12, 5, 'black'), L(-10, 9, 10, 9, 1, 'lava', 'g'),
        P([(-8, 10), (-6, 14), (-4, 10)], 'dgray'), P([(-3, 10), (-1, 15), (1, 10)], 'dgray'), P([(2, 10), (4, 14), (6, 10)], 'dgray'),
        R(-9, 0, -6, 2, 'black', 'l1'), R(-2, 0, 1, 2, 'black', 'l2'), R(6, 0, 9, 2, 'black', 'l1'),
        E(15, 7, 6, 4, 'black', 'h'), R(17, 8, 18, 9, 'yellow', 'h'), L(21, 6, 26, 7, 1, 'lava', 'g'),
    ]
    d['pike'] = [
        P([(-20, 10), (-26, 15), (-26, 5)], 'orange'), E(-4, 10, 17, 4, 'silver'), P([(-18, 12), (12, 13), (10, 10), (-18, 10)], 'teal'),
        P([(-6, 13), (-2, 18), (2, 13)], 'orange'), P([(-4, 6), (-1, 3), (2, 6)], 'orange', 'l1'),
        P([(11, 12), (27, 10), (11, 8)], 'silver', 'h'), E(27, 10, 1, 1, 'white', 'g'), E(9, 11, 2, 2, 'white', 'h'), eye(10, 11),
    ]
    d['ostrich'] = [
        E(-3, 24, 10, 8, 'black'), P([(-12, 26), (-19, 32), (-11, 20)], 'white'), R(-5, 0, -4, 18, 'pink', 'l1'), R(1, 0, 2, 18, 'pink', 'l2'),
        R(-5, 0, -1, 1, 'gold', 'l1'), R(1, 0, 5, 1, 'gold', 'l2'), L(4, 26, 10, 42, 2, 'pink', 'h'),
        E(12, 44, 4, 3, 'pink', 'h'), P([(15, 44), (21, 43), (15, 42)], 'gold', 'h'), E(12, 45, 2, 2, 'white', 'h'), R(12, 45, 13, 46, 'red', 'g'),
        E(-1, 26, 5, 4, 'dgray'),
    ]
    d['thunder_lynx'] = [
        E(-12, 15, 3, 3, 'gray'), E(-13, 16, 1, 1, 'yellow', 'g'), E(-2, 14, 11, 5, 'silver'),
        R(-10, 0, -8, 11, 'silver', 'l1'), R(-6, 0, -4, 11, 'gray', 'l2'), R(4, 0, 6, 11, 'silver', 'l1'), R(8, 0, 10, 11, 'gray', 'l2'),
        L(-6, 17, -3, 12, 1, 'dgray'), L(-1, 17, 2, 12, 1, 'dgray'), L(-3, 12, 0, 15, 1, 'dgray'),
        E(11, 20, 5, 5, 'silver', 'h'), P([(7, 23), (6, 31), (10, 24)], 'silver', 'h'), P([(12, 24), (14, 31), (15, 23)], 'silver', 'h'),
        R(6, 30, 6, 32, 'yellow', 'g'), R(14, 30, 14, 32, 'yellow', 'g'), R(12, 20, 12, 21, 'gold', 'h'), R(15, 18, 16, 18, 'pink', 'h'),
    ]
    d['pill_bug'] = [
        E(0, 9, 14, 9, 'dpurple'), L(-8, 2, -8, 15, 1, 'purple'), L(-3, 1, -3, 17, 1, 'purple'), L(2, 1, 2, 17, 1, 'purple'), L(7, 2, 7, 15, 1, 'purple'),
        E(-9, 16, 4, 2, 'teal', 'g'), E(-3, 19, 4, 2, 'teal', 'g'), E(4, 19, 4, 2, 'teal', 'g'), E(10, 15, 4, 2, 'teal', 'g'),
        R(-9, 0, -8, 1, 'pink', 'l1'), R(-4, 0, -3, 1, 'pink', 'l2'), R(1, 0, 2, 1, 'pink', 'l1'), R(6, 0, 7, 1, 'pink', 'l2'),
        E(13, 6, 3, 3, 'dpurple', 'h'), L(14, 8, 19, 13, 1, 'dpurple', 'h'), L(15, 7, 21, 9, 1, 'dpurple', 'h'), eye(14, 6, 'white'),
    ]
    return d


def shooter_defs():
    d = {}
    d['sunflower_archer'] = [
        R(-1, 0, 1, 24, 'green'), P([(-1, 12), (-11, 17), (-9, 10)], 'lgreen', 'l1'), P([(1, 10), (11, 15), (9, 8)], 'lgreen', 'l2'),
        E(2, 30, 11, 11, 'yellow', 'h'), E(2, 30, 6, 6, 'dbrown', 'g'), eye(1, 31, 'white'), eye(5, 31, 'white'), R(2, 27, 5, 27, 'black', 'h'),
        E(0, 1, 4, 1, 'dbrown'),
    ]
    d['pinecone_owl'] = [
        E(0, 13, 9, 10, 'brown'), E(1, 10, 5, 6, 'wheat'), P([(-6, 20), (-7, 27), (-2, 22)], 'brown', 'h'), P([(6, 20), (7, 27), (2, 22)], 'brown', 'h'),
        E(-2, 17, 3, 3, 'orange', 'g'), E(5, 17, 3, 3, 'orange', 'g'), eye(-2, 17), eye(5, 17), P([(1, 15), (3, 15), (2, 12)], 'gold', 'h'),
        E(1, 2, 4, 4, 'dbrown'), L(-1, 0, -1, 4, 1, 'maroon'), L(2, 0, 2, 4, 1, 'maroon'), R(0, 2, 1, 3, 'lava', 'g'),
        P([(-9, 14), (-12, 6), (-7, 8)], 'dbrown', 'l1'),
    ]
    d['baby_mammoth'] = [
        E(-2, 14, 13, 11, 'brown'), R(-11, 0, -7, 7, 'dbrown', 'l1'), R(-4, 0, 0, 7, 'brown', 'l2'), R(4, 0, 8, 7, 'dbrown', 'l1'),
        E(9, 19, 8, 8, 'brown', 'h'), E(8, 27, 5, 2, 'white', 'h'), E(4, 20, 3, 5, 'chestnut', 'h'),
        P([(14, 20), (20, 16), (20, 6), (16, 6), (16, 14), (12, 16)], 'brown', 'h'), E(18, 5, 3, 2, 'chestnut', 'g'),
        P([(13, 14), (19, 11), (13, 12)], 'white', 'h'), eye(11, 21), E(12, 17, 2, 2, 'sky', 'g'),
    ]
    d['snow_jelly'] = [
        P([(-10, 22), (10, 22), (7, 32), (0, 35), (-7, 32)], 'white'), R(-10, 21, 10, 22, 'pink'), E(0, 27, 3, 3, 'ice', 'g'),
        L(-7, 20, -9, 8, 1, 'white', 'l1'), L(-3, 20, -3, 6, 1, 'white', 'l2'), L(2, 20, 3, 7, 1, 'white', 'l1'), L(7, 20, 9, 9, 1, 'white', 'l2'),
        R(-9, 7, -9, 8, 'pink', 'l1'), R(-3, 5, -3, 6, 'pink', 'l2'), R(3, 6, 3, 7, 'pink', 'l1'), R(9, 8, 9, 9, 'pink', 'l2'),
        P([(-2, 35), (0, 39), (2, 35)], 'ice'),
    ]
    d['volcano_turtle'] = [
        R(-11, 0, -7, 4, 'gray', 'l1'), R(5, 0, 9, 4, 'gray', 'l2'), P([(-14, 4), (14, 4), (5, 22), (-5, 22)], 'maroon'),
        L(-3, 22, -8, 6, 1, 'black'), L(3, 22, 9, 8, 1, 'black'), R(-4, 21, 4, 23, 'dstone'), R(-3, 22, 3, 23, 'lava', 'g'),
        L(0, 24, -2, 30, 1, 'gray'), E(15, 8, 4, 3, 'gray', 'h'), R(16, 9, 17, 9, 'black', 'h'),
    ]
    d['pelican'] = [
        E(-3, 20, 10, 8, 'white'), P([(-10, 24), (-18, 20), (-8, 16)], 'black', 'l1'), R(-4, 6, -3, 13, 'orange', 'l1'), R(1, 6, 2, 13, 'orange', 'l2'),
        L(4, 24, 7, 32, 3, 'white', 'h'), E(8, 34, 4, 4, 'white', 'h'), R(8, 35, 9, 36, 'blue', 'h'), eye(9, 35),
        P([(10, 35), (24, 31), (10, 32)], 'yellow', 'h'), P([(10, 32), (23, 31), (18, 21), (11, 23)], 'orange', 'g'),
    ]
    d['cactus_archer'] = [
        R(-5, 0, 5, 30, 'green'), E(0, 30, 5, 4, 'green'), R(-12, 14, -6, 18, 'green', 'l1'), R(-12, 18, -9, 26, 'green', 'l1'),
        R(6, 12, 12, 16, 'green', 'l2'), R(9, 16, 12, 24, 'green', 'l2'), L(-2, 2, -2, 28, 1, 'dgreen'), L(2, 2, 2, 28, 1, 'dgreen'),
        R(-6, 8, -6, 8, 'white', 'g'), R(6, 20, 6, 20, 'white', 'g'), R(-6, 24, -6, 24, 'white', 'g'), R(6, 6, 6, 6, 'white', 'g'),
        R(-13, 22, -13, 22, 'white', 'g'), R(13, 20, 13, 20, 'white', 'g'),
        E(0, 34, 12, 2, 'sand', 'h'), E(0, 37, 5, 3, 'wheat', 'h'), E(7, 36, 2, 2, 'pink', 'h'),
        eye(0, 26), eye(3, 26), R(1, 22, 2, 23, 'black', 'h'),
    ]
    d['prism_eye'] = [
        P([(0, 36), (12, 23), (0, 10), (-12, 23)], 'sky'), P([(0, 36), (12, 23), (0, 23)], 'ice'),
        E(1, 23, 6, 6, 'white', 'h'), E(3, 23, 3, 3, 'crimson', 'g'), R(4, 23, 4, 24, 'black', 'h'),
        P([(-15, 30), (-13, 34), (-11, 30), (-13, 27)], 'sky', 'l1'), P([(13, 12), (15, 16), (17, 12), (15, 9)], 'sky', 'l2'),
        P([(13, 32), (15, 36), (17, 32), (15, 29)], 'ice', 'l2'), P([(-15, 12), (-13, 16), (-11, 12), (-13, 9)], 'ice', 'l1'),
    ]
    d['spore_cannon'] = [
        P([(-6, 0), (6, 0), (5, 20), (-5, 20)], 'cream'), P([(-5, 20), (5, 20), (15, 36), (-15, 36)], 'orange', 'h'),
        E(0, 35, 13, 3, 'yellow', 'g'), eye(0, 12), eye(4, 12), R(1, 9, 4, 9, 'black'),
        E(-9, 3, 3, 2, 'orange'), R(-9, 0, -9, 2, 'cream'), E(9, 2, 2, 2, 'orange'), R(9, 0, 9, 1, 'cream'),
        R(-1, 24, 1, 30, 'wheat'),
    ]
    return d


def heavy_defs():
    d = {}
    d['windmill_golem'] = [
        R(-14, 0, -5, 16, 'dstone', 'l1'), R(4, 0, 13, 16, 'dstone', 'l2'), E(0, 34, 20, 22, 'stone'), E(-6, 28, 6, 5, 'moss'), E(8, 44, 5, 4, 'moss'),
        E(-17, 34, 5, 5, 'gold', 'g'), E(-17, 34, 2, 2, 'dbrown', 'g'),
        P([(-10, 54), (10, 54), (0, 70)], 'red', 'h'), R(-9, 48, 9, 55, 'cream', 'h'), R(-5, 50, -3, 53, 'yellow', 'g'), R(3, 50, 5, 53, 'yellow', 'g'),
        P([(14, 44), (40, 60), (36, 66), (14, 48)], 'red', 'l1'), L(14, 46, 38, 63, 1, 'white', 'l1'),
        P([(14, 36), (40, 22), (38, 16), (14, 32)], 'cream', 'l2'), L(14, 34, 39, 19, 1, 'red', 'l2'),
        P([(-14, 44), (-36, 62), (-32, 66), (-14, 48)], 'cream', 'l2'), P([(-14, 34), (-36, 20), (-34, 14), (-14, 30)], 'red', 'l1'),
    ]
    d['treant'] = [
        P([(-12, 0), (-6, 14), (-2, 0)], 'dbrown', 'l1'), P([(2, 0), (6, 14), (14, 0)], 'dbrown', 'l2'), P([(-4, 0), (0, 10), (4, 0)], 'brown'),
        P([(-10, 12), (10, 12), (12, 60), (-12, 60)], 'dbrown'), L(-4, 16, -6, 56, 1, 'brown'), L(5, 14, 6, 50, 1, 'brown'),
        E(0, 70, 18, 10, 'green', 'h'), E(-10, 66, 8, 6, 'dgreen', 'h'), E(10, 74, 8, 6, 'lgreen', 'h'),
        E(2, 48, 3, 3, 'black', 'h'), E(9, 48, 2, 3, 'black', 'h'), E(5, 38, 3, 4, 'black', 'h'),
        R(2, 48, 3, 49, 'lgreen', 'g'), R(9, 48, 9, 49, 'lgreen', 'g'), R(5, 37, 6, 39, 'lgreen', 'g'),
        L(11, 50, 30, 36, 4, 'dbrown', 'l1'), L(30, 36, 36, 30, 1, 'brown', 'l1'), L(30, 36, 37, 38, 1, 'brown', 'l1'), L(30, 36, 33, 28, 1, 'brown', 'l1'),
        L(-11, 50, -26, 40, 4, 'dbrown', 'l2'), L(-26, 40, -32, 34, 1, 'brown', 'l2'), E(-10, 60, 4, 2, 'wheat'),
    ]
    d['yeti'] = [
        R(-12, 0, -4, 18, 'white', 'l1'), R(4, 0, 12, 18, 'silver', 'l2'), R(-14, 0, -4, 3, 'sky', 'l1'), R(4, 0, 14, 3, 'sky', 'l2'),
        P([(-12, 16), (12, 16), (24, 58), (-24, 58)], 'white'), E(0, 56, 24, 10, 'white'), E(-14, 64, 8, 3, 'ice'), E(12, 65, 8, 3, 'ice'),
        L(-22, 54, -28, 20, 7, 'white', 'l1'), E(-28, 16, 6, 6, 'sky', 'g'), L(22, 54, 30, 22, 7, 'silver', 'l2'), E(30, 18, 6, 6, 'sky', 'g'),
        E(4, 62, 9, 9, 'white', 'h'), E(6, 60, 6, 5, 'sky', 'h'), eye(4, 62), eye(9, 62), R(4, 57, 10, 57, 'black', 'h'),
        R(4, 58, 4, 60, 'white', 'h'), R(10, 58, 10, 60, 'white', 'h'), P([(0, 70), (1, 75), (3, 70)], 'cream', 'h'), P([(7, 70), (9, 75), (10, 70)], 'cream', 'h'),
    ]
    d['musk_ox'] = [
        P([(-32, 0), (26, 0), (22, 40), (-26, 44)], 'dbrown'), E(-4, 40, 24, 10, 'dbrown'),
        L(-26, 2, -26, 8, 1, 'ice'), L(-18, 1, -18, 9, 1, 'ice'), L(-10, 2, -10, 8, 1, 'ice'), L(-2, 1, -2, 9, 1, 'ice'), L(6, 2, 6, 8, 1, 'ice'), L(14, 1, 14, 9, 1, 'ice'),
        L(-20, 30, -22, 12, 1, 'brown'), L(-6, 34, -8, 14, 1, 'brown'), L(8, 32, 8, 14, 1, 'brown'),
        E(24, 28, 10, 12, 'dbrown', 'h'), P([(22, 40), (34, 36), (36, 22), (30, 24), (28, 32)], 'cream', 'h'),
        P([(28, 44), (40, 40), (42, 14), (32, 12)], 'ice', 'g'), L(32, 40, 38, 18, 1, 'white', 'g'), L(36, 36, 34, 24, 1, 'white', 'g'),
        R(30, 12, 34, 14, 'white', 'h'),
    ]
    d['obsidian_golem'] = [
        R(-14, 0, -4, 16, 'black', 'l1'), R(4, 0, 14, 16, 'black', 'l2'), P([(-18, 14), (18, 14), (26, 60), (-26, 60)], 'black'),
        L(-10, 18, -14, 56, 1, 'lava', 'g'), L(4, 16, 8, 58, 1, 'lava', 'g'), L(-22, 40, 22, 44, 1, 'lava', 'g'),
        P([(-6, 30), (4, 28), (2, 44), (-8, 42)], 'lava', 'g'),
        P([(-26, 60), (-10, 60), (-14, 70)], 'dgray'), P([(10, 60), (26, 60), (16, 70)], 'dgray'),
        E(2, 62, 8, 6, 'black', 'h'), R(0, 62, 8, 63, 'crimson', 'g'),
        L(-24, 54, -32, 24, 8, 'black', 'l1'), E(-33, 16, 9, 9, 'black', 'l1'), R(-36, 14, -30, 15, 'lava', 'g'),
        L(24, 54, 34, 26, 8, 'dgray', 'l2'), E(35, 18, 9, 9, 'black', 'l2'), R(32, 16, 38, 17, 'lava', 'g'),
    ]
    d['turtle_knight'] = [
        R(-10, 0, -3, 10, 'lgreen', 'l1'), R(3, 0, 10, 10, 'lgreen', 'l2'), E(-6, 30, 20, 24, 'dgreen'), E(4, 26, 14, 18, 'cream'),
        P([(-14, 40), (-6, 46), (2, 40), (-6, 34)], 'moss'), P([(-20, 26), (-12, 32), (-4, 26), (-12, 20)], 'moss'), E(-18, 40, 2, 2, 'white'), E(-8, 16, 2, 2, 'white'),
        E(-6, 30, 21, 25, 'teal', 'g'), E(-6, 30, 19, 23, 'dgreen'), E(4, 26, 14, 18, 'cream'),
        P([(-14, 40), (-6, 46), (2, 40), (-6, 34)], 'moss'), P([(-20, 26), (-12, 32), (-4, 26), (-12, 20)], 'moss'),
        E(10, 52, 8, 7, 'lgreen', 'h'), P([(0, 54), (10, 66), (20, 54), (18, 50), (2, 50)], 'sand', 'h'), L(4, 56, 16, 56, 1, 'wheat', 'h'),
        R(12, 51, 13, 52, 'yellow', 'h'), R(16, 51, 17, 52, 'yellow', 'h'),
        L(16, 34, 26, 30, 4, 'lgreen', 'l1'), L(26, 8, 26, 66, 2, 'coral', 'l1'), L(26, 58, 31, 64, 1, 'coral', 'l1'), L(26, 54, 21, 60, 1, 'coral', 'l1'),
    ]
    d['mummy_general'] = [
        R(-10, 0, -3, 24, 'bandage', 'l1'), R(3, 0, 10, 24, 'bandage', 'l2'), P([(-8, 22), (8, 22), (20, 60), (-20, 60)], 'bandage'),
        L(-10, 30, 10, 34, 1, 'sand'), L(-12, 40, 12, 44, 1, 'sand'), L(-16, 52, 16, 54, 1, 'sand'),
        P([(-14, 46), (14, 46), (18, 60), (-18, 60)], 'gold'), R(-6, 50, 6, 56, 'blue'),
        E(2, 68, 8, 8, 'bandage', 'h'), P([(-10, 62), (-6, 78), (10, 78), (14, 62), (10, 62), (8, 72), (-4, 72), (-6, 62)], 'gold', 'h'),
        L(-6, 66, -8, 76, 1, 'blue', 'h'), L(10, 66, 12, 76, 1, 'blue', 'h'), R(5, 68, 7, 69, 'lgreen', 'g'),
        L(-18, 56, -26, 34, 5, 'bandage', 'l1'), L(-26, 34, -34, 22, 1, 'bandage', 'g'), L(-34, 22, -30, 14, 1, 'bandage', 'g'),
        L(18, 56, 26, 36, 5, 'bandage', 'l2'), P([(24, 36), (28, 36), (40, 14), (44, 2), (36, 6), (30, 20)], 'silver', 'l2'), R(23, 34, 30, 37, 'gold', 'l2'),
    ]
    d['crystal_golem'] = [
        P([(-12, 0), (-4, 0), (-6, 20), (-12, 16)], 'dpurple', 'l1'), P([(4, 0), (13, 0), (12, 18), (5, 20)], 'dpurple', 'l2'),
        P([(-16, 16), (14, 16), (20, 44), (6, 60), (-12, 58), (-20, 40)], 'purple'), P([(-8, 20), (8, 20), (10, 40), (-2, 52), (-10, 40)], 'dpurple'),
        E(0, 38, 5, 5, 'pink', 'g'), E(0, 38, 2, 2, 'white', 'g'),
        P([(-4, 58), (0, 76), (4, 58)], 'lilac', 'h'), P([(2, 58), (9, 70), (10, 56)], 'purple', 'h'), P([(-10, 56), (-8, 68), (-3, 58)], 'purple', 'h'),
        P([(16, 50), (30, 46), (40, 20), (34, 6), (24, 10), (20, 30)], 'lilac', 'l1'), P([(28, 40), (36, 22), (32, 10), (26, 14)], 'purple', 'l1'),
        P([(-18, 50), (-24, 46), (-28, 26), (-24, 18), (-20, 28)], 'purple', 'l2'),
    ]
    d['mushroom_giant'] = [
        R(-12, 0, -3, 10, 'cream', 'l1'), R(3, 0, 12, 10, 'cream', 'l2'), P([(-14, 8), (14, 8), (12, 50), (-12, 50)], 'white'),
        L(-12, 34, -22, 22, 6, 'white', 'l1'), L(12, 34, 22, 22, 6, 'cream', 'l2'),
        E(0, 62, 44, 20, 'chestnut', 'h'), R(-44, 46, 44, 60, 'chestnut', 'h'), R(-40, 44, 40, 47, 'wheat', 'g'),
        E(-24, 66, 6, 4, 'cream', 'h'), E(4, 72, 7, 4, 'cream', 'h'), E(26, 62, 5, 4, 'cream', 'h'), E(-6, 56, 4, 3, 'cream', 'h'),
        E(-30, 80, 5, 3, 'moss', 'h'), E(14, 82, 4, 2, 'moss', 'h'), R(-12, 82, -11, 86, 'cream', 'h'), E(-12, 87, 3, 2, 'red', 'h'),
        R(4, 38, 6, 40, 'yellow', 'g'), R(10, 38, 12, 40, 'yellow', 'g'), R(5, 32, 11, 32, 'dbrown'),
    ]
    return d


# ---- 그리기 -----------------------------------------------------------------------------------------------

def color(col, glow, dim):
    r, g, b = C[col] if isinstance(col, str) else col
    if glow:
        r, g, b = [int(v + (w - v) * 0.75) for v, w in zip((r, g, b), GLOW[:3])]
    if dim:
        r, g, b = int(r * 0.72), int(g * 0.72), int(b * 0.78)
    return (r, g, b, 255)


def render(parts, size, glow=False, leg=0, head=(0, 0), dim=False):
    """발 가운데를 (size/2, size-FOOT) 에 두고 부품을 그린다."""
    image = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    ox, oy = size // 2, size - FOOT - 1

    def at(x, y, dx, dy):
        return (ox + x + dx, oy - y - dy)

    for kind, geo, col, tag in parts:
        dx = dy = 0
        if tag == 'l1':
            dx, dy = leg, max(0, leg)
        elif tag == 'l2':
            dx, dy = -leg, max(0, -leg)
        elif tag in ('h', 'g') and head != (0, 0):
            dx, dy = head
        fill = color(col, glow and tag == 'g', dim)
        if kind == 'e':
            cx, cy, rx, ry = geo
            x0, y0 = at(cx - rx, cy + ry, dx, dy)
            x1, y1 = at(cx + rx, cy - ry, dx, dy)
            draw.ellipse((x0, y0, x1, y1), fill=fill)
        elif kind == 'r':
            x0, y0, x1, y1 = geo
            a, b = at(x0, y1, dx, dy), at(x1, y0, dx, dy)
            draw.rectangle((min(a[0], b[0]), min(a[1], b[1]), max(a[0], b[0]), max(a[1], b[1])), fill=fill)
        elif kind == 'p':
            draw.polygon([at(x, y, dx, dy) for x, y in geo], fill=fill)
        else:
            x0, y0, x1, y1, width = geo
            draw.line((at(x0, y0, dx, dy), at(x1, y1, dx, dy)), fill=fill, width=width)
    return image


def shade(image):
    """왼쪽 위에서 오는 빛: 오른쪽 아래 가장자리는 어둡게, 왼쪽 위 가장자리는 밝게."""
    src = image.load()
    out = image.copy()
    dst = out.load()
    w, h = image.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = src[x, y]
            if a == 0:
                continue
            below = y + 2 >= h or x + 1 >= w or src[x + 1, y + 2][3] == 0
            above = y - 2 < 0 or x - 1 < 0 or src[x - 1, y - 2][3] == 0
            if below:
                dst[x, y] = (int(r * 0.7), int(g * 0.7), int(b * 0.78), 255)
            elif above:
                dst[x, y] = (min(255, int(r * 1.12 + 8)), min(255, int(g * 1.12 + 8)), min(255, int(b * 1.1 + 6)), 255)
    return out


def outline(image):
    src = image.load()
    out = image.copy()
    dst = out.load()
    w, h = image.size
    for y in range(h):
        for x in range(w):
            if src[x, y][3] != 0:
                continue
            for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
                if 0 <= nx < w and 0 <= ny < h and src[nx, ny][3] != 0:
                    dst[x, y] = OUTLINE
                    break
    return out


def squash(image, sx, sy, shift=0):
    """발을 기준으로 늘이거나 누른다(도트 유지)."""
    size = image.size[0]
    box = image.getbbox()
    if box is None:
        return image
    part = image.crop(box)
    w = max(1, int(round(part.size[0] * sx)))
    h = max(1, int(round(part.size[1] * sy)))
    part = part.resize((w, h), Image.NEAREST)
    out = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    cx = (box[0] + box[2]) / 2.0
    x = int(round(cx - w / 2.0)) + shift
    y = box[3] - h
    out.paste(part, (max(0, min(size - w, x)), max(0, y)))
    return out


def sheet(parts, size):
    big = size > 56
    step = 2 if big else 1
    lean = 4 if big else 2
    frames = [
        render(parts, size),
        squash(render(parts, size, leg=step), 1.0, 1.0),
        squash(render(parts, size, glow=True, head=(-step, -step)), 1.06, 0.92, -lean),
        squash(render(parts, size, glow=True, leg=-step, head=(step, 0)), 1.12, 0.96, lean * 2),
        squash(render(parts, size, head=(step, -step * 2), dim=False), 1.04, 0.9),
        squash(render(parts, size, head=(step, -step * 2), dim=True), 1.15, 0.6),
    ]
    out = Image.new('RGBA', (size * len(frames), size), (0, 0, 0, 0))
    for i, frame in enumerate(frames):
        out.paste(outline(shade(frame)), (i * size, 0))
    return out


def main():
    target = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(__file__), 'out')
    os.makedirs(target, exist_ok=True)
    groups = [(swarm_defs(), 56), (charger_defs(), 56), (shooter_defs(), 56), (heavy_defs(), 112)]
    count = 0
    for defs, size in groups:
        for slug, parts in defs.items():
            sheet(parts, size).save(os.path.join(target, slug + '.png'))
            count += 1
    print('wrote', count, 'sheets to', target)


if __name__ == '__main__':
    main()
