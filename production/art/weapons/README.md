# 부유 무기 게임 그림의 원본

게임의 `Assets/03.Art/Resources/Weapons/<무기>/` 는 여기서만 만든다. `production/art/candidates/` 는 지난 후보의 기록이며 게임 그림에 영향을 주지 않는다.
(예외: 주인공 몸 리그가 플레이어 생성기 `candidates/player-*/gen` 을, 대검이 `candidates/weapon-palette-v1/palette.txt` 를 읽는다.)

| 폴더 | 내용 | 실행 |
|---|---|---|
| `common/` | 주인공 몸 리그(`rig.py`), 아틀라스 배치·저장(`atlas.py`) | — |
| `traveler_sword/` | 여행자의 직검. 무기별 값은 `weapon.py` | `python export_game.py` |
| `sun_greatsword/` | 태양의 대검. 검 그림은 `art/blade.py` → `blade_detail.py` → `blade_base.py` | `python export_game.py` |

확인: 동작을 바꾸지 않는 정리라면 다시 내보낸 뒤 `git status` 에 `Assets` 변경이 없어야 한다.
