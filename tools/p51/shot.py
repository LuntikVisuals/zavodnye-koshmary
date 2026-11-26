#!/usr/bin/env python3
"""Scripted engine captures. usage: shot.py script.json
script: {"map","role","killer","hero","w","h","dpr","setup":"js","steps":[{"wait":frames,"js":"..","shot":"path.png"}...]}"""
import os,sys,json,time
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web'))
os.environ['FONTCONFIG_FILE']=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web','ref','fonts.conf')
import ww
S=json.load(open(sys.argv[1]));port=int(os.environ.get('PORT','7861'))
ww.xvfb();p=ww.launch(S.get('w',1280),S.get('h',720),S.get('dpr',1),port=port,log='logs/p51shot.log',extra=S.get('extra',[]));w=ww.WW(port)
while True:
    try:
        if w.ev('typeof ZK==="object"'): break
    except RuntimeError: pass
    time.sleep(0.2)
time.sleep(1.5)
role=S.get('role','s');pk=('ZK.S.sel.k="%s"'%S.get('killer','chorist')) if role=='k' else ('ZK.S.sel.h="%s"'%S.get('hero','marina'))
for st in ['document.getElementById("rwPop").classList.add("hidden")','window.__noIntro=1','window.__noLoad=1','window.__noVoice=1','window.__forceMap="%s"'%S.get('map','pizza'),'window.__forceKiller="%s"'%S.get('killer','chorist'),pk,'ZK.startNight("%s",{})'%role,'ZK.G.you.bot=%s'%('true' if S.get('bot',True) else 'false'),'ZK.setMode("game")']:
    w.ev(st)
if S.get('setup'): print('setup',w.ev(S['setup']))
for st in S.get('steps',[]):
    n=st.get('wait',0)
    while n>0: w.wait(min(n,5)); n-=5; (w.ev(st['each']) if st.get('each') else None)
    if st.get('js'): print('js',str(w.ev(st['js']))[:300])
    if st.get('shot'): print(w.shot(st['shot']))
print(w.stats());w.quit();p.wait(20)
