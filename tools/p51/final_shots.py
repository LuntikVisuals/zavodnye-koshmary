#!/usr/bin/env python3
"""Patch 5.1 deliverable shots (Chrome, canvas path). usage: final_shots.py [names]  -> shots/p51/final/"""
import os,sys,base64
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))));D=R+'/build/chrome';O=R+'/shots/p51/final'
os.makedirs(O,exist_ok=True)
def bake():
    html=open(R+'/Assets/StreamingAssets/ww/index.html',encoding='utf-8').read()
    js=open(R+'/build/web/game.js',encoding='utf-8').read()
    i=html.rindex('<script>')+len('<script>')
    open(D+'/game.html','w',encoding='utf-8').write(html[:i]+'\n'+js+'\n'+html[i:])
    for d in ('music','voice'):
        t=D+'/'+d
        if not os.path.exists(t): os.symlink(R+'/Assets/StreamingAssets/ww/'+d,t)
START='''(o)=>{for(let i=0;i<10&&window.__gameBack&&window.__gameBack();i++);document.querySelectorAll('.pop,.modal').forEach(e=>e.classList.add('hidden'));
 window.__noIntro=1;window.__noLoad=1;window.__noVoice=1;window.__forceMap=o.map;window.__forceKiller=o.killer;
 ZK.S.sel.h=o.surv;ZK.S.sel.k=o.killer;if(!ZK.S.unl.k.includes(o.killer))ZK.S.unl.k.push(o.killer);if(!ZK.S.unl.h.includes(o.surv))ZK.S.unl.h.push(o.surv);
 ZK.startNight(o.role,{});ZK.setMode("game");ZK.G.you.bot=!!o.bot}'''
def page(b):
    pg=b.new_context(viewport={'width':1280,'height':720},device_scale_factor=2,is_mobile=True,has_touch=True).new_page()
    errs=[];pg.on('pageerror',lambda e:errs.append(str(e)));pg.goto('file://'+D+'/game.html');pg.wait_for_timeout(1500);return pg,errs
def start(pg,**o):
    d=dict(map='castle',role='s',killer='knight',surv='marina',bot=True);d.update(o);pg.evaluate(START,d);pg.wait_for_timeout(300);pg.evaluate("()=>{const t=document.getElementById('toast');if(t&&/Сезон 4/.test(t.textContent))t.classList.remove('on')}")
def hide(pg): pg.evaluate("()=>{const t=document.getElementById('toast');if(t&&/Сезон 4/.test(t.textContent))t.classList.remove('on')}")
SHOTS={}
def shot(f): SHOTS[f.__name__]=f;return f
@shot
def castle_loops(pg):
    start(pg,role='s',bot=False)
    u=pg.evaluate('''()=>{const src=mapCv;const s=0.5;const c=document.createElement('canvas');c.width=src.width*s;c.height=src.height*s;const x=c.getContext('2d');x.drawImage(src,0,0,c.width,c.height);
     const k=c.width/(MW*TS);x.lineWidth=3;for(const o of wwLoops()){x.strokeStyle='rgba(80,255,140,.9)';x.beginPath();x.arc(o.cx*k,o.cy*k,o.r*k,0,7);x.stroke()}
     x.fillStyle='rgba(0,0,0,.65)';x.fillRect(10,10,560,44);x.fillStyle='#bfffcf';x.font='bold 26px sans-serif';x.fillText('Замок: '+wwLoops().length+' петель для мансов (зелёные круги)',20,42);return c.toDataURL('image/png')}''')
    open(O+'/01_castle_loops.png','wb').write(base64.b64decode(u.split(',')[1]))
@shot
def castle_overview(pg):
    start(pg,role='s',bot=False)
    u=pg.evaluate('''()=>{const src=mapCv;const s=0.5;const c=document.createElement('canvas');c.width=src.width*s;c.height=src.height*s;const x=c.getContext('2d');x.drawImage(src,0,0,c.width,c.height);
     const k=c.width/(MW*TS);x.font='bold 22px sans-serif';x.textAlign='center';for(const r of (ROOMS||[])){if(r.id.indexOf('cor')>=0)continue;const cx=(r.x+r.w/2)*TS*k,cy=(r.y+r.h/2)*TS*k;const t=r.name||r.n||'';if(!t)continue;const w=x.measureText(t).width+14;x.fillStyle='rgba(0,0,0,.6)';x.fillRect(cx-w/2,cy-16,w,26);x.fillStyle='#ffe6b0';x.fillText(t,cx,cy+4)}
     return c.toDataURL('image/png')}''')
    open(O+'/00_castle_overview.png','wb').write(base64.b64decode(u.split(',')[1]))
@shot
def knight_flags(pg):
    start(pg,role='k',bot=False)
    pg.evaluate('''()=>{const G=ZK.G,k=G.you;k.x=31.5*32;k.y=22*32;k.face=0;for(const s of G.surv){s.x=70*32;s.y=40*32;s.bot=true}const E=k51();E.flags.length=0;
     E.flags.push({type:'speed',x:k.x-200,y:k.y-20,t:0,brk:0,by:k});E.flags.push({type:'hit',x:k.x+210,y:k.y-70,t:0,brk:0,by:k});E.flags.push({type:'cd',x:k.x+150,y:k.y+115,t:0,brk:0,by:k});const s=G.surv[0];s.x=k.x+230;s.y=k.y+50;s.bot=false;s.state='normal';G.msgs.length=0}''')
    pg.wait_for_timeout(250);pg.evaluate('()=>{ZK.G.msgs.length=0}');hide(pg);pg.screenshot(path=O+'/11_knight_flags.png')
@shot
def knight_plant(pg):
    start(pg,role='k',bot=False)
    pg.evaluate('''()=>{const G=ZK.G,k=G.you;k.x=20*32;k.y=36*32;for(const s of G.surv){s.x=60*32;s.y=37*32}k.powCd3=0;killerPower3(k)}''')
    pg.wait_for_timeout(1500);hide(pg);pg.screenshot(path=O+'/12_knight_plant.png')
@shot
def knight_kill(pg):
    start(pg,role='k',bot=False)
    pg.evaluate('''()=>{const G=ZK.G,k=G.you;k.x=29*32;k.y=29*32;for(const s of G.surv){s.x=60*32;s.y=37*32}const s=G.surv[0];s.x=k.x+40;s.y=k.y;s.state='stage';elimSurv(s,'stage');k.k51slash=0.4}''')
    pg.wait_for_timeout(250);hide(pg);pg.screenshot(path=O+'/13_knight_kill_blood.png')
@shot
def knight_chase(pg):
    start(pg,role='s',bot=True)
    pg.evaluate('''()=>{const G=ZK.G,k=G.killer,y=G.you;y.x=46*32;y.y=19*32;k.x=y.x-150;k.y=y.y;k.powCd2=0;killerPower2(k)}''')
    pg.wait_for_timeout(1400);hide(pg);pg.screenshot(path=O+'/14_knight_rage_chase_survivor_view.png')
@shot
def hud(pg):
    start(pg,role='s',bot=True,killer='chorist')
    pg.evaluate('''()=>{const G=ZK.G;G.gens[0].prog=1;G.gens[0].done=true;G.gensDone=1;G.gens[1].prog=0.55;G.surv[2].hp=1}''')
    pg.wait_for_timeout(2500);hide(pg);pg.screenshot(path=O+'/30_hud_castle.png')
    hide(pg);pg.screenshot(path=O+'/31_hud_closeup.png',clip={'x':0,'y':0,'width':560,'height':90})
@shot
def tasks(pg):
    start(pg,role='s',bot=False)
    pg.wait_for_timeout(1500);hide(pg);pg.screenshot(path=O+'/15_king_task.png')
names=sys.argv[1:] or list(SHOTS)
bake()
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    for n in names:
        pg,errs=page(b)
        try: SHOTS[n](pg);print('OK',n,errs[:3])
        except Exception as e: print('FAIL',n,repr(e)[:400],errs[:3])
        pg.context.close()
    b.close()
