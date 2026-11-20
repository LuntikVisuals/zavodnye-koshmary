"""Patches applied to a COPY of the game sources for the Unity build (the originals in /workspace/horror-src are never touched).
Allowed changes only:
 1) graphics detail: render-resolution caps lifted (sharper picture on high-density screens), see GFX below;
 2) generators never spawn in the map centre (spread over the rooms as before), see zz_unity_gens.js;
The native runtime supports Unicode property escapes, so the original \\p{L}\\p{N} nick check is kept as is."""
import os
HERE=os.path.dirname(os.path.abspath(__file__))
GFX_DPR='3'        # was 2
GFX_PX='4.2e6'     # was 2.6e6 (game canvas pixel budget)
def rep(js,part,old,new,log,count=1):
    s=js[part]
    n=s.count(old)
    if n!=count: raise SystemExit('patch failed in %s: expected %d, found %d: %r'%(part,count,n,old[:80]))
    js[part]=s.replace(old,new); log.append('%s: %s'%(part,old[:60]))
def apply_patches(html, js):
    log=[]
    # --- 1) graphics: resolution caps
    rep(js,'i_render.js','DPR=Math.min(devicePixelRatio||1,2)','DPR=Math.min(devicePixelRatio||1,%s)'%GFX_DPR,log)
    rep(js,'h_mini.js','const dpr=Math.min(devicePixelRatio||1,2);mgc.width','const dpr=Math.min(devicePixelRatio||1,%s);mgc.width'%GFX_DPR,log)
    rep(js,'z9_v37art.js','const dpr=Math.min(devicePixelRatio||1,2);cv.width=Math.round(innerWidth*dpr','const dpr=Math.min(devicePixelRatio||1,%s);cv.width=Math.round(innerWidth*dpr'%GFX_DPR,log)
    rep(js,'za_v372story.js','SG.dpr=Math.min(devicePixelRatio||1,2)','SG.dpr=Math.min(devicePixelRatio||1,%s)'%GFX_DPR,log)
    rep(js,'zg_v401_load.js','let d=Math.min(devicePixelRatio||1,2);','let d=Math.min(devicePixelRatio||1,%s);'%GFX_DPR,log)
    rep(js,'zg_v40b_core.js','function v40Dpr(){const d=Math.min(devicePixelRatio||1,2);const px=Math.max(1,innerWidth*innerHeight);return px*d*d>2.6e6?Math.max(1,Math.sqrt(2.6e6/px)):d}',
        'function v40Dpr(){const d=Math.min(devicePixelRatio||1,%s);const px=Math.max(1,innerWidth*innerHeight);return px*d*d>%s?Math.max(1,Math.sqrt(%s/px)):d}'%(GFX_DPR,GFX_PX,GFX_PX),log)
    # --- 2) generators: appended part (runs after every map is defined)
    js['zz_unity_gens.js']=open(os.path.join(HERE,'zz_unity_gens.js'),encoding='utf-8').read()
    log.append('zz_unity_gens.js appended')
    return html, js, log
