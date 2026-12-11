"""explorer_hood.png 의 16색을 무기 원화와 어울리는 채도·명암으로 바꾼다(모양·알파 불변).

gen_explorer_hood_sheet.py 로 시트를 다시 만들었다면 그 뒤에 한 번 실행한다. 이미 바뀐 시트에는 아무 일도 하지 않는다.
사용: python recolor_explorer_hood.py <sheet.png>
"""
import sys

from PIL import Image

# PROVISIONAL(확정 아님): 이전 색 -> 새 색. 화면 후처리(GraytailScreenPost 의 대비·그림자 톤)를 거친 뒤의 색이 목표라,
# 시트만 보면 화면보다 밝고 푸르게 보인다. 후처리 값을 바꾸면 다시 맞춘다.
RECOLOR = {
    "#302e38": "#2e2f3f",  # 두건 윤곽
    "#52666a": "#51868c",  # 두건 중간 청록
    "#667978": "#75adb5",  # 두건 밝은 면
    "#414f59": "#40666d",  # 두건 그늘
    "#39323c": "#352e3d",  # 두건 안쪽
    "#765951": "#945d47",  # 앞머리
    "#efc3a1": "#eec4a2",  # 피부
    "#342f37": "#342b37",  # 깃·눈 그늘
    "#c59379": "#c58a6c",  # 피부 그늘
    "#302933": "#342939",  # 망토 윤곽
    "#564752": "#7f586c",  # 망토 중간
    "#adc2ac": "#a6e0d4",  # 브로치
    "#71616c": "#9c748c",  # 망토 밝은 면
    "#483d4b": "#62455a",  # 망토 주름
    "#929e92": "#94c3be",  # 안감·소매
    "#655154": "#80554c",  # 장화
}


def rgb(value):
    return tuple(int(value[i:i + 2], 16) for i in (1, 3, 5))


def main(path):
    table = {rgb(old): rgb(new) for old, new in RECOLOR.items()}
    image = Image.open(path).convert("RGBA")
    pixels = image.load()
    changed = 0
    for y in range(image.height):
        for x in range(image.width):
            r, g, b, a = pixels[x, y]
            if a and (r, g, b) in table:
                pixels[x, y] = (*table[(r, g, b)], a)
                changed += 1
    if changed:
        image.save(path)
    print(f"changed {changed} pixels")


if __name__ == "__main__":
    main(sys.argv[1])
