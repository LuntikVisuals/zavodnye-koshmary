#!/usr/bin/env python3
"""One-boot in-game stills, one (or more) rooms per map, at Medium and optional High.
usage: record_maps.py [qmed|qhigh]
writes shots/sample/full/map_<map>_<room>.png
ww.ev is a restricted expression evaluator: no arrows, no function keyword.
"""
import os, sys, time
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'web'))
os.environ['FONTCONFIG_FILE'] = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'web', 'ref', 'fonts.conf')
import ww

R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(R, 'shots/sample/full')
os.makedirs(OUT, exist_ok=True)
Q = sys.argv[1] if len(sys.argv) > 1 else 'qmed'
PORT = int(os.environ.get('PORT', '7870'))
DISP = os.environ.get('VDISPLAY', ':98')
TS = 32
# (map, room_id, filename_tag, role, killer, cx_tiles, cy_tiles)
SHOTS = [
    ('castle',  'garden', 'garden',  'k', 'knight',  1+7.5,  13+6.5),
    ('castle',  'throne', 'throne',  'k', 'knight',  20+12,  13+6.5),
    ('park',    'plaza',  'plaza',   's', 'chorist', 20+12,  15+5.5),
    ('park',    'wheel',  'wheel',   's', 'chorist', 1+9,    1+5),
    ('winslow', 'hall',   'hall',    's', 'chorist', 26+6,   29+5),
    ('aqua',    'dine',   'pool',    's', 'chorist', 20+12,  13+6.5),
    ('anime',   'garden', 'garden',  's', 'chorist', 20+12,  15+5.5),
    ('anime',   'dock',   'dock',    's', 'chorist', 52,     3.5),
    ('pizza',   'dine',   'dine',    's', 'chorist', 20+12,  13+6.5),
]

def ev(w, js):
    try:
        return w.ev(js)
    except Exception as e:
        print('ev fail', js[:80], e)
        return None

def boot():
    ww.xvfb(DISP, '1280x720x24')
    p = ww.launch(1280, 720, 1, port=PORT, log=os.path.join(R, 'logs/gfx_maps.log'), extra=[], display=DISP)
    w = ww.WW(PORT)
    t0 = time.time()
    while time.time() - t0 < 120:
        try:
            if w.ev('typeof ZK==="object"'):
                break
        except RuntimeError:
            pass
        time.sleep(0.3)
    else:
        raise SystemExit('ZK not ready')
    time.sleep(1.0)
    ev(w, 'document.getElementById("rwPop")&&document.getElementById("rwPop").classList.add("hidden")')
    ev(w, 'window.__noIntro=1')
    ev(w, 'window.__noLoad=1')
    ev(w, 'window.__gfxDbg="%s"' % Q)
    return p, w

def start(w, mid, role, killer):
    ev(w, 'window.__noIntro=1')
    ev(w, 'window.__noLoad=1')
    ev(w, 'window.__forceMap="%s"' % mid)
    ev(w, 'window.__forceKiller="%s"' % killer)
    ev(w, 'window.__gfxDbg="%s"' % Q)
    ev(w, 'S.unl.k.indexOf("%s")<0&&S.unl.k.push("%s")' % (killer, killer))
    ev(w, 'ZK.S.sel.k="%s"' % killer)
    ev(w, 'S.sel.k="%s"' % killer)
    ev(w, 'ZK.startNight("%s",{})' % role)
    ev(w, 'ZK.G.you&&(ZK.G.you.bot=false,true)')
    ev(w, 'ZK.setMode("game")')
    w.wait(12)
    # freeze bots so stills stay put
    ev(w, 'ZK.G.you&&(ZK.G.you.bot=false,true)')
    ev(w, 'ZK.G.surv&&ZK.G.surv.forEach&&0')  # no-op; forEach may be ok
    # stop survivors/killers if arrays exist — assignment via simple loop is a statement;
    # poke known slots 0..7
    for i in range(8):
        ev(w, 'ZK.G.surv&&ZK.G.surv[%d]&&(ZK.G.surv[%d].bot=false,ZK.G.surv[%d].wantX=0,ZK.G.surv[%d].wantY=0,true)' % (i,i,i,i))
        ev(w, 'ZK.G.killers&&ZK.G.killers[%d]&&(ZK.G.killers[%d].bot=false,true)' % (i,i))
    print('map', ev(w, 'CUR_MAP'), 'you', ev(w, 'ZK.G.you&&ZK.G.you.ch&&ZK.G.you.ch.id'), 'role', ev(w, 'ZK.G.role'))

def teleport(w, tx, ty):
    x, y = tx * TS, ty * TS
    ev(w, 'ZK.G.you&&(ZK.G.you.x=%s,ZK.G.you.y=%s,ZK.G.you.wantX=0,ZK.G.you.wantY=0,true)' % (x, y))
    ev(w, 'ZK.G.cam&&(ZK.G.cam.x=%s,ZK.G.cam.y=%s,true)' % (x, y))
    # reveal a neighbourhood so explored memory has something to show
    ev(w, 'ZK.G.explored&&ZK.G.explored.fill&&(ZK.G.explored.fill(1),true)')
    w.wait(20)

def main():
    p, w = boot()
    paths = []
    try:
        for mid, rid, tag, role, killer, tx, ty in SHOTS:
            start(w, mid, role, killer)
            teleport(w, tx, ty)
            w.wait(25)
            suf = '' if Q == 'qmed' else ('_high' if Q == 'qhigh' else '_'+Q)
            path = os.path.join(OUT, 'map_%s_%s%s.png' % (mid, tag, suf))
            w.shot(path)
            err = w.stats().get('errors')
            print('shot', path, 'err', err, 'room', ev(w, 'ZK.G.you&&CUR_MAP'))
            paths.append(path)
    finally:
        try:
            w.quit()
        except Exception:
            pass
        p.wait(20)
    print('done', paths)

if __name__ == '__main__':
    main()
