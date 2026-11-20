function drawSurvTop(c,s,t){
 const ch=s.ch;const x=s.x,y=s.y;
 if(ch.id==='priest'&&s.state!=='downed'&&s.state!=='carried'){drawPriestTop(c,s,t);return}
 if(ch.id==='jason'&&s.state!=='downed'&&s.state!=='carried'){drawJasonTop(c,s,t,true);if(s.hp<s.maxHp&&s.state==='normal'){c.fillStyle='#ffd23a';c.font='bold 10px sans-serif';c.textAlign='center';c.fillText('!',x,y-16)}return}
 c.save();c.translate(x,y);
 if(s.state==='downed'||s.state==='carried'){
  c.rotate(s.face);c.fillStyle='rgba(0,0,0,.35)';c.beginPath();c.ellipse(0,3,16,9,0,0,TAU);c.fill();
  c.fillStyle=ch.col;c.beginPath();c.ellipse(-3,0,12,8,0,0,TAU);c.fill();
  c.fillStyle='#222';c.fillRect(-16,-6,6,4);c.fillRect(-16,2,6,4);
  c.fillStyle=ch.skin;c.beginPath();c.arc(10,0,6,0,TAU);c.fill();c.fillStyle=ch.hair;c.beginPath();c.arc(8,0,6,Math.PI/2,Math.PI*1.5);c.fill();
  c.rotate(-s.face);
  if(s.state==='downed'){c.fillStyle='#ffe066';for(let i=0;i<3;i++){const a=t*3+i*TAU/3;star(c,Math.cos(a)*12,-14+Math.sin(a)*4,3)}}
  c.restore();return;
 }
 c.fillStyle='rgba(0,0,0,.35)';c.beginPath();c.ellipse(1,4,12,8,0,0,TAU);c.fill();
 c.rotate(s.face);
 const step=s.moving?Math.sin(t*(s.sprint?18:12))*4:0;
 const id=ch.id;
 c.fillStyle='#1d1d26';c.beginPath();c.ellipse(step,-5,4,3,0,0,TAU);c.fill();c.beginPath();c.ellipse(-step,5,4,3,0,0,TAU);c.fill();
 if(id==='artem'){c.fillStyle='#b8b8b0';c.fillRect(-15,-7,8,14);c.fillStyle='#8a8a84';c.fillRect(-15,-7,8,3)}
 if(id==='rosa'){c.strokeStyle='#8a6a40';c.lineWidth=2;c.beginPath();c.moveTo(-14,10);c.lineTo(6,-12);c.stroke();c.fillStyle='#d8d4c0';for(let i=0;i<5;i++){c.beginPath();c.ellipse(-15+Math.sin(t*6+i)*0.6,10+i*1.2-2,3.5,1.4,0.7,0,TAU);c.fill()}}
 if(id==='cassidy'){c.fillStyle='#2a1238';c.beginPath();c.moveTo(-2,-11);c.quadraticCurveTo(-16-(s.moving?Math.sin(t*10)*2:0),0,-2,11);c.closePath();c.fill();c.fillStyle=ch.col2;c.beginPath();c.arc(-9,-3,0.9,0,TAU);c.arc(-11,4,0.9,0,TAU);c.fill()}
 c.fillStyle=ch.col;c.beginPath();c.ellipse(-1,0,8,11,0,0,TAU);c.fill();
 c.fillStyle=shade(ch.col,-.25);c.beginPath();c.ellipse(-3,0,5,9,0,0,TAU);c.fill();
 if(id==='lida'||id==='marina'){c.fillStyle=id==='lida'?'#d8d8c0':ch.col2;c.fillRect(-4,-10,2,20)}
 if(id==='pavel'){c.fillStyle=ch.col2;c.fillRect(2,4,3,3)}
 // arms + flashlight
 c.fillStyle=ch.skin;c.beginPath();c.arc(6,8,2.6,0,TAU);c.fill();c.beginPath();c.arc(7,-6,2.6,0,TAU);c.fill();
 c.fillStyle='#333';c.fillRect(8,-8,8,4);c.fillStyle='#ffe9a0';c.fillRect(15,-8,2,4);
 if(id==='ksenia'){c.fillStyle='#151515';c.fillRect(2,7,6,5);c.fillStyle='#7aa';c.fillRect(6,8.5,2,2)}
 // head
 c.fillStyle=ch.skin;c.beginPath();c.arc(1,0,6.5,0,TAU);c.fill();
 c.fillStyle=ch.hair;
 if(id==='marina'){c.beginPath();c.arc(-1,0,6.6,Math.PI*.55,Math.PI*1.45);c.fill();c.beginPath();c.ellipse(-9,0,4,2.4,0,0,TAU);c.fill();c.fillStyle='#222';c.fillRect(-1,-6.5,2,13);c.fillStyle='#ffe9a0';c.fillRect(6,-1.5,2,3)}
 else if(id==='artem'){c.fillStyle='#2a2a2e';c.beginPath();c.arc(0,0,6.9,0,TAU);c.fill();c.fillRect(3,-4.5,7,9);c.fillStyle='#7a2620';c.fillRect(-3,-1,3,2)}
 else if(id==='lida'){c.beginPath();c.arc(-1,0,6.6,Math.PI*.5,Math.PI*1.5);c.fill();c.beginPath();c.arc(-7,0,3.4,0,TAU);c.fill()}
 else if(id==='gleb'){c.fillStyle=ch.col2;c.beginPath();c.arc(-1,0,8,Math.PI*.3,Math.PI*1.7);c.fill();c.fillStyle=shade(ch.col2,-.4);c.beginPath();c.arc(-2,0,5,0,TAU);c.fill()}
 else if(id==='ksenia'){c.beginPath();c.arc(0,0,7.4,Math.PI*.42,Math.PI*1.58);c.fill();c.beginPath();c.ellipse(-8,0,5,6,0,0,TAU);c.fill()}
 else if(id==='pavel'){c.fillStyle='#1a2236';c.beginPath();c.arc(0,0,7,0,TAU);c.fill();c.fillRect(3,-5,6,10);c.fillStyle=ch.col2;c.fillRect(1,-1.5,3,3)}
 else if(id==='rosa'){c.beginPath();c.arc(-1,0,6.8,Math.PI*.45,Math.PI*1.55);c.fill();c.fillStyle='#c8323a';c.beginPath();c.arc(-1,0,6.6,Math.PI*.6,Math.PI*1.4);c.fill();c.fillRect(-9,-1.5,3,3);c.fillStyle='#fff';c.fillRect(-4,-3,1.4,1.4);c.fillRect(-3,2,1.4,1.4)}
 else if(id==='cassidy'){c.beginPath();c.ellipse(-4,0,6,7.4,0,0,TAU);c.fill();c.fillStyle='#111';c.beginPath();c.arc(0,0,7.2,0,TAU);c.fill();c.fillStyle='#222';c.beginPath();c.arc(0,0,4.4,0,TAU);c.fill();c.strokeStyle=ch.col2;c.lineWidth=1.2;c.beginPath();c.arc(0,0,4.6,0,TAU);c.stroke()}
 c.restore();
 skinTopFX(c,s,t);
 if(s.hp<(s.maxHp||2)&&s.state==='normal'){c.fillStyle='#ffd23a';c.font='bold 10px sans-serif';c.textAlign='center';c.fillText('!',x,y-16)}
}
