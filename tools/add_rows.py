"""Add pose rows to the character atlas (0.3.2: permission request, two frames).

Keeps the first --keep rows of the atlas unchanged (default 3: work, raised hand, rest) and appends new rows built from new
4 x 3 sheets, one sheet per four characters in atlas order. From each new sheet the rows named by --rows are taken
(1-based); the other row only helps to measure the desk. Every new cell is moved and scaled the same way as
compose_atlas.py, but the target is the same character's own three existing cells (not the atlas mean): one scale
per character so its tabletop width matches, and per cell the desk center and the leg line match, so the desk does
not move when the pose changes.

  python tools/add_rows.py --atlas assets/characters.png --sheet perm_1.png --sheet perm_2.png \
      --sheet perm_3.png --rows 2,3 --out assets/characters.png --preview test-work/atlas_preview.png
"""
import argparse
import os
import statistics
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from compose_atlas import CELL, desk, split  # noqa: E402

MEASURE = 3  # rows whose desks set each character's target (work, raised hand, rest)


def place(cell, d, s, tcx, tb):
    """Scale a cell by s and move it so its desk center and leg line land on (tcx, tb). Returns (canvas, cut list)."""
    l, r, b = d
    big = cell.resize((max(1, round(cell.size[0] * s)), max(1, round(cell.size[1] * s))), Image.LANCZOS)
    ox, oy = round(tcx - s * (l + r) / 2), round(tb - s * b)
    canvas = Image.new("RGBA", (CELL, CELL), (0, 0, 0, 0))
    # alpha_composite keeps soft edges exact; anything outside the cell is cropped first (and reported below)
    sx, sy = max(0, -ox), max(0, -oy)
    visible = big.crop((sx, sy, min(big.size[0], CELL - ox), min(big.size[1], CELL - oy)))
    if visible.size[0] > 0 and visible.size[1] > 0:
        canvas.alpha_composite(visible, (ox + sx, oy + sy))
    cut = []
    box = big.split()[3].point(lambda v: 255 if v > 40 else 0).getbbox()
    if box:
        L, T, R, B = box[0] + ox, box[1] + oy, box[2] + ox, box[3] + oy
        if L < 0: cut.append("left %d" % -L)
        if T < 0: cut.append("top %d" % -T)
        if R > CELL: cut.append("right %d" % (R - CELL))
        if B > CELL: cut.append("bottom %d" % (B - CELL))
    return canvas, cut


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--atlas", required=True)
    ap.add_argument("--sheet", action="append", default=[], help="4 x 3 sheet for the next four characters, in atlas order")
    ap.add_argument("--rows", default="2,3", help="1-based rows of each sheet to append, in order")
    ap.add_argument("--out", required=True)
    ap.add_argument("--preview")
    ap.add_argument("--keep", type=int, default=3, help="rows of the atlas kept as they are (0.3.6: 5, with the permission rows)")
    a = ap.parse_args()

    atlas = Image.open(a.atlas).convert("RGBA")
    cols = atlas.size[0] // CELL
    if atlas.size[0] != cols * CELL or atlas.size[1] < a.keep * CELL or atlas.size[1] % CELL:
        print("FAIL atlas %dx%d is not a grid of %d px cells" % (atlas.size + (CELL,))); return 1
    take = [int(x) - 1 for x in a.rows.split(",") if x.strip()]
    if len(a.sheet) * 4 != cols:
        print("FAIL %d characters in the atlas need %d sheets, got %d" % (cols, cols // 4, len(a.sheet))); return 1

    base = [[atlas.crop((c * CELL, r * CELL, (c + 1) * CELL, (r + 1) * CELL)) for c in range(cols)] for r in range(MEASURE)]
    target = []  # per character: (tabletop width, desk center, leg line) measured on its existing rows
    for c in range(cols):
        m = [desk(base[r][c]) for r in range(MEASURE)]
        target.append((statistics.mean(d[1] - d[0] for d in m), statistics.mean((d[0] + d[1]) / 2 for d in m),
                       statistics.mean(d[2] for d in m)))
    tb = statistics.mean(t[2] for t in target)
    print("atlas: %d characters, cell %d, desk width %.1f-%.1f, leg line %.1f-%.1f" % (
        cols, CELL, min(t[0] for t in target), max(t[0] for t in target), min(t[2] for t in target), max(t[2] for t in target)))

    out = Image.new("RGBA", (cols * CELL, (a.keep + len(take)) * CELL), (0, 0, 0, 0))
    out.paste(atlas.crop((0, 0, cols * CELL, a.keep * CELL)), (0, 0))
    problems = 0
    for i, path in enumerate(a.sheet):
        cells = split(Image.open(path).convert("RGBA"), 4)
        for c in range(4):
            ds = [desk(cells[r][c]) for r in range(3)]
            if any(d is None for d in ds):
                print("FAIL %s column %d: empty cell" % (path, c + 1)); problems += 1; continue
            tw, tcx, tbc = target[i * 4 + c]
            s = tw / statistics.median(d[1] - d[0] for d in ds)
            for k, r in enumerate(take):
                canvas, cut = place(cells[r][c], ds[r], s, tcx, tbc)
                if cut:
                    problems += 1
                print("%s col %d row %d -> character %d row %d: scale %.3f, %s" % (
                    os.path.basename(path), c + 1, r + 1, i * 4 + c + 1, a.keep + k + 1, s, ("CUT " + ", ".join(cut)) if cut else "ok"))
                out.paste(canvas, ((i * 4 + c) * CELL, (a.keep + k) * CELL))
    out.save(a.out, optimize=True)
    print("wrote %s: %d characters x %d rows, %dx%d" % (a.out, cols, a.keep + len(take), out.size[0], out.size[1]))

    if a.preview:
        half = CELL // 2
        rows = a.keep + len(take)
        pv = Image.new("RGBA", (half * cols, half * rows + 18), (22, 40, 60, 255))
        d = ImageDraw.Draw(pv)
        for c in range(cols):
            for r in range(rows):
                pv.alpha_composite(out.crop((c * CELL, r * CELL, (c + 1) * CELL, (r + 1) * CELL)).resize((half, half), Image.LANCZOS), (c * half, 18 + r * half))
            d.text((c * half + 4, 3), str(c + 1), fill=(230, 240, 250, 255))
        for r in range(rows):
            y = 18 + r * half + round(tb / 2)
            d.line([(0, y), (half * cols, y)], fill=(255, 120, 120, 160))
        pv.save(a.preview)
        print("wrote", a.preview)
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
