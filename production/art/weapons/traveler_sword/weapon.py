# 여행자의 직검의 무기별 값. export_game.py 가 exec 로 불러 motion.json 의 'motion' 으로 내보낸다.
# 게임은 이 값을 읽는다(C# 에 같은 값을 두지 않는다). 새 콤보 무기는 이 파일에 해당하는 것을 새로 쓴다. PROVISIONAL(확정 아님).
def _hit(frame, start, end, half, damage):
    # frame: 판정하는 프레임. start~end: 시작 자리에서 바라보는 쪽으로 잰 구간(도트), half: 반폭(도트), damage: 피해 배율.
    return dict(frame=frame, start=start, end=end, half=half, damage=damage)

_DASH = 220
MOTION = dict(
    name='여행자의 직검',
    summary='3연속 베기 · 길게 눌러 돌진',
    help='X 일섬 (T 해제) · 좌클릭 3단 콤보 · 길게 눌렀다 떼면 돌진',
    sound='Sword',
    pitch=1.14, heft=1.0,
    hitSpark=True,       # 벤 적 자리에 타격 효과(SheetFxView). PROVISIONAL(확정 아님)
    chargeFrames=4,      # 특수기 앞부분. 누르고 있는 동안 여기서 멈춘다.
    returnFrames=8,      # 클립 끝의 검 복귀 프레임. 여기부터 다음 타·이동으로 끊을 수 있다.
    dashPixels=_DASH,
    combo=[
        dict(hits=[_hit(2, -10, 100, 56, 1.0)]),
        dict(hits=[_hit(1, -10, 100, 56, 1.0)]),
        dict(hits=[_hit(1, 0, 160, 26, 1.5), _hit(3, 60, 160, 40, 0.5)]),
    ],
    # 지나가며 베는 첫 타는 게임의 돌진 훑기가 맡는다. 아래는 지나온 길에 뒤늦게 터지는 두 번의 베임이다.
    special=dict(hits=[_hit(6, -10, _DASH + 40, 46, 0.75), _hit(8, -10, _DASH + 40, 46, 0.75)]),
)

def check_motion(clips):
    """판정 프레임이 클립 안에 있는지 확인한다."""
    steps = {f'Attack{i + 1}': s for i, s in enumerate(MOTION['combo'])}
    steps['Special'] = MOTION['special']
    for clip in clips:
        for hit in steps.get(clip['name'], {}).get('hits', []):
            assert 0 <= hit['frame'] < len(clip['frames']), (clip['name'], hit)

def rest_hand(direction):
    """대기 몸의 손 자리(발밑 기준 도트, 위가 +)."""
    _, (hx, hy) = rig.draw(direction, rig.STAND)
    return dict(x=round(hx - CELL / 2), y=round(SHEET_FOOT - hy))
