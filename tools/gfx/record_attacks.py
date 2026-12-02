#!/usr/bin/env python3
"""In-game zoom stills + a short MP4 of several killers attacking.
usage: record_attacks.py [id,id,...]
writes shots/sample/full/atk_ingame/*.png, atk_ingame_zoom.png, atk_ingame.mp4
"""
import os, sys, time, subprocess, shutil, math
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'web'))
os.environ['FONTCONFIG_FILE'] = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'web', 'ref', 'fonts.conf')
import ww
from PIL import Image, ImageDraw, ImageFont

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(R, 'shots/sample/full/atk_ingame')
os.makedirs(OUT, exist_ok=True)
ALL_KILLERS = ['chorist','huntsman','announcer','midnight','moloch','springtrap',
               'freddy','hippo86','catdog','spinner','grimy','dolly','ryuk',
               'michael','ennard','mikami','krik','suzuya','e001','jester',
               'echo','drowned','jasonk','knight']
KILLERS = sys.argv[1].split(',') if len(sys.argv) > 1 else ALL_KILLERS
MAP = os.environ.get('MAP', 'pizza')
PORT0 = int(os.environ.get('PORT', '7860'))
DISP = os.environ.get('VDISPLAY', ':97')
FFMPEG = os.path.expanduser('~/tools/bin/ffmpeg')
CELL = 300
# swing values that map to attack_0,2,3,5 via (1-swing/0.25)*6
SWINGS = [('wind-up', 0.25), ('swing', 0.25 * (1 - 2 / 6)), ('contact', 0.25 * (1 - 3 / 6)), ('recoil', 0.06)]

def boot(port):
    ww.xvfb(DISP, '1280x720x24')
    p = ww.launch(1280, 720, 1, port=port, log=os.path.join(R, 'logs/gfx_atk.log'), extra=[], display=DISP)
    w = ww.WW(port)
    t0 = time.time()
    while time.time() - t0 < 80:
        try:
            if w.ev('typeof ZK==="object"'):
                break
        except RuntimeError:
            pass
        time.sleep(0.3)
    else:
        raise SystemExit('ZK not ready')
    time.sleep(1.0)
    w.ev('document.getElementById("rwPop")&&document.getElementById("rwPop").classList.add("hidden")')
    w.ev('window.__noIntro=1')
    w.ev('window.__noLoad=1')
    w.ev('window.__forceMap="%s"' % MAP)
    return p, w

def start_night(w, killer):
    for st in [
        'window.__noIntro=1', 'window.__noLoad=1',
        'window.__forceMap="%s"' % MAP,
        'window.__forceKiller="%s"' % killer,
        'S.unl.k.indexOf("%s")<0&&S.unl.k.push("%s")' % (killer, killer),
        'ZK.S.sel.k="%s"' % killer,
        'S.sel.k="%s"' % killer,
        'ZK.startNight("k",{})',
        'ZK.G.you&&(ZK.G.you.bot=false,true)',
        'ZK.setMode("game")',
    ]:
        w.ev(st)
    w.wait(8)
    freeze(w)
    # let any leftover intro slash trail die so wind-up stills are clean
    for _ in range(8):
        park_you(w, 0, 0)
        w.wait(1)
    print("you", w.ev("ZK.G.you&&ZK.G.you.ch&&ZK.G.you.ch.id"))

def hold_pose(w, swing, wipe, phase, frames=3):
    """Re-apply the pose for a few frames so the unlit slash trail has 3-4 visible copies."""
    for _ in range(frames):
        place(w, swing, wipe, phase)
        w.wait(1)
    place(w, swing, wipe, phase)
    w.wait(0)
    place(w, swing, wipe, phase)

def freeze(w):
    """Stop AI and leftover combat so stills aren't a pile of bodies and toasts."""
    for i in range(0, 4):
        w.ev('ZK.G.killers&&ZK.G.killers[%d]&&(ZK.G.killers[%d].bot=false,ZK.G.killers[%d].vx=0,ZK.G.killers[%d].vy=0,ZK.G.killers[%d].atkCd=99,ZK.G.killers[%d].lunge=0,ZK.G.killers[%d].carry=null,ZK.G.killers[%d].wantX=0,ZK.G.killers[%d].wantY=0,true)' % ((i,)*9))
    for i in range(0, 8):
        w.ev('ZK.G.surv&&ZK.G.surv[%d]&&(ZK.G.surv[%d].bot=false,ZK.G.surv[%d].vx=0,ZK.G.surv[%d].vy=0,ZK.G.surv[%d].wantX=0,ZK.G.surv[%d].wantY=0,ZK.G.surv[%d].inv=999,ZK.G.surv[%d].x=80,ZK.G.surv[%d].y=900,ZK.G.surv[%d].st=0,ZK.G.surv[%d].hp=2,true)' % ((i,)*11))
    w.ev('ZK.G.you&&(ZK.G.you.bot=false,ZK.G.you.carry=null,ZK.G.you.atkCd=99,ZK.G.you.lunge=0,ZK.G.you.wipe=0,true)')
    # drop toast spam if the node exists
    try:
        w.ev('document.getElementById("toasts")&&(document.getElementById("toasts").innerHTML="",true)')
    except Exception:
        pass

def park_you(w, swing=0, wipe=0):
    w.ev('ZK.G.you&&(ZK.G.you.x=420,ZK.G.you.y=300,ZK.G.you.face=0,ZK.G.you.bot=false,ZK.G.you.vx=0,ZK.G.you.vy=0,ZK.G.you.wantX=0,ZK.G.you.wantY=0,ZK.G.you.swing=%s,ZK.G.you.lunge=0,ZK.G.you.wipe=%s,ZK.G.you.stun=0,ZK.G.you.atkCd=99,ZK.G.you.carry=null,true)' % (swing, wipe))

def place(w, swing, wipe=0, phase='swing'):
    # keep extras off-camera first so a swing cannot hit them
    for i in range(1, 8):
        w.ev('ZK.G.surv&&ZK.G.surv[%d]&&(ZK.G.surv[%d].x=80,ZK.G.surv[%d].y=900,ZK.G.surv[%d].bot=false,ZK.G.surv[%d].vx=0,ZK.G.surv[%d].vy=0,ZK.G.surv[%d].inv=999,ZK.G.surv[%d].st=0,true)' % ((i,)*8))
    # do not set lunge: k.lunge>0 runs a real lunge that hits and picks up
    park_you(w, swing, wipe)
    if phase in ('wind-up', 'swing', 'recoil'):
        w.ev('ZK.G.surv&&ZK.G.surv[0]&&(ZK.G.surv[0].x=512,ZK.G.surv[0].y=300,ZK.G.surv[0].st=0,ZK.G.surv[0].hp=2,ZK.G.surv[0].burst=0,ZK.G.surv[0].inv=999,ZK.G.surv[0].bot=false,ZK.G.surv[0].vx=0,ZK.G.surv[0].vy=0,true)')
    elif phase == 'contact':
        w.ev('ZK.G.surv&&ZK.G.surv[0]&&(ZK.G.surv[0].x=468,ZK.G.surv[0].y=300,ZK.G.surv[0].st=0,ZK.G.surv[0].hp=1,ZK.G.surv[0].burst=1,ZK.G.surv[0].inv=999,ZK.G.surv[0].bot=false,ZK.G.surv[0].vx=0,ZK.G.surv[0].vy=0,true)')
    else:
        w.ev('ZK.G.surv&&ZK.G.surv[0]&&(ZK.G.surv[0].x=468,ZK.G.surv[0].y=300,ZK.G.surv[0].st=1,ZK.G.surv[0].hp=0,ZK.G.surv[0].burst=0,ZK.G.surv[0].inv=999,ZK.G.surv[0].bot=false,ZK.G.surv[0].vx=0,ZK.G.surv[0].vy=0,true)')

def crop_zoom(path, dest, box=300):
    im = Image.open(path).convert('RGB')
    W, H = im.size
    # character is left-of-center a bit (killer at 420, surv at 470). Use centre-weighted crop.
    cx, cy = W // 2, H // 2
    # slightly left of centre because killer is west of survivor
    cx = int(W * 0.54)
    x0, y0 = max(0, cx - box // 2), max(0, cy - box // 2)
    x1, y1 = min(W, x0 + box), min(H, y0 + box)
    crop = im.crop((x0, y0, x1, y1)).resize((CELL, CELL), Image.Resampling.LANCZOS)
    crop.save(dest)
    return crop

clips = []
stills = []  # (killer, label, Image)
port = PORT0
p, w = boot(port)
for kid in KILLERS:
    print('===', kid, flush=True)
    try:
        start_night(w, kid)
    except Exception as e:
        print('start fail', kid, e)
        continue
    # stills at phases
    for lab, sw in SWINGS:
        hold_pose(w, sw, 0, lab, 3)
        fn = os.path.join(OUT, '%s_%s.png' % (kid, lab.replace('-', '')))
        print(w.shot(fn))
        stills.append((kid, lab, crop_zoom(fn, fn.replace('.png', '_z.png'))))
    # one kill still: wipe only, so kill frames play (swing would win otherwise)
    hold_pose(w, 0, 0.45, 'kill', 3)
    fn = os.path.join(OUT, '%s_kill.png' % kid)
    print(w.shot(fn))
    stills.append((kid, 'kill', crop_zoom(fn, fn.replace('.png', '_z.png'))))

    # short clip: retrigger swing for ~3s
    clip = os.path.join(OUT, kid + '.mp4')
    rec = subprocess.Popen([
        FFMPEG, '-y', '-loglevel', 'error', '-f', 'x11grab', '-framerate', '30',
        '-video_size', '1280x720', '-i', DISP,
        '-t', '3.2', '-c:v', 'libx264', '-preset', 'veryfast', '-pix_fmt', 'yuv420p', '-crf', '22', clip
    ], env=dict(os.environ, DISPLAY=DISP))
    t0 = time.time()
    while time.time() - t0 < 3.2:
        # two missed swings at readable range, then a connecting hit
        elapsed = time.time() - t0
        cycle = elapsed % 0.50
        connecting = elapsed >= 1.6
        sw = max(0.01, 0.25 * (1 - cycle / 0.42)) if cycle < 0.42 else 0.01
        place(w, sw, phase='contact' if connecting else 'swing')
        time.sleep(0.05)
    rec.wait(20)
    if os.path.exists(clip) and os.path.getsize(clip) > 1000:
        clips.append(clip)
        print('clip', clip, os.path.getsize(clip))
    time.sleep(0.15)

try:
    w.quit(); p.wait(15)
except Exception:
    pass

# contact sheet of in-game zooms
if stills:
    # group by killer, labels in order
    order_l = ['wind-up', 'swing', 'contact', 'recoil', 'kill']
    by = {}
    for kid, lab, im in stills:
        by.setdefault(kid, {})[lab] = im
    try:
        FONT = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 22)
        FONT2 = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf', 16)
    except Exception:
        FONT = FONT2 = ImageFont.load_default()
    rows = []
    for kid in KILLERS:
        if kid not in by:
            continue
        row = Image.new('RGB', (CELL * len(order_l) + 16, CELL + 44), (12, 12, 14))
        d = ImageDraw.Draw(row)
        d.text((8, 6), kid, font=FONT, fill=(255, 220, 90))
        for i, lab in enumerate(order_l):
            d.text((16 + i * CELL, 28), lab, font=FONT2, fill=(180, 180, 180))
            tile = by[kid].get(lab)
            if tile:
                row.paste(tile, (8 + i * CELL, 44))
        rows.append(row)
        row.save(os.path.join(OUT, kid + '_strip.png'))
    if rows:
        W, H = rows[0].size
        sheet = Image.new('RGB', (W, H * len(rows)), (12, 12, 14))
        for i, r in enumerate(rows):
            sheet.paste(r, (0, i * H))
        dest = os.path.join(R, 'shots/sample/full/atk_ingame_zoom.png')
        sheet.save(dest)
        print('sheet', dest, sheet.size)

# concat clips
if clips:
    lst = os.path.join(OUT, 'list.txt')
    with open(lst, 'w') as f:
        for c in clips:
            f.write("file '%s'\n" % c)
    dest = os.path.join(R, 'shots/sample/full/atk_ingame.mp4')
    subprocess.check_call([FFMPEG, '-y', '-loglevel', 'error', '-f', 'concat', '-safe', '0', '-i', lst,
                           '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '22', dest])
    print('video', dest, os.path.getsize(dest))
print('done', len(KILLERS), 'killers', len(clips), 'clips')
