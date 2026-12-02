#!/usr/bin/env python3
"""Per-character contact sheet from enhanced engine art (idle / walk / attack-or-run / kill-or-downed).
usage: contact_sheet.py [id,id,...]  -> shots/sample/full/sheet_<id>.png and shots/sample/full/all_bases.png"""
import os,sys,json,glob
from PIL import Image,ImageDraw,ImageFont
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC=os.path.join(R,'Assets/Gfx/Resources/gfx/chars')
OUT=os.path.join(R,'shots/sample/full'); os.makedirs(OUT,exist_ok=True)
try: F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',18)
except Exception: F=ImageFont.load_default()
want=sys.argv[1].split(',') if len(sys.argv)>1 else None
ids=sorted(os.path.splitext(os.path.basename(p))[0] for p in glob.glob(SRC+'/*.json'))
if want: ids=[i for i in ids if i in want]
TH=160
def cell(im,idx,cols,sz):
    y,x=divmod(idx,cols)
    return im.crop((x*sz,y*sz,(x+1)*sz,(y+1)*sz))
def pick(frames,names):
    for n in names:
        if n in frames: return frames[n]
    return 0
sheets=[]
for cid in ids:
    meta=json.load(open(os.path.join(SRC,cid+'.json')))
    im=Image.open(os.path.join(SRC,cid+'_c.png')).convert('RGBA')
    cols,sz=meta['cols'],im.width//meta['cols']
    fr=meta['frames']
    kind='k' if any(k.startswith('attack_') for k in fr) else 's'
    keys=[('idle',['idle_0']),('walk',['walk_2','walk_0']),
          ('attack',['attack_3','attack_2','run_2','run_0']),
          ('kill',['kill_3','kill_0','downed_0'])]
    row=Image.new('RGBA',(TH*4+20,TH+36),(16,16,16,255))
    d=ImageDraw.Draw(row); d.text((8,4),cid,font=F,fill=(255,220,90,255))
    for i,(_,cands) in enumerate(keys):
        c=cell(im,pick(fr,cands),cols,sz).resize((TH-8,TH-8),Image.LANCZOS)
        bg=Image.new('RGBA',(TH-8,TH-8),(30,30,30,255)); bg.alpha_composite(c)
        row.paste(bg,(10+i*TH,28))
    row.save(os.path.join(OUT,'sheet_'+cid+'.png'))
    sheets.append(row)
    print('wrote',cid)
if not sheets: sys.exit(0)
cols=4; rows=(len(sheets)+cols-1)//cols
W,H=sheets[0].size
allim=Image.new('RGB',(cols*W,rows*H),(16,16,16))
for i,sh in enumerate(sheets):
    allim.paste(sh.convert('RGB'),((i%cols)*W,(i//cols)*H))
allim.save(os.path.join(OUT,'all_bases.png'))
print('all',os.path.join(OUT,'all_bases.png'),len(sheets))
