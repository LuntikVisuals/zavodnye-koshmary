#!/usr/bin/env python3
"""Pass screen shots: Season 4 «Глубина» (active 7-day hold, and ended / новый сезон скоро)."""
import os, sys, time
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'web'))
os.environ['FONTCONFIG_FILE'] = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'web', 'ref', 'fonts.conf')
import ww
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(R, 'shots/sample/full')
PORT = int(os.environ.get('PORT', '7873'))
DISP = os.environ.get('VDISPLAY', ':95')
ww.xvfb(DISP, '1280x720x24')
p = ww.launch(1280, 720, 1, port=PORT, log=os.path.join(R, 'logs/pass_s4.log'), display=DISP)
w = ww.WW(PORT)
t0 = time.time()
while time.time() - t0 < 40:
    try:
        if w.ev('typeof ZK==="object"'):
            break
    except RuntimeError:
        pass
    time.sleep(0.2)
else:
    raise SystemExit('ZK not ready')
time.sleep(1.0)
w.ev('document.getElementById("rwPop")&&document.getElementById("rwPop").classList.add("hidden")')
# active: first-launch hold
print('ensure', w.ev('WWSeason&&(WWSeason.ensure(),checkSeason(),true)'))
print('info', w.ev('JSON.stringify(seasonInfo())'))
w.ev('openPass()')
w.wait(8)
print(w.shot(os.path.join(OUT, 'pass_s4.png')))
# ended
w.ev('S.storeStart=S.storeStart-8*86400000')
w.ev('S.festShopStart=S.storeStart')
w.ev('checkSeason()')
w.ev('renderPass()')
w.wait(6)
print('ended', w.ev('JSON.stringify({info:seasonInfo(),txt:document.getElementById("passSeason")&&document.getElementById("passSeason").textContent})'))
print(w.shot(os.path.join(OUT, 'pass_s4_ended.png')))
print(w.stats())
w.quit(); p.wait(15)
print('wrote', os.path.join(OUT, 'pass_s4.png'), os.path.join(OUT, 'pass_s4_ended.png'))
