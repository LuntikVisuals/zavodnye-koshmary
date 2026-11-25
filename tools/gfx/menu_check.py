#!/usr/bin/env python3
"""Menu regression check: screenshot of the main menu (real screen capture) from this build."""
import os,sys,time
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web'))
os.environ['FONTCONFIG_FILE']=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web','ref','fonts.conf')
import ww
out=sys.argv[1]
ww.xvfb(); p=ww.launch(1280,720,1,port=7851,log='logs/menu.log'); w=ww.WW(7851)
while True:
    try:
        if w.ev('typeof ZK==="object"'): break
    except RuntimeError: pass
    time.sleep(0.2)
time.sleep(4)
w.ev('document.getElementById("rwPop").classList.add("hidden")'); time.sleep(1)
print(w.shot(out)); print(w.stats()); w.quit(); p.wait(20)
