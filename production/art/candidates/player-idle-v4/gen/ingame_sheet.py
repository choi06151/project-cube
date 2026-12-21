"""Builds 35x4 (56px) sheets for the in-game F2 comparison. Idle only; other columns hold idle frame 0."""
import os, uuid
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.dirname(HERE)
ROOT = os.path.abspath(os.path.join(SRC, "..", "..", "..", ".."))
DEST = os.path.join(ROOT, "Assets", "03.Art", "Candidates", "player-idle-v4")
META = os.path.join(ROOT, "Assets", "03.Art", "Player", "AshenCandidate", "ashen_idle_sheet.png.meta")
N, COLS, FEET_LINE = 56, 35, 50  # game pivot is 6px above the frame bottom

os.makedirs(DEST, exist_ok=True)
for name in "AB":
    src = Image.open(os.path.join(SRC, f"body-{name}-sheet.png")).convert("RGBA")
    frames = [src.crop((i * N, 0, (i + 1) * N, N)) for i in (0, 2, 4, 5)]  # no blink frame: the game loops 4 frames
    dy = FEET_LINE - frames[0].getbbox()[3]
    sheet = Image.new("RGBA", (N * COLS, N * 4), (0, 0, 0, 0))
    for row in range(4):  # south, east, north, west; art faces right
        for col in range(COLS):
            frame = frames[col if col < 4 else 0]
            if row >= 2:
                frame = frame.transpose(Image.FLIP_LEFT_RIGHT)
            moved = Image.new("RGBA", (N, N), (0, 0, 0, 0))
            moved.paste(frame, (0, dy))
            sheet.paste(moved, (col * N, row * N))
    path = os.path.join(DEST, f"idle_{name}_sheet.png")
    sheet.save(path)
    if not os.path.exists(path + ".meta"):
        meta = open(META, encoding="utf-8").read().replace("0f4c662c0cbdf0c11828e10b0ad2f363", uuid.uuid4().hex)
        open(path + ".meta", "w", encoding="utf-8", newline="\n").write(meta)
    print(name, "dy", dy)
