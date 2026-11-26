#!/usr/bin/env python3
"""Run the patched game.js in Chrome (fast visual check of 2D canvas parts: HUD, minigames, map layout).
Usage: chrome.py out.png map role killer surv secs [js-after-start]"""
import os,sys
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
D=R+'/build/chrome';os.makedirs(D,exist_ok=True)
html=open(R+'/Assets/StreamingAssets/ww/index.html',encoding='utf-8').read()
js=open(R+'/build/web/game.js',encoding='utf-8').read()
i=html.rindex('<script>')+len('<script>')
open(D+'/game.html','w',encoding='utf-8').write(html[:i]+'\n'+js+'\n'+html[i:])
for d in ('music','voice'):
    if not os.path.exists(D+'/'+d): os.symlink(R+'/Assets/StreamingAssets/ww/'+d,D+'/'+d)
out,mp,role,killer,surv,secs=sys.argv[1:7];extra=sys.argv[7] if len(sys.argv)>7 else ''
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    ctx=b.new_context(viewport={'width':1280,'height':720},device_scale_factor=int(os.environ.get('DPR','2')),is_mobile=True,has_touch=True)
    pg=ctx.new_page();errs=[]
    pg.on('pageerror',lambda e:errs.append(str(e)))
    pg.goto('file://'+D+'/game.html');pg.wait_for_timeout(1500)
    pg.evaluate('''()=>{for(let i=0;i<10&&window.__gameBack&&window.__gameBack();i++);window.__noIntro=1;window.__noLoad=1;window.__noVoice=1;window.__forceMap=%r;window.__forceKiller=%r;ZK.S.sel.h=%r;if(!ZK.S.unl.h.includes(%r))ZK.S.unl.h.push(%r);ZK.S.sel.k=%r;if(!ZK.S.unl.k.includes(%r))ZK.S.unl.k.push(%r);ZK.startNight(%r,{});ZK.setMode("game");ZK.G.you.bot=true}'''%(mp,killer,surv,surv,surv,killer,killer,killer,role))
    if extra: pg.evaluate('()=>{'+extra+'}')
    pg.wait_for_timeout(int(float(secs)*1000))
    pg.screenshot(path=out);print('errors',errs[:5]);b.close()
