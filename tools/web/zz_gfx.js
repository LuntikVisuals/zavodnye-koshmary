/* ================= WW engine graphics bridge (Unity URP 2D renderer) =================
   Game logic is untouched. When the native host enables it (__gfxWant) the WORLD part of renderGame is drawn by the
   Unity renderer instead of the canvas: map, walls, props, doors, generators, lockers, lights/darkness and the
   characters that have engine art (__gfxArt). Everything else that renderGame draws in the world (items, notes, traps,
   fx, characters without engine art, progress bars) goes to a transparent "world canvas" that Unity shows lit inside
   the scene; HUD, markers, auras, rings and screen overlays stay on the game canvas exactly as before.
   Each frame a numeric packet (GFX.pk) describes the state Unity needs; it is read natively, never written back. */
const GFX={cvId:0,wcv:null,wctx:null,sink:null,pk:new Float64Array(8192),n:0,str:[],strMap:new Map(),frame:0,on:false,art:null,maps:null,mapVer:0,mapId:''};
function gfxArt(){if(GFX.art===null){const s=String(window.__gfxArt||'');GFX.art={};s.split(',').forEach(x=>{if(x)GFX.art[x]=1})}return GFX.art}
function gfxMaps(){if(GFX.maps===null){const s=String(window.__gfxMaps||'pizza');GFX.maps={};s.split(',').forEach(x=>{if(x)GFX.maps[x]=1})}return GFX.maps}
function gfxFullMap(){return !!G&&!!gfxMaps()[CUR_MAP]&&!CUR_HALLO}
function gfxRoomOut(r){if(!r)return 0;if(r.outdoor)return 1;const f=r.floor||'';if(typeof MAPDEF!=='undefined'&&MAPDEF&&MAPDEF.outdoor)return (f==='grass'||f==='path'||f==='cobble')?1:0;if(typeof MAPDEF!=='undefined'&&MAPDEF&&MAPDEF.anime)return (f==='dirt'||f==='gravel'||f==='field'||f==='grass2'||f==='mud'||f==='alley')?1:0;return 0}
function gfxArtKey(ch){return ch&&ch.skinId?ch.id+'__'+ch.skinId:ch?ch.id:''}
function gfxActive(){return !!window.__gfxWant&&!!G}
function gfxOwns(e){const k=gfxArtKey(e&&e.ch);return !!k&&!!gfxArt()[k]}
function gfxS(s){s=String(s);let i=GFX.strMap.get(s);if(i===undefined){i=GFX.str.length;GFX.str.push(s);GFX.strMap.set(s,i)}return i}
function gfxP(){const p=GFX.pk;for(let i=0;i<arguments.length;i++)p[GFX.n++]=+arguments[i]||0}
function gfxBegin(cx,cy,sc){
 if(!gfxActive()){GFX.on=false;return false}
 if(!GFX.cvId)GFX.cvId=cv._cid;
 if(!GFX.wcv){GFX.wcv=document.createElement('canvas');GFX.wctx=GFX.wcv.getContext('2d');GFX.sink=document.createElement('canvas');GFX.sink.width=GFX.sink.height=1}
 const w=GFX.wcv;if(w.width!==cv.width||w.height!==cv.height){w.width=cv.width;w.height=cv.height}
 GFX.on=true;GFX.frame++;GFX.n=0;GFX.str.length=0;GFX.strMap.clear();
 ctx.clearRect(0,0,cv.width,cv.height);
 cv._cid=w._cid;ctx._sentM=null;            // world part of renderGame -> world canvas
 ctx.clearRect(0,0,cv.width,cv.height);
 GFX.cx=cx;GFX.cy=cy;GFX.sc=sc;GFX.explored=G.explored;
 return true;
}
function gfxEndWorld(){if(!GFX.on)return;cv._cid=GFX.cvId;ctx._sentM=null}
/* info overlays kept from the original draw functions (only the parts that carry game information) */
function gfxDoorInfo(c,d,px,py){if(d.broken)return;if(doorBraced(d)){const sh=G.t-(d.hitT||-9)<0.4;c.strokeStyle=sh?'rgba(255,120,60,.85)':'rgba(140,220,255,.6)';c.lineWidth=2;c.strokeRect(px+3,py+3,26,26);
  const th=breakThreshold(d,nearestKiller({x:px,y:py}));if(d.push>0.05){c.fillStyle='rgba(0,0,0,.7)';c.fillRect(px,py-8,32,5);c.fillStyle='#ff6a3a';c.fillRect(px+1,py-7,30*clamp(d.push/th,0,1),3)}}}
function gfxGenInfo(c,g,t,near){const px=g.tx*TS,py=g.ty*TS;if(near&&!g.done){c.fillStyle='rgba(0,0,0,.7)';c.fillRect(px-2,py-10,36,6);c.fillStyle='#ffd23a';c.fillRect(px-1,py-9,34*g.prog,4)}}
function gfxSurvInfo(c,s,t){if(s.hp<(s.maxHp||2)&&s.state==='normal'){c.fillStyle='#ffd23a';c.font='bold 10px sans-serif';c.textAlign='center';c.fillText('!',s.x,s.y-16)}
 if(s.state==='downed'){c.fillStyle='#ffe066';for(let i=0;i<3;i++){const a=t*3+i*TAU/3;star(c,s.x+Math.cos(a)*12,s.y-14+Math.sin(a)*4,3)}}}
function gfxKillInfo(c,k,t){if(k.stun>0){c.fillStyle='#fff';for(let i=0;i<3;i++){const a=t*5+i*TAU/3;star(c,k.x+Math.cos(a)*14,k.y-20+Math.sin(a)*4,3.5)}}}
const GFX_SST={normal:0,downed:1,carried:2,stage:3,hidden:4,vent:5,dead:6,escaped:7,tent:8};
/* packet: header | lamps | glows | gens | doors | lockers | gates | ents | lights of others | fx */
function gfxPack(V,vis,ents,kA,t){
 const n0=GFX.n;const br=S.set.bright;
 gfxP(1,GFX.frame,GFX.cx,GFX.cy,GFX.sc,cv.width,cv.height,DPR,VS,G.role==='k'?1:0,t,br,G.outage,G.power?1:0,MW,MH,TS,
   V.x,V.y,V.face,vis.near,vis.len,vis.half,V.kind==='k'?1:0,(V.kind==='s'&&V.hp===1)?1:0,G.shake||0,G.redFlash||0,GFX.mapVer);
 gfxP(LAMPS.length);for(const l of LAMPS){const n=parseInt(l.col.slice(1),16);gfxP(l.x,l.y,l.r,lampHidden(l,V)?0:l.cur,n)}
 const sg=G.outage<=0?STATIC_GLOW:[];gfxP(sg.length);for(const g of sg)gfxP(g.x,g.y,g.r,g.i*(0.8+0.2*Math.sin(G.t*7+g.x)));
 gfxP(G.gens.length);for(const g of G.gens)gfxP(g.x,g.y,g.tx,g.ty,g.prog,g.done?1:0,g.rep>0?1:0);
 gfxP(DOORLIST.length);for(const d of DOORLIST)gfxP(d.x,d.y,d.vert?1:0,d.anim,d.broken?1:0,G.t-(d.hitT||-9),d.open?1:0);
 gfxP(G.hides.length);for(const h of G.hides)gfxP(h.type==='locker'?1:0,h.tx,h.ty,h.shake>0?1:0);
 gfxP(G.gates.length);for(const g of G.gates){const [tx,ty]=g.def.tiles[0];gfxP(tx,ty,g.side,g.anim,g.open?1:0,g.lx,g.ly,g.prog)}
 // characters drawn by the engine (already filtered by the game's own visibility rules)
 let ne=0;const at=GFX.n;gfxP(0);
 for(const e of ents){if(!gfxOwns(e))continue;ne++;
  if(e.kind==='s')gfxP(0,gfxS(gfxArtKey(e.ch)),e.x,e.y,e.face,GFX_SST[e.state]||0,e.moving?1:0,e.sprint?1:0,e.hp,e.invis>0?0.4:1,e.repairing||e.act?1:0,e.burst||0,0,0,0,e===V?1:0);
  else{const ci=G.killers.indexOf(e);const cs=e.carry?G.surv.indexOf(e.carry):-1;gfxP(1,gfxS(gfxArtKey(e.ch)),e.x,e.y,e.face,0,e.moving?1:0,0,0,kA[ci]===undefined?1:kA[ci],e.swing||0,e.lunge||0,e.wipe||0,e.stun||0,e===V?1:0,cs,cs>=0?gfxS(e.carry.ch.id):-1,e.carry&&gfxOwns(e.carry)?1:0)}}
 GFX.pk[at]=ne;
 // other survivors' flashlights (as renderDark)
 const ol=[];for(const o of G.surv){if(o===V||o.state!=='normal'||o.invis>0&&G.role==='k')continue;if(dxy(o.x,o.y,GFX.cx,GFX.cy)>W/VS)continue;ol.push(o)}
 gfxP(ol.length);for(const o of ol){const p=viewParams(o);gfxP(o.x,o.y,o.face,p.len,p.half)}
 // fx that light the dark + hits (blood)
 gfxP(G.fx.length);for(const f of G.fx){const ty=f.type==='flash'?1:f.type==='cone'?2:f.type==='hit'?3:f.type==='puff'?4:0;gfxP(ty,f.x,f.y,f.t,f.r||0,f.a||0)}
 // survivors (all, for blood trails / downed pools): x,y,state,hp
 gfxP(G.surv.length);for(const s of G.surv)gfxP(s.x,s.y,GFX_SST[s.state]||0,s.hp,s.moving?1:0);
 // survivors' crosses light their room (as crossDarkLight): x,y,strength
 const cl=crossList();gfxP(cl.length);for(const cr of cl){const hit=G.t-cr.hitT<0.2?0.25:0;gfxP(cr.x,cr.y,Math.min(1,(0.93+0.05*Math.sin(G.t*5.3+cr.x)-hit)*Math.max(0.9,br)))}
 if(GFX.n>GFX.pk.length-512){const nb=new Float64Array(GFX.pk.length*2);nb.set(GFX.pk);GFX.pk=nb}
 return GFX.n-n0;
}
/* static map description for the engine (sent once per map load; mapVer changes when the map changes) */
function gfxMap(){return {id:CUR_MAP,full:gfxFullMap()?1:0,MW,MH,TS,tiles,objAt,roomOf,rooms:ROOMS.map(r=>[r.id,r.x,r.y,r.w,r.h,r.floor,r.wall,gfxRoomOut(r),r.hedge?1:0,r.wk||''].join('|')).join(';'),
 stage:[STAGE_Z.x0,STAGE_Z.y0,STAGE_Z.x1,STAGE_Z.y1],slots:STAGE_SLOTS.flat(),curtain:[MAPDEF.curtain.x0,MAPDEF.curtain.x1,MAPDEF.curtain.y],
 grates:GRATE_T.flat(),speakers:SPEAKER_T.flat(),gatesDef:GATE_DEF.map(g=>[g.tiles[0][0],g.tiles[0][1],g.side]).flat(),vents:(MAPDEF.VENT_PAIRS||[]).flat(2)}}
window.__gfx=GFX;window.__gfxMap=gfxMap;
{const _lm=loadMap;loadMap=function(){const r=_lm.apply(this,arguments);GFX.mapVer++;try{window.__gfxWarm={id:CUR_MAP,ver:GFX.mapVer}}catch(e){}return r}}
