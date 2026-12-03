"""Patches applied to a COPY of the game sources for the Unity build (the originals in /workspace/horror-src are never touched).
Allowed changes only:
 1) graphics detail: render-resolution caps lifted (sharper picture on high-density screens), see GFX below;
 2) generators never spawn in the map centre (spread over the rooms as before), see zz_unity_gens.js;
The native runtime supports Unicode property escapes, so the original \\p{L}\\p{N} nick check is kept as is."""
import os
HERE=os.path.dirname(os.path.abspath(__file__))
P51_EARLY=['zz_p51_cfg.js','zz_p51_kdata.js','zz_p52_cfg.js','zz_p52_kdata.js']  # loaded right after zg_v40a_chars.js (before b2_meta: mastery skins/badges get generated)
P51=['zz_p51_ai.js','zz_p51_loop.js','zz_p51_hud.js','zz_p51_steps.js','zz_p51_gen.js','zz_p51_genart.js','zz_p51_castle.js','zz_p51_castleart.js','zz_p51_knight.js','zz_p51_knightart.js','zz_p51_rec.js','zz_p51_festshop.js','zz_p51_season.js','zz_p51_test.js','zz_p52_anim.js','zz_p52_art.js','zz_p52_meta.js','zz_p52_menu.js']
GFX_DPR='3'        # was 2
GFX_PX='4.2e6'     # was 2.6e6 (game canvas pixel budget)
def rep(js,part,old,new,log,count=1):
    s=js[part]
    n=s.count(old)
    if n!=count: raise SystemExit('patch failed in %s: expected %d, found %d: %r'%(part,count,n,old[:80]))
    js[part]=s.replace(old,new); log.append('%s: %s'%(part,old[:60]))
def apply_patches(html, js):
    log=[]
    # --- 1) graphics: resolution caps
    rep(js,'i_render.js','DPR=Math.min(devicePixelRatio||1,2)','DPR=Math.min(devicePixelRatio||1,%s)'%GFX_DPR,log)
    rep(js,'h_mini.js','const dpr=Math.min(devicePixelRatio||1,2);mgc.width','const dpr=Math.min(devicePixelRatio||1,%s);mgc.width'%GFX_DPR,log)
    rep(js,'z9_v37art.js','const dpr=Math.min(devicePixelRatio||1,2);cv.width=Math.round(innerWidth*dpr','const dpr=Math.min(devicePixelRatio||1,%s);cv.width=Math.round(innerWidth*dpr'%GFX_DPR,log)
    rep(js,'za_v372story.js','SG.dpr=Math.min(devicePixelRatio||1,2)','SG.dpr=Math.min(devicePixelRatio||1,%s)'%GFX_DPR,log)
    rep(js,'zg_v401_load.js','let d=Math.min(devicePixelRatio||1,2);','let d=Math.min(devicePixelRatio||1,%s);'%GFX_DPR,log)
    rep(js,'zg_v40b_core.js','function v40Dpr(){const d=Math.min(devicePixelRatio||1,2);const px=Math.max(1,innerWidth*innerHeight);return px*d*d>2.6e6?Math.max(1,Math.sqrt(2.6e6/px)):d}',
        'function v40Dpr(){const d=Math.min(devicePixelRatio||1,%s);const px=Math.max(1,innerWidth*innerHeight);return px*d*d>%s?Math.max(1,Math.sqrt(%s/px)):d}'%(GFX_DPR,GFX_PX,GFX_PX),log)
    # --- 2) generators: appended part (runs after every map is defined)
    js['zz_unity_gens.js']=open(os.path.join(HERE,'zz_unity_gens.js'),encoding='utf-8').read()
    log.append('zz_unity_gens.js appended')
    # --- 3) engine graphics bridge (zz_gfx.js): world part of renderGame drawn by the Unity URP renderer when the host enables it.
    #        With the bridge off (default for every map except the sample) the code paths are exactly the original ones.
    R='i_render.js'
    rep(js,R,"ctx.setTransform(1,0,0,1,0,0);ctx.fillStyle='#000';ctx.fillRect(0,0,cv.width,cv.height);\n const sc=VS*DPR;",
             "ctx.setTransform(1,0,0,1,0,0);const sc=VS*DPR;const GX=gfxBegin(cx,cy,sc);if(!GX){ctx.fillStyle='#000';ctx.fillRect(0,0,cv.width,cv.height)}\n",log)
    rep(js,R,"if(sx1>sx0&&sy1>sy0)ctx.drawImage(mapCv,","if((!GX||!gfxFullMap())&&sx1>sx0&&sy1>sy0)ctx.drawImage(mapCv,",log)
    rep(js,R,"if(!inView(px,py,40))continue;drawDoor(ctx,d,px,py)}","if(!inView(px,py,40))continue;if(GX)gfxDoorInfo(ctx,d,px,py);else drawDoor(ctx,d,px,py)}",log)
    rep(js,R,"if(!inView(g.x,g.y,40))continue;drawGen(ctx,g,t,dist(V,g)<140)}","if(!inView(g.x,g.y,40))continue;if(GX)gfxGenInfo(ctx,g,t,dist(V,g)<140);else drawGen(ctx,g,t,dist(V,g)<140)}",log)
    rep(js,R,"if(h.shake>0&&inView(h.x,h.y,30)){if(h.type==='locker'){","if(h.shake>0&&inView(h.x,h.y,30)){if(GX&&h.type==='locker'){}else if(h.type==='locker'){",log)
    rep(js,R," ents.sort((a,b)=>a.y-b.y);\n"," ents.sort((a,b)=>a.y-b.y);\n if(GX)gfxPack(V,vis,ents,kA,t);\n",log)
    rep(js,R,"if(e.invis>0)ctx.globalAlpha=0.4;drawSurvTop(ctx,e,t);","if(e.invis>0)ctx.globalAlpha=0.4;if(GX&&gfxOwns(e))gfxSurvInfo(ctx,e,t);else drawSurvTop(ctx,e,t);",log)
    rep(js,R,"if(ka<1)ctx.globalAlpha=ka;drawKillTop(ctx,e,t);","if(ka<1)ctx.globalAlpha=ka;if(GX&&gfxOwns(e))gfxKillInfo(ctx,e,t);else drawKillTop(ctx,e,t);",log)
    rep(js,R," renderDark(V,vis,cx,cy,x0,y0,vw,vh);\n ctx.setTransform(1,0,0,1,0,0);\n ctx.globalAlpha=1;ctx.drawImage(dk,0,0,cv.width,cv.height);\n",
             " if(!GX)renderDark(V,vis,cx,cy,x0,y0,vw,vh);\n ctx.setTransform(1,0,0,1,0,0);\n if(GX)gfxEndWorld();else{ctx.globalAlpha=1;ctx.drawImage(dk,0,0,cv.width,cv.height)}\n",log)
    rep(js,R," for(const l of LAMPS){if(l.cur<0.05||!inView(l.x,l.y,l.r)||lampHidden(l,V))continue;"," if(!GX)for(const l of LAMPS){if(l.cur<0.05||!inView(l.x,l.y,l.r)||lampHidden(l,V))continue;",log)
    rep(js,R," if(V.kind==='s'){const g=ctx.createRadialGradient(V.x,V.y,10,V.x,V.y,vis.len);"," if(V.kind==='s'&&!GX){const g=ctx.createRadialGradient(V.x,V.y,10,V.x,V.y,vis.len);",log)
    rep(js,R," const vg=ctx.createRadialGradient(W/2,H/2,H*0.35,W/2,H/2,Math.max(W,H)*0.72);vg.addColorStop(0,'rgba(0,0,0,0)');vg.addColorStop(1,inj?'rgba(70,0,0,.75)':'rgba(0,0,0,.7)');ctx.fillStyle=vg;ctx.fillRect(0,0,W,H);",
             " if(!GX){const vg=ctx.createRadialGradient(W/2,H/2,H*0.35,W/2,H/2,Math.max(W,H)*0.72);vg.addColorStop(0,'rgba(0,0,0,0)');vg.addColorStop(1,inj?'rgba(70,0,0,.75)':'rgba(0,0,0,.7)');ctx.fillStyle=vg;ctx.fillRect(0,0,W,H)}",log)
    rep(js,R," ctx.globalAlpha=0.06;const gx=-rnd(0,160),gy=-rnd(0,160);for(let y=gy;y<H;y+=160)for(let x=gx;x<W;x+=160)ctx.drawImage(grainCv,x,y);ctx.globalAlpha=1;",
             " if(!GX){ctx.globalAlpha=0.06;const gx=-rnd(0,160),gy=-rnd(0,160);for(let y=gy;y<H;y+=160)for(let x=gx;x<W;x+=160)ctx.drawImage(grainCv,x,y);ctx.globalAlpha=1}",log)
    js['zz_gfx.js']=open(os.path.join(HERE,'zz_gfx.js'),encoding='utf-8').read()
    log.append('zz_gfx.js appended')
    # --- 4) patch 5.1 «Замок» (approved by Максим 2026-11-26). New numbers: zz_p51_cfg.js (WW51).
    A='g_ai.js'
    rep(js,A," let vis=null,vd=1e9;\n for(const s of G.surv){if(!killerSees(k,s))continue;const sc=dist(k,s)-(s===ai.tgt?80:0);if(sc<vd){vd=sc;vis=s}}",
             " let vis=wwKTarget(k,dt);",log)
    rep(js,A,"if(ai.tgt!==vis&&(!ai.tgt||!killerSees(k,ai.tgt)))ai.tgt=vis;","ai.tgt=vis;",log)
    rep(js,A,"if(dn&&(!vis||dist(k,vis)>150||vis.hp===0)){","if(dn&&(!vis||dist(k,vis)>(ai.dnT===dn?WW51.AI.dnKeep:150)||vis.hp===0)){",log)
    rep(js,A," if(vis){\n  if(ai.state!=='chase')"," if(vis){ai.dnT=null;\n  if(ai.state!=='chase')",log)
    H='i_render.js'
    i0=js[H].index(' // timer & gens panel\n');i1=js[H].index('  x+=36}\n',i0)+len('  x+=36}\n')
    js[H]=js[H][:i0]+' wwHud51(V,top);\n'+js[H][i1:];log.append('i_render.js: HUD panel+team -> wwHud51')
    rep(js,'f_update.js',"*(s===listener()?0.5:1)*s.ch.stealth;AU.step(v);","*(s===listener()?0.5:1)*s.ch.stealth;AU.step(v,false,s);",log)
    rep(js,'f_update.js',"G.scratches.push({x:s.x+rnd(-8,8),y:s.y+rnd(-8,8),a:rnd(0,TAU),t:0})","s.wwSide=-(s.wwSide||1);G.scratches.push({x:s.x+rnd(-2,2),y:s.y+rnd(-2,2),a:rnd(0,TAU),d:Math.atan2(s.wantY||Math.sin(s.face),s.wantX||Math.cos(s.face)),side:s.wwSide,t:0})",log)
    rep(js,'i_render.js',"for(const sc2 of G.scratches){if(!inView(sc2.x,sc2.y,20))continue;const a=1-sc2.t/7;ctx.strokeStyle='rgba(255,40,60,'+a*0.75+')';ctx.lineWidth=1.6;ctx.save();ctx.translate(sc2.x,sc2.y);ctx.rotate(sc2.a);ctx.beginPath();for(let i=-1;i<=1;i++){ctx.moveTo(-5,i*3);ctx.lineTo(5,i*3+1.5)}ctx.stroke();ctx.restore()}",
             "for(const sc2 of G.scratches){if(!inView(sc2.x,sc2.y,20))continue;wwDrawPrint(ctx,sc2,1-sc2.t/7)}",log)
    rep(js,'g_ai.js',"if(Math.random()<dt*0.022*(2-D.sSmart)){makeNoise(g.x,g.y,560,'fail',s);g.prog=Math.max(Math.floor(g.prog/0.5)*0.5,g.prog-0.04);AU.spark();G.fx.push({type:'spark',x:g.x,y:g.y,t:0})}","wwBotGenTick(s,g);",log)
    rep(js,'ze_lan.js',"for(const id of ['pizza','park','winslow','anime','aqua'])","for(const id of ['pizza','park','winslow','anime','aqua','castle'])",log)
    rep(js,'ze_lan.js',"if(y.kind==='s'&&IN.pressed.act&&y.ctx&&y.ctx.type==='gen'&&!MG&&!y.ch.noRepair){try{openMinigame(y.ctx.o.mgNext,y.ctx.o)}catch(e){console.error(e)}}","wwClientMgCheck();",log)
    # 5.1 LAN fix (Максим t744): the start re-rolled the host's lottery ticket, so the lobby result (who keeps which killer) changed at the
    # start — e.g. in 2 на 6 the host was shown with his own killer and then got a random one. The start now uses the lobby pool as-is.
    rep(js,'ze_lan.js'," const pool=humans.map(h=>h.host?Object.assign({},h,{sc:me.sc,kc:me.kc,sks:me.sks,skk:me.skk}):Object.assign({},h,LAN.peers[h.id]?{sc:LAN.peers[h.id].sc,kc:LAN.peers[h.id].kc,sks:LAN.peers[h.id].sks,skk:LAN.peers[h.id].skk}:{}));"," const pool=lanPool();void me;",log)
    rep(js,'ze_lan.js',"function lanResolve(pool,duo){","function lanStablePick(ids,h){const a=(ids||[]).slice().sort();if(!a.length)return null;const t=Math.abs(+lanTicket(h)||0)%1;return a[Math.min(a.length-1,Math.floor(t*a.length))]}\nfunction lanResolve(pool,duo){",log)
    # Start must keep the lobby's resolve (LAN.res). Re-running lanResolve re-shuffled the fallback
    # character when two players picked the same killer, so the lobby showed one name and the match another.
    rep(js,'ze_lan.js'," const Rz=lanResolve(pool,duo);const killers=Rz.K,survs=Rz.S;"," const Rz=LAN.res||lanResolve(pool,duo);const killers=Rz.K,survs=Rz.S;",log)
    # Fallback character when two players pick the same one: ticket-stable, not shuffle(), so a fresh resolve matches the lobby too.
    rep(js,'ze_lan.js',"for(const h of R.S)if(!R.ch[h.id]){const id=shuffle(HUNTERS.filter(x=>x.id!=='jason'&&!usedS.has(x.id)).map(x=>x.id))[0]||'marina';usedS.add(id);R.ch[h.id]={id,sk:'',taken:1};R.why[h.id]=(R.why[h.id]?R.why[h.id]+'; ':'')+(HMAP[h.sc]||{}).name+' уже занят(а)'}","for(const h of R.S)if(!R.ch[h.id]){const id=lanStablePick(HUNTERS.filter(x=>x.id!=='jason'&&!usedS.has(x.id)).map(x=>x.id),h)||'marina';usedS.add(id);R.ch[h.id]={id,sk:'',taken:1};R.why[h.id]=(R.why[h.id]?R.why[h.id]+'; ':'')+(HMAP[h.sc]||{}).name+' уже занят(а)'}",log)
    rep(js,'ze_lan.js',"for(const h of R.K)if(!R.ch[h.id]){const id=shuffle(KILLERS.filter(x=>lanOkK(x.id)&&!usedK.has(x.id)).map(x=>x.id))[0]||'chorist';usedK.add(id);R.ch[h.id]={id,sk:'',taken:1};R.why[h.id]=(R.why[h.id]?R.why[h.id]+'; ':'')+(KMAP[h.kc]||{}).name+' уже занят'}","for(const h of R.K)if(!R.ch[h.id]){const id=lanStablePick(KILLERS.filter(x=>lanOkK(x.id)&&!usedK.has(x.id)).map(x=>x.id),h)||'chorist';usedK.add(id);R.ch[h.id]={id,sk:'',taken:1};R.why[h.id]=(R.why[h.id]?R.why[h.id]+'; ':'')+(KMAP[h.kc]||{}).name+' уже занят'}",log)
    H0='<span>Вибрация / тряска экрана</span><div class="row"><div class="tog" id="sVib">Вибрация</div><div class="tog" id="sShake">Тряска</div></div>\n'
    if html.count(H0)!=1: raise SystemExit('patch failed in index.html: settings row')
    html=html.replace(H0,H0+'      <span>Запись матчей (обучение ботов) <small id="sRec51N" style="opacity:.6"></small></span><div class="row"><div class="tog" id="sRec51">Записывать</div><div class="tog" id="sRec51Exp">Экспорт</div><div class="tog" id="sRec51Clr">Очистить</div></div>\n');log.append('index.html: settings rec51 row')
    # 5.2: 7th action button (Бонни's 4th ability «Запчасть»), same look as b6
    B6='#b6{width:52px;height:52px;font-size:8.5px;right:calc(176px + env(safe-area-inset-right));bottom:calc(158px + env(safe-area-inset-bottom))}'
    if html.count(B6)!=1: raise SystemExit('patch failed in index.html: #b6 css')
    html=html.replace(B6,B6+'\n#b7{width:52px;height:52px;font-size:8.5px;right:calc(250px + env(safe-area-inset-right));bottom:calc(104px + env(safe-area-inset-bottom))}');log.append('index.html: #b7 css')
    for f in P51_EARLY+P51: js[f]=open(os.path.join(HERE,f),encoding='utf-8').read();log.append(f+' appended')
    return html, js, log
