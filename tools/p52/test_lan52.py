#!/usr/bin/env python3
"""LAN 2v6 with the 5.2 killers: host plays killer A, client plays killer B; the client presses every ability of B
and the host must run it (G.c52.use counters) while the client keeps getting snapshots. usage: test_lan52.py A B [map]"""
import os,sys,time,json
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','web'))
import ww
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
KA,KB=sys.argv[1],sys.argv[2];MAP=sys.argv[3] if len(sys.argv)>3 else 'pizza'
ww.xvfb()
def boot(port,name):
    p=ww.launch(1280,720,1,port=port,log='logs/lan52_%s.log'%name); w=ww.WW(port)
    while True:
        try:
            if w.ev('typeof ZK==="object"'): break
        except RuntimeError: pass
        time.sleep(0.2)
    w.wait(20); w.tap(640,700); w.wait(5); w.ev('ZK.S.prof.name="%s"'%name); return p,w
def e(w,x):
    try: return w.ev(x)
    except Exception as z: return '!!'+str(z)[:200]
def pick(w,kid):
    e(w,'ZK.S.unl.k.indexOf("%s")<0 && ZK.S.unl.k.push("%s")'%(kid,kid)); return e(w,'ZK.S.sel.k="%s"'%kid)
pa,A=boot(7831,'HostA'); pb,B=boot(7832,'ClientB'); res={}
for w in (A,B): e(w,'lanOpen()'); e(w,'LAN.cfg.pref="k"')
pick(A,KA); pick(B,KB)
e(A,'LAN.cfg.team="2v6"'); e(A,'LAN.cfg.map="%s"'%MAP); e(A,'lanHostOpen()'); A.wait(30)
e(B,'lanJoin("127.0.0.1")')
for i in range(30):
    A.wait(10); B.wait(10)
    if e(A,'lanPeerList().length')==2: break
pick(A,KA); pick(B,KB); e(A,'lanChoiceChanged()'); e(B,'lanChoiceChanged()'); A.wait(30); B.wait(30)
e(A,'lanHostStart()')
for i in range(40):
    A.wait(10); B.wait(10)
    if e(B,'LAN.inMatch')==True and e(B,'ZK.mode')=='game': break
res['clientInMatch']=e(B,'LAN.inMatch'); res['clientRole']=e(B,'LAN.myRole')
res['hostKillers']=e(A,'ZK.G&&JSON.stringify(ZK.G.killers.map(p51LanK))')
A.wait(150); B.wait(150)
res['clientKid']=e(B,'ZK.G&&ZK.G.you&&ZK.G.you.ch&&ZK.G.you.ch.id')
# host's own killer uses its first ability, then the client presses all of its abilities one by one
e(A,'killerPower(ZK.G.you)')
keys=['pow','pow2','pow3']+(['pow4'] if KB=='bonnie' else [])
for kk in keys:
    e(B,'Object.assign(IN.pressed,{%s:true})'%kk); B.wait(3); A.wait(40); B.wait(40)
    if KB=='bonnie' and kk=='pow3': e(B,'Object.assign(IN.pressed,{pow3:true})'); B.wait(3); A.wait(10); B.wait(10)  # cancel the grab so the arm can be thrown
res['hostUse']=e(A,'JSON.stringify(ZK.G.c52&&ZK.G.c52.use)')
res['clientSeesC52']=e(B,'!!(ZK.G&&ZK.G.c52)')
res['clientT']=e(B,'ZK.G&&ZK.G.t')
res['errA']=A.stats().get('errors'); res['errB']=B.stats().get('errors')
os.makedirs(R+'/shots/sample/52',exist_ok=True)
A.skshot(R+'/shots/sample/52/lan_%s_host.png'%KA); B.skshot(R+'/shots/sample/52/lan_%s_client.png'%KB)
A.quit(); B.quit(); pa.wait(20); pb.wait(20)
K=json.loads(res['hostKillers']) if isinstance(res['hostKillers'],str) and res['hostKillers'].startswith('[') else []
U=json.loads(res['hostUse']) if isinstance(res['hostUse'],str) and res['hostUse'].startswith('{') else {}
need={'chica':['cup','pizza','play'],'bonnie':['roar','dark','grab','arm'],'foxy':['leap','run','hook']}
res['need']=need[KB]
ok=(res['clientInMatch']==True and res['clientRole']=='k' and res['clientKid']==KB and sorted(k.get('id') for k in K)==sorted([KA,KB])
    and sum(1 for k in K if k.get('human'))==2 and all(U.get(n,0)>=1 for n in need[KB]) and res['errA']==0 and res['errB']==0
    and isinstance(res['clientT'],(int,float)) and res['clientT']>2)
print(json.dumps(res,ensure_ascii=False)); print('LAN52_OK' if ok else 'LAN52_BAD')
