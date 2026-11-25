#!/usr/bin/env python3
"""Gameplay clip of the engine render (real screen captures, Unity + overlay): bot round, optional scripted test moment.
usage: video.py <out.mp4> map role killer hero secs [extra player args]; env PRE='js|js' (run at PRE_T seconds), N cap frames"""
import os,sys,time,subprocess,shutil
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web'))
os.environ['FONTCONFIG_FILE']=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web','ref','fonts.conf')
import ww
a=sys.argv[1:]; out,M,ROLE,K,H,secs=a[0],a[1],a[2],a[3],a[4],float(a[5]); extra=a[6:]
TMP='/tmp/wwgvid'; shutil.rmtree(TMP,ignore_errors=True); os.makedirs(TMP)
port=int(os.environ.get('PORT','7860'))
DISP=os.environ.get('VDISPLAY',':97'); ww.xvfb(DISP,'1280x720x24'); p=ww.launch(1280,720,1,port=port,log='logs/gfxvideo.log',extra=extra,display=DISP); w=ww.WW(port)
while True:
    try:
        if w.ev('typeof ZK==="object"'): break
    except RuntimeError: pass
    time.sleep(0.2)
time.sleep(1.5)
pk=('ZK.S.sel.k="%s"'%K) if ROLE=='k' else ('ZK.S.sel.h="%s"'%H)
for st in ['document.getElementById("rwPop").classList.add("hidden")','window.__noIntro=1','window.__noLoad=1','window.__forceMap="%s"'%M,'window.__forceKiller="%s"'%K,pk,'ZK.startNight("%s",{})'%ROLE,'ZK.G.you.bot=true','ZK.setMode("game")']: w.ev(st)
w.wait(20)
# real-time capture of the X display (Unity + overlay exactly as on screen)
rec=subprocess.Popen([os.path.expanduser('~/tools/bin/ffmpeg'),'-y','-loglevel','error','-f','x11grab','-framerate','30','-video_size','1280x720','-i',DISP,'-t',str(secs),'-c:v','libx264','-preset','veryfast','-pix_fmt','yuv420p','-crf','22',out],env=dict(os.environ,DISPLAY=DISP))
t0=time.time(); pre=os.environ.get('PRE'); preT=float(os.environ.get('PRE_T','3'))
while time.time()-t0<secs:
    if pre and time.time()-t0>preT:
        for st in pre.split('|'): w.ev(st)
        pre=None
    w.ev('ZK.G&&(ZK.G.you.bot=true)'); time.sleep(0.25)
rec.wait(30); i=0; fps=0; dt=time.time()-t0; st=w.stats(); w.quit(); p.wait(20)
print('video',out,'frames',i,'capfps %.2f'%fps,'secs %.1f'%dt); print(st)
