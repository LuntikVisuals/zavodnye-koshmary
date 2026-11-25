#!/usr/bin/env python3
"""Original 4.0.1 in Chrome: same match setup as test_pause.py; HUD + pause menu screenshots -> shots/pause/o_*.png"""
import os
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); OUT=R+'/shots/pause'; os.makedirs(OUT,exist_ok=True)
DPR=int(os.environ.get('DPR','2'))
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    ctx=b.new_context(viewport={'width':1280,'height':720},device_scale_factor=DPR,is_mobile=True,has_touch=True)
    pg=ctx.new_page(); pg.goto('file:///workspace/ww-unity/web/orig/game.html'); pg.wait_for_timeout(1500)
    pg.evaluate('()=>{for(let i=0;i<10&&window.__gameBack();i++);window.__noIntro=1;window.__noLoad=1;window.__forceMap="pizza";ZK.S.sel.h="marina";ZK.startNight("s",{});ZK.setMode("game")}')
    pg.wait_for_timeout(1500); pg.screenshot(path=OUT+'/o_hud.png')
    print('rect',pg.evaluate('()=>JSON.stringify(document.getElementById("pauseBtn").getBoundingClientRect())'))
    pg.touchscreen.tap(1250,28); pg.wait_for_timeout(500)
    print('opened',pg.evaluate('()=>!document.getElementById("pause").classList.contains("hidden")'))
    pg.screenshot(path=OUT+'/o_pause.png'); b.close()
