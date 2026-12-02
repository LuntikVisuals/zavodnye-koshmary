#!/usr/bin/env python3
"""In-game-zoom contact sheets for attack/kill/hurt readability.
Uses enhanced engine sheets when present, else raw frames.
Writes shots/sample/full/atk_zoom/<id>.png and atk_zoom_all.png / hurt_zoom_all.png
usage: contact_zoom.py [id,id,...]
"""
import os, sys, json, glob
from PIL import Image, ImageDraw, ImageFont

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = os.path.join(R, 'Assets/Gfx/Resources/gfx/chars')
RAW = os.path.join(R, 'art/chars/raw')
OUT = os.path.join(R, 'shots/sample/full/atk_zoom')
os.makedirs(OUT, exist_ok=True)
try:
    FONT = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 22)
    FONT2 = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 16)
except Exception:
    FONT = FONT2 = ImageFont.load_default()

# ~2x typical in-game on-screen size (~110-140 px for a killer)
CELL = 256
want = sys.argv[1].split(',') if len(sys.argv) > 1 else None
meta = json.load(open(os.path.join(RAW, 'frames.json')))

def cell_from_sheet(cid, name):
    jp = os.path.join(SRC, cid + '.json')
    cp = os.path.join(SRC, cid + '_c.png')
    if not (os.path.exists(jp) and os.path.exists(cp)):
        return None
    m = json.load(open(jp))
    fr = m.get('frames', {})
    if name not in fr:
        return None
    im = Image.open(cp).convert('RGBA')
    cols, sz = m['cols'], im.width // m['cols']
    i = fr[name]
    y, x = divmod(i, cols)
    return im.crop((x * sz, y * sz, (x + 1) * sz, (y + 1) * sz))

def frame(cid, name):
    im = cell_from_sheet(cid, name)
    if im is None:
        p = os.path.join(RAW, cid, name + '.png')
        if os.path.exists(p):
            im = Image.open(p).convert('RGBA')
    return im

def fit(im, w, h):
    if im is None:
        return Image.new('RGBA', (w, h), (28, 28, 32, 255))
    bb = im.getbbox()
    if bb:
        pad = max(8, int(0.08 * max(im.size)))
        bb = (max(0, bb[0] - pad), max(0, bb[1] - pad), min(im.width, bb[2] + pad), min(im.height, bb[3] + pad))
        im = im.crop(bb)
    im.thumbnail((w, h), Image.Resampling.LANCZOS)
    bg = Image.new('RGBA', (w, h), (28, 28, 32, 255))
    bg.alpha_composite(im, ((w - im.width) // 2, (h - im.height) // 2))
    return bg

def strip(cid, keys, labels):
    row = Image.new('RGB', (CELL * len(keys) + 16, CELL + 44), (12, 12, 14))
    d = ImageDraw.Draw(row)
    d.text((8, 6), cid, font=FONT, fill=(255, 220, 90))
    for i, (k, lab) in enumerate(zip(keys, labels)):
        d.text((16 + i * CELL, 28), lab, font=FONT2, fill=(180, 180, 180))
        tile = fit(frame(cid, k), CELL - 8, CELL - 16)
        row.paste(tile.convert('RGB'), (8 + i * CELL, 44))
    return row

killers = [c for c, m in meta.items() if m.get('kind') == 'k' and '__' not in c]
survs = [c for c, m in meta.items() if m.get('kind') == 's' and '__' not in c]
if want:
    killers = [c for c in killers if c in want]
    survs = [c for c in survs if c in want]

kkeys = ['idle_0', 'attack_0', 'attack_2', 'attack_3', 'attack_5', 'kill_3']
klab = ['idle', 'wind-up', 'swing', 'contact', 'recoil', 'kill']
skeys = ['idle_0', 'hurt_0', 'downed_0']
slab = ['idle', 'hurt', 'downed']

krows = []
for cid in killers:
    row = strip(cid, kkeys, klab)
    row.save(os.path.join(OUT, cid + '.png'))
    krows.append(row)
    print('k', cid)
srows = []
for cid in survs:
    row = strip(cid, skeys, slab)
    row.save(os.path.join(OUT, cid + '.png'))
    srows.append(row)
    print('s', cid)

def stack(rows, path):
    if not rows:
        return
    W, H = rows[0].size
    im = Image.new('RGB', (W, H * len(rows)), (12, 12, 14))
    for i, r in enumerate(rows):
        im.paste(r, (0, i * H))
    im.save(path)
    print('wrote', path, im.size, len(rows))

stack(krows, os.path.join(OUT, '..', 'atk_zoom_all.png'))
stack(srows, os.path.join(OUT, '..', 'hurt_zoom_all.png'))
# also a compact "problem set" if no filter was given
flag = [c for c in ['catdog','dolly','grimy','hippo86','e001','spinner','suzuya','jester','moloch','springtrap','chorist','knight','michael'] if c in killers]
if flag and not want:
    stack([strip(c, kkeys, klab) for c in flag], os.path.join(OUT, '..', 'atk_zoom_focus.png'))
