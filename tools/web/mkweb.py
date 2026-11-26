#!/usr/bin/env python3
"""Build the program sources for the native compiler from the original sources (read-only) + platform layer.
Output: build/web/{game.js, platform.js} (inputs of tools/jsc) and Assets/StreamingAssets/ww/{index.html, music/, voice/, manifest.txt}"""
import os, re, shutil, sys, json
SRC='/workspace/horror-src'
ROOT=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
GEN=os.path.join(ROOT,'build','web');os.makedirs(GEN,exist_ok=True)
OUT=os.path.join(ROOT,'Assets','StreamingAssets','ww')
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
ns={}
exec(open(os.path.join(SRC,'build.py')).read().split('\n')[1].replace('parts=','PARTS='),ns)
PARTS=ns['PARTS']
from patches import apply_patches
os.makedirs(OUT,exist_ok=True)
html=open(os.path.join(SRC,'a.html'),encoding='utf-8').read()
html=html.replace('<div class="ver">v3.7.3</div>','<div class="ver">v4.0.1</div>')
html+= '\n</script>\n</body>\n</html>\n'
js={p:open(os.path.join(SRC,p),encoding='utf-8').read() for p in PARTS}
html,js,log=apply_patches(html,js)
open(os.path.join(OUT,'index.html'),'w',encoding='utf-8').write(html)
from patches import P51,P51_EARLY
ORDER=[q for p in PARTS if p!='n_boot.js' for q in ([p]+P51_EARLY if p=='zg_v40a_chars.js' else [p])]+['zz_unity_gens.js','zz_gfx.js']+P51+['n_boot.js']
open(os.path.join(GEN,'game.js'),'w',encoding='utf-8').write('\n'.join(js[p] for p in ORDER))
plat=os.path.join(ROOT,'web','platform')
files=sorted(f for f in os.listdir(plat) if re.match(r'p\d.*\.js$',f))
open(os.path.join(GEN,'platform.js'),'w',encoding='utf-8').write('(function(){\n'+'\n'.join('/* ==== %s ==== */\n'%f+open(os.path.join(plat,f),encoding='utf-8').read() for f in files)+'\n})();\n')
for d in ('music','voice'):
    s=os.path.join(SRC,d);t=os.path.join(OUT,d)
    if os.path.isdir(s):
        if not os.path.isdir(t) or sorted(os.listdir(s))!=sorted(f for f in os.listdir(t) if not f.endswith('.meta')):
            shutil.rmtree(t,ignore_errors=True);shutil.copytree(s,t)
# manifest (Android extracts StreamingAssets/ww to app storage on first start / after updates)
import hashlib
man=[]
for dp,dn,fn in os.walk(OUT):
    for f in sorted(fn):
        if f.endswith('.meta') or f=='manifest.txt': continue
        full=os.path.join(dp,f); rel=os.path.relpath(full,OUT).replace(os.sep,'/')
        man.append('%s\t%d\t%s'%(rel,os.path.getsize(full),hashlib.md5(open(full,'rb').read()).hexdigest()[:10]))
open(os.path.join(OUT,'manifest.txt'),'w').write('\n'.join(sorted(man))+'\n')
print('platform files',files)
for l in log: print('patch:',l)
print('ok',OUT)
