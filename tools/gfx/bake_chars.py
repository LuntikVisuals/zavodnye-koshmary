#!/usr/bin/env python3
"""Bakes character animation frames from the ORIGINAL 4.0.1 drawing code (same design, colours, features) at high resolution
in headless Chrome, without the ground shadow / info overlays. Output: art/chars/raw/<id>/<anim>_<i>.png (+ frames.json)."""
import os, sys, json, base64
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT=R+'/art/chars/raw'
SURV=sys.argv[1].split(',') if len(sys.argv)>1 else ['marina','artem']
KILL=sys.argv[2].split(',') if len(sys.argv)>2 else ['chorist']
SC=6
JS=r'''
(args)=>{
 const [kind,id,SC,FR]=args;
 const cv=document.createElement('canvas');cv.width=cv.height=FR;const c=cv.getContext('2d');
 const fill0=CanvasRenderingContext2D.prototype.fill, fr0=CanvasRenderingContext2D.prototype.fillRect;
 const skip=()=>{const f=String(c.fillStyle);return f==='rgba(0, 0, 0, 0.35)'||f==='rgba(0, 0, 0, 0.45)'};
 c.fill=function(...a){if(skip())return;return fill0.apply(this,a)};
 c.fillRect=function(...a){if(skip())return;return fr0.apply(this,a)};
 const star0=window.star; window.star=function(){};
 const out={};
 const shot=(name,fn)=>{c.setTransform(1,0,0,1,0,0);c.clearRect(0,0,FR,FR);c.setTransform(SC,0,0,SC,FR/2,FR/2);try{fn()}catch(e){out[name]='ERR '+e.message;return}out[name]=cv.toDataURL('image/png')};
 if(kind==='s'){
  const ch=HMAP[id];
  const S=(o)=>Object.assign({ch,x:0,y:0,face:0,state:'normal',moving:false,sprint:false,hp:2,maxHp:2,invis:0,items:[],kind:'s'},o);
  shot('idle_0',()=>drawSurvTop(c,S({}),0));
  for(let i=0;i<8;i++)shot('walk_'+i,()=>drawSurvTop(c,S({moving:true}),(i/8)*Math.PI*2/12));
  for(let i=0;i<8;i++)shot('run_'+i,()=>drawSurvTop(c,S({moving:true,sprint:true}),(i/8)*Math.PI*2/18));
  shot('downed_0',()=>drawSurvTop(c,S({state:'downed'}),0));
 }else{
  const ch=KMAP[id];
  const K=(o)=>Object.assign({ch,x:0,y:0,face:0,moving:false,swing:0,lunge:0,stun:0,carry:null,unseen:0,kind:'k',wipe:0},o);
  shot('idle_0',()=>drawKillTop(c,K({}),0));
  for(let i=0;i<8;i++)shot('walk_'+i,()=>drawKillTop(c,K({moving:true}),(i/8)*Math.PI*2/9));
  for(let i=0;i<6;i++)shot('attack_'+i,()=>drawKillTop(c,K({swing:0.25*(1-i/6)}),0));
  shot('stun_0',()=>drawKillTop(c,K({stun:1}),0));
 }
 window.star=star0;
 return out;
}'''
with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    pg=b.new_page(); pg.goto('file:///workspace/ww-unity/web/orig/game.html'); pg.wait_for_timeout(1500)
    meta={}
    for kind,ids,FR in (('s',SURV,256),('k',KILL,448)):
        for cid in ids:
            res=pg.evaluate(JS,[kind,cid,SC,FR]); d=OUT+'/'+cid; os.makedirs(d,exist_ok=True)
            ch=pg.evaluate('(a)=>{const c=(a[0]==="s"?HMAP:KMAP)[a[1]];return {col:c.col,col2:c.col2,skin:c.skin||null,hair:c.hair||null,eye:c.eye||null}}',[kind,cid])
            for k,v in res.items():
                if v.startswith('ERR'): print(cid,k,v); continue
                open(d+'/'+k+'.png','wb').write(base64.b64decode(v.split(',')[1]))
            meta[cid]={'kind':kind,'frame':FR,'scale':SC,'anims':sorted(set(k.rsplit('_',1)[0] for k in res)),'colors':ch}
            print(cid,len(res),'frames')
    b.close()
old=json.load(open(OUT+'/frames.json')) if os.path.exists(OUT+'/frames.json') else {}
old.update(meta); json.dump(old,open(OUT+'/frames.json','w'),indent=1)
