#!/usr/bin/env python3
"""Every screen of screens.json in the Unity player (fresh save each, like the Chrome reference run), side-by-side with Chrome.
Usage: python3 test_screens.py [names,...]   -> shots/unity/<name>.png, shots/compare/<name>.png, logs/screens.json"""
import sys, os, json, time, numpy as np
from PIL import Image, ImageDraw, ImageFont
import ww
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SC=json.load(open(os.path.join(R,'tools/web/ref/screens.json')))
only=sys.argv[1].split(',') if len(sys.argv)>1 else None
os.makedirs(R+'/shots/unity',exist_ok=True);os.makedirs(R+'/shots/compare',exist_ok=True)
ww.xvfb()
res={}
def label(img,t):
    d=ImageDraw.Draw(img);f=ImageFont.truetype(R+'/Assets/StreamingAssets/ww/fonts/Roboto-700.ttf',28)
    d.rectangle([0,0,len(t)*16+20,40],fill=(0,0,0));d.text((10,4),t,fill=(255,230,120),font=f)
for name,setup in SC.items():
    if only and name not in only: continue
    log='logs/scr_%s.log'%name
    p=ww.launch(1280,720,2,port=7790,log=log,extra=['-noaudio'] if False else [])
    w=ww.WW(7790)
    t0=time.time()
    while True:
        try:
            if w.ev('typeof ZK==="object"'): break
        except RuntimeError: pass
        time.sleep(0.1)
    time.sleep(1.5); err=None
    if setup:
        try: w.ev('(()=>{'+setup+'})()')
        except Exception as e: err=str(e)[:300]
    time.sleep(0.8); w.wait(2)
    out=R+'/shots/unity/%s.png'%name; w.skshot(out); st=w.stats()
    w.quit(); p.wait(15)
    errs=[l.strip() for l in open(R+'/'+log,errors='replace') if 'WW_JS_ERR' in l or 'WW_FRAME_FAIL' in l or 'WW_SKIA' in l or 'Exception' in l]
    a=np.asarray(Image.open(out).convert('RGB')).astype(np.int16)
    refp=R+'/tools/web/ref/c1280/%s.png'%name; diff=None
    if os.path.exists(refp):
        ref=Image.open(refp).convert('RGB').resize((a.shape[1],a.shape[0]),Image.LANCZOS); b=np.asarray(ref).astype(np.int16)
        diff=float(np.abs(a-b).mean())
        L=Image.fromarray(b.astype(np.uint8)).resize((1280,720),Image.LANCZOS); U=Image.open(out).convert('RGB').resize((1280,720),Image.LANCZOS)
        label(L,'Original 4.0.1 (Chrome/WebView)'); label(U,'Unity 5.0')
        sbs=Image.new('RGB',(2560+16,720),(40,40,40)); sbs.paste(L,(0,0)); sbs.paste(U,(1296,0)); sbs.save(R+'/shots/compare/%s.png'%name)
    res[name]={'setupErr':err,'jsErrors':errs[:5],'nErr':len(errs),'meanAbsDiff':diff,'stats':{k:st.get(k) for k in ('fps','frameMs','errors','game','ui','skia')}}
    print(name,json.dumps(res[name],ensure_ascii=False)[:400],flush=True)
json.dump(res,open(R+'/logs/screens.json','w'),ensure_ascii=False,indent=1)
bad=[k for k,v in res.items() if v['nErr'] or v['setupErr']]
print('SCREENS',len(res),'with errors:',bad)
