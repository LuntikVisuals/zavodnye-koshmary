function drawKillTop(c,k,t){
 const ch=k.ch,x=k.x,y=k.y;
 if(ch.id==='jasonk'){drawJasonTop(c,k,t,false);return}
 if(NEWK[ch.id]){c.save();c.translate(x,y);drawNewKillTop(c,k,t);c.restore();skinTopFX(c,k,t);if(k.carry)drawCarried(c,k,t);if(k.stun>0){c.fillStyle='#fff';for(let i=0;i<3;i++){const a=t*5+i*TAU/3;star(c,x+Math.cos(a)*14,y-20+Math.sin(a)*4,3.5)}}return}
 c.save();c.translate(x,y);
 c.fillStyle='rgba(0,0,0,.45)';c.beginPath();c.ellipse(2,6,19,13,0,0,TAU);c.fill();
 const jit=k.moving?Math.sin(t*20)*0.04:0;c.rotate(k.face+jit);
 const id=ch.id,col=ch.col,col2=ch.col2;
 const step=k.moving?Math.sin(t*9)*4:0;
 c.fillStyle=shade(col,-.4);c.beginPath();c.ellipse(step,-9,6,4,0,0,TAU);c.fill();c.beginPath();c.ellipse(-step,9,6,4,0,0,TAU);c.fill();
 // behind-body parts
 if(id==='midnight'){c.fillStyle=col2;c.beginPath();c.arc(-2,0,17,0,TAU);c.fill();c.strokeStyle='#3a3046';c.lineWidth=1;for(let i=0;i<10;i++){const a=i/10*TAU;c.beginPath();c.moveTo(Math.cos(a)*10,Math.sin(a)*10);c.lineTo(Math.cos(a)*17,Math.sin(a)*17);c.stroke()}}
 if(id==='moloch'){c.fillStyle='#2e302c';c.fillRect(-16,-17,8,8);c.fillRect(-16,9,8,8);c.fillStyle='rgba(40,40,40,.6)';c.beginPath();c.arc(-18,-13,4+Math.sin(t*6),0,TAU);c.arc(-18,13,4+Math.cos(t*6),0,TAU);c.fill()}
 if(id==='announcer'){c.strokeStyle='#222';c.lineWidth=2;c.beginPath();c.moveTo(-8,4);c.quadraticCurveTo(-24,10+Math.sin(t*3)*3,-30,4);c.moveTo(-8,-4);c.quadraticCurveTo(-22,-12,-28,-8+Math.cos(t*3)*3);c.stroke()}
 // body
 c.fillStyle=col;c.beginPath();if(id==='moloch'){rrect(c,-15,-15,26,30,6)}else c.ellipse(-2,0,13,15,0,0,TAU);c.fill();
 c.fillStyle=shade(col,-.2);c.beginPath();c.ellipse(-5,0,8,12,0,0,TAU);c.fill();
 if(id==='moloch'){c.save();c.beginPath();c.rect(4,-15,6,30);c.clip();for(let i=-18;i<18;i+=6){c.fillStyle=col2;c.beginPath();c.moveTo(4,i);c.lineTo(10,i+3);c.lineTo(10,i+6);c.lineTo(4,i+3);c.fill()}c.restore()}
 if(id==='chorist'){c.fillStyle=col2;for(let i=0;i<9;i++){const a=-1.3+i*0.33;c.beginPath();c.arc(4+Math.cos(a)*9,Math.sin(a)*12,3.2,0,TAU);c.fill()}}
 if(id==='springtrap'){c.fillStyle='#1c1808';c.beginPath();c.arc(-6,6,3,0,TAU);c.arc(-2,-8,2.4,0,TAU);c.fill();c.strokeStyle='#b03a2a';c.lineWidth=1;c.beginPath();c.moveTo(-6,6);c.lineTo(-11,10);c.stroke()}
 if(id==='freddy'){c.fillStyle='#111';c.beginPath();c.moveTo(6,-4);c.lineTo(10,0);c.lineTo(6,4);c.closePath();c.fill()}
 if(id==='huntsman'){c.fillStyle='#2f3a28';c.beginPath();c.ellipse(-4,0,10,14,0,0,TAU);c.fill()}
 // arms
 c.fillStyle=shade(col,-.1);c.beginPath();c.arc(7,13,4.5,0,TAU);c.fill();c.beginPath();c.arc(7,-13,4.5,0,TAU);c.fill();
 if(id==='freddy'){c.fillStyle='#151515';c.fillRect(9,11,9,3);c.fillStyle='#999';c.beginPath();c.arc(19,12.5,2.6,0,TAU);c.fill()}
 if(id==='huntsman'){c.strokeStyle='#777';c.lineWidth=1.5;c.beginPath();c.arc(9,-15,4,0,TAU);c.stroke()}
 if(k.swing>0){c.strokeStyle='rgba(255,255,255,.7)';c.lineWidth=3;c.beginPath();c.arc(8,0,26,-0.9+(1-k.swing/0.25)*1.2,-0.2+(1-k.swing/0.25)*1.2);c.stroke()}
 // head
 let ex=9,ey=4;
 if(id==='chorist'){c.fillStyle=shade(col,-.35);c.beginPath();c.ellipse(4,0,11,11,0,0,TAU);c.fill();c.fillStyle=col2;c.beginPath();c.ellipse(7,0,7,8,0,0,TAU);c.fill();c.fillStyle='#141016';c.beginPath();c.moveTo(9,2);c.lineTo(13,4);c.lineTo(11,8);c.lineTo(7,6);c.fill();ex=10;ey=3.5}
 else if(id==='huntsman'){c.strokeStyle='#5a3a22';c.lineWidth=3;c.lineCap='round';c.beginPath();for(const sg of [-1,1]){c.moveTo(2,sg*5);c.lineTo(-6,sg*22);c.moveTo(-2,sg*12);c.lineTo(6,sg*20);c.moveTo(-4,sg*17);c.lineTo(-12,sg*24)}c.stroke();c.lineCap='butt';c.fillStyle=col;c.beginPath();c.ellipse(8,0,11,7,0,0,TAU);c.fill();c.fillStyle=shade(col,-.3);c.beginPath();c.ellipse(16,0,5,5,0,0,TAU);c.fill();c.fillStyle='#3a3a3e';c.fillRect(2,-6,5,4);ex=9}
 else if(id==='announcer'){c.fillStyle='#1a1a1a';c.fillRect(0,-3,6,6);c.fillStyle=col2;c.beginPath();c.moveTo(4,-5);c.lineTo(18,-12);c.lineTo(18,12);c.lineTo(4,5);c.closePath();c.fill();c.fillStyle='#0c0c0c';c.beginPath();c.ellipse(17,0,3,10,0,0,TAU);c.fill();c.strokeStyle=shade(col2,-.4);c.lineWidth=1;c.beginPath();c.moveTo(10,-8);c.lineTo(10,8);c.stroke();ex=15;ey=4}
 else if(id==='midnight'){c.fillStyle=col;c.beginPath();c.arc(6,0,9,0,TAU);c.fill();c.fillStyle='#14101a';c.beginPath();c.arc(4,0,9.4,Math.PI*.55,Math.PI*1.45);c.fill();c.strokeStyle='rgba(0,0,0,.5)';c.lineWidth=1;c.beginPath();c.moveTo(8,-7);c.lineTo(11,-1);c.lineTo(9,3);c.stroke();c.save();c.translate(-6,0);c.rotate(t*3);c.fillStyle='#b8902a';c.fillRect(-1.5,-7,3,14);c.fillRect(-5,-7,10,3);c.fillRect(-5,4,10,3);c.restore()}
 else if(id==='moloch'){c.fillStyle=shade(col,.1);rrect(c,0,-10,18,20,4);c.fill();c.fillStyle='#e8e2d4';c.beginPath();c.ellipse(11,0,6,8,0,0,TAU);c.fill();c.strokeStyle='#222';c.lineWidth=1.4;for(let i=-8;i<=8;i+=4){c.beginPath();c.moveTo(3,i);c.lineTo(18,i);c.stroke()}ex=12}
 else if(id==='springtrap'){c.fillStyle=shade(col,-.15);c.beginPath();c.ellipse(-8,-5,14,4,-.25,0,TAU);c.fill();c.fillStyle=shade(col,-.3);c.beginPath();c.ellipse(-1,5,5,3.4,.3,0,TAU);c.fill();c.strokeStyle='#c8b040';c.lineWidth=1;c.beginPath();c.moveTo(-3,7);c.quadraticCurveTo(-7,12,-4,15);c.moveTo(-2,6);c.quadraticCurveTo(-1,12,-6,14);c.stroke();c.fillStyle=col;c.beginPath();c.arc(6,0,10,0,TAU);c.fill();c.fillStyle='#a8a060';c.beginPath();c.ellipse(13,0,5,6,0,0,TAU);c.fill();c.fillStyle='#1c1808';c.beginPath();c.arc(3,6,2.2,0,TAU);c.fill()}
 else if(id==='freddy'){c.fillStyle=col;c.beginPath();c.arc(-1,-9,4,0,TAU);c.arc(-1,9,4,0,TAU);c.fill();c.beginPath();c.arc(5,0,10,0,TAU);c.fill();c.fillStyle=col2;c.beginPath();c.ellipse(13,0,5,6.5,0,0,TAU);c.fill();c.fillStyle='#111';c.beginPath();c.arc(2,0,5.6,0,TAU);c.fill();c.fillStyle='#2a2a2a';c.beginPath();c.arc(2,0,3.8,0,TAU);c.fill();ex=10;ey=4}
 if(ch.fx==='pumpkin'){drawPumpkinHeadTop(c,6,0,11,t,ch.eye);ex=11;ey=4}
 const eyeA=k.stun>0?.3:1;
 if(id==='huntsman'){glowDot(c,ex,-ey,1.8,ch.eye,eyeA);glowDot(c,ex,ey,1.2,ch.eye,eyeA*0.35)}
 else if(id==='announcer'){glowDot(c,ex,-2.5,1.6,ch.eye,eyeA);glowDot(c,ex,2.5,1.6,ch.eye,eyeA)}
 else if(id==='midnight'){glowDot(c,ex,-ey,1.8,ch.eye,eyeA);glowDot(c,ex,ey,1,ch.eye,eyeA*0.4)}
 else{glowDot(c,ex,-ey,1.8,ch.eye,eyeA);glowDot(c,ex,ey,1.8,ch.eye,eyeA)}
 c.restore();
 skinTopFX(c,k,t);
 if(k.carry){drawCarried(c,k,t)}
 if(k.stun>0){c.fillStyle='#fff';for(let i=0;i<3;i++){const a=t*5+i*TAU/3;star(c,x+Math.cos(a)*14,y-20+Math.sin(a)*4,3.5)}}
}
