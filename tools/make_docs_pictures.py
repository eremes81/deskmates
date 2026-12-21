"""Make the README pictures from assets/characters.png.

  docs/characters.png  every character in every pose, one labelled row per pose (labels in Korean, like the app)
  docs/permission.gif  the permission request: the two frames swapped the way the app swaps them (0.54 s)

  python tools/make_docs_pictures.py
"""
import os

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CELL = 362
ROWS = ["작업 중", "완료(손 들기)", "쉬는 중", "권한 요청 ①", "권한 요청 ②", "이야기(왼쪽)", "이야기(오른쪽)"]
BG = (22, 40, 60, 255)


def font(size):
    for name in ("malgun.ttf", "malgunsl.ttf", "arial.ttf"):
        try:
            return ImageFont.truetype(os.path.join(os.environ.get("WINDIR", "C:/Windows"), "Fonts", name), size)
        except OSError:
            continue
    return ImageFont.load_default()


def main():
    atlas = Image.open(os.path.join(ROOT, "assets", "characters.png")).convert("RGBA")
    cols, rows = atlas.size[0] // CELL, atlas.size[1] // CELL
    assert rows == len(ROWS), "atlas has %d rows, labels are for %d" % (rows, len(ROWS))
    side, label = 149, 108  # same scale and label column as the 0.3 picture (1896 wide)
    sheet = Image.new("RGBA", (label + side * cols, side * rows), BG)
    d = ImageDraw.Draw(sheet)
    f = font(14)
    for r in range(rows):
        d.text((10, r * side + side // 2), ROWS[r], fill=(235, 242, 247, 255), font=f, anchor="lm")
        for c in range(cols):
            cell = atlas.crop((c * CELL, r * CELL, (c + 1) * CELL, (r + 1) * CELL)).resize((side, side), Image.LANCZOS)
            sheet.alpha_composite(cell, (label + c * side, r * side))
    sheet.convert("RGB").save(os.path.join(ROOT, "docs", "characters.png"), optimize=True)
    print("wrote docs/characters.png", sheet.size)

    # GIF: six characters (two from each group of four), both permission frames, neighbours out of step as in the app.
    pick = [1, 3, 4, 7, 8, 10]
    gs = 150
    frames = []
    for k in range(2):
        im = Image.new("RGBA", (gs * len(pick), gs), BG)
        for i, c in enumerate(pick):
            r = 3 + (k + c) % 2  # RowFor: (frame/6 + identity) % 2
            im.alpha_composite(atlas.crop((c * CELL, r * CELL, (c + 1) * CELL, (r + 1) * CELL)).resize((gs, gs), Image.LANCZOS), (i * gs, 0))
        frames.append(im.convert("RGB").quantize(colors=255, method=Image.MEDIANCUT, dither=Image.FLOYDSTEINBERG))
    frames[0].save(os.path.join(ROOT, "docs", "permission.gif"), save_all=True, append_images=frames[1:], duration=540, loop=0, optimize=True)
    print("wrote docs/permission.gif", frames[0].size)


if __name__ == "__main__":
    main()
