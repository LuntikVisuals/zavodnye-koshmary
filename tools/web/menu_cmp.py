#!/usr/bin/env python3
"""Main menu, popups closed: original (Chrome) vs Unity at DPR 2 -> shots/menu/{o,u}_menu.png + per-region colour stats."""
import os,sys,time,json
os.environ['FONTCONFIG_FILE']=os.path.dirname(os.path.abspath(__file__))+'/ref/fonts.conf'
import ww
from PIL import Image, ImageStat
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); OUT=R+'/shots/menu'; os.makedirs(OUT,exist_ok=True)
ww.xvfb(); p=ww.launch(1280,720,2,port=7872,log='logs/menu.log'); w=ww.WW(7872)
while True:
    try:
        if w.ev('typeof ZK==="object"'): break
    except RuntimeError: pass
    time.sleep(0.2)
time.sleep(1.5)
for i in range(10):
    if not w.cmd('back').get('v'): break
    w.wait(3)
w.wait(90); w.skshot(OUT+'/u_menu.png'); w.quit(); p.wait(30)
from playwright.sync_api import sync_playwright
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    ctx=b.new_context(viewport={'width':1280,'height':720},device_scale_factor=2,is_mobile=True,has_touch=True)
    pg=ctx.new_page(); pg.goto('file:///workspace/ww-unity/web/orig/game.html'); pg.wait_for_timeout(1500)
    pg.evaluate('()=>{for(let i=0;i<10&&window.__gameBack();i++);}'); pg.wait_for_timeout(1500); pg.screenshot(path=OUT+'/o_menu.png'); b.close()
o=Image.open(OUT+'/o_menu.png').convert('RGB'); u=Image.open(OUT+'/u_menu.png').convert('RGB').resize(o.size)
from PIL import ImageChops
print('meanAbsDiff', sum(ImageStat.Stat(ImageChops.difference(o,u)).mean)/3)
s=Image.new('RGB',(o.width*2+16,o.height),(40,40,40)); s.paste(o,(0,0)); s.paste(u,(o.width+16,0)); s.save(OUT+'/menu_old_vs_new.png')
