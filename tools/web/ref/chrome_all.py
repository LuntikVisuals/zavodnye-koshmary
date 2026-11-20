# usage: python3 chrome_all.py W H outdir  -> dumps every screen in screens.json (fresh page per screen)
import sys, json, re, os
os.environ['FONTCONFIG_FILE']=os.path.dirname(os.path.abspath(__file__))+'/fonts.conf'
from playwright.sync_api import sync_playwright
D=os.path.dirname(os.path.abspath(__file__))
DUMP=re.search(r'`(.*)`',open(D+'/dumpfn.js').read(),re.S).group(1)
SC=json.load(open(D+'/screens.json'))
W,H,out=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3];only=sys.argv[4].split(',') if len(sys.argv)>4 else None
os.makedirs(out,exist_ok=True)
with sync_playwright() as p:
    b=p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    for name,setup in SC.items():
        if only and name not in only: continue
        ctx=b.new_context(viewport={'width':W,'height':H},device_scale_factor=2,is_mobile=True,has_touch=True)
        pg=ctx.new_page();errs=[];pg.on('pageerror',lambda e:errs.append(str(e)))
        pg.goto('file:///workspace/ww-unity/web/orig/game.html');pg.wait_for_timeout(1500)
        if setup:
            try: pg.evaluate('()=>{'+setup+'}')
            except Exception as e: errs.append(str(e))
            pg.wait_for_timeout(800)
        d=pg.evaluate(DUMP);json.dump(d,open(f'{out}/{name}.json','w'))
        pg.screenshot(path=f'{out}/{name}.png');print(name,len(d),'errors',errs[:2],flush=True);ctx.close()
    b.close()
