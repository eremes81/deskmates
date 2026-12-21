"""Append new characters (columns) to the character atlas (0.3.7: eight more girls, 12 -> 20).

Each --group is one 4 x 3 base sheet for four new characters (rows: work, raised hand, rest), followed by the extra
sheets that hold the same four characters' other poses (0.3.7: permission request, then chatting). From each extra
sheet rows 2 and 3 are taken; its row 1 (work) only helps to measure the desk. So a 7-row atlas needs a base sheet
plus two extra sheets per group.

Placement works like compose_atlas.py and add_rows.py: a new character gets one scale so its tabletop width matches
the atlas mean, and every base cell is moved so its desk center and leg line land on the atlas mean. The extra poses
are then matched to that character's own three placed cells, so the desk never moves when the pose changes.
The existing columns are copied unchanged (and checked byte for byte).

  python -I tools/add_characters.py --atlas assets/characters.png \
      --group girls_A.png perm_A.png talk_A.png --group girls_B.png perm_B.png talk_B.png \
      --out assets/characters.png --preview test-work/atlas_preview.png

With --partial the extra sheets may be left out: the new columns then have only their first three rows (used to make
the reference picture for the extra poses). The result is not a finished atlas.
"""
import argparse
import os
import statistics
import sys

from PIL import Image, ImageChops, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from compose_atlas import CELL, desk, split  # noqa: E402
from add_rows import place  # noqa: E402

BASE_ROWS = 3  # work, raised hand, rest
TAKE = (1, 2)  # 0-based rows taken from each extra sheet


def cell_of(im, c, r):
    return im.crop((c * CELL, r * CELL, (c + 1) * CELL, (r + 1) * CELL))


def touches_bottom(cell):
    box = cell.split()[3].point(lambda v: 255 if v > 40 else 0).getbbox()
    return bool(box) and box[3] >= cell.size[1] - 1


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--atlas", required=True)
    ap.add_argument("--group", nargs="+", action="append", default=[], metavar="SHEET",
                    help="base 4 x 3 sheet, then its extra pose sheets in atlas row order")
    ap.add_argument("--out", required=True)
    ap.add_argument("--preview")
    ap.add_argument("--partial", action="store_true", help="allow groups without their extra sheets")
    a = ap.parse_args()

    atlas = Image.open(a.atlas).convert("RGBA")
    cols, rows = atlas.size[0] // CELL, atlas.size[1] // CELL
    if atlas.size != (cols * CELL, rows * CELL) or rows < BASE_ROWS:
        print("FAIL atlas %dx%d is not a grid of %d px cells" % (atlas.size + (CELL,))); return 1
    extra_rows = rows - BASE_ROWS
    for g in a.group:
        have = (len(g) - 1) * len(TAKE)
        if have != extra_rows and not (a.partial and len(g) == 1):
            print("FAIL group %s gives %d extra rows, the atlas has %d" % (os.path.basename(g[0]), have, extra_rows)); return 1

    m = [desk(cell_of(atlas, c, r)) for c in range(cols) for r in range(BASE_ROWS)]
    tw = statistics.mean(d[1] - d[0] for d in m)
    tcx = statistics.mean((d[0] + d[1]) / 2 for d in m)
    tb = statistics.mean(d[2] for d in m)
    print("atlas: %d characters x %d rows, mean desk width %.1f center %.1f leg line %.1f" % (cols, rows, tw, tcx, tb))

    total = cols + 4 * len(a.group)
    out = Image.new("RGBA", (total * CELL, rows * CELL), (0, 0, 0, 0))
    out.paste(atlas, (0, 0))
    problems = 0

    def report(name, c, r, target, s, cut):
        nonlocal problems
        if cut:
            problems += 1
        print("%s col %d row %d -> character %d row %d: scale %.3f, %s" % (
            name, c + 1, r + 1, target[0] + 1, target[1] + 1, s, ("CUT " + ", ".join(cut)) if cut else "ok"))

    for gi, group in enumerate(a.group):
        first = cols + gi * 4
        base = split(Image.open(group[0]).convert("RGBA"), 4)
        extras = [split(Image.open(p).convert("RGBA"), 4) for p in group[1:]]
        for c in range(4):
            ch = first + c
            ds = [desk(base[r][c]) for r in range(BASE_ROWS)]
            if any(d is None for d in ds):
                print("FAIL %s column %d: empty cell" % (group[0], c + 1)); problems += 1; continue
            for r in range(BASE_ROWS):
                if touches_bottom(base[r][c]):
                    print("WARN %s col %d row %d touches the cell bottom: the desk measurement may include a neighbour" % (
                        os.path.basename(group[0]), c + 1, r + 1))
            s = tw / statistics.median(d[1] - d[0] for d in ds)
            placed = []
            for r in range(BASE_ROWS):
                canvas, cut = place(base[r][c], ds[r], s, tcx, tb)
                report(os.path.basename(group[0]), c, r, (ch, r), s, cut)
                out.paste(canvas, (ch * CELL, r * CELL))
                placed.append(canvas)
            # the extra poses follow this character's own placed desk
            pm = [desk(p) for p in placed]
            ctw = statistics.mean(d[1] - d[0] for d in pm)
            ccx = statistics.mean((d[0] + d[1]) / 2 for d in pm)
            cb = statistics.mean(d[2] for d in pm)
            for e, sheet in enumerate(extras):
                es = [desk(sheet[r][c]) for r in range(3)]
                if any(d is None for d in es):
                    print("FAIL %s column %d: empty cell" % (group[1 + e], c + 1)); problems += 1; continue
                se = ctw / statistics.median(d[1] - d[0] for d in es)
                for k, r in enumerate(TAKE):
                    canvas, cut = place(sheet[r][c], es[r], se, ccx, cb)
                    report(os.path.basename(group[1 + e]), c, r, (ch, BASE_ROWS + e * len(TAKE) + k), se, cut)
                    out.paste(canvas, (ch * CELL, (BASE_ROWS + e * len(TAKE) + k) * CELL))

    kept = out.crop((0, 0, cols * CELL, rows * CELL))
    if ImageChops.difference(kept, atlas).getbbox() is not None:
        print("FAIL the existing %d characters changed" % cols); problems += 1
    else:
        print("existing %d characters unchanged" % cols)
    out.save(a.out, optimize=True)
    print("wrote %s: %d characters x %d rows, %dx%d%s" % (a.out, total, rows, out.size[0], out.size[1], " (partial)" if a.partial else ""))

    if a.preview:
        half = CELL // 2
        pv = Image.new("RGBA", (half * total, half * rows + 18), (22, 40, 60, 255))
        d = ImageDraw.Draw(pv)
        for c in range(total):
            for r in range(rows):
                pv.alpha_composite(cell_of(out, c, r).resize((half, half), Image.LANCZOS), (c * half, 18 + r * half))
            d.text((c * half + 4, 3), str(c + 1), fill=(230, 240, 250, 255))
        for r in range(rows):
            y = 18 + r * half + round(tb / 2)
            d.line([(0, y), (half * total, y)], fill=(255, 120, 120, 160))
        pv.save(a.preview)
        print("wrote", a.preview)
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
