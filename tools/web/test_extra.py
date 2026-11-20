#!/usr/bin/env python3
"""Extra checks in the Unity player (expression eval only): generator spots per map + gens used in real rounds (never in the
centre zone), notes count, voices + music records play, save migration (old JSON incl. unknown keys), clean quit (exit code 0)."""
import ww, json, os, sys, time, shutil
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PORT=7795; out={}
ww.xvfb()
def boot(fresh=True,datadir=None,log='logs/extra.log'):
    p=ww.launch(1280,720,1,port=PORT,log=log,fresh=fresh,datadir=datadir); w=ww.WW(PORT)
    while True:
        try:
            if w.ev('typeof ZK==="object"'): break
        except RuntimeError: pass
        time.sleep(0.2)
    w.wait(20); return p,w
inC=lambda x,y: 21<=x<43 and 13<=y<27
MAPS=['pizza','park','anime','winslow','aqua']
p,w=boot()
# 1) generators
out['GEN_T']={m:w.ev('MAPS.%s.GEN_T'%m) for m in MAPS}; out['moves']=w.ev('window.__wwGenMoves')
used={m:set() for m in MAPS}; bad=[]
for m in MAPS:
    for i in range(6):   # several rounds per map (the game picks a subset of the spots)
        w.ev('window.__noIntro=1'); w.ev('window.__forceMap="%s"'%m); w.ev('ZK.startNight("s",{})')
        n=w.ev('ZK.G.gens.length')
        for k in range(n):
            x=w.ev('ZK.G.gens[%d].tx'%k); y=w.ev('ZK.G.gens[%d].ty'%k); used[m].add((x,y))
            if inC(x,y): bad.append((m,x,y))
        w.ev('ZK.setMode("menu")')
out['roundGens']={m:sorted(v) for m,v in used.items()}; out['gensInCentre']=bad
print('GEN_T',out['GEN_T']); print('moves',out['moves']); print('used in rounds',out['roundGens']); print('IN CENTRE:',bad)
# 2) notes
out['notes']={'NOTES':w.ev('NOTES.length'),'ZK.NOTES':w.ev('ZK.NOTES.length'),'saved':w.ev('ZK.S.notes.length')}; print('notes',out['notes'])
# 3) audio
w.ev('AU.init()')
r=w.ev('v38PlayLine("j_hit1",1).txt')   # the game's own call (top-level let is not visible to the test eval, so probe separately)
vo={}
for vid in ['j_hit1','e_catch1','e_win','j_box']:
    w.ev('window.__va=new Audio("voice/%s.ogg")'%vid); w.ev('__va.play()&&1'); w.wait(60)
    vo[vid]={'t':w.ev('__va.currentTime'),'dur':w.ev('__va.duration'),'err':w.ev('__va.error')}; w.ev('__va.pause()')
out['voice']={'txt':r,'probe':vo}
recs={}
for rid in ['r_imbox','r_weasel','r_fairy','r_gone','r_rag','r_carnies','r_pumpkin']:
    w.ev('REC.preview=null'); w.ev('recPreview("%s")'%rid); w.wait(100)
    w.wait(100)
    recs[rid]={'b64':bool(w.ev('!!(window.WWREC&&window.WWREC.%s)'%rid)),'err':w.ev('!!REC.err.%s'%rid),'preview':w.ev('REC.preview&&REC.preview.id'),
               't':w.ev('REC.el&&REC.el.currentTime'),'dur':w.ev('REC.el&&REC.el.duration'),'paused':w.ev('REC.el&&REC.el.paused'),'elErr':w.ev('REC.el&&REC.el.error')}
    w.ev('recPause()')
out['records']=recs; print('voice',out['voice']); print('records',recs)
st=w.stats(); out['stats']=st; print('stats errors',st.get('errors'))
w.quit(); out['quitRc']=p.wait(20); print('quit rc',out['quitRc'])
# 4) save migration
dd=os.path.join(R,'logs','data_mig'); shutil.rmtree(dd,ignore_errors=True); os.makedirs(dd)
src=json.load(open(os.path.join(R,'logs/data_7790/ww_localstorage.json')))
s=json.loads(src['zavodnye_koshmary_v1']); s['coins']=12345; s['zzUnknownFuture']={'a':[1,2,3],'b':'тест'}; s['notes']=[0,1,2]
src['zavodnye_koshmary_v1']=json.dumps(s,ensure_ascii=False); src['zk_some_unknown_key']='keep-me'
json.dump(src,open(os.path.join(dd,'ww_localstorage.json'),'w'),ensure_ascii=False)
p,w=boot(fresh=False,datadir=dd,log='logs/extra_mig.log')
v={'coins':w.ev('ZK.S.coins'),'notes':w.ev('ZK.S.notes.length'),'unk':w.ev('JSON.stringify(ZK.S.zzUnknownFuture)')}
w.ev('ZK.S.coins=ZK.S.coins+1'); w.ev('ZK.save()'); w.wait(60); w.quit(); rc2=p.wait(20)
d2=json.load(open(os.path.join(dd,'ww_localstorage.json'))); s2=json.loads(d2['zavodnye_koshmary_v1'])
out['migration']={'loaded':v,'afterSave':{'coins':s2.get('coins'),'unknownInSave':s2.get('zzUnknownFuture'),'unknownLsKey':d2.get('zk_some_unknown_key')},'quitRc':rc2}
print('MIG',out['migration'])
json.dump(out,open(os.path.join(R,'logs/extra.json'),'w'),ensure_ascii=False,indent=1,default=list)
