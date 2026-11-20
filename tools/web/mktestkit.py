#!/usr/bin/env python3
"""Test-only script for the player (-test): autoplay harness (__T) + screen setups from ref/screens.json keyed by their source
(the automation port's eval of '(()=>{SETUP})()' runs the precompiled function)."""
import os, json
H=os.path.dirname(os.path.abspath(__file__)); ROOT=os.path.dirname(os.path.dirname(H))
SC=json.load(open(os.path.join(H,'ref','screens.json')))
out=open(os.path.join(H,'harness.js'),encoding='utf-8').read()+'\nwindow.__SCR=new Map([\n'
out+=',\n'.join('[%s,function(){%s}]'%(json.dumps(v,ensure_ascii=False),v) for k,v in SC.items() if v)+'\n]);\n'
os.makedirs(os.path.join(ROOT,'build','web'),exist_ok=True)
open(os.path.join(ROOT,'build','web','testkit.js'),'w',encoding='utf-8').write(out)
print('testkit',len(SC),'screens')
