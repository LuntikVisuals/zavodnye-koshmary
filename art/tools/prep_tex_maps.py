#!/usr/bin/env python3
"""Castle + Park floor/wall textures for the engine renderer.

Uses leftover ambientCG CC0 packs (art/src/acg) plus a few tiled procedural
sets (grass, hedge, straw, mud) that those packs do not cover.
Output: Assets/Gfx/Resources/gfx/tex/<name>_c.png + _n.png
"""
import os, glob, uuid, numpy as np
from PIL import Image, ImageFilter

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = R + '/art/src/acg'
OUT = R + '/Assets/Gfx/Resources/gfx/tex'
os.makedirs(OUT, exist_ok=True)
TMPL = OUT + '/hall_c.png.meta'

def load(id, kind):
    f = glob.glob(f'{SRC}/{id}/{id}_*_{kind}.jpg') + glob.glob(f'{SRC}/{id}/{id}_*_{kind}.png')
    if not f:
        raise FileNotFoundError(id + ' ' + kind)
    return Image.open(f[0]).convert('RGB')

def ao(c, id, amt=0.55):
    f = glob.glob(f'{SRC}/{id}/{id}_*_AmbientOcclusion.jpg')
    if not f:
        return c
    o = np.asarray(Image.open(f[0]).convert('L').resize(c.size)).astype(np.float32) / 255
    a = np.asarray(c).astype(np.float32) * (1 - amt + amt * o[..., None])
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))

def neutral(img, keep=0.15, mean=0.55):
    a = np.asarray(img).astype(np.float32) / 255
    g = a.mean(2, keepdims=True)
    a = g * (1 - keep) + a * keep
    a = a * (mean / max(1e-3, float(a.mean())))
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))

def write_meta(path):
    meta = path + '.meta'
    if os.path.exists(meta):
        return
    text = open(TMPL).read()
    lines = []
    for line in text.splitlines(True):
        if line.startswith('guid:'):
            line = 'guid: ' + uuid.uuid4().hex + ('\n' if line.endswith('\n') else '')
        lines.append(line)
    open(meta, 'w').write(''.join(lines))

def save(name, c, n, size=512):
    c.resize((size, size), Image.LANCZOS).save(f'{OUT}/{name}_c.png')
    n.resize((size, size), Image.LANCZOS).save(f'{OUT}/{name}_n.png')
    write_meta(f'{OUT}/{name}_c.png')
    write_meta(f'{OUT}/{name}_n.png')
    print('tex', name)

# name: (ambientCG id, size, desaturate-to-neutral?)
SETS = {
    'cobble': ('Tiles093', 512, True),      # park plaza / castle yard
    'flagstone': ('Bricks075A', 512, True), # castle galleries
    'dungeon': ('Tiles052', 512, True),     # cells / dark tile
    'stonebrick': ('Bricks066', 512, True), # castle wall faces
    'deck': ('WoodFloor051', 512, False),   # food court / feast wood
}

for name, (id, size, neu) in SETS.items():
    c = ao(load(id, 'Color'), id)
    n = load(id, 'NormalGL')
    if name == 'dungeon':
        a = np.asarray(c).astype(np.float32) / 255
        a = np.clip((a - 0.15) * 0.55 + 0.12, 0, 1)
        c = Image.fromarray((a * 255).astype(np.uint8))
    elif neu:
        c = neutral(c)
    save(name, c, n, size)

# ---- procedural grass (tiling blades, night-park / castle garden)
def tiling_noise(h, w, scale, seed):
    rng = np.random.RandomState(seed)
    sh, sw = h // scale + 2, w // scale + 2
    n = rng.standard_normal((sh, sw)).astype(np.float32)
    return np.asarray(Image.fromarray(n).resize((w, h), Image.BICUBIC))

S = 512
rng = np.random.RandomState(11)
yy, xx = np.mgrid[0:S, 0:S]
base = np.dstack([
    np.full((S, S), 0.10),
    np.full((S, S), 0.16),
    np.full((S, S), 0.09),
])
# low-frequency patches
patch = tiling_noise(S, S, 32, 3)
base = base * (1 + 0.18 * patch[..., None])
grass = base.copy()
# many short blades
for k in range(2800):
    x = int(rng.rand() * S)
    y = int(rng.rand() * S)
    h = 3 + int(rng.rand() * 7)
    w = 1 if rng.rand() < 0.7 else 2
    col = np.array([0.12, 0.22, 0.10]) if rng.rand() < 0.5 else np.array([0.08, 0.14, 0.07])
    col = col * (0.85 + 0.3 * rng.rand())
    # wrap vertically a little so it tiles
    for i in range(h):
        px = (x + int((i - h / 2) * 0.15)) % S
        py = (y - i) % S
        grass[py, px] = col
        if w == 2:
            grass[py, (px + 1) % S] = col * 0.9
# a few pale flecks (flowers / dew)
for k in range(40):
    x, y = int(rng.rand() * S), int(rng.rand() * S)
    grass[y, x] = np.array([0.72, 0.70, 0.85]) * (0.5 + 0.5 * rng.rand())
# height-ish normal from a blurred luma
hgt = grass.mean(2)
hgt = np.asarray(Image.fromarray((hgt / max(1e-3, hgt.max()) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1))).astype(np.float32) / 255
gy, gx = np.gradient(hgt)
n = np.dstack([-gx * 8, gy * 8, np.ones_like(hgt)])
n /= np.linalg.norm(n, axis=2, keepdims=True)
save('grass', Image.fromarray((np.clip(grass, 0, 1) * 255).astype(np.uint8)),
     Image.fromarray(((n * 0.5 + 0.5) * 255).astype(np.uint8)))

# path: worn dirt with cobble grit mixed in
cob = np.asarray(Image.open(OUT + '/cobble_c.png').resize((S, S))).astype(np.float32) / 255
dirt = np.dstack([
    0.28 + 0.08 * tiling_noise(S, S, 16, 9),
    0.22 + 0.06 * tiling_noise(S, S, 16, 10),
    0.14 + 0.05 * tiling_noise(S, S, 16, 11),
])
mix = 0.55 + 0.35 * tiling_noise(S, S, 48, 12)
mix = np.clip(mix, 0, 1)[..., None]
path = dirt * mix + cob * (1 - mix) * 0.65
path_n = Image.open(OUT + '/cobble_n.png').resize((S, S))
save('path', Image.fromarray((np.clip(path, 0, 1) * 255).astype(np.uint8)), path_n)

# mud: monochrome wet earth
n1 = tiling_noise(S, S, 18, 41)
n2 = tiling_noise(S, S, 48, 44)
vv = 0.55 + 0.18 * n1 + 0.12 * n2
mud = np.dstack([0.32 * vv, 0.22 * vv, 0.13 * vv])
wet = np.clip((tiling_noise(S, S, 28, 45) + 0.2), 0, 1)
wet = (wet > 0.65).astype(np.float32) * 0.35
mud = mud * (1 - wet[..., None])
save('mud', Image.fromarray((np.clip(mud, 0, 1) * 255).astype(np.uint8)), path_n)

# straw: directional stalks over a dirt undertone
straw = np.dstack([np.full((S, S), 0.30), np.full((S, S), 0.24), np.full((S, S), 0.12)])
straw = straw * (0.85 + 0.15 * tiling_noise(S, S, 40, 50)[..., None])
yy, xx = np.mgrid[0:S, 0:S]
for seed, ang, col in ((1, 0.4, np.array([0.62, 0.50, 0.20])), (2, -0.25, np.array([0.50, 0.38, 0.14])), (3, 0.7, np.array([0.40, 0.30, 0.10]))):
    proj = xx * np.cos(ang) + yy * np.sin(ang)
    bands = np.sin(proj * 0.9 + seed)
    mask = (bands > 0.55).astype(np.float32) * 0.7
    straw = straw * (1 - mask[..., None]) + col[None, None, :] * mask[..., None]
save('straw', Image.fromarray((np.clip(straw, 0, 1) * 255).astype(np.uint8)),
     Image.open(OUT + '/hall_n.png').resize((S, S)))

# hedge: dense foliage tile for outdoor wall faces
hedge = np.dstack([
    np.full((S, S), 0.07),
    np.full((S, S), 0.14),
    np.full((S, S), 0.08),
])
blob = tiling_noise(S, S, 12, 30)
hedge = hedge * (1 + 0.35 * blob[..., None])
rng3 = np.random.RandomState(8)
for k in range(900):
    x, y = int(rng3.rand() * S), int(rng3.rand() * S)
    rad = 4 + int(rng3.rand() * 10)
    col = np.array([0.10, 0.22, 0.11]) if rng3.rand() < 0.5 else np.array([0.06, 0.12, 0.06])
    yy, xx = np.ogrid[-rad:rad, -rad:rad]
    m = xx * xx + yy * yy <= rad * rad
    for i in range(m.shape[0]):
        for j in range(m.shape[1]):
            if not m[i, j]:
                continue
            py, px = (y + i - rad) % S, (x + j - rad) % S
            hedge[py, px] = col * (0.8 + 0.3 * rng3.rand())
hgt = hedge.mean(2)
hgt = np.asarray(Image.fromarray((hgt / max(1e-3, hgt.max()) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(2))).astype(np.float32) / 255
gy, gx = np.gradient(hgt)
n = np.dstack([-gx * 10, gy * 10, np.ones_like(hgt)])
n /= np.linalg.norm(n, axis=2, keepdims=True)
save('hedge', Image.fromarray((np.clip(hedge, 0, 1) * 255).astype(np.uint8)),
     Image.fromarray(((n * 0.5 + 0.5) * 255).astype(np.uint8)))

print('prep_tex_maps done')
