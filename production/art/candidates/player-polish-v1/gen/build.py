"""The one command that rebuilds both game sheets: every generator in order, then one finishing pass.

Finish (palette only): the outline facing the top-left light takes the material's dark tone instead of ink,
cloth gets a lit rim there and a shaded edge toward the lower right.
"""
import os
import subprocess
import sys

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.dirname(HERE)
CANDIDATES = os.path.dirname(OUT)
sys.path.insert(0, os.path.join(CANDIDATES, "player-palette-v1", "gen"))
import recolor  # noqa: E402

N = recolor.N
INK = recolor.INK
RGBA = recolor.rgba
CLOTH = [RGBA(c) for c in ("332a45", "4a4f66", "5b5f94", "7d879e")]
LIGHT = [RGBA(c) for c in ("7d879e", "b9c4d4", "f4f1e4")]
SKIN = [RGBA(c) for c in ("b57a4a", "e0a83a", "ffe27a")]
SOFT_EDGE = {**{c: CLOTH[0] for c in CLOTH[:3]}, **{c: CLOTH[1] for c in LIGHT}, **{c: SKIN[0] for c in SKIN}}
CLEAR = (0, 0, 0, 0)
STEPS = (["player-sheet-v5/gen/sheet.py"], ["player-palette-v1/gen/recolor.py"],
         ["player-walk-v2/gen/walk.py", "apply"], ["player-diagonal-v2/gen/diagonal.py"],
         ["player-polish-v1/gen/dash.py"])


def finish(cell):
    src = cell.load()
    out = cell.copy()

    def at(x, y):
        return src[x, y] if 0 <= x < N and 0 <= y < N else CLEAR

    def empty(x, y):
        return not at(x, y)[3]

    def outline_to(x, y, dx, dy):
        """Is the neighbour in that direction the outer outline (ink with nothing behind it)?"""
        return at(x + dx, y + dy) == INK and empty(x + 2 * dx, y + 2 * dy)

    for y in range(N):
        for x in range(N):
            colour = src[x, y]
            if not colour[3]:
                continue
            if colour == INK:
                for dx, dy in ((0, 1), (1, 0)):  # lit side: nothing above or to the left, material inward
                    inward = at(x + dx, y + dy)
                    if empty(x - dx, y - dy) and inward in SOFT_EDGE:
                        out.putpixel((x, y), SOFT_EDGE[inward])
                        break
                continue
            if colour in CLOTH[:3]:
                i = CLOTH.index(colour)
                if outline_to(x, y, 0, -1) or outline_to(x, y, -1, 0):
                    out.putpixel((x, y), CLOTH[i + 1])
                elif i and (outline_to(x, y, 0, 1) or outline_to(x, y, 1, 0)):
                    out.putpixel((x, y), CLOTH[i - 1])
            elif colour == LIGHT[1] and (outline_to(x, y, 0, -1) or outline_to(x, y, -1, 0)):
                out.putpixel((x, y), LIGHT[2])
            elif colour == LIGHT[2] and outline_to(x, y, 0, 1) and outline_to(x, y, 1, 0):
                out.putpixel((x, y), LIGHT[1])
    return out


def main():
    for step in STEPS:
        subprocess.run([sys.executable, os.path.join(CANDIDATES, step[0]), *step[1:]], check=True,
                       stdout=subprocess.DEVNULL)
    allowed = {INK, *CLOTH, *LIGHT, *SKIN}
    sheets = []
    for name in ("player_default.png", "player_default_diagonal.png"):
        path = os.path.join(os.path.dirname(recolor.GAME), name)
        image = Image.open(path).convert("RGBA")
        done = Image.new("RGBA", image.size)
        for y in range(0, image.height, N):
            for x in range(0, image.width, N):
                done.paste(finish(image.crop((x, y, x + N, y + N))), (x, y))
        used = {c for _, c in done.getcolors(4096) if c[3]}
        assert used <= allowed, used - allowed
        done.save(path)
        sheets.append(done)
    previews(*sheets)
    dash_preview(*sheets)


def dash_preview(base, diagonal):
    """One dash at game speed, held a moment at each end."""
    millis = [20] * 5 + [37] * 6 + [20, 20, 20, 20, 30, 30]
    frames = []
    for i in range(17):
        canvas = Image.new("RGBA", (N * 8, N), (74, 90, 46, 255))
        for row in range(4):
            for k, image in enumerate((base, diagonal)):
                canvas.alpha_composite(image.crop(((18 + i) * N, row * N, (19 + i) * N, (row + 1) * N)), ((row * 2 + k) * N, 0))
        frames.append(canvas.resize((canvas.width * 4, N * 4), Image.Resampling.NEAREST))
    frames[0].save(os.path.join(OUT, "dash_slow.gif"), save_all=True, append_images=frames[1:],
                   duration=[m * 5 for m in millis], loop=0)
    strip = Image.new("RGBA", (N * 17, N * 4), (74, 90, 46, 255))
    for row, (image, r) in enumerate(((base, 0), (base, 1), (diagonal, 0), (diagonal, 1))):
        strip.alpha_composite(image.crop((18 * N, r * N, 35 * N, (r + 1) * N)), (0, row * N))
    strip.resize((strip.width * 2, strip.height * 2), Image.Resampling.NEAREST).save(os.path.join(OUT, "dash_frames.png"))


def previews(base, diagonal):
    befores = [Image.open(os.path.join(OUT, n)).convert("RGBA") for n in ("before.png", "before_diagonal.png")]

    def turn(a, b, column):
        cells = []
        for row in range(4):
            for image in (a, b):
                cells.append(image.crop((column * N, row * N, (column + 1) * N, (row + 1) * N)))
        return cells

    def board(rows, scale):
        canvas = Image.new("RGBA", (N * 8, N * len(rows)), (74, 90, 46, 255))
        for j, cells in enumerate(rows):
            for i, cell in enumerate(cells):
                canvas.alpha_composite(cell, (i * N, j * N))
        return canvas.resize((canvas.width * scale, canvas.height * scale), Image.Resampling.NEAREST)

    board([turn(*befores, 0), turn(base, diagonal, 0), turn(*befores, 38), turn(base, diagonal, 38)], 3).save(
        os.path.join(OUT, "compare.png"))  # rows: idle before/after, run before/after
    for name, first, millis in (("walk", 4, 90), ("run", 36, 62)):
        frames = [board([turn(base, diagonal, first + i)], 4) for i in range(8)]
        frames[0].save(os.path.join(OUT, name + ".gif"), save_all=True, append_images=frames[1:], duration=millis, loop=0)


if __name__ == "__main__":
    main()
