#!/usr/bin/env python3
"""Bake the NEW 5.1 generator (zz_p51_genart.js drawGen) for the engine renderer: art/props/raw/gen.png + gen_done.png
(same 48x48 window, 12x, no hard drop shadow), then run art/tools/enhance_props.py."""
import os,json,base64,subprocess
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))));RAW=R+'/art/props/raw';SC=12
subprocess.run(['python3',R+'/tools/p51/art.py','/tmp/_x.png','return document.createElement("canvas")'],check=True,stdout=subprocess.DEVNULL)
JS=r'''(SC)=>{const out={};const GG=window.G;window.G={t:0,power:false};
 const shot=(name,o)=>{const cv=document.createElement('canvas');cv.width=48*SC;cv.height=48*SC;const c=cv.getContext('2d');
  const fill0=c.fill.bind(c);c.fill=(...a)=>{const f=String(c.fillStyle);if(f==='rgba(0, 0, 0, 0.42)'||f.startsWith('rgba(120, 255, 140'))return;return fill0(...a)};
  c.setTransform(SC,0,0,SC,0,0);c.translate(-24,-24);const r0=Math.random;Math.random=()=>0.99;drawGen(c,Object.assign({tx:1,ty:1,prog:0,done:false,rep:0},o),0,false);Math.random=r0;
  out[name]=cv.toDataURL('image/png')};
 shot('gen',{});shot('gen_done',{done:true,prog:1});window.G=GG;return out}'''
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox']);pg=b.new_page()
    pg.goto('file://'+R+'/build/chrome/game.html');pg.wait_for_timeout(1200);res=pg.evaluate(JS,SC);b.close()
meta=json.load(open(RAW+'/props.json'))
for k,v in res.items():
    open(RAW+'/'+k+'.png','wb').write(base64.b64decode(v.split(',')[1]));meta[k]={'w':48,'h':48,'scale':SC}
json.dump(meta,open(RAW+'/props.json','w'),indent=1)
subprocess.run(['python3',R+'/art/tools/enhance_props.py'],check=True)
