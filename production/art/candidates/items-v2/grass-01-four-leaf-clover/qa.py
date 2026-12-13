# 아트 QA 비교 이미지: 실제 HUD 핫바 자리 / 밝은 풀밭·그늘 위 1배·2배와 기존 아이콘 / 단색 실루엣.
# 실행(프로젝트 루트에서): python production/art/candidates/items-v2/grass-01-four-leaf-clover/qa.py
import os

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", "..", "..", "..", ".."))
SHOT = os.path.join(ROOT, "production", "evidence", "20261212-hud-icons", "hotbar-32.png")
NEIGHBOR = os.path.join(ROOT, "Assets", "03.Art", "Resources", "Items", "001.png")


def hud_icon(icon, size, shadow):
    # ItemStackHud 와 같게: 32 -> size(ScaleToFit, Point) + 오른쪽 아래 검은 55% 그림자.
    big = icon.resize((size, size), Image.NEAREST)
    out = Image.new("RGBA", (size + shadow, size + shadow), (0, 0, 0, 0))
    alpha = big.getchannel("A").point(lambda a: int(a * 0.55))
    out.paste((0, 0, 0, 255), (shadow, shadow), alpha)
    out.alpha_composite(big, (0, 0))
    return out


def main():
    icon = Image.open(os.path.join(HERE, "clover.png")).convert("RGBA")
    shot = Image.open(SHOT).convert("RGBA")

    # 1) 1080p 실제 핫바: 아이콘 64px(32 x 배율 2), 그림자 3px, 아래 줄 여덟 번째 칸.
    hud = shot.copy()
    hud.alpha_composite(hud_icon(icon, 64, 3), (188 + 7 * 72, 1080 - 32 - 64))
    hud.crop((150, 880, 800, 1080)).save(os.path.join(HERE, "qa-hud-actual.png"))

    # 2) 밝은 풀밭 / 그늘: 1배, 2배, 기존 001 고무 심장 2배.
    old = Image.open(NEIGHBOR).convert("RGBA")
    sheet = Image.new("RGBA", (420, 230), (30, 30, 36, 255))
    for i, box in enumerate([(1500, 300, 1600, 400), (700, 700, 800, 800)]):
        bg = shot.crop(box).resize((200, 100))
        bg.alpha_composite(icon, (10, 34))
        bg.alpha_composite(icon.resize((64, 64), Image.NEAREST), (60, 18))
        bg.alpha_composite(old.resize((64, 64), Image.NEAREST), (130, 18))
        sheet.alpha_composite(bg, (10, 10 + i * 110))

    # 3) 단색 실루엣
    sil = Image.new("RGBA", (32, 32), (235, 235, 235, 255))
    for y in range(32):
        for x in range(32):
            if icon.getpixel((x, y))[3] > 0:
                sil.putpixel((x, y), (20, 20, 20, 255))
    sheet.alpha_composite(sil.resize((180, 180), Image.NEAREST), (225, 25))
    sheet.save(os.path.join(HERE, "qa-sheet.png"))


if __name__ == "__main__":
    main()
