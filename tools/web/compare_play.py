#!/usr/bin/env python3
"""Gameplay comparison: the same map/killer/survivor in the original 4.0.1 (Chrome) and in Unity, bot playing for N seconds,
then side-by-side -> shots/compare_play/<map>_<role>.png  (not the same frame: both run in real time; same scene/setup)."""
import os, sys, time, json
os.environ['FONTCONFIG_FILE']=os.path.dirname(os.path.abspath(__file__))+'/ref/fonts.conf'
from PIL import Image, ImageDraw, ImageFont
import ww
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT=R+'/shots/compare_play'; os.makedirs(OUT,exist_ok=True)
CASES=[('pizza','s','chorist','marina'),('park','s','huntsman','artem'),('anime','k','ryuk','lida'),('winslow','s','michael','gleb'),('aqua','k','drowned','ksenia')]
SECS=float(os.environ.get('SECS','6'))
def setup_js(m,role,k,h):
    pk=('ZK.S.sel.k="%s";'%k) if role=='k' else ('ZK.S.sel.h="%s";'%h)
    return 'document.getElementById("rwPop").classList.add("hidden");window.__noIntro=1;window.__noLoad=1;window.__forceMap="%s";window.__forceKiller="%s";%sZK.startNight("%s",{});ZK.G.you.bot=true;ZK.setMode("game")'%(m,k,pk,role)
def label(img,t):
    d=ImageDraw.Draw(img);f=ImageFont.truetype(R+'/Assets/StreamingAssets/ww/fonts/Roboto-700.ttf',28)
    d.rectangle([0,0,len(t)*16+20,40],fill=(0,0,0));d.text((10,4),t,fill=(255,230,120),font=f)
# --- Unity
ww.xvfb()
uni={}
for (m,role,k,h) in CASES:
    p=ww.launch(1280,720,2,port=7820,log='logs/cmpplay.log'); w=ww.WW(7820)
    while True:
        try:
            if w.ev('typeof ZK==="object"'): break
        except RuntimeError: pass
        time.sleep(0.2)
    time.sleep(1.5)
    for st in setup_js(m,role,k,h).split(';'): w.ev(st)
    t0=time.time()
    while time.time()-t0<SECS: w.wait(5); w.ev('ZK.G.you.bot=true')
    f=OUT+'/u_%s_%s.png'%(m,role); w.skshot(f); uni[(m,role)]=f; w.quit(); p.wait(20)
# --- Chrome (original)
from playwright.sync_api import sync_playwright
org={}
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required'])
    for (m,role,k,h) in CASES:
        ctx=b.new_context(viewport={'width':1280,'height':720},device_scale_factor=2,is_mobile=True,has_touch=True)
        pg=ctx.new_page(); pg.goto('file:///workspace/ww-unity/web/orig/game.html'); pg.wait_for_timeout(1500)
        pg.evaluate('()=>{'+setup_js(m,role,k,h)+'}')
        t0=time.time()
        while time.time()-t0<SECS: pg.wait_for_timeout(250); pg.evaluate('()=>{if(ZK.G)ZK.G.you.bot=true}')
        f=OUT+'/o_%s_%s.png'%(m,role); pg.screenshot(path=f); org[(m,role)]=f; ctx.close()
    b.close()
for key in uni:
    L=Image.open(org[key]).convert('RGB').resize((1280,720),Image.LANCZOS); U=Image.open(uni[key]).convert('RGB').resize((1280,720),Image.LANCZOS)
    label(L,'Original 4.0.1 (WebView/Chrome)'); label(U,'Unity 5.0')
    s=Image.new('RGB',(2576,720),(40,40,40)); s.paste(L,(0,0)); s.paste(U,(1296,0)); s.save(OUT+'/%s_%s.png'%key)
    print('saved',OUT+'/%s_%s.png'%key)
