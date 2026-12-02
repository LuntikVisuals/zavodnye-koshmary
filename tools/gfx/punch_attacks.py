#!/usr/bin/env python3
"""Make attack / kill / hurt frames readable at in-game size.

Original drawers often ignore k.swing, so baked attack_* looks like idle.
This pass (applied to art/chars/raw, then re-enhanced) adds a clear wind-up,
lunge + swing-arc motion smear, recoil, and kill-blood. Survivors get a
readable hurt lean. Downed poses are left as baked.

First run snapshots originals into <id>/_unpunched/ so the pass is idempotent.
usage: punch_attacks.py [id,id,...]
"""
import os, sys, json, shutil, math, hashlib
from PIL import Image, ImageDraw, ImageFilter, ImageChops

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW = os.path.join(R, 'art/chars/raw')
META = json.load(open(os.path.join(RAW, 'frames.json')))

def seed_rng(s):
    import random
    return random.Random(int(hashlib.md5(s.encode()).hexdigest()[:8], 16))

def affine(im, rot_deg, dx, dy):
    """Canvas-space rotate (clockwise positive, y-down) about centre, then translate."""
    W, H = im.size
    cx, cy = W / 2.0, H / 2.0
    rad = math.radians(rot_deg)
    # canvas clockwise = PIL counterclockwise negative
    c, s = math.cos(-rad), math.sin(-rad)
    # PIL affine: out = M * in; we want rotate about centre then shift
    # x' = c*(x-cx) - s*(y-cy) + cx + dx
    # y' = s*(x-cx) + c*(y-cy) + cy + dy
    # inverse (needed by PIL):
    # x-cx =  c*(x'-cx-dx) + s*(y'-cy-dy)
    # y-cy = -s*(x'-cx-dx) + c*(y'-cy-dy)
    a, b = c, s
    d, e = -s, c
    tx = cx - dx * c - dy * s - cx * c - cy * s + cx  # wait, do it cleanly
    # inverse of (R @ (p-c) + c + t) is R^{-1} @ (p - c - t) + c
    # R_inv = [[c, s], [-s, c]] if forward R is clockwise in y-down... 
    # Forward canvas clockwise: [[c, s], [-s, c]] with c=cos(rot), s=sin(rot)
    # Check: rot=90, (0,-1) top -> (1,0) right: x' = 0*(x)+1*(y)? 
    # y-down, clockwise 90: (x,y)=(0,-1) -> (1,0)? Clockwise 90 from up-on-screen:
    # up is -Y, clockwise goes to +X. (0,-1) -> (1,0). 
    # x' = cos*x + sin*y = 0 + sin(-1) = -1 if sin90=1. Wrong.
    # Clockwise in y-down is actually the standard math CCW matrix:
    # x' = cos*x - sin*y; y' = sin*x + cos*y
    # rot=90: (0,-1) -> (1, 0): x'= 0 - 1*(-1)=1, y'=0 + 0=0. Yes.
    # Forward: x' = c*(x-cx) - s*(y-cy) + cx + dx
    #          y' = s*(x-cx) + c*(y-cy) + cy + dy
    # Inverse (rot -rot, then -t):
    # x =  c*(x'-cx-dx) + s*(y'-cy-dy) + cx
    # y = -s*(x'-cx-dx) + c*(y'-cy-dy) + cy
    cf, sf = math.cos(rad), math.sin(rad)
    # PIL: x_src = a*x + b*y + c ; y_src = d*x + e*y + f
    a, b = cf, sf
    d_, e = -sf, cf
    # x_src = cf*(x - cx - dx) + sf*(y - cy - dy) + cx
    #       = cf*x + sf*y + [cx - cf*(cx+dx) - sf*(cy+dy)]
    cc = cx - cf * (cx + dx) - sf * (cy + dy)
    ff = cy + sf * (cx + dx) - cf * (cy + dy)
    return im.transform(im.size, Image.AFFINE, (a, b, cc, d_, e, ff), Image.Resampling.BICUBIC)

def mul_alpha(im, a):
    if a >= 0.999:
        return im
    out = im.copy()
    ch = list(out.split())
    ch[3] = ch[3].point(lambda p, aa=a: int(p * aa))
    return Image.merge('RGBA', ch)

def pose(t):
    """t in 0..1 along the attack. Returns rot_deg (canvas clockwise), dx, n_smears."""
    wind, hit = 0.18, 0.58
    if t <= wind:
        u = t / wind if wind else 1
        return -38 * u, -32 * u, 0
    if t <= hit:
        u = (t - wind) / (hit - wind)
        u2 = u ** 1.35
        return -38 + 90 * u2, -32 + 92 * u2, 3 if u > 0.15 else 1
    u = (t - hit) / (1 - hit) if hit < 1 else 1
    return 52 * (1 - u) + 10 * u, 60 * (1 - u) + 12 * u, 1 if u < 0.4 else 0

def fit_shift(bbox, W, dx):
    if not bbox:
        return 0
    # keep the swung sprite inside the canvas
    right = bbox[2] + max(0, dx)
    left = bbox[0] + min(0, dx)
    sh = 0
    if right > W - 4:
        sh -= right - (W - 4)
    if left + sh < 4:
        sh += 4 - (left + sh)
    return sh

def accent(im):
    px = im.getdata()
    acc = [0, 0, 0]
    n = 0
    for p in px:
        if p[3] > 140:
            acc[0] += p[0]; acc[1] += p[1]; acc[2] += p[2]; n += 1
    if not n:
        return (230, 230, 230, 150)
    return (min(255, acc[0] // n + 50), min(255, acc[1] // n + 50), min(255, acc[2] // n + 50), 150)

def swing_arc(size, t, rot, color, scale, kill=False):
    """Bright, thick claw / blade slash that still reads after lighting."""
    W, H = size
    cx, cy = W / 2, H / 2
    im = Image.new('RGBA', size, (0, 0, 0, 0))
    if t < 0.18 or t > 0.90:
        return im
    d = ImageDraw.Draw(im)
    fade = 1.0
    if t < 0.32:
        fade = (t - 0.18) / 0.14
    elif t > 0.74:
        fade = (0.90 - t) / 0.16
    fade = max(0.0, min(1.0, fade))
    # two-pass: wide warm edge + hot white core, plus two thinner claws
    r = 26 * scale
    a0, a1 = -48.0, float(rot) + 8.0
    def stroke(radius, width, col):
        pts = []
        for i in range(14):
            a = math.radians(a0 + (a1 - a0) * i / 13.0)
            pts.append((cx + radius * math.cos(a), cy + radius * math.sin(a)))
        if len(pts) >= 2:
            d.line(pts, fill=col, width=width, joint='curve')
        return pts
    a_edge = int((200 if not kill else 230) * fade)
    a_core = int((230 if not kill else 250) * fade)
    w_edge = max(14, int(18 * scale / 6))
    w_core = max(6, int(8 * scale / 6))
    edge = (min(255, color[0] + 40), min(255, color[1] + 30), min(255, color[2] + 10), a_edge)
    core = (255, 245, 210, a_core)
    pts = stroke(r, w_edge, edge)
    stroke(r, w_core, core)
    # secondary claws
    stroke(r * 0.82, max(5, w_edge // 2), (min(255, color[0] + 20), min(255, color[1] + 15), min(255, color[2]), int(a_edge * 0.75)))
    stroke(r * 1.10, max(5, w_edge // 2), (255, 230, 180, int(a_core * 0.7)))
    tip = pts[-1] if pts else (cx, cy)
    tr = 10 if not kill else 12
    if t >= 0.48:
        fl = int(240 * fade)
        d.ellipse([tip[0]-tr*2, tip[1]-tr*2, tip[0]+tr*2, tip[1]+tr*2], fill=(255, 240, 200, fl))
        d.ellipse([tip[0]-tr, tip[1]-tr, tip[0]+tr, tip[1]+tr], fill=(255, 255, 240, min(255, fl+20)))
    return im.filter(ImageFilter.GaussianBlur(radius=1.4))

def blood(size, t, scale, rng):
    W, H = size
    cx, cy = W / 2, H / 2
    im = Image.new('RGBA', size, (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # contact slash
    a = 0.15 + 0.7 * min(1.0, t)
    for i in range(22):
        ang = rng.uniform(-0.85, 0.85)
        dist = (10 + 32 * a) * scale / 6.0 + rng.uniform(0, 22)
        x = cx + math.cos(ang) * dist + 10
        y = cy + math.sin(ang) * dist
        rw = rng.uniform(2.0, 5.5) * (0.7 + a)
        rh = rng.uniform(1.2, 3.0) * (0.7 + a)
        col = (130 + rng.randint(0, 40), 8 + rng.randint(0, 16), 12 + rng.randint(0, 18), int(220 * (0.6 + 0.4 * a)))
        d.ellipse([x - rw, y - rh, x + rw, y + rh], fill=col)
    # forward spray
    for i in range(16):
        ang = rng.uniform(-0.5, 0.5)
        dist = (20 + 40 * a) * scale / 6.0 + rng.uniform(0, 26)
        x = cx + math.cos(ang) * dist
        y = cy + math.sin(ang) * dist * 0.7
        r = rng.uniform(1.4, 3.8)
        col = (100 + rng.randint(0, 30), 4, 8, int(200 * a))
        d.ellipse([x - r, y - r * 0.7, x + r, y + r * 0.7], fill=col)
    # slash streaks
    d.line([(cx + 4, cy - 20), (cx + 34, cy + 14)], fill=(160, 12, 18, int(230 * a)), width=4)
    d.line([(cx + 8, cy - 8), (cx + 30, cy + 20)], fill=(140, 10, 16, int(180 * a)), width=3)
    im = im.filter(ImageFilter.GaussianBlur(radius=0.7))
    return im

def impact(size, scale):
    """Red hit burst for a survivor hurt frame."""
    W, H = size
    cx, cy = W / 2, H / 2 - 4
    im = Image.new('RGBA', size, (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([cx - 18, cy - 14, cx + 22, cy + 16], fill=(180, 20, 28, 70))
    for ang, dist, r in ((-0.4, 16, 4), (0.1, 22, 5), (0.5, 14, 3), (-0.9, 12, 3), (0.8, 18, 3)):
        x = cx + math.cos(ang) * dist
        y = cy + math.sin(ang) * dist
        d.ellipse([x - r, y - r * 0.7, x + r, y + r * 0.7], fill=(160, 16, 22, 150))
    return im.filter(ImageFilter.GaussianBlur(radius=0.8))

RESNAP = '--resnap' in sys.argv
if RESNAP:
    sys.argv = [a for a in sys.argv if a != '--resnap']

def snapshot(cid, names):
    src = os.path.join(RAW, cid, '_unpunched')
    os.makedirs(src, exist_ok=True)
    for n in names:
        p = os.path.join(RAW, cid, n + '.png')
        d = os.path.join(src, n + '.png')
        if os.path.exists(p) and (RESNAP or not os.path.exists(d)):
            shutil.copy2(p, d)
    return src

def load_src(folder, name, fallback=None):
    p = os.path.join(folder, name + '.png')
    if os.path.exists(p):
        return Image.open(p).convert('RGBA')
    if fallback and os.path.exists(os.path.join(folder, fallback + '.png')):
        return Image.open(os.path.join(folder, fallback + '.png')).convert('RGBA')
    return None

def punch_killer(cid):
    src = snapshot(cid, ['idle_0'] + [f'attack_{i}' for i in range(6)] + [f'kill_{i}' for i in range(6)] + ['stun_0'])
    idle = load_src(src, 'idle_0')
    if idle is None:
        print(cid, 'no idle, skip')
        return 0
    W, H = idle.size
    scale = META.get(cid, {}).get('scale', 6)
    bbox = idle.getbbox()
    col = accent(idle)
    n = 0
    for kind, nfr, kill in (('attack', 6, False), ('kill', 6, True)):
        for i in range(nfr):
            # i=0 already in wind-up so attack_0 is not a copy of idle
            t = (0.16, 0.26, 0.42, 0.57, 0.76, 1.0)[i]
            # use the original baked frame if it already has weapon motion, else idle
            baked = load_src(src, f'{kind}_{i}', 'idle_0') or idle
            rot, dx, ns = pose(t)
            if kill:
                rot *= 1.08
                dx = int(dx * 1.08)
            sh = fit_shift(bbox, W, dx)
            layers = Image.new('RGBA', (W, H), (0, 0, 0, 0))
            # smears from earlier phases
            for s in range(1, ns + 1):
                t0 = max(0.0, t - s * 0.09)
                r0, d0, _ = pose(t0)
                if kill:
                    r0 *= 1.08
                    d0 = int(d0 * 1.08)
                a = 0.22 * (1 - s / (ns + 1))
                sm = mul_alpha(affine(baked, r0, d0 + sh, 0), a)
                layers = Image.alpha_composite(layers, sm)
            main = affine(baked, rot, dx + sh, 0)
            layers = Image.alpha_composite(layers, main)
            arc = swing_arc((W, H), t, rot, col, scale, kill)
            if sh:
                arc = affine(arc, 0, sh, 0)
            layers = Image.alpha_composite(layers, arc)
            if kill or t >= 0.48:
                rng = seed_rng(f'{cid}-{kind}-{i}')
                b = blood((W, H), t if kill else min(1.0, 0.55 + 0.5 * (t - 0.48)), scale, rng)
                if sh:
                    b = affine(b, 0, sh, 0)
                layers = Image.alpha_composite(layers, b)
            dest = os.path.join(RAW, cid, f'{kind}_{i}.png')
            layers.save(dest)
            n += 1
    print(cid, 'killer', n, 'frames')
    return n

def punch_surv(cid):
    src = snapshot(cid, ['idle_0', 'hurt_0', 'downed_0'])
    idle = load_src(src, 'idle_0')
    if idle is None:
        print(cid, 'no idle, skip')
        return 0
    # prefer original hurt if it already differs, but we still lean it
    hurt = load_src(src, 'hurt_0', 'idle_0') or idle
    W, H = hurt.size
    # lean back (canvas CCW / negative clockwise), squash, step back
    # plus a red impact burst in front
    leaned = affine(hurt, -26, -14, 4)
    # slight squash about centre via resize-pad
    sx, sy = 1.06, 0.90
    nw, nh = int(W * sx), int(H * sy)
    sq = leaned.resize((nw, nh), Image.Resampling.BICUBIC)
    canvas = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    canvas.paste(sq, ((W - nw) // 2, (H - nh) // 2 + 6), sq)
    canvas = Image.alpha_composite(canvas, impact((W, H), 6))
    canvas.save(os.path.join(RAW, cid, 'hurt_0.png'))
    print(cid, 'survivor hurt')
    return 1

def main():
    args = [a for a in sys.argv[1:] if a != '--skins']
    only_skins = '--skins' in sys.argv[1:]
    want = args[0].split(',') if args else None
    n = 0
    for cid, m in META.items():
        is_skin = '__' in cid
        if want:
            if cid not in want:
                continue
        elif only_skins:
            if not is_skin:
                continue
        else:
            if is_skin:
                continue  # default: bases only
        folder = os.path.join(RAW, cid)
        if not os.path.isdir(folder):
            continue
        if m.get('kind') == 'k':
            n += punch_killer(cid)
        else:
            n += punch_surv(cid)
    print('done', n)

if __name__ == '__main__':
    main()
