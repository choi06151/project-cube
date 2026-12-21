# 일섬의 몸동작: 플레이어 생성기의 리그(관절 다리·몸 기울임·망토)로 웅크리고 내딛는다.
# 팔은 휘두르지 않고 망토 안에 둔다. 검은 염력줄(IlseomAuraView)이 잇는다. 직검·대검의 export_game.py 가 불러 쓴다. PROVISIONAL(확정 아님).
import math, os, sys
from PIL import Image, ImageDraw
C_DIR = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'candidates'))
for _f in ('player-walk-v2', 'player-diagonal-v2', 'player-polish-v1', 'player-palette-v1', 'player-sheet-v5'):
    sys.path.insert(0, os.path.join(C_DIR, _f, 'gen'))
import build, dash, diagonal, walk  # noqa: E402
from walk import HIP, MIRROR, N, sheet  # noqa: E402

K = dash.key
CROUCH = K(-8, 4, -6, (6, 0), (-6, 0), 0, 1)
DEEP = K(-11, 6, -10, (8, 0), (-7, 0), 0, 2)
LEAP = K(9, 1, 12, (6, 3), (-6, 2))
STEP = K(13, 4, 14, (10, 0), (-9, 0), 0, 1)     # 발을 딛고 내딛으며 벤다
LAND = K(8, 4, 8, (9, 0), (-8, 0), 0, 1)
RISE = K(3, 2, 2, (5, 0), (-5, 0))
STAND = K(0, 0, 0, (3, 0), (-2, 0))

# 동작별 (자세, 뛰어오른 높이). 순서·개수는 export 가 자르는 프레임과 같아야 한다.
# 디렉터 피드백 "방정맞다": 1·2타는 뛰지 않고 내딛고, 3타만 한 번 낮게 뜨며, 돌진은 일정한 높이로 미끄러진다.
MOVES = {
    'Attack1': [(CROUCH, 0), (CROUCH, 0), (STEP, 0), (STEP, 0), (LAND, 0), (LAND, 0), (RISE, 0), (STAND, 0)],
    'Attack2': [(CROUCH, 0), (STEP, 0), (STEP, 0), (LAND, 0), (LAND, 0), (RISE, 0), (STAND, 0)],
    'Attack3': [(DEEP, 0), (LEAP, 5), (LEAP, 7), (LEAP, 3), (LAND, 0), (LAND, 0), (LAND, 0), (LAND, 0), (RISE, 0), (STAND, 0)],
    'Special': [(CROUCH, 0), (DEEP, 0), (DEEP, 0), (DEEP, 0)] + [(LEAP, 3)] * 6 + [(LEAP, 1), (LAND, 0), (RISE, 0), (STAND, 0)],
}

_views = sheet.cut()
_width = max(x for x, _ in _views['left'])
_flipped = {(_width - x, y): c for (x, y), c in _views['left'].items()}


def _side(view):
    return walk.split(view, True)


def _facing(view):
    return walk.split(view, False)


def _slanted(view):
    pixels, middle = view
    return diagonal.split(pixels, middle), middle


# 방향 → (부품, 그리는 법, 인자, 어깨, 좌우 반전)
_E = _side(_views['right'])
_W = _side(_flipped)
_SE = _slanted(diagonal.front_three_quarter(_views))
_NE = _slanted(diagonal.back_three_quarter(_views))
RIG = {
    'S': (_facing(_views['front']), 'facing', 1, (39, 29), False),
    'N': (_facing(_views['back']), 'facing', -1, (39, 29), False),
    'E': (_E, 'profile', 0.0, (31, 29), False),
    'W': (_W, 'profile', 0.0, (31, 29), True),
    'SE': (_SE, 'profile', 0.3, (39, 29), False),
    'NE': (_NE, 'profile', -0.3, (39, 29), False),
    'NW': (_NE, 'profile', -0.3, (39, 29), True),
    'SW': (_SE, 'profile', 0.3, (39, 29), True),
}


AIM = {'E': 0, 'NE': 45, 'N': 90, 'NW': 135, 'W': 180, 'SW': 225, 'S': 270, 'SE': 315}


# 그림에서 손이 있는 자리(66칸, 반전 전). IlseomView.RestHand 와 맞춘다.
# sheet.py 가 찍은 손 픽셀의 가운데다. 밖으로 뻗은 흰 끝은 망토 자락이지 손이 아니다.
HANDS = {'S': (28, 43), 'N': (19, 47), 'E': (35, 43), 'W': (34, 43), 'SE': (28, 43), 'NE': (44, 47), 'NW': (44, 47), 'SW': (28, 43)}


def draw(direction, pose):
    """반환: (66칸 몸 그림, 염력줄이 나오는 손). 팔은 망토 안에 둔다(디렉터 결정 2026-12-21)."""
    (parts, middle), kind, arg, shoulder, mirrored = RIG[direction]
    body = (dash.facing(parts, middle, pose, arg) if kind == 'facing' else dash.profile(parts, middle, pose, arg))
    lean = 0.0 if kind == 'facing' else math.tan(math.radians(pose['lean']))
    cell = build.finish(dash.paint(body))
    if mirrored:
        cell = cell.transpose(MIRROR)
    x, y = HANDS[direction]
    if mirrored:
        x = N - 1 - x
    x += (HIP - y) * lean * (-1 if mirrored else 1)
    return cell, (x, y + pose['crouch'])
