/* ===== Patch 5.2 art (own canvas drawings): Чика, Бонни, Фокси top-down + portraits, their objects in the world,
   survivor overlays for «Я покажу вам как я вижу этот мир!» and blindness. No wind-up motifs, no logos. ===== */
function c52Metal(c,x,y,r){const g=c.createRadialGradient(x-r*0.3,y-r*0.3,0,x,y,r);g.addColorStop(0,'#c8c8cc');g.addColorStop(1,'#4a4a52');return g}
function c52Body(c,x,y,rx,ry,col,lit){const g=c.createRadialGradient(x-rx*0.35,y-ry*0.35,1,x,y,Math.max(rx,ry)*1.1);g.addColorStop(0,shade(col,lit===undefined?0.28:lit));g.addColorStop(0.6,col);g.addColorStop(1,shade(col,-0.45));
 c.fillStyle=g;c.beginPath();c.ellipse(x,y,rx,ry,0,0,TAU);c.fill();c.strokeStyle='rgba(0,0,0,.4)';c.lineWidth=0.9;c.stroke()}
function c52Cupcake(c,x,y,s,t,alive){c.save();c.translate(x,y);c.scale(s/10,s/10);
 c.fillStyle='rgba(0,0,0,.3)';c.beginPath();c.ellipse(1,6,8,3,0,0,TAU);c.fill();
 c.fillStyle='#d88a3a';c.beginPath();c.moveTo(-6,0);c.lineTo(6,0);c.lineTo(4.5,7);c.lineTo(-4.5,7);c.closePath();c.fill();c.strokeStyle='#8a4a1a';c.lineWidth=0.8;for(let i=-4;i<=4;i+=2){c.beginPath();c.moveTo(i,0.5);c.lineTo(i*0.75,6.5);c.stroke()}
 const fr=c.createRadialGradient(-2,-4,0.5,0,-2,8);fr.addColorStop(0,'#ffd0e8');fr.addColorStop(1,'#e0609a');c.fillStyle=fr;c.beginPath();c.moveTo(-7,0.5);c.quadraticCurveTo(-8,-5,-3,-6);c.quadraticCurveTo(0,-10,3,-6);c.quadraticCurveTo(8,-5,7,0.5);c.closePath();c.fill();
 // little face: two dark eyes with tiny lights, small teeth
 const bl=alive&&Math.sin(t*3+x)>0.95;c.fillStyle='#1a0a12';if(!bl){c.beginPath();c.arc(-2.4,-2.6,1.4,0,TAU);c.arc(2.4,-2.6,1.4,0,TAU);c.fill();c.fillStyle='#fff';c.fillRect(-2.7,-3.2,0.7,0.7);c.fillRect(2.1,-3.2,0.7,0.7)}else{c.fillRect(-3.6,-2.6,2.4,0.6);c.fillRect(1.2,-2.6,2.4,0.6)}
 c.fillStyle='#1a0a12';c.beginPath();c.ellipse(0,-0.3,2.6,1.1,0,0,Math.PI);c.fill();c.fillStyle='#fff';for(let i=-1;i<=1;i++)c.fillRect(i*1.4-0.4,-0.3,0.8,0.7);
 c.fillStyle='#f4ecd8';c.fillRect(-0.6,-12,1.2,4);c.fillStyle='rgba(255,200,80,'+(0.7+0.3*Math.sin(t*14+x)).toFixed(3)+')';c.beginPath();c.ellipse(0,-13,1,1.8,0,0,TAU);c.fill();c.restore()}
function c52ArmPart(c,s){ // the detached arm (local: shoulder at 0, hand at +x)
 c.fillStyle='#4a4a7e';c.beginPath();c.roundRect(-2,-3.6,12,7.2,3);c.fill();c.fillStyle='#3a3a66';c.beginPath();c.roundRect(10,-3,9,6,2.5);c.fill();
 c.fillStyle=c52Metal(c,10,0,3);c.beginPath();c.arc(10,0,2.4,0,TAU);c.fill();
 c.fillStyle='#2a2a4a';for(let i=0;i<4;i++){c.beginPath();c.ellipse(21,-2.4+i*1.6,2.6,0.8,0.2*(i-1.5),0,TAU);c.fill()}
 c.strokeStyle='#c83a2a';c.lineWidth=0.9;c.beginPath();c.moveTo(-2,-1);c.quadraticCurveTo(-5,-3,-6,0);c.stroke();c.strokeStyle='#3a8ad8';c.beginPath();c.moveTo(-2,1);c.quadraticCurveTo(-5,3,-6.5,1.5);c.stroke();
 c.fillStyle='rgba(0,0,0,.3)';c.fillRect(2,-3.6,1,7.2);c.fillRect(6,-3.6,1,7.2)}
/* ---------- top-down ---------- */
function c52ChicaTop(c,k,t){const ch=k.ch,mv=k.moving?1:0,play=k.c52play>0;c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.ellipse(2,6,18,14,0,0,TAU);c.fill();
 if(k.c52pizza>0){c.strokeStyle='rgba(255,170,60,.35)';c.lineWidth=2;for(let i=0;i<3;i++){c.beginPath();c.arc(0,0,20+i*5+((t*30)%5),0,TAU);c.stroke()}}
 c.rotate(k.face+(mv?Math.sin(t*8)*0.05:0));const st=mv?Math.sin(t*8)*4:0;
 c.fillStyle='#e8902a';for(const s of [-1,1]){const fx=(s>0?st:-st)+2;c.beginPath();c.moveTo(fx-3,s*6.5);c.lineTo(fx+7,s*6.5-2.2);c.lineTo(fx+7,s*6.5+2.2);c.closePath();c.fill()}
 c52Body(c,-2,0,11.5,13.5,ch.col);
 // bib (plain cloth, stitched hem)
 c.fillStyle=ch.col2;c.beginPath();c.moveTo(2,-8);c.quadraticCurveTo(10,0,2,8);c.quadraticCurveTo(5,0,2,-8);c.fill();c.strokeStyle='rgba(120,90,60,.6)';c.lineWidth=0.6;c.setLineDash([1.2,1.2]);c.beginPath();c.moveTo(3,-7);c.quadraticCurveTo(9,0,3,7);c.stroke();c.setLineDash([]);
 // arms; the right one holds the plate with Кекс (when he's home)
 c.fillStyle=shade(ch.col,-0.15);c.beginPath();c.ellipse(3,-12,6,3.4,0.4,0,TAU);c.fill();c.beginPath();c.ellipse(4,12,6,3.4,-0.4,0,TAU);c.fill();
 const sw=k.swing>0?1-k.swing/0.25:-1;const px=sw>=0?8+sw*6:8,py=sw>=0?12-sw*8:12;
 if(k.c52main){c.fillStyle='#d8d8e0';c.beginPath();c.ellipse(px,py,5.5,4.5,0,0,TAU);c.fill();c.strokeStyle='#8a8a92';c.lineWidth=0.6;c.stroke();c52Cupcake(c,px,py-1,4.2,t,false)}
 // head: feather tuft, beak forward, eyes
 c52Body(c,4,0,8.4,8.4,ch.col,0.38);c.fillStyle=shade(ch.col,0.1);for(let i=-1;i<=1;i++){c.beginPath();c.moveTo(-1,i*2.5);c.lineTo(-7,i*4-1);c.lineTo(-6,i*4+1.5);c.closePath();c.fill()}
 const jaw=sw>=0?2.2:play?1.4:0.5;c.fillStyle='#f08a1a';c.beginPath();c.moveTo(10,-3.2-jaw*0.3);c.lineTo(17,-0.6-jaw*0.3);c.lineTo(10,0);c.closePath();c.fill();c.fillStyle='#d86a0a';c.beginPath();c.moveTo(10,0.4+jaw*0.2);c.lineTo(15.5,1+jaw);c.lineTo(10,3.2);c.closePath();c.fill();
 if(jaw>1){c.fillStyle='#fff';for(let i=0;i<3;i++)c.fillRect(11+i*1.4,0.1,0.7,0.9)}
 const eA=k.stun>0?0.3:1;if(play){for(const s of [-1,1]){c.fillStyle='#050505';c.beginPath();c.arc(8.5,s*3.6,2.3,0,TAU);c.fill();c.fillStyle='#fff';c.beginPath();c.arc(8.8,s*3.6,0.8,0,TAU);c.fill()}}
 else{glowDot(c,8.6,-3.6,0.9,ch.eye,eA);glowDot(c,8.6,3.6,0.9,ch.eye,eA);c.globalAlpha=1}}
function c52BonnieTop(c,k,t){const ch=k.ch,mv=k.moving?1:0,grab=k.c52grab>0;c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.ellipse(2,6,18,14,0,0,TAU);c.fill();
 if(grab){const a=0.25+0.15*Math.sin(t*10);const g=c.createRadialGradient(0,0,4,0,0,30);g.addColorStop(0,'rgba(255,30,30,'+a+')');g.addColorStop(1,'rgba(255,0,0,0)');c.fillStyle=g;c.beginPath();c.arc(0,0,30,0,TAU);c.fill()}
 c.rotate(k.face+(mv?Math.sin(t*7)*0.06:0));const st=mv?Math.sin(t*7)*4:0;
 c.fillStyle=shade(ch.col,-0.3);c.beginPath();c.ellipse(st+1,-6.5,6,3.4,0,0,TAU);c.ellipse(-st+1,6.5,6,3.4,0,0,TAU);c.fill();
 c52Body(c,-2,0,11,13,ch.col,0.2);
 // tears in the costume with wires and endoskeleton showing
 c.fillStyle='#16121e';c.beginPath();c.ellipse(-4,-6,3.4,2,0.5,0,TAU);c.ellipse(-6,5,2.6,1.6,-0.3,0,TAU);c.fill();c.fillStyle=c52Metal(c,-4,-6,2);c.fillRect(-5.6,-6.4,3.2,0.9);
 c.strokeStyle='#c83a2a';c.lineWidth=0.7;c.beginPath();c.moveTo(-6,5);c.quadraticCurveTo(-8,8,-9,6);c.stroke();
 // right arm: reaches forward with claws in «Я заберу твою способность видеть!»
 c.save();c.translate(2,11);c.rotate(grab?-1.2+Math.sin(t*12)*0.08:k.swing>0?-0.9+(k.swing/0.3)*0.9:0.25);c.fillStyle=shade(ch.col,-0.12);c.beginPath();c.roundRect(-2,-3.4,grab?17:12,6.8,3);c.fill();
 c.fillStyle='#2a2a4a';const hx=grab?16:11;for(let i=0;i<4;i++){c.beginPath();c.ellipse(hx+2,-2.4+i*1.6,grab?3.4:2.4,0.8,0,0,TAU);c.fill()}c.restore();
 // left arm = «Запчасть»: present, or a sparking stump
 if(k.c52arm!==0){c.save();c.translate(2,-11);c.rotate(-0.25);c52ArmPart(c,1);c.restore()}
 else{c.fillStyle='#16121e';c.beginPath();c.arc(1,-11,3.2,0,TAU);c.fill();c.strokeStyle='#c83a2a';c.lineWidth=0.8;c.beginPath();c.moveTo(1,-12);c.lineTo(-1,-16);c.stroke();c.strokeStyle='#3a8ad8';c.beginPath();c.moveTo(2,-11);c.lineTo(4,-15.5);c.stroke();
  if(Math.sin(t*23)>0.6){c.fillStyle='#fff6a0';c.beginPath();c.arc(-1+Math.sin(t*40)*1.5,-16.5,1.1,0,TAU);c.fill()}}
 // faceless head: long ears (one torn), a hollow face with two red points
 c52Body(c,4,0,8,8.2,ch.col,0.25);
 c.fillStyle=ch.col;c.beginPath();c.ellipse(-6,-4.2,8,2.6,0.32,0,TAU);c.fill();c.beginPath();c.ellipse(-3.5,4.4,5,2.6,-0.25,0,TAU);c.fill();c.fillStyle='#16121e';c.beginPath();c.moveTo(-1,5.6);c.lineTo(-6,6.8);c.lineTo(-7.5,5);c.closePath();c.fill();
 c.fillStyle='#0c0a10';c.beginPath();c.ellipse(8.2,0,4,5.6,0,0,TAU);c.fill();c.fillStyle=c52Metal(c,8.5,0,3);c.fillRect(10.4,-3.2,1.4,6.4);
 const eA=k.stun>0?0.3:1;glowDot(c,9.4,-2.2,grab?1.1:0.8,ch.eye,eA);glowDot(c,9.4,2.2,grab?1.1:0.8,ch.eye,eA);c.globalAlpha=1;
 c.fillStyle='#e8e0d0';for(let i=-2;i<=2;i++)c.fillRect(11.6,i*1.2-0.4,1.4,0.8)}
function c52FoxyTop(c,k,t){const ch=k.ch,mv=k.moving?1:0,run=k.c52run>0,aim=k.c52aim>0,leap=k.c52leap>0;c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.ellipse(2,6,18,13,0,0,TAU);c.fill();
 if(aim){const a=0.4+0.3*Math.sin(t*30);c.strokeStyle='rgba(255,80,40,'+a.toFixed(3)+')';c.lineWidth=2;c.beginPath();c.arc(0,0,18,0,TAU);c.stroke()}
 c.rotate(k.face+(mv?Math.sin(t*(run?14:8))*0.05:0));const st=mv?Math.sin(t*(run?14:8))*(run?6:4):0;
 if(run||leap){c.strokeStyle='rgba(230,200,170,.35)';c.lineWidth=2;for(let i=0;i<4;i++){c.beginPath();c.moveTo(-14-i*5,-8+i*5);c.lineTo(-28-i*5,-8+i*5);c.stroke()}}
 const sq=aim?0.86:leap?1.12:1;c.scale(sq,1/sq);
 // endoskeleton legs (bare metal shins)
 for(const s of [-1,1]){const fx=s>0?st:-st;c.strokeStyle='#7a7a82';c.lineWidth=2;c.beginPath();c.moveTo(-3,s*5);c.lineTo(fx+3,s*6.5);c.stroke();c.fillStyle='#3a3a40';c.beginPath();c.ellipse(fx+4,s*6.5,3.4,2.2,0,0,TAU);c.fill()}
 // tail stub
 c.fillStyle=shade(ch.col,-0.2);c.beginPath();c.moveTo(-12,-2);c.quadraticCurveTo(-21,Math.sin(t*6)*3,-12,2.5);c.closePath();c.fill();
 c52Body(c,-2,0,10.5,12,ch.col,0.22);c.fillStyle=ch.col2;c.beginPath();c.ellipse(0,0,4.2,7,0,0,TAU);c.fill();
 c.fillStyle='#16100c';c.beginPath();c.ellipse(-5,5,3,1.6,0.4,0,TAU);c.fill();
 // left arm with a hand, right arm with the hook
 c.fillStyle=shade(ch.col,-0.1);c.beginPath();c.ellipse(3,-11,6,3,0.3,0,TAU);c.fill();
 const sw=k.swing>0?1-k.swing/0.25:-1;c.save();c.translate(3,11);c.rotate(sw>=0?-1+sw*1.6:0.3);c.fillStyle=shade(ch.col,-0.1);c.beginPath();c.roundRect(-2,-2.8,11,5.6,2.5);c.fill();
 c.strokeStyle='#0a0a0e';c.lineWidth=3;c.lineCap='round';c.beginPath();c.moveTo(9,0);c.lineTo(13,0);c.arc(13,3.6,3.6,-Math.PI/2,Math.PI*0.75);c.stroke();c.strokeStyle='#d8d8e0';c.lineWidth=1.8;c.beginPath();c.moveTo(9,0);c.lineTo(13,0);c.arc(13,3.6,3.6,-Math.PI/2,Math.PI*0.75);c.stroke();c.restore();
 // head: ears, long snout, eyepatch over his right eye
 c52Body(c,3.5,0,7.6,7.6,ch.col,0.3);c.fillStyle=ch.col;for(const s of [-1,1]){c.beginPath();c.moveTo(1,s*3);c.lineTo(-6,s*7.5);c.lineTo(-1,s*7.2);c.closePath();c.fill()}
 c.fillStyle=ch.col2;c.beginPath();c.moveTo(8,-3.4);c.lineTo(18,-1.2);c.lineTo(18,1.2);c.lineTo(8,3.4);c.closePath();c.fill();c.fillStyle='#1a1010';c.beginPath();c.arc(18.2,0,1.3,0,TAU);c.fill();
 if(leap||sw>=0){c.fillStyle='#fff';for(let i=0;i<4;i++){c.fillRect(10+i*2,-2.6,0.8,1);c.fillRect(10+i*2,1.6,0.8,1)}}
 const eA=k.stun>0?0.3:1;glowDot(c,8,-3,0.9,ch.eye,eA);c.globalAlpha=1;c.fillStyle='#0a0a0a';c.beginPath();c.ellipse(8,3.2,2.2,1.9,0,0,TAU);c.fill();c.strokeStyle='#0a0a0a';c.lineWidth=0.7;c.beginPath();c.moveTo(8,1.4);c.lineTo(1,-2);c.moveTo(8,5);c.lineTo(2,6.5);c.stroke()}
{const _nk=drawNewKillTop;drawNewKillTop=function(c,k,t){const id=k.ch.id;if(id==='chica'){c52ChicaTop(c,k,t);return}if(id==='bonnie'){c52BonnieTop(c,k,t);return}if(id==='foxy'){c52FoxyTop(c,k,t);return}_nk(c,k,t)}}
/* ---------- portraits / menu / jumpscare (front view, 100 units ≈ S) ---------- */
function c52Teeth(c,x0,x1,y,h,n,col){c.fillStyle=col||'#f0ead8';const w=(x1-x0)/n;for(let i=0;i<n;i++){c.beginPath();c.roundRect(x0+i*w+0.6,y,w-1.2,h,1.5);c.fill()}}
function c52ChicaFace(c,cx,cy,S,t,jaw,ga,ch){c.save();c.translate(cx,cy);c.scale(S/100,S/100);ch=ch||KMAP.chica;
 c52Body(c,0,98,92,44,ch.col,0.2);c.fillStyle=ch.col2;c.beginPath();c.moveTo(-46,62);c.quadraticCurveTo(0,140,46,62);c.quadraticCurveTo(0,80,-46,62);c.fill();
 c.strokeStyle='rgba(150,110,70,.7)';c.lineWidth=2;c.setLineDash([4,4]);c.beginPath();c.moveTo(-40,68);c.quadraticCurveTo(0,128,40,68);c.stroke();c.setLineDash([]);
 c.fillStyle=shade(ch.col,0.1);for(let i=-1;i<=1;i++){c.beginPath();c.moveTo(i*14-6,-62);c.quadraticCurveTo(i*22,-100,i*18+6,-108+Math.abs(i)*12);c.quadraticCurveTo(i*12+4,-82,i*14+8,-62);c.fill()}
 const hg=c.createRadialGradient(-20,-40,6,0,-10,80);hg.addColorStop(0,shade(ch.col,0.35));hg.addColorStop(0.65,ch.col);hg.addColorStop(1,shade(ch.col,-0.45));c.fillStyle=hg;c.beginPath();c.ellipse(0,-12,62,58,0,0,TAU);c.fill();c.strokeStyle='rgba(0,0,0,.4)';c.lineWidth=2;c.stroke();
 c.fillStyle='rgba(255,140,170,.25)';c.beginPath();c.ellipse(-38,8,12,7,0,0,TAU);c.ellipse(38,8,12,7,0,0,TAU);c.fill();
 const j=Math.max(0,jaw||0);c.fillStyle='#2a0a0a';c.beginPath();c.ellipse(0,20+j*14,30,8+j*30,0,0,TAU);c.fill();c52Teeth(c,-24,24,14+j*2,6,7);c52Teeth(c,-22,22,24+j*40,-6,7,'#d8d0c0');
 c.fillStyle='#f08a1a';c.beginPath();c.moveTo(-34,8);c.quadraticCurveTo(0,-6,34,8);c.quadraticCurveTo(0,26,-34,8);c.fill();c.fillStyle='#d86a0a';c.beginPath();c.moveTo(-30,28+j*36);c.quadraticCurveTo(0,40+j*40,30,28+j*36);c.quadraticCurveTo(0,30+j*36,-30,28+j*36);c.fill();
 c.fillStyle='#fff';c.beginPath();c.ellipse(-24,-24,15,17,0,0,TAU);c.ellipse(24,-24,15,17,0,0,TAU);c.fill();
 const ea=(0.75+0.25*Math.sin(t*5))*(ga===undefined?1:ga);c.fillStyle=ch.eye;c.globalAlpha=ea;c.beginPath();c.arc(-22,-22,7,0,TAU);c.arc(22,-22,7,0,TAU);c.fill();c.globalAlpha=1;c.fillStyle='#120818';c.beginPath();c.arc(-22,-22,3.4,0,TAU);c.arc(22,-22,3.4,0,TAU);c.fill();
 c.strokeStyle='#4a2a08';c.lineWidth=4;c.lineCap='round';c.beginPath();c.moveTo(-38,-46);c.lineTo(-12,-40);c.moveTo(38,-46);c.lineTo(12,-40);c.stroke();c.restore()}
function c52BonnieFace(c,cx,cy,S,t,jaw,ga,ch){c.save();c.translate(cx,cy);c.scale(S/100,S/100);ch=ch||KMAP.bonnie;const g=ga===undefined?1:ga;
 c52Body(c,10,100,90,42,ch.col,0.15);c.fillStyle='#16121e';c.beginPath();c.ellipse(-62,82,16,12,0.4,0,TAU);c.fill();c.strokeStyle='#c83a2a';c.lineWidth=2;c.beginPath();c.moveTo(-62,80);c.quadraticCurveTo(-74,96,-70,110);c.stroke();c.strokeStyle='#3a8ad8';c.beginPath();c.moveTo(-58,84);c.quadraticCurveTo(-60,100,-52,112);c.stroke();
 const er=(x,rot,len,torn)=>{c.save();c.translate(x,-60);c.rotate(rot);c.fillStyle=ch.col;c.beginPath();c.ellipse(0,-len/2,16,len/2,0,0,TAU);c.fill();c.fillStyle=shade(ch.col,-0.3);c.beginPath();c.ellipse(0,-len/2,8,len/2-8,0,0,TAU);c.fill();
  if(torn){c.fillStyle='#16121e';c.beginPath();c.moveTo(-16,-len+20);c.lineTo(4,-len+30);c.lineTo(-6,-len+46);c.lineTo(-16,-len+40);c.closePath();c.fill();c.fillStyle=c52Metal(c,0,-len+30,8);c.fillRect(-2,-len+26,4,28)}c.restore()};
 er(-28,-0.25,86,false);er(26,0.35,70,true);
 const hg=c.createRadialGradient(-18,-40,6,0,-6,80);hg.addColorStop(0,shade(ch.col,0.25));hg.addColorStop(0.65,ch.col);hg.addColorStop(1,shade(ch.col,-0.5));c.fillStyle=hg;c.beginPath();c.ellipse(0,-6,58,60,0,0,TAU);c.fill();
 // no face: the plate is gone, endoskeleton inside
 c.fillStyle='#0a080c';c.beginPath();c.moveTo(-44,-26);c.quadraticCurveTo(0,-48,44,-26);c.lineTo(40,40);c.quadraticCurveTo(0,62,-40,40);c.closePath();c.fill();
 c.fillStyle=c52Metal(c,0,-6,30);c.beginPath();c.roundRect(-30,-20,60,10,4);c.fill();c.fillRect(-5,-20,10,50);
 for(const s of [-1,1]){c.fillStyle='#2a2a30';c.beginPath();c.arc(s*18,-2,11,0,TAU);c.fill();glowDot(c,s*18,-2,4.5,ch.eye,(0.75+0.25*Math.sin(t*7+s))*g)}c.globalAlpha=1;
 const j=Math.max(0,jaw||0);c.fillStyle=c52Metal(c,0,30,24);c.fillRect(-28,24,56,6);c52Teeth(c,-26,26,30,7,9,'#e8e0d0');c.fillStyle='#2a2a30';c.fillRect(-28,38+j*32,56,6);c52Teeth(c,-26,26,38+j*32,-7,9,'#d8d0c0');
 c.strokeStyle='#c83a2a';c.lineWidth=1.5;c.beginPath();c.moveTo(-36,10);c.quadraticCurveTo(-30,30,-34,44);c.stroke();c.restore()}
function c52FoxyFace(c,cx,cy,S,t,jaw,ga,ch){c.save();c.translate(cx,cy);c.scale(S/100,S/100);ch=ch||KMAP.foxy;const g=ga===undefined?1:ga;
 c52Body(c,0,100,90,42,ch.col,0.18);c.fillStyle='#16100c';c.beginPath();c.ellipse(30,84,18,10,-0.3,0,TAU);c.fill();c.fillStyle=c52Metal(c,30,84,8);c.fillRect(22,82,18,3);
 c.save();c.translate(58,76);c.rotate(0.3);c.fillStyle=shade(ch.col,-0.2);c.beginPath();c.roundRect(-12,-4,24,30,8);c.fill();for(const [lw,col] of [[11,'#1a1a1e'],[6,'#d8d8e0']]){c.strokeStyle=col;c.lineWidth=lw;c.lineCap='round';c.beginPath();c.moveTo(0,0);c.lineTo(0,-46);c.arc(16,-46,16,Math.PI,Math.PI*1.9);c.stroke()}c.restore();
 for(const s of [-1,1]){c.fillStyle=ch.col;c.beginPath();c.moveTo(s*20,-56);c.lineTo(s*50,-112);c.lineTo(s*56,-44);c.closePath();c.fill();c.fillStyle=shade(ch.col,-0.35);c.beginPath();c.moveTo(s*28,-56);c.lineTo(s*48,-96);c.lineTo(s*50,-54);c.closePath();c.fill()}
 const hg=c.createRadialGradient(-16,-40,6,0,-10,74);hg.addColorStop(0,shade(ch.col,0.3));hg.addColorStop(0.65,ch.col);hg.addColorStop(1,shade(ch.col,-0.5));c.fillStyle=hg;c.beginPath();c.ellipse(0,-14,54,52,0,0,TAU);c.fill();
 const j=Math.max(0,jaw||0);c.fillStyle=ch.col2;c.beginPath();c.moveTo(-30,0);c.quadraticCurveTo(0,-14,30,0);c.lineTo(22,24);c.quadraticCurveTo(0,30,-22,24);c.closePath();c.fill();
 c.fillStyle='#200808';c.beginPath();c.ellipse(0,28+j*18,22,4+j*24,0,0,TAU);c.fill();c52Teeth(c,-20,20,20,7,6);c.fillStyle=ch.col2;c.beginPath();c.moveTo(-22,30+j*40);c.quadraticCurveTo(0,44+j*42,22,30+j*40);c.lineTo(18,32+j*40);c.quadraticCurveTo(0,36+j*40,-18,32+j*40);c.fill();c52Teeth(c,-18,18,31+j*40,-6,6,'#d8d0c0');
 c.fillStyle='#1a1010';c.beginPath();c.ellipse(0,-2,9,6,0,0,TAU);c.fill();
 c.fillStyle='#fff';c.beginPath();c.ellipse(-22,-28,12,10,0,0,TAU);c.fill();glowDot(c,-22,-28,4.5,ch.eye,(0.8+0.2*Math.sin(t*6))*g);c.globalAlpha=1;
 c.fillStyle='#0a0a0a';c.beginPath();c.ellipse(22,-28,15,13,0.1,0,TAU);c.fill();c.strokeStyle='#0a0a0a';c.lineWidth=3.5;c.beginPath();c.moveTo(8,-38);c.lineTo(-44,-52);c.moveTo(36,-24);c.lineTo(54,-16);c.stroke();
 c.strokeStyle='#4a1a0a';c.lineWidth=4;c.lineCap='round';c.beginPath();c.moveTo(-36,-44);c.lineTo(-12,-38);c.stroke();c.restore()}
{const _na=drawNewAnimFace;drawNewAnimFace=function(c,id,cx,cy,S,t,jaw,GA,ch){if(id==='chica'){c52ChicaFace(c,cx,cy,S,t,jaw||0,GA,ch);return}if(id==='bonnie'){c52BonnieFace(c,cx,cy,S,t,jaw||0,GA,ch);return}if(id==='foxy'){c52FoxyFace(c,cx,cy,S,t,jaw||0,GA,ch);return}return _na.apply(this,arguments)}}
/* ---------- world: cupcakes, arms, hooks, blocked generators / exits ---------- */
function c52SeeAt(V,x,y){return !G.vis||canView(G.vis,x,y)||dxy(V.x,V.y,x,y)<40}
function c52World(c,t,inView,V){const E=G.c52;if(!E)return;
 for(const cu of E.cups){if(cu.st==='cling'||!inView(cu.x,cu.y,30))continue;const hop=cu.st==='wander'?Math.abs(Math.sin(t*9+cu.id))*3:cu.st==='fly'?4:0;c52Cupcake(c,cu.x,cu.y-hop,cu.extra?5:6,t,true)}
 for(const a of E.arms){if(a.st==='cling'||!inView(a.x,a.y,30))continue;c.save();c.translate(a.x,a.y);c.rotate(a.st==='fly'?t*14:a.a+0.6);c.translate(-9,0);c52ArmPart(c,1);c.restore()}
 for(const h of E.hooks){const k=h.by;if(!k||!inView(h.x,h.y,200))continue;c.strokeStyle='rgba(30,24,20,.9)';c.lineWidth=2.2;c.beginPath();c.moveTo(k.x,k.y);c.lineTo(h.x,h.y);c.stroke();c.strokeStyle='rgba(200,190,170,.8)';c.lineWidth=1;c.setLineDash([3,2]);c.beginPath();c.moveTo(k.x,k.y);c.lineTo(h.x,h.y);c.stroke();c.setLineDash([]);
  c.save();c.translate(h.x,h.y);c.rotate(Math.atan2(h.y-k.y,h.x-k.x));c.strokeStyle='#d8d8e0';c.lineWidth=2.4;c.beginPath();c.arc(-3,4,5,-Math.PI/2,Math.PI*0.7);c.stroke();c.restore()}
 for(const g of G.gens){if(!(g.c52block>0)||!inView(g.x,g.y,40))continue;const a=0.6+0.3*Math.sin(t*6);c.strokeStyle='rgba(255,154,42,'+a.toFixed(3)+')';c.lineWidth=2.5;c.beginPath();c.arc(g.x,g.y,24,0,TAU);c.stroke();
  c52Cupcake(c,g.x,g.y-24,5,t,true);c.fillStyle='#ffd27a';c.font='bold 10px sans-serif';c.textAlign='center';c.fillText(Math.ceil(g.c52block)+' с',g.x,g.y+36)}
 if(E.exitBlock>0)for(const gt of G.gates){if(!inView(gt.x,gt.y,60))continue;const a=0.6+0.3*Math.sin(t*6);c.strokeStyle='rgba(255,154,42,'+a.toFixed(3)+')';c.lineWidth=3;c.beginPath();c.arc(gt.x,gt.y,30,0,TAU);c.stroke();c52Cupcake(c,gt.x,gt.y-30,6,t,true);
  c.fillStyle='#ffd27a';c.font='bold 11px sans-serif';c.textAlign='center';c.fillText('Выход закрыт · '+Math.ceil(E.exitBlock)+' с',gt.x,gt.y+44)}}
{const _dw=drawV31World;drawV31World=function(c,t,inView,V){_dw.apply(this,arguments);try{c52World(c,t,inView,V)}catch(e){console.error(e)}}}
function c52Above(c,t,V,inView){const E=G.c52;
 if(E){for(const cu of E.cups){if(cu.st!=='cling'||!cu.on||!inView(cu.x,cu.y,30))continue;const s=cu.on;if(!(s===V||c52SeeAt(V,s.x,s.y)||(G.role==='k'&&s.revealT>0)))continue;c52Cupcake(c,s.x+7,s.y-11+Math.sin(t*10)*1.2,5,t,true)}
  for(const a of E.arms){if(a.st!=='cling'||!a.on||!inView(a.x,a.y,30))continue;const s=a.on;if(!(s===V||c52SeeAt(V,s.x,s.y)||(G.role==='k'&&s.revealT>0)))continue;c.save();c.translate(s.x-2,s.y-6);c.rotate(-0.6);c.scale(0.8,0.8);c52ArmPart(c,1);c.restore();
   c.fillStyle='rgba(255,255,255,.85)';c.font='bold 8px sans-serif';c.textAlign='center';c.fillText(Math.ceil(a.t)+'',s.x,s.y-18)}}
 // aiming Foxy: the jump direction (own view only)
 const k=G.you&&G.you.kind==='k'?G.you:null;if(k&&k.ch.id==='foxy'&&k.c52aim>0){const L=WW52.FOXY.leapSpd*WW52.FOXY.leapT;c.strokeStyle='rgba(255,90,40,.55)';c.lineWidth=3;c.setLineDash([6,5]);c.beginPath();c.moveTo(k.x,k.y);c.lineTo(k.x+Math.cos(k.face)*L,k.y+Math.sin(k.face)*L);c.stroke();c.setLineDash([])}
 if(G.role!=='s'||!G.you)return;const Y=G.you;
 // «Я покажу вам как я вижу этот мир!»: black world, white outlines of teammates and nearby walls, Бонни's red eyes
 if(E&&E.dark>0&&Y.state!=='dead'&&Y.state!=='escaped'){const f=Math.min(1,E.dark/0.4,(WW52.BONNIE.darkT-E.dark+0.05)/0.4);
  c.save();c.setTransform(1,0,0,1,0,0);c.fillStyle='rgba(0,0,0,'+(0.94*f).toFixed(3)+')';c.fillRect(0,0,cv.width,cv.height);c.restore();
  c.globalAlpha=f;const R=WW52.BONNIE.darkWallR,tx0=Math.floor((Y.x-R)/TS),tx1=Math.floor((Y.x+R)/TS),ty0=Math.floor((Y.y-R)/TS),ty1=Math.floor((Y.y+R)/TS);
  c.strokeStyle='rgba(255,255,255,.85)';c.lineWidth=1.5;c.beginPath();
  for(let ty=ty0;ty<=ty1;ty++)for(let tx=tx0;tx<=tx1;tx++){if(!solidT(tx,ty))continue;const x=tx*TS,y=ty*TS;if(dxy(Y.x,Y.y,x+TS/2,y+TS/2)>R+TS)continue;
   if(!solidT(tx,ty-1)){c.moveTo(x,y);c.lineTo(x+TS,y)}if(!solidT(tx,ty+1)){c.moveTo(x,y+TS);c.lineTo(x+TS,y+TS)}if(!solidT(tx-1,ty)){c.moveTo(x,y);c.lineTo(x,y+TS)}if(!solidT(tx+1,ty)){c.moveTo(x+TS,y);c.lineTo(x+TS,y+TS)}}c.stroke();
  for(const s of G.surv){if(s.state==='dead'||s.state==='escaped'||s.state==='hidden'||s.state==='vent'||!inView(s.x,s.y,30))continue;c.strokeStyle=s===Y?'rgba(255,255,255,.95)':'rgba(220,240,255,.9)';c.lineWidth=2;c.beginPath();c.arc(s.x,s.y,11,0,TAU);c.stroke();c.beginPath();c.arc(s.x+Math.cos(s.face||0)*6,s.y+Math.sin(s.face||0)*6,4,0,TAU);c.stroke()}
  const B=E.darkBy;if(B&&!B.gone&&inView(B.x,B.y,40)){const px=-Math.sin(B.face)*4.5,py=Math.cos(B.face)*4.5,ex=B.x+Math.cos(B.face)*9,ey=B.y+Math.sin(B.face)*9;glowDot(c,ex+px,ey+py,2.2,'#ff2020',0.9);glowDot(c,ex-px,ey-py,2.2,'#ff2020',0.9)}
  c.globalAlpha=1}
 // blinded by Бонни: almost nothing beyond arm's reach
 if(Y.c52blind>0&&Y.state==='normal'){const f=Math.min(1,Y.c52blind/0.5);c.save();const g=c.createRadialGradient(Y.x,Y.y,22,Y.x,Y.y,72);g.addColorStop(0,'rgba(0,0,0,0)');g.addColorStop(1,'rgba(0,0,0,'+(0.97*f).toFixed(3)+')');
  c.fillStyle=g;c.fillRect(Y.x-2000,Y.y-2000,4000,4000);c.restore()}
 if(Y.c52roar>0){const a=Math.min(1,Y.c52roar/0.5)*0.22;c.save();c.setTransform(1,0,0,1,0,0);const w=cv.width,h=cv.height;const g=c.createRadialGradient(w/2,h/2,Math.min(w,h)*0.35,w/2,h/2,Math.max(w,h)*0.7);g.addColorStop(0,'rgba(80,40,160,0)');g.addColorStop(1,'rgba(80,40,160,'+a.toFixed(3)+')');c.fillStyle=g;c.fillRect(0,0,w,h);c.restore()}}
{const _da=drawV31Above;drawV31Above=function(c,t,V,inView){_da.apply(this,arguments);try{if(G&&(G.c52||G.you))c52Above(c,t,V,inView)}catch(e){console.error(e)}}}
