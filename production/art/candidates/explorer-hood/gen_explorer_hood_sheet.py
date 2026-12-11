"""Generate the 36x4 (56x56 cell) hooded explorer sprite sheet and motion evidence.

Builds dedicated straight-on Front (South, Row 0) and true Back (North, Row 2)
24x30 base sprites alongside the approved East/West side profiles derived from
`explorer-draped-hood.png`, generates 36 stylized motion frames per direction
(idle, walk, attack, dash, and jump tuck), validates strict alpha/connectivity
invariants on all 144 cells, writes `Assets/03.Art/Player/explorer_hood.png`,
and exports turnaround and motion previews.
"""

from __future__ import annotations

from collections import Counter, deque
from pathlib import Path
from PIL import Image, ImageDraw

REPO_ROOT = Path(__file__).resolve().parents[4]
CANDIDATE_DIR = Path(__file__).resolve().parent
BASE_PATH = CANDIDATE_DIR / "explorer-draped-hood.png"
ASSET_PATH = REPO_ROOT / "Assets" / "03.Art" / "Player" / "explorer_hood.png"
EVIDENCE_DIR = REPO_ROOT / "production" / "evidence" / "explorer-hood-motion"

CELL_28 = 28
CELL_56 = 56
ROWS = 4
COLS = 36

PALETTE_HEX = {
    "0": "#302e38",  # hood outline
    "1": "#52666a",  # hood mid teal
    "2": "#667978",  # hood crown highlight
    "3": "#414f59",  # hood shade teal
    "4": "#39323c",  # hood inner shadow
    "5": "#765951",  # bangs brown
    "6": "#efc3a1",  # skin light
    "7": "#342f37",  # deep collar / eye shadow / heel dark
    "8": "#c59379",  # skin shade
    "9": "#302933",  # cloak / boot outline
    "A": "#564752",  # cloak mid plum
    "B": "#adc2ac",  # mint brooch
    "C": "#71616c",  # cloak light plum
    "D": "#483d4b",  # cloak deep fold shadow
    "E": "#929e92",  # mint lining / cuff
    "F": "#655154",  # boot brown
}
OUTLINE_COLORS = {(0x30, 0x2E, 0x38), (0x30, 0x29, 0x33)}

# Exact PlayerWeaponView hand coordinates (56x56, top-left origin) per facing (S, E, N, W).
ATTACK_HAND_56 = [
    [(45, 31), (48, 25), (39, 41), (26, 42), (36, 43), (43, 37)],
    [(39, 33), (34, 29), (47, 37), (50, 39), (45, 38), (43, 35)],
    [(45, 31), (48, 25), (39, 41), (26, 42), (36, 43), (43, 37)],
    [(16, 33), (22, 29), (9, 37), (6, 39), (11, 38), (13, 35)],
]
REST_HAND_X_56 = [41, 41, 41, 14]
IDLE_HAND_Y_56 = [35, 34, 35, 36]
WALK_HAND_Y_56 = [34, 34, 36, 36, 34, 35, 36, 35]

# Dedicated 24x30 straight-on Front (South, Row 0) base sprite.
FRONT_MAP = [
    "........................",
    "........................",
    "........................",
    "..........0000..........",
    ".......000122100........",
    "......031122221100......",
    ".....03012222221130.....",
    "....0331112222111330....",
    "....0311111111111330....",
    "....0311334444331130....",
    "....0113455555543110....",
    "....0134555555554310....",
    "....0134556556554310....",
    "....0314766666674130....",
    "....0314766666674130....",
    "....0314766866674130....",
    ".....03476666667430.....",
    "....9AAAA77BB77AAAA9....",
    "...9CCAAA77BB77AAACC9...",
    "...9CAAACAA77AACAAAC9...",
    "..9E66AAACADDACAAA66E9..",
    "..9988AAACADDACAAA8899..",
    "...99EEAAAADDAAAAEE99...",
    "....99EEAAADDAAAEE99....",
    ".....99EEEE99EEEE99.....",
    ".......9FFF99FFF9.......",
    "......9FFFF99FFFF9......",
    "......999999999999......",
    "........................",
    "........................",
]

# Dedicated 24x30 true Back (North, Row 2) base sprite.
BACK_MAP = [
    "........................",
    "........................",
    "........................",
    "..........0000..........",
    "........001221000.......",
    "......001122221130......",
    ".....03112222221030.....",
    "....0331112222111330....",
    "....0311111111111330....",
    "....0311111111111330....",
    "....0311111113111330....",
    "....0311111131111330....",
    "....0311111311131330....",
    "....0331113111331330....",
    "....0333111333113330....",
    "....0333311133133330....",
    "....9A033311331330A9....",
    "....9AA0333133330AA9....",
    "...9CCAA00333330AACC9...",
    "...9CCAAAC0000CAAACC9...",
    "..9CCAAAACADDACAAAACC9..",
    "..998AAAACADDACAAAA899..",
    "...99EEAAAADDAAAAEE99...",
    "....99EEAAADDAAAEE99....",
    ".....99EEEE99EEEE99.....",
    ".......9F7F99F7F9.......",
    "......9F77F99F77F9......",
    "......999999999999......",
    "........................",
    "........................",
]


def hex_to_rgba(hex_color: str) -> tuple[int, int, int, int]:
    """Convert #rrggbb to RGBA tuple."""
    val = hex_color.lstrip("#")
    return (int(val[0:2], 16), int(val[2:4], 16), int(val[4:6], 16), 255)


PALETTE_RGBA = {token: hex_to_rgba(hx) for token, hx in PALETTE_HEX.items()}


def image_from_map(rows: list[str]) -> Image.Image:
    """Build a 24x30 RGBA sprite from a validated ASCII map."""
    assert len(rows) == 30, f"Expected 30 rows, got {len(rows)}"
    image = Image.new("RGBA", (24, 30), (0, 0, 0, 0))
    pix = image.load()
    for y, line in enumerate(rows):
        assert len(line) == 24, f"Row {y} expected width 24, got {len(line)}: {line!r}"
        for x, ch in enumerate(line):
            if ch != ".":
                pix[x, y] = PALETTE_RGBA[ch]
    return image


def outer_border_pixels(image: Image.Image) -> set[tuple[int, int]]:
    """Return opaque outline pixels that touch transparency in 4-neighborhood."""
    w, h = image.size
    pix = image.load()
    border: set[tuple[int, int]] = set()
    for y in range(h):
        for x in range(w):
            r, g, b, a = pix[x, y]
            if a == 0 or (r, g, b) not in OUTLINE_COLORS:
                continue
            for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
                if not (0 <= nx < w and 0 <= ny < h) or pix[nx, ny][3] == 0:
                    border.add((x, y))
                    break
    return border


def build_directional_base(src: Image.Image, row: int) -> Image.Image:
    """Create directional base sprite (24x30) for row 0=S, 1=E, 2=N, 3=W."""
    if row == 0:
        return image_from_map(FRONT_MAP)
    if row == 2:
        return image_from_map(BACK_MAP)

    base = src.copy()
    # Fix the 1px hairline gap at (10, 13) in memory without mutating the source file.
    base.putpixel((10, 13), (0x76, 0x59, 0x51, 255))
    border = outer_border_pixels(base)
    draw = ImageDraw.Draw(base)

    for y in range(10, 18):
        for x in range(3, 14):
            if base.getpixel((x, y))[3] and (x, y) not in border:
                draw.point((x, y), fill="#52666a" if x + y < 24 else "#414f59")
    draw.rectangle((16, 13, 18, 14), fill="#efc3a1")
    draw.point((17, 13), fill="#39323c")

    if row == 3:
        base = base.transpose(Image.Transpose.FLIP_LEFT_RIGHT)
    return base


def make_extended_boots(base: Image.Image) -> list[Image.Image]:
    """Crop ONLY boot rows (25..27) and prepend 3px leg-top connector rows."""
    legs: list[Image.Image] = []
    for left, right in ((0, 12), (12, 24)):
        boot = base.crop((left, 25, right, 28))
        top_row = base.crop((left, 25, right, 26))
        ext = Image.new("RGBA", (12, 6), (0, 0, 0, 0))
        for ry in range(3):
            ext.paste(top_row, (0, ry))
        ext.paste(boot, (0, 3))
        legs.append(ext)
    return legs


def motion_params(col: int) -> tuple[int, int, int, int, int]:
    """Return (lean, bob, step, flare, tuck) for sheet column 0..35."""
    if col < 4:
        return 0, (0, 0, 1, 0)[col], 0, int(col == 3), 0
    if col < 12:
        i = col - 4
        return (
            0,
            (0, 1, 0, -1)[i % 4],
            (2, 1, 0, -1, -2, -1, 0, 1)[i],
            (0, 1, 1, 0, 0, -1, -1, 0)[i],
            0,
        )
    if col < 18:
        i = col - 12
        return (
            (-1, -2, 3, 2, 1, 0)[i],
            (1, 2, -1, 0, 1, 0)[i],
            (0, 1, 2, 2, 1, 0)[i],
            (0, -1, 1, 2, 1, 0)[i],
            0,
        )
    if col < 35:
        i = col - 18
        lean = (-1, -1, 0, 1, 2, 2, 3, 3, 3, 2, 2, 3, 2, 1, 0, -1, 0)[i]
        bob = (0, 1, 2, 2, 1, 0, 0, -1, 0, 0, -1, 1, 2, 2, 1, 0, 0)[i]
        flare = min(3, i, 16 - i)
        tuck = 2 if 5 <= i <= 11 else (1 if 1 <= i <= 14 else 0)
        return lean, bob, 0, flare, tuck
    return 0, -1, 1, 2, 2


def hand_coords_28(row: int, col: int) -> tuple[int, int]:
    """Return (hx, hy) in 28x28 space aligned to PlayerWeaponView hand pixels."""
    if 12 <= col < 18:
        hx56, hy56 = ATTACK_HAND_56[row][col - 12]
    else:
        hx56 = REST_HAND_X_56[row]
        if 4 <= col < 12:
            hy56 = WALK_HAND_Y_56[col - 4]
        elif col == 35:
            hy56 = IDLE_HAND_Y_56[3]
        else:
            hy56 = IDLE_HAND_Y_56[col]
    return hx56 // 2, hy56 // 2


def composite_arm_and_hand(frame: Image.Image, row: int, col: int, lean: int, bob: int) -> None:
    """Draw directional sleeve and hand without breaking Front/Back silhouette."""
    hx, hy = hand_coords_28(row, col)
    side = (0, 1, 0, -1)[row]
    draw = ImageDraw.Draw(frame)

    if 12 <= col < 18:
        # North attack frames 2..4 swing behind the character (PlayerWeaponView behind=true).
        behind_body = row == 2 and col in (14, 15, 16)
        shoulder_x = 14 + (-4 if row == 3 else 4) + round(side * lean * 0.35)
        shoulder_y = 16 + bob
        overlay = Image.new("RGBA", frame.size, (0, 0, 0, 0))
        odraw = ImageDraw.Draw(overlay)
        odraw.line([(shoulder_x, shoulder_y), (hx, hy)], fill="#302933", width=5)
        odraw.rectangle((hx - 2, hy - 2, hx + 2, hy + 2), fill="#302933")
        odraw.line([(shoulder_x, shoulder_y), (hx, hy)], fill="#564752", width=3)
        if row == 2:
            odraw.rectangle((hx - 1, hy - 1, hx + 1, hy + 1), fill="#765951")
            odraw.rectangle((hx - 1, hy - 1, hx, hy), fill="#c59379")
        else:
            odraw.rectangle((hx - 1, hy - 1, hx + 1, hy + 1), fill="#765951")
            odraw.rectangle((hx - 1, hy - 1, hx, hy), fill="#efc3a1")

        opix = overlay.load()
        fpix = frame.load()
        for py in range(CELL_28):
            for px in range(CELL_28):
                rgba = opix[px, py]
                if rgba[3] == 0:
                    continue
                if behind_body and fpix[px, py][3] > 0:
                    continue
                if rgba[:3] == (0x30, 0x29, 0x33) and fpix[px, py][3] > 0:
                    continue
                fpix[px, py] = rgba
        return

    if row == 0:
        # Front idle/walk/jump: keep hand inside cuff silhouette while matching bob/walk step.
        cy = 17 + bob
        if hy > 17:
            draw.rectangle((hx, cy, hx + 1, cy), fill="#929e92")
            draw.rectangle((hx, cy + 1, hx + 1, cy + 1), fill="#efc3a1")
        else:
            draw.rectangle((hx, cy, hx + 1, cy), fill="#efc3a1")
            draw.rectangle((hx, cy + 1, hx + 1, cy + 1), fill="#c59379")
        return

    if row == 2:
        # Back idle/walk/jump: keep back cape clean; only show subtle shaded right hand at cape edge.
        draw.rectangle((hx + 1, 18 + bob, hx + 1, 18 + bob), fill="#c59379")
        return

    draw.rectangle((hx - 1, hy - 1, hx + 1, hy + 1), fill="#765951")
    draw.rectangle((hx - 1, hy - 1, hx, hy), fill="#efc3a1")


def fill_enclosed_holes(frame: Image.Image) -> int:
    """Fill any 4-enclosed alpha==0 regions inside opaque silhouette."""
    pix = frame.load()
    empty = {(x, y) for y in range(CELL_28) for x in range(CELL_28) if pix[x, y][3] == 0}
    border = {pt for pt in empty if 0 in pt or (CELL_28 - 1) in pt}
    todo = deque(border)
    while todo:
        x, y = todo.popleft()
        for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
            pt = (nx, ny)
            if pt in empty and pt not in border:
                border.add(pt)
                todo.append(pt)
    holes = empty - border
    filled = len(holes)
    while holes:
        layer: dict[tuple[int, int], tuple[int, int, int, int]] = {}
        for x, y in holes:
            colors = Counter(
                pix[nx, ny]
                for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1))
                if 0 <= nx < CELL_28 and 0 <= ny < CELL_28 and pix[nx, ny][3] > 0
            )
            if colors:
                layer[(x, y)] = colors.most_common(1)[0][0]
        for pt, rgba in layer.items():
            pix[pt] = rgba
        holes -= layer.keys()
    return filled


def render_frame(base: Image.Image, legs: list[Image.Image], row: int, col: int) -> Image.Image:
    """Render one 28x28 frame."""
    frame = Image.new("RGBA", (CELL_28, CELL_28), (0, 0, 0, 0))
    side = (0, 1, 0, -1)[row]
    forward = (1, 0, -1, 0)[row]
    lean, bob, step, flare, tuck = motion_params(col)
    is_dash = 18 <= col < 35

    # 1. Draw boots/legs first (rows 19..24 at idle -> y_bot = 24, 6px margin in 56x56).
    for leg_idx, x_off in enumerate((0, 12)):
        phase = step * (1 if leg_idx else -1)
        if is_dash:
            dx_leg = -side * (2 if 23 <= col <= 29 else 1) if side != 0 else 0
            dy_leg = -tuck
        elif col == 35:
            dx_leg = -side
            dy_leg = -tuck
        elif side == 0:
            dx_leg = 0
            dy_leg = max(-1, min(1, phase))
        else:
            dx_leg = phase
            dy_leg = -(abs(phase) // 2)
        frame.alpha_composite(legs[leg_idx], (2 + x_off + dx_leg, 19 + dy_leg))

    # 2. Draw hood/torso/cloak scanlines over legs, bridging any vertical scanline gap
    #    and keeping the hood crown (v=3) inside y >= 0 when bob/lean shifts upward.
    y_start = max(0, bob + round(forward * lean * (21.0 / 22.0) / 2.0))
    y_end = 21 + bob
    clamp_top = bob + round(forward * lean / 2.0) < 0
    prev_y: int | None = None
    for v in range(3, 25):
        k = (24 - v) / 22.0
        dx = round(side * lean * k)
        if clamp_top:
            y_cur = round(y_start + (y_end - y_start) * ((v - 3) / 21.0))
        else:
            dy = round(forward * lean * k / 2.0)
            y_cur = -3 + v + bob + dy
        width = 24 + (round(flare * (v - 16) / 7.0) if v > 16 else 0)
        x_cur = 2 + dx - (width - 24) // 2
        strip = base.crop((0, v, 24, v + 1)).resize((width, 1), Image.Resampling.NEAREST)
        if prev_y is not None and y_cur > prev_y + 1:
            for yf in range(prev_y + 1, y_cur):
                frame.alpha_composite(strip, (x_cur, yf))
        frame.alpha_composite(strip, (x_cur, y_cur))
        prev_y = y_cur

    # 3. Draw arm & hand for idle/walk/attack/jump tuck.
    if col < 18 or col == 35:
        composite_arm_and_hand(frame, row, col, lean, bob)

    fill_enclosed_holes(frame)
    return frame


def validate_frame(frame: Image.Image, row: int, col: int) -> None:
    """Assert binary alpha, zero holes, single connected component, grounded bounds, no whiskers."""
    pix = frame.load()
    alphas = {pix[x, y][3] for y in range(CELL_28) for x in range(CELL_28)}
    assert alphas == {0, 255}, f"({row},{col}) non-binary alphas: {alphas}"

    opaque = {(x, y) for y in range(CELL_28) for x in range(CELL_28) if pix[x, y][3] > 0}
    assert opaque, f"({row},{col}) empty frame"

    max_y = max(y for _, y in opaque)
    assert max_y <= 25, f"({row},{col}) boot drops too low: max_y={max_y}"

    rem = set(opaque)
    comps = 0
    while rem:
        comps += 1
        stack = [rem.pop()]
        while stack:
            x, y = stack.pop()
            for pt in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
                if pt in rem:
                    rem.remove(pt)
                    stack.append(pt)
    assert comps == 1, f"({row},{col}) disconnected opaque components: {comps}"

    empty = {(x, y) for y in range(CELL_28) for x in range(CELL_28) if pix[x, y][3] == 0}
    border = {pt for pt in empty if 0 in pt or (CELL_28 - 1) in pt}
    todo = deque(border)
    while todo:
        x, y = todo.popleft()
        for pt in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
            if pt in empty and pt not in border:
                border.add(pt)
                todo.append(pt)
    holes = empty - border
    assert not holes, f"({row},{col}) internal transparent holes: {sorted(holes)}"

    visolated = {
        (x, y)
        for x, y in opaque
        if y >= 20
        and not (y > 0 and pix[x, y - 1][3] > 0)
        and not (y < CELL_28 - 1 and pix[x, y + 1][3] > 0)
    }
    horiz_runs = [
        (x, y)
        for x, y in visolated
        if (x - 1, y) in visolated or (x + 1, y) in visolated
    ]
    assert not horiz_runs, f"({row},{col}) stray lower horizontal whisker(s): {sorted(horiz_runs)}"


def save_turnaround_previews(bases: list[Image.Image]) -> None:
    """Save 24x30 Front/Back base files and 10x 4-direction turnaround sheet."""
    front, east, back, west = bases
    front.save(CANDIDATE_DIR / "explorer-hood-front.png")
    front.resize((240, 300), Image.Resampling.NEAREST).save(CANDIDATE_DIR / "explorer-hood-front-x10.png")
    back.save(CANDIDATE_DIR / "explorer-hood-back.png")
    back.resize((240, 300), Image.Resampling.NEAREST).save(CANDIDATE_DIR / "explorer-hood-back-x10.png")

    labels = ["Front (S)", "Right (E)", "Back (N)", "Left (W)"]
    pad_w = 240
    pad_h = 300
    bar = 28
    turnaround = Image.new("RGBA", (pad_w * 4, pad_h + bar), "#abad9e")
    draw = ImageDraw.Draw(turnaround)
    draw.rectangle((0, pad_h, pad_w * 4, pad_h + bar), fill="#33363a")
    for idx, (img, label) in enumerate(zip((front, east, back, west), labels)):
        turnaround.alpha_composite(img.resize((pad_w, pad_h), Image.Resampling.NEAREST), (idx * pad_w, 0))
        draw.text((idx * pad_w + 16, pad_h + 7), label, fill="white")
    turnaround.save(CANDIDATE_DIR / "explorer-4dir-turnaround-x10.png")


def main() -> None:
    src = Image.open(BASE_PATH).convert("RGBA")
    sheet = Image.new("RGBA", (COLS * CELL_56, ROWS * CELL_56), (0, 0, 0, 0))
    bases: list[Image.Image] = []
    south_frames: list[Image.Image] = []
    north_frames: list[Image.Image] = []

    for row in range(ROWS):
        base = build_directional_base(src, row)
        bases.append(base)
        legs = make_extended_boots(base)
        for col in range(COLS):
            f28 = render_frame(base, legs, row, col)
            validate_frame(f28, row, col)
            f56 = f28.resize((CELL_56, CELL_56), Image.Resampling.NEAREST)
            sheet.paste(f56, (col * CELL_56, row * CELL_56))
            if row == 0:
                south_frames.append(f56)
            elif row == 2:
                north_frames.append(f56)

    save_turnaround_previews(bases)

    ASSET_PATH.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(ASSET_PATH)

    EVIDENCE_DIR.mkdir(parents=True, exist_ok=True)
    pose_cols = [0, 5, 7, 13, 14, 25, 31, 35]
    poses = Image.new("RGBA", (len(pose_cols) * CELL_56, ROWS * CELL_56), "#abad9e")
    for r in range(ROWS):
        for i, c in enumerate(pose_cols):
            poses.alpha_composite(
                sheet.crop((c * CELL_56, r * CELL_56, (c + 1) * CELL_56, (r + 1) * CELL_56)),
                (i * CELL_56, r * CELL_56),
            )
    poses.save(EVIDENCE_DIR / "poses.png")
    south_frames[0].save(
        EVIDENCE_DIR / "actions.gif",
        save_all=True,
        append_images=south_frames[1:],
        duration=100,
        loop=0,
        disposal=2,
    )
    north_frames[0].save(
        EVIDENCE_DIR / "back-actions.gif",
        save_all=True,
        append_images=north_frames[1:],
        duration=100,
        loop=0,
        disposal=2,
    )
    print(f"Generated {ASSET_PATH} ({sheet.size[0]}x{sheet.size[1]}), 144/144 frames validated.")


if __name__ == "__main__":
    main()
