#!/usr/bin/env python3
"""Bakes character animation frames from the game's own drawing code (same design, colours, features) at high resolution
in headless Chrome, without the ground shadow / info overlays.
Output: art/chars/raw/<id>/{idle,walk,run,downed,hurt,attack,stun,kill,ability}_*.png + frames.json.

Survivors/killers come from WW 4.0.1 (orig/game.html). The Knight (patch 5.1) is injected from zz_p51_*.js.
Skin sheets are written as <id>__<skinId>/ when --skins is passed.
"""
import os, sys, json, base64
from playwright.sync_api import sync_playwright
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT=R+'/art/chars/raw'
WANT_S=sys.argv[1].split(',') if len(sys.argv)>1 and not sys.argv[1].startswith('-') else None
WANT_K=sys.argv[2].split(',') if len(sys.argv)>2 and not sys.argv[2].startswith('-') else None
DO_SKINS='--skins' in sys.argv
SC=6
JS=r'''
(args)=>{
 try{G=Object.assign(G||{},{surv:(G&&G.surv)||[],killers:(G&&G.killers)||[],t:0,you:null,fx:(G&&G.fx)||[],role:(G&&G.role)||'k',v37:(G&&G.v37)||{proj:[],drops:[],ings:[],caul:null,rings:[],scares:[]}})}catch(e){}
 const [kind,id,SC,FR,skinId]=args;
 const cv=document.createElement('canvas');cv.width=cv.height=FR;const c=cv.getContext('2d');
 const fill0=CanvasRenderingContext2D.prototype.fill, fr0=CanvasRenderingContext2D.prototype.fillRect;
 const skip=()=>{const f=String(c.fillStyle);return f==='rgba(0, 0, 0, 0.35)'||f==='rgba(0, 0, 0, 0.45)'};
 c.fill=function(...a){if(skip())return;return fill0.apply(this,a)};
 c.fillRect=function(...a){if(skip())return;return fr0.apply(this,a)};
 if(!window.G) window.G={surv:[],killers:[],t:0,you:null,fx:[],role:'k',v37:{proj:[],drops:[],ings:[],caul:null,rings:[],scares:[]}};
 const star0=window.star; window.star=function(){};
 const out={};
 const shot=(name,fn)=>{c.setTransform(1,0,0,1,0,0);c.clearRect(0,0,FR,FR);c.setTransform(SC,0,0,SC,FR/2,FR/2);try{fn()}catch(e){out[name]='ERR '+e.message;return}out[name]=cv.toDataURL('image/png')};
 if(kind==='s'){
  let ch=HMAP[id]; if(skinId) ch=skinnedCh(id,skinId);
  const S=(o)=>Object.assign({ch,x:0,y:0,face:0,state:'normal',moving:false,sprint:false,hp:2,maxHp:2,invis:0,items:[],kind:'s'},o);
  shot('idle_0',()=>drawSurvTop(c,S({}),0));
  for(let i=0;i<8;i++)shot('walk_'+i,()=>drawSurvTop(c,S({moving:true}),(i/8)*Math.PI*2/12));
  for(let i=0;i<8;i++)shot('run_'+i,()=>drawSurvTop(c,S({moving:true,sprint:true}),(i/8)*Math.PI*2/18));
  shot('downed_0',()=>drawSurvTop(c,S({state:'downed'}),0));
  shot('hurt_0',()=>drawSurvTop(c,S({hp:1}),0));
 }else{
  let ch=KMAP[id]; if(skinId) ch=skinnedCh(id,skinId);
  const K=(o)=>Object.assign({ch,x:0,y:0,face:0,moving:false,swing:0,lunge:0,stun:0,carry:null,unseen:0,kind:'k',wipe:0,powCd:1,channel:0,mergeT:0,half:'dog',count:0,k51dash:0,k51slash:0,k51rage:0,k51plant:null},o);
  shot('idle_0',()=>drawKillTop(c,K({}),0));
  for(let i=0;i<8;i++)shot('walk_'+i,()=>drawKillTop(c,K({moving:true}),(i/8)*Math.PI*2/9));
  for(let i=0;i<6;i++)shot('attack_'+i,()=>drawKillTop(c,K({swing:0.25*(1-i/6)}),0));
  shot('stun_0',()=>drawKillTop(c,K({stun:1}),0));
  for(let i=0;i<6;i++)shot('kill_'+i,()=>drawKillTop(c,K({swing:0.25*(1-i/6),wipe:1,lunge:0.2}),0));
  shot('ability_0',()=>drawKillTop(c,K({channel:1,channelMax:1,powCd:0}),0));
  if(id==='knight'){
   shot('ability_dash',()=>drawKillTop(c,K({k51dash:1,moving:true}),0));
   shot('ability_slash_0',()=>drawKillTop(c,K({k51slash:0.35}),0));
   shot('ability_slash_1',()=>drawKillTop(c,K({k51slash:0.18}),0));
   shot('ability_slash_2',()=>drawKillTop(c,K({k51slash:0.02}),0));
   shot('ability_rage',()=>drawKillTop(c,K({k51rage:1}),0));
  }
 }
 window.star=star0;
 return out;
}'''
def inject_knight(pg):
    for rel in ('tools/web/zz_p51_cfg.js','tools/web/zz_p51_kdata.js','tools/web/zz_p51_knightart.js'):
        src=open(os.path.join(R,rel),encoding='utf-8').read()
        if rel.endswith('cfg.js'): src=src.replace('const WW51=','window.WW51=',1)
        pg.add_script_tag(content=src)
    ok=pg.evaluate('()=>!!(KMAP&&KMAP.knight&&typeof k51DrawTop==="function")')
    print('knight inject',ok)
    return ok

def colors_of(pg,kind,cid,skin=None):
    return pg.evaluate('''(a)=>{
      const [kind,id,skin]=a; let c=(kind==="s"?HMAP:KMAP)[id];
      if(skin) c=skinnedCh(id,skin);
      return {col:c.col,col2:c.col2,skin:c.skin||null,hair:c.hair||null,eye:c.eye||null};
    }''',[kind,cid,skin])

def write_res(cid,res,ch,kind,FR,skin=None):
    key=cid if not skin else cid+'__'+skin
    d=OUT+'/'+key; os.makedirs(d,exist_ok=True)
    n=0
    for k,v in res.items():
        if not isinstance(v,str): continue
        if v.startswith('ERR'): print(key,k,v); continue
        open(os.path.join(d,k+'.png'),'wb').write(base64.b64decode(v.split(',',1)[1])); n+=1
    return key,n,{'kind':kind,'frame':FR,'scale':SC,'anims':sorted(set(k.rsplit('_',1)[0] for k in res if isinstance(res[k],str) and not res[k].startswith('ERR'))),'colors':ch,'skin':skin}

with sync_playwright() as pw:
    b=pw.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    pg=b.new_page(); pg.goto('file:///workspace/ww-unity/web/orig/game.html'); pg.wait_for_timeout(1500)
    lists=pg.evaluate('()=>({S:Object.keys(HMAP),K:Object.keys(KMAP),skins:Object.keys(SKINS)})')
    SURV=WANT_S if WANT_S is not None else lists['S']
    KILL=WANT_K if WANT_K is not None else lists['K']
    print('survivors',SURV); print('killers',KILL)
    meta={}
    if os.path.exists(OUT+'/frames.json'):
        meta=json.load(open(OUT+'/frames.json'))
    if 'knight' in (KILL or []):
        inject_knight(pg)
    # bases (4.0.1 + knight if injected)
    for kind,ids,FR in (('s',SURV,256),('k',KILL,448)):
        have=set(lists['S' if kind=='s' else 'K'])
        if kind=='k' and pg.evaluate('()=>!!(KMAP&&KMAP.knight)'): have.add('knight')
        for cid in ids:
            if cid not in have:
                print('SKIP',cid,'(not in game)'); continue
            res=pg.evaluate(JS,[kind,cid,SC,FR,None]); ch=colors_of(pg,kind,cid)
            key,n,info=write_res(cid,res,ch,kind,FR); meta[key]=info; print(key,n,'frames')
    if DO_SKINS:
        skins=pg.evaluate('()=>Object.keys(SKINS).map(id=>({id,side:SKINS[id].side,ch:SKINS[id].ch}))')
        for sk in skins:
            kind='s' if sk['side'] in ('s','h') else 'k'; FR=256 if kind=='s' else 448
            if WANT_S is not None and kind=='s' and sk['ch'] not in SURV: continue
            if WANT_K is not None and kind=='k' and sk['ch'] not in KILL: continue
            try:
                res=pg.evaluate(JS,[kind,sk['ch'],SC,FR,sk['id']]); ch=colors_of(pg,kind,sk['ch'],sk['id'])
                key,n,info=write_res(sk['ch'],res,ch,kind,FR,sk['id']); meta[key]=info; print(key,n,'frames')
            except Exception as e:
                print('skin fail',sk,e)
    b.close()
json.dump(meta,open(OUT+'/frames.json','w'),indent=1)
print('done',len(meta),'sheets')
# readable attack/kill/hurt pass (idempotent via _unpunched unless --resnap)
import subprocess
punch=os.path.join(os.path.dirname(os.path.abspath(__file__)),'punch_attacks.py')
ids=[k for k in meta if '__' not in k]
# also punch just-baked skins when --skins
if DO_SKINS:
    ids=list(meta)
if ids:
    subprocess.check_call([sys.executable, punch, '--resnap', ','.join(ids)])
