# 검토 시트: 아이템은 실제 핫바 크기(64px)로 풀밭 사진 위에, 무기는 2배로. 이름·번호를 아래에 적는다.
# 실행: python sheet.py <출력 png> <이름 접두어...>
import json
import os
import sys

from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", "..", "..", ".."))
GRASS = os.path.join(ROOT, "production", "evidence", "20261212-hud-icons", "hotbar-32.png")
FONT = "C:/Windows/Fonts/malgun.ttf"


def title(name):
    spec = json.load(open(os.path.join(HERE, "specs", f"{name}.json"), encoding="utf-8"))
    first = spec["subject"].split("\n")[0]
    label = first[first.index("‘") + 1:first.index("’")]
    return f"{name.split('-', 1)[1]} {label}"


def main():
    out, prefixes = sys.argv[1], sys.argv[2:]
    names = sorted(n[:-5] for n in os.listdir(os.path.join(HERE, "specs")) if any(n.startswith(p) for p in prefixes))
    cols, cell = 6, 150
    rows = (len(names) + cols - 1) // cols
    grass = Image.open(GRASS).convert("RGBA").crop((1300, 250, 1900, 650))
    sheet = Image.new("RGBA", (cols * cell, rows * cell), (30, 30, 36, 255))
    font = ImageFont.truetype(FONT, 12)
    draw = ImageDraw.Draw(sheet)
    for i, n in enumerate(names):
        x, y = (i % cols) * cell, (i // cols) * cell
        tile = grass.crop(((i * 37) % 450, (i * 53) % 250, (i * 37) % 450 + cell - 6, (i * 53) % 250 + cell - 30))
        sheet.alpha_composite(tile, (x + 3, y + 3))
        run = os.path.join(HERE, "runs", n)
        frames = [f for f in os.listdir(run) if f.startswith("frame-") and f.endswith(".png")] if os.path.isdir(run) else []
        png = os.path.join(run, frames[0]) if frames else ""
        if png:
            icon = Image.open(png).convert("RGBA").resize((64, 64), Image.NEAREST)
            shadow = Image.new("RGBA", icon.size, (0, 0, 0, 0))
            shadow.paste((0, 0, 0, 140), (0, 0), icon.getchannel("A"))
            sheet.alpha_composite(shadow, (x + 43 + 3, y + 26 + 3))
            sheet.alpha_composite(icon, (x + 43, y + 26))
        else:
            draw.text((x + 40, y + 50), "미생성", fill=(255, 120, 120, 255), font=font)
        draw.text((x + 6, y + cell - 24), title(n), fill=(235, 235, 235, 255), font=font)
    sheet.save(out)


if __name__ == "__main__":
    main()
