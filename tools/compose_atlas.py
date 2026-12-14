"""Join the base sheet (4 characters) and new 4 x 3 sheets into one atlas of N columns x 3 rows.

Rows = work, raised hand, rest. Every new cell is scaled and moved so its desk matches the base sheet:
same tabletop width (one scale per character, so size never changes between poses), same desk center
and the same leg line (per cell, so the desk does not jump when the pose changes). Base cells are copied unchanged.

  python tools/compose_atlas.py --base assets/characters_base4.png --add new_sheet_A.png \
      --add new_sheet_B.png --out assets/characters.png --preview test-work/atlas_preview.png
"""
import argparse
import statistics
import sys

from PIL import Image, ImageDraw

CELL = 362
ROWS = 3


def split(im, cols):
    W, H = im.size
    cw, ch = W / cols, H / ROWS
    return [[im.crop((round(c * cw), round(r * ch), round((c + 1) * cw), round((r + 1) * ch))) for c in range(cols)] for r in range(ROWS)]


def desk(cell):
    """(left, right, bottom) of the desk legs: outer span of the opaque pixels in the lowest 3% of the content.
    Only the two desk feet reach that low, so long hair or a raised arm cannot widen the measurement."""
    a = cell.split()[3].point(lambda v: 255 if v > 40 else 0)
    bb = a.getbbox()
    if not bb:
        return None
    bottom = bb[3]
    band = a.crop((0, max(0, bottom - max(4, round(0.03 * cell.size[1]))), cell.size[0], bottom)).getbbox()
    return band[0], band[2], bottom


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--base", required=True)
    ap.add_argument("--add", action="append", default=[])
    ap.add_argument("--out", required=True)
    ap.add_argument("--preview")
    a = ap.parse_args()

    base = Image.open(a.base).convert("RGBA")
    base_cells = split(base, 4)
    m = [desk(base_cells[r][c]) for r in range(ROWS) for c in range(4)]
    tw = statistics.mean(d[1] - d[0] for d in m)
    tcx = statistics.mean((d[0] + d[1]) / 2 for d in m)
    tb = statistics.mean(d[2] for d in m)
    print("base desk: width %.1f center %.1f bottom %.1f (cell %d)" % (tw, tcx, tb, CELL))

    columns = [[base_cells[r][c] for r in range(ROWS)] for c in range(4)]
    problems = 0
    for path in a.add:
        sheet = Image.open(path).convert("RGBA")
        cells = split(sheet, 4)
        for c in range(4):
            ds = [desk(cells[r][c]) for r in range(ROWS)]
            if any(d is None for d in ds):
                print("FAIL %s column %d: empty cell" % (path, c + 1)); problems += 1; continue
            s = tw / statistics.median(d[1] - d[0] for d in ds)
            col = []
            for r in range(ROWS):
                cell, (l, rr, b) = cells[r][c], ds[r]
                big = cell.resize((max(1, round(cell.size[0] * s)), max(1, round(cell.size[1] * s))), Image.LANCZOS)
                ox, oy = round(tcx - s * (l + rr) / 2), round(tb - s * b)
                canvas = Image.new("RGBA", (CELL, CELL), (0, 0, 0, 0))
                canvas.alpha_composite(big, (ox, oy)) if ox >= 0 and oy >= 0 else canvas.paste(big, (ox, oy), big)
                lost = big.split()[3].point(lambda v: 255 if v > 40 else 0).getbbox()
                cut = []
                if lost:
                    L, T, R, B = lost[0] + ox, lost[1] + oy, lost[2] + ox, lost[3] + oy
                    if L < 0: cut.append("left %d" % -L)
                    if T < 0: cut.append("top %d" % -T)
                    if R > CELL: cut.append("right %d" % (R - CELL))
                    if B > CELL: cut.append("bottom %d" % (B - CELL))
                note = ("CUT " + ", ".join(cut)) if cut else "ok"
                if cut:
                    problems += 1
                print("%s col %d row %d: scale %.3f desk width %d -> %.0f, %s" % (path.split("/")[-3] if "/out/" in path else path, c + 1, r + 1, s, rr - l, tw, note))
                col.append(canvas)
            columns.append(col)

    n = len(columns)
    atlas = Image.new("RGBA", (CELL * n, CELL * ROWS), (0, 0, 0, 0))
    for c, col in enumerate(columns):
        for r, cell in enumerate(col):
            atlas.paste(cell, (c * CELL, r * CELL))
    atlas.save(a.out, optimize=True)
    print("wrote %s: %d characters, %dx%d" % (a.out, n, atlas.size[0], atlas.size[1]))

    if a.preview:
        half = CELL // 2
        pv = Image.new("RGBA", (half * n, half * ROWS + 18), (22, 40, 60, 255))
        d = ImageDraw.Draw(pv)
        for c in range(n):
            for r in range(ROWS):
                pv.alpha_composite(atlas.crop((c * CELL, r * CELL, (c + 1) * CELL, (r + 1) * CELL)).resize((half, half), Image.LANCZOS), (c * half, 18 + r * half))
            d.text((c * half + 4, 3), str(c + 1), fill=(230, 240, 250, 255))
        for r in range(ROWS):
            y = 18 + r * half + round(tb / 2)
            d.line([(0, y), (half * n, y)], fill=(255, 120, 120, 160))
        pv.save(a.preview)
        print("wrote", a.preview)
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
