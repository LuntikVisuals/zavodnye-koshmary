#!/usr/bin/env python3
"""Render a canvas snippet from the patched game in Chrome and save it. Usage: art.py out.png 'js returning a canvas'"""
import os,sys,base64
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))));D=R+'/build/chrome'
os.makedirs(D,exist_ok=True)
html=open(R+'/Assets/StreamingAssets/ww/index.html',encoding='utf-8').read();js=open(R+'/build/web/game.js',encoding='utf-8').read()
i=html.rindex('<script>')+len('<script>');open(D+'/game.html','w',encoding='utf-8').write(html[:i]+'\n'+js+'\n'+html[i:])
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox']);pg=b.new_page();errs=[];pg.on('pageerror',lambda e:errs.append(str(e)))
    pg.goto('file://'+D+'/game.html');pg.wait_for_timeout(1200)
    if len(sys.argv)>3: pg.evaluate('()=>{'+sys.argv[3]+'}')
    u=pg.evaluate('()=>{const cv=(function(){'+sys.argv[2]+'})();return cv.toDataURL("image/png")}')
    open(sys.argv[1],'wb').write(base64.b64decode(u.split(',')[1]));print('errors',errs[:3]);b.close()
