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
        // [e_game.js]
        public static Game G;
        // [e_game.js]
        public static float SURV_R=11;
        // [e_game.js]
        public static float KILL_R=15;
        // [e_game.js]
        public static float BASE_WALK=92;
        // [e_game.js]
        public static float BASE_SPRINT=152;
        // [e_game.js]
        public static float KILL_SPD=122;
        // [e_game.js]
        public static Dictionary<string,float> FEM=new Dictionary<string,float>{{"marina",1},{"lida",1},{"ksenia",1},{"rosa",1},{"cassidy",1},{"dolly",1},{"grimy",1}};
        // [e_game.js]
        public static float gw(Jump s, float m, float f)
        {
return (jt(FEM[s.ch.id]) ? f : m);
        }
        // [e_game.js]
        public static O_IN IN=new O_IN{mx=0,my=0,btn=new O_btn{},pressed=new O_pressed{},keys=new O_keys{},joy=false};
        // [e_game.js]
        public static float newRound__0(float role, Game opt)
        {
opt=jor(opt,new JO{});
resetDoors();
var duo=(!(!jt(opt.duo)) && !jt(opt.ev));var NS=(jt(duo) ? 6 : 4);
var d=wwBotDiff(!(!jt(opt.ranked)));
G=new Game{role=role,t=0,diff=d,map=CUR_MAP,ranked=!(!jt(opt.ranked)),ev=!(!jt(opt.ev)),duo=duo,nS=NS,killers=new List<Ent>{},webs=new List<O_webs_e>{},puddles=new List<O_puddles_e>{},mud=new List<O_mud_e>{},houses=new List<O_houses_e>{},tents=new List<O_tents_e>{},portals=new List<object>(),proj=new List<O_proj_e>{},alerts=new List<O_alerts_e>{},whisper=null,counting=null,hazT=0,pumpkins=new List<object>(),pk=0,pkBots=0,pkSpawnT=0,timer=d.time,power=false,gensDone=0,gensNeed=5,gens=new List<object>(),gates=new List<object>{},hides=new List<object>(),vents=new List<Vent>{},items=new List<O_items_e>{},noises=new List<Noise>{},scratches=new List<Scratch>{},traps=new List<object>(),fx=new List<object>(),decoys=new List<Decoy>{},msgs=new List<Msg>{},outage=0,revealSurv=0,revealKiller=0,over=false,endT=-1,explored=new Uint8Array(NT),shake=0,flash=0,redFlash=0,jump=null,timeScale=1,stats=new Stats{gens=0,hits=0,downs=0,elims=0,rescues=0,revives=0,stuns=0,hides=0,steps=0,gotHit=0,braceT=0,breaks=0,traps=0,trapCoins=0,tentEsc=0,portals=0},lastSting=-99,cam=new O_cam{x=0,y=0},heartT=0,beat=0,spect=null,surv=new List<object>(),killer=null,you=null,mgCount=new O_mgCount{wires=0,arcade=0,mbox=0}};
G.gens=GEN_T.SelectL((_p0,i)=>{var (tx,ty)=_p0;return new JO{{"id",i},{"tx",tx},{"ty",ty},{"x",tx * TS + 16},{"y",ty * TS + 16},{"prog",0},{"done",false},{"mgNext",pick(new string[]{"wires","arcade","mbox"})},{"rep",0},{"noiseT",rnd(0,3)},{"spark",0}};});
G.gates=GATE_DEF.SelectL((g)=>{var gx=g.tiles[0][0];var lx=(g.side < 0 ? (gx + 1) * TS + 16 : (gx - 1) * TS + 16);var ly=g.tiles[1][1] * TS;var o=new O_o{def=g,side=g.side,open=false,prog=0,x=gx * TS + 16,y=ly,lx=lx,ly=ly,anim=0};jeach(g.tiles,(_p0)=>{var (x,y)=_p0;GATEMAP[(int)(I(x,y))]=o;});return o;});
jeach(LOCKER_T,(_p0)=>{var (tx,ty)=_p0;G.hides.Add(new Hide{type="locker",tx=tx,ty=ty,x=tx * TS + 16,y=ty * TS + 16,occ=null,shake=0});});
jeach(TABLE_T,(_p0)=>{var (tx,ty)=_p0;G.hides.Add(new Hide{type="table",tx=tx,ty=ty,x=tx * TS + 16,y=ty * TS + 16,occ=null,shake=0});});
jeach(VENT_PAIRS,(_p0)=>{var (a,b)=_p0;G.vents.Add(new Vent{x=a[0] * TS + 16,y=a[1] * TS + 16,to=new O_to{x=b[0] * TS + 16,y=b[1] * TS + 16}});G.vents.Add(new Vent{x=b[0] * TS + 16,y=b[1] * TS + 16,to=new O_to{x=a[0] * TS + 16,y=a[1] * TS + 16}});});
if(jt(duo)){G.gensNeed=Mathf.Min(5,jlen(G.gens));G.timer=d.time + 60;}
G.notes=new List<string>{};
G.notesFound=0;
if(jt(G.ev)){G.gens=new List<object>();G.gensNeed=0;G.timer=150;for(int i=0;i < 30;i++){spawnPumpkin(true);}}
if((role == "s" && !jt(G.ev))){var left=shuffle(NOTES.WhereL((n)=>!jt(S.notes.Contains(n.id))));var want=Mathf.Min(jlen(left),(random() < 0.5f ? 3 : 2));var sp=SURV_SPAWN[0];var spots=shuffle(NOTE_SPOTS.WhereL((_p0)=>{var (x,y)=_p0;return ((tiles[(int)(I(x,y))] == 0 && !jt(objAt[(int)(I(x,y))])) && hypot(x - sp[0],y - sp[1]) > 7);}));for(int i=0;(i < want && i < jlen(spots));i++){var p=spots[i];G.notes.Add(new Note{id=left[i].id,x=p[0] * TS + 16,y=p[1] * TS + 16});}}
var types=Obj_keys(ITEMS);
var nIt=(typeof_(itemSpawnCount) == "function" ? itemSpawnCount(duo) : 8);
for(int i=0;i < nIt;i++){var (tx,ty)=randomFloor();G.items.Add(new Item{type=(typeof_(pickItemType) == "function" ? pickItemType() : pick(types)),x=tx * TS + 16,y=ty * TS + 16});}
var ids=shuffle((HUNTERS.WhereL((h)=>jand(h.id != "jason",chVisible(h.id)))).SelectL((h)=>h.id));
if((role == "s" && !jt(chVisible(S.sel.h)))){S.sel.h="marina";}
v31Prep();
if(role == "s"){ids=ids.WhereL((x)=>x != S.sel.h);ids.Unshift(S.sel.h);}
for(int i=0;i < NS;i++){G.surv.Add(mkSurv(ids[i],!((role == "s" && i == 0)),i));}
var kid=(role == "k" ? S.sel.k : jor(window.__forceKiller,(pick(KILLERS.WhereL((x)=>chVisible(x.id)))).id));var ksk="";
if(jt(G.ev)){kid="jasonk";if(S.sel.h == "jason"){kid=(random() < 0.5f ? "freddy" : "springtrap");ksk="e_" + kid + "_pumpkin";}}
G.killer=addKillerEnt(kid,role != "k",ksk,KILL_SPAWN);
if(jt(duo)){var pk=jor(window.__forcePartner,(pick(KILLERS.WhereL((x)=>jand((x.id != kid && x.id != "jasonk"),chVisible(x.id))))).id);G.partnerId=pk;addKillerEnt(pk,true,"",farKillerSpawn());}
G.you=(role == "s" ? G.surv[0] : G.killer);
G.cam.x=G.you.x;
G.cam.y=G.you.y;
jeach(LAMPS,(l)=>{l.cur=l.i;l.on=1;});
return G;
        }
        // [e_game.js]
        public static Surv mkSurv(string id, float bot, float i)
        {
var ch=(jt(bot) ? HMAP[id] : myCh(id));
var (tx,ty)=survSpawn(i);
var mh=jor(ch.hp,2);
return new Surv{kind="s",idx=i,ch=ch,bot=bot,x=tx * TS + 16,y=ty * TS + 16,r=SURV_R,face=-PI / 2f,hp=mh,maxHp=mh,state="normal",stamina=1,exhausted=false,sprint=false,moving=false,item=(jt(ch.item) ? new JO{{"type",ch.item},{"uses",ITEMS[ch.item].uses}} : null),abCd=6,abCd2=10,abCd3=3,holy=0,chan=null,boost=0,invis=0,inv=0,bleed=0,stageT=0,stageCount=0,slot=-1,wiggle=0,trapped=0,hide=null,act=null,stepT=0,scratchT=0,noiseT=0,burst=0,revealT=0,cocoon=0,webbed=false,tent=null,tentT=0,whT=rnd(4,8),movedT=9,portalLock=null,vent=null,ventT=0,wantX=0,wantY=0,repairing=null,ctx=null,fate="",ai=new AI{path=null,pi=0,repath=0,think=0,fear=0,gen=null,repairGen=null,hideT=0,lastKt=-99,stuckT=0,lx=0,ly=0,flee=null,role=null,tgt=null}};
        }
        // [e_game.js]
        public static Killer mkKiller(string id, float bot, float sk, float sp)
        {
var ch=(jt(sk) ? skinnedCh(id,sk) : (jt(bot) ? KMAP[id] : myCh(id)));
sp=jor(sp,KILL_SPAWN);
return new Killer{kind="k",ch=ch,bot=bot,x=sp[0] * TS + 16,y=sp[1] * TS + 16,powCd2=4,powCd3=0,half=null,partner=null,gone=false,mergeT=0,count=0,mudT=0,portalLock=null,r=KILL_R,face=PI / 2f,moving=false,atkCd=0,swing=0,lunge=0,lungeCd=2,bashCd=0,wipe=0,stun=0,powCd=12,carry=null,charge=0,channel=0,channelMax=1,channelTo=null,unseen=0,search=null,stepT=0,servoT=0,wantX=0,wantY=0,ctx=null,ai=new AI{path=null,pi=0,repath=0,state="patrol",tgt=null,lastX=0,lastY=0,seenT=0,noSeeT=0,invX=0,invY=0,invT=0,patrol=null,stuckT=0,lx=0,ly=0,sawHide=null,huntT=0,lookT=0,searched=new O_searched{},tried=new O_tried{},blockDoor=null}};
        }
        // [e_game.js]
        public static void msg(string text, string col)
        {
G.msgs.Add(new Msg{text=text,col=jor(col,"#ffe"),t=0});
if(jlen(G.msgs) > 4){jshift(G.msgs);}
        }
        // [e_game.js]
        public static void toast__0(float t, float ms)
        {
if(((typeof_(MG) != "undefined" && jt(MG)) && MG.type == "tent")){return;}
var el=S_("toast");
el.textContent=t;
el.classList.add("on");
clearTimeout(toast._t);
toast._t=setTimeout(()=>el.classList.remove("on"),jor(ms,1600));
        }
        // [e_game.js]
        public static Ent listener()
        {
if(!jt(G)){return null;}
if(G.role == 'k'){return G.killer;}
var y=G.you;
if((y.state == "dead" || y.state == "escaped")){return jor(G.spect,y);}
return y;
        }
        // [e_game.js]
        public static float vAt(float x, float y, float maxD)
        {
var l=listener();
if(!jt(l)){return 0;}
var d=dxy(l.x,l.y,x,y);
return (d > maxD ? 0 : Mathf.Pow(1 - (float)d / maxD,1.5f));
        }
        // [e_game.js]
        public static void makeNoise(float x, float y, float r, string kind, Surv src)
        {
if(((jt(src) && src.kind == 's') && src.invis > 0)){return;}
G.noises.Add(new Noise{x=x,y=y,r=r,kind=kind,t=0,t0=G.t,src=src});
if(jlen(G.noises) > 40){jshift(G.noises);}
foreach(var k in G.killers){if((jt(k.bot) && !jt(k.gone))){killerHear(k,x,y,r,kind,src);}}
        }
        // [e_game.js]
        public static float aliveSurv()
        {
return G.surv.WhereL((s)=>(s.state != "dead" && s.state != "escaped"));
        }
        // [e_game.js]
        public static bool resolve__0(Ent e)
        {
var r=e.r;
var hit=false;
var x0=Mathf.Floor(((float)(e.x - r)) / TS);var x1=Mathf.Floor(((float)(e.x + r)) / TS);var y0=Mathf.Floor(((float)(e.y - r)) / TS);var y1=Mathf.Floor(((float)(e.y + r)) / TS);
for(var ty=y0;ty <= y1;ty++){for(var tx=x0;tx <= x1;tx++){if(!jt(solidT(tx,ty))){continue;}var rx=tx * TS;var ry=ty * TS;var cx=clamp(e.x,rx,rx + TS);var cy=clamp(e.y,ry,ry + TS);var dx=e.x - cx;var dy=e.y - cy;var d2=dx * dx + dy * dy;if(d2 < r * r){var d=Mathf.Sqrt(d2);if(d < 0.001f){dx=e.x - (rx + 16);dy=e.y - (ry + 16);d=jor(hypot(dx,dy),1);e.x=rx + 16 + (float)dx / d * (16 + r);e.y=ry + 16 + (float)dy / d * (16 + r);}else {e.x+=(float)dx / d * (r - d);e.y+=(float)dy / d * (r - d);}hit=true;if((jt(inB(tx,ty)) && tiles[(int)(I(tx,ty))] == 2)){e.doorHit=DOORS[(int)(I(tx,ty))];}}}}
return hit;
        }
        // [e_game.js]
        public static bool moveEnt__0(O_cam e, float dx, float dy)
        {
var steps=Mathf.Max(1,Mathf.Ceil(Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dy)) / 6f));
var hit=false;
for(int i=0;i < steps;i++){e.x+=(float)dx / steps;if(jt(resolve(e))){hit=true;}e.y+=(float)dy / steps;if(jt(resolve(e))){hit=true;}}
return hit;
        }
        // [e_game.js]
        public static float survSpeed__0(Surv s)
        {
if(s.state == "downed"){return 26;}
if((((((s.state != "normal" || s.trapped > 0) || s.cocoon > 0) || jt(s.act)) || jt(s.repairing)) || jt(s.chan))){return 0;}
var v=BASE_WALK * s.ch.spd;
if(s.boost > 0){v=BASE_SPRINT * 1.18f * s.ch.spd;}else {if(((jt(s.sprint) && !jt(s.exhausted)) && s.stamina > 0)){v=BASE_SPRINT * s.ch.spd;}}
if(s.burst > 0){v*=1.3f;}
if(s.holy > 0){v*=1.35f;}
var mf=mudFactor(s);
if(mf < 1){v*=mf;}
return v;
        }
        // [e_game.js]
        public static float killerSpeed__0(Killer k)
        {
if(((((k.stun > 0 || k.channel > 0) || jt(k.search)) || k.count > 0) || jt(k.gone))){return 0;}
if(k.charge > 0){return 300;}
if(k.lunge > 0){return 330;}
var v=KILL_SPD * k.ch.spd * ((jt(k.bot) ? G.diff.kSpd * ((jt(G.duo) ? 0.94f : 1)) : 1));
if(jt(k.carry)){v*=0.86f;}
if(k.wipe > 0){v*=0.3f;}
if((G.outage > 0 && k.ch.id == "midnight")){v*=1.15f;}
if((k.unseen > 0 && !jt(litByFlashlight(k)))){v*=1.12f;}
if(k.swing > 0){v*=0.6f;}
if(k.mergeT > 0){v*=1.05f;}
return v;
        }
        // [e_game.js]
        public static void turnTo(O_sils_e e, float a, float rate, float dt)
        {
var d=angDiff(e.face,a);
var m=rate * dt;
e.face+=(Mathf.Abs(d) < m ? d : sign(d) * m);
        }
        // [e_game.js]
        public static O_integrate_r integrate(Ent e, float dt)
        {
var sp=(e.kind == 's' ? survSpeed(e) : killerSpeed(e));
var wx=jor(e.wantX,0);var wy=jor(e.wantY,0);
var m=hypot(wx,wy);
if(m > 1){wx/=m;wy/=m;}
if((e.kind == 'k' && (e.lunge > 0 || e.charge > 0))){if(m > 0.2f){turnTo(e,Mathf.Atan2(wy,wx),(e.charge > 0 ? 1.8f : 2.5f),dt);}wx=Mathf.Cos(e.face);wy=Mathf.Sin(e.face);}else {if(m > 0.12f){turnTo(e,Mathf.Atan2(wy,wx),(e.kind == 's' ? 14 : 9),dt);}}
if(sp <= 0){e.moving=false;return new O_integrate_r{blocked=false,moved=0};}
var ox=e.x;var oy=e.y;
e.doorHit=null;
var blocked=moveEnt(e,wx * sp * dt,wy * sp * dt);
var moved=dxy(ox,oy,e.x,e.y);
e.moving=(moved > sp * dt * 0.25f && m > 0.1f);
if((jt(e.doorHit) && m > 0.1f)){pushDoor(e,e.doorHit,dt);}
return new O_integrate_r{blocked=blocked,moved=moved};
        }
        // [e_game.js]
        public static void spawnPumpkin(float init)
        {
for(int k=0;k < 40;k++){var (tx,ty)=randomFloor();var x=tx * TS + 16;var y=ty * TS + 16;if(jt(G.pumpkins.Any((p)=>dxy(p.x,p.y,x,y) < 70))){continue;}if((!jt(init) && jt(G.surv.Any((s)=>dxy(s.x,s.y,x,y) < 260)))){continue;}if((jt(init) && dxy(x,y,SURV_SPAWN[0][0] * TS,SURV_SPAWN[0][1] * TS) < 120)){continue;}G.pumpkins.Add(new O_pumpkins_e{x=x,y=y,ph=random() * 6,big=random() < 0.15f});return;}
        }
        // [e_game.js]
        public static bool doorBraced(Door d)
        {
return !(!((((((jt(d.brace) && jt(d.brace.act)) && d.brace.act.type == "brace") && d.brace.act.o == d) && !jt(d.open)) && !jt(d.broken))));
        }
        // [e_game.js]
        public static float breakThreshold(Door d, Killer k)
        {
if(!jt(doorBraced(d))){return 0.85f;}
var th=3.6f * ((d.brace.ch.id == "jason" ? 1.3f : 1));
if((k.ch.id == "moloch" || k.ch.id == "jasonk")){th*=0.65f;}
if(jt(k.bot)){th/=Mathf.Max(0.7f,G.diff.kSpd);}
return th;
        }
        // [e_game.js]
        public static void breakDoor__0(Door d, Killer k)
        {
var br=(jt(doorBraced(d)) ? d.brace : null);
d.open=true;
d.broken=true;
d.push=0;
AU.bang(vAt(d.x * TS,d.y * TS,700));
AU.bang(vAt(d.x * TS,d.y * TS,700) * 0.6f);
G.fx.Add(new Fx{type="dust",x=d.x * TS + 16,y=d.y * TS + 16,t=0});
G.fx.Add(new Fx{type="splinter",x=d.x * TS + 16,y=d.y * TS + 16,t=0});
makeNoise(d.x * TS + 16,d.y * TS + 16,320,"door",k);
if(dxy(listener().x,listener().y,d.x * TS,d.y * TS) < 300){G.shake=Mathf.Max(G.shake,(jt(br) ? 0.6f : 0.3f));}
if(jt(br)){br.act=null;br.burst=1.2f;var a=Mathf.Atan2(br.y - k.y,br.x - k.x);moveEnt(br,Mathf.Cos(a) * 18,Mathf.Sin(a) * 18);msg(k.ch.name + " " + ((k.ch.id == "jasonk" ? "проломил" : "выломал")) + " дверь!","#ff8a5a");if(!jt(k.bot)){G.stats.breaks++;}}
        }
        // [e_game.js]
        public static void pushDoor(Killer e, Door d, float dt)
        {
if(jt(d.open)){return;}
d.push+=dt;
d.last=G.t;
if(((e.kind == 's' && !jt(doorBraced(d))) && d.push > 0.18f)){d.open=true;d.push=0;AU.door(vAt(d.x * TS,d.y * TS,500));makeNoise(d.x * TS + 16,d.y * TS + 16,180,"door",e);}else {if(e.kind == 'k'){var br=doorBraced(d);if(jt(br)){d.hitT=G.t;d.bangT=(jor(d.bangT,0)) - dt;if(d.bangT <= 0){d.bangT=rnd(0.4f,0.6f);AU.bang(vAt(d.x * TS,d.y * TS,600) * 0.7f);if(d.brace == G.you){G.shake=Mathf.Max(G.shake,0.25f);vib(40);}}if(((jt(e.bot) && d.push > 1.6f) && !(e.ai.tried[(int)d.i] > G.t - 15))){e.ai.tried[(int)d.i]=G.t;if(random() < 0.5f){e.ai.blockDoor=new O_blockDoor{i=d.i,until=G.t + 7};e.ai.path=null;e.ai.repath=0;d.push*=0.5f;}}}if(d.push > breakThreshold(d,e)){breakDoor(d,e);}}}
        }
        // [e_game.js]
        public static void toggleDoor__0(Door d, O_arDpad_r who)
        {
if((jt(d.broken) || jt(doorBraced(d)))){return;}
if(jt(d.open)){var cx=d.x * TS + 16;var cy=d.y * TS + 16;foreach(var s in G.surv){if((((s.state == "normal" && Mathf.Abs(s.x - cx) < 16 + s.r) && Mathf.Abs(s.y - cy) < 16 + s.r) && s != who)){return;}}foreach(var kk in G.killers){if(((!jt(kk.gone) && Mathf.Abs(kk.x - cx) < 16 + KILL_R) && Mathf.Abs(kk.y - cy) < 16 + KILL_R)){return;}}if((Mathf.Abs(who.x - cx) < 16 + who.r - 2 && Mathf.Abs(who.y - cy) < 16 + who.r - 2)){return;}d.open=false;}else {d.open=true;}
AU.door(vAt(d.x * TS,d.y * TS,500));
makeNoise(d.x * TS + 16,d.y * TS + 16,200,"door",who);
        }
        // [e_game.js]
        public static bool hurtSurv__0(Surv s, Killer k, string kind)
        {
if((s.inv > 0 || s.state != "normal")){return false;}
if((jt(k) && jt(crossBlock(s,k)))){return false;}
if(jt(s.chan)){chanStop(s,"hit");}
if(jt(s.act)){s.act=null;}
if(((jt(s.repairing) && s == G.you) && jt(MG))){closeMinigame("hit");}
if((jt(s.bot) && jt(s.ai.repairGen))){s.ai.repairGen=null;}
s.hp--;
s.inv=0.7f;
s.trapped=0;
s.cocoon=0;
if((jt(s.act) && s.act.type == "brace")){s.act=null;}
if((jt(k) && k.unseen > 0)){k.unseen=0;msg(k.ch.name + " вышел из тьмы!","#a8d8ff");}
var ls=listener();
AU.hit();
if((jt(k) && !jt(k.bot))){G.stats.hits++;G.shake=Mathf.Max(G.shake,0.25f);}
if(s.hp >= 1){s.burst=1.8f;msg(s.ch.name + " " + gw(s,"ранен","ранена") + "!","#ffcf5a");if(s == G.you){G.redFlash=1;G.shake=0.5f;vib(120);G.stats.gotHit++;}}else {downSurv(s,k);}
G.fx.Add(new Fx{type="hit",x=s.x,y=s.y,t=0});
return true;
        }
        // [e_game.js]
        public static void downSurv__0(Surv s, Killer k)
        {
if(jt(s.chan)){chanStop(s,"hit");}
s.state="downed";
s.hp=0;
s.bleed=45;
s.act=null;
s.sprint=false;
s.repairing=null;
if(jt(s.bot)){s.ai.repairGen=null;}
msg(s.ch.name + " " + gw(s,"упал","упала") + "!","#ff8a3a");
if(jt((jt(k) ? !jt(k.bot) : G.role == 'k'))){G.stats.downs++;}
if(s == G.you){if(jt(MG)){closeMinigame("hit");}jumpscare(((jor(k,G.killer)).ch).id,jor(k,G.killer));}
        }
        // [e_game.js]
        public static void jumpscare(string id, float k)
        {
G.jump=new Jump{id=id,ch=(jor(k,G.killer)).ch,t=0,dur=1.05f};
AU.scream();
vib(new float[]{80,40,300});
G.shake=1;
        }
        // [e_game.js]
        public static void elimSurv__0(Surv s, float why)
        {
if((s.state == "dead" || s.state == "escaped")){return;}
foreach(var kk in G.killers){if(kk.carry == s){kk.carry=null;}}
if(jt(s.hide)){s.hide.occ=null;s.hide=null;}
if(jt(s.tent)){s.tent=null;}
s.webbed=false;
s.cocoon=0;
s.state="dead";
s.fate=why;
s.act=null;
s.repairing=null;
G.fx.Add(new Fx{type="puff",x=s.x,y=s.y,t=0});
msg(s.ch.name + " " + ((why == "stage" ? gw(s,"исчез","исчезла") + " за занавесом сцены" : (why == "time" ? gw(s,"не успел","не успела") + " до рассвета" : (why == "tent" ? gw(s,"не выбрался","не выбралась") + " из шатра Hippo" : gw(s,"пропал","пропала") + " в темноте")))),"#ff5060");
if(G.role == 'k'){G.stats.elims++;}
if(s == G.you){if(jt(MG)){closeMinigame("hit");}AU.stinger();}
        }
        // [e_game.js]
        public static void escapeSurv__0(Surv s)
        {
s.state="escaped";
s.fate="esc";
s.act=null;
msg(s.ch.name + " " + gw(s,"сбежал","сбежала") + "!","#7fff9a");
if(s == G.you){AU.chime();toast("Ты выбрался наружу!",2200);}
        }
        // [e_game.js]
        public static bool enterHide(Ent s, O_tents_e h)
        {
if(jt(h.occ)){return false;}
s.state="hidden";
s.hide=h;
h.occ=s;
s.hidePrev=new O_hidePrev{x=s.x,y=s.y};
s.x=h.x;
s.y=h.y;
s.act=null;
s.sprint=false;
AU.locker(vAt(h.x,h.y,500));
foreach(var k in G.killers){if((((((jt(k.bot) && !jt(k.gone)) && !jt(kBlind(k))) && dist(k,s) < 330) && jt(los(k.x,k.y,h.x,h.y))) && s.invis <= 0)){k.ai.sawHide=h;}}
if(s == G.you){G.stats.hides++;}
return true;
        }
        // [e_game.js]
        public static void exitHide(Ent s)
        {
var h=s.hide;
if(!jt(h)){return;}
h.occ=null;
s.hide=null;
s.state="normal";
List<object> best=null;float bd=1e9f;
foreach(var (dx,dy) in new[]{new float[]{0,1},new float[]{0,-1},new float[]{1,0},new float[]{-1,0},new float[]{1,1},new float[]{-1,1},new float[]{1,-1},new float[]{-1,-1}}){var tx=h.tx + dx;var ty=h.ty + dy;if(jt(solidT(tx,ty))){continue;}var px=tx * TS + 16;var py=ty * TS + 16;var d=dxy(px,py,(jt(s.hidePrev) ? s.hidePrev.x : px),(jt(s.hidePrev) ? s.hidePrev.y : py)) + ((Mathf.Abs(dx) + Mathf.Abs(dy) == 2 ? 20 : 0));if(d < bd){bd=d;best=new float[]{px,py};}}
if(jt(best)){s.x=best[0];s.y=best[1];}
AU.locker(vAt(h.x,h.y,500));
        }
        // [e_game.js]
        public static void pickUp__0(Killer k, Surv s)
        {
if(s.state != "downed"){return;}
if(jt(crossBlock(s,k,"pick"))){return;}
k.carry=s;
s.state="carried";
s.wiggle=0;
s.act=null;
AU.servo(1);
msg(kName(k) + " уносит " + s.ch.name + "!","#ff6070");
if(((jt(k.bot) && k.ch.id == "hippo86") && jt(jlen(G.tents)))){k.ai.toTent=random() < 0.6f;}
        }
        // [e_game.js]
        public static void dropCarried__0(Killer k, float stunned)
        {
var s=k.carry;
if(!jt(s)){return;}
k.carry=null;
s.state="normal";
s.hp=1;
s.inv=2;
s.burst=1.5f;
s.x=k.x + Mathf.Cos(k.face + PI) * 4;
s.y=k.y + Mathf.Sin(k.face + PI) * 4;
resolve(s);
if(jt(stunned)){k.stun=Mathf.Max(k.stun,2);msg(s.ch.name + " " + gw(s,"вырвался","вырвалась") + "!","#7fe0ff");}
        }
        // [e_game.js]
        public static bool inStage(float x, float y)
        {
var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);
return (((tx >= STAGE_Z.x0 - 1 && tx <= STAGE_Z.x1 + 1) && ty >= STAGE_Z.y0) && ty <= STAGE_Z.y1 + 2);
        }
        // [e_game.js]
        public static void placeOnStage__0(Killer k)
        {
var s=k.carry;
if(!jt(s)){return;}
k.carry=null;
s.stageCount++;
if(s.stageCount >= 2){s.x=k.x;s.y=k.y;elimSurv(s,"stage");return;}
var used=(G.surv.WhereL((o)=>o.state == "stage")).SelectL((o)=>o.slot);
float slot=0;
while(used.IndexOf(slot) >= 0){slot++;}
slot=Mathf.Min(slot,5);
var SL=STAGE_SLOTS[(int)(slot % jlen(STAGE_SLOTS))];
s.slot=slot;
s.state="stage";
s.stageT=(jt(G.duo) ? 50 : 40);
s.x=SL[0] * TS + 16 + ((slot >= jlen(STAGE_SLOTS) ? 16 : 0));
s.y=SL[1] * TS + 16 + ((slot >= jlen(STAGE_SLOTS) ? 14 : 0));
AU.stinger();
msg(s.ch.name + " на сцене! Спасите за " + jround(s.stageT) + " секунд!","#ff5060");
if(k.ch.id == "spinner"){s.webbed=true;msg(s.ch.name + " в коконе паутины — сначала снимите паутину (6 с)","#e0d0ff");}
if(!jt(k.bot)){G.stats.downs+=0;}
        }
        // [e_game.js]
        public static void rescuePop(float t, float xp, Cv c)
        {
G.rescPop=new O_rescPop{t="Ты " + t + "! +" + xp + " опыта · +" + c + " монет",life=2.4f};
if(jt(AU.chime)){AU.chime();}
toast("Ты " + t + "! +" + xp + " опыта · +" + c + " монет",2000);
        }
        // [e_game.js]
        public static void rescue__0(Surv s, Jump by)
        {
s.state="normal";
s.hp=1;
s.inv=3;
s.burst=1.5f;
s.slot=-1;
s.x=s.x;
s.y=(STAGE_Z.y1 + 1) * TS + 20;
resolve(s);
msg(by.ch.name + " " + gw(by,"спас","спасла") + " " + s.ch.name + "!","#7fe0ff");
if(by == G.you){G.stats.rescues++;rescuePop("спас" + ((jt(FEM[by.ch.id]) ? "ла" : "")) + " " + s.ch.name,30,25);}
AU.heal();
        }
        // [e_game.js]
        public static void revive__0(Surv s, Jump by)
        {
s.state="normal";
s.hp=(s.maxHp > 2 ? 2 : 1);
s.inv=1;
s.bleed=0;
msg(by.ch.name + " " + gw(by,"поднял","подняла") + " " + s.ch.name,"#7fe0ff");
if(by == G.you){G.stats.revives++;rescuePop("поднял" + ((jt(FEM[by.ch.id]) ? "а" : "")) + " " + s.ch.name,20,15);}
AU.heal();
        }
        // [e_game.js]
        public static void genAddProgress__0(Gen g, float v, float who)
        {
if((jt(g.done) || jt(G.power))){return;}
g.prog=Mathf.Min(1,g.prog + v);
if(g.prog >= 1){genComplete(g,who);}
        }
        // [e_game.js]
        public static void genStepComplete__0(Gen g, float who)
        {
if(jt(g.done)){return;}
var step=Mathf.Floor((float)g.prog / 0.5f + 1e-6f);
g.prog=Mathf.Min(1,(step + 1) * 0.5f);
g.mgNext=pick((new string[]{"wires","arcade","mbox"}).WhereL((x)=>x != g.mgNext));
if(who == G.you){G.stats.gens+=0;}
if(g.prog >= 1){genComplete(g,who);}else {AU.click();}
        }
        // [e_game.js]
        public static void genComplete__0(Gen g, float who)
        {
if(jt(g.done)){return;}
g.done=true;
g.prog=1;
G.gensDone++;
if(who == G.you){G.stats.gens++;}
AU.chime();
G.fx.Add(new Fx{type="ring",x=g.x,y=g.y,t=0,col="#9fffa0"});
msg("Генератор запущен (" + G.gensDone + "/" + G.gensNeed + ")","#9fffa0");
foreach(var k in G.killers){if(((((jt(k.bot) && !jt(k.gone)) && !jt(kDeaf(k))) && k.ai.state != "chase") && !jt(k.carry))){k.ai.state="investigate";k.ai.invX=g.x;k.ai.invY=g.y;k.ai.invT=2;}}
if((G.gensDone >= G.gensNeed && !jt(G.power))){G.power=true;G.timer=Mathf.Max(110,Mathf.Min(G.timer + 40,150));AU.siren();msg("ПИТАНИЕ ВОССТАНОВЛЕНО! Открывайте выходы!","#7fff9a");toast((G.role == 's' ? "Питание есть! Беги к выходу и открой ворота" : "Питание восстановлено! Охраняй выходы!"),2600);if((jt(MG) && MG.type != "tent")){closeMinigame("cancel");}}
        }
        // [e_game.js]
        public static void openGate(Gate g)
        {
if(jt(g.open)){return;}
g.open=true;
g.prog=1;
AU.siren();
msg(g.def.name + " открыт!","#7fff9a");
makeNoise(g.x,g.y,2000,"gate",null);
        }
        // [e_game.js]
        public static float nearestBy(float list, O_cam e, float maxD, float filter)
        {
Ent b=null;var bd=maxD;
foreach(var o in list){if((jt(filter) && !jt(filter(o)))){continue;}var d=dxy(e.x,e.y,o.x,o.y);if(d < bd){bd=d;b=o;}}
return b;
        }
        // [e_game.js]
        public static O_findInteractS_r findInteractS__0(Surv s)
        {
if(s.state != "normal"){return null;}
var o=nearestBy(G.surv,s,42,(x)=>(x != s && x.state == "downed"));
if(jt(o)){return new O_findInteractS_r{type="revive",o=o,label="Поднять",hold=true};}
o=nearestBy(G.surv,s,56,(x)=>(x != s && x.state == "stage"));
if(jt(o)){return (jt(o.webbed) ? new JO{{"type","unweb"},{"o",o},{"label","Снять паутину"},{"hold",true}} : new JO{{"type","rescue"},{"o",o},{"label","Спасти"},{"hold",true}});}
if(jt(G.power)){foreach(var g in G.gates){if((!jt(g.open) && dxy(s.x,s.y,g.lx,g.ly) < 58)){return new O_findInteractS_r{type="gate",o=g,label="Открыть",hold=true};}}}
if((!jt(G.power) && !jt(s.ch.noRepair))){o=nearestBy(G.gens,s,52,(g)=>!jt(g.done));if(jt(o)){return new O_findInteractS_r{type="gen",o=o,label="Чинить"};}}
if((s == G.you && jt(jlen(G.notes)))){o=nearestBy(G.notes,s,40);if(jt(o)){return new O_findInteractS_r{type="note",o=o,label="Записка"};}}
{var tr=nearestTrap(s,44);if(jt(tr)){return new O_findInteractS_r{type="disarm",o=tr,label="Убрать " + TRAP_NAME[tr.kind],hold=true};}}
o=nearestBy(G.hides,s,46,(h)=>!jt(h.occ));
if(jt(o)){return new O_findInteractS_r{type="hide",o=o,label=(o.type == "locker" ? "Спрятаться" : "Под стол")};}
o=nearestBy(G.vents,s,30);
if(jt(o)){return new O_findInteractS_r{type="vent",o=o,label="В лаз"};}
if(!jt(s.ch.noItems)){o=nearestBy(G.items,s,38);if(jt(o)){return new O_findInteractS_r{type="item",o=o,label="Взять"};}}
object bd=null;float bdd=50;
foreach(var d in DOORLIST){if(jt(d.broken)){continue;}var dd=dxy(s.x,s.y,d.x * TS + 16,d.y * TS + 16);if(dd < bdd){bdd=dd;bd=d;}}
if(jt(bd)){return new O_findInteractS_r{type="door",o=bd,label=(jt(bd.open) ? "Закрыть" : "Открыть / держать")};}
return null;
        }
        // [e_game.js]
        public static O_findInteractK_r findInteractK__0(Killer k)
        {
if(jt(k.carry)){var tn=(k.ch.id == "hippo86" ? nearestBy(G.tents,k,64) : null);if(jt(tn)){return new O_findInteractK_r{type="tent",o=tn,label="В шатёр"};}if(jt(inStage(k.x,k.y))){return new O_findInteractK_r{type="place",label="На сцену"};}return new O_findInteractK_r{type="none",label="Неси на сцену"};}
var o=nearestBy(G.surv,k,46,(x)=>x.state == "downed");
if(jt(o)){return new O_findInteractK_r{type="pick",o=o,label="Схватить"};}
if(k.ch.id == "springtrap"){o=nearestBy(G.vents,k,34);if(jt(o)){return new O_findInteractK_r{type="kvent",o=o,label="В лаз"};}}
o=nearestBy(G.hides,k,50);
if(jt(o)){return new O_findInteractK_r{type="search",o=o,label="Обыскать"};}
object bd=null;float bdd=52;
foreach(var d in DOORLIST){if(jt(d.broken)){continue;}var dd=dxy(k.x,k.y,d.x * TS + 16,d.y * TS + 16);if(dd < bdd){bdd=dd;bd=d;}}
if(jt(bd)){return new O_findInteractK_r{type="door",o=bd,label=(jt(bd.open) ? "Закрыть" : (jt(doorBraced(bd)) ? "Ломать!" : "Выбить"))};}
return null;
        }
        // [e_game.js]
        public static void doInteractS__0(Surv s, O_findInteractK_r c)
        {
if(!jt(c)){return;}
if(((((c.type == "revive" || c.type == "rescue") || c.type == "gate") || c.type == "unweb") || c.type == "disarm")){startAct(s,c.type,c.o);return;}
if(c.type == "gen"){if(jt(s.ch.noRepair)){return;}if(s == G.you){openMinigame(c.o.mgNext,c.o);}return;}
if(c.type == "hide"){enterHide(s,c.o);return;}
if(c.type == "note"){if(s != G.you){return;}var i=G.notes.IndexOf(c.o);if(i >= 0){G.notes.Splice(i,1);}var n=NOTEMAP[c.o.id];if((jt(n) && !jt(S.notes.Contains(n.id)))){S.notes.Add(n.id);save();}G.notesFound++;AU.click();AU.tone(880,0.25f,"triangle",0.12f,new JO{{"delay",0.05f}});toast("Записка: «" + ((jt(n) ? n.t : "")) + "» — читай в «Истории»",2600);return;}
if(c.type == "vent"){s.state="vent";s.ventT=1.1f;s.vent=c.o;AU.locker(vAt(s.x,s.y,400));makeNoise(s.x,s.y,140 * s.ch.stealth,"vent",s);return;}
if(c.type == "item"){if(jt(s.ch.noItems)){return;}var it=c.o;var i=G.items.IndexOf(it);if(i >= 0){G.items.Splice(i,1);}if(jt(s.item)){G.items.Add(new Item{type=s.item.type,uses=s.item.uses,x=s.x,y=s.y});}s.item=new ItemSlot{type=it.type,uses=jor(it.uses,ITEMS[it.type].uses)};AU.click();if(s == G.you){toast("Предмет: " + ITEMS[it.type].name);}return;}
if(c.type == "door"){if(jt(c.o.open)){toggleDoor(c.o,s);}else {if(!jt(doorBraced(c.o))){if(jt(s.bot)){openDoorBy(s,c.o);}else {s.act=new Act{type="doorpress",o=c.o,t=0,dur=1e9f};}}}}
        }
        // [e_game.js]
        public static void openDoorBy(O_cam s, Door d)
        {
if(((jt(d.open) || jt(d.broken)) || jt(doorBraced(d)))){return;}
d.open=true;
AU.door(vAt(s.x,s.y,500));
makeNoise(d.x * TS + 16,d.y * TS + 16,160,"door",s);
        }
        // [e_game.js]
        public static void startAct__0(Surv s, string type, Ent o)
        {
var vera=s.ch.id == "lida";
var rosa=s.ch.id == "rosa";
s.act=new Act{type=type,o=o,t=0,dur=(type == "revive" ? (jt(vera) ? 2 : 4) : (type == "rescue" ? (jt(vera) ? 1 : 2) : (type == "gate" ? 7 : (type == "brace" ? 1e9f : (type == "unweb" ? (jt(rosa) ? 3 : 6) : (type == "disarm" ? (jt(rosa) ? 0.8f : 3.2f) : 1))))))};
if(type == "brace"){o.brace=s;}
if((type == "unweb" && !jt(o.unwebNote))){o.unwebNote=true;alertKillers("spinner",o.x,o.y,s.ch.name + " рвёт твою паутину на сцене!");}
        }
        // [e_game.js]
        public static void updateAct(Surv s, float dt)
        {
var a=s.act;
if(!jt(a)){return;}
var o=a.o;
var ok=true;
if(a.type == "revive"){ok=(o.state == "downed" && dist(s,o) < 52);}else {if(a.type == "rescue"){ok=(o.state == "stage" && dist(s,o) < 64);}else {if(a.type == "gate"){ok=(!jt(o.open) && dxy(s.x,s.y,o.lx,o.ly) < 64);}else {if(a.type == "unweb"){ok=((o.state == "stage" && jt(o.webbed)) && dist(s,o) < 64);}else {if(a.type == "disarm"){ok=(jt(trapAlive(o)) && dxy(s.x,s.y,o.x,o.y) < 56);}else {if((a.type == "doorpress" || a.type == "brace")){ok=((!jt(o.open) && !jt(o.broken)) && dxy(s.x,s.y,o.x * TS + 16,o.y * TS + 16) < 62);}}}}}}
if(!jt(ok)){s.act=null;return;}
a.t+=dt;
if(a.type == "doorpress"){if(a.t > 0.24f){if((jt(s.exhausted) || s.stamina < 0.05f)){if(s == G.you){toast("Нет сил держать дверь — отдышись!",1400);}s.act=null;return;}a.type="brace";o.brace=s;AU.locker(vAt(s.x,s.y,400) * 0.6f);if((s == G.you && !jt(S.stats.braceHint))){S.stats.braceHint=1;toast("Держишь дверь! Аниматронику придётся её ломать. Отпусти, чтобы бежать.",2600);}}return;}
if(a.type == "brace"){o.brace=s;var pushed=G.t - (jor(o.hitT,-9)) < 0.3f;s.stamina-=(float)dt / (((jt(pushed) ? 4.2f : 8)) * s.ch.sta * ((s.ch.id == "jason" ? 1.3f : 1)));if(s == G.you){G.stats.braceT+=dt;}if(s.stamina <= 0){s.stamina=0;s.exhausted=true;s.act=null;if(s == G.you){toast("Силы кончились — дверь больше не держится!",1600);}}return;}
if(a.type == "gate"){o.prog+=dt / 7f;if(random() < dt * 2){AU.tone(rnd(90,140),0.2f,"square",0.05f * vAt(o.lx,o.ly,500));}if(o.prog >= 1){openGate(o);s.act=null;}return;}
if((a.type == "revive" && o.bleed > 0)){o.bleed+=dt;}
if((a.type == "rescue" || a.type == "unweb")){o.stageT+=dt;}
if(a.t >= a.dur){s.act=null;if(a.type == "revive"){revive(o,s);}else {if(a.type == "rescue"){rescue(o,s);}else {if(a.type == "unweb"){o.webbed=false;o.unwebNote=false;AU.click();msg(s.ch.name + " " + gw(s,"снял","сняла") + " паутину с " + o.ch.name,"#e0d0ff");if((s.ch.id == "rosa" && s == G.you)){G.stats.trapCoins+=5;G.stats.traps++;toast("+5 монет за уборку",1200);}}else {if(a.type == "disarm"){removeTrap(o,s);}}}}}
        }
        // [e_game.js]
        public static void doInteractK__0(Killer k, O_findInteractK_r c)
        {
if(((!jt(c) || k.stun > 0) || k.channel > 0)){return;}
if(c.type == "place"){placeOnStage(k);return;}
if(c.type == "tent"){putInTent(k,c.o);return;}
if(c.type == "pick"){pickUp(k,c.o);return;}
if(c.type == "kvent"){k.channel=k.channelMax=1.1f;k.channelTo=new O_channelTo{x=c.o.to.x,y=c.o.to.y};AU.locker(vAt(k.x,k.y,500));AU.ventScrape(vAt(c.o.to.x,c.o.to.y,520) * 0.7f);G.fx.Add(new Fx{type="grate",x=c.o.to.x,y=c.o.to.y,t=0});return;}
if(c.type == "search"){k.search=new Search{h=c.o,t=0.9f};c.o.shake=0.9f;AU.locker(vAt(c.o.x,c.o.y,500));return;}
if(c.type == "door"){var d=c.o;if(jt(d.open)){toggleDoor(d,k);}else {if(jt(doorBraced(d))){if(k.bashCd > 0){return;}k.bashCd=0.45f;d.push+=0.9f;d.last=G.t;d.hitT=G.t;k.swing=0.25f;AU.bang(vAt(d.x * TS,d.y * TS,600));G.fx.Add(new Fx{type="dust",x=d.x * TS + 16,y=d.y * TS + 16,t=0});if(d.brace == G.you){G.shake=Mathf.Max(G.shake,0.35f);vib(60);}if(d.push > breakThreshold(d,k)){breakDoor(d,k);}}else {breakDoor(d,k);}}}
        }
        // [e_game.js]
        public static void finishSearch(Killer k)
        {
var h=k.search.h;
k.search=null;
if(jt(h.occ)){var s=h.occ;exitHide(s);s.x=k.x + Mathf.Cos(k.face) * 20;s.y=k.y + Mathf.Sin(k.face) * 20;resolve(s);msg(kName(k) + " " + ((h.type == "locker" ? "вытащил из шкафчика " : "нашёл под столом ")) + s.ch.name + "!","#ff6070");if(jt(crossBlock(s,k,"peek"))){}else {s.hp=1;s.inv=0;hurtSurv(s,k);}if(((s.state == "downed" && s != G.you) && !jt(k.bot))){G.shake=0.4f;}if(jt(k.bot)){k.ai.sawHide=null;}}else {if(jt(k.bot)){k.ai.searched[(int)(h.tx + "," + h.ty)]=G.t;}}
        }
        // [e_game.js]
        public static Ent findHitTarget__0(Killer k, float reach)
        {
Ent best=null;float bd=1e9f;
foreach(var s in G.surv){if(s.state != "normal"){continue;}var d=dist(k,s);if(d > k.r + s.r + reach){continue;}var a=Mathf.Atan2(s.y - k.y,s.x - k.x);if((Mathf.Abs(angDiff(k.face,a)) > ((jt(k.bot) ? 1.05f : 1.6f)) && d > k.r + s.r + 2)){continue;}if(!jt(los(k.x,k.y,s.x,s.y))){continue;}if(d < bd){bd=d;best=s;}}
return best;
        }
        // [e_game.js]
        public static bool killerAttack__0(Killer k)
        {
if((k.count > 0 || jt(k.gone))){return false;}
if(((((((k.atkCd > 0 || k.stun > 0) || jt(k.carry)) || k.lunge > 0) || k.charge > 0) || k.channel > 0) || jt(k.search))){return false;}
k.swing=0.25f;
AU.whoosh();
var t=findHitTarget(k,24);
if(jt(t)){if(!jt(k.bot)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);}hurtSurv(t,k);k.atkCd=1.5f;k.wipe=1.0f;}else {var cr=crossInReach(k);if(jt(cr)){hitCross(cr,k);k.atkCd=1.2f;k.wipe=0.6f;}else {k.atkCd=0.65f;}}
return true;
        }
        // [e_game.js]
        public static bool killerLunge__0(Killer k)
        {
if((k.count > 0 || jt(k.gone))){return false;}
if(((((((k.lungeCd > 0 || k.atkCd > 0) || k.stun > 0) || jt(k.carry)) || k.charge > 0) || k.channel > 0) || jt(k.search))){return false;}
k.lunge=0.36f;
k.lungeCd=3.5f;
AU.whoosh();
return true;
        }
        // [e_game.js]
        public static O_powerTarget_r powerTarget(float k)
        {
var rec=G.noises.WhereL((n)=>((G.t - n.t0 < 25 && n.kind != "walk") && n.kind != "gate"));
if(jt(jlen(rec))){var n=rec[(int)(jlen(rec) - 1)];return new O_powerTarget_r{x=n.x,y=n.y};}
var gs=(G.gens.WhereL((g)=>!jt(g.done))).SortJ((a,b)=>b.prog - a.prog);
if(jt(jlen(gs))){return new O_powerTarget_r{x=gs[0].x,y=gs[0].y};}
var s=pick(aliveSurv());
return (jt(s) ? new JO{{"x",s.x},{"y",s.y}} : new JO{{"x",(jor(k,G.killer)).x},{"y",(jor(k,G.killer)).y}});
        }
        // [e_game.js]
        public static bool killerPower__0(Killer k)
        {
if((((((((k.powCd > 0 || k.stun > 0) || k.channel > 0) || k.lunge > 0) || k.charge > 0) || jt(k.search)) || k.count > 0) || jt(k.gone))){return false;}
var id=k.ch.id;
if(jt(NEWK[id])){if(!jt(v31Power(k))){return false;}k.powCd=k.ch.pow.cd;return true;}
if(id == "chorist"){G.revealSurv=6;AU.lullaby();msg("Реквием Chorister… отзвук выдаёт всех выживших","#c9a0ff");}else {if(id == "huntsman"){if(jt(k.carry)){return false;}G.traps.Add(new Trap{x=k.x,y=k.y,t=0});if(jlen(G.traps) > 3){jshift(G.traps);}AU.tone(300,0.15f,"square",0.15f);if(!jt(k.bot)){toast("Капкан установлен (" + jlen(G.traps) + "/3)");}}else {if(id == "announcer"){var p=powerTarget();object best=null;float bd=1e9f;foreach(var (tx,ty) in SPEAKER_T){var x=tx * TS + 16;var y=ty * TS + 16;var d=dxy(x,y,p.x,p.y);if(dxy(x,y,k.x,k.y) < 200){continue;}if(d < bd){bd=d;best=new O_best{x=x,y=y};}}if(!jt(best)){return false;}k.channel=k.channelMax=1.1f;k.channelTo=best;AU.tone(523,0.8f,"triangle",0.15f * Mathf.Max(vAt(best.x,best.y,600),vAt(k.x,k.y,600)));AU.tone(659,0.8f,"triangle",0.1f * vAt(best.x,best.y,600),new JO{{"delay",0.2f}});G.fx.Add(new Fx{type="speaker",x=best.x,y=best.y,t=0});}else {if(id == "midnight"){G.outage=8;AU.powerOff();msg("Свет погас!","#7fd8ff");if(G.role == 's'){G.shake=0.3f;}}else {if(id == "moloch"){if(jt(k.carry)){return false;}k.charge=1.5f;AU.whoosh();AU.tone(80,0.6f,"sawtooth",0.3f,new JO{{"slide",160}});}else {if(id == "springtrap"){var VT=ventGrates();var near=nearestBy(VT,k,170,(v)=>los(k.x,k.y,v.x,v.y));if(!jt(near)){if(!jt(k.bot)){toast("Рядом нет вентиляции — подойди к решётке в полу");}return false;}var p=powerTarget();object best=null;float bd=1e9f;foreach(var v in VT){if(dxy(v.x,v.y,k.x,k.y) < 280){continue;}var d=dxy(v.x,v.y,p.x,p.y);if(d < bd){bd=d;best=v;}}if(!jt(best)){return false;}k.x=near.x;k.y=near.y;k.channel=k.channelMax=1.8f;k.channelTo=new O_channelTo{x=best.x,y=best.y};AU.locker(vAt(k.x,k.y,500));AU.ventScrape(Mathf.Max(vAt(best.x,best.y,560),vAt(k.x,k.y,300) * 0.5f));G.fx.Add(new Fx{type="grate",x=best.x,y=best.y,t=0});G.fx.Add(new Fx{type="grate",x=near.x,y=near.y,t=0});if(G.role == 's'){msg("Скрежет в вентиляции…","#d8d27a");}else {toast("Ползёшь по вентиляции…",1200);}}else {if(id == "jasonk"){var tg=(((jt(k.ai) && jt(k.ai.tgt)) && k.ai.tgt.state == "normal") ? k.ai.tgt : nearestBy(G.surv,k,1e9f,(s)=>s.state == "normal"));if(!jt(tg)){return false;}object best=null;float bs=-1e9f;for(int i=0;i < 36;i++){var a=tg.face + PI + rnd(-1.4f,1.4f);var r=rnd(120,200);var x=tg.x + Mathf.Cos(a) * r;var y=tg.y + Mathf.Sin(a) * r;var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);if(((!jt(inB(tx,ty)) || tiles[(int)(I(tx,ty))] != 0) || jt(objAt[(int)(I(tx,ty))]))){continue;}var px=tx * TS + 16;var py=ty * TS + 16;var seen=false;foreach(var s in G.surv){if(s.state != "normal"){continue;}var v=computeVisionLite(s);var dd=dxy(s.x,s.y,px,py);if((dd < v.near || (dd < v.len && Mathf.Abs(angDiff(s.face,Mathf.Atan2(py - s.y,px - s.x))) < v.half + 0.1f))){if(jt(los(s.x,s.y,px,py))){seen=true;break;}}}if(jt(seen)){continue;}var sc=-(Mathf.Abs(dxy(px,py,tg.x,tg.y) - 150)) + ((jt(los(px,py,tg.x,tg.y)) ? 40 : 0));if(sc > bs){bs=sc;best=new O_best{x=px,y=py};}}if((!jt(best) || dxy(best.x,best.y,k.x,k.y) < 150)){return false;}k.channel=k.channelMax=0.9f;k.channelTo=best;G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});AU.noise(1.2f,0.25f * Mathf.Max(vAt(best.x,best.y,500),0.3f),new JO{{"f",300},{"slide",120},{"q",0.6f},{"attack",0.2f}});AU.tone(70,1,"sine",0.2f * vAt(best.x,best.y,600),new JO{{"slide",50}});if((G.role == 's' && dxy(best.x,best.y,G.you.x,G.you.y) < 260)){msg("Туман сгущается… он рядом","#c8d0d8");}}else {if(id == "freddy"){k.unseen=8;AU.laugh(Mathf.Max(0.35f,vAt(k.x,k.y,700)));fbIdx=0;fbT=0;if(G.role == 's'){msg("Где-то заиграла музыкальная шкатулка…","#a8d8ff");}else {toast("Шоу во тьме: тебя не видно 8 с",1600);}}}}}}}}}
k.powCd=k.ch.pow.cd;
return true;
        }
        // [e_game.js]
        public static void stunKiller__0(Killer k, float t, Jump by)
        {
if((k.stun > 0 || jt(k.gone))){return;}
k.stun=t;
k.lunge=0;
k.charge=0;
k.search=null;
k.unseen=0;
if((k.channel > 0 && jt(k.channelTo))){k.x=k.channelTo.x;k.y=k.channelTo.y;k.channelTo=null;}
k.channel=0;
if(jt(k.carry)){dropCarried(k,false);}
if(jt(k.bot)){k.ai.state="hunt";k.ai.huntT=3;}
if(by == G.you){G.stats.stuns++;}
if(k.count > 0){k.count=0;G.counting=null;}
msg(kName(k) + " " + ((((jt(by) && jt(by.ch)) && by.ch.id == "jason") ? "отброшен!" : (((jt(by) && jt(by.ch)) && by.ch.id == "musashi") ? "оглушён боккэном!" : (jt(by) ? "ослеплён!" : "оглушён!")))),"#ffe27a");
if(!jt(k.bot)){G.flash=1;G.shake=0.3f;}
        }
        // [e_game.js]
        public static Ent flashHits(O_sils_e s, float range, float half)
        {
foreach(var k in G.killers){if(jt(k.gone)){continue;}var d=dist(s,k);if(d > range){continue;}var a=Mathf.Atan2(k.y - s.y,k.x - s.x);if(Mathf.Abs(angDiff(s.face,a)) > half){continue;}if(jt(los(s.x,s.y,k.x,k.y))){return k;}}
return null;
        }
        // [e_game.js]
        public static bool useAbility__0(Surv s)
        {
if((((s.abCd > 0 || s.state != "normal") || s.cocoon > 0) || jt(s.chan))){return false;}
var id=s.ch.id;
var ok=true;
if(id == "marina"){var g=nearestBy(G.gens,s,64,(g)=>!jt(g.done));if((!jt(g) || jt(G.power))){if(s == G.you){toast("Нужно стоять у генератора");}return false;}if(((s == G.you && jt(MG)) && MG.gen == g)){mgForceWin();}else {genStepComplete(g,s);}AU.spark();G.fx.Add(new Fx{type="ring",x=g.x,y=g.y,t=0,col="#ffd45a"});}else {if(id == "artem"){s.boost=4;s.stamina=1;s.exhausted=false;AU.whoosh();}else {if(id == "lida"){float n=0;foreach(var o in G.surv){if(dist(o,s) > 150){continue;}if((o.state == "normal" && o.hp < o.maxHp)){o.hp=Mathf.Min(o.maxHp,o.hp + 1);n++;}else {if(o.state == "downed"){revive(o,s);n++;}}}AU.heal();G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#7fffd0",r=150});if((s == G.you && !jt(n))){toast("Никого не нужно лечить, но забота засчитана");}}else {if(id == "gleb"){s.invis=6;AU.tone(200,0.6f,"sine",0.1f,new JO{{"slide",80}});foreach(var kk in G.killers){if((jt(kk.bot) && kk.ai.tgt == s)){kk.ai.tgt=null;kk.ai.state="hunt";kk.ai.huntT=2;}}}else {if(id == "ksenia"){AU.flash();G.fx.Add(new Fx{type="flash",x=s.x + Mathf.Cos(s.face) * 30,y=s.y + Mathf.Sin(s.face) * 30,t=0,r=220});{var hk=flashHits(s,210,0.7f);if(jt(hk)){stunKiller(hk,3,s);}}if(s == G.you){G.flash=Mathf.Max(G.flash,0.35f);}}else {if(id == "jason"){var k=nearestKiller(s);var d=dist(s,k);var a=Mathf.Atan2(k.y - s.y,k.x - s.x);if((((d > 78 || Mathf.Abs(angDiff(s.face,a)) > 1.1f) || !jt(los(s.x,s.y,k.x,k.y))) || k.channel > 0)){if(s == G.you){toast("Подойди к аниматронику вплотную и повернись к нему");}return false;}AU.hit();AU.bang(0.6f);stunKiller(k,2.5f,s);moveEnt(k,Mathf.Cos(a) * 40,Mathf.Sin(a) * 40);G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#e8e4d8"});msg(s.ch.name + " оттолкнул " + k.ch.name + "!","#e8e4d8");}else {if(id == "rosa"){var n=rosaSweep(s);if((s == G.you && !jt(n))){toast("Рядом нет ловушек");return false;}}else {if(id == "cassidy"){if(!jt(openPortal(s))){return false;}}else {if(id == "priest"){if(!jt(crossStart(s))){return false;}return true;}else {if(id == "musashi"){if(!jt(musDash(s))){return false;}}else {if(id == "pavel"){G.revealKiller=8;AU.tone(800,0.1f,"square",0.1f);AU.noise(0.5f,0.15f,new JO{{"f",2000},{"q",0.5f},{"delay",0.1f}});msg(s.ch.name + ": «Вижу его!»","#9fd0ff");}}}}}}}}}}}
if(jt(ok)){s.abCd=s.ch.abil.cd;}
return ok;
        }
        // [e_game.js]
        public static bool useItem__0(Surv s)
        {
if(((((!jt(s.item) || jt(s.ch.noItems)) || s.state != "normal") || s.cocoon > 0) || jt(s.chan))){return false;}
var t=s.item.type;
var used=true;
if(t == "torch"){AU.flash();G.fx.Add(new Fx{type="cone",x=s.x,y=s.y,a=s.face,t=0});var hk=flashHits(s,230,0.5f);if(jt(hk)){stunKiller(hk,2.5f,s);}}else {if(t == "tool"){var g=nearestBy(G.gens,s,64,(g)=>!jt(g.done));if((!jt(g) || jt(G.power))){if(s == G.you){toast("Подойди к генератору");}return false;}if(((s == G.you && jt(MG)) && MG.gen == g)){mgForceWin();}else {genAddProgress(g,0.25f,s);}AU.click();AU.spark();}else {if(t == "med"){if(s.hp < s.maxHp){s.hp++;AU.heal();}else {var o=nearestBy(G.surv,s,56,(x)=>(x != s && x.state == "downed"));if(jt(o)){revive(o,s);}else {if(s == G.you){toast("Ты цел — аптечка пока не нужна");}return false;}}}else {if(t == "decoy"){var d=castRay(s.x,s.y,s.face,180,null) - 14;G.decoys.Add(new Decoy{x0=s.x,y0=s.y,x=s.x + Mathf.Cos(s.face) * d,y=s.y + Mathf.Sin(s.face) * d,t=0,by=s});AU.whoosh();}}}}
if(jt(used)){s.item.uses--;if(s.item.uses <= 0){s.item=null;}}
return used;
        }
        // [e_game.js]
        public static object _grates=null;
        // [e_game.js]
        public static float ventGrates()
        {
if(!jt(_grates)){_grates=GRATE_T.SelectL((_p0)=>{var (x,y)=_p0;return new JO{{"x",x * TS + 16},{"y",y * TS + 16}};});jeach(VENT_PAIRS,(p)=>jeach(p,(_p0)=>{var (x,y)=_p0;var nw=jor(nearestWalk(x,y),new float[]{x,y});_grates.Add(new JO{{"x",nw[0] * TS + 16},{"y",nw[1] * TS + 16}});}));}
return _grates;
        }
        // [e_game.js]
        public static bool litByFlashlight(O_cam k)
        {
foreach(var s in G.surv){if(s.state != "normal"){continue;}var d=dist(s,k);var len=255 * s.ch.light * ((G.outage > 0 ? 0.55f : 1));if(d > len){continue;}var half=(s.ch.id == "pavel" ? 0.62f : 0.5f);if((d > 40 && Mathf.Abs(angDiff(s.face,Mathf.Atan2(k.y - s.y,k.x - s.x))) > half)){continue;}if(jt(los(s.x,s.y,k.x,k.y))){return true;}}
return false;
        }
        // [e_game.js]
        public static O_computeVisionLite_r computeVisionLite(Jump s)
        {
var len=255 * s.ch.light;var half=(s.ch.id == "pavel" ? 0.62f : 0.5f);float near=74;
if(G.outage > 0){len*=0.55f;near*=0.75f;}
return new O_computeVisionLite_r{len=len,half=half,near=near};
        }
    }
}
