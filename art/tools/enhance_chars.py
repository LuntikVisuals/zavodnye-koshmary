#!/usr/bin/env python3
"""Character sheets for the engine renderer from the baked original frames (art/chars/raw):
same shapes/colours, plus material detail (cloth weave, hair strands, skin), per-part volume (height -> normal map),
contact AO at part edges and an emission mask for glowing eyes. -> Assets/Gfx/Resources/gfx/chars/<id>_c/_n/_e.png + <id>.json"""
import os, sys, json, glob, numpy as np
from PIL import Image
from scipy import ndimage as nd
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW=R+'/art/chars/raw'; OUT=R+'/Assets/Gfx/Resources/gfx/chars'; os.makedirs(OUT,exist_ok=True)
meta=json.load(open(RAW+'/frames.json'))
rng=np.random.default_rng(7)
def hexc(h): h=h.lstrip('#'); h=''.join(c*2 for c in h) if len(h)==3 else h; return np.array([int(h[i:i+2],16) for i in (0,2,4)],np.float32)/255
def noise(shape,scale,seed):
    r=np.random.default_rng(seed); n=r.standard_normal((shape[0]//scale+2,shape[1]//scale+2)).astype(np.float32)
    return np.asarray(Image.fromarray(n).resize((shape[1],shape[0]),Image.BICUBIC)) if False else nd.zoom(n,scale,order=3)[:shape[0],:shape[1]]
def enhance(img,colors,seed,out_px):
    a=np.asarray(img).astype(np.float32)/255; rgb=a[...,:3]; al=a[...,3]; H,W=al.shape
    solid=al>0.5
    # regions: identical (quantised) colours, connected
    q=(rgb*31).astype(np.int32); key=q[...,0]*1024+q[...,1]*32+q[...,2]; key[~solid]=-1
    height=np.zeros((H,W),np.float32); edge=np.zeros((H,W),np.float32)
    for k in np.unique(key):
        if k<0: continue
        m=key==k; lab,n=nd.label(m)
        for i in range(1,n+1):
            r=lab==i; cnt=r.sum()
            if cnt<12: continue
            d=nd.distance_transform_edt(r); dm=max(1.0,d.max())
            height=np.maximum(height,np.sqrt(np.clip(d/dm,0,1))*min(1.0,0.35+dm/40))
            edge=np.maximum(edge,np.where(r,np.exp(-d/2.5),0))
    gd=nd.distance_transform_edt(solid); height=height*0.7+np.sqrt(np.clip(gd/max(1,gd.max()),0,1))*0.6
    height=nd.gaussian_filter(height,1.2)
    # material detail
    cloth=[hexc(colors['col'])]+([hexc(colors['col2'])] if colors.get('col2') else [])
    def near(c,tol=0.16): return (np.abs(rgb-c[None,None,:]).max(2)<tol)&solid
    def nearShade(c):  # also matches the shaded variants the original draws (shade(col,-.1..-.45))
        m=near(c)
        for f in (0.9,0.8,0.75,0.65,0.6,0.55): m|=near(c*f,0.05)
        return m
    weave=(np.sin(np.arange(W)[None,:]*1.9)*np.sin(np.arange(H)[:,None]*1.9))*0.5+noise((H,W),2,seed)*0.6
    det=np.ones((H,W),np.float32); bump=np.zeros((H,W),np.float32)
    for c in cloth:
        m=nearShade(c); det=np.where(m,1+0.07*weave+0.05*noise((H,W),6,seed+1),det); bump+=m*0.025*weave
        # folds: low-frequency creases
        f=noise((H,W),14,seed+2); det=np.where(m,det*(1+0.10*f),det); bump+=m*0.06*f
    if colors.get('hair'):
        m=nearShade(hexc(colors['hair']))
        strands=noise((H,W*8),1,seed+3); strands=nd.zoom(strands,(1,1/8),order=1)[:H,:W] if False else nd.gaussian_filter(rng.standard_normal((H,W)).astype(np.float32),(0.6,4.0))*3
        det=np.where(m,1+0.18*strands,det); bump+=m*0.05*strands
    if colors.get('skin'):
        m=near(hexc(colors['skin'])); det=np.where(m,1+0.03*noise((H,W),5,seed+4),det)
    gen=noise((H,W),3,seed+5); det*=1+0.035*gen; bump+=0.02*gen
    ao=1-0.28*edge*solid
    out=np.clip(rgb*det[...,None]*ao[...,None],0,1)
    h=height+bump
    gy,gx=np.gradient(h); s=5.5
    n=np.dstack([-gx*s,gy*s,np.ones_like(h)]); n/=np.linalg.norm(n,axis=2,keepdims=True)
    nrm=(n*0.5+0.5); nrm[~(al>0.02)]=[0.5,0.5,1]
    emis=np.zeros((H,W,3),np.float32)
    if colors.get('eye'):
        e=hexc(colors['eye']); m=(np.abs(rgb-e[None,None,:]).max(2)<0.22)&(rgb.max(2)>0.6)&solid
        emis[m]=rgb[m]
    # premultiply-safe edges: keep colour under semi-transparent edge pixels
    rs=lambda x,mode: np.asarray(Image.fromarray(x).resize((out_px,out_px),Image.LANCZOS))
    col8=np.dstack([out,al]); col8=(np.clip(col8,0,1)*255).astype(np.uint8)
    return rs(col8,'RGBA'), rs((nrm*255).astype(np.uint8),'RGB'), rs((emis*255).astype(np.uint8),'RGB')
for cid,m in meta.items():
    if len(sys.argv)>1 and cid not in sys.argv[1].split(','): continue
    files=sorted(glob.glob(f'{RAW}/{cid}/*.png')); names=[os.path.basename(f)[:-4] for f in files]
    out_px=128 if m['kind']=='s' else 224
    cols=int(np.ceil(np.sqrt(len(files)))); rows=int(np.ceil(len(files)/cols))
    C=np.zeros((rows*out_px,cols*out_px,4),np.uint8); N=np.zeros((rows*out_px,cols*out_px,3),np.uint8); N[...]=[128,128,255]; E=np.zeros((rows*out_px,cols*out_px,3),np.uint8)
    frames={}
    for i,(f,name) in enumerate(zip(files,names)):
        c,n_,e=enhance(Image.open(f).convert('RGBA'),m['colors'],i,out_px); y,x=divmod(i,cols)
        C[y*out_px:(y+1)*out_px,x*out_px:(x+1)*out_px]=c; N[y*out_px:(y+1)*out_px,x*out_px:(x+1)*out_px]=n_; E[y*out_px:(y+1)*out_px,x*out_px:(x+1)*out_px]=e
        frames[name]=i
    Image.fromarray(C,'RGBA').save(f'{OUT}/{cid}_c.png'); Image.fromarray(N).save(f'{OUT}/{cid}_n.png')
    if E.max()>0: Image.fromarray(E).save(f'{OUT}/{cid}_e.png')
    info={'cols':cols,'rows':rows,'size':m['frame']/m['scale'],'frames':frames}
    json.dump(info,open(f'{OUT}/{cid}.json','w'))
    print(cid,len(files),'frames ->',C.shape)
