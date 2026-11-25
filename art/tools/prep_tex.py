#!/usr/bin/env python3
"""Surface textures for the engine renderer: ambientCG CC0 sets (art/src/acg) -> Assets/Gfx/Resources/gfx/tex/<name>_c.png + _n.png.
Colour is converted to a neutral (desaturated, mid-grey normalised) albedo when tinted at runtime, otherwise kept."""
import os, numpy as np
from PIL import Image, ImageFilter
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC=R+'/art/src/acg'; OUT=R+'/Assets/Gfx/Resources/gfx/tex'
def load(id,kind): 
    import glob; f=glob.glob(f'{SRC}/{id}/{id}_*_{kind}.jpg'); return Image.open(f[0]).convert('RGB')
def save(name,c,n,size):
    c.resize((size,size),Image.LANCZOS).save(f'{OUT}/{name}_c.png'); n.resize((size,size),Image.LANCZOS).save(f'{OUT}/{name}_n.png')
def neutral(img,keep=0.0,mean=0.62):
    a=np.asarray(img).astype(np.float32)/255; g=a.mean(2,keepdims=True); a=g*(1-keep)+a*keep
    a=a*(mean/max(1e-3,a.mean())); return Image.fromarray((np.clip(a,0,1)*255).astype(np.uint8))
def ao(c,id,amt=0.6):
    import glob; f=glob.glob(f'{SRC}/{id}/{id}_*_AmbientOcclusion.jpg')
    if not f: return c
    o=np.asarray(Image.open(f[0]).convert('L').resize(c.size)).astype(np.float32)/255
    a=np.asarray(c).astype(np.float32)*(1-amt+amt*o[...,None]); return Image.fromarray(np.clip(a,0,255).astype(np.uint8))
SETS={ # name: (ambientCG id, size, neutral?)
 'checker':('Tiles074',512,False),'concrete':('Concrete042A',512,True),'woodstage':('WoodFloor043',512,False),'hall':('WoodFloor041',512,False),
 'carpet':('Carpet012',512,True),'carpet2':('Carpet012',512,True),'tile':('Tiles107',512,True),'office':('Carpet016',512,True),'party':('Carpet008',512,True),
 'brick':('Bricks097',512,False),'plaster':('PaintedPlaster010',512,False),'capstone':('Concrete044A',512,True),
 'metal':('Metal032',512,True),'paintmetal':('PaintedMetal009',512,False),'wood':('Wood051',512,False),'rust':('Rust009',512,False),'fabric':('Fabric030',512,True)}
os.makedirs(OUT,exist_ok=True)
for name,(id,size,neu) in SETS.items():
    c=ao(load(id,'Color'),id); n=load(id,'NormalGL')
    if neu: c=neutral(c)
    save(name,c,n,size); print(name,id)
# wallpaper (self-made): vertical damask-like stripes on plaster relief, neutral grey for tinting
pl=np.asarray(load('PaintedPlaster017','Color').resize((512,512))).astype(np.float32).mean(2)/255
x=np.arange(512)[None,:].repeat(512,0); y=np.arange(512)[:,None].repeat(512,1)
stripe=((x%64)<24).astype(np.float32); orn=(np.sin(x/64*2*np.pi*3)*np.sin(y/64*2*np.pi)>0.6).astype(np.float32)*(1-stripe)
v=0.55+0.18*stripe-0.10*orn; v=v*(0.85+0.3*(pl-pl.mean()))
grime=np.asarray(Image.fromarray((np.random.RandomState(7).rand(64,64)*255).astype(np.uint8)).resize((512,512),Image.BICUBIC)).astype(np.float32)/255
v*=0.8+0.25*grime; v[400:,:]*=np.linspace(1,0.65,112)[:,None]  # water stain towards the floor
Image.fromarray((np.clip(v,0,1)*255).astype(np.uint8)).convert('RGB').save(OUT+'/wallpaper_c.png')
load('PaintedPlaster017','NormalGL').resize((512,512)).save(OUT+'/wallpaper_n.png')
print('wallpaper')
