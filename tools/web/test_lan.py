#!/usr/bin/env python3
"""LAN check with two Unity players on this machine: A hosts (relay 47391), B joins 127.0.0.1, A starts the match,
both play for a while; host snapshots must reach the client. Prints LAN_OK / LAN_BAD."""
import ww, os, time, json, sys
R=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ww.xvfb()
def boot(port,name):
    p=ww.launch(1280,720,1,port=port,log='logs/lan_%s.log'%name); w=ww.WW(port)
    while True:
        try:
            if w.ev('typeof ZK==="object"'): break
        except RuntimeError: pass
        time.sleep(0.2)
    w.wait(20); w.tap(640,700); w.wait(5); w.ev('ZK.S.prof.name="%s"'%name); return p,w
def e(w,x):
    try: return w.ev(x)
    except Exception as z: return '!!'+str(z)[:200]
pa,A=boot(7811,'HostA'); pb,B=boot(7812,'ClientB')
res={}
e(A,'lanOpen()'); e(A,'lanHostOpen()'); A.wait(30)
res['hostRole']=e(A,'LAN.role'); res['hostIp']=e(A,'LAN.ip'); res['hostStatus']=e(A,'document.getElementById("lanStatus")&&document.getElementById("lanStatus").textContent')
e(B,'lanOpen()'); e(B,'lanJoin("127.0.0.1")')
for i in range(30):
    A.wait(10); B.wait(10)
    if e(A,'lanPeerList().length')==2: break
res['peers']=e(A,'lanPeerList().length'); res['clientRole']=e(B,'LAN.role'); res['clientId']=e(B,'LAN.myId')
e(A,'lanHostStart()')
for i in range(40):
    A.wait(10); B.wait(10)
    if e(B,'LAN.inMatch')==True and e(B,'ZK.mode')=='game': break
res['clientInMatch']=e(B,'LAN.inMatch'); res['clientMode']=e(B,'ZK.mode'); res['hostMode']=e(A,'ZK.mode')
t0=e(B,'ZK.G&&ZK.G.t'); h0=e(A,'ZK.G&&ZK.G.t'); A.wait(120); B.wait(120)
res['clientT']=[t0,e(B,'ZK.G&&ZK.G.t')]; res['hostT']=[h0,e(A,'ZK.G&&ZK.G.t')]
res['clientMap']=e(B,'ZK.G&&ZK.G.map'); res['hostMap']=e(A,'ZK.G&&ZK.G.map'); res['clientRoleInMatch']=e(B,'LAN.myRole')
res['errA']=A.stats().get('errors'); res['errB']=B.stats().get('errors')
A.skshot(R+'/shots/lan_host.png'); B.skshot(R+'/shots/lan_client.png')
A.quit(); B.quit(); res['rcA']=pa.wait(20); res['rcB']=pb.wait(20)
ok=res['peers']==2 and res['clientInMatch']==True and res['clientMode']=='game' and isinstance(res['clientT'][1],(int,float)) and isinstance(res['clientT'][0],(int,float)) and res['clientT'][1]>res['clientT'][0] and res['errA']==0 and res['errB']==0 and res['clientMap']==res['hostMap']
print(json.dumps(res,ensure_ascii=False)); print('LAN_OK' if ok else 'LAN_BAD')
