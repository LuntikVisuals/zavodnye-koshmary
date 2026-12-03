#!/usr/bin/env python3
"""5.2 menu/temple/chapters visual + logic check in Chrome. usage: menu_chrome.py outdir"""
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
out=sys.argv[1];os.makedirs(out,exist_ok=True)
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    ctx=b.new_context(viewport={'width':1280,'height':720},device_scale_factor=2,is_mobile=True,has_touch=True)
    pg=ctx.new_page();errs=[]
    pg.on('pageerror',lambda e:errs.append(str(e)))
    pg.on('console',lambda m:errs.append('console:'+m.text) if m.type=='error' else None)
    pg.goto('file://'+D+'/game.html');pg.wait_for_timeout(2000)
    ev=lambda s:pg.evaluate('()=>{'+s+'}')
    def closeAll():
        ev('for(let i=0;i<10;i++){const p=document.getElementById("rwPop");if(p&&!p.classList.contains("hidden")){const b=p.querySelector("button");if(b)b.click();else p.classList.add("hidden")}}for(const id of ["jmPop","confirm"]){const e=document.getElementById(id);if(e)e.classList.add("hidden")}')
    closeAll();ev('setMode("menu")');pg.wait_for_timeout(1500)
    print('chains',ev('return M52.ch.map(C=>[Math.round(C.ax),C.n,C.end])'))
    # drag the long chain, then tap the short one (spin)
    C=ev('const C=M52.ch[0];const p=C.pts[Math.floor(C.n*0.7)];return [p.x,p.y]')
    pg.mouse.move(C[0],C[1]);pg.mouse.down();
    for k in range(12): pg.mouse.move(C[0]-k*14,C[1]-k*4);pg.wait_for_timeout(16)
    pg.mouse.up();pg.wait_for_timeout(300)
    C2=ev('const C=M52.ch[1];const p=C.pts[C.n-2];return [p.x,p.y]');pg.mouse.click(C2[0]+4,C2[1]);pg.wait_for_timeout(250)
    print('twist after tap',ev('return M52.ch[1].tv.toFixed(2)'))
    pg.screenshot(path=out+'/menu_chains.png')
    print('cells0',ev('return c52Cells()'),'temple',ev('return V52().temple'),'coins',ev('return S.coins'))
    ev('document.getElementById("mTemple52").click()');pg.wait_for_timeout(650);pg.screenshot(path=out+'/menu_slide.png')
    pg.wait_for_timeout(1300);print('mode',ev('return mode'));pg.wait_for_timeout(500);pg.screenshot(path=out+'/temple_gift.png')
    print('after gift: temple',ev('return V52().temple'),'coins',ev('return S.coins'),'badge',ev('return S.own.badges.includes("b_c52keeper")'))
    closeAll();pg.wait_for_timeout(1500);pg.screenshot(path=out+'/temple.png')
    ev('document.getElementById("t52back").click()');pg.wait_for_timeout(2200);print('mode back',ev('return mode'),'op',ev('return document.getElementById("menu").style.opacity'))
    ev('document.getElementById("mTemple52").click()');pg.wait_for_timeout(2300);c1=ev('return S.coins');closeAll();ev('document.getElementById("t52back").click()');pg.wait_for_timeout(2000)
    print('second visit coins unchanged',c1==ev('return S.coins'))
    ev('V52().cells=130;save();shopTab="chap52";setMode("shop");renderShop()');pg.wait_for_timeout(800);pg.screenshot(path=out+'/shop_chapters.png')
    ev('shopTab="skins";renderShop()');pg.wait_for_timeout(300);print('tab on chap after switch',ev('return document.getElementById("stChap52").classList.contains("on")'))
    print('errors',errs[:8]);b.close()
