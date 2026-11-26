#!/usr/bin/env python3
"""Fast-sim autoplay matrix: every killer x map (player survivor bot), every killer as player x map,
every survivor as player, team 2v6, ranked, difficulties, Halloween event. Renders a frame every N steps.
Usage: test_play.py [suite ...]   suites: skill kplayer surv modes"""
import ww, json, sys, os, time, random
QUIT_SLOW=[]
def stop(w,p):
    w.quit()
    try: return p.wait(60)
    except Exception:
        QUIT_SLOW.append(1)
        import subprocess as _sp
        _sp.run(['gdb','-q','-batch','-p',str(p.pid),'-ex','source '+os.path.join(ROOT,'tools/dbg/mstack.py')],stdout=open(os.path.join(ROOT,'logs','quit_hang_%d.txt'%p.pid),'w'),stderr=_sp.STDOUT)
        p.kill(); return 'killed'
ROOT=os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
HARN=open(os.path.join(ROOT,'tools/web/harness.js')).read()
MAPS=['pizza','park','anime','winslow','aqua','castle']
PORT=int(os.environ.get('WW_PORT','7792'))
SHARD=os.environ.get('WW_SHARD','0/1'); SH_I,SH_N=map(int,SHARD.split('/')); SKIP=int(os.environ.get('WW_SKIP','0'))
def new():
    for attempt in range(4):
        try: return new1()
        except Exception as e:
            print('   (restart player: %r)'%e,flush=True); time.sleep(3)
    return new1()
def new1():
    p=ww.launch(1280,720,1,port=PORT,log='logs/play_%d_%d.log'%(PORT,int(time.time())))
    w=ww.WW(PORT)
    try: w.wait(30); w.ev(HARN)
    except Exception: p.kill(); raise
    return p,w
def run(w,o,maxsteps=12000,chunk=1500,render=60):
    info=w.ev('__T.start(%s)'%json.dumps(o))
    if isinstance(info,dict) and info.get('error'): return {'o':o,'err':info}
    st=None;n=0
    while n<maxsteps:
        st=w.ev('__T.step(%d,%d)'%(chunk,render)); n+=chunk
        if not isinstance(st,dict) or st.get('over') or st.get('errs'): break
    fin=w.ev('__T.finish()')
    return {'o':o,'info':info,'end':st,'fin':fin}
def suites(names,K,H):
    rnd=random.Random(7)
    if 'skill' in names:
        for k in K:
            for m in MAPS: yield 'skill',{'role':'s','killer':k,'map':m,'surv':rnd.choice(H)}
    if 'kplayer' in names:
        for k in K:
            for m in MAPS: yield 'kplayer',{'role':'k','pk':k,'map':m}
    if 'surv' in names:
        for h in H:
            for m in MAPS: yield 'surv',{'role':'s','surv':h,'map':m,'killer':rnd.choice(K)}
    if 'modes' in names:
        for m in MAPS:
            yield 'modes',{'role':'s','map':m,'team':'2v6','killer':rnd.choice(K)}
            yield 'modes',{'role':'k','map':m,'team':'2v6','pk':rnd.choice(K)}
            yield 'modes',{'role':'s','map':m,'ranked':True}
            yield 'modes',{'role':'k','map':m,'ranked':True}
        for d in range(4):
            yield 'modes',{'role':'s','map':rnd.choice(MAPS),'diff':d}
            yield 'modes',{'role':'k','map':rnd.choice(MAPS),'diff':d}
        for i in range(4): yield 'modes',{'role':'s','opt':{'ev':True}}
def main():
    names=sys.argv[1:] or ['skill','kplayer','surv','modes']
    ww.xvfb()
    p,w=new(); L=w.ev('__T.lists()'); K=[k for k in L['K']]; H=L['H']
    print('killers',len(K),K); print('survivors',len(H),H)
    res=[];bad=[];t0=time.time();per=0
    for idx,(suite,o) in enumerate(suites(names,K,H)):
        if idx%SH_N!=SH_I: continue
        nsh=locals().get('nsh',0)+1
        if nsh<=SKIP: continue
        if per>=40:
            rc=stop(w,p); p,w=new(); per=0
        try: r=run(w,o)
        except Exception as e:
            r={'o':o,'exc':repr(e)}
            try: w.quit()
            except Exception: pass
            p.kill(); p,w=new(); per=0
        per+=1; r['suite']=suite
        e=r.get('end') or {}; info=r.get('info') or {}
        ok=('exc' not in r and 'err' not in r and not e.get('errs') and not (r.get('fin') or {}).get('errs') and not info.get('centre'))
        st=w.stats() if ok else {}
        if st.get('errors'): ok=False; r['jsErrors']=st['errors']
        r['ok']=ok; res.append(r)
        print(('OK ' if ok else 'BAD'),suite,json.dumps(o,ensure_ascii=False),'->',info.get('you'),info.get('map'),'over=%s t=%s gens=%s/%s surv=%s nodes=%s'%(e.get('over'),e.get('t'),e.get('gd'),e.get('gn'),e.get('surv'),st.get('audioNodes')),flush=True)
        if not ok: bad.append(r); print('   ',json.dumps(r,ensure_ascii=False)[:1500],flush=True)
    stop(w,p)
    json.dump(res,open(os.path.join(ROOT,'logs','play_%s_%d.json'%('_'.join(names),SH_I)),'w'),ensure_ascii=False,indent=0)
    print('PLAY total=%d bad=%d quitSlow=%d time=%.0fs'%(len(res),len(bad),len(QUIT_SLOW),time.time()-t0))
if __name__=='__main__': main()
