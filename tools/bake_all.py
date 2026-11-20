# Bakes high-res sprites from the ORIGINAL v4.0.1 drawing code (same art, higher resolution) + exports exact map data.
import asyncio,json,base64,os,sys
from playwright.async_api import async_playwright
OUT='/workspace/ww-native/Assets/Resources/Art/'
DATA='/workspace/ww-native/Assets/Resources/Data/'
SURV=['marina','artem','lida','gleb','ksenia','pavel','rosa','cassidy','priest','musashi','pierre','arthur','jason']
KILL=['chorist','huntsman','announcer','midnight','moloch','springtrap','freddy','hippo86','catdog','spinner','grimy','dolly','ryuk','michael','ennard','mikami','krik','suzuya','e001','jester','echo','drowned']
MAPS=['pizza','park','anime','winslow','aqua']
dk=open('base_drawKillTop.js').read().replace('const jit=k.moving?Math.sin(t*20)*0.04:0;','const jit=0;').replace('function drawKillTop(','function __dkt(')
JS=r"""
async ([SURV,KILL,MAPIDS,dk])=>{
 (0,eval)(dk);
 const out={};const SC=4;
 const mk=(w,h,sc)=>{const cv=document.createElement('canvas');cv.width=w*sc;cv.height=h*sc;const c=cv.getContext('2d');c.scale(sc,sc);return [cv,c]};
 const put=(name,cv)=>{out[name]=cv.toDataURL('image/png')};
 const _star=star;
 // entities: canvas 64x64 world px centred
 const N=12;
 window.G=window.G||null;
 const fakeG={t:0,outage:0,killers:[],surv:[],role:'s'};
 const oldG=ZK.G;
const errs=[];
 for(const id of SURV){const ch=HUNTERS.find(h=>h.id===id);try{
  const base={kind:'s',ch,x:32,y:32,face:0,hp:2,maxHp:2,state:'normal',moving:false,sprint:false,r:11};
  for(let i=0;i<N;i++){const [cv,c]=mk(64,64,SC);const t=(i/N)*TAU/12;drawSurvTop(c,Object.assign({},base,{moving:true}),t);put('s_'+id+'_w'+i,cv)}
  {const [cv,c]=mk(64,64,SC);drawSurvTop(c,base,0);put('s_'+id+'_idle',cv)}
  {star=function(){};const [cv,c]=mk(64,64,SC);drawSurvTop(c,Object.assign({},base,{state:'downed'}),0);put('s_'+id+'_down',cv);star=_star}
  {const [cv,c]=mk(64,64,SC);drawCarried(c,{x:32,y:32,face:0,carry:{ch}},0);put('s_'+id+'_carried',cv)}
 }catch(e){errs.push(id+':'+e)}}
 const BASEK=['chorist','huntsman','announcer','midnight'];
 for(const id of KILL){const ch=KILLERS.find(h=>h.id===id);const DK=BASEK.includes(id)?__dkt:drawKillTop;if(id==='suzuya')(0,eval)("G={t:0,outage:0,killers:[],surv:[],fx:[],role:'s',gens:[],hides:[],traps:[],decoys:[]}");try{
  const base={kind:'k',ch,x:48,y:48,face:0,moving:false,swing:0,stun:0,carry:null,r:15};
  for(let i=0;i<N;i++){const [cv,c]=mk(96,96,SC);const t=(i/N)*TAU/9;DK(c,Object.assign({},base,{moving:true}),t);put('k_'+id+'_w'+i,cv)}
  {const [cv,c]=mk(96,96,SC);DK(c,base,0);put('k_'+id+'_idle',cv)}
  {const [cv,c]=mk(96,96,SC);DK(c,Object.assign({},base,{stun:1}),0);put('k_'+id+'_stun',cv)}
 }catch(e){errs.push(id+':'+e)}(0,eval)('G=null')}
 // swing arcs (killer local frame), 8 frames over swing 0.25..0
 for(let i=0;i<8;i++){const [cv,c]=mk(96,96,SC);const sw=0.25*(1-i/8);c.translate(48,48);c.strokeStyle='rgba(255,255,255,.7)';c.lineWidth=3;c.beginPath();c.arc(8,0,26,-0.9+(1-sw/0.25)*1.2,-0.2+(1-sw/0.25)*1.2);c.stroke();put('fx_swing'+i,cv)}
 // items
 for(const it of ['torch','tool','med','decoy']){const [cv,c]=mk(40,40,SC);drawItemIcon(c,it,20,20,15);put('it_'+it,cv);const [cv2,c2]=mk(40,40,SC);drawItemIcon(c2,it,20,20,20);put('ic_'+it,cv2)}
 // note (lore paper)
 {const [cv,c]=mk(32,32,SC);c.translate(16,16);c.rotate(-0.18);c.fillStyle='#e8e0c8';c.fillRect(-7,-9,14,18);c.fillStyle='#d0c6a8';c.fillRect(3,-9,4,4);c.fillStyle='#6a604c';for(let k=-5;k<=5;k+=3)c.fillRect(-5,k,9,1);put('note',cv)}
 // trap
 {const [cv,c]=mk(32,32,SC);const x=16,y=16;c.strokeStyle='#888';c.lineWidth=2;c.beginPath();c.arc(x,y,9,0,TAU);c.stroke();c.fillStyle='#bbb';for(let i=0;i<8;i++){const a=i/8*TAU;c.fillRect(x+Math.cos(a)*9-1,y+Math.sin(a)*9-1,2,2)}c.fillStyle='#e33';c.beginPath();c.arc(x,y,3,0,TAU);c.fill();put('trap',cv)}
 // doors: leaf pivots. vertical leaf drawn at (px+16,py) pivot; horizontal at (px,py+16)
 {const [cv,c]=mk(64,64,SC);c.translate(32,32);c.fillStyle='#3a2214';c.fillRect(-4,0,8,32);c.fillStyle='#6a4026';c.fillRect(-3,1,6,30);c.fillStyle='#c9a227';c.fillRect(-2,20,4,3);put('door_v',cv)}
 {const [cv,c]=mk(64,64,SC);c.translate(32,32);c.fillStyle='#3a2214';c.fillRect(0,-4,32,8);c.fillStyle='#6a4026';c.fillRect(1,-3,30,6);c.fillStyle='#9cf';c.globalAlpha=.4;c.fillRect(10,-2,10,4);c.globalAlpha=1;c.fillStyle='#c9a227';c.fillRect(24,-2,3,4);put('door_h',cv)}
 {const [cv,c]=mk(32,32,SC);c.fillStyle='#3a2214';c.translate(16,16);c.rotate(0.6);c.fillRect(-14,-3,20,6);c.rotate(1.2);c.fillRect(-4,-3,14,5);put('door_broken',cv)}
 // generator bodies (no LEDs; drawn live)
 for(const done of [0,1]){const [cv,c]=mk(32,32,SC);const px=0,py=0;c.fillStyle='rgba(0,0,0,.45)';c.fillRect(px+3,py+5,28,28);c.fillStyle=done?'#2e4a32':'#4a4436';c.fillRect(px+2,py+2,28,27);
  c.save();c.beginPath();c.rect(px+2,py+22,28,7);c.clip();for(let x=px-6;x<px+32;x+=8){c.fillStyle='#d4a52a';c.beginPath();c.moveTo(x,py+29);c.lineTo(x+4,py+29);c.lineTo(x+11,py+22);c.lineTo(x+7,py+22);c.fill()}c.restore();c.fillStyle='#222';c.fillRect(px+6,py+6,20,12);put('gen'+done,cv)}
 // locker (for shake overlay)
 {const [cv,c]=mk(32,32,SC);c.fillStyle='#050405';c.fillRect(0,0,32,32);drawLocker(c,0,0,0);put('locker',cv)}
 // gate shutter stripe block (TS x 2TS)
 {const [cv,c]=mk(32,64,SC);c.fillStyle='#3a3a3a';c.fillRect(0,0,32,64);for(let y=0;y<64;y+=8){c.fillStyle=(y/8)%2?'#d4a52a':'#1a1a1a';c.fillRect(2,y,28,4)}put('gate_shutter',cv)}
 // faces (jumpscare / reveal): killers jaw frames, survivors portraits
 for(const id of KILL){try{for(let j=0;j<5;j++){const [cv,c]=mk(260,300,2.5);drawAnimFace(c,id,130,168,100,1.0,j/4,1);put('face_k_'+id+'_'+j,cv)}}catch(e){errs.push('face '+id+':'+e)}}
 for(const id of SURV){try{for(const mood of ['normal','scared']){const [cv,c]=mk(120,120,3);drawHunterFace(c,id,60,62,100,mood);put('face_s_'+id+'_'+mood,cv)}}catch(e){errs.push('face '+id+':'+e)}}
 // maps
 const maps={};
 for(const id of MAPIDS){loadMap(id,false);
  const cv=buildMapCanvas(2);put('map_'+id,cv);
  const M=MAPS[id];
  maps[id]={def:JSON.parse(JSON.stringify(M,(k,v)=>typeof v==='function'?undefined:v)),tiles:Array.from(tiles),roomOf:Array.from(roomOf),objAt:Array.from(objAt),litGrid:Array.from(litGrid,v=>Math.round(v*1e6)/1e6),
   lamps:LAMPS.map(l=>({x:l.x,y:l.y,r:l.r,i:l.i,type:l.type,col:l.col,pts:l.pts.map(v=>Math.round(v*100)/100)})),
   doors:DOOR_T.map(([x,y])=>({x,y,vert:tiles[I(x,y-1)]===1&&tiles[I(x,y+1)]===1})),staticGlow:STATIC_GLOW,grates:ventGrates()}}
 return {img:out,maps,errs};
}"""
async def main():
  async with async_playwright() as p:
    b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox'])
    pg=await b.new_page(viewport={'width':960,'height':540})
    errs=[];pg.on('pageerror',lambda e: errs.append(str(e)))
    await pg.goto('file:///workspace/horror-game-v401.html');await pg.wait_for_timeout(1500)
    await pg.add_script_tag(path="zz_unity_gens.js");print("moves",await pg.evaluate("()=>JSON.stringify(window.__wwGenMoves)"))
    await pg.evaluate("()=>{window.MAPS_={}}")
    r=await pg.evaluate(JS,[SURV,KILL,MAPS,dk])
    for k,v in r['img'].items():
      open(OUT+k+'.png','wb').write(base64.b64decode(v.split(',')[1]))
    for k,v in r['maps'].items(): json.dump(v,open(DATA+'map_'+k+'.json','w'),ensure_ascii=False,separators=(',',':'))
    print(len(r['img']),errs[:5],r['errs']);await b.close()
asyncio.run(main())
