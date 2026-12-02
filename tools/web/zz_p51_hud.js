/* ===== Patch 5.1: new HUD look (same information as before): timer + generators panel, notes chip, team roster.
   Drawn with the same canvas API; positions/sizes stay inside the old footprint so nothing else moves. ===== */
function wwGlass(c,x,y,w,h,r,accent){
 const g=c.createLinearGradient(x,y,x,y+h);g.addColorStop(0,'rgba(22,20,26,.82)');g.addColorStop(1,'rgba(8,8,10,.74)');
 c.fillStyle=g;rrect(c,x,y,w,h,r);c.fill();
 c.strokeStyle='rgba(255,255,255,.09)';c.lineWidth=1;rrect(c,x+0.5,y+0.5,w-1,h-1,r);c.stroke();
 if(accent){c.fillStyle=accent;rrect(c,x+3,y+6,2.5,h-12,1.2);c.fill()}
}
function wwSpaced(c,t,x,y,sp){for(const ch of t){c.fillText(ch,x,y);x+=c.measureText(ch).width+sp}return x}
function wwGenIcon(c,x,y,s,state,p){ // small generator pictogram: body, vent lines, lamp
 c.fillStyle=state===2?'#2c6b3a':state===1?'#5a4a1c':'#2a2a2e';rrect(c,x-s,y-s*0.72,s*2,s*1.44,s*0.25);c.fill();
 c.strokeStyle=state===2?'#8dffa6':state===1?'#ffd23a':'rgba(255,255,255,.28)';c.lineWidth=1;rrect(c,x-s+0.5,y-s*0.72+0.5,s*2-1,s*1.44-1,s*0.25);c.stroke();
 c.fillStyle='rgba(0,0,0,.35)';for(let i=0;i<3;i++)c.fillRect(x-s*0.7,y-s*0.35+i*s*0.3,s*0.8,s*0.12);
 c.fillStyle=state===2?'#9fffb0':state===1?'#ffcf4a':'#5a2020';c.beginPath();c.arc(x+s*0.5,y-s*0.1,s*0.22,0,TAU);c.fill();
 if(state===1&&p>0){c.fillStyle='rgba(0,0,0,.5)';c.fillRect(x-s,y+s*0.9,s*2,2);c.fillStyle='#ffd23a';c.fillRect(x-s,y+s*0.9,s*2*clamp(p,0,1),2)}
}
const _wwHudFace={};
function wwHudFace(c,s,cx,cy,r){
 const ch=s.ch,id=ch.id,sk=ch.skinId||'';const key=id+'|'+sk;
 let cv=_wwHudFace[key];
 if(!cv){cv=document.createElement('canvas');cv.width=cv.height=64;const x=cv.getContext('2d');
  x.beginPath();x.arc(32,32,32,0,TAU);x.clip();x.fillStyle=ch.col||'#333';x.fillRect(0,0,64,64);
  try{drawHunterFace(x,id,32,38,30,null,ch)}catch(e){x.fillStyle='#fff';x.font='bold 28px sans-serif';x.textAlign='center';x.textBaseline='middle';x.fillText((ch.name||'?')[0],32,34)}
  _wwHudFace[key]=cv}
 c.save();c.beginPath();c.arc(cx,cy,r,0,TAU);c.clip();c.globalAlpha=s.state==='dead'?0.4:1;c.drawImage(cv,cx-r,cy-r,r*2,r*2);c.restore();
}
function wwHud51(V,top){
 const c=ctx;
 // ---- timer + generators
 const low=G.timer<30;
 wwGlass(c,8,top,178,46,9,G.power?'#7fff9a':low?'#ff5a5a':'#ffd23a');
 c.textAlign='left';c.textBaseline='middle';
 c.font='bold 19px sans-serif';c.fillStyle=low?'#ff6a6a':'#f4ecdc';c.fillText(fmtT(G.timer),17,top+14);
 c.font='bold 8px sans-serif';c.fillStyle=G.power?'#9fe8b0':'#a39d8e';wwSpaced(c,(G.power?'выход открыт':'до рассвета').toUpperCase(),74,top+14,1.2);
 if(G.ev){c.font='bold 13px sans-serif';c.fillStyle='#ffa030';c.fillText('🎃 '+G.pk+(G.pkBots?'  (боты: '+G.pkBots+')':''),17,top+34)}
 else{
  const need=G.gensNeed,done=Math.min(G.gensDone,need);
  // one pictogram per needed generator: done ones lit; the next ones show the best progress among unfinished gens
  const open=G.gens.filter(g=>!g.done).map(g=>g.prog).sort((a,b)=>b-a);
  const n=Math.min(need,7),s=6.2,gap=15;
  for(let i=0;i<n;i++){const st=i<done?2:(open[i-done]>0?1:0);wwGenIcon(c,23+i*gap,top+33,s,st,st===1?open[i-done]:0)}
  c.font='bold 13px sans-serif';c.fillStyle=G.power?'#7fff9a':'#ffd23a';
  c.fillText(done+'/'+need+(G.power?'  ПИТАНИЕ ЕСТЬ':''),21+n*gap,top+34);
 }
 if(G.role==='s'&&!G.ev){wwGlass(c,8,top+50,112,18,6,null);c.font='bold 10px sans-serif';c.fillStyle=G.notes.length?'#9fdcff':'#7a8a94';c.fillText('📜 Записки '+S.notes.length+'/'+NOTES.length,14,top+59.5)}
 // ---- team roster: card per survivor, character portrait, status ring with the same timers as before
 let x=196;
 for(const s of G.surv){
  const st=s.state;let col='#5f5';if(s.hp===1)col='#fd3';if(st==='downed'||st==='carried')col='#f83';if(st==='stage')col='#f33';if(st==='dead')col='#555';if(st==='escaped')col='#3cf';
  const cx=x+17,cy=top+17,me=s===G.you;
  wwGlass(c,x,top,34,me?44:38,9,null);
  if(me){c.strokeStyle='rgba(255,255,255,.5)';c.lineWidth=1;rrect(c,x+0.5,top+0.5,33,43,9);c.stroke()}
  c.fillStyle='rgba(0,0,0,.55)';c.beginPath();c.arc(cx,cy,12.5,0,TAU);c.fill();
  wwHudFace(c,s,cx,cy,9.7);
  if(st==='dead'||st==='escaped'){c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.arc(cx,cy,9.7,0,TAU);c.fill();c.fillStyle='#fff';c.font='bold 11px sans-serif';c.textAlign='center';c.fillText(st==='dead'?'✕':'✓',cx,cy+0.5)}
  c.strokeStyle='rgba(255,255,255,.12)';c.lineWidth=2.2;c.beginPath();c.arc(cx,cy,12.5,0,TAU);c.stroke();
  c.strokeStyle=col;c.lineWidth=2.2;c.beginPath();let f=1;if(st==='downed')f=s.bleed/45;if(st==='stage')f=s.stageT/(s.stageMax||(G.duo?50:40));if(st==='carried')f=1-s.wiggle;c.arc(cx,cy,12.5,-Math.PI/2,-Math.PI/2+TAU*clamp(f,0,1));c.stroke();
  if(st==='normal'){const n=Math.max(1,s.maxHp||2),pw=Math.min(7,22/n);for(let i=0;i<n;i++){c.fillStyle=i<s.hp?col:'rgba(255,255,255,.15)';c.fillRect(cx-n*pw/2+i*pw+0.5,top+33,pw-1.5,2)}}
  if(me){c.fillStyle='#fff';c.font='bold 7px sans-serif';c.fillText('ТЫ',cx,top+39.5)}
  x+=38;
 }
 c.textAlign='left';
}
