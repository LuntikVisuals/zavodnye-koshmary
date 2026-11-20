import asyncio,json
from playwright.async_api import async_playwright
JS=r"""()=>{
 const out={};
 const safe=(v,d=0)=>{const seen=new WeakSet();return JSON.parse(JSON.stringify(v,(k,x)=>{if(typeof x==='function')return '__fn__'+x.toString().slice(0,4000);if(x&&typeof x==='object'){if(x instanceof HTMLElement||x instanceof CanvasRenderingContext2D||x instanceof HTMLCanvasElement)return '__dom__';if(seen.has(x))return '__cyc__';seen.add(x)}return x}))};
 for(const n of ['HUNTERS','KILLERS','MAPS','MAP_KEYS','TS','O','SOLIDO','LAMPS','SURV_R','FEM','MAZES','WIRE_COLS','MB_JAM','SPR','PAL']){try{out[n]=safe(eval(n))}catch(e){out[n]='ERR '+e}}
 const fns={};
 for(const n of Object.getOwnPropertyNames(window)){try{const v=window[n];if(typeof v==='function'&&!/\[native code\]/.test(Function.prototype.toString.call(v)))fns[n]=v.toString()}catch(e){}}
 out.__fns=fns;
 out.ZK=Object.keys(window.ZK||{});
 return out}"""
async def main():
  async with async_playwright() as p:
    b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    pg=await b.new_page(viewport={'width':844,'height':390})
    await pg.goto('file:///workspace/horror-game-v401.html');await pg.wait_for_timeout(1500)
    r=await pg.evaluate(JS)
    fns=r.pop('__fns')
    json.dump(r,open('data.json','w'),ensure_ascii=False,indent=1)
    import os;os.makedirs('fns',exist_ok=True)
    for k,v in fns.items(): open('fns/'+k+'.js','w').write(v)
    print(len(fns), {k:(len(json.dumps(v)) ) for k,v in r.items()})
    await b.close()
asyncio.run(main())
