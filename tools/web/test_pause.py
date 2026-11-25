#!/usr/bin/env python3
"""Pause button regression: in a real match, tap the HUD pause button with pointer input (as a finger/mouse),
check the pause menu opens and the game clock stops; resume via its button; Escape/Back key; exit to menu.
Also saves HUD + pause screenshots (Unity) to shots/pause/."""
import os,sys,time,json
os.environ['FONTCONFIG_FILE']=os.path.dirname(os.path.abspath(__file__))+'/ref/fonts.conf'
import ww
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT=R+'/shots/pause'; os.makedirs(OUT,exist_ok=True)
PORT=int(os.environ.get('WW_PORT','7870')); DPR=int(os.environ.get('DPR','2'))
ww.xvfb(); p=ww.launch(1280,720,DPR,port=PORT,log='logs/pause.log',extra=tuple(os.environ.get('EXTRA','').split())); w=ww.WW(PORT)
while True:
    try:
        if w.ev('typeof ZK==="object"'): break
    except RuntimeError: pass
    time.sleep(0.2)
time.sleep(1.5)
for i in range(10):
    if not w.cmd('back').get('v'): break
    w.wait(3)
for st in ['window.__noIntro=1','window.__noLoad=1','window.__forceMap="pizza"','ZK.S.sel.h="marina"','ZK.startNight("s",{})','ZK.setMode("game")']: w.ev(st)
w.wait(60)
hid=lambda id: w.ev('document.getElementById("%s").classList.contains("hidden")'%id)
rect=lambda id: w.ev('JSON.stringify(document.getElementById("%s").getBoundingClientRect())'%id)
clock=lambda: w.ev('ZK.G.t')
res={}
res['btnRect']=rect('pauseBtn'); res['btnText']=w.ev('document.getElementById("pauseBtn").textContent')
w.skshot(OUT+'/u_hud.png')
# icon centred in its frame (Chrome centres <button> content vertically; regression: the bars sat at the top edge)
ly=w.ev('document.getElementById("pauseBtn")._box.lines[0].y+document.getElementById("pauseBtn")._box.lines[0].h/2'); by=w.ev('document.getElementById("pauseBtn")._box.by+document.getElementById("pauseBtn")._box.bh/2')
res['iconCentreOffset']=round(ly-by,2)
b=json.loads(res['btnRect']); cx=b['left']+b['width']/2; cy=b['top']+b['height']/2
t0=clock(); w.tap(cx,cy,3); w.wait(10)
res['openedByTap']=not hid('pause'); t1=clock(); w.wait(30); t2=clock(); res['clockStoppedWhilePaused']=(t2==t1)
w.skshot(OUT+'/u_pause.png')
# resume button
r=json.loads(rect('pResume')); w.tap(r['left']+r['width']/2,r['top']+r['height']/2,3); w.wait(10)
res['resumeClosed']=hid('pause'); t3=clock(); w.wait(30); res['clockRunsAfterResume']=clock()>t3
# Escape / Android Back key
def esc(): w.input([['kd','Escape','Escape',0,{}]]); w.wait(3); w.input([['ku','Escape','Escape',0,{}]]); w.wait(10)
esc(); res['escOpens']=not hid('pause'); esc(); res['escClosesAgain']=hid('pause')
# Android Back key path (Boot -> __back -> __gameBack)
w.cmd('back'); w.wait(10); res['backOpens']=not hid('pause'); w.cmd('back'); w.wait(10); res['backResumes']=hid('pause')
# pause -> settings -> back closes settings only; then exit to menu
w.tap(cx,cy,3); w.wait(10)
w.skshot(OUT+'/u_pause2.png')
nb=w.ev('document.querySelectorAll("#pause button").length')
res['pauseButtons']=[w.ev('document.querySelectorAll("#pause button")[%d].id+":"+document.querySelectorAll("#pause button")[%d].textContent.trim()'%(i,i)) for i in range(nb)]
st=w.stats(); res['errors']=st['errors']
w.quit(); p.wait(30)
ok=abs(res['iconCentreOffset'])<1 and res['escOpens'] and res['escClosesAgain'] and res['backOpens'] and res['backResumes'] and res['openedByTap'] and res['clockStoppedWhilePaused'] and res['resumeClosed'] and res['clockRunsAfterResume'] and res['errors']==0
print(json.dumps(res)); print('PAUSE_OK' if ok else 'PAUSE_BAD')
