import asyncio,json,sys
from playwright.async_api import async_playwright
async def main():
  async with async_playwright() as p:
    b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--use-gl=swiftshader','--enable-unsafe-swiftshader'])
    pg=await b.new_page(viewport={'width':960,'height':540},device_scale_factor=2)
    errs=[];pg.on('pageerror',lambda e: errs.append(str(e)))
    await pg.goto('file:///workspace/horror-game-v401.html');await pg.wait_for_timeout(1500)
    await pg.screenshot(path='/workspace/ww-native/shots/ref/old_menu_popup.png')
    await pg.evaluate("()=>{for(const b of document.querySelectorAll('button,div')){if(b.id==='rwOk'){b.click()}}}")
    await pg.wait_for_timeout(800);await pg.evaluate("()=>{const b=document.getElementById('rwOk');b&&b.click()}");await pg.wait_for_timeout(3500)
    await pg.screenshot(path='/workspace/ww-native/shots/ref/old_menu.png')
    for role,k in [('s','chorist'),('k','huntsman')]:
      await pg.evaluate("""([role,k])=>{window.__forceKiller=k;window.__forceMap='pizza';const S=ZK.S;S.sel.h='marina';if(role==='k'){S.unl.k.includes(k)||S.unl.k.push(k);S.sel.k=k}ZK.startNight(role,{});ZK.beginGame();}""",[role,k])
      for i in range(3):
        await pg.wait_for_timeout(2500)
        await pg.screenshot(path=f'/workspace/ww-native/shots/ref/old_game_{role}_{i}.png')
      await pg.evaluate("()=>{ZK.setMode('menu')}")
    print(errs[:5]);await b.close()
asyncio.run(main())
