# usage: python3 chrome_dump.py W H out.json [setupJS]
import sys, json, re
from playwright.sync_api import sync_playwright
DUMP=re.search(r'`(.*)`',open(__file__.replace('chrome_dump.py','dumpfn.js')).read(),re.S).group(1)
W,H,out=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3]; setup=sys.argv[4] if len(sys.argv)>4 else None
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    ctx=b.new_context(viewport={'width':W,'height':H},device_scale_factor=2,is_mobile=True,has_touch=True)
    pg=ctx.new_page();errs=[];pg.on('pageerror',lambda e:errs.append(str(e)))
    pg.goto('file:///workspace/ww-unity/web/orig/game.html');pg.wait_for_timeout(1500)
    if setup: pg.evaluate(setup);pg.wait_for_timeout(800)
    d=pg.evaluate(DUMP);open(out,'w').write(json.dumps(d))
    pg.screenshot(path=out.replace('.json','.png'))
    print('elements',len(d),'errors',len(errs),errs[:3]);b.close()
