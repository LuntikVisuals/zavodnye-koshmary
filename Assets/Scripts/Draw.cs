// World drawing — transliterated 1:1 from the v4.0.1 canvas code (i_render.js / d_draw.js / c_map.js) onto Cv.
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;
namespace WW
{
    public static partial class Dr
    {
        public static Game G;
        public static void drawDoor(Cv c, Door d, float px, float py)
        {

 var col="#6a4026"; var dkc="#3a2214";
 if(d.broken){c.fillCol=dkc;c.save();c.translate(px+16,py+16);c.rotate(0.6f);c.fillRect(-14,-3,20,6);c.rotate(1.2f);c.fillRect(-4,-3,14,5);c.restore();return;}
 var f=d.anim;
 c.save();if(G!=null&&G.t-d.hitT<0.18f){c.translate(rnd(-2,2),rnd(-2,2));}
 if(d.vert){c.translate(px+16,py);c.rotate(-f*PI/2*0.92f);c.fillCol=dkc;c.fillRect(-4,0,8,32);c.fillCol=col;c.fillRect(-3,1,6,30);c.fillCol="#c9a227";c.fillRect(-2,20,4,3);}
 else{c.translate(px,py+16);c.rotate(f*PI/2*0.92f);c.fillCol=dkc;c.fillRect(0,-4,32,8);c.fillCol=col;c.fillRect(1,-3,30,6);c.fillCol="#9cf";c.globalAlpha=0.4f;c.fillRect(10,-2,10,4);c.globalAlpha=1;c.fillCol="#c9a227";c.fillRect(24,-2,3,4);}
 c.restore();
 if(Game.doorBraced(d)){bool sh=G.t-d.hitT<0.4f;c.strokeCol=sh?"rgba(255,120,60,.85)":"rgba(140,220,255,.6)";c.lineWidth=2;c.strokeRect(px+3,py+3,26,26);
  var th=G.breakThreshold(d,G.nearestKillerP(px,py));if(d.push>0.05f){c.fillCol="rgba(0,0,0,.7)";c.fillRect(px,py-8,32,5);c.fillCol="#ff6a3a";c.fillRect(px+1,py-7,30*clamp(d.push/th,0,1),3);}}

        }
        public static void drawGate(Cv c, Gate g, float t)
        {

 int tx=g.def.tiles[0][0],ty=g.def.tiles[0][1];float px=tx*TS,py=ty*TS;
 if(g.anim>0.02f){var og=c.createLinearGradient(px,0,px+TS,0);og.addColorStop(g.side<0?0:1,"#0a1a3a");og.addColorStop(g.side<0?1:0,"#1a2a4a");c.fillCol=og;c.fillRect(px,py,TS,TS*2);c.fillCol="rgba(180,220,255,.5)";for(var i=0;i<4;i++)c.fillRect(px+rnd(0,TS),py+rnd(0,64),1,1);}
 var h=TS*2*(1-g.anim);
 if(h>1){c.fillCol="#3a3a3a";c.fillRect(px,py,TS,h);for(float y=py;y<py+h;y+=8){c.fillCol=((int)((y-py)/8))%2!=0?"#d4a52a":"#1a1a1a";c.fillRect(px+2,y,TS-4,4);}}
 c.fillCol=g.open?"#3f8":G.power?(Mathf.Sin(t*8)>0?"#f33":"#600"):"#300";c.beginPath();c.arc(g.lx,g.ly-20,5,0,TAU);c.fill();
 c.fillCol="#222";c.fillRect(g.lx-6,g.ly-12,12,16);c.fillCol=G.power?"#ddd":"#666";c.save();c.translate(g.lx,g.ly-4);c.rotate(g.open?0.8f:-0.8f+g.prog*1.6f);c.fillRect(-1.5f,-12,3,12);c.fillCol="#e33";c.beginPath();c.arc(0,-12,3,0,TAU);c.fill();c.restore();
 if(G.power&&!g.open&&g.prog>0){progRing(c,g.lx,g.ly-36,g.prog,"#7fff9a");}

        }
        public static void drawGen(Cv c, Gen g, float t, bool near)
        {

 float px=g.tx*TS,py=g.ty*TS;
 c.fillCol="rgba(0,0,0,.45)";c.fillRect(px+3,py+5,28,28);
 c.fillCol=g.done?"#2e4a32":"#4a4436";c.fillRect(px+2,py+2,28,27);
 c.save();c.beginPath();c.rect(px+2,py+22,28,7);c.clip();for(float x=px-6;x<px+32;x+=8){c.fillCol="#d4a52a";c.beginPath();c.moveTo(x,py+29);c.lineTo(x+4,py+29);c.lineTo(x+11,py+22);c.lineTo(x+7,py+22);c.fill();}c.restore();
 c.fillCol="#222";c.fillRect(px+6,py+6,20,12);
 for(var i=0;i<2;i++){bool lit=g.prog>=(i+1)*0.5f-1e-6f;c.fillCol=lit?"#5f5":"#410";c.beginPath();c.arc(px+11+i*10,py+12,3.5f,0,TAU);c.fill();}
 if(g.done){c.fillCol="rgba(120,255,140,"+(0.5f+0.3f*Mathf.Sin(t*4))+")";c.beginPath();c.arc(px+16,py+16,20,0,TAU);c.fill();}
 else if(g.rep>0&&random()<0.3f){c.fillCol="#ffe066";for(var i=0;i<3;i++)c.fillRect(px+16+rnd(-14,14),py+rnd(0,10),2,2);}
 if(near&&!g.done){c.fillCol="rgba(0,0,0,.7)";c.fillRect(px-2,py-10,36,6);c.fillCol="#ffd23a";c.fillRect(px-1,py-9,34*g.prog,4);}

        }
        public static void drawFx(Cv c, float t)
        {

 foreach(var f in G.fx){var a=Mathf.Max(0,1-f.t/1.2f);
  if(f.type=="hit"){c.strokeCol="rgba(255,255,255,"+Mathf.Max(0,1-f.t*2)+")";c.lineWidth=3;c.beginPath();c.arc(f.x,f.y,10+f.t*60,0,TAU);c.stroke();}
  else if(f.type=="puff"){for(var i=0;i<7;i++){var an=i/7*TAU;c.fillCol="rgba(120,110,130,"+a*0.6f+")";c.beginPath();c.arc(f.x+Mathf.Cos(an)*f.t*30,f.y+Mathf.Sin(an)*f.t*30-f.t*10,6+f.t*10,0,TAU);c.fill();}}
  else if(f.type=="ring"){c.strokeCol=hexA(f.col??"#ffffff",a);c.lineWidth=3;c.beginPath();c.arc(f.x,f.y,10+f.t*(f.r!=0?f.r:90),0,TAU);c.stroke();}
  else if(f.type=="spark"||f.type=="dust"){for(var i=0;i<8;i++){var an=i*0.8f+f.x;c.fillCol=f.type=="spark"?"rgba(255,230,100,"+a+")":"rgba(160,150,140,"+a+")";c.fillRect(f.x+Mathf.Cos(an)*f.t*50,f.y+Mathf.Sin(an)*f.t*50,2.5f,2.5f);}}
  else if(f.type=="confetti"){var cols=new[]{"#f4a","#ff4","#4f8","#4cf","#f84"};for(var i=0;i<18;i++){var an=i*0.35f;c.fillCol=cols[i%5];c.globalAlpha=a;c.fillRect(f.x+Mathf.Cos(an)*f.t*70,f.y+Mathf.Sin(an)*f.t*50+f.t*f.t*40,3,3);}c.globalAlpha=1;}
  else if(f.type=="grate"){var a2=Mathf.Max(0,1-f.t/1.5f);c.strokeCol="rgba(216,210,122,"+a2+")";c.lineWidth=2;var j=Mathf.Sin(f.t*60)*2;c.strokeRect(f.x-12+j,f.y-9,24,18);for(var i=0;i<4;i++){c.fillCol="rgba(150,150,140,"+a2*0.7f+")";c.fillRect(f.x+rnd(-14,14),f.y+rnd(-12,12),2,2);}}
  else if(f.type=="splinter"){var a2=Mathf.Max(0,1-f.t/0.9f);for(var i=0;i<10;i++){var an=i*0.63f+f.x*0.1f; var r=f.t*70*(0.6f+(i%3)*0.25f);c.save();c.translate(f.x+Mathf.Cos(an)*r,f.y+Mathf.Sin(an)*r);c.rotate(an+f.t*8);c.fillCol="rgba(120,74,40,"+a2+")";c.fillRect(-4,-1,8,2.5f);c.restore();}}
  else if(f.type=="mud"){var a2=Mathf.Max(0,1-f.t/1.2f);var n=f.small?2:7;for(var i=0;i<n;i++){var an=i*1.3f+f.x*0.07f;var r=f.small?2+f.t*4:6+f.t*24;c.fillCol="rgba(75,53,32,"+a2+")";c.beginPath();c.arc(f.x+Mathf.Cos(an)*r,f.y+Mathf.Sin(an)*r+f.t*f.t*6,f.small?2.2f:3.5f,0,TAU);c.fill();}}
  else if(f.type=="coin"){var a2=Mathf.Max(0,1-f.t/1.2f);c.fillCol="rgba(255,210,74,"+a2+")";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText("+5",f.x,f.y-f.t*24);}
  else if(f.type=="speaker"){c.strokeCol="rgba(255,140,200,"+a+")";c.lineWidth=2;for(var i=0;i<3;i++){c.beginPath();c.arc(f.x,f.y,8+((f.t*40+i*12)%36),0,TAU);c.stroke();}}
 }

        }
        public static void drawItemIcon(Cv c, string type, float x, float y, float s)
        {

 c.save();c.translate(x,y);c.scaleBy(s/20,s/20);
 if(type=="torch"){c.fillCol="#333";c.fillRect(-10,-4,14,8);c.fillCol="#777";c.fillRect(2,-6,8,12);c.fillCol="#ffe27a";c.fillRect(9,-5,3,10);c.fillCol="rgba(255,230,120,.4)";c.beginPath();c.moveTo(12,-5);c.lineTo(20,-10);c.lineTo(20,10);c.lineTo(12,5);c.fill();}
 else if(type=="tool"){c.fillCol="#c0392b";c.fillRect(-12,-4,24,14);c.fillCol="#e74c3c";c.fillRect(-12,-4,24,4);c.strokeCol="#888";c.lineWidth=3;c.beginPath();c.moveTo(-6,-4);c.lineTo(-6,-10);c.lineTo(6,-10);c.lineTo(6,-4);c.stroke();}
 else if(type=="med"){c.fillCol="#eee";c.fillRect(-11,-9,22,18);c.fillCol="#e33";c.fillRect(-3,-7,6,14);c.fillRect(-7,-3,14,6);}
 else if(type=="decoy"){c.fillCol="#4af";c.beginPath();c.moveTo(-8,10);c.lineTo(8,10);c.lineTo(3,-8);c.lineTo(-3,-8);c.fill();c.fillCol="#fd3";c.fillRect(-7,2,14,3);{var cls=new[]{"#f4a","#ff4","#4f8"};for(int i=0;i<3;i++){c.fillCol=cls[i];c.fillRect(-6+i*5,-14-i*2,3,3);}}}
 c.restore();

        }
        public static void drawLocker(Cv c, float px, float py, float shake)
        {

 var x=px+(shake!=0?Mathf.Sin(Time.realtimeSinceStartup*1000/30)*1.5f:0);
 c.fillCol="rgba(0,0,0,.45)";c.fillRect(x+4,py+5,26,28);
 c.fillCol="#3d4c58";c.fillRect(x+3,py+1,26,29);c.fillCol="#55697a";c.fillRect(x+3,py+1,26,4);
 c.strokeCol="#222c33";c.lineWidth=1;c.strokeRect(x+3.5f,py+1.5f,25,28);c.beginPath();c.moveTo(x+16,py+5);c.lineTo(x+16,py+30);c.stroke();
 c.fillCol="#1a2228";for(var k=0;k<3;k++){c.fillRect(x+6,py+9+k*3,7,1.5f);c.fillRect(x+19,py+9+k*3,7,1.5f);}
 c.fillCol="#aab";c.fillRect(x+13,py+18,2,5);c.fillRect(x+17,py+18,2,5);

        }
        public static void star(Cv c, float x, float y, float r)
        {
c.beginPath();for(var i=0;i<10;i++){var a=i/10*TAU-PI/2; var rr=i%2!=0?r*0.45f:r;c.lineTo(x+Mathf.Cos(a)*rr,y+Mathf.Sin(a)*rr);}c.closePath();c.fill();
        }
        public static void glowDot(Cv c, float x, float y, float r, string col, float a = 1)
        {
var g=c.createRadialGradient(x,y,0,x,y,r*3);g.addColorStop(0,col);g.addColorStop(0.3f,col);g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=a;c.fillCol=g;c.beginPath();c.arc(x,y,r*3,0,TAU);c.fill();c.globalAlpha=1;c.fillCol="#fff";c.beginPath();c.arc(x,y,r*0.5f,0,TAU);c.fill();
        }
        public static void aura(Cv c, float x, float y, float r, string col, float t)
        {
c.save();c.globalAlpha=0.6f+0.3f*Mathf.Sin(t*6);c.strokeCol=col;c.lineWidth=2.5f;c.shadowColor=col;c.shadowBlur=10;c.beginPath();c.arc(x,y,r,0,TAU);c.stroke();c.fillCol=hexA(col,0.25f);c.fill();c.restore();
        }
        public static void progRing(Cv c, float x, float y, float f, string col)
        {
c.fillCol="rgba(0,0,0,.6)";c.beginPath();c.arc(x,y,9,0,TAU);c.fill();c.strokeCol=col;c.lineWidth=3;c.beginPath();c.arc(x,y,7,-PI/2,-PI/2+TAU*clamp(f,0,1));c.stroke();
        }
        public static void drawCarried(Cv c, Ent k, float t)
        {
var s=k.carry;c.save();c.translate(k.x,k.y);c.rotate(k.face);c.fillCol=s.ch.col;c.beginPath();c.ellipse(-2,0,6,14,0,0,TAU);c.fill();c.fillCol=s.ch.skin;c.beginPath();c.arc(-2,-13,5,0,TAU);c.fill();c.restore();
        }
        public static void drawSurvTop(Cv c, Surv s, float t) => drawSurvTopBase(c, s, t);
        public static void drawKillTop(Cv c, Killer k, float t) => drawKillTopBase(c, k, t);
        public static void drawSurvTopBase(Cv c, Surv s, float t)
        {

 var ch=s.ch;var x=s.x; var y=s.y;
 if(ch.id=="priest"&&s.state!="downed"&&s.state!="carried"){drawPriestTop(c,s,t);return;}
 if(ch.id=="jason"&&s.state!="downed"&&s.state!="carried"){drawJasonTop(c,s,t,true);if(s.hp<s.maxHp&&s.state=="normal"){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",x,y-16);}return;}
 c.save();c.translate(x,y);
 if(s.state=="downed"||s.state=="carried"){
  c.rotate(s.face);c.fillCol="rgba(0,0,0,.35)";c.beginPath();c.ellipse(0,3,16,9,0,0,TAU);c.fill();
  c.fillCol=ch.col;c.beginPath();c.ellipse(-3,0,12,8,0,0,TAU);c.fill();
  c.fillCol="#222";c.fillRect(-16,-6,6,4);c.fillRect(-16,2,6,4);
  c.fillCol=ch.skin;c.beginPath();c.arc(10,0,6,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(8,0,6,PI/2,PI*1.5f);c.fill();
  c.rotate(-s.face);
  if(s.state=="downed"){c.fillCol="#ffe066";for(var i=0;i<3;i++){var a=t*3+i*TAU/3;star(c,Mathf.Cos(a)*12,-14+Mathf.Sin(a)*4,3);}}
  c.restore();return;
 }
 c.fillCol="rgba(0,0,0,.35)";c.beginPath();c.ellipse(1,4,12,8,0,0,TAU);c.fill();
 c.rotate(s.face);
 var step=s.moving?Mathf.Sin(t*(s.sprint?18:12))*4:0;
 var id=ch.id;
 c.fillCol="#1d1d26";c.beginPath();c.ellipse(step,-5,4,3,0,0,TAU);c.fill();c.beginPath();c.ellipse(-step,5,4,3,0,0,TAU);c.fill();
 if(id=="artem"){c.fillCol="#b8b8b0";c.fillRect(-15,-7,8,14);c.fillCol="#8a8a84";c.fillRect(-15,-7,8,3);}
 if(id=="rosa"){c.strokeCol="#8a6a40";c.lineWidth=2;c.beginPath();c.moveTo(-14,10);c.lineTo(6,-12);c.stroke();c.fillCol="#d8d4c0";for(var i=0;i<5;i++){c.beginPath();c.ellipse(-15+Mathf.Sin(t*6+i)*0.6f,10+i*1.2f-2,3.5f,1.4f,0.7f,0,TAU);c.fill();}}
 if(id=="cassidy"){c.fillCol="#2a1238";c.beginPath();c.moveTo(-2,-11);c.quadraticCurveTo(-16-(s.moving?Mathf.Sin(t*10)*2:0),0,-2,11);c.closePath();c.fill();c.fillCol=ch.col2;c.beginPath();c.arc(-9,-3,0.9f,0,TAU);c.arc(-11,4,0.9f,0,TAU);c.fill();}
 c.fillCol=ch.col;c.beginPath();c.ellipse(-1,0,8,11,0,0,TAU);c.fill();
 c.fillCol=shade(ch.col,-0.25f);c.beginPath();c.ellipse(-3,0,5,9,0,0,TAU);c.fill();
 if(id=="lida"||id=="marina"){c.fillCol=id=="lida"?"#d8d8c0":ch.col2;c.fillRect(-4,-10,2,20);}
 if(id=="pavel"){c.fillCol=ch.col2;c.fillRect(2,4,3,3);}
 // arms + flashlight
 c.fillCol=ch.skin;c.beginPath();c.arc(6,8,2.6f,0,TAU);c.fill();c.beginPath();c.arc(7,-6,2.6f,0,TAU);c.fill();
 c.fillCol="#333";c.fillRect(8,-8,8,4);c.fillCol="#ffe9a0";c.fillRect(15,-8,2,4);
 if(id=="ksenia"){c.fillCol="#151515";c.fillRect(2,7,6,5);c.fillCol="#7aa";c.fillRect(6,8.5f,2,2);}
 // head
 c.fillCol=ch.skin;c.beginPath();c.arc(1,0,6.5f,0,TAU);c.fill();
 c.fillCol=ch.hair;
 if(id=="marina"){c.beginPath();c.arc(-1,0,6.6f,PI*0.55f,PI*1.45f);c.fill();c.beginPath();c.ellipse(-9,0,4,2.4f,0,0,TAU);c.fill();c.fillCol="#222";c.fillRect(-1,-6.5f,2,13);c.fillCol="#ffe9a0";c.fillRect(6,-1.5f,2,3);}
 else if(id=="artem"){c.fillCol="#2a2a2e";c.beginPath();c.arc(0,0,6.9f,0,TAU);c.fill();c.fillRect(3,-4.5f,7,9);c.fillCol="#7a2620";c.fillRect(-3,-1,3,2);}
 else if(id=="lida"){c.beginPath();c.arc(-1,0,6.6f,PI*0.5f,PI*1.5f);c.fill();c.beginPath();c.arc(-7,0,3.4f,0,TAU);c.fill();}
 else if(id=="gleb"){c.fillCol=ch.col2;c.beginPath();c.arc(-1,0,8,PI*0.3f,PI*1.7f);c.fill();c.fillCol=shade(ch.col2,-0.4f);c.beginPath();c.arc(-2,0,5,0,TAU);c.fill();}
 else if(id=="ksenia"){c.beginPath();c.arc(0,0,7.4f,PI*0.42f,PI*1.58f);c.fill();c.beginPath();c.ellipse(-8,0,5,6,0,0,TAU);c.fill();}
 else if(id=="pavel"){c.fillCol="#1a2236";c.beginPath();c.arc(0,0,7,0,TAU);c.fill();c.fillRect(3,-5,6,10);c.fillCol=ch.col2;c.fillRect(1,-1.5f,3,3);}
 else if(id=="rosa"){c.beginPath();c.arc(-1,0,6.8f,PI*0.45f,PI*1.55f);c.fill();c.fillCol="#c8323a";c.beginPath();c.arc(-1,0,6.6f,PI*0.6f,PI*1.4f);c.fill();c.fillRect(-9,-1.5f,3,3);c.fillCol="#fff";c.fillRect(-4,-3,1.4f,1.4f);c.fillRect(-3,2,1.4f,1.4f);}
 else if(id=="cassidy"){c.beginPath();c.ellipse(-4,0,6,7.4f,0,0,TAU);c.fill();c.fillCol="#111";c.beginPath();c.arc(0,0,7.2f,0,TAU);c.fill();c.fillCol="#222";c.beginPath();c.arc(0,0,4.4f,0,TAU);c.fill();c.strokeCol=ch.col2;c.lineWidth=1.2f;c.beginPath();c.arc(0,0,4.6f,0,TAU);c.stroke();}
 c.restore();
 skinTopFX(c,s,t);
 if(s.hp<(s.maxHp!=0?s.maxHp:2)&&s.state=="normal"){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",x,y-16);}

        }
        public static void drawKillTopBase(Cv c, Killer k, float t)
        {

 var ch=k.ch; var x=k.x; var y=k.y;
 if(ch.id=="jasonk"){drawJasonTop(c,k,t,false);return;}
 if(NEWK.Contains(ch.id)){c.save();c.translate(x,y);drawNewKillTop(c,k,t);c.restore();skinTopFX(c,k,t);if(k.carry!=null)drawCarried(c,k,t);if(k.stun>0){c.fillCol="#fff";for(var i=0;i<3;i++){var a=t*5+i*TAU/3;star(c,x+Mathf.Cos(a)*14,y-20+Mathf.Sin(a)*4,3.5f);}}return;}
 c.save();c.translate(x,y);
 c.fillCol="rgba(0,0,0,.45)";c.beginPath();c.ellipse(2,6,19,13,0,0,TAU);c.fill();
 var jit=k.moving?Mathf.Sin(t*20)*0.04f:0;c.rotate(k.face+jit);
 var id=ch.id; var col=ch.col; var col2=ch.col2;
 var step=k.moving?Mathf.Sin(t*9)*4:0;
 c.fillCol=shade(col,-0.4f);c.beginPath();c.ellipse(step,-9,6,4,0,0,TAU);c.fill();c.beginPath();c.ellipse(-step,9,6,4,0,0,TAU);c.fill();
 // behind-body parts
 if(id=="midnight"){c.fillCol=col2;c.beginPath();c.arc(-2,0,17,0,TAU);c.fill();c.strokeCol="#3a3046";c.lineWidth=1;for(var i=0;i<10;i++){var a=i/10*TAU;c.beginPath();c.moveTo(Mathf.Cos(a)*10,Mathf.Sin(a)*10);c.lineTo(Mathf.Cos(a)*17,Mathf.Sin(a)*17);c.stroke();}}
 if(id=="moloch"){c.fillCol="#2e302c";c.fillRect(-16,-17,8,8);c.fillRect(-16,9,8,8);c.fillCol="rgba(40,40,40,.6)";c.beginPath();c.arc(-18,-13,4+Mathf.Sin(t*6),0,TAU);c.arc(-18,13,4+Mathf.Cos(t*6),0,TAU);c.fill();}
 if(id=="announcer"){c.strokeCol="#222";c.lineWidth=2;c.beginPath();c.moveTo(-8,4);c.quadraticCurveTo(-24,10+Mathf.Sin(t*3)*3,-30,4);c.moveTo(-8,-4);c.quadraticCurveTo(-22,-12,-28,-8+Mathf.Cos(t*3)*3);c.stroke();}
 // body
 c.fillCol=col;c.beginPath();if(id=="moloch"){c.rrect(-15,-15,26,30,6);}else c.ellipse(-2,0,13,15,0,0,TAU);c.fill();
 c.fillCol=shade(col,-0.2f);c.beginPath();c.ellipse(-5,0,8,12,0,0,TAU);c.fill();
 if(id=="moloch"){c.save();c.beginPath();c.rect(4,-15,6,30);c.clip();for(var i=-18;i<18;i+=6){c.fillCol=col2;c.beginPath();c.moveTo(4,i);c.lineTo(10,i+3);c.lineTo(10,i+6);c.lineTo(4,i+3);c.fill();}c.restore();}
 if(id=="chorist"){c.fillCol=col2;for(var i=0;i<9;i++){var a=-1.3f+i*0.33f;c.beginPath();c.arc(4+Mathf.Cos(a)*9,Mathf.Sin(a)*12,3.2f,0,TAU);c.fill();}}
 if(id=="springtrap"){c.fillCol="#1c1808";c.beginPath();c.arc(-6,6,3,0,TAU);c.arc(-2,-8,2.4f,0,TAU);c.fill();c.strokeCol="#b03a2a";c.lineWidth=1;c.beginPath();c.moveTo(-6,6);c.lineTo(-11,10);c.stroke();}
 if(id=="freddy"){c.fillCol="#111";c.beginPath();c.moveTo(6,-4);c.lineTo(10,0);c.lineTo(6,4);c.closePath();c.fill();}
 if(id=="huntsman"){c.fillCol="#2f3a28";c.beginPath();c.ellipse(-4,0,10,14,0,0,TAU);c.fill();}
 // arms
 c.fillCol=shade(col,-0.1f);c.beginPath();c.arc(7,13,4.5f,0,TAU);c.fill();c.beginPath();c.arc(7,-13,4.5f,0,TAU);c.fill();
 if(id=="freddy"){c.fillCol="#151515";c.fillRect(9,11,9,3);c.fillCol="#999";c.beginPath();c.arc(19,12.5f,2.6f,0,TAU);c.fill();}
 if(id=="huntsman"){c.strokeCol="#777";c.lineWidth=1.5f;c.beginPath();c.arc(9,-15,4,0,TAU);c.stroke();}
 if(k.swing>0){c.strokeCol="rgba(255,255,255,.7)";c.lineWidth=3;c.beginPath();c.arc(8,0,26,-0.9f+(1-k.swing/0.25f)*1.2f,-0.2f+(1-k.swing/0.25f)*1.2f);c.stroke();}
 // head
 float ex=9,ey=4;
 if(id=="chorist"){c.fillCol=shade(col,-0.35f);c.beginPath();c.ellipse(4,0,11,11,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(7,0,7,8,0,0,TAU);c.fill();c.fillCol="#141016";c.beginPath();c.moveTo(9,2);c.lineTo(13,4);c.lineTo(11,8);c.lineTo(7,6);c.fill();ex=10;ey=3.5f;}
 else if(id=="huntsman"){c.strokeCol="#5a3a22";c.lineWidth=3;c.lineCap="round";c.beginPath();foreach(var sg in new[]{-1,1}){c.moveTo(2,sg*5);c.lineTo(-6,sg*22);c.moveTo(-2,sg*12);c.lineTo(6,sg*20);c.moveTo(-4,sg*17);c.lineTo(-12,sg*24);}c.stroke();c.lineCap="butt";c.fillCol=col;c.beginPath();c.ellipse(8,0,11,7,0,0,TAU);c.fill();c.fillCol=shade(col,-0.3f);c.beginPath();c.ellipse(16,0,5,5,0,0,TAU);c.fill();c.fillCol="#3a3a3e";c.fillRect(2,-6,5,4);ex=9;}
 else if(id=="announcer"){c.fillCol="#1a1a1a";c.fillRect(0,-3,6,6);c.fillCol=col2;c.beginPath();c.moveTo(4,-5);c.lineTo(18,-12);c.lineTo(18,12);c.lineTo(4,5);c.closePath();c.fill();c.fillCol="#0c0c0c";c.beginPath();c.ellipse(17,0,3,10,0,0,TAU);c.fill();c.strokeCol=shade(col2,-0.4f);c.lineWidth=1;c.beginPath();c.moveTo(10,-8);c.lineTo(10,8);c.stroke();ex=15;ey=4;}
 else if(id=="midnight"){c.fillCol=col;c.beginPath();c.arc(6,0,9,0,TAU);c.fill();c.fillCol="#14101a";c.beginPath();c.arc(4,0,9.4f,PI*0.55f,PI*1.45f);c.fill();c.strokeCol="rgba(0,0,0,.5)";c.lineWidth=1;c.beginPath();c.moveTo(8,-7);c.lineTo(11,-1);c.lineTo(9,3);c.stroke();c.save();c.translate(-6,0);c.rotate(t*3);c.fillCol="#b8902a";c.fillRect(-1.5f,-7,3,14);c.fillRect(-5,-7,10,3);c.fillRect(-5,4,10,3);c.restore();}
 else if(id=="moloch"){c.fillCol=shade(col,0.1f);c.beginPath();c.rrect(0,-10,18,20,4);c.fill();c.fillCol="#e8e2d4";c.beginPath();c.ellipse(11,0,6,8,0,0,TAU);c.fill();c.strokeCol="#222";c.lineWidth=1.4f;for(var i=-8;i<=8;i+=4){c.beginPath();c.moveTo(3,i);c.lineTo(18,i);c.stroke();}ex=12;}
 else if(id=="springtrap"){c.fillCol=shade(col,-0.15f);c.beginPath();c.ellipse(-8,-5,14,4,-0.25f,0,TAU);c.fill();c.fillCol=shade(col,-0.3f);c.beginPath();c.ellipse(-1,5,5,3.4f,0.3f,0,TAU);c.fill();c.strokeCol="#c8b040";c.lineWidth=1;c.beginPath();c.moveTo(-3,7);c.quadraticCurveTo(-7,12,-4,15);c.moveTo(-2,6);c.quadraticCurveTo(-1,12,-6,14);c.stroke();c.fillCol=col;c.beginPath();c.arc(6,0,10,0,TAU);c.fill();c.fillCol="#a8a060";c.beginPath();c.ellipse(13,0,5,6,0,0,TAU);c.fill();c.fillCol="#1c1808";c.beginPath();c.arc(3,6,2.2f,0,TAU);c.fill();}
 else if(id=="freddy"){c.fillCol=col;c.beginPath();c.arc(-1,-9,4,0,TAU);c.arc(-1,9,4,0,TAU);c.fill();c.beginPath();c.arc(5,0,10,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(13,0,5,6.5f,0,0,TAU);c.fill();c.fillCol="#111";c.beginPath();c.arc(2,0,5.6f,0,TAU);c.fill();c.fillCol="#2a2a2a";c.beginPath();c.arc(2,0,3.8f,0,TAU);c.fill();ex=10;ey=4;}
 if(ch.fx=="pumpkin"){drawPumpkinHeadTop(c,6,0,11,t,ch.eye);ex=11;ey=4;}
 var eyeA=k.stun>0?0.3f:1;
 if(id=="huntsman"){glowDot(c,ex,-ey,1.8f,ch.eye,eyeA);glowDot(c,ex,ey,1.2f,ch.eye,eyeA*0.35f);}
 else if(id=="announcer"){glowDot(c,ex,-2.5f,1.6f,ch.eye,eyeA);glowDot(c,ex,2.5f,1.6f,ch.eye,eyeA);}
 else if(id=="midnight"){glowDot(c,ex,-ey,1.8f,ch.eye,eyeA);glowDot(c,ex,ey,1,ch.eye,eyeA*0.4f);}
 else{glowDot(c,ex,-ey,1.8f,ch.eye,eyeA);glowDot(c,ex,ey,1.8f,ch.eye,eyeA);}
 c.restore();
 skinTopFX(c,k,t);
 if(k.carry!=null){drawCarried(c,k,t);}
 if(k.stun>0){c.fillCol="#fff";for(var i=0;i<3;i++){var a=t*5+i*TAU/3;star(c,x+Mathf.Cos(a)*14,y-20+Mathf.Sin(a)*4,3.5f);}}

        }
    }
}
