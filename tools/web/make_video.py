#!/usr/bin/env python3
"""Short gameplay clip: Unity build, bot playing, skshot frames -> shots/gameplay.mp4"""
import os,sys,time,subprocess,shutil
os.environ['FONTCONFIG_FILE']=os.path.dirname(os.path.abspath(__file__))+'/ref/fonts.conf'
import ww
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
TMP='/tmp/wwvid'; shutil.rmtree(TMP,ignore_errors=True); os.makedirs(TMP)
M,ROLE,K,H=(sys.argv[1:5]+['pizza','s','chorist','marina'][len(sys.argv[1:5]):])
N=int(os.environ.get('N','150'))
ww.xvfb(); p=ww.launch(1280,720,1,port=7830,log='logs/video.log'); w=ww.WW(7830)
while True:
    try:
        if w.ev('typeof ZK==="object"'): break
    except RuntimeError: pass
    time.sleep(0.2)
time.sleep(1.5)
pk=('ZK.S.sel.k="%s"'%K) if ROLE=='k' else ('ZK.S.sel.h="%s"'%H)
for st in ['document.getElementById("rwPop").classList.add("hidden")','window.__noIntro=1','window.__noLoad=1','window.__forceMap="%s"'%M,'window.__forceKiller="%s"'%K,pk,'ZK.startNight("%s",{})'%ROLE,'ZK.G.you.bot=true','ZK.setMode("game")']: w.ev(st)
time.sleep(2); t0=time.time()
for i in range(N):
    w.ev('ZK.G.you.bot=true'); w.skshot(TMP+'/f%04d.png'%i)
dt=time.time()-t0; fps=N/dt
w.quit(); p.wait(20)
out=R+'/shots/gameplay_%s_%s.mp4'%(M,ROLE)
subprocess.run([os.path.expanduser('~/tools/bin/ffmpeg'),'-y','-loglevel','error','-framerate','%.3f'%fps,'-i',TMP+'/f%04d.png','-vf','scale=1280:-2,fps=30','-c:v','libx264','-pix_fmt','yuv420p','-crf','23',out],check=True)
print('video',out,'frames',N,'capfps %.2f'%fps, 'secs %.1f'%dt)
