#!/usr/bin/env python3
"""Contact sheet of every enhanced prop colour sheet."""
import os, math
from PIL import Image, ImageDraw, ImageFont
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = R + '/Assets/Gfx/Resources/gfx/props'
OUT = R + '/shots/sample/full/props_all.png'
# prefer colour sheets, skip genlamp
names = sorted({f[:-6] for f in os.listdir(SRC) if f.endswith('_c.png') and not f.startswith('genlamp')})
CELL, LABEL, COLS = 192, 18, 10
rows = math.ceil(len(names) / COLS)
W, H = COLS * CELL, rows * (CELL + LABEL)
sheet = Image.new('RGB', (W, H), (18, 16, 20))
draw = ImageDraw.Draw(sheet)
try:
    font = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 11)
except Exception:
    font = ImageFont.load_default()
for i, n in enumerate(names):
    r, c = divmod(i, COLS)
    x, y = c * CELL, r * (CELL + LABEL)
    im = Image.open(f'{SRC}/{n}_c.png').convert('RGBA')
    im.thumbnail((CELL - 8, CELL - 8), Image.LANCZOS)
    bg = Image.new('RGBA', (CELL, CELL), (28, 26, 32, 255))
    # checker
    for yy in range(0, CELL, 8):
        for xx in range(0, CELL, 8):
            if (xx//8 + yy//8) & 1:
                bg.paste((36, 34, 40, 255), (xx, yy, xx+8, yy+8))
    px, py = (CELL - im.size[0]) // 2, (CELL - im.size[1]) // 2
    bg.paste(im, (px, py), im)
    sheet.paste(bg.convert('RGB'), (x, y))
    draw.rectangle([x, y + CELL, x + CELL, y + CELL + LABEL], fill=(18, 16, 20))
    tw = draw.textlength(n, font=font)
    draw.text((x + (CELL - tw) / 2, y + CELL + 3), n, fill=(220, 214, 200), font=font)
os.makedirs(os.path.dirname(OUT), exist_ok=True)
sheet.save(OUT)
print('wrote', OUT, sheet.size, 'n', len(names))
