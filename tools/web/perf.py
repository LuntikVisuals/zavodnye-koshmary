#!/usr/bin/env python3
"""In-game frame stats per map (bot playing). Box = llvmpipe software GL, so fps here is NOT device fps; jsMs/skiaMs show CPU cost split."""
import os,time,json
os.environ['FONTCONFIG_FILE']=os.path.dirname(os.path.abspath(__file__))+'/ref/fonts.conf'
import ww
ww.xvfb(); res={}
for m in ['pizza','park','anime','winslow','aqua']:
  for dpr in (1,2):
    p=ww.launch(1280,720,dpr,port=7840,log='logs/perf.log'); w=ww.WW(7840)
    while True:
        try:
            if w.ev('typeof ZK==="object"'): break
        except RuntimeError: pass
        time.sleep(0.2)
    time.sleep(1.5)
    for st in ['document.getElementById("rwPop").classList.add("hidden")','window.__noIntro=1','window.__noLoad=1','window.__forceMap="%s"'%m,'ZK.S.sel.h="marina"','ZK.startNight("s",{})','ZK.G.you.bot=true','ZK.setMode("game")']: w.ev(st)
    time.sleep(8); s=[]
    for i in range(5): time.sleep(2); s.append(w.stats())
    k=lambda f: round(sum(x[f] for x in s)/len(s),2)
    res['%s@%d'%(m,dpr)]={f:k(f) for f in ('fps','frameMs','jsMs','skiaMs','uploadMs')}; res['%s@%d'%(m,dpr)]['errors']=s[-1]['errors']
    print(m,dpr,res['%s@%d'%(m,dpr)],flush=True); w.quit(); p.wait(20)
json.dump(res,open('logs/perf.json','w'),indent=1)
