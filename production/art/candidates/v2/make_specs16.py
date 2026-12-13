"""specs/의 32px 스펙을 16px 그림체 시험용(specs16/)으로 옮긴다. 플레이어 도트 굵기에 맞추려는 시험(2026-12-12).
실행: python make_specs16.py <이름> [...]"""
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))

# PROVISIONAL(확정 아님): 16px 그림체 시험 문장.
ITEM_STYLE = (
    "16px 탑다운 액션 게임의 누적 아이템 픽셀 아이콘. 16×16 캔버스에 굵은 도트로 그리며, 핫바에 4배(64px)로 놓였을 때 "
    "키 50도트 남짓한 플레이어 캐릭터와 도트 굵기가 같아 보여야 한다. 세부 묘사 대신 큰 실루엣 하나와 식별 특징 하나만 남긴다. "
    "빈틈없이 이어진 1px 외곽선(검정 대신 재질의 가장 어두운 색)으로 모양 전체를 감싼다. 재질마다 그림자·중간색·빛 2~3단, 전체 색은 8색 이하. "
    "빛은 왼쪽 위에서. 1px 단독 점·잡음·디더링 금지, 안티에일리어싱 없음. 광원색을 바탕에 굽지 않는다."
)
WEAPON_STYLE = (
    "16px 탑다운 액션 게임의 무기 픽셀 스프라이트. 16×16 캔버스에 굵은 도트로 그리며, 키 50도트 남짓한 회청색 두건 탐험가가 "
    "한 손에 쥘 크기와 같은 도트 굵기. 세부 묘사 대신 큰 실루엣 하나와 식별 특징 하나만 남기고, 캔버스를 대각선으로 넉넉히 채운다. "
    "빈틈없이 이어진 1px 외곽선(검정 대신 재질의 가장 어두운 색). 재질마다 그림자·중간색·빛 2~3단, 전체 색은 8색 이하. "
    "빛은 왼쪽 위에서. 1px 단독 점·잡음·디더링 금지, 안티에일리어싱 없음."
)

os.makedirs(os.path.join(HERE, "specs16"), exist_ok=True)
for name in sys.argv[1:]:
    with open(os.path.join(HERE, "specs", f"{name}.json"), encoding="utf-8") as f:
        spec = json.load(f)
    spec["size"] = 16
    spec["style"] = WEAPON_STYLE if spec["kind"] == "sprite" else ITEM_STYLE
    with open(os.path.join(HERE, "specs16", f"{name}.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump(spec, f, ensure_ascii=False, indent=1)
    print("wrote", name)
