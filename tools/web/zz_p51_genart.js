/* ===== Patch 5.1: detailed generator (canvas; also the source the engine bakes its generator sprite from).
   Steel skid with bolts, housing with seams and a vent grille, fuel tank, control panel (2 stage lamps as before, gauge whose
   needle shows the repair, switches), hazard band, cables to the floor with plugs, wear and rust. Same 1-tile footprint. ===== */
function wwH(a,b,i){let h=(a*73856093)^(b*19349663)^(i*83492791);h=(h^(h>>>13))*1274126177;return ((h^(h>>>16))>>>0)/4294967296}
drawGen=function(c,g,t,near){
 const px=g.tx*TS,py=g.ty*TS;const done=g.done,broken=g.wwSmokeT>G_t();
 // floor shadow + cables first (under the body)
 c.fillStyle='rgba(0,0,0,.42)';rrect(c,px+2,py+6,30,27,4);c.fill();
 const cab=[['#1a1a1a','#d43a2a',0],['#1a1a1a','#e8b820',1],['#141414','#3a3a3a',2]];
 for(const [col,tip,i] of cab){const s=wwH(g.tx,g.ty,i);const x0=px+(i===2?3:29),y0=py+18+i*3,x1=px+(i===2?-4-s*5:36+s*5),y1=py+26+s*8;
  c.strokeStyle='rgba(0,0,0,.5)';c.lineWidth=2.6;c.beginPath();c.moveTo(x0,y0+1);c.bezierCurveTo(x0+(x1-x0)*0.6,y0+8,x1-(x1-x0)*0.2,y1-6,x1,y1+1);c.stroke();
  c.strokeStyle=col;c.lineWidth=2;c.beginPath();c.moveTo(x0,y0);c.bezierCurveTo(x0+(x1-x0)*0.6,y0+7,x1-(x1-x0)*0.2,y1-7,x1,y1);c.stroke();
  c.strokeStyle='rgba(255,255,255,.12)';c.lineWidth=0.6;c.beginPath();c.moveTo(x0,y0-0.6);c.bezierCurveTo(x0+(x1-x0)*0.6,y0+6.4,x1-(x1-x0)*0.2,y1-7.6,x1,y1-0.6);c.stroke();
  c.fillStyle=tip;c.fillRect(x1-1.8,y1-1.8,3.6,3.6);c.fillStyle='rgba(0,0,0,.4)';c.fillRect(x1-1.8,y1+0.8,3.6,1)}
 // skid frame
 c.fillStyle='#2b2d30';c.fillRect(px+1,py+25,30,5);c.fillStyle='#3d4045';c.fillRect(px+1,py+25,30,1.2);
 c.fillStyle='#8a8f96';for(const bx of [3,15.5,28]){c.beginPath();c.arc(px+bx,py+27.6,0.9,0,TAU);c.fill()}
 // housing
 const body=done?['#3c6b45','#26462d']:['#5b5a48','#3a392e'];
 const hg=c.createLinearGradient(px,py+2,px,py+26);hg.addColorStop(0,body[0]);hg.addColorStop(1,body[1]);c.fillStyle=hg;rrect(c,px+2,py+2,28,24,2.5);c.fill();
 c.strokeStyle='rgba(0,0,0,.55)';c.lineWidth=1;rrect(c,px+2.5,py+2.5,27,23,2.5);c.stroke();
 c.strokeStyle='rgba(255,255,255,.10)';c.beginPath();c.moveTo(px+4,py+3.2);c.lineTo(px+28,py+3.2);c.stroke();
 // fuel tank (left) with cap
 const tg=c.createLinearGradient(px+3,0,px+10,0);tg.addColorStop(0,'#6a2a22');tg.addColorStop(0.45,'#9a3e30');tg.addColorStop(1,'#4a1c16');c.fillStyle=tg;rrect(c,px+3.5,py+4,6.5,14,3);c.fill();
 c.fillStyle='#c9c2b0';c.beginPath();c.arc(px+6.75,py+5.6,1.3,0,TAU);c.fill();c.fillStyle='rgba(0,0,0,.35)';c.fillRect(px+3.5,py+11,6.5,0.8);
 // vent grille (top right)
 c.fillStyle='#1c1c1c';rrect(c,px+12,py+4,15.5,5.5,1);c.fill();c.fillStyle='rgba(150,150,150,.35)';for(let i=0;i<6;i++)c.fillRect(px+13+i*2.5,py+4.8,1,4);
 // control panel
 c.fillStyle='#151617';rrect(c,px+11.5,py+11,16.5,9.5,1.2);c.fill();c.strokeStyle='rgba(255,255,255,.08)';c.lineWidth=0.6;rrect(c,px+11.8,py+11.3,15.9,8.9,1.2);c.stroke();
 for(let i=0;i<2;i++){const lit=g.prog>=(i+1)*0.5-1e-6;const x=px+14+i*4.4,y=py+14;c.fillStyle=lit?'#5f5':'#410';c.beginPath();c.arc(x,y,1.7,0,TAU);c.fill();
  if(lit){c.fillStyle='rgba(120,255,120,.35)';c.beginPath();c.arc(x,y,3.2,0,TAU);c.fill()}c.fillStyle='rgba(255,255,255,.5)';c.fillRect(x-0.9,y-1.1,0.8,0.6)}
 // gauge: needle = repair progress
 const gx=px+24.2,gy=py+15.2;c.fillStyle='#d8d2c0';c.beginPath();c.arc(gx,gy,3.1,0,TAU);c.fill();c.strokeStyle='#222';c.lineWidth=0.6;c.stroke();
 c.strokeStyle='#c22';c.lineWidth=0.5;c.beginPath();c.arc(gx,gy,2.5,Math.PI*0.15,Math.PI*0.45);c.stroke();
 const na=Math.PI*0.8+Math.PI*1.4*clamp(g.prog,0,1)+(broken?Math.sin(G_t()*40)*0.2:0);c.strokeStyle='#111';c.lineWidth=0.7;c.beginPath();c.moveTo(gx,gy);c.lineTo(gx+Math.cos(na)*2.6,gy+Math.sin(na)*2.6);c.stroke();
 // switches
 for(let i=0;i<3;i++){c.fillStyle='#777';c.fillRect(px+13+i*2.6,py+17.6,1.4,2);c.fillStyle=(i===0&&g.prog>0)||done?'#ddd':'#555';c.fillRect(px+13+i*2.6,py+17.2,1.4,0.9)}
 // hazard band (kept from the original look)
 c.save();c.beginPath();c.rect(px+2.5,py+21.5,27,3.6);c.clip();for(let x=px-6;x<px+32;x+=5){c.fillStyle='#d4a52a';c.beginPath();c.moveTo(x,py+25.1);c.lineTo(x+2.5,py+25.1);c.lineTo(x+6.1,py+21.5);c.lineTo(x+3.6,py+21.5);c.fill()}c.restore();
 // wear: rust spots and scratches (fixed per generator)
 for(let i=0;i<5;i++){const rx=px+3+wwH(g.tx,g.ty,10+i)*25,ry=py+3+wwH(g.tx,g.ty,20+i)*20;c.fillStyle='rgba(110,55,25,'+(0.18+wwH(g.tx,g.ty,30+i)*0.25)+')';c.beginPath();c.arc(rx,ry,0.6+wwH(g.tx,g.ty,40+i)*1.4,0,TAU);c.fill()}
 c.strokeStyle='rgba(255,255,255,.12)';c.lineWidth=0.4;for(let i=0;i<3;i++){const sx=px+4+wwH(g.tx,g.ty,50+i)*22,sy=py+4+wwH(g.tx,g.ty,60+i)*16;c.beginPath();c.moveTo(sx,sy);c.lineTo(sx+2+wwH(g.tx,g.ty,70+i)*3,sy+0.8);c.stroke()}
 // states
 if(done){c.fillStyle='rgba(120,255,140,'+(0.35+0.2*Math.sin(t*4))+')';c.beginPath();c.arc(px+16,py+16,20,0,TAU);c.fill()}
 else if(g.rep>0&&Math.random()<0.3){c.fillStyle='#ffe066';for(let i=0;i<3;i++)c.fillRect(px+16+rnd(-14,14),py+rnd(0,10),1.6,1.6)}
 if(broken)wwGenBrokenFx(c,g,t,px,py);
 if(near&&!done){c.fillStyle='rgba(0,0,0,.7)';c.fillRect(px-2,py-10,36,6);c.fillStyle='#ffd23a';c.fillRect(px-1,py-9,34*g.prog,4);
}
};
function G_t(){return G?G.t:0}

function wwGenBrokenFx(c,g,t,px,py){const k=(g.wwSmokeT-G_t())/WW51.GEN.smoke;for(let i=0;i<4;i++){const ph=(t*0.7+i*0.25)%1;c.fillStyle='rgba(70,70,74,'+(0.45*(1-ph)*k).toFixed(3)+')';c.beginPath();c.arc(px+20+Math.sin(i*2+t)*3,py+5-ph*18,2+ph*6,0,TAU);c.fill()}
  if(Math.random()<0.25){c.fillStyle='#ffd27a';c.fillRect(px+13+rnd(0,12),py+11+rnd(0,8),1.4,1.4)}
  if(Math.sin(t*14)>0){c.fillStyle='rgba(255,60,40,.85)';c.beginPath();c.arc(px+14,py+14,1.7,0,TAU);c.fill()}}
{const _gi=gfxGenInfo;gfxGenInfo=function(c,g,t,near){if(g.wwSmokeT>G_t()&&!g.done)wwGenBrokenFx(c,g,t,g.tx*TS,g.ty*TS);return _gi.apply(this,arguments)}}
