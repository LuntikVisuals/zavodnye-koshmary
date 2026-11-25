#!/usr/bin/env python3
"""Bakes prop sprites from the ORIGINAL 4.0.1 drawing code (drawObj/drawLocker/drawDoor/drawGen/drawGate) at high resolution,
without the hard drop shadows (the engine adds soft ones). Output: art/props/raw/<name>.png (+ props.json with window sizes)."""
import os, json, base64
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT=R+'/art/props/raw'; os.makedirs(OUT,exist_ok=True)
SC=12
JS=r'''
(args)=>{
 const [SC]=args; const out={};
 let seed=7; const rnd0=Math.random;
 const shot=(name,W,H,fn,sd)=>{
  const cv=document.createElement('canvas');cv.width=W*SC;cv.height=H*SC;const c=cv.getContext('2d');
  const fill0=c.fill.bind(c), fr0=c.fillRect.bind(c);
  const skip=()=>{const f=String(c.fillStyle);return f==='rgba(0, 0, 0, 0.4)'||f==='rgba(0, 0, 0, 0.45)'||f==='rgba(0, 0, 0, 0.3)'};
  c.fill=(...a)=>{if(skip())return;return fill0(...a)}; c.fillRect=(...a)=>{if(skip())return;return fr0(...a)};
  seed=sd||7; Math.random=()=>{seed=(seed*16807)%2147483647;return (seed-1)/2147483646};
  c.setTransform(SC,0,0,SC,0,0);
  try{fn(c)}catch(e){out[name]='ERR '+e.message;Math.random=rnd0;return}
  Math.random=rnd0; out[name]={W,H,png:cv.toDataURL('image/png')};
 };
 const Rf=(v)=>{const a=v.slice();let i=0;return ()=>a[(i++)%a.length]};
 // object tiles are drawn at tile (1,1) inside a 3x3-tile window then cropped to 48x48 around the tile centre
 const obj=(name,o,R,sd)=>shot(name,48,48,(c)=>{c.translate(-24,-24);drawObj(c,o,1,1,R)},sd);
 obj('table',O.TABLE,Rf([0.62,0.9]),3);
 for(let k=0;k<4;k++){shot('arcade'+k,48,48,(c)=>{c.translate(-24,-24);drawObj(c,O.ARCADE,1,1,Math.random)},[1000,90000000,76665,150000000][k])}
 obj('counter',O.COUNTER,Rf([0.3]));
 obj('crate',O.CRATE,Rf([0.5]));
 obj('vent',O.VENT,Rf([0.5]));
 obj('desk',O.DESK,Rf([0.5]));
 obj('boiler',O.BOILER,Rf([0.5]));
 obj('rack',O.RACK,Rf([0.5]),11);
 obj('prize',O.PRIZE,Rf([0.5]),5);
 shot('locker',48,48,(c)=>{c.translate(-24,-24);drawLocker(c,32,32,false)});
 shot('door',32,8,(c)=>{drawDoor(c,{vert:false,anim:0,broken:false},0,-12)});
 shot('door_broken',32,32,(c)=>{drawDoor(c,{broken:true},0,0)});
 const GG=window.G; window.G={t:0,power:false};
 try{
  shot('gen',48,48,(c)=>{c.translate(-24,-24);drawGen(c,{tx:1,ty:1,prog:0,done:false,rep:0},0,false)});
 }finally{window.G=GG}
 // floor fixtures drawn on the map canvas (same code as the original's map pass), centred in a 32x32 window
 shot('speaker',32,32,(c)=>{const px=16,py=16;c.fillStyle='#111';c.fillRect(px-7,py-9,14,18);c.fillStyle='#333';c.beginPath();c.arc(px,py-3,4.5,0,TAU);c.fill();c.beginPath();c.arc(px,py+5,2.5,0,TAU);c.fill();c.strokeStyle='#555';c.strokeRect(px-7,py-9,14,18)});
 shot('grate',32,32,(c)=>{const px=16,py=16;c.fillStyle='#0b0b0c';c.fillRect(px-11,py-8,22,16);c.strokeStyle='#5d5f62';c.lineWidth=1.6;c.strokeRect(px-11,py-8,22,16);c.fillStyle='#46484b';for(let k=-5;k<=5;k+=3.4)c.fillRect(px-9,py+k-0.7,18,1.6);c.fillStyle='#777';[[-9,-6],[9,-6],[-9,6],[9,6]].forEach(([a,b])=>{c.beginPath();c.arc(px+a,py+b,1,0,TAU);c.fill()})});
 // shutter gate (closed), as drawGate draws its panel
 shot('gate',32,64,(c)=>{const px=0,py=0,h=64;c.fillStyle='#3a3a3a';c.fillRect(px,py,32,h);for(let y=py;y<py+h;y+=8){c.fillStyle=((y-py)/8)%2?'#d4a52a':'#1a1a1a';c.fillRect(px+2,y,28,4)}});
 return out;
}'''
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    pg=b.new_page(); pg.goto('file:///workspace/ww-unity/web/orig/game.html'); pg.wait_for_timeout(1500)
    res=pg.evaluate(JS,[SC]); meta={}
    for k,v in res.items():
        if isinstance(v,str): print(k,v); continue
        open(OUT+'/'+k+'.png','wb').write(base64.b64decode(v['png'].split(',')[1])); meta[k]={'w':v['W'],'h':v['H'],'scale':SC}
    json.dump(meta,open(OUT+'/props.json','w'),indent=1); print(sorted(meta))
    b.close()
