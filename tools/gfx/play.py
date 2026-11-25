#!/usr/bin/env python3
"""Engine-graphics play test: start a bot round, take real screen captures.
usage: play.py <out_prefix> [map=pizza] [role=s] [killer=chorist] [hero=marina] [secs=8] [shots=1] [extra player args...]"""
import os,sys,time,json
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web'))
os.environ['FONTCONFIG_FILE']=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web','ref','fonts.conf')
import ww
a=sys.argv[1:]; out=a[0]; m=a[1] if len(a)>1 else 'pizza'; role=a[2] if len(a)>2 else 's'; k=a[3] if len(a)>3 else 'chorist'; h=a[4] if len(a)>4 else 'marina'
secs=float(a[5]) if len(a)>5 else 8; nshots=int(a[6]) if len(a)>6 else 1; extra=a[7:]
port=int(os.environ.get('PORT','7860')); W=int(os.environ.get('W','1280')); H=int(os.environ.get('H','720')); DPR=float(os.environ.get('DPR','1'))
ww.xvfb(); p=ww.launch(W,H,DPR,port=port,log='logs/gfxplay.log',extra=extra); w=ww.WW(port)
while True:
    try:
        if w.ev('typeof ZK==="object"'): break
    except RuntimeError: pass
    time.sleep(0.2)
time.sleep(1.5)
pk=('ZK.S.sel.k="%s"'%k) if role=='k' else ('ZK.S.sel.h="%s"'%h)
for st in ['document.getElementById("rwPop").classList.add("hidden")','window.__noIntro=1','window.__noLoad=1','window.__forceMap="%s"'%m,'window.__forceKiller="%s"'%k,pk,'ZK.startNight("%s",{})'%role,'ZK.G.you.bot=true','ZK.setMode("game")']:
    w.ev(st)
if os.environ.get('PRE'):
    w.wait(30)
    for st in os.environ['PRE'].split('|'): print('pre', w.ev(st))
for i in range(nshots):
    t0=time.time()
    while time.time()-t0<secs/nshots: w.wait(5); w.ev('ZK.G&&(ZK.G.you.bot=true)')
    f='%s_%d.png'%(out,i) if nshots>1 else out+'.png'; print(w.shot(f))
for d in [x for x in os.environ.get('DBGS','').split('|') if x]:
    w.ev('window.__gfxDbg=%s'%json.dumps(d)); w.wait(3); print(w.shot('%s_%s.png'%(out,d)))
w.ev('window.__gfxDbg=""')
if os.environ.get('SK'): print(w.skshot(out+'_sk.png'))
try: print('gfx', w.ev('JSON.stringify({on:GFX.on,n:GFX.n,frame:GFX.frame,art:Object.keys(GFX.art||{})})'))
except Exception as e: print('gfx?',e)
print(w.stats()); w.quit(); p.wait(20)
