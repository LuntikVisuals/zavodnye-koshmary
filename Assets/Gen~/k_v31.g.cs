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
        // [k_v31.js]
        public static Dictionary<string,string> ORDER_NAME=new Dictionary<string,string>{{"follow","за мной"},{"guard","охраняй"},{"patrol","патруль тут"}};
        // [k_v31.js]
        public static Dictionary<string,string> TRAP_NAME=new Dictionary<string,string>{{"bear","капкан"},{"web","паутину"},{"puddle","лужу"},{"house","домик"}};
        // [k_v31.js]
        public static List<object> DOORWAYS=new List<object>{};
        // [k_v31.js]
        public static void v31Prep()
        {
HAZ.fill(0);
DOORWAYS=new List<object>{};
var set=new O_set{};
foreach(var (x,y) in DOOR_T.ConcatL(OPEN_T)){set[(int)(I(x,y))]=new float[]{x,y};}
var done=new O_done{};
foreach(var k in keys(set)){if(jt(done[k])){continue;}var grp=new List<object>();var st=new[]{set[k]};done[k]=1;while(jt(jlen(st))){var (x,y)=jpop(st);grp.Add(new float[]{x,y});foreach(var (dx,dy) in new[]{new float[]{1,0},new float[]{-1,0},new float[]{0,1},new float[]{0,-1}}){var j=I(x + dx,y + dy);if((jt(set[j]) && !jt(done[j]))){done[j]=1;st.Add(set[j]);}}}var pts=grp.SelectL((_p0)=>{var (x,y)=_p0;return new JO{{"x",x * TS + 16},{"y",y * TS + 16}};});var cx=(float)(pts.Reduce((a,p)=>a + p.x,0)) / jlen(pts);var cy=(float)(pts.Reduce((a,p)=>a + p.y,0)) / jlen(pts);DOORWAYS.Add(new JO{{"pts",pts},{"x",cx},{"y",cy},{"door",grp.Any((_p0)=>{var (x,y)=_p0;return tiles[(int)(I(x,y))] == 2;})}});}
        }
        // [k_v31.js]
        public static List<object> survSpawn(float i)
        {
var L=jlen(SURV_SPAWN);
if(i < L){return SURV_SPAWN[i];}
var b=SURV_SPAWN[(int)(i % L)];
var used=(jt(G) ? G.surv.SelectL((s)=>new float[]{Mathf.Floor((float)s.x / TS),Mathf.Floor((float)s.y / TS)}) : new List<object>());
foreach(var (dx,dy) in new[]{new float[]{1,1},new float[]{-1,1},new float[]{1,-1},new float[]{-1,-1},new float[]{2,0},new float[]{-2,0},new float[]{0,2},new float[]{0,-2},new float[]{1,0},new float[]{-1,0},new float[]{0,1},new float[]{0,-1}}){var x=b[0] + dx;var y=b[1] + dy;if((((jt(inB(x,y)) && tiles[(int)(I(x,y))] == 0) && !jt(objAt[(int)(I(x,y))])) && !jt(used.Any((u)=>(u[0] == x && u[1] == y))))){return new float[]{x,y};}}
return b;
        }
        // [k_v31.js]
        public static List<float> farKillerSpawn()
        {
List<object> best=null;float bs=-1;
for(int i=0;i < 80;i++){var (x,y)=randomFloor();var d1=hypot(x - KILL_SPAWN[0],y - KILL_SPAWN[1]);var d2=/*apply*/Math.min(SURV_SPAWN.SelectL((s)=>hypot(x - s[0],y - s[1])));if(d2 < 13){continue;}var sc=Mathf.Min(d1,24) + d2 * 0.25f;if(sc > bs){bs=sc;best=new float[]{x,y};}}
return jor(best,KILL_SPAWN);
        }
        // [k_v31.js]
        public static Ent addKillerEnt__0(string id, float bot, float sk, float sp)
        {
var k=mkKiller(id,bot,sk,sp);
G.killers.Add(k);
if(id == "catdog"){k.half="dog";var c=mkKiller(id,true,sk,sp);c.half="cat";c.x+=22;c.y+=10;resolve(c);k.partner=c;c.partner=k;G.killers.Add(c);G.cdOrder="follow";G.cdOrderPt=null;}
return k;
        }
        // [k_v31.js]
        public static string kName(Killer k)
        {
if(!jt(k)){return "";}
if((k.ch.id == "catdog" && !(k.mergeT > 0))){return (k.half == "cat" ? "Кошка Catdog" : "Пёс Catdog");}
return k.ch.name;
        }
        // [k_v31.js]
        public static bool kDeaf(Killer k)
        {
return ((!(!jt(k)) && k.half == "dog") && !(k.mergeT > 0));
        }
        // [k_v31.js]
        public static bool kBlind(Killer k)
        {
return ((!(!jt(k)) && k.half == "cat") && !(k.mergeT > 0));
        }
        // [k_v31.js]
        public static float nearestKiller(O_cam e)
        {
Ent b=null;float bd=1e9f;
foreach(var k in G.killers){if(jt(k.gone)){continue;}var d=dxy(e.x,e.y,k.x,k.y);if(d < bd){bd=d;b=k;}}
return jor(b,G.killer);
        }
        // [k_v31.js]
        public static void alertKillers(string id, float x, float y, string text)
        {
foreach(var k in G.killers){if((jt(k.gone) || k.ch.id != id)){continue;}if(!jt(k.bot)){G.alerts.Add(new O_alerts_e{x=x,y=y,t=0,life=6});toast(text,2000);AU.tone(1180,0.12f,"square",0.08f);AU.tone(880,0.16f,"square",0.07f,new JO{{"delay",0.1f}});}else {if((!jt(k.carry) && k.ai.state != "chase")){k.ai.state="investigate";k.ai.invX=x;k.ai.invY=y;k.ai.invT=3;k.ai.path=null;}}}
if((G.role == 'k' && !jt(G.killers.Any((k)=>(!jt(k.bot) && k.ch.id == id))))){G.alerts.Add(new O_alerts_e{x=x,y=y,t=0,life=3});}
        }
        // [k_v31.js]
        public static float trapList()
        {
var L=new List<object>();
foreach(var t in G.traps){L.Add(new JO{{"kind","bear"},{"x",t.x},{"y",t.y},{"ref",t}});}
foreach(var w in G.webs){L.Add(new JO{{"kind","web"},{"x",w.x},{"y",w.y},{"ref",w}});}
foreach(var p in G.puddles){L.Add(new JO{{"kind","puddle"},{"x",p.x},{"y",p.y},{"ref",p}});}
foreach(var h in G.houses){L.Add(new JO{{"kind","house"},{"x",h.x},{"y",h.y},{"ref",h}});}
return L;
        }
        // [k_v31.js]
        public static float trapArr(string kind)
        {
return (kind == "bear" ? G.traps : (kind == "web" ? G.webs : (kind == "puddle" ? G.puddles : G.houses)));
        }
        // [k_v31.js]
        public static float nearestTrap(O_cam e, float r)
        {
Ent b=null;var bd=r;
foreach(var o in trapList()){var d=dxy(e.x,e.y,o.x,o.y);if(o.kind == "web"){foreach(var p in (o.@ref).pts){d=Mathf.Min(d,dxy(e.x,e.y,p.x,p.y));}}if(d < bd){bd=d;b=o;}}
return b;
        }
        // [k_v31.js]
        public static float countTrapsNear(O_cam e, float r)
        {
return jlen(trapList().WhereL((o)=>dxy(e.x,e.y,o.x,o.y) < r));
        }
        // [k_v31.js]
        public static bool trapAlive(Ent o)
        {
return (!(!jt(o)) && trapArr(o.kind).IndexOf(o.@ref) >= 0);
        }
        // [k_v31.js]
        public static bool removeTrap(Ent o, Jump s)
        {
var L=trapArr(o.kind);
var i=L.IndexOf(o.@ref);
if(i < 0){return false;}
L.Splice(i,1);
G.fx.Add(new Fx{type="ring",x=o.x,y=o.y,t=0,col="#9fe8ff",r=40});
AU.click();
if(s == G.you){G.stats.traps++;if(s.ch.id == "rosa"){G.stats.trapCoins+=5;G.fx.Add(new Fx{type="coin",x=o.x,y=o.y - 10,t=0});}toast(((o.kind == "web" ? "Паутина убрана" : (o.kind == "puddle" ? "Лужа убрана" : (o.kind == "house" ? "Домик убран" : "Капкан обезврежен")))) + ((s.ch.id == "rosa" ? " · +5 монет" : "")),1200);}
if(o.kind == "web"){alertKillers("spinner",o.x,o.y,s.ch.name + " срывает твою паутину!");}
if(((o.kind == "house" && jt(G.houseAlert)) && G.houseAlert.h == o.@ref)){G.houseAlert=null;}
G.hazT=0;
return true;
        }
        // [k_v31.js]
        public static float rosaSweep(O_kSeen s)
        {
float n=0;
foreach(var o in trapList()){if(dxy(s.x,s.y,o.x,o.y) < 170){if(jt(removeTrap(o,s))){n++;}}}
if(jt(n)){G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#f0c23a",r=170});AU.heal();msg(s.ch.name + ": «Генеральная уборка!» Убрано ловушек: " + n,"#f0c23a");}
return n;
        }
        // [k_v31.js]
        public static List<float> farthestTile(float sx, float sy)
        {
var dist2=(new Int16Array(NT)).fill(-1);
var q=new[]{I(sx,sy)};
dist2[q[0]]=0;
float h=0;
while(h < jlen(q)){var c=q[h++];var x=c % MW;var y=((int)((float)c / MW));foreach(var (dx,dy) in new[]{new float[]{1,0},new float[]{-1,0},new float[]{0,1},new float[]{0,-1}}){var nx=x + dx;var ny=y + dy;if(!jt(walkT(nx,ny))){continue;}var j=I(nx,ny);if(dist2[j] >= 0){continue;}dist2[j]=dist2[c] + 1;q.Add(j);}}
var cand=q.WhereL((j)=>(((tiles[j] == 0 && !jt(objAt[j])) && j % MW > 2) && j % MW < MW - 3));
cand.SortJ((a,b)=>dist2[b] - dist2[a]);
var top=jslice(cand,0,Mathf.Max(1,Mathf.Floor(jlen(cand) * 0.04f)));
var j=pick(top);
return (j == null ? null : new[]{j % MW,((int)((float)j / MW))});
        }
        // [k_v31.js]
        public static bool openPortal(Killer s)
        {
var ax=s.x + Mathf.Cos(s.face) * 36;var ay=s.y + Mathf.Sin(s.face) * 36;
if((jt(solidT(Mathf.Floor((float)ax / TS),Mathf.Floor((float)ay / TS))) || !jt(clearPath(s.x,s.y,ax,ay,4)))){ax=s.x;ay=s.y;}
var f=farthestTile(Mathf.Floor((float)s.x / TS),Mathf.Floor((float)s.y / TS));
if(!jt(f)){if(s == G.you){toast("Порталу некуда вести");}return false;}
G.portals=G.portals.WhereL((p)=>p.by != s);
var P=new O_P{a=new O_a{x=ax,y=ay},b=new O_b{x=f[0] * TS + 16,y=f[1] * TS + 16},t=0,life=10,by=s};
G.portals.Add(P);
if((ax == s.x && ay == s.y)){s.portalLock=P;}
AU.tone(520,0.5f,"sine",0.14f,new JO{{"slide",1040}});
AU.tone(780,0.6f,"triangle",0.08f,new JO{{"delay",0.1f},{"slide",1560}});
G.fx.Add(new Fx{type="ring",x=ax,y=ay,t=0,col="#c89aff",r=60});
msg(s.ch.name + " " + gw(s,"открыл","открыла") + " портал! (10 с)","#d8b0ff");
if(jt(s.bot)){s.ai.portalGo=new O_portalGo{x=ax,y=ay,t=G.t + 3};}
if(s == G.you){toast("Портал открыт на 10 с — шагни в него! Аниматроники тоже могут пройти",2000);}
return true;
        }
        // [k_v31.js]
        public static void usePortals(Ent e)
        {
if(!jt(jlen(G.portals))){return;}
if(jt(e.portalLock)){var P=e.portalLock;if((G.portals.IndexOf(P) < 0 || (dxy(e.x,e.y,P.a.x,P.a.y) > 34 && dxy(e.x,e.y,P.b.x,P.b.y) > 34))){e.portalLock=null;}else {return;}}
foreach(var P in G.portals){if(P.t < 0.3f){continue;}float from=null;string to=null;if(dxy(e.x,e.y,P.a.x,P.a.y) < 18){from=P.a;to=P.b;}else {if(dxy(e.x,e.y,P.b.x,P.b.y) < 18){from=P.b;to=P.a;}}if(!jt(from)){continue;}G.fx.Add(new Fx{type="puff",x=e.x,y=e.y,t=0});e.x=to.x;e.y=to.y;e.portalLock=P;G.fx.Add(new Fx{type="ring",x=to.x,y=to.y,t=0,col="#c89aff",r=50});AU.tone(900,0.25f,"sine",0.12f * Mathf.Max(vAt(from.x,from.y,500),vAt(to.x,to.y,500)),new JO{{"slide",300}});if(e.kind == 's'){e.portalFrom=new O_portalFrom{x=from.x,y=from.y,t=G.t};if(e == G.you){G.stats.portals++;}if(jt(e.bot)){e.ai.path=null;}}else {msg(kName(e) + " прошёл через портал!","#d8b0ff");if(jt(e.bot)){e.ai.path=null;e.ai.portalChase=null;}if(jt(e.carry)){e.carry.x=e.x;e.carry.y=e.y;}}if(e == G.you){G.cam.x=e.x;G.cam.y=e.y;}return;}
        }
        // [k_v31.js]
        public static float mudFactor(O_cam s)
        {
if((!jt(G) || (!jt(jlen(G.puddles)) && !jt(jlen(G.mud))))){return 1;}
foreach(var p in G.puddles){if((p.t > 0.4f && dxy(s.x,s.y,p.x,p.y) < 30)){return 0.55f;}}
foreach(var m in G.mud){if(dxy(s.x,s.y,m.x,m.y) < 13){return 0.68f;}}
return 1;
        }
        // [k_v31.js]
        public static bool hazLine(float x1, float y1, Cv x2, float y2)
        {
if((!jt(G) || !jt(G.hazAny))){return false;}
var d=dxy(x1,y1,x2,y2);
var n=Mathf.Ceil(d / 16f);
for(int i=1;i <= n;i++){var x=x1 + (float)((x2 - x1) * i) / n;var y=y1 + (float)((y2 - y1) * i) / n;var j=I(Mathf.Floor((float)x / TS),Mathf.Floor((float)y / TS));if(HAZ[j] > 0){return true;}}
return false;
        }
        // [k_v31.js]
        public static void rebuildHaz()
        {
HAZ.fill(0);
var any=false;
void add(float x,float y,float r,float v){var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);var R=Mathf.Ceil((float)r / TS);for(var yy=ty - R;yy <= ty + R;yy++){for(var xx=tx - R;xx <= tx + R;xx++){if(!jt(inB(xx,yy))){continue;}var d=dxy(x,y,xx * TS + 16,yy * TS + 16);if(d > r){continue;}var j=I(xx,yy);HAZ[j]=Mathf.Max(HAZ[j],v * (1 - (float)d / (r + TS)));any=true;}}}
foreach(var tn in G.tents){add(tn.x,tn.y,90,40);}
foreach(var w in G.webs){foreach(var p in w.pts){add(p.x,p.y,8,10);}}
foreach(var p in G.puddles){add(p.x,p.y,24,4);}
G.hazAny=any;
        }
        // [k_v31.js]
        public static float nearestDoorway(O_cam e, float r)
        {
object b=null;var bd=r;
foreach(var D in DOORWAYS){foreach(var p in D.pts){var d=dxy(e.x,e.y,p.x,p.y);if(d < bd){bd=d;b=D;}}}
return b;
        }
        // [k_v31.js]
        public static bool placeTent(Killer k)
        {
if(jt(jlen(G.tents))){if(!jt(k.bot)){toast("Шатёр уже стоит — только один за раз");}return false;}
var x=k.x + Mathf.Cos(k.face) * 34;var y=k.y + Mathf.Sin(k.face) * 34;
bool ok(float x,float y){var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);return ((jt(inB(tx,ty)) && tiles[(int)(I(tx,ty))] == 0) && !jt(objAt[(int)(I(tx,ty))]));}
if((!jt(ok(x,y)) || !jt(clearPath(k.x,k.y,x,y,6)))){x=k.x;y=k.y;}
if((jt(inStage(x,y)) || jt(G.gates.Any((g)=>dxy(x,y,g.lx,g.ly) < 140)))){if(!jt(k.bot)){toast("Здесь шатёр не поставить (сцена или выход рядом)");}return false;}
if(jt(G.surv.Any((s)=>(s.state == "normal" && dxy(s.x,s.y,x,y) < 60)))){if(!jt(k.bot)){toast("Слишком близко к выжившему");}return false;}
var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);
x=tx * TS + 16;
y=ty * TS + 16;
G.tents.Add(new O_tents_e{x=x,y=y,t=0,life=45,occ=new List<object>()});
G.hazT=0;
AU.tone(392,0.3f,"triangle",0.12f);
AU.tone(523,0.3f,"triangle",0.12f,new JO{{"delay",0.18f}});
AU.tone(659,0.5f,"triangle",0.12f,new JO{{"delay",0.36f}});
G.fx.Add(new Fx{type="confetti",x=x,y=y,t=0});
msg("Hippo поставил шатёр «Счастливый день»! Не подходите!","#ff8ad0");
if(!jt(k.bot)){toast("Шатёр стоит 45 с. Занеси пойманного внутрь или жди гостей",2000);}
return true;
        }
        // [k_v31.js]
        public static void putInTent(Killer k, float tn)
        {
var s=k.carry;
if(!jt(s)){return;}
k.carry=null;
enterTent(s,tn);
k.ai.toTent=false;
        }
        // [k_v31.js]
        public static void enterTent(Surv s, O_tents_e tn)
        {
if((s.state == "dead" || s.state == "escaped")){return;}
if(jt(s.hide)){s.hide.occ=null;s.hide=null;}
s.state="tent";
s.tent=tn;
s.act=null;
s.repairing=null;
s.sprint=false;
s.x=tn.x;
s.y=tn.y;
s.cocoon=0;
tn.occ.Add(s);
if(jt(s.bot)){s.ai.repairGen=null;s.tentT=rnd(6,9);s.tentWin=random() < 0.55f + 0.25f * G.diff.sSmart;}
AU.laugh(Mathf.Max(0.3f,vAt(tn.x,tn.y,700)));
AU.musicBoxNote(523,0.08f);
msg(s.ch.name + " в шатре Hippo! Лабиринт с бегемотиками…","#ff8ad0");
if(s == G.you){((S_("toast")).classList).remove("on");clearTimeout(toast._t);openMinigame("tent",null);G.shake=0.4f;vib(120);}
        }
        // [k_v31.js]
        public static void updateTentSurv(Surv s, float dt)
        {
if((!jt(s.tent) || G.tents.IndexOf(s.tent) < 0)){exitTent(s,false);return;}
s.x=s.tent.x;
s.y=s.tent.y;
if(s == G.you){if(!jt(MG)){openMinigame("tent",null);}return;}
s.tentT-=dt;
if(s.tentT <= 0){tentResult(s,s.tentWin);}
        }
        // [k_v31.js]
        public static void exitTent(Surv s, float won)
        {
var tn=s.tent;
s.tent=null;
if(s.state != "tent"){return;}
s.state="normal";
s.hp=Mathf.Max(1,s.hp);
s.inv=2;
s.burst=1.5f;
if(jt(tn)){s.x=tn.x;s.y=tn.y + 30;resolve(s);}
if(((s == G.you && jt(MG)) && MG.type == "tent")){closeMinigame("cancel");}
        }
        // [k_v31.js]
        public static void tentResult(Surv s, float win)
        {
var tn=s.tent;
if((!jt(tn) || s.state != "tent")){return;}
var i=tn.occ.IndexOf(s);
if(i >= 0){tn.occ.Splice(i,1);}
if(jt(win)){exitTent(s,true);msg(s.ch.name + " " + gw(s,"выбрался","выбралась") + " из лабиринта! Шатёр сложился","#7fffd0");if(s == G.you){G.stats.tentEsc++;toast("Ты выбрался из шатра! Шатёр сложился",2000);}foreach(var o in jslice(tn.occ)){tn.occ.Splice(tn.occ.IndexOf(o),1);o.tent=tn;exitTent(o,true);}var j=G.tents.IndexOf(tn);if(j >= 0){G.tents.Splice(j,1);}G.fx.Add(new Fx{type="dust",x=tn.x,y=tn.y,t=0});G.fx.Add(new Fx{type="confetti",x=tn.x,y=tn.y,t=0});G.hazT=0;jpop(AU);}else {s.tent=null;s.x=tn.x;s.y=tn.y;s.state="normal";elimSurv(s,"tent");if(s == G.you){G.elimScreen=new O_elimScreen{t=0,why="tent"};}AU.laugh(Mathf.Max(0.3f,vAt(tn.x,tn.y,700)));}
        }
        // [k_v31.js]
        public static void throwProj(O_sils_e k, string kind)
        {
var sp=(kind == "axe" ? 470 : 380);var range=(kind == "axe" ? 440 : 360);
var a=k.face;
G.proj.Add(new O_proj_e{kind=kind,x=k.x + Mathf.Cos(a) * 16,y=k.y + Mathf.Sin(a) * 16,vx=Mathf.Cos(a) * sp,vy=Mathf.Sin(a) * sp,d=0,range=range,by=k,rot=0});
AU.whoosh();
if(kind == "web"){AU.tone(260,0.2f,"sawtooth",0.06f,new JO{{"slide",120}});}
        }
        // [k_v31.js]
        public static bool v31Power__0(Killer k)
        {
var id=k.ch.id;
if(id == "hippo86"){if(jt(k.carry)){return false;}throwProj(k,"axe");k.swing=0.3f;if(!jt(k.bot)){toast("Топор брошен!",800);}return true;}
if(id == "spinner"){if(jt(k.carry)){return false;}throwProj(k,"web");return true;}
if(id == "grimy"){if(jt(G.puddles.Any((p)=>dxy(p.x,p.y,k.x,k.y) < 60))){if(!jt(k.bot)){toast("Лужа уже рядом");}return false;}G.puddles.Add(new O_puddles_e{x=k.x,y=k.y,t=0,by=k});if(jlen(G.puddles) > 2){jshift(G.puddles);}G.hazT=0;AU.noise(0.5f,0.12f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"f",240},{"q",0.8f}});G.fx.Add(new Fx{type="mud",x=k.x,y=k.y,t=0});if(!jt(k.bot)){toast("Грязевая лужа (" + jlen(G.puddles) + "/2). Встань в лужу и жми «Нырнуть»",1600);}return true;}
if(id == "dolly"){k.count=5;G.counting=new O_counting{k=k,id=G.t,t=5};AU.tone(660,0.4f,"sine",0.1f * Mathf.Max(0.35f,vAt(k.x,k.y,700)));msg("Dolly закрыла глаза и считает до пяти… Замри или спрячься!","#bfe8ff");if(!jt(k.bot)){toast("Считаешь до 5… кто будет двигаться — попадётся",1600);}return true;}
if(id == "catdog"){var p=k.partner;if(((!jt(p) || jt(p.gone)) || k.mergeT > 0)){return false;}if(jt(p.carry)){if(!jt(k.bot)){toast("Вторая половина несёт пойманного");}return false;}G.fx.Add(new Fx{type="puff",x=p.x,y=p.y,t=0});p.gone=true;p.x=k.x;p.y=k.y;k.mergeT=10;p.powCd=k.ch.pow.cd;AU.servo(0.8f);AU.tone(180,0.5f,"sawtooth",0.12f,new JO{{"slide",90}});G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#ffcf4a",r=70});msg("Пёс и кошка соединились!","#ffcf4a");if(!jt(k.bot)){toast("Соединение 10 с: видишь и слышишь нормально",1600);}return true;}
return false;
        }
        // [k_v31.js]
        public static void cdUnmerge(Killer k)
        {
var p=k.partner;
k.mergeT=0;
if((!jt(p) || !jt(p.gone))){return;}
p.gone=false;
p.stun=0;
p.x=k.x - Mathf.Cos(k.face) * 20;
p.y=k.y - Mathf.Sin(k.face) * 20;
resolve(p);
p.ai.state="patrol";
p.ai.path=null;
p.ai.patrol=null;
G.fx.Add(new Fx{type="puff",x=p.x,y=p.y,t=0});
msg("Котопес снова разделился","#ffcf4a");
        }
        // [k_v31.js]
        public static bool cdSwitch(Killer k)
        {
var p=k.partner;
if((!jt(p) || k.powCd2 > 0)){return false;}
if((jt(p.gone) || k.mergeT > 0)){if(!jt(k.bot)){toast("Сейчас вы одно тело");}return false;}
if(jt(k.bot)){return false;}
k.bot=true;
p.bot=false;
k.ai.state="patrol";
k.ai.path=null;
k.ai.patrol=null;
p.ai.path=null;
G.you=p;
G.killer=p;
k.wantX=k.wantY=0;
k.powCd2=p.powCd2=k.ch.pow2.cd;
p.powCd=Mathf.Max(p.powCd,k.powCd);
IN.pressed=new O_pressed{};
AU.click();
toast((p.half == "cat" ? "Ты — кошка: почти слепая, но слышишь каждый шаг" : "Ты — пёс: видишь, но ничего не слышишь"),1800);
return true;
        }
        // [k_v31.js]
        public static bool cdOrder(Killer k)
        {
if((k.powCd3 > 0 || !jt(k.partner))){return false;}
k.powCd3=k.ch.pow3.cd;
k.partner.powCd3=k.ch.pow3.cd;
var o=(G.cdOrder == "follow" ? "guard" : (G.cdOrder == "guard" ? "patrol" : "follow"));
G.cdOrder=o;
if(o == "patrol"){G.cdOrderPt=new O_cdOrderPt{x=k.x,y=k.y};}
var p=k.partner;
p.ai.path=null;
p.ai.patrol=null;
if(p.ai.state != "chase"){p.ai.state="patrol";}
AU.click();
toast(((p.half == "cat" ? "Кошке" : "Псу")) + ": «" + ORDER_NAME[o] + "»" + ((o == "guard" ? " — стережёт пойманных" : (o == "patrol" ? " — ходит здесь" : ""))),1400);
return true;
        }
        // [k_v31.js]
        public static bool placeWeb(Killer k)
        {
var D=nearestDoorway(k,48);
if(!jt(D)){if(!jt(k.bot)){toast("Паутину можно натянуть только в дверном проёме");}return false;}
if(jt(G.webs.Any((w)=>w.D == D))){if(!jt(k.bot)){toast("Здесь уже есть паутина");}return false;}
G.webs.Add(new O_webs_e{D=D,x=D.x,y=D.y,pts=D.pts,t=0});
if(jlen(G.webs) > 3){jshift(G.webs);}
G.hazT=0;
AU.tone(300,0.3f,"sawtooth",0.05f,new JO{{"slide",600}});
if(!jt(k.bot)){toast("Паутина натянута (" + jlen(G.webs) + "/3)",1000);}
return true;
        }
        // [k_v31.js]
        public static bool mudDive(Ent k)
        {
var here=G.puddles.Find1((p)=>dxy(p.x,p.y,k.x,k.y) < 32);
if(!jt(here)){if(!jt(k.bot)){toast("Встань в свою грязевую лужу");}return false;}
var to=G.puddles.Find1((p)=>p != here);
if(!jt(to)){if(!jt(k.bot)){toast("Нужна вторая лужа");}return false;}
if(jt(k.carry)){if(!jt(k.bot)){toast("С пойманным не нырнуть");}return false;}
k.x=here.x;
k.y=here.y;
k.channel=k.channelMax=0.8f;
k.channelTo=new O_channelTo{x=to.x,y=to.y};
k.noInvest=true;
G.fx.Add(new Fx{type="mud",x=here.x,y=here.y,t=0});
G.fx.Add(new Fx{type="mud",x=to.x,y=to.y,t=0});
AU.noise(0.8f,0.18f * Mathf.Max(vAt(here.x,here.y,500),vAt(to.x,to.y,500)),new JO{{"f",180},{"q",0.7f}});
if(!jt(k.bot)){toast("Сквозь грязь…",800);}
return true;
        }
        // [k_v31.js]
        public static bool dollPow2(Ent k)
        {
var HA=G.houseAlert;
if(((jt(HA) && G.t < HA.until) && G.houses.IndexOf(HA.h) >= 0)){if(jt(k.carry)){if(!jt(k.bot)){toast("С пойманным не переместиться");}return false;}k.channel=k.channelMax=0.9f;k.channelTo=new O_channelTo{x=HA.h.x,y=HA.h.y + 20};k.noInvest=true;G.houseAlert=null;G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});AU.musicBoxNote(392,0.12f * Mathf.Max(0.3f,vAt(HA.h.x,HA.h.y,600)));if(jt(k.bot)){k.ai.state="investigate";k.ai.invX=HA.h.x;k.ai.invY=HA.h.y;k.ai.invT=3;}return true;}
if(jt(G.houses.Any((h)=>dxy(h.x,h.y,k.x,k.y) < 120))){if(!jt(k.bot)){toast("Домик уже рядом");}return false;}
G.houses.Add(new O_houses_e{x=k.x,y=k.y,t=0,cd=0,by=k});
if(jlen(G.houses) > 2){jshift(G.houses);}
AU.musicBoxNote(784,0.08f);
if(!jt(k.bot)){toast("Кукольный домик (" + jlen(G.houses) + "/2)",1000);}
return true;
        }
        // [k_v31.js]
        public static bool killerPower2__0(Killer k)
        {
if((!jt(k.ch.pow2) || jt(k.gone))){return false;}
if(k.ch.id == "catdog"){return cdSwitch(k);}
if(((((k.powCd2 > 0 || k.stun > 0) || k.channel > 0) || k.count > 0) || jt(k.search))){return false;}
var id=k.ch.id;
var ok=false;
if(id == "hippo86"){ok=placeTent(k);}else {if(id == "spinner"){ok=placeWeb(k);}else {if(id == "grimy"){ok=mudDive(k);}else {if(id == "dolly"){ok=dollPow2(k);}}}}
if(jt(ok)){k.powCd2=k.ch.pow2.cd;}
return ok;
        }
        // [k_v31.js]
        public static bool killerPower3__0(Killer k)
        {
if((!jt(k.ch.pow3) || jt(k.gone))){return false;}
if(k.ch.id == "catdog"){return cdOrder(k);}
return false;
        }
        // [k_v31.js]
        public static O_pow2Label_r pow2Label__0(Killer Y)
        {
var id=Y.ch.id;
if(id == "hippo86"){return new O_pow2Label_r{label=(jt(jlen(G.tents)) ? "Шатёр стоит" : "Шатёр"),off=(jlen(G.tents) > 0 || Y.powCd2 > 0),hot=(!jt(jlen(G.tents)) && Y.powCd2 <= 0)};}
if(id == "catdog"){var off=jor(jor(!jt(Y.partner),Y.partner.gone),Y.mergeT > 0);return new O_pow2Label_r{label=(Y.half == "dog" ? "Стать кошкой" : "Стать псом"),off=off,hot=false};}
if(id == "spinner"){var D=nearestDoorway(Y,48);return new O_pow2Label_r{label="Паутина " + jlen(G.webs) + "/3",off=(!jt(D) || Y.powCd2 > 0),hot=(!(!jt(D)) && Y.powCd2 <= 0)};}
if(id == "grimy"){var can=jand(jlen(G.puddles) >= 2,G.puddles.Any((p)=>dxy(p.x,p.y,Y.x,Y.y) < 32));return new O_pow2Label_r{label="Нырнуть",off=(!jt(can) || Y.powCd2 > 0),hot=(jt(can) && Y.powCd2 <= 0)};}
if(id == "dolly"){var HA=(jt(G.houseAlert) && G.t < G.houseAlert.until);return new O_pow2Label_r{label=(jt(HA) ? "К домику!" : "Домик " + jlen(G.houses) + "/2"),off=Y.powCd2 > 0,hot=(jt(HA) && Y.powCd2 <= 0)};}
return new O_pow2Label_r{label=Y.ch.pow2.name,off=Y.powCd2 > 0,hot=false};
        }
        // [k_v31.js]
        public static string v31KillerStatus__0(Killer Y)
        {
var id=Y.ch.id;string cd(float v)=>(v > 0 ? Mathf.Ceil(v) + " с" : "готов");
if(id == "hippo86"){if(jt(jlen(G.tents))){var tn=G.tents[0];return "Шатёр стоит ещё " + Mathf.Ceil(tn.life - tn.t) + " с" + ((jt(Y.carry) ? " · занеси пойманного внутрь!" : ""));}return "Топор: " + cd(Y.powCd) + " · Шатёр: " + cd(Y.powCd2);}
if(id == "catdog"){return ((Y.half == "dog" ? "Ты — пёс: не слышишь шум" : "Ты — кошка: почти не видишь, но слышишь шаги")) + " · приказ: " + ORDER_NAME[jor(G.cdOrder,"follow")];}
if(id == "spinner"){return "Паутина: " + jlen(G.webs) + "/3" + ((jt(nearestDoorway(Y,48)) ? " · проём рядом — жми «Паутина»" : " · ищи дверной проём"));}
if(id == "grimy"){return "Лужи: " + jlen(G.puddles) + "/2" + (((jlen(G.puddles) >= 2 && jt(G.puddles.Any((p)=>dxy(p.x,p.y,Y.x,Y.y) < 32))) ? " · можно нырнуть!" : ""));}
if(id == "dolly"){if((jt(G.houseAlert) && G.t < G.houseAlert.until)){return "Кто-то у кукольного домика! Жми «К домику»";}return "Домики: " + jlen(G.houses) + "/2 · Прятки: " + cd(Y.powCd);}
return "";
        }
        // [k_v31.js]
        public static void v31Surv(Surv s, float dt)
        {
if(s.state != "normal"){return;}
usePortals(s);
foreach(var tn in G.tents){var d=dxy(s.x,s.y,tn.x,tn.y);if((tn.t > 1 && d < 24)){enterTent(s,tn);return;}if(((s == G.you && d < 110) && G.t - (jor(s.tentWarn,-9)) > 6)){s.tentWarn=G.t;toast("Осторожно: шатёр Hippo! Не заходи внутрь",1500);}}
for(var i=jlen(G.webs) - 1;i >= 0;i--){var w=G.webs[i];if(w.t < 0.8f){continue;}if(jt(w.pts.Any((p)=>dxy(s.x,s.y,p.x,p.y) < 15))){G.webs.Splice(i,1);s.cocoon=4;s.act=null;s.sprint=false;G.hazT=0;if(jt(s.bot)){s.ai.repairGen=null;}AU.tone(240,0.4f,"sawtooth",0.1f,new JO{{"slide",120}});G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#e0d0ff"});msg(s.ch.name + " " + gw(s,"запутался","запуталась") + " в паутине!","#e0d0ff");alertKillers("spinner",s.x,s.y,s.ch.name + " попался в паутину!");if(s == G.you){G.shake=0.3f;vib(100);toast("Кокон! Жми кнопки, чтобы выпутаться",1400);}break;}}
foreach(var h in G.houses){if((h.t < 1.5f || h.cd > 0)){continue;}if(dxy(s.x,s.y,h.x,h.y) < 80){h.cd=15;G.houseAlert=new O_houseAlert{h=h,until=G.t + 6};jeach(new float[]{784,659,698,587,523},(f,i)=>setTimeout(()=>{if((jt(G) && jt(AU.ctx))){AU.musicBoxNote(f,0.03f + 0.12f * vAt(h.x,h.y,600));}},i * 260));alertKillers("dolly",h.x,h.y,s.ch.name + " у кукольного домика! Жми «К домику»");if(s == G.you){toast("Музыкальная шкатулка… Dolly знает, где ты",1800);}break;}}
var dl=G.killers.Find1((k)=>((k.ch.id == "dolly" && !jt(k.gone)) && dxy(k.x,k.y,s.x,s.y) < 420));
if(jt(dl)){s.whT-=dt;if(s.whT <= 0){s.whT=rnd(7,12);var real=Mathf.Atan2(dl.y - s.y,dl.x - s.x);var fa=real + ((random() < 0.5f ? -1 : 1)) * rnd(1.7f,3.0f);if(s == G.you){G.whisper=new O_whisper{a=fa,t=0,life=3,name=s.ch.name};AU.tone(1046,0.5f,"sine",0.05f,new JO{{"slide",880}});AU.tone(1318,0.6f,"sine",0.04f,new JO{{"delay",0.25f},{"slide",1046}});}else {if(jt(s.bot)){s.ai.fakeT=G.t + rnd(2,3.5f);s.ai.fx=s.x + Mathf.Cos(fa) * 200;s.ai.fy=s.y + Mathf.Sin(fa) * 200;s.ai.fakeFlee=null;if(random() < 0.6f - 0.3f * G.diff.sSmart){s.ai.repairGen=null;}}}}}
        }
        // [k_v31.js]
        public static void v31KillerPre(Killer k, float dt)
        {
k.powCd2=Mathf.Max(0,(jor(k.powCd2,0)) - dt);
k.powCd3=Mathf.Max(0,(jor(k.powCd3,0)) - dt);
if(k.mergeT > 0){k.mergeT-=dt;if(k.mergeT <= 0){cdUnmerge(k);}}
if(k.count > 0){k.count-=dt;if(jt(G.counting)){G.counting.t=k.count;}if(k.count <= 0){k.count=0;G.counting=null;dollReveal(k);}}
        }
        // [k_v31.js]
        public static void dollReveal(Killer k)
        {
float n=0;
foreach(var s in G.surv){if((s.state != "normal" || s.invis > 0)){continue;}if(dxy(s.x,s.y,k.x,k.y) > 520){continue;}if(s.movedT < 0.35f){s.revealT=8;n++;if(s == G.you){toast("Dolly увидела, как ты двигаешься!",1600);G.redFlash=0.5f;}}}
AU.tone(880,0.3f,"triangle",0.1f * Mathf.Max(0.35f,vAt(k.x,k.y,700)));
msg((jt(n) ? "Dolly открыла глаза: попались (" + n + ")!" : "Dolly открыла глаза… никто не шелохнулся"),"#bfe8ff");
if((jt(k.bot) && jt(n))){var s=((G.surv.WhereL((o)=>o.revealT > 7.5f)).SortJ((a,b)=>dist(a,k) - dist(b,k)))[0];if(jt(s)){k.ai.state="hunt";k.ai.lastX=s.x;k.ai.lastY=s.y;k.ai.huntT=6;}}
        }
        // [k_v31.js]
        public static void v31Killer(Killer k, float dt)
        {
k.noInvest=false;
if(k.ch.id == "grimy"){if(jt(k.moving)){k.mudT-=dt;if(k.mudT <= 0){k.mudT=0.22f;G.mud.Add(new O_mud_e{x=k.x - Mathf.Cos(k.face) * 10,y=k.y - Mathf.Sin(k.face) * 10,t=0});if(jlen(G.mud) > 70){jshift(G.mud);}}}if(random() < dt * 1.4f){G.fx.Add(new Fx{type="mud",x=k.x + rnd(-8,8),y=k.y + rnd(-8,8),t=0,small=1});}}
usePortals(k);
if((((((jt(k.bot) && k.ch.id == "hippo86") && jt(k.carry)) && !jt(jlen(G.tents))) && k.powCd2 <= 0) && k.ai.tentTry != k.carry)){k.ai.tentTry=k.carry;if((random() < 0.5f && !jt(inStage(k.x,k.y)))){if(jt(killerPower2(k))){k.ai.toTent=true;}}}
        }
        // [k_v31.js]
        public static void v31Update(float dt)
        {
for(var i=jlen(G.proj) - 1;i >= 0;i--){var p=G.proj[i];var st=Mathf.Max(1,Mathf.Ceil(hypot(p.vx,p.vy) * dt / 8f));var dead=false;for(int j=0;(j < st && !jt(dead));j++){p.x+=(float)(p.vx * dt) / st;p.y+=(float)(p.vy * dt) / st;p.d+=(float)(hypot(p.vx,p.vy) * dt) / st;if(jt(solidT(Mathf.Floor((float)p.x / TS),Mathf.Floor((float)p.y / TS)))){dead=true;G.fx.Add(new Fx{type=(p.kind == "axe" ? "dust" : "puff"),x=p.x,y=p.y,t=0});if(p.kind == "axe"){AU.bang(vAt(p.x,p.y,500) * 0.5f);}break;}foreach(var s in G.surv){if((s.state != "normal" || s.inv > 0)){continue;}if(dxy(p.x,p.y,s.x,s.y) < s.r + 7){dead=true;if(p.kind == "axe"){if(jt(hurtSurv(s,p.by,"axe"))){msg("Топор Hippo попал в " + s.ch.name + "!","#ffcf5a");}}else {if(jt(crossBlock(s,p.by,"web"))){}else {s.cocoon=3;s.act=null;s.sprint=false;if(jt(s.bot)){s.ai.repairGen=null;}if(((s == G.you && jt(MG)) && MG.type != "tent")){closeMinigame("hit");}G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#e0d0ff"});AU.tone(220,0.4f,"sawtooth",0.1f,new JO{{"slide",110}});msg(s.ch.name + " в паутинном коконе!","#e0d0ff");if(s == G.you){G.shake=0.3f;vib(100);}}}break;}}}p.rot+=dt * 18;if(p.d > p.range){dead=true;}if(jt(dead)){G.proj.Splice(i,1);}}
foreach(var w in G.webs){w.t+=dt;}
foreach(var p in G.puddles){p.t+=dt;}
for(var i=jlen(G.mud) - 1;i >= 0;i--){G.mud[i].t+=dt;if(G.mud[i].t > 8){G.mud.Splice(i,1);}}
foreach(var h in G.houses){h.t+=dt;h.cd=Mathf.Max(0,h.cd - dt);}
if((jt(G.houseAlert) && G.t > G.houseAlert.until)){G.houseAlert=null;}
for(var i=jlen(G.tents) - 1;i >= 0;i--){var tn=G.tents[i];tn.t+=dt;if(tn.t >= tn.life){foreach(var o in jslice(tn.occ)){exitTent(o,false);}jlen(tn.occ)=0;G.tents.Splice(i,1);G.hazT=0;G.fx.Add(new Fx{type="dust",x=tn.x,y=tn.y,t=0});msg("Шатёр Hippo сложился","#ff8ad0");}}
for(var i=jlen(G.portals) - 1;i >= 0;i--){var P=G.portals[i];P.t+=dt;if(P.t >= P.life){G.portals.Splice(i,1);G.fx.Add(new Fx{type="puff",x=P.a.x,y=P.a.y,t=0});G.fx.Add(new Fx{type="puff",x=P.b.x,y=P.b.y,t=0});}}
for(var i=jlen(G.alerts) - 1;i >= 0;i--){G.alerts[i].t+=dt;if(G.alerts[i].t > G.alerts[i].life){G.alerts.Splice(i,1);}}
if(jt(G.whisper)){G.whisper.t+=dt;if(G.whisper.t > G.whisper.life){G.whisper=null;}}
if(jt(G.elimScreen)){G.elimScreen.t+=dt;}
G.hazT-=dt;
if(G.hazT <= 0){G.hazT=0.5f;rebuildHaz();}
if((jt(AU.ctx) && jt(AU.sfx))){var want=S.set.snd * (((G.role == 'k' && jt(kDeaf(G.you))) ? 0.12f : 1));if(Mathf.Abs(AU.sfx.gain.value - want) > 0.001f){AU.sfx.gain.value=want;}}
        }
        // [k_v31.js]
        public static bool botSurvV31__0(Surv s, O_cam k, float dk, float threat, float seeK, float dt)
        {
var ai=s.ai;var D=G.diff;
if((s.ch.id == "priest" && jt(botPriest(s,k,dk,threat,seeK,dt)))){return true;}
if((s.ch.id == "musashi" && jt(botMusashi(s,k,dk,threat,seeK,dt)))){return true;}
if(((jt(G.counting) && jt(G.counting.k)) && dxy(s.x,s.y,G.counting.k.x,G.counting.k.y) < 520)){if(ai.cnt != G.counting.id){ai.cnt=G.counting.id;ai.freeze=random() < 0.45f + 0.45f * D.sSmart;}if(jt(ai.freeze)){s.wantX=s.wantY=0;s.sprint=false;return true;}}
if((jt(threat) && jt(jlen(G.portals)))){Ent best=null;float bd=170;foreach(var P in G.portals){if(P.t < 0.3f){continue;}foreach(var (e,o) in new[]{new[]{P.a,P.b},new[]{P.b,P.a}}){var d=dxy(s.x,s.y,e.x,e.y);if(((d < bd && dxy(o.x,o.y,k.x,k.y) > 400) && dxy(e.x,e.y,k.x,k.y) > d * 0.6f)){bd=d;best=e;}}}if((jt(best) && !jt(s.portalLock))){aiGo(s,best.x,best.y,dt);s.sprint=true;return true;}}
if(((ai.fakeT > G.t && !jt(threat)) && !jt(ai.repairGen))){if((!jt(ai.fakeFlee) || dxy(s.x,s.y,ai.fakeFlee.x,ai.fakeFlee.y) < 30)){ai.fakeFlee=jor(chooseFlee(s,new JO{{"x",ai.fx},{"y",ai.fy}}),new JO{{"x",s.x},{"y",s.y}});}aiGo(s,ai.fakeFlee.x,ai.fakeFlee.y,dt);s.sprint=true;return true;}
if(((s.ch.id == "rosa" && !jt(threat)) && !jt(G.power))){if((s.abCd <= 0 && countTrapsNear(s,170) >= 2)){useAbility(s);return true;}var tr=nearestTrap(s,190);if(jt(tr)){if(dxy(s.x,s.y,tr.x,tr.y) < 40){startAct(s,"disarm",tr);return true;}ai.repairGen=null;aiGo(s,tr.x,tr.y,dt);return true;}}
return false;
        }
        // [k_v31.js]
        public static bool botKillerV31__0(Ent k, float dt)
        {
var id=k.ch.id;var ai=k.ai;
if(jt(botKillerCross(k,dt))){return true;}
if((((id == "catdog" && jt(k.partner)) && !jt(k.partner.bot)) && !jt(k.partner.gone))){var p=k.partner;var o=jor(G.cdOrder,"follow");var busy=jor(ai.state == "chase",G.surv.Any((s)=>killerSees(k,s)));if(o == "follow"){k.patrolPt=null;if((!jt(busy) && !jt(G.surv.Any((s)=>(s.state == "downed" && dist(s,k) < 140))))){ai.state="patrol";var d=dist(k,p);if(d > 70){aiGo(k,p.x - Mathf.Cos(p.face) * 36,p.y - Mathf.Sin(p.face) * 36,dt);return true;}k.wantX=k.wantY=0;turnTo(k,p.face,4,dt);return true;}}else {if(o == "guard"){var caught=G.surv.WhereL((s)=>(s.state == "stage" || s.state == "tent"));var gp=(jt(jlen(caught)) ? nearestBy(caught,k,1e9f) : new JO{{"x",STAGE_TGT[0] * TS + 16},{"y",STAGE_TGT[1] * TS + 16}});k.patrolPt=new O_patrolPt{x=gp.x,y=gp.y};if((!jt(busy) && dist(k,gp) > 200)){ai.state="patrol";aiGo(k,gp.x,gp.y,dt);return true;}}else {if(o == "patrol"){var gp=jor(G.cdOrderPt,new JO{{"x",p.x},{"y",p.y}});k.patrolPt=gp;if((!jt(busy) && dxy(k.x,k.y,gp.x,gp.y) > 360)){ai.state="patrol";aiGo(k,gp.x,gp.y,dt);return true;}}}}}else {if(id == "catdog"){k.patrolPt=null;}}
if(((((id == "hippo86" && k.powCd2 <= 0) && !jt(jlen(G.tents))) && ai.state != "chase") && !jt(k.carry))){var g=nearestBy(G.gens,k,170,(g)=>(!jt(g.done) && g.prog > 0.15f));if((jt(g) && random() < dt * 0.6f)){killerPower2(k);}}
if(((((id == "spinner" && k.powCd2 <= 0) && jlen(G.webs) < 3) && ai.state != "chase") && !jt(k.carry))){var D=nearestDoorway(k,40);if((((jt(D) && !jt(G.webs.Any((w)=>w.D == D))) && !jt(G.surv.Any((s)=>(s.state == "normal" && dist(s,k) < 120)))) && random() < dt * 0.9f)){killerPower2(k);}}
if(((((id == "grimy" && k.powCd2 <= 0) && jlen(G.puddles) >= 2) && ai.state != "chase") && !jt(k.carry))){var here=G.puddles.Find1((p)=>dxy(p.x,p.y,k.x,k.y) < 32);if(jt(here)){var other=G.puddles.Find1((p)=>p != here);var t=powerTarget(k);if(dxy(other.x,other.y,t.x,t.y) + 260 < dxy(k.x,k.y,t.x,t.y)){killerPower2(k);}}else {var t=powerTarget(k);var np=nearestBy(G.puddles,k,240);if((jt(np) && jt(t))){var other=G.puddles.Find1((p)=>p != np);if((jt(other) && dxy(other.x,other.y,t.x,t.y) + 420 < dxy(k.x,k.y,t.x,t.y))){ai.state="patrol";aiGo(k,np.x,np.y,dt);return true;}}}}
if(((id == "dolly" && !jt(k.carry)) && ai.state != "chase")){if((((jt(G.houseAlert) && G.t < G.houseAlert.until) && k.powCd2 <= 0) && dxy(k.x,k.y,G.houseAlert.h.x,G.houseAlert.h.y) > 200)){killerPower2(k);return true;}if((k.powCd2 <= 0 && jlen(G.houses) < 2)){var g=nearestBy(G.gens,k,150,(g)=>!jt(g.done));if(((jt(g) && !jt(G.houses.Any((h)=>dxy(h.x,h.y,k.x,k.y) < 300))) && random() < dt * 0.7f)){killerPower2(k);}}}
if((((((((((id == "catdog" && k.half == "dog") && jt(k.partner)) && jt(k.partner.bot)) && k.powCd <= 0) && ai.state == "chase") && jt(ai.tgt)) && dist(k,ai.tgt) < 240) && !jt(k.partner.carry)) && random() < dt * 0.7f)){killerPower(k);}
return false;
        }
        // [k_v31.js]
        public static bool botChaseV31(Killer k, O_cam t, float d, float dt)
        {
var id=k.ch.id;
void lead(){var tt=(float)d / ((id == "hippo86" ? 470 : 380));k.face=Mathf.Atan2(t.y + (jor(k.ai.lastVY,0)) * tt * 30 - k.y,t.x + (jor(k.ai.lastVX,0)) * tt * 30 - k.x);}
if(((((id == "hippo86" && d > 80) && d < 380) && jt(clearPath(k.x,k.y,t.x,t.y,6))) && random() < dt * 2.5f)){lead();return killerPower(k);}
if(((((id == "spinner" && d > 70) && d < 300) && jt(clearPath(k.x,k.y,t.x,t.y,6))) && random() < dt * 2.5f)){lead();return killerPower(k);}
if(((id == "grimy" && d < 150) && random() < dt * 0.8f)){killerPower(k);return false;}
if(((id == "dolly" && d > 260) && random() < dt * 0.3f)){return killerPower(k);}
return false;
        }
        // [k_v31.js]
        public static void botPatrolV31(Killer k, float dt)
        {
var id=k.ch.id;var ai=k.ai;
if((id == "grimy" && !jt(k.carry))){var g=nearestBy(G.gens,k,130,(g)=>!jt(g.done));if(((jt(g) && !jt(G.puddles.Any((p)=>dxy(p.x,p.y,g.x,g.y) < 220))) && random() < dt * 0.8f)){killerPower(k);}}else {if((((id == "dolly" && ai.noSeeT > 3) && jt(G.surv.Any((s)=>(s.state == "normal" && dist(s,k) < 460)))) && random() < dt * 0.5f)){killerPower(k);}else {if((((((id == "catdog" && k.half == "dog") && jt(k.partner)) && jt(k.partner.bot)) && ai.noSeeT > 20) && random() < dt * 0.05f)){killerPower(k);}}}
        }
    }
}
