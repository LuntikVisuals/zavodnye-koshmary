#!/usr/bin/env python3
"""~25 s Castle gameplay video (Chrome, bot survivor chased by the bot Knight). usage: final_video.py out.mp4 [secs]"""
import os,sys,glob,shutil,subprocess
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))));D=R+'/build/chrome'
out=sys.argv[1];secs=float(sys.argv[2]) if len(sys.argv)>2 else 25;V='/tmp/p51vid';shutil.rmtree(V,ignore_errors=True)
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    ctx=b.new_context(viewport={'width':1280,'height':720},device_scale_factor=1,is_mobile=True,has_touch=True,record_video_dir=V,record_video_size={'width':1280,'height':720})
    pg=ctx.new_page();errs=[];pg.on('pageerror',lambda e:errs.append(str(e)));pg.goto('file://'+D+'/game.html');pg.wait_for_timeout(1500)
    pg.evaluate('''()=>{for(let i=0;i<10&&window.__gameBack&&window.__gameBack();i++);document.querySelectorAll('.pop,.modal').forEach(e=>e.classList.add('hidden'));const t=document.getElementById('toast');if(t)t.classList.remove('on');
     window.__noIntro=1;window.__noLoad=1;window.__noVoice=1;window.__forceMap='castle';window.__forceKiller='knight';ZK.S.sel.h='marina';
     if(!ZK.S.unl.k.includes('knight'))ZK.S.unl.k.push('knight');ZK.S.sel.k='knight';ZK.startNight('k',{});ZK.setMode('game');const G=ZK.G,k=G.you;k.bot=true;const s=G.surv[0];k.x=s.x+220;k.y=s.y;k.powCd2=0;}''')
    t0=0
    while t0<secs*1000:
        pg.wait_for_timeout(500);t0+=500
        if t0==1500: pg.evaluate("()=>{const G=ZK.G,k=G.killer,y=G.surv.find(s=>s.state==='normal')||G.surv[0];let best=null;for(const a of [0,1.57,3.14,4.71,0.8,2.4,3.9,5.5]){const x=y.x+Math.cos(a)*190,yy=y.y+Math.sin(a)*190;if(walkT(Math.floor(x/32),Math.floor(yy/32))&&los(y.x,y.y,x,yy)){best=[x,yy];break}}if(best){k.x=best[0];k.y=best[1]}k.powCd2=0;killerPower2(k)}")
        pg.evaluate("()=>{const t=document.getElementById('toast');if(t&&/Сезон 4/.test(t.textContent))t.classList.remove('on')}")
    st=pg.evaluate("()=>{const G=ZK.G;return [G.t.toFixed(1),G.surv.map(s=>s.state).join(','),G.killer.k51rage>0,(G.k51||{flags:[]}).flags.length]}")
    print('state',st,'errors',errs[:3]);ctx.close();b.close()
w=glob.glob(V+'/*.webm')[0]
ff=os.path.expanduser('~/tools/bin/ffmpeg')
subprocess.run([ff,'-y','-loglevel','error','-ss','1.6','-i',w,'-t',str(secs),'-c:v','libx264','-pix_fmt','yuv420p','-crf','23','-movflags','+faststart',out],check=True)
print('wrote',out)
