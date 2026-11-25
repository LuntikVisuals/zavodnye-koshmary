#!/usr/bin/env python3
"""In-game frame stats per map (bot playing), 10s window. Box = llvmpipe software GL, so fps here is NOT device fps;
jsMs/skiaMs/uploadMs show the CPU split. EXTRA="-gcprewarm 0" etc. passes player args."""
import os,time,json
os.environ['FONTCONFIG_FILE']=os.path.dirname(os.path.abspath(__file__))+'/ref/fonts.conf'
import ww
ww.xvfb(); res={}; extra=tuple(os.environ.get('EXTRA','').split())
for m in os.environ.get('MAPS','pizza,park,anime,winslow,aqua').split(','):
  for dpr in [int(x) for x in os.environ.get('DPRS','1,2').split(',')]:
    p=ww.launch(1280,720,dpr,port=7840,log='logs/perf.log',extra=extra); w=ww.WW(7840)
    while True:
        try:
            if w.ev('typeof ZK==="object"'): break
        except RuntimeError: pass
        time.sleep(0.2)
    time.sleep(1.5)
    for st in ['document.getElementById("rwPop").classList.add("hidden")','window.__noIntro=1','window.__noLoad=1','window.__forceMap="%s"'%m,'ZK.S.sel.h="marina"','ZK.startNight("s",{})','ZK.G.you.bot=true','ZK.setMode("game")']: w.ev(st)
    time.sleep(6); g0=w.stats()['win']['gc']; s=[]
    for i in range(10): time.sleep(1); s.append(w.stats())
    k=lambda f: round(sum(x[f] for x in s)/len(s),2)
    r={f:k(f) for f in ('jsMs','skiaMs','uploadMs')}
    n=sum(x['win']['n'] for x in s); r['fps']=round(n/sum(x['win']['n']*x['win']['avgMs'] for x in s)*1000,2)
    r['maxMs']=max(x['win']['maxMs'] for x in s); r['slow50']=sum(x['win']['slow50'] for x in s); r['gcPer10s']=s[-1]['win']['gc']-g0; r['errors']=s[-1]['errors']
    res['%s@%d'%(m,dpr)]=r; print(m,dpr,r,flush=True); w.quit(); p.wait(30); time.sleep(1)
json.dump(res,open(os.environ.get('OUT','logs/perf.json'),'w'),indent=1)
