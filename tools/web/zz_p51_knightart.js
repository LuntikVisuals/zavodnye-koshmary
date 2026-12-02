/* ===== Patch 5.1 «Рыцарь» art: top-down knight with a greatsword (walk, swing, dash with the sword raised, vertical slash, rage,
   planting a flag), helm portrait for cards / jumpscare, flags, the Princess, King-task markers, blood (downs and the kill). ===== */
function k51Wear(k){try{return (k===G.you||k.k51wear)?V51().wear:[]}catch(e){return []}}
function k51Steel(c,x0,y0,r,col,gold){const g=c.createRadialGradient(x0-r*0.4,y0-r*0.4,r*0.1,x0,y0,r*1.1);g.addColorStop(0,gold?'#fff0b0':shade(col,.55));g.addColorStop(0.5,gold?'#d8a838':col);g.addColorStop(1,gold?'#6a4a10':shade(col,-.5));return g}
function k51Sword(c,len,gold,glow){ // blade along +x from the hands
 if(glow){c.strokeStyle='rgba(255,80,60,.35)';c.lineWidth=7;c.beginPath();c.moveTo(4,0);c.lineTo(len,0);c.stroke()}
 c.fillStyle='#3a2a1a';c.fillRect(-6,-1.6,7,3.2);c.fillStyle=gold?'#e8c050':'#9a8a5a';c.beginPath();c.arc(-6.5,0,2.2,0,TAU);c.fill();
 c.fillStyle=gold?'#e8c050':'#8a8a92';c.fillRect(1,-6,2.6,12);
 const g=c.createLinearGradient(0,-2.6,0,2.6);g.addColorStop(0,'#f4f6fa');g.addColorStop(0.5,'#b8bec8');g.addColorStop(1,'#6a707a');c.fillStyle=g;
 c.beginPath();c.moveTo(3.6,-2.6);c.lineTo(len-5,-2.2);c.lineTo(len,0);c.lineTo(len-5,2.2);c.lineTo(3.6,2.6);c.closePath();c.fill();c.strokeStyle='rgba(60,60,70,.6)';c.lineWidth=0.6;c.beginPath();c.moveTo(4,0);c.lineTo(len-6,0);c.stroke()}
function k51DrawTop(c,k,t){const ch=k.ch;const W_=k51Wear(k);const gold=W_.includes('gold');const mv=k.moving?1:0;const rage=k.k51rage>0;
 c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.ellipse(2,6,19,14,0,0,TAU);c.fill();
 if(rage){const a=0.35+0.15*Math.sin(t*9);const g=c.createRadialGradient(0,0,4,0,0,30);g.addColorStop(0,'rgba(255,60,40,'+a+')');g.addColorStop(1,'rgba(255,40,20,0)');c.fillStyle=g;c.beginPath();c.arc(0,0,30,0,TAU);c.fill()}
 const dash=k.k51dash>0,slash=k.k51slash>0,plant=!!k.k51plant;
 c.rotate(k.face+(mv&&!dash?Math.sin(t*8)*0.04:0));const step=mv?Math.sin(t*(dash?16:8))*4:0;
 if(dash){c.strokeStyle='rgba(220,220,235,.35)';c.lineWidth=2;for(let i=0;i<4;i++){c.beginPath();c.moveTo(-14-i*6,-9+i*6);c.lineTo(-30-i*6,-9+i*6);c.stroke()}}
 // cape (red, or royal blue with gold with the accessory)
 const cape=W_.includes('cape');c.fillStyle=cape?'#1a2a6a':ch.col2;c.beginPath();c.moveTo(-4,-11);c.quadraticCurveTo(-20-(mv?Math.sin(t*8)*2:0),-12,-22-mv*3,0);c.quadraticCurveTo(-20-(mv?Math.sin(t*8+1)*2:0),12,-4,11);c.closePath();c.fill();
 if(cape){c.strokeStyle='#e8c050';c.lineWidth=1.4;c.stroke()}
 // armoured feet
 c.fillStyle=shade(ch.col,-.35);c.beginPath();c.ellipse(step+1,-6.5,6,3.6,0,0,TAU);c.ellipse(-step+1,6.5,6,3.6,0,0,TAU);c.fill();
 // torso plate + tabard
 c.fillStyle=k51Steel(c,0,0,13,ch.col,gold);c.beginPath();c.ellipse(-1,0,10.5,13.5,0,0,TAU);c.fill();c.strokeStyle='rgba(0,0,0,.35)';c.lineWidth=1;c.stroke();
 c.fillStyle=ch.col2;c.fillRect(-7,-3.2,12,6.4);c.fillStyle=gold?'#fff0b0':'#e8c050';c.beginPath();c.moveTo(-1,-2.2);c.lineTo(1.8,0);c.lineTo(-1,2.2);c.lineTo(-3.8,0);c.closePath();c.fill();
 // pauldrons
 for(const s of [-1,1]){c.fillStyle=k51Steel(c,0,s*11,6,ch.col,gold);c.beginPath();c.ellipse(0,s*11,6.5,5,0,0,TAU);c.fill();c.strokeStyle='rgba(0,0,0,.4)';c.lineWidth=0.8;c.beginPath();c.arc(0,s*11,4.2,s>0?Math.PI*1.1:-Math.PI*0.1,s>0?Math.PI*1.9:Math.PI*0.9);c.stroke()}
 // the greatsword: rest / swing / dash (raised over the head, pointing back) / vertical slash (comes down in front) / plant (point down)
 c.save();let ang=0.55,len=40,hx=6,hy=10;const sw=k.swing>0?(1-k.swing/0.25):-1;
 if(plant){ang=0.15;len=30;hx=12;hy=4}else if(dash){ang=Math.PI-0.25;hx=-2;hy=4}else if(slash){const p=1-k.k51slash/0.35;ang=Math.PI-0.25-(Math.PI-0.1)*Math.min(1,p*1.6);hx=4+p*6;hy=4-p*3}
 else if(sw>=0){ang=-0.9+sw*1.9;hx=7;hy=8}else if(mv)ang=0.55+Math.sin(t*8)*0.08;
 c.translate(hx,hy);c.rotate(ang);k51Sword(c,len,gold,rage);c.restore();
 // gauntlet on the hilt
 c.fillStyle=k51Steel(c,hx,hy,4,ch.col,gold);c.beginPath();c.arc(hx,hy,3.6,0,TAU);c.fill();
 if(slash){const p=1-k.k51slash/0.35;c.strokeStyle='rgba(255,255,255,'+(0.6*(1-p)).toFixed(3)+')';c.lineWidth=4;c.beginPath();c.arc(8,0,30,-1.3,-1.3+2.6*Math.min(1,p*1.6));c.stroke()}
 // great helm: flat top, visor slit, breaths, eye glow
 c.fillStyle=k51Steel(c,3,0,9,ch.col,gold);c.beginPath();c.arc(3,0,8.6,0,TAU);c.fill();c.strokeStyle='rgba(0,0,0,.5)';c.lineWidth=1;c.stroke();
 c.fillStyle='#0a0a0e';c.fillRect(8,-5,2.4,10);c.fillRect(5.5,-0.9,6,1.8);const eA=k.stun>0?.3:1;glowDot(c,9.4,-2.6,rage?1.2:0.85,ch.eye,eA);glowDot(c,9.4,2.6,rage?1.2:0.85,ch.eye,eA);c.globalAlpha=1;
 c.fillStyle=gold?'#e8c050':shade(ch.col,.2);c.fillRect(-4,-0.8,9,1.6);
 if(W_.includes('plume')){c.fillStyle='#d8142a';c.beginPath();c.moveTo(0,0);c.quadraticCurveTo(-10,-5-(mv?Math.sin(t*8)*2:0),-17,-1);c.quadraticCurveTo(-11,3,0,1.5);c.closePath();c.fill();c.fillStyle='#ff4a5a';c.beginPath();c.ellipse(-6,-1,5,1.4,-0.2,0,TAU);c.fill()}
 if(plant){const p=k.k51plant.t/WW51.KNIGHT.flagPlant;c.rotate(-k.face);c.strokeStyle='#ffd27a';c.lineWidth=3;c.beginPath();c.arc(0,0,22,-Math.PI/2,-Math.PI/2+TAU*p);c.stroke()}}
{const _nk=drawNewKillTop;drawNewKillTop=function(c,k,t){if(k.ch.id==='knight'){k51DrawTop(c,k,t);return}_nk(c,k,t)}}
// portrait / jumpscare: the great helm, front view
function k51Face(c,cx,cy,S,t,jaw,GA,ch){c.save();c.translate(cx,cy);c.scale(S/100,S/100);ch=ch||KMAP.knight;const ga=GA===undefined?1:GA;const gold=false;
 // sword behind the shoulder
 c.save();c.rotate(-0.5);c.fillStyle='#c8ccd4';c.beginPath();c.moveTo(-6,-150);c.lineTo(6,-150);c.lineTo(5,10);c.lineTo(-5,10);c.closePath();c.fill();c.fillStyle='#8a8a92';c.fillRect(-26,6,52,9);c.fillStyle='#3a2a1a';c.fillRect(-5,15,10,28);c.restore();
 // shoulders + tabard
 c.fillStyle=k51Steel(c,0,70,70,ch.col,gold);c.beginPath();c.ellipse(0,92,92,40,0,Math.PI,TAU);c.fill();c.fillStyle=ch.col2;c.beginPath();c.moveTo(-34,60);c.lineTo(34,60);c.lineTo(28,100);c.lineTo(-28,100);c.closePath();c.fill();
 c.fillStyle='#e8c050';c.beginPath();c.moveTo(0,64);c.lineTo(10,78);c.lineTo(0,92);c.lineTo(-10,78);c.closePath();c.fill();
 // helm
 const hg=c.createLinearGradient(-48,0,48,0);hg.addColorStop(0,shade(ch.col,-.5));hg.addColorStop(0.35,shade(ch.col,.45));hg.addColorStop(0.6,ch.col);hg.addColorStop(1,shade(ch.col,-.55));c.fillStyle=hg;
 c.beginPath();c.moveTo(-44,-52);c.quadraticCurveTo(0,-74,44,-52);c.lineTo(46,30);c.quadraticCurveTo(0,58,-46,30);c.closePath();c.fill();c.strokeStyle='rgba(0,0,0,.55)';c.lineWidth=3;c.stroke();
 c.strokeStyle='rgba(0,0,0,.35)';c.lineWidth=2;c.beginPath();c.moveTo(0,-66);c.lineTo(0,44);c.stroke();
 // visor slit (cross) with eyes
 c.fillStyle='#050508';c.fillRect(-36,-16,72,10);c.fillRect(-5,-16,10,40);
 const ea=(0.75+0.25*Math.sin(t*6))*ga;glowDot(c,-18,-11,4.5,ch.eye,ea);glowDot(c,18,-11,4.5,ch.eye,ea);c.globalAlpha=1;
 // breathing holes
 c.fillStyle='#0a0a0e';for(let j=0;j<3;j++)for(let i=0;i<3;i++){c.beginPath();c.arc(-30+i*7,10+j*8,1.8,0,TAU);c.arc(16+i*7,10+j*8,1.8,0,TAU);c.fill()}
 c.fillStyle='#e8c050';c.fillRect(-44,-54,88,5);
 // crest
 c.fillStyle=ch.col2;c.beginPath();c.moveTo(-8,-68);c.quadraticCurveTo(0,-110-(jaw||0)*6,30,-118);c.quadraticCurveTo(14,-92,8,-68);c.closePath();c.fill();
 c.restore()}
{const _na=drawNewAnimFace;drawNewAnimFace=function(c,id,cx,cy,S,t,jaw,GA,ch){if(id==='knight'){k51Face(c,cx,cy,S,t,jaw||0,GA,ch||KMAP.knight);return}return _na.apply(this,arguments)}}
/* ---------- world: flags, blood, the kill, the Princess, task markers ---------- */
function k51DrawFlag(c,f,t,mineK){const def=K51_FLAGS.find(x=>x.id===f.type)||K51_FLAGS[0];const R=k51FlagR();
 c.save();c.strokeStyle=def.col;c.globalAlpha=mineK?0.35:0.14;c.lineWidth=2;c.setLineDash([8,8]);c.beginPath();c.arc(f.x,f.y,R,0,TAU);c.stroke();c.setLineDash([]);c.globalAlpha=mineK?0.06:0.03;c.fillStyle=def.col;c.fill();c.restore();
 const up=Math.min(1,f.t*3);c.fillStyle='rgba(0,0,0,.4)';c.beginPath();c.ellipse(f.x+3,f.y+3,6,3,0,0,TAU);c.fill();
 c.strokeStyle='#c8ccd2';c.lineWidth=2.4;c.beginPath();c.moveTo(f.x,f.y);c.lineTo(f.x,f.y-34*up);c.stroke();c.fillStyle='#e8c050';c.beginPath();c.arc(f.x,f.y-34*up,2.4,0,TAU);c.fill();
 const w=Math.sin(t*4+f.x)*3;c.fillStyle=def.cloth||'#c8142a';c.beginPath();c.moveTo(f.x+1,f.y-33*up);c.quadraticCurveTo(f.x+10,f.y-35*up+w,f.x+20,f.y-31*up);c.lineTo(f.x+16,f.y-26*up+w*0.5);c.lineTo(f.x+20,f.y-21*up);c.quadraticCurveTo(f.x+10,f.y-23*up+w,f.x+1,f.y-21*up);c.closePath();c.fill();
 c.fillStyle=def.col;c.save();c.translate(f.x+10,f.y-27*up);
 if(f.type==='speed'){c.beginPath();c.moveTo(-3,-3);c.lineTo(3,0);c.lineTo(-3,3);c.closePath();c.fill()}
 else if(f.type==='hit'){c.rotate(-0.6);c.fillRect(-1.2,-5,2.4,8);c.beginPath();c.moveTo(-3.2,3);c.lineTo(0,6.2);c.lineTo(3.2,3);c.closePath();c.fill()}
 else{c.strokeStyle=def.col;c.lineWidth=1.8;c.beginPath();c.arc(0,0,3.2,-0.4,4.2);c.stroke();c.beginPath();c.moveTo(2.2,-2.6);c.lineTo(3.8,-0.2);c.lineTo(1.0,-0.6);c.closePath();c.fill()}
 c.restore()
 if(f.brk>0){c.strokeStyle='#7fe0ff';c.lineWidth=3;c.beginPath();c.arc(f.x,f.y-14,12,-Math.PI/2,-Math.PI/2+TAU*f.brk);c.stroke()}}
function k51DrawBlood(c,b){c.save();c.translate(b.x,b.y);c.rotate(b.a);const s=b.big?1:0.55;const g=Math.min(1,b.t*2.5);
 c.fillStyle='rgba(90,0,6,.75)';c.beginPath();c.ellipse(0,0,16*s*g,10*s*g,0,0,TAU);c.fill();c.fillStyle='rgba(130,6,14,.7)';c.beginPath();c.ellipse(-3*s,-2*s,10*s*g,6*s*g,0.3,0,TAU);c.fill();
 c.fillStyle='rgba(110,0,10,.7)';for(let i=0;i<7;i++){const a=i*0.9+b.a,d=(14+((i*37)%11))*s*g;c.beginPath();c.arc(Math.cos(a)*d,Math.sin(a)*d,(1.5+(i%3))*s,0,TAU);c.fill()}c.restore()}
function k51DrawKill(c,f){const p=Math.min(1,f.t/1.2);const a=Math.atan2(f.y-f.ky,f.x-f.kx);
 if(p<0.45){const q=p/0.45;c.save();c.translate(f.x,f.y);c.rotate(a-Math.PI/2);c.strokeStyle='rgba(255,255,255,'+(0.9*(1-q*0.5)).toFixed(3)+')';c.lineWidth=6;c.beginPath();c.moveTo(0,-40+q*10);c.lineTo(0,-40+q*80);c.stroke();
  c.strokeStyle='rgba(255,60,50,.5)';c.lineWidth=12;c.beginPath();c.moveTo(0,-30);c.lineTo(0,-30+q*70);c.stroke();c.restore()}
 if(p>0.25){const q=(p-0.25)/0.75;for(let i=0;i<22;i++){const an=i/22*TAU+i*0.37,d=q*(26+(i*13)%30),r=Math.max(0.5,3.2*(1-q));c.fillStyle='rgba('+(150+(i*7)%60)+',0,'+(8+(i%4)*4)+','+(0.9*(1-q*0.6)).toFixed(3)+')';c.beginPath();c.arc(f.x+Math.cos(an)*d,f.y+Math.sin(an)*d-Math.sin(q*Math.PI)*10,r,0,TAU);c.fill()}}}
function k51DrawPrincess(c,P,t){c.save();c.translate(P.x,P.y);c.fillStyle='rgba(0,0,0,.4)';c.beginPath();c.ellipse(2,5,11,8,0,0,TAU);c.fill();c.rotate(P.face||0);const sw=P.moving?Math.sin(t*9)*1.5:0;
 c.fillStyle='#e870b0';c.beginPath();c.ellipse(-1,0,9+sw*0.3,11,0,0,TAU);c.fill();c.fillStyle='#f8a8d0';c.beginPath();c.ellipse(-1,0,6,8,0,0,TAU);c.fill();
 c.fillStyle='#f0d0b0';c.beginPath();c.arc(3,0,5.2,0,TAU);c.fill();c.fillStyle='#e8c050';c.beginPath();c.arc(1,0,6,Math.PI*0.6,Math.PI*1.4);c.fill();
 c.fillStyle='#ffd24a';for(let i=-1;i<=1;i++){c.beginPath();c.moveTo(1,i*3-1.2);c.lineTo(-3,i*3);c.lineTo(1,i*3+1.2);c.fill()}c.restore();
 c.fillStyle='rgba(255,220,240,.85)';c.font='bold 9px sans-serif';c.textAlign='center';c.fillText('Принцесса',P.x,P.y-16)}
function k51Mark(c,x,y,t,col,ic){const a=0.55+0.3*Math.sin(t*4);c.strokeStyle=col;c.globalAlpha=a;c.lineWidth=2;c.beginPath();c.arc(x,y,16+Math.sin(t*4)*2,0,TAU);c.stroke();c.globalAlpha=1;c.fillStyle=col;c.font='bold 13px sans-serif';c.textAlign='center';c.textBaseline='middle';c.fillText(ic,x,y)}
function k51World(c,t,inView,V){if(!G||!G.k51)return;const E=G.k51;
 for(const b of E.blood)if(inView(b.x,b.y,30))k51DrawBlood(c,b);
 const meK=G.role==='k'&&isKnight(G.you);for(const f of E.flags)if(inView(f.x,f.y,k51FlagR()))k51DrawFlag(c,f,t,meK);
 for(const f of G.fx)if(f.type==='k51kill'&&inView(f.x,f.y,60))k51DrawKill(c,f);
 if(E.princess&&inView(E.princess.x,E.princess.y,30))k51DrawPrincess(c,E.princess,t);
 if(G.role==='s'&&isCastle()){const T=E.tasks.find(q=>q.s===G.you&&!q.done&&!q.fail);if(T){const K=MAPDEF.KING;const P=(p)=>[p[0]*TS+16,p[1]*TS+16];const th=P([K.throne[0]-0.5,K.throne[1]-0.5]);
  if(T.id==='goblet'){const g=P(K.goblet);if(!T.goblet){if(inView(g[0],g[1],20)){c.fillStyle='#e8c050';c.fillRect(g[0]-3,g[1]-4,6,7);c.fillRect(g[0]-5,g[1]-6,10,3);c.fillRect(g[0]-1,g[1]+3,2,3);c.fillRect(g[0]-4,g[1]+6,8,2);k51Mark(c,g[0],g[1],t,'#ffd27a','')}}else k51Mark(c,th[0],th[1],t,'#ffd27a','🏆')}
  if(T.id==='torches')for(const p of K.torches){if(T.lit.some(q=>q[0]===p[0]&&q[1]===p[1]))continue;const q=P(p);if(inView(q[0],q[1],20))k51Mark(c,q[0],q[1],t,'#ffb060','🔥')}
  if(T.id==='bow'&&inView(th[0],th[1],20))k51Mark(c,th[0],th[1],t,'#ffd27a','👑');
  if(T.id==='winch'){const q=P(K.winch);if(inView(q[0],q[1],20))k51Mark(c,q[0],q[1],t,'#ffd27a','⚙')}
  if(T.id==='escort'&&E.princess&&!E.princess.follow&&inView(E.princess.x,E.princess.y,20))k51Mark(c,E.princess.x,E.princess.y,t,'#ff9ad0','')}}}
{const _dw=drawV31World;drawV31World=function(c,t,inView,V){_dw.apply(this,arguments);try{k51World(c,t,inView,V)}catch(e){console.error(e)}}}

/* Tribute to the track nyan.mp3 (the track itself is NOT included): during «Взгляд силы» the Knight leaves an 8-bit
   rainbow pixel trail, and the rage starts with a short ORIGINAL square-wave arpeggio. Visual/sound only, no gameplay effect. */
function k51RageJingle(v){try{const N=[1047,1319,1568,2093,1976,1568,1319,1568];N.forEach((f,i)=>AU.tone(f,0.085,'square',0.045*v,{delay:0.25+i*0.085,lp:5000}))}catch(e){}}
const K51_RAINBOW=['#ff3a3a','#ff9a2a','#ffe23a','#4ad84a','#3aa0ff','#8a5aff'];
{const _uk=updateKiller;updateKiller=function(k,dt){_uk.apply(this,arguments);if(!isKnight(k))return;const T=k.k51trail||(k.k51trail=[]);
 if(k.k51rage>0&&!k.gone){k.k51tt=(k.k51tt||0)+dt;if(k.k51tt>=0.05){k.k51tt=0;const l=T[T.length-1];if(!l||dxy(l.x,l.y,k.x,k.y)>2)T.push({x:k.x,y:k.y});else if(T.length)T.shift();if(T.length>16)T.shift()}}
 else if(T.length){k.k51tt=(k.k51tt||0)+dt;if(k.k51tt>=0.03){k.k51tt=0;T.shift()}}}}
function k51DrawTrail(c,k,t,inView){const T=k.k51trail;if(!T||T.length<2||!inView(k.x,k.y,300))return;c.save();
 for(let i=0;i<T.length-1;i++){const a=T[i],b=T[i+1];const ang=Math.atan2(b.y-a.y,b.x-a.x);const len=Math.hypot(b.x-a.x,b.y-a.y)+1;c.save();c.translate(a.x,a.y);c.rotate(ang);c.globalAlpha=0.25+0.55*(i/T.length);
  const wob=(Math.floor(t*8+i)%2)?1:-1;for(let j=0;j<6;j++){c.fillStyle=K51_RAINBOW[j];c.fillRect(0,-9+j*3+wob,Math.ceil(len),3)}c.restore()}
 c.restore()}
{const _kw=k51World;k51World=function(c,t,inView,V){if(G&&G.killer&&isKnight(G.killer)&&k51TrailVis(G.killer))k51DrawTrail(c,G.killer,t,inView);_kw.apply(this,arguments)}}
function k51TrailVis(k){return G.you===k||!!G.kShowDbg}
