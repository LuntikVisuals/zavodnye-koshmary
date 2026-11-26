/* ===== Patch 5.1 «Замок» art: castle floors, stone walls, hedges, the throne, the moat and drawbridge, the princess bed,
   barrels, wine and weapon racks, feast tables, wardrobes (hiding spots), torches with live flames and visual-only rain. ===== */
function c51InRoom(x,y,id){const r=ROOMS.find(q=>q.id===id);return r&&x>=r.x&&x<r.x+r.w&&y>=r.y&&y<r.y+r.h}
function c51WallKind(x,y){if(!isCastle())return '';
 if(c51InRoom(x,y,'garden'))return 'hedge';if(c51InRoom(x,y,'yard'))return (x>=59&&x<=60&&y>=17&&y<=18)?'well':'hedge';
 if(c51InRoom(x,y,'stable'))return 'stall';if(c51InRoom(x,y,'throne'))return y===24?'throne':'pillar';if(c51InRoom(x,y,'armory'))return 'armor';return 'stone'}
function c51Moat(x,y){const m=MAPDEF.MOAT;return m&&y>=m.y0&&y<=m.y1&&x>=m.x0&&x<=m.x1&&(x<m.bx0||x>m.bx1)}
// ---- floors
{const _ft=drawFloorTile;drawFloorTile=function(c,x,y,r,R){if(!isCastle())return _ft.apply(this,arguments);const f=r?r.floor:'cflag';const px=x*TS,py=y*TS;
 if(f==='cflag'||f==='ccell'){const dark=f==='ccell';c.fillStyle=dark?'#1c1a19':'#24221f';c.fillRect(px,py,TS,TS);
  // irregular flagstones: 2–3 slabs per tile, offset per row
  const o=(y%2)*11;for(let k=-1;k<3;k++){const sx=px+((k*16+o)%32+32)%32-6,w=14+((x*7+y*3+k)%3)*4;const v=((x*13+y*7+k*5)%5);c.fillStyle=dark?['#2a2725','#262321','#2e2a27','#24211f','#2b2826'][v]:['#3a3632','#34302d','#403b36','#36322e','#3d3834'][v];
   c.fillRect(sx+1,py+1+(k&1)*15,w,14)}
  c.strokeStyle='rgba(0,0,0,.35)';c.lineWidth=1;c.strokeRect(px+.5,py+.5,TS-1,TS-1);if(R()<.18){c.strokeStyle='rgba(0,0,0,.4)';c.beginPath();const a=px+R()*TS,b=py+R()*TS;c.moveTo(a,b);c.lineTo(a+R()*10-5,b+R()*10-5);c.lineTo(a+R()*12-6,b+R()*12-6);c.stroke()}
  if(dark&&R()<.25){c.fillStyle='rgba(170,150,80,.28)';for(let k=0;k<5;k++){c.save();c.translate(px+R()*TS,py+R()*TS);c.rotate(R()*3);c.fillRect(-4,0,8,1);c.restore()}}return}
 if(f==='cthrone'){for(let j=0;j<2;j++)for(let i=0;i<2;i++){c.fillStyle=((x*2+i+y*2+j)%2)?'#2a2226':'#4a4044';c.fillRect(px+i*16,py+j*16,16,16)}c.fillStyle='rgba(255,255,255,.04)';c.fillRect(px+2,py+2,12,3);c.fillStyle='rgba(0,0,0,.25)';c.fillRect(px,py,TS,TS);return}
 if(f==='ccellar'){c.fillStyle='#1e1a17';c.fillRect(px,py,TS,TS);for(let j=0;j<4;j++){const off=(j%2)*8;for(let i=-1;i<2;i++){c.fillStyle=((i+j+x)%3)?'#2c2520':'#28211c';c.fillRect(px+i*16+off+1,py+j*8+1,14,6)}}
  if(R()<.2){c.fillStyle='rgba(40,60,50,.35)';c.beginPath();c.ellipse(px+R()*TS,py+R()*TS,7,4,R()*3,0,TAU);c.fill()}return}
 if(f==='cwood'){c.fillStyle='#2e1c10';c.fillRect(px,py,TS,TS);for(let k=0;k<4;k++){c.fillStyle=((k+y)%2)?'#3c2616':'#36220f';c.fillRect(px,py+k*8,TS,7);c.fillStyle='rgba(0,0,0,.3)';c.fillRect(px+((x*11+k*9)%TS),py+k*8,1,7)}return}
 if(f==='cgrass'){c.fillStyle='#16241a';c.fillRect(px,py,TS,TS);for(let k=0;k<10;k++){c.fillStyle=R()<.5?'#1e3324':'#122016';c.fillRect(px+R()*30,py+R()*30,2,3+R()*2)}if(R()<.08){c.fillStyle='rgba(200,190,230,.5)';c.beginPath();c.arc(px+R()*TS,py+R()*TS,1.4,0,TAU);c.fill()}return}
 if(f==='ccobble'){c.fillStyle='#1e1c1a';c.fillRect(px,py,TS,TS);for(let j=0;j<4;j++)for(let i=0;i<4;i++){c.fillStyle=((i*3+j+x+y*2)%4)?'#2e2b28':'#363230';c.beginPath();c.ellipse(px+i*8+4+(j%2)*2,py+j*8+4,3.6,3,0,0,TAU);c.fill()}c.fillStyle='rgba(120,150,190,.06)';c.fillRect(px,py,TS,TS);return}
 if(f==='cmud'){c.fillStyle='#211b15';c.fillRect(px,py,TS,TS);for(let k=0;k<6;k++){c.fillStyle=R()<.5?'#2a221a':'#1a1510';c.beginPath();c.ellipse(px+R()*TS,py+R()*TS,3+R()*4,2+R()*2,R()*3,0,TAU);c.fill()}return}
 if(f==='cstraw'){c.fillStyle='#2a2216';c.fillRect(px,py,TS,TS);c.strokeStyle='rgba(190,160,80,.35)';c.lineWidth=1;c.beginPath();for(let k=0;k<9;k++){const a=px+R()*TS,b=py+R()*TS,an=R()*3;c.moveTo(a,b);c.lineTo(a+Math.cos(an)*7,b+Math.sin(an)*7)}c.stroke();return}
 return _ft.apply(this,arguments)}}
// ---- walls
function c51Stone(c,px,py,col,R,face){c.fillStyle=face?col:'#17141a';c.fillRect(px,py,TS,TS);
 const rows=face?2:4,h=face?7:8;for(let j=0;j<rows;j++){const off=(j%2)*8;for(let i=-1;i<3;i++){c.fillStyle=face?shade(col,((i+j)%3-1)*.06):'rgba(255,255,255,'+(0.02+((i+j)%3)*0.012)+')';c.fillRect(px+i*16+off+1,py+(face?TS-15:0)+j*h+1,14,h-1)}}}
{const _wt=drawWallTile;drawWallTile=function(c,x,y,R){if(!isCastle())return _wt.apply(this,arguments);const px=x*TS,py=y*TS;const k=c51WallKind(x,y);
 const below=y+1<MH?tiles[I(x,y+1)]:1;
 if(k==='hedge'){c.fillStyle='rgba(0,0,0,.45)';c.fillRect(px+2,py+4,TS,TS);c.fillStyle='#0f1d12';c.fillRect(px,py,TS,TS);for(let n=0;n<9;n++){c.fillStyle=R()<.5?'#1c3a22':'#14301a';c.beginPath();c.arc(px+3+R()*26,py+3+R()*24,4+R()*5,0,TAU);c.fill()}
  c.fillStyle='rgba(150,200,150,.08)';for(let n=0;n<5;n++)c.fillRect(px+R()*28,py+R()*20,2,2);if(below!==1){c.fillStyle='#0a150c';c.fillRect(px,py+TS-6,TS,6)}return}
 if(k==='well'||k==='throne'||k==='pillar'||k==='armor'){ // drawn as props in the overlay; floor under them
  const r=ROOMS[roomOf[I(x,y+1)]]||ROOMS[roomOf[I(x+1,y)]]||ROOMS[roomOf[I(x-1,y)]];drawFloorTile(c,x,y,r||{floor:'cflag'},R);return}
 if(k==='stall'){const hz=c51WallKind(x-1,y)==='stall'||c51WallKind(x+1,y)==='stall';const vt=c51WallKind(x,y-1)==='stall'||c51WallKind(x,y+1)==='stall';
  if(hz&&!vt){c.fillStyle='rgba(0,0,0,.4)';c.fillRect(px,py+12,TS,16);c.fillStyle='#4a321c';c.fillRect(px,py+8,TS,14);c.fillStyle='#5c3e22';for(let n=0;n<4;n++)c.fillRect(px+n*8+1,py+8,6,14);c.fillStyle='#2a1a0c';c.fillRect(px,py+20,TS,2);return}
  c.fillStyle='rgba(0,0,0,.4)';c.fillRect(px+12,py+3,14,TS);c.fillStyle='#4a321c';c.fillRect(px+9,py,14,TS);c.fillStyle='#5c3e22';for(let n=0;n<4;n++)c.fillRect(px+9,py+n*8+1,14,6);c.fillStyle='#2a1a0c';c.fillRect(px+21,py,2,TS);
  if(hz){c.fillStyle='#4a321c';if(c51WallKind(x-1,y)==='stall')c.fillRect(px,py+8,10,14);if(c51WallKind(x+1,y)==='stall')c.fillRect(px+22,py+8,10,14)}return}
 c51Stone(c,px,py,'#3a3530',R,false);
 if(below!==1&&y+1<MH){const r=ROOMS[roomOf[I(x,y+1)]];const col=r?r.wall:'#3a3530';c51Stone(c,px,py,col,R,true);c.fillStyle='rgba(0,0,0,.5)';c.fillRect(px,py+TS-3,TS,3);c.fillStyle='rgba(255,255,255,.07)';c.fillRect(px,py+TS-15,TS,1);
  // heraldic banners (plain colours + a simple charge, no real coat of arms)
  if(r&&(r.id==='throne'||r.id==='feast'||r.id==='ncor')&&((x*7+y*3)%9===0)){const bc=['#7a1420','#1a3a7a','#6a5a14'][(x+y)%3];c.fillStyle=bc;c.beginPath();c.moveTo(px+9,py+TS-15);c.lineTo(px+23,py+TS-15);c.lineTo(px+23,py+TS-2);c.lineTo(px+16,py+TS+3);c.lineTo(px+9,py+TS-2);c.closePath();c.fill();
   c.fillStyle='#d8b850';c.fillRect(px+8,py+TS-16,16,2);c.beginPath();c.moveTo(px+16,py+TS-11);c.lineTo(px+19,py+TS-6);c.lineTo(px+16,py+TS-2);c.lineTo(px+13,py+TS-6);c.closePath();c.fill()}
  if(r&&r.outdoor&&R()<.35){c.fillStyle='rgba(40,80,40,.6)';for(let n=0;n<4;n++){c.beginPath();c.arc(px+R()*TS,py+TS-4-R()*14,2+R()*2,0,TAU);c.fill()}}}
 // battlements on the outer walls facing open sky
 if(y+1<MH&&below===1&&y>0&&tiles[I(x,y-1)]!==1){const r=ROOMS[roomOf[I(x,y-1)]];if(r&&r.outdoor){c.fillStyle='#2a2622';for(let n=0;n<4;n++)if(n%2===0)c.fillRect(px+n*8,py,8,6)}}
}}
// ---- objects
{const _ob=drawObj;drawObj=function(c,o,x,y,R){if(!isCastle())return _ob.apply(this,arguments);const px=x*TS,py=y*TS,cx=px+16,cy=py+16;
 if(o===O.COUNTER){if(c51Moat(x,y)||c51InRoom(x,y,'tower'))return; // moat & bed are drawn whole in the overlay
  // long feast table: dark oak, cloth runner, plates, bread, goblets
  c.fillStyle='rgba(0,0,0,.4)';c.fillRect(px,py+8,TS,24);c.fillStyle='#4a2c14';c.fillRect(px,py+3,TS,26);c.fillStyle='#5a361a';c.fillRect(px,py+3,TS,4);
  c.fillStyle='#6a1a1e';c.fillRect(px,py+12,TS,8);c.fillStyle='#d8d0c0';c.beginPath();c.arc(px+9,py+9,4,0,TAU);c.arc(px+23,py+24,4,0,TAU);c.fill();
  c.fillStyle='#a8742c';c.beginPath();c.ellipse(px+22,py+8,4,2.5,0,0,TAU);c.fill();c.fillStyle='#c0a040';c.fillRect(px+7,py+21,3,5);c.fillRect(px+6,py+20,5,2);return}
 if(o===O.TABLE){c.fillStyle='rgba(0,0,0,.4)';c.beginPath();c.ellipse(cx+2,cy+4,14,11,0,0,TAU);c.fill();c.fillStyle='#4e3018';c.beginPath();c.arc(cx,cy,13,0,TAU);c.fill();c.strokeStyle='#2e1a0a';c.lineWidth=2;c.stroke();
  c.strokeStyle='rgba(0,0,0,.25)';c.lineWidth=1;c.beginPath();c.moveTo(cx-12,cy-3);c.lineTo(cx+12,cy-3);c.moveTo(cx-12,cy+4);c.lineTo(cx+12,cy+4);c.stroke();
  c.fillStyle='#e8e0c8';c.fillRect(cx-2,cy-6,4,8);c.fillStyle='#ffcc60';c.beginPath();c.ellipse(cx,cy-8,1.6,3,0,0,TAU);c.fill();c.fillStyle='#c0a040';c.fillRect(cx+5,cy+1,3,5);return}
 if(o===O.CRATE){ // barrel
  c.fillStyle='rgba(0,0,0,.4)';c.beginPath();c.ellipse(cx+3,cy+4,13,12,0,0,TAU);c.fill();c.fillStyle='#5a3a1c';c.beginPath();c.arc(cx,cy,12,0,TAU);c.fill();
  c.strokeStyle='#2a2a2a';c.lineWidth=2.2;c.beginPath();c.arc(cx,cy,12,0,TAU);c.stroke();c.beginPath();c.arc(cx,cy,8,0,TAU);c.stroke();
  c.strokeStyle='rgba(0,0,0,.3)';c.lineWidth=1;for(let k=-1;k<=1;k++){c.beginPath();c.moveTo(cx-7,cy+k*4);c.lineTo(cx+7,cy+k*4);c.stroke()}c.fillStyle='#3a2410';c.beginPath();c.arc(cx+3,cy-3,1.6,0,TAU);c.fill();return}
 if(o===O.RACK){if(c51InRoom(x,y,'armory')){c.fillStyle='rgba(0,0,0,.4)';c.fillRect(px+3,py+6,28,24);c.fillStyle='#3a2a1a';c.fillRect(px+1,py+4,30,4);c.fillRect(px+1,py+22,30,4);
   for(let k=0;k<3;k++){const sx=px+6+k*10;c.fillStyle='#9aa0a8';c.fillRect(sx,py+1,2,26);c.fillStyle='#c8ccd2';c.beginPath();c.moveTo(sx-2,py+3);c.lineTo(sx+1,py-3);c.lineTo(sx+4,py+3);c.closePath();c.fill();c.fillStyle='#6a4a20';c.fillRect(sx-2,py+20,6,2)}return}
  c.fillStyle='rgba(0,0,0,.4)';c.fillRect(px+3,py+5,28,26);c.fillStyle='#3a2414';c.fillRect(px+1,py+2,30,27);c.fillStyle='#1a100a';for(let j=0;j<3;j++)for(let i=0;i<4;i++){c.fillRect(px+3+i*7,py+4+j*8,6,6)}
  for(let j=0;j<3;j++)for(let i=0;i<4;i++)if((i+j+x)%3){c.fillStyle=(i+j)%2?'#2a4a2a':'#4a1a20';c.beginPath();c.arc(px+6+i*7,py+7+j*8,2.2,0,TAU);c.fill()}return}
 if(o===O.VENT){c.fillStyle='#14110f';c.fillRect(px+3,py+3,26,26);c.strokeStyle='#4a4038';c.lineWidth=2;c.strokeRect(px+3,py+3,26,26);c.strokeStyle='#2a2420';c.lineWidth=1.5;for(let k=0;k<4;k++){c.beginPath();c.moveTo(px+5,py+8+k*6);c.lineTo(px+27,py+8+k*6);c.stroke()}
  c.fillStyle='#6a5a40';c.beginPath();c.arc(cx,cy,2.5,0,TAU);c.fill();return}
 return _ob.apply(this,arguments)}}
// wardrobes instead of lockers (same hiding spot, castle look)
{const _dl=drawLocker;drawLocker=function(c,px,py,shake){if(!isCastle())return _dl.apply(this,arguments);const x=px+(shake?Math.sin(performance.now()/30)*1.5:0);
 c.fillStyle='rgba(0,0,0,.45)';c.fillRect(x+4,py+5,26,28);c.fillStyle='#3e2614';c.fillRect(x+3,py+1,26,29);c.fillStyle='#55361c';c.fillRect(x+2,py,28,4);
 c.strokeStyle='#22140a';c.lineWidth=1;c.strokeRect(x+5.5,py+6.5,9,21);c.strokeRect(x+17.5,py+6.5,9,21);c.beginPath();c.moveTo(x+16,py+5);c.lineTo(x+16,py+30);c.stroke();
 c.fillStyle='#b89040';c.beginPath();c.arc(x+14,py+18,1.4,0,TAU);c.arc(x+18,py+18,1.4,0,TAU);c.fill()}}
// ---- whole-map prerender for the castle (own decor: no confetti / toys / posters of the pizzeria)
function c51BuildCanvas(scale){
 const cv=document.createElement('canvas');cv.width=Math.ceil(MW*TS*scale);cv.height=Math.ceil(MH*TS*scale);const c=cv.getContext('2d');c.scale(scale,scale);const R=mulberry(5151);
 c.fillStyle='#07060a';c.fillRect(0,0,MW*TS,MH*TS);
 for(let y=0;y<MH;y++)for(let x=0;x<MW;x++){const i=I(x,y);if(tiles[i]===1)continue;drawFloorTile(c,x,y,ROOMS[roomOf[i]],R)}
 // throne-room carpet from the north doors to the throne
 {const X=30*TS+8,Y=13*TS,Wd=4*TS-16,Hd=10.6*TS;c.fillStyle='#5a0c16';c.fillRect(X,Y,Wd,Hd);c.fillStyle='#7a1420';c.fillRect(X+5,Y,Wd-10,Hd);c.fillStyle='#c8a040';c.fillRect(X+3,Y,2,Hd);c.fillRect(X+Wd-5,Y,2,Hd);
  for(let yy=Y+20;yy<Y+Hd;yy+=40){c.fillStyle='rgba(200,160,64,.5)';c.beginPath();c.moveTo(X+Wd/2,yy-7);c.lineTo(X+Wd/2+6,yy);c.lineTo(X+Wd/2,yy+7);c.lineTo(X+Wd/2-6,yy);c.closePath();c.fill()}}
 // dungeon: the cage platform is a raised stone dais with straw and chains
 const sz=STAGE_Z;c.fillStyle='#2a2624';c.fillRect(sz.x0*TS,sz.y0*TS,(sz.x1-sz.x0+1)*TS,(sz.y1-sz.y0+1)*TS);
 for(let yy=sz.y0;yy<=sz.y1;yy++)for(let xx=sz.x0;xx<=sz.x1;xx++){c.fillStyle=((xx+yy)%2)?'#34302c':'#2e2a27';c.fillRect(xx*TS+1,yy*TS+1,TS-2,TS-2)}
 c.fillStyle='#161210';c.fillRect(sz.x0*TS,(sz.y1+1)*TS-6,(sz.x1-sz.x0+1)*TS,6);
 STAGE_SLOTS.forEach(([x,y])=>{c.strokeStyle='rgba(160,160,170,.35)';c.lineWidth=2;c.beginPath();c.arc(x*TS+16,y*TS+16,14,0,TAU);c.stroke();c.fillStyle='rgba(190,160,80,.3)';for(let k=0;k<6;k++)c.fillRect(x*TS+4+R()*24,y*TS+6+R()*20,7,1)});
 for(let y=1;y<MH;y++)for(let x=0;x<MW;x++){if(tiles[I(x,y)]!==1&&tiles[I(x,y-1)]===1){const g=c.createLinearGradient(0,y*TS,0,y*TS+12);g.addColorStop(0,'rgba(0,0,0,.6)');g.addColorStop(1,'rgba(0,0,0,0)');c.fillStyle=g;c.fillRect(x*TS,y*TS,TS,12)}}
 for(let y=0;y<MH;y++)for(let x=0;x<MW;x++){if(tiles[I(x,y)]!==1)continue;drawWallTile(c,x,y,R)}
 // iron bars along the cells (instead of the stage curtain)
 {const cu=MAPDEF.curtain;c.fillStyle='#4a4a50';for(let x=cu.x0*TS+4;x<cu.x1*TS;x+=9)c.fillRect(x,cu.y*TS-6,2.5,16);c.fillStyle='#2a2a30';c.fillRect(cu.x0*TS,cu.y*TS-6,(cu.x1-cu.x0)*TS,3);c.fillRect(cu.x0*TS,cu.y*TS+8,(cu.x1-cu.x0)*TS,2)}
 c51Props(c,R);
 for(let y=0;y<MH;y++)for(let x=0;x<MW;x++){const o=objAt[I(x,y)];if(o&&o!==O.GEN&&o!==O.LOCKER&&o!==O.BIG)drawObj(c,o,x,y,R)}
 for(let y=0;y<MH;y++)for(let x=0;x<MW;x++){if(objAt[I(x,y)]===O.LOCKER)drawLocker(c,x*TS,y*TS,0)}
 // alarm horns (the map's "speakers") and drain grates
 SPEAKER_T.forEach(([x,y])=>{const px=x*TS+16,py=y*TS+16;c.fillStyle='#6a5a3a';c.beginPath();c.moveTo(px-7,py-3);c.lineTo(px+5,py-6);c.lineTo(px+5,py+6);c.lineTo(px-7,py+3);c.closePath();c.fill();c.fillStyle='#2a2216';c.beginPath();c.ellipse(px+5,py,2.5,6,0,0,TAU);c.fill()});
 GRATE_T.forEach(([x,y])=>{const px=x*TS+16,py=y*TS+16;c.fillStyle='#0b0a09';c.beginPath();c.arc(px,py,10,0,TAU);c.fill();c.strokeStyle='#4a443c';c.lineWidth=1.8;c.stroke();c.lineWidth=1.4;for(let k=-6;k<=6;k+=4){c.beginPath();c.moveTo(px+k,py-8);c.lineTo(px+k,py+8);c.stroke()}});
 // torches: iron sconces (the flame is animated in the world layer)
 (MAPDEF.TORCHES||[]).forEach(([x,y])=>{const px=x*TS+16,py=y*TS+2;c.fillStyle='#2a2622';c.fillRect(px-2,py-2,4,12);c.fillStyle='#3a3430';c.beginPath();c.moveTo(px-6,py+2);c.lineTo(px+6,py+2);c.lineTo(px+3,py+8);c.lineTo(px-3,py+8);c.closePath();c.fill()});
 // decor: straw, bones in the cells, leaves outside, wax drips, cracks
 for(let k=0;k<260;k++){const x=1+Math.floor(R()*(MW-2)),y=1+Math.floor(R()*(MH-2));const i=I(x,y);if(tiles[i]!==0||objAt[i])continue;const r=ROOMS[roomOf[i]];if(!r)continue;const px=x*TS+R()*TS,py=y*TS+R()*TS;const t=R();
  if(r.outdoor){if(t<.5){c.fillStyle=R()<.5?'rgba(110,80,40,.5)':'rgba(70,90,40,.5)';c.save();c.translate(px,py);c.rotate(R()*3);c.beginPath();c.ellipse(0,0,3.5,1.8,0,0,TAU);c.fill();c.restore()}else if(t<.7){c.fillStyle='rgba(20,30,45,.35)';c.beginPath();c.ellipse(px,py,9+R()*10,5+R()*4,R()*3,0,TAU);c.fill()}}
  else if(r.id==='stage'||r.id==='cellar'){if(t<.25){c.strokeStyle='rgba(220,210,190,.45)';c.lineWidth=2;c.beginPath();c.moveTo(px-5,py);c.lineTo(px+5,py+1);c.stroke();c.fillStyle='rgba(220,210,190,.45)';c.beginPath();c.arc(px-5,py,1.8,0,TAU);c.arc(px+5,py+1,1.8,0,TAU);c.fill()}else if(t<.6){c.fillStyle='rgba(40,60,50,.3)';c.beginPath();c.ellipse(px,py,8,5,R()*3,0,TAU);c.fill()}}
  else if(t<.2){c.fillStyle='rgba(230,220,190,.35)';c.beginPath();c.arc(px,py,1.6,0,TAU);c.fill()}else if(t<.35){c.fillStyle='rgba(0,0,0,.25)';c.beginPath();c.arc(px,py,R()*10+3,0,TAU);c.fill()}}
 GATE_DEF.forEach(g=>{const [x,y]=g.tiles[0];const px=x*TS+(g.side<0?TS+2:-2),py=y*TS-14;c.fillStyle='#062';c.fillRect(px-22,py-6,44,12);c.fillStyle='#4f8';c.font='bold 9px sans-serif';c.textAlign='center';c.textBaseline='middle';c.fillText('ВЫХОД',px,py+1)});
 c.textAlign='center';c.textBaseline='middle';c.font='bold 13px serif';ROOMS.forEach(r=>{if(r.id.indexOf('cor')>=0)return;c.fillStyle='rgba(255,240,210,.06)';c.fillText(r.name.toUpperCase(),(r.x+r.w/2)*TS,(r.y+r.h-0.6)*TS)});
 return cv}
function c51Props(c,R){const T=TS;
 // moat: dark water in a stone channel + the lowered drawbridge (planks, iron bands, chains to the winch)
 const m=MAPDEF.MOAT;{const X=m.x0*T,Y=m.y0*T,Wd=(m.x1-m.x0+1)*T,Hd=(m.y1-m.y0+1)*T;c.fillStyle='#2a2622';c.fillRect(X,Y-5,Wd,Hd+10);
  const g=c.createLinearGradient(0,Y,0,Y+Hd);g.addColorStop(0,'#0a1a24');g.addColorStop(.5,'#0e2430');g.addColorStop(1,'#08141c');c.fillStyle=g;c.fillRect(X,Y,Wd,Hd);
  c.strokeStyle='rgba(120,170,200,.10)';c.lineWidth=1;for(let k=0;k<26;k++){const a=X+R()*Wd,b=Y+4+R()*(Hd-8);c.beginPath();c.moveTo(a-8,b);c.quadraticCurveTo(a,b-2,a+8,b);c.stroke()}
  for(let k=0;k<6;k++){c.fillStyle='rgba(40,70,40,.4)';c.beginPath();c.ellipse(X+R()*Wd,Y+R()*Hd,5,2.5,R()*3,0,TAU);c.fill()}
  const bx=m.bx0*T-4,bw=(m.bx1-m.bx0+1)*T+8;c.fillStyle='rgba(0,0,0,.5)';c.fillRect(bx+3,Y-4,bw,Hd+12);c.fillStyle='#4a321a';c.fillRect(bx,Y-8,bw,Hd+14);
  for(let x=bx;x<bx+bw;x+=9){c.fillStyle=((x/9)|0)%2?'#56391e':'#4e341b';c.fillRect(x,Y-8,8,Hd+14)}c.fillStyle='#2a2a2e';c.fillRect(bx,Y-2,bw,3);c.fillRect(bx,Y+Hd-2,bw,3);
  c.strokeStyle='#5a5a60';c.lineWidth=2;c.setLineDash([3,2]);c.beginPath();c.moveTo(bx+2,Y-8);c.lineTo(bx-10,m.y0*T-40);c.moveTo(bx+bw-2,Y-8);c.lineTo(bx+bw+10,m.y0*T-40);c.stroke();c.setLineDash([])}
 // winch of the drawbridge (King task spot)
 {const [wx,wy]=MAPDEF.KING.winch;const px=wx*T+16,py=wy*T+16;c.fillStyle='rgba(0,0,0,.4)';c.fillRect(px-12,py-6,26,16);c.fillStyle='#4a3018';c.fillRect(px-13,py-9,26,16);c.fillStyle='#2a2a2e';c.beginPath();c.arc(px,py-1,7,0,TAU);c.fill();
  c.strokeStyle='#8a8a90';c.lineWidth=1.5;for(let k=0;k<4;k++){const a=k*Math.PI/2;c.beginPath();c.moveTo(px,py-1);c.lineTo(px+Math.cos(a)*11,py-1+Math.sin(a)*11);c.stroke()}}
 // the throne: high gilded back, red cushion, steps
 {const X=31*T,Y=24*T;c.fillStyle='#3a3034';c.fillRect(X-14,Y-14,2*T+28,T+14);c.fillStyle='#4a4044';c.fillRect(X-8,Y-8,2*T+16,T+8);
  c.fillStyle='rgba(0,0,0,.5)';c.fillRect(X+8,Y+2,2*T-12,T-2);c.fillStyle='#b8902c';c.fillRect(X+6,Y-2,2*T-12,T-4);c.fillStyle='#d8b048';c.fillRect(X+10,Y,2*T-20,6);
  c.fillStyle='#7a1420';c.fillRect(X+14,Y+6,2*T-28,T-14);c.fillStyle='#d8b048';c.beginPath();c.moveTo(X+T-7,Y+4);c.lineTo(X+T,Y-6);c.lineTo(X+T+7,Y+4);c.closePath();c.fill();
  c.fillStyle='#e8d060';[[X+12,Y-1],[X+2*T-12,Y-1]].forEach(([a,b])=>{c.beginPath();c.arc(a,b,3.5,0,TAU);c.fill()});
  c.fillStyle='#e8e0c8';[[X-10,Y-10],[X+2*T+10,Y-10]].forEach(([a,b])=>{c.fillRect(a-2,b-4,4,10);c.fillStyle='#3a3034';c.fillRect(a-4,b+5,8,3);c.fillStyle='#e8e0c8'})}
 // pillars of the throne room: round columns with a lit edge
 [[23,16],[39,16],[23,21],[39,21]].forEach(([x,y])=>{const cx=(x+1)*T,cy=(y+1)*T;c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.ellipse(cx+5,cy+7,30,26,0,0,TAU);c.fill();
  c.fillStyle='#3a3236';c.beginPath();c.arc(cx,cy,T-1,0,TAU);c.fill();const g=c.createRadialGradient(cx-8,cy-8,4,cx,cy,T-3);g.addColorStop(0,'#6a6066');g.addColorStop(1,'#2e282c');c.fillStyle=g;c.beginPath();c.arc(cx,cy,T-5,0,TAU);c.fill();
  c.strokeStyle='rgba(0,0,0,.35)';c.lineWidth=1;for(let k=0;k<8;k++){const a=k/8*TAU;c.beginPath();c.moveTo(cx+Math.cos(a)*10,cy+Math.sin(a)*10);c.lineTo(cx+Math.cos(a)*(T-6),cy+Math.sin(a)*(T-6));c.stroke()}
  c.fillStyle='#b8902c';c.beginPath();c.arc(cx,cy,6,0,TAU);c.fill()});
 // the well in the yard
 {const cx=60*T,cy=18*T;c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.arc(cx+5,cy+6,30,0,TAU);c.fill();c.fillStyle='#4a4440';c.beginPath();c.arc(cx,cy,28,0,TAU);c.fill();
  for(let k=0;k<12;k++){const a=k/12*TAU;c.fillStyle=k%2?'#5a544e':'#534d47';c.beginPath();c.arc(cx,cy,28,a,a+TAU/12);c.arc(cx,cy,19,a+TAU/12,a,true);c.closePath();c.fill()}
  c.fillStyle='#050a0e';c.beginPath();c.arc(cx,cy,18,0,TAU);c.fill();c.fillStyle='#4a321a';c.fillRect(cx-30,cy-3,60,6);c.fillStyle='#2a1a0c';c.fillRect(cx-3,cy-6,6,12)}
 // princess bed with a canopy (tower)
 {const X=2*T,Y=2*T;c.fillStyle='rgba(0,0,0,.45)';c.fillRect(X+4,Y+6,2*T,2*T);c.fillStyle='#5a3a24';c.fillRect(X,Y,2*T,2*T);c.fillStyle='#e8d8e8';c.fillRect(X+3,Y+3,2*T-6,2*T-6);
  c.fillStyle='#c070a0';c.fillRect(X+3,Y+20,2*T-6,2*T-23);c.fillStyle='#f0e8f0';c.beginPath();c.ellipse(X+18,Y+11,9,6,0,0,TAU);c.ellipse(X+46,Y+11,9,6,0,0,TAU);c.fill();
  c.strokeStyle='rgba(220,160,200,.55)';c.lineWidth=2;c.strokeRect(X-2,Y-2,2*T+4,2*T+4);c.fillStyle='#d8b048';[[X-2,Y-2],[X+2*T+2,Y-2],[X-2,Y+2*T+2],[X+2*T+2,Y+2*T+2]].forEach(([a,b])=>{c.beginPath();c.arc(a,b,3,0,TAU);c.fill()})}
 // spiral stair of the tower
 {const cx=15*T,cy=6*T;c.fillStyle='#2a2622';c.beginPath();c.arc(cx,cy,30,0,TAU);c.fill();for(let k=0;k<10;k++){const a=k/10*TAU;c.fillStyle=k%2?'#4a4440':'#3e3834';c.beginPath();c.moveTo(cx,cy);c.arc(cx,cy,28,a,a+TAU/10);c.closePath();c.fill()}c.fillStyle='#1a1614';c.beginPath();c.arc(cx,cy,6,0,TAU);c.fill()}
 // armour on display in the armory (two suits on a stone plinth)
 {const X=51*T,Y=5*T;c.fillStyle='rgba(0,0,0,.45)';c.fillRect(X+4,Y+6,2*T,2*T);c.fillStyle='#3a3530';c.fillRect(X,Y,2*T,2*T);c.fillStyle='#46403a';c.fillRect(X+3,Y+3,2*T-6,2*T-6);
  [[X+18,Y+30],[X+46,Y+30]].forEach(([a,b])=>{c.fillStyle='#8a9098';c.beginPath();c.ellipse(a,b+4,11,14,0,0,TAU);c.fill();c.fillStyle='#b0b6be';c.beginPath();c.arc(a,b-10,7,0,TAU);c.fill();c.fillStyle='#1a1a1e';c.fillRect(a-5,b-11,10,2);
   c.fillStyle='#6a7078';c.beginPath();c.arc(a-12,b-2,4.5,0,TAU);c.arc(a+12,b-2,4.5,0,TAU);c.fill();c.fillStyle='#7a1420';c.fillRect(a-2,b-2,4,14)})}
 // hay piles in the stable
 [[48,33],[61,34],[57,31]].forEach(([x,y])=>{const cx=x*T+16,cy=y*T+16;for(let k=0;k<30;k++){c.strokeStyle=R()<.5?'rgba(200,170,90,.6)':'rgba(160,130,60,.6)';c.lineWidth=1.2;const a=R()*TAU,d=R()*12;c.beginPath();c.moveTo(cx+Math.cos(a)*d,cy+Math.sin(a)*d);c.lineTo(cx+Math.cos(a)*d+R()*8-4,cy+Math.sin(a)*d+R()*8-4);c.stroke()}});
}
{const _bc=buildMapCanvas;buildMapCanvas=function(scale){if(!isCastle())return _bc.apply(this,arguments);try{return c51BuildCanvas(scale)}catch(e){console.error(e);return _bc.apply(this,arguments)}}}
// ---- live layer: torch flames, moat shimmer, rain (visual only)
function c51Flame(c,px,py,t,s){const f=Math.sin(t*11+px)*0.15+Math.sin(t*17.3+py)*0.1;const g=c.createRadialGradient(px,py-4,1,px,py-4,18*s);g.addColorStop(0,'rgba(255,190,90,.45)');g.addColorStop(1,'rgba(255,120,40,0)');c.fillStyle=g;c.beginPath();c.arc(px,py-4,18*s,0,TAU);c.fill();
 c.fillStyle='#ff8a2a';c.beginPath();c.moveTo(px-4*s,py);c.quadraticCurveTo(px-3*s,py-7*s,px+f*6,py-(12+f*4)*s);c.quadraticCurveTo(px+3*s,py-7*s,px+4*s,py);c.closePath();c.fill();
 c.fillStyle='#ffe08a';c.beginPath();c.moveTo(px-2*s,py);c.quadraticCurveTo(px-1.5*s,py-4*s,px+f*3,py-(7+f*2)*s);c.quadraticCurveTo(px+1.5*s,py-4*s,px+2*s,py);c.closePath();c.fill()}
function c51Hash(n){n=Math.sin(n*127.1+311.7)*43758.5453;return n-Math.floor(n)}
const C51_RAIN={on:true};
function c51World(c,t,inView){if(!isCastle())return;
 const KT=MAPDEF.KING.torches,lit=(G&&G.k51)?G.k51.lit:[];
 for(const [x,y] of MAPDEF.TORCHES){const px=x*TS+16,py=y*TS+2;if(!inView(px,py,40))continue;const king=KT.some(p=>p[0]===x&&p[1]===y);
  if(king&&!lit.some(p=>p[0]===x&&p[1]===y)){c.fillStyle='#1a1410';c.beginPath();c.ellipse(px,py+1,3,2,0,0,TAU);c.fill();continue}
  c51Flame(c,px,py,t,1);if(king){const g=c.createRadialGradient(px,py,4,px,py,120);g.addColorStop(0,'rgba(255,170,90,.22)');g.addColorStop(1,'rgba(255,140,60,0)');c.fillStyle=g;c.beginPath();c.arc(px,py,120,0,TAU);c.fill()}}
 const m=MAPDEF.MOAT;{const X=m.x0*TS,Y=m.y0*TS,Wd=(m.x1-m.x0+1)*TS,Hd=(m.y1-m.y0+1)*TS;if(inView(X+Wd/2,Y+Hd/2,Wd)){c.strokeStyle='rgba(150,200,230,.14)';c.lineWidth=1.2;for(let i=0;i<14;i++){const px=X+((i*61.7+t*12)%Wd),py=Y+6+((i*23.3)%(Hd-12));if(px>m.bx0*TS-6&&px<(m.bx1+1)*TS+6)continue;c.beginPath();c.moveTo(px-6,py);c.quadraticCurveTo(px,py-2+Math.sin(t*2+i)*1.5,px+6,py);c.stroke()}}}
 if(!C51_RAIN.on)return;
 for(const r of ROOMS){if(!r.outdoor)continue;const X=r.x*TS,Y=r.y*TS,Wd=r.w*TS,Hd=r.h*TS;if(!inView(X+Wd/2,Y+Hd/2,Math.max(Wd,Hd)/2+60))continue;
  c.save();c.beginPath();c.rect(X,Y,Wd,Hd);c.clip();const n=Math.ceil(r.w*r.h*0.55);
  // splashes: rings that grow and fade
  c.strokeStyle='rgba(170,200,230,.30)';c.lineWidth=1;for(let i=0;i<n;i++){const ph=(t*1.6+c51Hash(i+r.x))%1,slot=Math.floor(t*1.6+c51Hash(i+r.x));const px=X+c51Hash(i*3.1+slot*7.7+r.y)*Wd,py=Y+c51Hash(i*5.3+slot*3.3+r.x)*Hd;if(!inView(px,py,10))continue;c.globalAlpha=1-ph;c.beginPath();c.ellipse(px,py,1+ph*6,0.6+ph*3,0,0,TAU);c.stroke()}
  // falling streaks (slanted, short)
  c.globalAlpha=1;c.strokeStyle='rgba(190,210,240,.22)';c.beginPath();for(let i=0;i<n;i++){const px=X+((c51Hash(i*1.7+r.x)*Wd+t*90)%Wd),py=Y+((c51Hash(i*2.9+r.y)*Hd+t*520)%Hd);c.moveTo(px,py);c.lineTo(px-3,py-14)}c.stroke();c.restore()}}
{const _dw=drawV31World;drawV31World=function(c,t,inView,V){_dw.apply(this,arguments);try{c51World(c,t,inView)}catch(e){console.error(e)}}}
