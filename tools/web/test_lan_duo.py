#!/usr/bin/env python3
"""LAN 2v6 check: host A and client B both pick killers (Knight and Chorister); both must be those killers in the match.
usage: test_lan_duo.py [castle]   prints LAN_DUO_OK / LAN_DUO_BAD"""
import ww, os, time, json, sys
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
MAP=sys.argv[1] if len(sys.argv)>1 else 'pizza'
ww.xvfb()
def boot(port,name):
    p=ww.launch(1280,720,1,port=port,log='logs/landuo_%s.log'%name); w=ww.WW(port)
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
    # native ev() is an expression (no function/arrow). Unlock then select.
    e(w,'ZK.S.unl.k.indexOf("%s")<0 && ZK.S.unl.k.push("%s")'%(kid,kid))
    return e(w,'ZK.S.sel.k="%s"'%kid)

pa,A=boot(7821,'HostA'); pb,B=boot(7822,'ClientB')
res={}
for w in (A,B): e(w,'lanOpen()'); e(w,'LAN.cfg.pref="k"')
res['pickA']=pick(A,'knight'); res['pickB']=pick(B,'chorist')
e(A,'LAN.cfg.team="2v6"'); e(A,'LAN.cfg.map="%s"'%MAP); e(A,'lanHostOpen()'); A.wait(30)
e(B,'lanJoin("127.0.0.1")')
for i in range(30):
    A.wait(10); B.wait(10)
    if e(A,'lanPeerList().length')==2: break
# re-apply after the lobby dropdown is filled, then notify
res['pickA2']=pick(A,'knight'); res['pickB2']=pick(B,'chorist')
e(A,'lanChoiceChanged()'); e(B,'lanChoiceChanged()'); A.wait(30); B.wait(30)
res['lobby']=e(A,'JSON.stringify(LAN.lobby.players.map(p51LanP))')
os.makedirs(R+'/shots/p51',exist_ok=True)
A.skshot(R+'/shots/p51/lan_duo_lobby_host.png'); B.skshot(R+'/shots/p51/lan_duo_lobby_client.png')
e(A,'lanHostStart()')
for i in range(40):
    A.wait(10); B.wait(10)
    if e(B,'LAN.inMatch')==True and e(B,'ZK.mode')=='game': break
res['hostStat']=e(A,'LAN.status')
res['clientInMatch']=e(B,'LAN.inMatch'); res['clientRole']=e(B,'LAN.myRole'); res['hostRole']=e(A,'ZK.G&&ZK.G.role')
res['hostKillers']=e(A,'ZK.G&&JSON.stringify(ZK.G.killers.map(p51LanK))')
A.wait(150); B.wait(150)
res['clientT']=e(B,'ZK.G&&ZK.G.t'); res['clientYouKind']=e(B,'ZK.G&&ZK.G.you&&ZK.G.you.kind')
# native ev has no assignment / function / arrow — only push()
res['hostKid']=e(A,'ZK.G.you&&ZK.G.you.ch&&ZK.G.you.ch.id')
res['plant']=[]
for typ,dx,dy in (('speed',-80,0),('hit',80,0),('cd',0,80)):
    res['plant'].append(e(A,'k51().flags.push({type:"%s",x:ZK.G.you.x+(%d),y:ZK.G.you.y+(%d),t:0,brk:0,by:ZK.G.you})'%(typ,dx,dy)))
A.wait(40); B.wait(40)
res['clientFlags']=e(B,'ZK.G&&ZK.G.k51?ZK.G.k51.flags.length:-1')
res['clientFlag0']=e(B,'ZK.G&&ZK.G.k51&&ZK.G.k51.flags[0]&&ZK.G.k51.flags[0].type')
res['clientFlag1']=e(B,'ZK.G&&ZK.G.k51&&ZK.G.k51.flags[1]&&ZK.G.k51.flags[1].type')
res['clientFlag2']=e(B,'ZK.G&&ZK.G.k51&&ZK.G.k51.flags[2]&&ZK.G.k51.flags[2].type')
res['errA']=A.stats().get('errors'); res['errB']=B.stats().get('errors')
A.skshot(R+'/shots/p51/lan_duo_host.png'); B.skshot(R+'/shots/p51/lan_duo_client.png')
A.quit(); B.quit(); pa.wait(20); pb.wait(20)
K=json.loads(res['hostKillers']) if isinstance(res['hostKillers'],str) and res['hostKillers'].startswith('[') else []
try: L=json.loads(res['lobby'])
except Exception: L=[]
lobbyK=sorted(p.get('ch') for p in L if p.get('as')=='k')
matchK=sorted(k.get('id') for k in K)
res['lobbyK']=lobbyK; res['matchK']=matchK
ok=(res['clientInMatch']==True and res['clientRole']=='k' and res['hostRole']=='k'
    and sum(1 for k in K if k.get('human'))==2
    and res['errA']==0 and res['errB']==0
    and isinstance(res['clientT'],(int,float)) and res['clientT']>2
    and lobbyK==matchK==sorted(['knight','chorist'])
    and res.get('clientFlags')==3)
print(json.dumps(res,ensure_ascii=False)); print('LAN_DUO_OK' if ok else 'LAN_DUO_BAD')
