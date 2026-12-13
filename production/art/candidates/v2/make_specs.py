# 개편 도감(주무기·누적 아이템) 표에서 sprite-gen pixel-draw 스펙 JSON 을 만든다.
# 실행: python make_specs.py <docs/design 폴더> <묶음 이름...>
#   묶음: weapons-common, weapons-<군계>, items-<군계>, items-common
#   군계 이름은 도감의 절 제목 첫 단어(초원, 숲, 설원 ...).
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
SPECS = os.path.join(HERE, "specs")

ITEM_STYLE = (
    "32px 탑다운 액션 게임의 누적 아이템 픽셀 아이콘. 화면 하단 핫바에 2배(64px)로 놓였을 때 풀밭 위에서도 물건 하나가 바로 읽히는 도트 밀도. "
    "한눈에 읽히는 실루엣 하나와 빛나는 부분 하나를 먼저 잡고, 큰 색면을 나눈 뒤 재질마다 그림자·중간색·빛 받는 면 2~3단으로 묶는다. "
    "빛은 왼쪽 위에서. 어두운 색조 외곽선(검정 대신 재질의 가장 어두운 색). 곡선은 선명한 픽셀 계단, 안티에일리어싱 최소. 광원색을 바탕에 굽지 않는다."
)
WEAPON_STYLE = (
    "32px 탑다운 액션 게임의 무기 픽셀 스프라이트. 회청색 두건 탐험가(키 약 32px)가 한 손에 쥘 굵기와 도트 밀도. "
    "흙색·풀색 배경 위에서 윤곽이 읽히도록 큰 색면을 먼저 나누고, 재질마다 그림자·중간색·빛 받는 면 2~3단으로 묶는다. "
    "빛은 왼쪽 위에서. 어두운 색조 외곽선(검정 대신 재질의 가장 어두운 색). 곡선은 선명한 픽셀 계단, 안티에일리어싱 최소."
)
NO_EXTRA = "등급 외곽선·후광·낙하 그림자·캐릭터·손·글자·UI·공격 궤적은 그리지 않는다."


def rows(path, section):
    # section 으로 시작하는 '## ' 절 안의 첫 표 행들(머리 줄 제외)을 칸 목록으로 돌려준다.
    lines = open(path, encoding="utf-8").read().splitlines()
    inside, header, out = False, None, []
    for line in lines:
        if line.startswith("## "):
            if inside:
                break
            inside = line[3:].startswith(section)
            continue
        if not inside or not line.startswith("|"):
            if inside and header and out and not line.startswith("|"):
                break
            continue
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if set("".join(cells)) <= set("-: "):
            continue
        if header is None:
            header = cells
            continue
        out.append(dict(zip(header, cells)))
    return out


def slug(text):
    return re.sub(r"[^0-9A-Za-z가-힣-]+", "-", text).strip("-")


def item_spec(row):
    name, grade = row["이름"], row.get("등급", "")
    subject = "\n".join([
        f"Project CUBE의 누적 아이템 ‘{name}’({row['번호']}, {grade} 등급)을 투명 배경 픽셀 아이콘 한 점으로 그린다.",
        f"외관 — {row['외관']}",
        f"(참고, 그리지 않음) 효과 — {row['효과']}",
        "효과는 물건의 성격을 정하는 참고다. 물건 하나만 그린다.",
        f"캔버스 중앙에 물건 전체와 여백을 담는다. {NO_EXTRA}",
    ])
    return {"subject": subject, "size": 32, "kind": "icon", "style": ITEM_STYLE}


def weapon_spec(row):
    name, grade = row["무기"], row.get("등급", "일반")
    subject = "\n".join([
        f"Project CUBE의 주무기 ‘{name}’({row['번호']}, {grade} 등급, {row['유형']})를 투명 배경 픽셀 스프라이트 한 점으로 그린다.",
        f"형태와 재질 — {row['외관']}",
        "그릴 정지 자세 — 무기 전체를 비스듬히(쥐는 쪽이 왼쪽 아래, 맞히는 쪽이 오른쪽 위) 놓아 쥐는 부분과 맞히는 부분이 함께 보이게 한다.",
        f"(참고, 그리지 않음) 공격 — {row['공격']}",
        "공격은 쥐는 곳과 맞히는 곳을 정지 모습에서 구별하기 위한 참고다. 무기 한 점만 그린다.",
        f"캔버스 중앙에 무기 전체와 여백을 담는다. {NO_EXTRA}",
    ])
    return {"subject": subject, "size": 32, "kind": "sprite", "style": WEAPON_STYLE}


def main():
    docs = sys.argv[1]
    os.makedirs(SPECS, exist_ok=True)
    made = 0
    for group in sys.argv[2:]:
        kind, _, biome = group.partition("-")
        if kind == "weapons":
            section = "공용" if biome == "common" else biome
            table = rows(os.path.join(docs, "주무기-도감-개편.md"), section)
            for row in table:
                if not row.get("번호", "").startswith("W"):
                    continue
                name = f"weapon-{row['번호']}"
                json.dump(weapon_spec(row), open(os.path.join(SPECS, f"{name}.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=1)
                made += 1
        elif kind == "items":
            path = "공용-누적-아이템-도감-개편.md" if biome == "common" else "누적-아이템-도감-개편.md"
            sections = [biome] if biome != "common" else None
            lines = open(os.path.join(docs, path), encoding="utf-8").read().splitlines()
            titles = [l[3:] for l in lines if l.startswith("## ")] if sections is None else sections
            for title in titles:
                for row in rows(os.path.join(docs, path), title):
                    if "외관" not in row or "번호" not in row:
                        continue
                    name = f"item-{slug(row['번호'])}"
                    json.dump(item_spec(row), open(os.path.join(SPECS, f"{name}.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=1)
                    made += 1
    print(f"specs={made}")


if __name__ == "__main__":
    main()
