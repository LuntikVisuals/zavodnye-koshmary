// AUTO-TRANSLATED from the v4.0.1 JS by tools/tx/tx.js (spec all.json). Do not hand-edit: fix via the spec "rep" list or the transpiler.
#pragma warning disable CS0162,CS0219,CS0168,CS0649,CS0414
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;
using static WW.TX;
using static WW.DB;
using static WW.Dr;
namespace WW
{
    public static partial class W
    {
        // [z1_v35michael.js]
        public static O_MM MM=new O_MM{STALK_SPD=0.8f,FILL=11,FILL_EXTRA=0.5f,FILL_MAXMUL=2,EVIL_T=15,EVIL_SPD=1.15f,EVIL_ATK=0.6f,STUN=0.5f,TR_STALK=0.45f,CONE=0.62f,RANGE=340,BOT_UNSTALK=150,BOT_EVIL_D=420};
        // [z1_v35michael.js]
        public static bool isMike(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "michael")));
        }
        // [z1_v35michael.js]
        public static void mmInit(Killer k)
        {
if(jt(k.mmInit)){return;}
k.mmInit=true;
k.evil=0;
k.stalk=false;
k.evilT=0;
k.mmFull=false;
        }
        // [z1_v35michael.js]
        public static float kTerrorMul__0(Killer k)
        {
return (((jt(isMike(k)) && jt(k.stalk)) && !(k.evilT > 0)) ? MM.TR_STALK : 1);
        }
        // [z1_v35michael.js]
        public static bool mmInCone(Killer k, Surv s)
        {
if(((s.state != "normal" || s.invis > 0) || jt(s.hide))){return false;}
var d=dist(k,s);
if(d > MM.RANGE * (jor(k.ch.vis,1))){return false;}
if((d > 40 && Mathf.Abs(angDiff(k.face,Mathf.Atan2(s.y - k.y,s.x - k.x))) > MM.CONE)){return false;}
return los(k.x,k.y,s.x,s.y);
        }
        // [z1_v35michael.js]
        public static bool mmStalk(Killer k)
        {
mmInit(k);
if(jt(k.carry)){if(k == G.you){toast("Сначала отнеси пойманного",900);}return false;}
if(k.evilT > 0){if(k == G.you){toast("Зло уже в тебе",900);}return false;}
k.stalk=!jt(k.stalk);
if(jt(k.stalk)){AU.noise(0.9f,0.1f * Mathf.Max(0.3f,vAt(k.x,k.y,400)),new JO{{"f",380},{"q",0.8f},{"attack",0.2f}});if(k == G.you){toast("Слежка: держи выживших в конусе зрения",1200);}}else {if(k == G.you){toast("Слежка выключена",700);}}
return true;
        }
        // [z1_v35michael.js]
        public static bool mmEvil(Killer k)
        {
mmInit(k);
if(k.evilT > 0){return false;}
if(k.evil < 100){if(k == G.you){toast("Шкала Зла: " + Mathf.Floor(k.evil) + "% — следи за выжившими",1200);}return false;}
k.evilT=MM.EVIL_T;
k.evil=0;
k.stalk=false;
k.mmFull=false;
if(jt(G.mmStats)){G.mmStats.evil++;}
AU.tone(62,1.1f,"sawtooth",0.2f * Mathf.Max(0.35f,vAt(k.x,k.y,800)),new JO{{"slide",44},{"lp",500}});
AU.noise(0.5f,0.25f * Mathf.Max(0.3f,vAt(k.x,k.y,600)),new JO{{"f",5200},{"slide",2400},{"q",4}});
G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#c81a24",r=48});
if(k == G.you){toast("Зло во плоти: 15 с — быстрее, удары роняют сразу",1600);G.flash=Mathf.Max(jor(G.flash,0),0.2f);}else {if(((G.role == 's' && jt(listener())) && dist(listener(),k) < 650)){msg("По спине пробежал холод…","#ff8a8a");}}
return true;
        }
        // [z1_v35michael.js] patch 2
        public static float v31Power__2(float k)
        {
if(jt(isMike(k))){return mmStalk(k);}
return v31Power__1(k);
        }
        // [z1_v35michael.js] patch 2
        public static bool killerPower2__2(Killer k)
        {
if(!jt(isMike(k))){return killerPower2__1(k);}
if((((((k.powCd2 > 0 || k.stun > 0) || k.channel > 0) || k.count > 0) || jt(k.search)) || jt(k.gone))){return false;}
var ok=mmEvil(k);
if(jt(ok)){k.powCd2=k.ch.pow2.cd;}
return ok;
        }
        // [z1_v35michael.js] patch 3
        public static float killerSpeed__3(Killer k)
        {
var v=killerSpeed__2(k);
if(((!jt(isMike(k)) || v <= 0) || k.lunge > 0)){return v;}
return v * ((jt(k.stalk) ? MM.STALK_SPD : 1)) * ((k.evilT > 0 ? MM.EVIL_SPD : 1));
        }
        // [z1_v35michael.js] patch 1
        public static float killerAttack__1(Killer k)
        {
if(!jt(isMike(k))){return killerAttack__0(k);}
var st=k.stalk;
if((k.atkCd <= 0 && k.stun <= 0)){k.stalk=false;}
var r=killerAttack__0(k);
if(!jt(r)){k.stalk=st;}else {if(k.evilT > 0){k.atkCd*=MM.EVIL_ATK;k.wipe*=MM.EVIL_ATK;}}
return r;
        }
        // [z1_v35michael.js] patch 2
        public static float killerLunge__2(Killer k)
        {
var r=killerLunge__1(k);
if((jt(r) && jt(isMike(k)))){k.stalk=false;}
return r;
        }
        // [z1_v35michael.js] patch 1
        public static void pickUp__1(Killer k, float s)
        {
pickUp__0(k,s);
if((jt(isMike(k)) && jt(k.carry))){k.stalk=false;}
        }
        // [z1_v35michael.js] patch 3
        public static float hurtSurv__3(Surv s, Killer k, string kind)
        {
if((((!jt(isMike(k)) || !(k.evilT > 0)) || s.state != "normal") || s.inv > 0)){return hurtSurv__2(s,k,kind);}
var hp0=s.hp;
var two=false;
if(s.hp > 1){s.hp=1;two=true;}
var r=hurtSurv__2(s,k,kind);
if(!jt(r)){s.hp=hp0;return r;}
if(jt(two)){if(jt(G.mmStats)){G.mmStats.dbl++;}if((G.role == 'k' || s == G.you)){msg("Зло во плоти: " + s.ch.name + " " + gw(s,"упал","упала") + " с одного удара","#ff6a6a");}}
return r;
        }
        // [z1_v35michael.js] patch 2
        public static void stunKiller__2(Killer k, float t, float by)
        {
if(((jt(isMike(k)) && k.stun <= 0) && !jt(k.gone))){t*=MM.STUN;if(jt(G.mmStats)){G.mmStats.stuns++;}}
{stunKiller__1(k,t,by);return;}
        }
        // [z1_v35michael.js]
        public static bool botMike(Killer k, float dt)
        {
mmInit(k);
var ai=k.ai;
if((k.stun > 0 || k.channel > 0)){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
var d=(jt(t) ? dist(k,t) : 1e9f);
if((((k.evil >= 100 && k.evilT <= 0) && !jt(k.carry)) && ((jt(t) && d < MM.BOT_EVIL_D) || (ai.state == "hunt" && random() < dt * 0.3f)))){if(jt(killerPower2(k))){return false;}}
var want=jand(((((!jt(k.carry) && k.evilT <= 0) && k.evil < 100) && !(!jt(t))) && d > MM.BOT_UNSTALK),killerSees(k,t));
if((want != !(!jt(k.stalk)) && k.powCd <= 0)){killerPower(k);}
return false;
        }
        // [z1_v35michael.js] patch 2
        public static void botKillerV31__2(float k, float dt)
        {
if(jt(isMike(k))){botMike(k,dt);}
{botKillerV31__1(k,dt);return;}
        }
        // [z1_v35michael.js]
        public static void v35Update(float dt)
        {
foreach(var k in G.killers){if((!jt(isMike(k)) || jt(k.gone))){continue;}mmInit(k);if(k.evilT > 0){k.evilT=Mathf.Max(0,k.evilT - dt);if(jt(G.mmStats)){G.mmStats.evilT+=dt;}if(k.evilT <= 0){if(k == G.you){toast("Зло отступило. Шкала обнулилась",1000);}}continue;}if(((jt(k.stalk) && k.stun <= 0) && !jt(k.carry))){float n=0;foreach(var s in G.surv){if(jt(mmInCone(k,s))){n++;}}if(n > 0){k.evil=Mathf.Min(100,k.evil + dt * MM.FILL * Mathf.Min(MM.FILL_MAXMUL,1 + (n - 1) * MM.FILL_EXTRA));if(jt(G.mmStats)){G.mmStats.stalkT+=dt;}}}if((k.evil >= 100 && !jt(k.mmFull))){k.mmFull=true;if(k == G.you){toast("Шкала Зла полна — жми «Зло во плоти»",1600);AU.tone(90,0.6f,"sine",0.15f,new JO{{"slide",60}});}}}
        }
        // [z1_v35michael.js] patch 2
        public static void v33Update__2(float dt)
        {
v33Update__1(dt);
v35Update(dt);
        }
        // [z1_v35michael.js] patch 2
        public static float addKillerEnt__2(string id, float bot, float sk, float sp)
        {
var k=addKillerEnt__1(id,bot,sk,sp);
if(jt(isMike(k))){mmInit(k);G.mmStats=new O_mmStats{evil=0,dbl=0,stuns=0,evilT=0,stalkT=0};}
return k;
        }
        // [z1_v35michael.js]
        public static void drawMikeTop(Cv c, Killer k, float t)
        {
var ch=k.ch;var col=ch.col;var mask=jor(ch.col2,"#e9e6dc");
mmInit(k);
if(k.evilT > 0){c.strokeCol="rgba(200,20,30," + jfixed(0.35f + 0.25f * Mathf.Sin(t * 6),2) + ")";c.lineWidth=2.5f;c.beginPath();c.arc(0,0,22,0,TAU);c.stroke();}
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,18,12,0,0,TAU);
c.fill();
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 14) * 0.03f : 0)));
var step=(jt(k.moving) ? Mathf.Sin(t * ((jt(k.stalk) ? 5 : 7))) * 4 : 0);
c.fillCol="#15171a";
c.beginPath();
c.ellipse(step,-7,6,4,0,0,TAU);
c.fill();
c.beginPath();
c.ellipse(-step,7,6,4,0,0,TAU);
c.fill();
c.fillCol=col;
c.beginPath();
c.ellipse(-2,0,11.5f,15,0,0,TAU);
c.fill();
c.fillCol=shadeS(col,-0.3f);
c.beginPath();
c.ellipse(-5,0,6.5f,11,0,0,TAU);
c.fill();
c.strokeCol=shadeS(col,0.25f);
c.lineWidth=1;
c.beginPath();
c.moveTo(4,-1);
c.lineTo(-10,-1);
c.stroke();
c.fillCol=shadeS(col,-0.1f);
c.beginPath();
c.arc(5,-12.5f,4.3f,0,TAU);
c.fill();
var sw=(k.swing > 0 ? 1 - (float)k.swing / 0.25f : 0);
c.save();
c.translate(5,12.5f);
c.rotate(-0.35f + sw * 1.3f);
c.fillCol=shadeS(col,-0.1f);
c.beginPath();
c.arc(0,0,4.3f,0,TAU);
c.fill();
c.fillCol="#d8b8a0";
c.beginPath();
c.arc(5,0,2.6f,0,TAU);
c.fill();
c.fillCol="#3a2418";
c.fillRect(4,-1.6f,6,3.2f);
c.fillCol="#c8ccd2";
c.beginPath();
c.moveTo(10,-1.8f);
c.lineTo(24,-0.6f);
c.lineTo(10,1.8f);
c.closePath();
c.fill();
c.fillCol="rgba(255,255,255,.6)";
c.fillRect(11,-1.3f,10,0.7f);
c.restore();
if(k.swing > 0){c.strokeCol="rgba(255,255,255,.65)";c.lineWidth=2.5f;c.beginPath();c.arc(6,0,28,-0.6f + sw * 1.2f,0.1f + sw * 1.2f);c.stroke();}
c.fillCol="#2e241c";
c.beginPath();
c.arc(2,0,9.6f,0,TAU);
c.fill();
c.fillCol=mask;
c.beginPath();
c.ellipse(6.5f,0,6.2f,8,0,0,TAU);
c.fill();
c.fillCol="#3a2c22";
c.beginPath();
c.ellipse(1,0,4,8.6f,0,PI * 0.5f,PI * 1.5f);
c.fill();
c.fillCol="#0b0a0c";
c.beginPath();
c.ellipse(9.6f,-3,1.3f,1.8f,0,0,TAU);
c.ellipse(9.6f,3,1.3f,1.8f,0,0,TAU);
c.fill();
if(jt(k.stalk)){c.globalAlpha=0.5f + 0.3f * Mathf.Sin(t * 3);glowDot(c,9.8f,-3,0.9f,"#dfe4ee",0.7f);glowDot(c,9.8f,3,0.9f,"#dfe4ee",0.7f);c.globalAlpha=1;}
        }
        // [z1_v35michael.js] patch 2
        public static void drawNewKillTop__2(Cv c, Killer k, float t)
        {
if(k.ch.id == "michael"){drawMikeTop(c,k,t);return;}
drawNewKillTop__1(c,k,t);
        }
        // [z1_v35michael.js]
        public static void drawMikeFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var col=jor(ch.col,"#2a3038");var mask=jor(ch.col2,"#e9e6dc");
c.fillCol=shadeS(col,-0.1f);
c.beginPath();
c.moveTo(-106,114);
c.quadraticCurveTo(-98,64,-40,54);
c.lineTo(40,54);
c.quadraticCurveTo(98,64,106,114);
c.closePath();
c.fill();
c.fillCol=shadeS(col,-0.35f);
c.beginPath();
c.moveTo(-40,54);
c.lineTo(-8,58);
c.lineTo(-24,84);
c.closePath();
c.moveTo(40,54);
c.lineTo(8,58);
c.lineTo(24,84);
c.closePath();
c.fill();
c.strokeCol=shadeS(col,0.2f);
c.lineWidth=2;
c.beginPath();
c.moveTo(0,60);
c.lineTo(0,114);
c.stroke();
c.fillCol="#8a8e94";
c.fillRect(-2.5f,74,5,7);
c.strokeCol=shadeS(col,-0.45f);
c.lineWidth=2;
c.beginPath();
c.moveTo(-74,80);
c.lineTo(-58,112);
c.moveTo(74,80);
c.lineTo(58,112);
c.stroke();
c.save();
c.translate(78,70);
c.rotate(-0.18f);
c.fillCol="#d4b49a";
c.beginPath();
c.ellipse(0,8,9,12,0,0,TAU);
c.fill();
c.fillCol="#2e1c12";
c.fillRect(-5,-30,10,34);
c.fillCol="#8a8e94";
c.fillRect(-2,-26,1.8f,2);
c.fillRect(-2,-12,1.8f,2);
var bg=c.createLinearGradient(-8,0,10,0);
bg.addColorStop(0,"#7a8088");
bg.addColorStop(0.5f,"#e2e6ea");
bg.addColorStop(1,"#8a9098");
c.fillCol=bg;
c.beginPath();
c.moveTo(-6,-30);
c.lineTo(-7,-104);
c.quadraticCurveTo(0,-118,8,-108);
c.lineTo(6,-30);
c.closePath();
c.fill();
c.fillCol="rgba(255,255,255,.5)";
c.fillRect(-5,-100,2,66);
c.restore();
c.fillCol="#b8a898";
c.fillRect(-14,30,28,26);
c.fillCol="rgba(0,0,0,.35)";
c.fillRect(-14,30,28,8);
c.fillCol="#2a2018";
c.beginPath();
c.ellipse(0,-30,60,66,0,0,TAU);
c.fill();
var mg=c.createRadialGradient(-12,-34,8,0,-12,78);
mg.addColorStop(0,shadeS(mask,0.08f));
mg.addColorStop(0.65f,mask);
mg.addColorStop(1,shadeS(mask,-0.35f));
c.fillCol=mg;
c.beginPath();
c.moveTo(0,-84);
c.bezierCurveTo(40,-84,52,-50,50,-14);
c.bezierCurveTo(48,22,30,48,0,50);
c.bezierCurveTo(-30,48,-48,22,-50,-14);
c.bezierCurveTo(-52,-50,-40,-84,0,-84);
c.fill();
c.fillCol="#2e2219";
c.beginPath();
c.moveTo(-56,-24);
c.quadraticCurveTo(-60,-86,0,-94);
c.quadraticCurveTo(60,-86,56,-24);
c.quadraticCurveTo(48,-52,30,-58);
c.lineTo(20,-50);
c.lineTo(10,-60);
c.lineTo(-4,-52);
c.lineTo(-16,-62);
c.lineTo(-28,-54);
c.quadraticCurveTo(-48,-50,-56,-24);
c.fill();
c.strokeCol="#1a140e";
c.lineWidth=2;
for(int i=-4;i <= 4;i++){c.beginPath();c.moveTo(i * 11,-90);c.quadraticCurveTo(i * 13,-74,i * 12 + 3,-58);c.stroke();}
c.fillCol="#2e2219";
c.beginPath();
c.moveTo(-50,-30);
c.quadraticCurveTo(-60,4,-52,30);
c.lineTo(-46,-10);
c.closePath();
c.moveTo(50,-30);
c.quadraticCurveTo(60,4,52,30);
c.lineTo(46,-10);
c.closePath();
c.fill();
c.fillCol="rgba(60,56,50,.18)";
c.beginPath();
c.ellipse(-18,-28,16,5,0.1f,0,TAU);
c.ellipse(18,-28,16,5,-0.1f,0,TAU);
c.fill();
c.fillCol="#08070a";
c.beginPath();
c.ellipse(-18,-18,11,6.5f,0.12f,0,TAU);
c.ellipse(18,-18,11,6.5f,-0.12f,0,TAU);
c.fill();
var ga=(float.IsNaN(GA) ? 1 : GA);
c.globalAlpha=0.55f * ga;
glowDot(c,-17,-18,1.8f,jor(ch.eye,"#d8dce4"),0.8f);
glowDot(c,17,-18,1.8f,jor(ch.eye,"#d8dce4"),0.8f);
c.globalAlpha=1;
c.strokeCol="rgba(70,64,56,.45)";
c.lineWidth=2;
c.beginPath();
c.moveTo(-2,-14);
c.quadraticCurveTo(-5,4,-6,10);
c.quadraticCurveTo(0,14,6,10);
c.stroke();
c.strokeCol="rgba(60,50,46,.75)";
c.lineWidth=2.2f;
c.beginPath();
c.moveTo(-15,26 + jaw * 2);
c.quadraticCurveTo(0,28 + jaw * 3,15,26 + jaw * 2);
c.stroke();
c.strokeCol="rgba(60,56,50,.2)";
c.lineWidth=1.5f;
c.beginPath();
c.moveTo(-34,8);
c.quadraticCurveTo(-30,24,-22,32);
c.moveTo(34,8);
c.quadraticCurveTo(30,24,22,32);
c.stroke();
c.restore();
        }
        // [z1_v35michael.js] patch 2
        public static void drawNewAnimFace__2(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "michael"){drawMikeFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.michael));return;}
drawNewAnimFace__1(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [z1_v35michael.js] patch 1
        public static void portrait__1(Cv cv, string side, string id, float opt)
        {
portrait__0(cv,side,id,opt);
if(((id != "michael" || side != "k") || (jt(opt) && jt(opt.noTag)))){return;}
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.fillCol="rgba(0,0,0,.6)";
c.fillRect(0,h - h * 0.13f,w,h * 0.13f);
c.fillCol="#e8c070";
c.font="bold " + jround(h * 0.075f) + "px sans-serif";
c.textAlign="center";
c.textBaseline="middle";
c.fillText("Halloween · фан-трибьют",w / 2f,h - h * 0.065f);
c.textBaseline="alphabetic";
        }
        // [z1_v35michael.js] patch 2
        public static void setupButtons__2(float role)
        {
var ch=((jt(G) && jt(G.you)) ? G.you.ch : null);
if(((role == "k" && jt(ch)) && ch.id == "michael")){var keep=BTN_ROLE.k;BTN_ROLE.k=BTN_ROLE.km;try{setupButtons__1(role);}finally{BTN_ROLE.k=keep;}return;}
setupButtons__1(role);
        }
        // [z1_v35michael.js] patch 2
        public static void updateButtons__2()
        {
updateButtons__1();
if((!jt(G) || G.role != 'k')){return;}
var Y=G.you;
if(!jt(isMike(Y))){return;}
mmInit(Y);
void set(string id,string label,float cd,float off,float hot){var el=S_(id);var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));}
set("b3",(Y.evilT > 0 ? "Слежка" : (jt(Y.stalk) ? "Слежка ✓" : "Слежка")),(float)Y.powCd / Y.ch.pow.cd,(Y.evilT > 0 || !(!jt(Y.carry))),Y.stalk);
set("b5",(Y.evilT > 0 ? "Зло " + Mathf.Ceil(Y.evilT) + " с" : "Зло " + Mathf.Floor(Y.evil) + "%"),(Y.evilT > 0 ? 0 : 1 - Y.evil / 100f),(Y.evil < 100 && !(Y.evilT > 0)),Y.evil >= 100);
        }
        // [z1_v35michael.js] patch 2
        public static float v31KillerStatus__2(float Y)
        {
if(!jt(isMike(Y))){return v31KillerStatus__1(Y);}
mmInit(Y);
if(Y.evilT > 0){return "ЗЛО ВО ПЛОТИ: " + Mathf.Ceil(Y.evilT) + " с — удары роняют сразу";}
return ((jt(Y.stalk) ? "Слежка: держи выживших в конусе" : "Слежка выключена")) + " · Зло " + Mathf.Floor(Y.evil) + "%" + ((Y.evil >= 100 ? " — жми «Зло»!" : ""));
        }
        // [z1_v35michael.js]
        public static void drawV35HUD(float V)
        {
var Y=G.you;
if(!((Y.kind == 'k' && jt(isMike(Y))))){return;}
mmInit(Y);
var c=ctx;
c.textBaseline="middle";
float w=150;var x0=W / 2f - w / 2f;var y0=H - 50;
c.fillCol="rgba(0,0,0,.6)";
c.fillRect(x0 - 2,y0 - 2,w + 4,10);
var f=(Y.evilT > 0 ? (float)Y.evilT / MM.EVIL_T : Y.evil / 100f);
var gr=c.createLinearGradient(x0,0,x0 + w,0);
gr.addColorStop(0,"#3a3e48");
gr.addColorStop(1,((Y.evilT > 0 || Y.evil >= 100) ? "#ff2a34" : "#d8dce4"));
c.fillCol=gr;
c.fillRect(x0,y0,w * f,6);
c.font="bold 10px sans-serif";
c.textAlign="center";
c.fillCol=(Y.evilT > 0 ? "#ff6a6a" : (Y.evil >= 100 ? "#ffb0b0" : "#dcdce4"));
c.fillText((Y.evilT > 0 ? "Зло во плоти · " + Mathf.Ceil(Y.evilT) + " с" : "Зло " + Mathf.Floor(Y.evil) + "%" + ((jt(Y.stalk) ? " · слежка" : ""))),W / 2f,y0 - 9);
if((jt(Y.stalk) && Y.evilT <= 0)){var vg=c.createRadialGradient(W / 2f,H / 2f,H * 0.42f,W / 2f,H / 2f,Mathf.Max(W,H) * 0.7f);vg.addColorStop(0,"rgba(0,0,0,0)");vg.addColorStop(1,"rgba(0,0,0,.35)");c.fillCol=vg;c.fillRect(0,0,W,H);}
if(Y.evilT > 0){var vg=c.createRadialGradient(W / 2f,H / 2f,H * 0.4f,W / 2f,H / 2f,Mathf.Max(W,H) * 0.7f);vg.addColorStop(0,"rgba(0,0,0,0)");vg.addColorStop(1,"rgba(150,0,10,.28)");c.fillCol=vg;c.fillRect(0,0,W,H);}
c.textBaseline="alphabetic";
        }
        // [z1_v35michael.js] patch 2
        public static void drawV32HUD__2(float V)
        {
drawV32HUD__1(V);
drawV35HUD(V);
        }
        // [z1_v35michael.js]
        public static void drawJMiniMask(Cv c, float r, float t)
        {
c.save();
var a=r * 0.5f;var b=r * 0.66f;
c.beginPath();
c.ellipse(0,0,a,b,0,0,TAU);
c.save();
c.clip();
c.fillCol="#8a6a42";
c.fillRect(-a,-b,a,b * 2);
c.fillCol="#c8b28a";
c.fillRect(0,-b,a,b * 2);
c.strokeCol="rgba(60,40,20,.5)";
c.lineWidth=Mathf.Max(0.6f,r * 0.025f);
for(var y=-b;y < b;y+=r * 0.08f){c.beginPath();c.moveTo(-a,y);c.lineTo(0,y);c.stroke();}
c.fillCol="rgba(110,70,40,.55)";
for(var y=-b + r * 0.06f;y < b;y+=r * 0.16f){for(var x=r * 0.06f;x < a;x+=r * 0.16f){c.beginPath();c.arc(x,y,r * 0.025f,0,TAU);c.fill();}}
c.fillCol="#2a8a3a";
c.fillRect(a * 0.52f,-b * 0.15f,a * 0.5f,b * 1.3f);
c.fillCol="#b8202a";
c.fillRect(a * 0.66f,-b * 0.15f,a * 0.2f,b * 1.3f);
c.restore();
c.strokeCol="rgba(30,20,10,.7)";
c.lineWidth=r * 0.05f;
c.beginPath();
c.ellipse(0,0,a,b,0,0,TAU);
c.stroke();
c.beginPath();
c.moveTo(0,-b);
c.lineTo(0,b);
c.stroke();
c.fillCol="#060404";
foreach(var sd in new float[]{-1,1}){c.beginPath();c.moveTo(sd * a * 0.72f,-b * 0.38f);c.quadraticCurveTo(sd * a * 0.4f,-b * 0.12f,sd * a * 0.1f,-b * 0.22f);c.quadraticCurveTo(sd * a * 0.4f,-b * 0.26f,sd * a * 0.72f,-b * 0.38f);c.fill();}
glowDot(c,-a * 0.38f,-b * 0.25f,r * 0.03f,"#ffd890",0.8f);
glowDot(c,a * 0.38f,-b * 0.25f,r * 0.03f,"#ffd890",0.8f);
c.strokeCol="#a8acb2";
c.lineWidth=r * 0.05f;
c.beginPath();
c.arc(0,b * 0.36f,r * 0.09f,PI,TAU);
c.stroke();
c.fillCol="#b88a2a";
rrect(c,-r * 0.13f,b * 0.36f,r * 0.26f,r * 0.22f,r * 0.04f);
c.fill();
c.fillCol="#1a1006";
c.fillRect(-r * 0.015f,b * 0.36f + r * 0.06f,r * 0.03f,r * 0.09f);
c.restore();
        }
        // [z1_v35michael.js] patch 2
        public static void badgeIcon__2(Cv c, string ic, float r, string col, float t)
        {
if(ic == "jmask"){drawJMiniMask(c,r * 1.2f,jor(t,0));return;}
badgeIcon__1(c,ic,r,col,t);
        }
        // [z1_v35michael.js] patch 1
        public static void renderColl__1()
        {
renderColl__0();
if(collSide != "k"){return;}
var own=S.unl.k.Contains("michael");
if(jt(own)){return;}
var list=KILLERS.WhereL((c)=>chVisible(c.id));
var i=list.findIndex((x)=>x.id == "michael");
var card=((S_("collGrid")).children)[i];
if(jt(card)){var l=card.querySelector(".lock");if(jt(l)){l.textContent="🎭 подарок";}}
var b=S_("detBuy");
if((jt(b) && collSel == "michael")){b.outerHTML="<button class=\"btn alt small dis\">Подарок. Где-то в главном меню…</button>";}
        }
        // [z1_v35michael.js] patch 1
        public static float shopPool__1()
        {
return shopPool__0().WhereL((o)=>!(((jt(o.sk) && jt(SKINS[o.sk])) && SKINS[o.sk].ch == "michael")));
        }
        // [z1_v35michael.js] patch 2
        public static void renderColl__2()
        {
renderColl__1();
if((collSide != "k" || collSel != "michael")){return;}
var det=S_("collDet");
if((!jt(det) || jt(det.querySelector(".mmcr")))){return;}
var d=document.createElement("div");
d.className="abil mmcr";
d.style.cssText="border-color:#8a6a2a;color:#e8d0a0;font-size:11px";
d.textContent="Фан-трибьют. " + MICHAEL_CREDIT;
det.appendChild(d);
        }
        public static void __init_z1_v35michael_js()
        {
            try{SVG.knife="<svg viewBox=\"0 0 24 24\"><path d=\"M4 20l3-3 1.5 1.5-3 3z\" fill=\"#3a2418\"/><path d=\"M7.5 15.8L20 3.5c.8 2.6-.6 6-3.5 8.8l-6.8 6z\" fill=\"#d8dce2\"/><path d=\"M8.6 16.6L19.3 5\" stroke=\"#fff\" stroke-width=\".8\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.stalk="<svg viewBox=\"0 0 24 24\"><path d=\"M2 12c3-5 7-7 10-7s7 2 10 7c-3 5-7 7-10 7s-7-2-10-7z\" fill=\"none\" stroke=\"#e8e4da\" stroke-width=\"2\"/><circle cx=\"12\" cy=\"12\" r=\"3.4\" fill=\"#e8e4da\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.km=new O_km{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","stalk","Слежка"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","knife","Зло"},b6=new List<string>{"none","star",""}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_jester",new JO{{"name","Подарок от шута!"},{"desc","Маска в главном меню что-то тебе оставила."},{"icon","jmask"},{"col","#c8a060"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{ACH.Add(new JO{{"id","jester"},{"name","Шутки шутками, а подарки дарит!"},{"desc","Нажми на маску в главном меню."},{"goal",1},{"v",()=>jor(S.stats.jesterGift,0)},{"rw",new[]{new JO{{"bd","b_jester"}}}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{ACHMAP.jester=ACH[(int)(jlen(ACH) - 1)];}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
