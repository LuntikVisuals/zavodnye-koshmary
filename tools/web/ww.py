#!/usr/bin/env python3
"""Client for the Unity player automation port (-evalport). Usage as module: from ww import WW; w=WW(); w.ev('1+1')"""
import socket, json, time, subprocess, os, sys
class WW:
    def __init__(s, port=7777, timeout=120):
        t0=time.time()
        while True:
            try: s.sock=socket.create_connection(('127.0.0.1',port),timeout=timeout); break
            except OSError:
                if time.time()-t0>timeout: raise
                time.sleep(0.3)
        s.f=s.sock.makefile('rw',encoding='utf-8',newline='\n')
    def cmd(s,c):
        s.f.write(c.replace('\n',' ')+'\n'); s.f.flush(); line=s.f.readline()
        if not line: raise RuntimeError('player closed connection')
        return json.loads(line)
    def ev(s,js):
        r=s.cmd('eval '+js)
        if not r.get('ok'): raise RuntimeError('JS error: '+str(r.get('err'))[:2000])
        return r.get('v')
    def wait(s,n=1): return s.cmd('wait %d'%n)
    def stats(s): return s.cmd('stats')
    def shot(s,p): return s.cmd('shot '+os.path.abspath(p))
    def skshot(s,p): return s.cmd('skshot '+os.path.abspath(p))
    def input(s,evs): return s.cmd('input '+json.dumps(evs))
    def tap(s,x,y,frames=2):
        s.input([['pd',50,x,y,0,0]]); s.wait(frames); s.input([['pu',50,x,y,0,0]]); s.wait(frames)
    def click_el(s,sel):
        r=s.ev("(()=>{const e=document.querySelector(%s);if(!e)return null;const b=e.getBoundingClientRect();return [b.left+b.width/2,b.top+b.height/2]})()"%json.dumps(sel))
        if not r: raise RuntimeError('no element '+sel)
        s.tap(r[0],r[1]); return r
    def quit(s):
        try: s.cmd('quit')
        except Exception: pass

def launch(w=1280,h=720,dpr=1,port=7777,log='logs/player.log',extra=(),display=':99',fresh=True,datadir=None):
    root=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    env=dict(os.environ,DISPLAY=display)
    exe=os.path.join(root,'Builds/Linux/WindupWonderland.x86_64')
    datadir=datadir or os.path.join(root,'logs','data_%d'%port)
    args=[exe,'-screen-width',str(int(w*dpr)),'-screen-height',str(int(h*dpr)),'-screen-fullscreen','0','-evalport',str(port),'-test','-dpr',str(dpr),'-datadir',datadir,'-logFile',os.path.join(root,log),'-force-gfx-direct']
    if fresh: args.append('-freshsave')
    if os.environ.get('WW_DEVROOT','1')=='1': args+=['-root',os.path.join(root,'Assets/StreamingAssets/ww')]
    args+=list(extra)
    return subprocess.Popen(args,env=env,stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)

def xvfb(display=':99',size='2600x1500x24'):
    if subprocess.call(['xdpyinfo','-display',display],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)==0: return None
    p=subprocess.Popen(['Xvfb',display,'-screen','0',size,'-nolisten','tcp'],stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL)
    time.sleep(1.5); return p
