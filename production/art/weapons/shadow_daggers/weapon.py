# 그림자 쌍단검의 무기별 값. export_game.py 가 exec 로 불러 motion.json 의 'motion' 으로 내보낸다.
# 게임은 이 값을 읽는다(C# 에 같은 값을 두지 않는다). 좌클릭 한 번 = 한 타, 6연 콤보, 길게 눌러 쓰는 특수기는 난도(16연타). PROVISIONAL(확정 아님).
def _hit(frame, start, end, half, damage):
    # frame: 판정하는 프레임. start~end: 시작 자리에서 바라보는 쪽으로 잰 구간(도트), half: 반폭(도트), damage: 피해 배율.
    return dict(frame=frame, start=start, end=end, half=half, damage=damage)

MOTION = dict(
    name='그림자 쌍단검',
    summary='6연 콤보 · 홀드 난도',
    help='좌클릭 6단 콤보 · 길게 눌렀다 떼면 16연 난도',
    sound='Sword',
    pitch=1.3, heft=0.6,
    hitSpark=False,      # 맞은 자리 효과는 따로 추가하기로 했다(디렉터 2026-12-22).
    chargeFrames=4,      # 특수기(난도) 앞부분 = 모으기. 누르는 동안 여기서 멈춘다.
    holdSeconds=0.5,     # PROVISIONAL(확정 아님): 이만큼 누르면 특수기.
    returnFrames=3,      # 클립 끝의 단검 복귀 프레임. 여기부터 다음 타·이동으로 끊을 수 있다.
    dashPixels=0,
    combo=[
        dict(hits=[_hit(1, -10, 90, 50, 0.6)]),     # 1타 올려베기
        dict(hits=[_hit(1, -10, 90, 50, 0.6)]),     # 2타 역베기
        dict(hits=[_hit(1, -10, 100, 54, 0.8)]),    # 3타 교차
        dict(hits=[_hit(1, 0, 130, 28, 0.9)]),      # 4타 전진 찌르기
        dict(hits=[_hit(2, 20, 170, 70, 1.0)]),     # 5타 회전(몸 둘레)
        dict(hits=[_hit(3, 70, 200, 70, 2.0)]),     # 6타 마무리(내리꽂기)
    ],
    # 난도: 모으기 4프레임 뒤 16연타(프레임 4~19) + X 일섬(프레임 21). PROVISIONAL(확정 아님).
    special=dict(hits=[_hit(4 + i, -10, 150, 40, 0.3) for i in range(16)] + [_hit(21, -10, 190, 64, 1.5)]),
)
CLIP_NAMES = ('Idle', 'Attack1', 'Attack2', 'Attack3', 'Attack4', 'Attack5', 'Attack6', 'Special')
