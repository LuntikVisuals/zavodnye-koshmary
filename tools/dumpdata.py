import asyncio,json
from playwright.async_api import async_playwright
async def main():
  async with async_playwright() as p:
    b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    pg=await b.new_page()
    await pg.goto('file:///workspace/horror-game-v401.html');await pg.wait_for_timeout(1500)
    r=await pg.evaluate("""()=>{const strip=v=>JSON.parse(JSON.stringify(v,(k,x)=>typeof x==='function'?undefined:x));
     return {HUNTERS:strip(HUNTERS),KILLERS:strip(KILLERS),ITEMS:strip(ITEMS),BOT_TIERS:strip(BOT_TIERS),IT362:strip(IT362),RANKS:strip(typeof RANKS!=='undefined'?RANKS:null),SAVE_DEFAULT:strip(ZK.S),SOLIDO:Array.from(SOLIDO),NOTES:strip(NOTES)}}""")
    json.dump(r,open('/workspace/ww-native/Assets/Resources/Data/chars.json','w'),ensure_ascii=False,indent=0)
    print({k:len(json.dumps(v)) for k,v in r.items()})
    await b.close()
asyncio.run(main())
