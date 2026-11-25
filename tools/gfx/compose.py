#!/usr/bin/env python3
import sys,os
from PIL import Image,ImageDraw,ImageFont
D='shots/sample/final'; R=D+'/raw'
try: F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',26)
except Exception: F=ImageFont.load_default()
def pair(name,a,b,out):
    A=Image.open(a).convert('RGB');B=Image.open(b).convert('RGB');W,H=A.size
    S=Image.new('RGB',(W*2+8,H),(20,20,20));S.paste(A,(0,0));S.paste(B,(W+8,0));d=ImageDraw.Draw(S)
    for x,t in ((0,'4.0.1 render (old)'),(W+8,'Engine render (new)')):
        d.rectangle((x,H-44,x+330,H),fill=(0,0,0));d.text((x+10,H-38),t,font=F,fill=(255,220,90))
    S.save(out);print(out)
for k,i in (('surv',2),('killer',2),('kill',0),('kill',1),('attack',0),('attack',1)):
    pair(k,f'{R}/{k}_old_{i}.png',f'{R}/{k}_new_{i}.png',f'{D}/{k}_{i}_old_vs_new.png')
