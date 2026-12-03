#!/usr/bin/env python3
"""Prop textures for the engine renderer from the baked original prop drawings (art/props/raw): same shapes/colours plus
material detail (wood grain, brushed/scratched metal, cloth weave, plastic), bevels, grime, soft contact shadow,
height -> normal map and emission masks for screens/lamps. -> Assets/Gfx/Resources/gfx/props/<name>_c/_n/_e.png"""
import os, json, numpy as np
from PIL import Image
from scipy import ndimage as nd
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW=R+'/art/props/raw'; OUT=R+'/Assets/Gfx/Resources/gfx/props'; os.makedirs(OUT,exist_ok=True)
meta=json.load(open(RAW+'/props.json')); PX=4   # output texels per game px
def hexc(h): h=h.lstrip('#'); h=''.join(c*2 for c in h) if len(h)==3 else h; return np.array([int(h[i:i+2],16) for i in (0,2,4)],np.float32)/255
def noise(shape,scale,seed,ax=(1,1)):
    r=np.random.default_rng(seed); n=r.standard_normal((shape[0]//max(1,int(scale*ax[0]))+3,shape[1]//max(1,int(scale*ax[1]))+3)).astype(np.float32)
    z=nd.zoom(n,(max(1,int(scale*ax[0])),max(1,int(scale*ax[1]))),order=3); return z[:shape[0],:shape[1]]
WOOD=['#7a5530','#4a3018','#6a4026','#3a2214','#4a3020','#5e3c28','#8a5a30','#3a2a20','#2a2420','#4a4038']
METAL=['#0b0b0c','#5d5f62','#46484b','#777','#3a3a3a','#1a1a1a','#5a6266','#9aa6aa','#3d4c58','#55697a','#222c33','#1a2228','#aab','#4a4436','#2e4a32','#222','#555','#666','#111','#333','#d4a52a']
PLAST=['#24124a','#3a1f7a','#3a2a50','#6a5a90']
CLOTH=['#c22','#eee']
EMIS={'arcade':['#3f8','#f4a','#4cf','#fc4'],'desk':['#2a6a6a'],'lantern':['#ffcc70'],'fire':['#ff7a1a','#ffd04a'],'firepl':['#ff7a1a','#ffd04a']}
def mask(rgb,solid,hs,tol=0.05): 
    m=np.zeros(solid.shape,bool)
    for h in hs: m|=(np.abs(rgb-hexc(h)[None,None,:]).max(2)<tol)
    return m&solid
def enhance(name,img,seed):
    a=np.asarray(img).astype(np.float32)/255; rgb=a[...,:3].copy(); al=a[...,3]; H,W=al.shape; solid=al>0.5
    # recolour (generator done variant shares the drawing)
    q=(rgb*31).astype(np.int32); key=q[...,0]*1024+q[...,1]*32+q[...,2]; key[~solid]=-1
    height=np.zeros((H,W),np.float32); edge=np.zeros((H,W),np.float32)
    # per-island bevel is O(colours × pixels); skip it on large overlay sheets (moat, ferris, rails)
    if H*W <= 1_200_000:
        for k in np.unique(key):
            if k<0: continue
            lab,n=nd.label(key==k)
            for i in range(1,n+1):
                r=lab==i
                if r.sum()<30: continue
                d=nd.distance_transform_edt(r); dm=max(1.0,d.max())
                height=np.maximum(height,np.clip(d/min(dm,10.0),0,1)*min(1.0,0.4+dm/60))   # bevelled plateaus
                edge=np.maximum(edge,np.where(r,np.exp(-d/3),0))
    else:
        d=nd.distance_transform_edt(solid); height=np.clip(d/14,0,1); edge=np.where(solid,np.exp(-d/3),0)
    gd=nd.distance_transform_edt(solid); height=height*0.5+np.clip(gd/14,0,1)*0.7
    det=np.ones((H,W),np.float32); bump=np.zeros((H,W),np.float32)
    wood=mask(rgb,solid,WOOD,0.04); metal=mask(rgb,solid,METAL,0.04); plast=mask(rgb,solid,PLAST,0.04); cloth=mask(rgb,solid,CLOTH,0.08)
    # wood: long grain + rings + knots, direction along the longer side of the prop
    along=(1,12) if name!='door_broken' else (8,8)
    grain=noise((H,W),3,seed,along)*0.6+np.sin(np.arange(H)[:,None]*0.9+noise((H,W),20,seed+1)*3)*0.4
    det=np.where(wood,1+0.13*grain,det); bump+=wood*0.05*grain
    planks=(np.arange(H)[:,None]%(10*PX)<2)&wood; det=np.where(planks,det*0.7,det); bump-=planks*0.06
    # metal: brushed streaks, scratches, rust/grime speckle
    brushed=noise((H,W),2,seed+2,(1,10))
    scratch=(np.abs(nd.gaussian_filter(np.random.default_rng(seed+3).standard_normal((H,W)).astype(np.float32),(0.5,6)))>0.32).astype(np.float32)
    grime=np.clip(noise((H,W),10,seed+4),0,None)
    det=np.where(metal,1+0.06*brushed+0.10*scratch-0.18*grime*0.6,det); bump+=metal*(0.015*brushed-0.03*scratch)
    rust=metal&(noise((H,W),6,seed+5)>1.2); rgb=np.where(rust[...,None],rgb*0.6+np.array([0.35,0.16,0.06])*0.4,rgb)
    # rivets on large metal surfaces
    if name in ('gen','gen_done','locker','counter','vent','gate'):
        for yy in range(2*PX*3,H-2*PX*3,9*PX*3):
            for xx in (int(W*0.2),int(W*0.8)):
                if metal[yy,xx]:
                    y0,x0=np.ogrid[:H,:W]; rr=np.sqrt((y0-yy)**2+(x0-xx)**2); dome=np.clip(1-rr/(1.2*PX*3),0,1)
                    bump+=dome*0.25; det*=1+0.25*dome
    # plastic: smooth with faint mottling and a glossy top edge
    det=np.where(plast,1+0.04*noise((H,W),8,seed+6),det)
    # cloth: weave + soft creases
    wv=(np.sin(np.arange(W)[None,:]*1.4)*np.sin(np.arange(H)[:,None]*1.4))*0.5+noise((H,W),2,seed+7)*0.5
    cr=noise((H,W),24,seed+8); det=np.where(cloth,(1+0.08*wv)*(1+0.08*cr),det); bump+=cloth*(0.02*wv+0.08*cr)
    # general grime / dust and edge wear
    det*=1+0.04*noise((H,W),4,seed+9)
    ao=1-0.32*edge*solid
    out=np.clip(rgb*det[...,None]*ao[...,None],0,1)
    # emission (screens, buttons)
    emis=np.zeros((H,W,3),np.float32)
    base=name.rstrip('0123456789')
    if base in EMIS:
        m=mask(a[...,:3],solid,EMIS[base],0.06)
        if base=='arcade': m=mask(a[...,:3]*(1/0.75),solid,EMIS[base],0.2)|m   # the screen is drawn at 75% over black
        scan=0.75+0.25*(np.arange(H)[:,None]%(PX*3)<PX*3/2)
        emis[m]=a[...,:3][m]*1.1
        if base=='arcade': emis*=scan[...,None]
        out[m]=out[m]*0.85
    red=mask(a[...,:3],solid,['#e33','#ff4'],0.06)
    if base=='arcade': emis[red]=a[...,:3][red]*0.7
    h=height+bump
    h=nd.gaussian_filter(h,0.8)
    gy,gx=np.gradient(h); s=7.0
    n=np.dstack([-gx*s,gy*s,np.ones_like(h)]); n/=np.linalg.norm(n,axis=2,keepdims=True)
    nrm=n*0.5+0.5; nrm[~(al>0.02)]=[0.5,0.5,1]
    # soft contact shadow under the prop (the original's hard one was skipped when baking)
    sc=img.size[0]/ (meta[name]['w'])
    sh=nd.shift(al,(4*sc*0.5,2*sc*0.5),order=1); sh=nd.gaussian_filter(sh,2.2*sc*0.5)*0.55
    if name in ('door','door_broken'): sh*=0.6
    A=al+sh*(1-al); C=np.where(al[...,None]>0.001,out,0)*al[...,None]/np.maximum(A,1e-4)[...,None]
    w=meta[name]['w']*PX; hh=meta[name]['h']*PX
    rs=lambda x: np.asarray(Image.fromarray(x).resize((w,hh),Image.LANCZOS))
    return rs((np.dstack([np.clip(C,0,1),A])*255).astype(np.uint8)), rs((nrm*255).astype(np.uint8)), rs((np.clip(emis,0,1)*255).astype(np.uint8))
raw={}
for k in meta:
    im=Image.open(f'{RAW}/{k}.png').convert('RGBA')
    scale=4 if meta[k]['w']*meta[k]['h']>200*200 else 8
    raw[k]=im.resize((meta[k]['w']*scale,meta[k]['h']*scale),Image.LANCZOS)
# generator 'done' variant: the original only swaps the body colour
if 'gen_done' not in raw:  # 5.1 bakes gen_done itself (tools/p51/bake_gen.py)
    g=np.asarray(raw['gen']).copy(); m=(np.abs(g[...,:3].astype(int)-[0x4a,0x44,0x36]).max(2)<4); g[m,:3]=[0x2e,0x4a,0x32]
    raw['gen_done']=Image.fromarray(g); meta['gen_done']=meta['gen']
for i,(k,img) in enumerate(sorted(raw.items())):
    dest=f'{OUT}/{k}_c.png'
    src=f'{RAW}/{k}.png'
    if os.path.exists(dest) and os.path.getmtime(dest)>=os.path.getmtime(src):
        print(k,'skip'); continue
    c,n_,e=enhance(k,img,i*13+1)
    Image.fromarray(c,'RGBA').save(dest); Image.fromarray(n_).save(f'{OUT}/{k}_n.png')
    if e.max()>8: Image.fromarray(e).save(f'{OUT}/{k}_e.png')
    print(k,c.shape,'emis' if e.max()>8 else '', flush=True)
# generator lamp: a small glass dome; colour comes from _EmisColor at runtime
S=64; y,x=np.mgrid[:S,:S]; r=np.sqrt((x-S/2+.5)**2+(y-S/2+.5)**2)/(S/2); d=np.clip(1-r,0,1)
al=np.clip((1-r)*8,0,1); hgt=np.sqrt(np.clip(1-r*r,0,1)); gy,gx=np.gradient(hgt); n=np.dstack([-gx*20,gy*20,np.ones_like(hgt)]); n/=np.linalg.norm(n,axis=2,keepdims=True)
col=np.dstack([np.full((S,S),0.25)]*3)+0.5*np.exp(-((x-S*0.38)**2+(y-S*0.38)**2)/40)[...,None]
Image.fromarray((np.dstack([np.clip(col,0,1),al])*255).astype(np.uint8),'RGBA').save(f'{OUT}/genlamp_c.png')
Image.fromarray(((n*0.5+0.5)*255).astype(np.uint8)).save(f'{OUT}/genlamp_n.png')
Image.fromarray((np.dstack([np.clip(hgt*1.1,0,1)]*3)*255).astype(np.uint8)).save(f'{OUT}/genlamp_e.png')
