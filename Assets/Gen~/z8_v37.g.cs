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
        // [z8_v37.js]
        public static O_KR KR=new O_KR{CALL_T=3,ST_T=6,SCARE_R=52,SCARE_T=1.5f,POSE=0.15f,POSE_MAX=4};
        // [z8_v37.js]
        public static O_SZ SZ=new O_SZ{N=4,LIFE=60,SPD=430,RANGE=340,RATE=0.02f,CAP=0.20f,SLOW=0.97f,SLOW_MIN=0.92f,HOP=1.12f,HOP_DRAIN=0.25f,HOP_REGEN=0.08f,D2=1.2f,PULL_T=3};
        // [z8_v37.js]
        public static O_E1 E1=new O_E1{RAMP=0.012f,MAX=0.18f,BLEED=25};
        // [z8_v37.js]
        public static O_PI_ PI_=new O_PI_{CAP=4,COOK_T=6,EAT_T=3,CAUL_HP=4,POIS_STEP=7};
        // [z8_v37.js]
        public static O_ST_KNIFE ST_KNIFE=new O_ST_KNIFE{CD=20,SPD=440,RANGE=360};
        // [z8_v37.js]
        public static bool isKrik(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "krik")));
        }
        // [z8_v37.js]
        public static bool isSuz(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "suzuya")));
        }
        // [z8_v37.js]
        public static bool is001(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "e001")));
        }
        // [z8_v37.js]
        public static bool isSpring(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "springtrap")));
        }
        // [z8_v37.js]
        public static bool isArima(Jump k)
        {
return !(!((jt(isSpring(k)) && k.ch.skinId == "x_springtrap_arima")));
        }
        // [z8_v37.js]
        public static bool isPierre(Killer s)
        {
return !(!((((jt(s) && s.kind == 's') && jt(s.ch)) && s.ch.id == "pierre")));
        }
        // [z8_v37.js]
        public static List<string> MY_CH=new List<string>{"isoup","ipull","cook"};
        // [z8_v37.js]
        public static bool isMyChan(ItemSlot c)
        {
return !(!((jt(c) && jt(MY_CH.Contains(c.type)))));
        }
        // [z8_v37.js]
        public static float isAnyItemChan(Cv c)
        {
return jor(isItemChan(c),isMyChan(c));
        }
        // [z8_v37.js]
        public static O_v37 v37G()
        {
if(!jt(G.v37)){G.v37=new O_v37{proj=new List<O_proj_e>{},drops=new List<O_drops_e>{},ings=new List<O_ings_e>{},caul=null,rings=new List<O_rings_e>{},scares=new List<object>()};G.v37stats=new O_v37stats{calls=0,stealth=0,scares=0,daggers=0,dagHits=0,pulls=0,knives=0,knifeHits=0,soups=0,ingr=0,caulBreak=0,cooked=""};}
return G.v37;
        }
        // [z8_v37.js]
        public static bool isSoup(float t)
        {
return ((t == "soup_g" || t == "soup_i") || t == "soup_b");
        }
        // [z8_v37.js]
        public static Dictionary<string,O_ING_e> ING=new Dictionary<string,O_ING_e>{{"mush",new O_ING_e{n="Гриб",r=0,col="#d8c0a0"}},{"pot",new O_ING_e{n="Картошка",r=0,col="#c8a060"}},{"meat",new O_ING_e{n="Мясо",r=1,col="#c85050"}},{"cab",new O_ING_e{n="Капуста",r=1,col="#8ac860"}},{"gar",new O_ING_e{n="Чеснок",r=1,col="#f0ece0"}},{"beet",new O_ING_e{n="Свёкла",r=1,col="#a01a4a"}}};
        // [z8_v37.js]
        public static bool freeTile(float tx, float ty)
        {
return ((jt(inB(tx,ty)) && tiles[(int)(I(tx,ty))] == 0) && !jt(objAt[(int)(I(tx,ty))]));
        }
        // [z8_v37.js]
        public static List<object> farFloor(O_cfg from, float minD, float tries)
        {
List<object> best=null;float bs=-1;
for(int i=0;i < (jor(tries,40));i++){var (x,y)=randomFloor();if(!jt(freeTile(x,y))){continue;}var d=/*apply*/Math.min(from.SelectL((p)=>hypot(x - p[0],y - p[1])));if(d >= minD){return new float[]{x,y};}if(d > bs){bs=d;best=new float[]{x,y};}}
return jor(best,randomFloor());
        }
        // [z8_v37.js]
        public static float seededFloor(float seed)
        {
var L=new List<object>();
for(int y=0;y < MH;y++){for(int x=0;x < MW;x++){if(jt(freeTile(x,y))){L.Add(new float[]{x,y});}}}
if(!jt(jlen(L))){return randomFloor();}
float h=2166136261;
foreach(var ch in jstr(seed)){h^=ch.charCodeAt(0);h=Math.imul(h,16777619);}
return L[(int)((h >>> 0) % jlen(L))];
        }
        // [z8_v37.js]
        public static void piSetup()
        {
var E=v37G();
E.ings=new List<O_ings_e>{};
E.caul=null;
if((!jt(G.surv.Any(isPierre)) || jt(G.ev))){return;}
var sp=new[]{SURV_SPAWN[0],KILL_SPAWN};
var ct=farFloor(sp,8,60);
E.caul=new O_caul{x=ct[0] * TS + 16,y=ct[1] * TS + 16,hp=PI_.CAUL_HP,max=PI_.CAUL_HP,@in=new List<object>{},used=false,soup="",hitT=-9,t=0};
var used=new float[]{ct};
void put(string type){var p=farFloor(used,5,40);used.Add(p);E.ings.Add(new O_ings_e{type=type,x=p[0] * TS + 16,y=p[1] * TS + 16,t=random() * 6});}
jeach(new string[]{"mush","mush","mush","pot","pot","meat","cab","gar"},put);
var b=seededFloor("beet|" + ((typeof_(CUR_MAP) == "string" ? CUR_MAP : jor(jor(jand(CUR_MAP,CUR_MAP.id),S.lastMap),"x"))));
if(hypot(b[0] - ct[0],b[1] - ct[1]) < 4){b=farFloor(used,6,40);}
E.ings.Add(new O_ings_e{type="beet",x=b[0] * TS + 16,y=b[1] * TS + 16,t=0,beet=true});
        }
        // [z8_v37.js] patch 2
        public static float newRound__2()
        {
var r=newRound__1();
try{G.v37=null;v37G();piSetup();}catch(System.Exception e){console.error(e);}
return r;
        }
        // [z8_v37.js]
        public static string piRecipe(float L)
        {
var rare=jlen(L.WhereL((t)=>ING[t].r));var simple=jlen(L) - rare;var beet=L.Contains("beet");
if((jt(beet) && rare >= 4)){return "soup_b";}
if(jlen(L) >= 3){return "soup_i";}
if(jlen(L) >= 2){return "soup_g";}
return "";
        }
        // [z8_v37.js]
        public static float piNearCaul(float s)
        {
var C=jand(G.v37,G.v37.caul);
return (((jt(C) && C.hp > 0) && dist(s,C) < 58) ? C : null);
        }
        // [z8_v37.js]
        public static bool piAbility(Ent s)
        {
var C=piNearCaul(s);
var E=v37G();
s.v37bag=jor(s.v37bag,new List<object>());
if(!jt(C)){if(s == G.you){toast(((jt(E.caul) && E.caul.hp <= 0) ? "Котёл сломан…" : "Подойди к большому котлу (значок на краю экрана)"),1400);}return false;}
if(jt(C.used)){if(s == G.you){toast("Котёл уже сварил суп в этой ночи",1200);}return false;}
if(jt(jlen(s.v37bag))){var n=Mathf.Min(jlen(s.v37bag),6 - jlen(C.@in));if(n <= 0){if(s == G.you){toast("Котёл полон",900);}return false;}(C.@in).AddRange(s.v37bag.Splice(0,n));AU.tone(220,0.25f,"sine",0.1f * Mathf.Max(0.3f,vAt(C.x,C.y,500)));AU.noise(0.25f,0.08f,new JO{{"f",600},{"q",0.8f}});G.fx.Add(new Fx{type="ring",x=C.x,y=C.y,t=0,col="#ffcf8a",r=30});if(s == G.you){var r=piRecipe(C.@in);toast("В котле: " + string.Join(", ",(C.@in).SelectL((t)=>ING[t].n)) + ((jt(r) ? " → можно варить «" + ITEMS[r].name + "»" : "")),2200);}return true;}
if(jlen(C.@in) < 2){if(s == G.you){toast("Нужно хотя бы 2 ингредиента",1200);}return false;}
s.chan=new Chan{type="cook",t=0,dur=PI_.COOK_T,beat=0,c=C};
s.act=null;
s.sprint=false;
if((jt(s.bot) && jt(s.ai))){s.ai.repairGen=null;}
if(s == G.you){toast("Варишь суп… " + PI_.COOK_T + " с. Не двигайся!",1500);}
return true;
        }
        // [z8_v37.js] patch 1
        public static bool useAbility__1(Surv s)
        {
if(jt(isPierre(s))){if((((s.abCd > 0 || s.state != "normal") || s.cocoon > 0) || jt(s.chan))){return false;}var ok=piAbility(s);if(jt(ok)){s.abCd=s.ch.abil.cd;}return ok;}
return useAbility__0(s);
        }
        // [z8_v37.js]
        public static void piCookDone(Jump s, O_8 c)
        {
var C=c.c;
if(((!jt(C) || C.hp <= 0) || jt(C.used))){return;}
var sp=piRecipe(C.@in);
if(!jt(sp)){return;}
C.used=true;
C.soup=sp;
var E=v37G();
G.items.Add(new Item{type=sp,uses=1,x=C.x + rnd(-14,14),y=C.y + 18});
G.v37stats.soups++;
G.v37stats.cooked=sp;
if(s == G.you){G.stats.soups=(jor(G.stats.soups,0)) + 1;}
if(jt(AU.chime)){AU.chime();}
G.fx.Add(new Fx{type="ring",x=C.x,y=C.y,t=0,col=(sp == "soup_b" ? "#ff5a7a" : "#ffe0a0"),r=46});
msg(s.ch.name + " сварил «" + ITEMS[sp].name + "»!","#ffd8a0");
if(s == G.you){toast("Готово: «" + ITEMS[sp].name + "». Суп стоит у котла — возьми его или оставь союзнику",2400);}
        }
        // [z8_v37.js]
        public static bool piHitCaul(Killer k)
        {
var C=jand(G.v37,G.v37.caul);
if((!jt(C) || C.hp <= 0)){return false;}
if(dist(k,C) > k.r + 34){return false;}
if((!jt(k.bot) && Mathf.Abs(angDiff(k.face,Mathf.Atan2(C.y - k.y,C.x - k.x))) > 1.7f)){return false;}
C.hp--;
C.hitT=G.t;
AU.bang(Mathf.Max(vAt(C.x,C.y,650) * 0.6f,(!jt(k.bot) ? 0.4f : 0)));
G.fx.Add(new Fx{type="dust",x=C.x,y=C.y - 8,t=0});
foreach(var s in G.surv){if(((jt(s.chan) && s.chan.type == "cook") && s.chan.c == C)){chanStop(s,"hit");}}
if(C.hp <= 0){C.@in=new List<object>{};G.fx.Add(new Fx{type="puff",x=C.x,y=C.y,t=0});G.v37stats.caulBreak++;msg(kName(k) + " перевернул котёл!","#ff8a5a");if((G.role == 's' && jt(isPierre(G.you)))){toast("Котёл сломан!",1400);}}else {msg("Котёл гремит (" + C.hp + "/" + C.max + ")","#ffd0a0");}
return true;
        }
        // [z8_v37.js] patch 3
        public static bool killerAttack__3(Killer k)
        {
if(((((((((k.count > 0 || jt(k.gone)) || k.atkCd > 0) || k.stun > 0) || jt(k.carry)) || k.lunge > 0) || k.charge > 0) || k.channel > 0) || jt(k.search))){return killerAttack__2(k);}
var C=jand(G.v37,G.v37.caul);
if(((((jt(C) && C.hp > 0) && dist(k,C) < k.r + 34) && !jt(findHitTarget(k,24))) && !jt(crossInReach(k)))){if(jt(piHitCaul(k))){k.swing=0.25f;AU.whoosh();k.atkCd=1.2f;k.wipe=0.6f;return true;}}
return killerAttack__2(k);
        }
        // [z8_v37.js]
        public static float dagAlly(float s)
        {
return nearestBy(G.surv,s,58,(o)=>jand(jand((o != s && (o.state == "normal" || o.state == "downed")),o.v37dag),jlen(o.v37dag)));
        }
        // [z8_v37.js] patch 3
        public static bool useItem__3(Surv s)
        {
if((((((!jt(s) || !jt(s.item)) || jt(s.ch.noItems)) || s.state != "normal") || s.cocoon > 0) || jt(s.chan))){return useItem__2(s);}
var t=s.item.type;
if(t == "med"){var o=dagAlly(s);if(jt(o)){if(jt(s.bot)){var k=nearestKiller(s);if((((jt(k) && !jt(k.gone)) && k.stun <= 0) && dist(s,k) < 240)){return false;}}s.chan=new Chan{type="ipull",t=0,dur=SZ.PULL_T,beat=0,tgt=o};s.act=null;s.sprint=false;AU.click();if(s == G.you){toast("Вытаскиваешь кинжал из " + o.ch.name + "… 3 с",1500);}return true;}}
if(jt(isSoup(t))){if(s.hp >= s.maxHp){if(s == G.you){toast("Ты цел — суп пока не нужен",1100);}return false;}if(jt(s.bot)){var k=nearestKiller(s);if((((jt(k) && !jt(k.gone)) && k.stun <= 0) && dist(s,k) < 260)){return false;}}s.chan=new Chan{type="isoup",t=0,dur=PI_.EAT_T,beat=0,soup=t};s.act=null;s.sprint=false;AU.click();if(s == G.you){toast("Ешь «" + ITEMS[t].name + "»… 3 с",1300);}return true;}
return useItem__2(s);
        }
        // [z8_v37.js] patch 2
        public static void chanStop__2(Surv s, float why)
        {
var c=jand(s,s.chan);
if(!jt(isMyChan(c))){{chanStop__1(s,why);return;}}
s.chan=null;
if(c.type == "cook"){s.abCd=Mathf.Max(s.abCd,2);}
if(s == G.you){toast(((why == "hit" ? "Удар! " : "")) + ((c.type == "cook" ? "Суп не сварен" : (c.type == "ipull" ? "Кинжал не вытащен" : "Не доел"))),1200);}
        }
        // [z8_v37.js] patch 2
        public static void v32SurvT__2(Ent s, float dt)
        {
var c=s.chan;
if(!jt(isMyChan(c))){{v32SurvT__1(s,dt);return;}}
s.chan=null;
try{v32SurvT__1(s,dt);}finally{if(!jt(s.chan)){s.chan=c;}}
if(s.chan != c){return;}
if((((s.state != "normal" || s.cocoon > 0) || s.trapped > 0) || jt(G.over))){chanStop(s,"state");return;}
c.t+=dt;
c.beat-=dt;
if(c.beat <= 0){c.beat=(c.type == "cook" ? 0.5f : 0.7f);if(c.type == "cook"){AU.noise(0.2f,0.05f * Mathf.Max(0.2f,vAt(s.x,s.y,400)),new JO{{"f",500},{"q",0.7f}});makeNoise(s.x,s.y,140 * s.ch.stealth,"repair",s);}else {AU.tone((c.type == "isoup" ? 420 : 640),0.06f,"sine",0.04f * Mathf.Max(0.2f,vAt(s.x,s.y,300)));}}
if((c.type == "ipull" && (((!jt(c.tgt) || !jt(c.tgt.v37dag)) || !jt(jlen(c.tgt.v37dag))) || dist(c.tgt,s) > 80))){s.chan=null;if(s == G.you){toast("Кинжала уже нет",900);}return;}
if(c.t < c.dur){return;}
s.chan=null;
if(c.type == "cook"){piCookDone(s,c);return;}
if(c.type == "ipull"){var o=c.tgt;var d=jshift(o.v37dag);if(jt(d)){szDagOff(o,d,"pull");}G.v37stats.pulls++;if(s == G.you){G.stats.pulls=(jor(G.stats.pulls,0)) + 1;}msg(s.ch.name + " " + gw(s,"вытащил","вытащила") + " кинжал из " + o.ch.name,"#9fe0ff");if(s == G.you){toast("Кинжал вытащен! Аптечка цела",1300);}return;}
if(c.type == "isoup"){if((!jt(s.item) || s.item.type != c.soup)){return;}var t=c.soup;s.item=null;AU.heal();if(t == "soup_g"){s.hp=Mathf.Min(s.maxHp,s.hp + 1);s.v37slow=5;if(s == G.you){toast("Грибной суп: +1 здоровье. Ноги тяжелеют (5 с)",1600);}}else {if(t == "soup_i"){s.hp=s.maxHp;s.v37pois=new O_v37pois{floor=Mathf.Max(1,Mathf.Ceil(s.maxHp / 2f)),t=PI_.POIS_STEP};if(s == G.you){toast("Железный суп: полное здоровье… но во рту привкус железа",1800);}}else {s.hp=s.maxHp;s.v37pois=null;if(s == G.you){toast("Борщ! Полное здоровье. Шеф гордится",1600);}}}G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col=(t == "soup_b" ? "#ff6a8a" : "#ffe0a0"),r=26});}
        }
        // [z8_v37.js] patch 3
        public static void botSurv__3(Surv s, float dt)
        {
if(((jt(s) && jt(isMyChan(s.chan))) && s.state == "normal")){var k=nearestKiller(s);var dk=(jt(k) ? dist(s,k) : 1e9f);var seeK=(jt(k) ? killerVisibleTo(s,k) : false);if(((((jt(k) && !jt(k.gone)) && k.stun <= 0) && k.channel <= 0) && (dk < 150 || (jt(seeK) && dk < 240)))){chanStop(s,"flee");s.ai.fear=Mathf.Max(jor(s.ai.fear,0),3);s.ai.flee=null;}else {s.wantX=s.wantY=0;s.act=null;return;}}
{botSurv__2(s,dt);return;}
        }
        // [z8_v37.js] patch 4
        public static void botSurv__4(Surv s, float dt)
        {
try{if(((((jt(s) && s.state == "normal") && !jt(s.chan)) && !jt(s.act)) && !jt(s.hide))){var k=nearestKiller(s);var safe=jor(jor(!jt(k),k.gone),(dist(s,k) > 320 && !jt(killerVisibleTo(s,k))));if((((jt(s.item) && jt(isSoup(s.item.type))) && s.hp < s.maxHp) && jt(safe))){if(jt(useItem(s))){return;}}if(((jt(s.item) && s.item.type == "med") && jt(safe))){var o=nearestBy(G.surv,s,260,(o)=>jand(jand((o != s && (o.state == "normal" || o.state == "downed")),o.v37dag),jlen(o.v37dag)));if(jt(o)){if(dist(s,o) < 50){if(jt(useItem(s))){return;}}else {s.ai.repairGen=null;aiGo(s,o.x,o.y,dt);return;}}}if(((jt(isPierre(s)) && jt(safe)) && jt(piBot(s,dt)))){return;}}}catch(System.Exception e){console.error(e);}
{botSurv__3(s,dt);return;}
        }
        // [z8_v37.js]
        public static bool piBot(Ent s, float dt)
        {
var E=G.v37;
if((!jt(E) || !jt(E.caul))){return false;}
var C=E.caul;
s.v37bag=jor(s.v37bag,new List<object>());
if((C.hp <= 0 || jt(C.used))){return false;}
var left=jlen(E.ings);
var want=(jlen(s.v37bag) < PI_.CAP && left > 0);
var total=jlen(C.@in) + jlen(s.v37bag);
var it=(jt(want) ? nearestBy(E.ings,s,((jt(want) && total < 4) ? 900 : 420)) : null);
if(jt(it)){s.ai.repairGen=null;aiGo(s,it.x,it.y,dt);return true;}
if((jt(jlen(s.v37bag)) || jlen(C.@in) >= 2)){if(dist(s,C) < 46){if(s.abCd <= 0){useAbility(s);}s.wantX=s.wantY=0;return true;}s.ai.repairGen=null;aiGo(s,C.x,C.y,dt);return true;}
return false;
        }
        // [z8_v37.js] patch 4
        public static float survSpeed__4(Ent s)
        {
var v=survSpeed__3(s);
if((v <= 0 || s.state != "normal")){return v;}
if(s.v37slow > 0){v*=0.72f;}
if((jt(s.v37dag) && jt(jlen(s.v37dag)))){v*=Mathf.Max(SZ.SLOW_MIN,Mathf.Pow(SZ.SLOW,jlen(s.v37dag)));}
return v;
        }
        // [z8_v37.js]
        public static void szDagOff(O_cam s, O_v37dag_e d, float why)
        {
var E=G.v37;
if(jt(E)){E.drops.Add(new O_drops_e{x=s.x,y=s.y,t=0,life=4,col="#a0101a",dag=1});}
if(jt(d.by)){d.by.v37back=jor(d.by.v37back,0);}
if((why == "time" && s == G.you)){toast("Кинжал выпал",900);}
        }
        // [z8_v37.js]
        public static void v37Update(float dt)
        {
var E=v37G();
foreach(var s in G.surv){if(s.v37slow > 0){s.v37slow=Mathf.Max(0,s.v37slow - dt);}if(s.v37ring > 0){s.v37ring-=dt;s.revealT=Mathf.Max(s.revealT,0.2f);if(Mathf.Floor(s.v37ring * 4) != Mathf.Floor((s.v37ring + dt) * 4)){var v=vAt(s.x,s.y,560);AU.tone(1320,0.12f,"square",0.05f * Mathf.Max(0.1f,v));AU.tone(1560,0.12f,"square",0.04f * Mathf.Max(0.1f,v),new JO{{"delay",0.13f}});}}if(jt(s.v37pois)){if((s.state != "normal" && s.state != "downed")){if((s.state == "dead" || s.state == "escaped")){s.v37pois=null;}}else {var P=s.v37pois;P.t-=dt;if(random() < dt * 4){E.drops.Add(new O_drops_e{x=s.x + rnd(-4,4),y=s.y + rnd(-4,4),t=0,life=9,col="#6a8a2a"});}if(P.t <= 0){P.t=PI_.POIS_STEP;if((s.state == "normal" && s.hp > P.floor)){s.hp--;if(s == G.you){toast("Яд… −1 здоровье",900);G.redFlash=0.4f;}}if(s.hp <= P.floor){s.v37pois=null;}}}}if(s.v37bleed > 0){s.v37bleed-=dt;if(s.state != "normal"){if(s.state != "downed"){s.v37bleed=0;}}else {if(random() < dt * 3){E.drops.Add(new O_drops_e{x=s.x + rnd(-4,4),y=s.y + rnd(-4,4),t=0,life=8,col="#8a0a10"});}}}if((jt(s.v37dag) && jt(jlen(s.v37dag)))){if((s.state == "dead" || s.state == "escaped")){s.v37dag=new List<O_v37dag_e>{};}else {s.revealT=Mathf.Max(s.revealT,0.2f);for(var i=jlen(s.v37dag) - 1;i >= 0;i--){var d=s.v37dag[i];d.t-=dt;d.b=(jor(d.b,0)) + SZ.RATE * dt;if(d.t <= 0){s.v37dag.Splice(i,1);szDagOff(s,d,"time");}}if(random() < dt * 2.5f){E.drops.Add(new O_drops_e{x=s.x + rnd(-3,3),y=s.y + rnd(-3,3),t=0,life=6,col="#b0101a"});}}}if(((jt(isPierre(s)) && s.state == "normal") && jt(jlen(E.ings)))){s.v37bag=jor(s.v37bag,new List<object>());if(jlen(s.v37bag) < PI_.CAP){for(var i=jlen(E.ings) - 1;i >= 0;i--){var g=E.ings[i];if(dxy(s.x,s.y,g.x,g.y) < 24){E.ings.Splice(i,1);s.v37bag.Add(g.type);G.v37stats.ingr++;AU.click();G.fx.Add(new Fx{type="ring",x=g.x,y=g.y,t=0,col=ING[g.type].col,r=18});if(s == G.you){G.stats.ingr=(jor(G.stats.ingr,0)) + 1;toast("+ " + ING[g.type].n + ((jt(ING[g.type].r) ? " (редкий)" : "")) + " · в сумке " + jlen(s.v37bag) + "/" + PI_.CAP,1100);}break;}}}}}
foreach(var g in E.ings){g.t+=dt;}
if(jt(E.caul)){E.caul.t+=dt;}
for(var i=jlen(E.drops) - 1;i >= 0;i--){E.drops[i].t+=dt;if(E.drops[i].t > E.drops[i].life){E.drops.Splice(i,1);}}
if(jlen(E.drops) > 260){E.drops.Splice(0,jlen(E.drops) - 260);}
for(var i=jlen(E.scares) - 1;i >= 0;i--){E.scares[i].t+=dt;if(E.scares[i].t > 1.6f){E.scares.Splice(i,1);}}
for(var i=jlen(E.proj) - 1;i >= 0;i--){var p=E.proj[i];var st=dt * hypot(p.vx,p.vy);p.d+=st;p.rot+=dt * 16;var nx=p.x + p.vx * dt;var ny=p.y + p.vy * dt;var tx=Mathf.Floor((float)nx / TS);var ty=Mathf.Floor((float)ny / TS);if(((!jt(inB(tx,ty)) || tiles[(int)(I(tx,ty))] == 1) || p.d > p.range)){G.fx.Add(new Fx{type="spark",x=p.x,y=p.y,t=0});E.proj.Splice(i,1);continue;}p.x=nx;p.y=ny;Ent hit=null;foreach(var s in G.surv){if(((s.state != "normal" || s.inv > 0) || s.invis > 0)){continue;}if(dxy(s.x,s.y,p.x,p.y) < s.r + 7){hit=s;break;}}if(jt(hit)){E.proj.Splice(i,1);projHit(p,hit);}}
foreach(var k in G.killers){if(jt(k.gone)){continue;}if(jt(isKrik(k))){if(k.krSt > 0){k.krSt=Mathf.Max(0,k.krSt - dt);k.stepT=Mathf.Max(k.stepT,0.3f);k.servoT=Mathf.Max(k.servoT,0.5f);}else {k.servoT=Mathf.Max(k.servoT,0.5f);}var n=Mathf.Min(KR.POSE_MAX,jor(k.krDowns,0));if(n > 0){var x=dt * KR.POSE * n;k.powCd=Mathf.Max(0,k.powCd - x);k.powCd2=Mathf.Max(0,(jor(k.powCd2,0)) - x);k.powCd3=Mathf.Max(0,(jor(k.powCd3,0)) - x);}}if(jt(isSuz(k))){k.servoT=Mathf.Max(k.servoT,0.5f);if(k.suzD2 > 0){k.suzD2=Mathf.Max(0,k.suzD2 - dt);}if(k.suzSta == null){k.suzSta=1;}if(((jt(k.suzHop) && jt(k.moving)) && !jt(k.carry))){k.suzSta=Mathf.Max(0,k.suzSta - SZ.HOP_DRAIN * dt);if(k.suzSta <= 0){k.suzHop=false;if(k == G.you){toast("Выдохся — прыжки кончились",900);}}}else {if(!jt(k.suzHop)){k.suzSta=Mathf.Min(1,k.suzSta + SZ.HOP_REGEN * dt);}}if((jt(k.suzHop) && jt(k.carry))){k.suzHop=false;}}if(jt(is001(k))){k.servoT=Mathf.Max(k.servoT,0.2f);k.e1r=jor(k.e1r,0);if(((jt(k.moving) && k.wipe <= 0) && !jt(k.carry))){k.e1r=Mathf.Min(E1.MAX,k.e1r + E1.RAMP * dt);}else {if(!jt(k.moving)){k.e1r=Mathf.Max(0,k.e1r - E1.RAMP * 2 * dt);}}}}
        }
        // [z8_v37.js] patch 4
        public static void v33Update__4(float dt)
        {
v33Update__3(dt);
v37Update(dt);
        }
        // [z8_v37.js]
        public static void throwV37(Killer k, string kind)
        {
var E=v37G();
var sp=(kind == "dagger" ? SZ.SPD : ST_KNIFE.SPD);var range=(kind == "dagger" ? SZ.RANGE : ST_KNIFE.RANGE);
var a=k.face;
E.proj.Add(new O_proj_e{kind=kind,x=k.x + Mathf.Cos(a) * 16,y=k.y + Mathf.Sin(a) * 16,vx=Mathf.Cos(a) * sp,vy=Mathf.Sin(a) * sp,d=0,range=range,by=k,rot=0,a=a});
k.swing=0.3f;
AU.whoosh();
if(kind == "sword"){AU.tone(1800,0.25f,"triangle",0.05f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"slide",900}});}
        }
        // [z8_v37.js]
        public static void projHit(O_proj_e p, Ent s)
        {
var k=p.by;
G.fx.Add(new Fx{type="hit",x=s.x,y=s.y,t=0});
if(p.kind == "dagger"){s.v37dag=jor(s.v37dag,new List<object>());s.v37dag.Add(new O_v37dag_e{t=SZ.LIFE,by=k,b=0});G.v37stats.dagHits++;if((jt(k) && !jt(k.bot))){G.stats.dagHits=(jor(G.stats.dagHits,0)) + 1;}AU.tone(240,0.3f,"sawtooth",0.08f * Mathf.Max(0.3f,vAt(s.x,s.y,500)),new JO{{"slide",120}});msg("Кровавый кинжал в " + s.ch.name + "!","#ff6a7a");if(s == G.you){toast("В тебе кинжал Сузуи: ты медленнее и виден через всю карту 1 мин. Вытащить может союзник с аптечкой",2600);G.redFlash=0.5f;vib(80);}return;}
G.v37stats.knifeHits++;
hurtSurv(s,k,p.kind);
if((jt(isArima(k)) && random() < 0.5f)){arimaVoice((random() < 0.5f ? 1 : 2));}
        }
        // [z8_v37.js]
        public static bool krCall(Killer k)
        {
var L=G.surv.WhereL((s)=>((s.state == "normal" || s.state == "hidden") && !(s.v37ring > 0)));
if(!jt(jlen(L))){if(k == G.you){toast("Звонить некому",900);}return false;}
object s=null;
var hid=L.WhereL((o)=>!jt(killerSees(k,o)));
var pool=(jt(jlen(hid)) ? hid : L);
s=(pool.SortJ((a,b)=>dist(a,k) - dist(b,k)))[(jt(k.bot) ? 0 : 0)];
s.v37ring=KR.CALL_T;
s.revealT=Mathf.Max(s.revealT,KR.CALL_T);
v37G().rings.Add(new O_rings_e{s=s,t=0});
G.v37stats.calls++;
if(!jt(k.bot)){G.stats.calls=(jor(G.stats.calls,0)) + 1;}
if(jt(k.bot)){k.ai.state="hunt";k.ai.lastX=s.x;k.ai.lastY=s.y;k.ai.huntT=4;k.ai.searchedHere=false;k.ai.path=null;}
if(s == G.you){toast("📞 У тебя звонит телефон… «Привет. Ты где?»",2200);vib(new float[]{80,60,80});}else {if(k == G.you){toast("Звонок: " + s.ch.name + " (3 с ты видишь, где он)",1400);}}
msg("У " + s.ch.name + " звонит телефон…","#e8e8e8");
return true;
        }
        // [z8_v37.js]
        public static bool krStealth(Ent k)
        {
if(k.krSt > 0){return false;}
k.krSt=KR.ST_T;
G.v37stats.stealth++;
AU.noise(0.6f,0.06f * Mathf.Max(0.2f,vAt(k.x,k.y,400)),new JO{{"f",300},{"q",0.6f}});
if(k == G.you){toast("Из тени: 6 с тишины",1100);}
return true;
        }
        // [z8_v37.js]
        public static bool krBehind(O_cam k, O_sils_e s)
        {
var a=Mathf.Atan2(k.y - s.y,k.x - s.x);
return Mathf.Abs(angDiff(s.face,a)) > 1.85f;
        }
        // [z8_v37.js]
        public static float krScareTarget(O_cam k)
        {
Ent b=null;float bd=1e9f;
foreach(var s in G.surv){if(((s.state != "normal" || s.inv > 0) || s.invis > 0)){continue;}var d=dist(k,s);if(d > KR.SCARE_R + s.r){continue;}if(!jt(krBehind(k,s))){continue;}if(!jt(los(k.x,k.y,s.x,s.y))){continue;}if(d < bd){bd=d;b=s;}}
return b;
        }
        // [z8_v37.js]
        public static bool krScare(Killer k)
        {
var s=krScareTarget(k);
if(!jt(s)){if(k == G.you){toast("Подкрадись к выжившему со спины вплотную",1200);}return false;}
s.trapped=Mathf.Max(s.trapped,KR.SCARE_T);
s.act=null;
if(jt(s.chan)){chanStop(s,"hit");}
if(((jt(s.repairing) && s == G.you) && jt(MG))){closeMinigame("hit");}
k.face=Mathf.Atan2(s.y - k.y,s.x - k.x);
v37G().scares.Add(new O_scares_e{x=s.x,y=s.y,t=0});
G.v37stats.scares++;
if(!jt(k.bot)){G.stats.scares=(jor(G.stats.scares,0)) + 1;}
AU.noise(0.5f,0.22f * Mathf.Max(0.3f,vAt(s.x,s.y,600)),new JO{{"f",2600},{"slide",900},{"q",3}});
AU.tone(880,0.4f,"sawtooth",0.06f * Mathf.Max(0.3f,vAt(s.x,s.y,600)),new JO{{"slide",1760}});
msg("«Какой твой любимый фильм ужасов?» — " + s.ch.name + " " + gw(s,"застыл","застыла"),"#f0f0f0");
if(s == G.you){G.redFlash=0.6f;G.shake=0.4f;vib(new float[]{40,40,160});toast("Ты застыл от страха!",1000);}
return true;
        }
        // [z8_v37.js] patch 3
        public static float downSurv__3(float s, Ent k)
        {
var r=downSurv__2(s,k);
if(jt(isKrik(k))){k.krDowns=(jor(k.krDowns,0)) + 1;if((k == G.you && k.krDowns <= KR.POSE_MAX)){toast("Он позирует: перезарядка быстрее (+" + jround(KR.POSE * 100 * Mathf.Min(KR.POSE_MAX,k.krDowns)) + "%)",1300);}}
if(jt(isArima(k))){arimaVoice(3);}
return r;
        }
        // [z8_v37.js] patch 2
        public static float kTerrorMul__2(Ent k)
        {
if((jt(isKrik(k)) && k.krSt > 0)){return 0;}
return kTerrorMul__1(k);
        }
        // [z8_v37.js]
        public static float szOut(float k)
        {
float n=0;
foreach(var s in G.surv){if(jt(s.v37dag)){foreach(var d in s.v37dag){if(d.by == k){n++;}}}}
return n;
        }
        // [z8_v37.js]
        public static float szLeft(float k)
        {
return SZ.N - szOut(k) - jlen(v37G().proj.WhereL((p)=>(p.by == k && p.kind == "dagger")));
        }
        // [z8_v37.js]
        public static float szBonus(float k)
        {
float b=0;
foreach(var s in G.surv){if(jt(s.v37dag)){foreach(var d in s.v37dag){if(d.by == k){b+=jor(d.b,0);}}}}
return Mathf.Min(SZ.CAP,b);
        }
        // [z8_v37.js]
        public static bool szThrow(Killer k)
        {
if(jt(k.carry)){if(k == G.you){toast("С пойманным не бросить",800);}return false;}
if(szLeft(k) <= 0){if(k == G.you){toast("Все 4 кинжала в деле — ждут, пока выпадут",1200);}return false;}
throwV37(k,"dagger");
G.v37stats.daggers++;
if(!jt(k.bot)){G.stats.daggers=(jor(G.stats.daggers,0)) + 1;}
return true;
        }
        // [z8_v37.js]
        public static bool szHop(Ent k)
        {
if(jt(k.suzHop)){k.suzHop=false;if(k == G.you){toast("Прыжки выключены",600);}return true;}
if(jt(k.carry)){return false;}
if((jor(k.suzSta,0)) < 0.3f){if(k == G.you){toast("Нужно отдышаться",800);}return false;}
k.suzHop=true;
AU.tone(520,0.12f,"square",0.04f);
if(k == G.you){toast("Прыжки! +12% скорости, тратит выносливость",1000);}
return true;
        }
        // [z8_v37.js] patch 4
        public static bool killerLunge__4(Ent k)
        {
if(((((((((jt(isSuz(k)) && k.lungeCd > 0) && k.suzD2 > 0) && k.lunge <= 0) && !(k.atkCd > 0)) && k.stun <= 0) && !jt(k.carry)) && k.channel <= 0) && !jt(k.gone))){k.lunge=0.36f;k.suzD2=0;AU.whoosh();return true;}
var r=killerLunge__3(k);
if((jt(r) && jt(isSuz(k)))){k.suzD2=SZ.D2;}
return r;
        }
        // [z8_v37.js] patch 6
        public static float killerSpeed__6(Ent k)
        {
var v=killerSpeed__5(k);
if(((v <= 0 || k.lunge > 0) || k.charge > 0)){return v;}
float m=1;
if(jt(isSuz(k))){m*=1 + szBonus(k);if((jt(k.suzHop) && k.suzSta > 0)){m*=SZ.HOP;}}
if(jt(is001(k))){m*=1 + (jor(k.e1r,0));}
return v * m;
        }
        // [z8_v37.js] patch 4
        public static bool v31Power__4(float k)
        {
if(jt(isKrik(k))){return krCall(k);}
if(jt(isSuz(k))){return szThrow(k);}
if(jt(is001(k))){if(k == G.you){toast("001 — бета: умения ещё в разработке",1200);}return false;}
return v31Power__3(k);
        }
        // [z8_v37.js] patch 4
        public static bool killerPower2__4(Killer k)
        {
if(((jt(isKrik(k)) || jt(isSuz(k))) || jt(isSpring(k)))){if(((((k.stun > 0 || k.channel > 0) || jt(k.search)) || jt(k.gone)) || k.count > 0)){return false;}if(jt(isSuz(k))){return szHop(k);}if((jor(k.powCd2,0)) > 0){return false;}var ok=false;if(jt(isKrik(k))){ok=krStealth(k);}else {if(jt(k.carry)){return false;}throwV37(k,(jt(isArima(k)) ? "sword" : "knife"));G.v37stats.knives++;ok=true;if((jt(isArima(k)) && random() < 0.35f)){arimaVoice((random() < 0.5f ? 0 : 1));}}if(jt(ok)){k.powCd2=k.ch.pow2.cd;}return ok;}
return killerPower2__3(k);
        }
        // [z8_v37.js] patch 3
        public static bool killerPower3__3(Killer k)
        {
if(jt(isKrik(k))){if((((((jor(k.powCd3,0)) > 0 || k.stun > 0) || k.channel > 0) || jt(k.gone)) || jt(k.carry))){return false;}var ok=krScare(k);if(jt(ok)){k.powCd3=k.ch.pow3.cd;}return ok;}
return killerPower3__2(k);
        }
        // [z8_v37.js] patch 4
        public static float hurtSurv__4(Ent s, Ent k, string kind)
        {
var r=hurtSurv__3(s,k,kind);
if((jt(r) && jt(is001(k)))){k.e1r=0;s.v37bleed=E1.BLEED;}
return r;
        }
        // [z8_v37.js] patch 3
        public static void elimSurv__3(Ent s, float why)
        {
s.v37dag=new List<O_v37dag_e>{};
s.v37pois=null;
s.v37ring=0;
{elimSurv__2(s,why);return;}
        }
        // [z8_v37.js] patch 1
        public static O_pow2Label_r pow2Label__1(Ent Y)
        {
if(jt(isSpring(Y))){return new O_pow2Label_r{label=(jt(isArima(Y)) ? "Меч" : "Нож"),off=((jor(Y.powCd2,0)) > 0 || !(!jt(Y.carry))),hot=(!(Y.powCd2 > 0) && !jt(Y.carry))};}
if(jt(isKrik(Y))){return new O_pow2Label_r{label=(Y.krSt > 0 ? "Тень " + Mathf.Ceil(Y.krSt) : "Из тени"),off=(jor(Y.powCd2,0)) > 0,hot=!(Y.powCd2 > 0)};}
if(jt(isSuz(Y))){return new O_pow2Label_r{label=(jt(Y.suzHop) ? "Прыжки ✓" : "Прыжки"),off=((jor(Y.suzSta,0)) < 0.3f && !jt(Y.suzHop)),hot=!(!jt(Y.suzHop))};}
return pow2Label__0(Y);
        }
        // [z8_v37.js]
        public static bool botKrik(Ent k, float dt)
        {
var ai=k.ai;
if((k.stun > 0 || k.channel > 0)){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
if((((!jt(k.carry) && (jor(k.powCd3,0)) <= 0) && jt(krScareTarget(k))) && random() < dt * 6)){killerPower3(k);return false;}
if(((((!jt(k.carry) && (jor(k.powCd2,0)) <= 0) && !(k.krSt > 0)) && ((ai.state == "hunt" || ai.state == "investigate") || (jt(t) && dist(k,t) > 160))) && random() < dt * 0.8f)){killerPower2(k);}
if(((((!jt(k.carry) && k.powCd <= 0) && ai.state == "patrol") && (jor(ai.noSeeT,0)) > 5) && random() < dt * 0.5f)){killerPower(k);}
if((((jt(t) && k.krSt > 0) && dist(k,t) < 150) && (jor(k.powCd3,0)) <= 0)){var bx=t.x - Mathf.Cos(t.face) * 30;var by=t.y - Mathf.Sin(t.face) * 30;aiGo(k,bx,by,dt);return true;}
return false;
        }
        // [z8_v37.js]
        public static bool botSuz(Ent k, float dt)
        {
var ai=k.ai;
if((k.stun > 0 || k.channel > 0)){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
var d=(jt(t) ? dist(k,t) : 1e9f);
if(((((((((jt(t) && k.powCd <= 0) && !jt(k.carry)) && szLeft(k) > 0) && !((jt(t.v37dag) && jlen(t.v37dag) >= 2))) && d > 70) && d < SZ.RANGE - 40) && jt(clearPath(k.x,k.y,t.x,t.y,5))) && random() < dt * 1.2f)){var tt=(float)d / SZ.SPD;k.face=Mathf.Atan2(t.y + (jor(ai.lastVY,0)) * tt * 30 - k.y,t.x + (jor(ai.lastVX,0)) * tt * 30 - k.x);killerPower(k);return true;}
var wantHop=(((!(!jt(t)) && d > 160) && !jt(k.carry)) && (jor(k.suzSta,0)) > ((jt(k.suzHop) ? 0.05f : 0.5f)));
if(wantHop != !(!jt(k.suzHop))){killerPower2(k);}
if((((((jt(t) && k.suzD2 > 0) && k.lunge <= 0) && d < k.r + t.r + 95) && d > k.r + t.r + 18) && random() < dt * 6)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);killerLunge(k);return true;}
if(((!jt(k.carry) && ai.state != "chase") && (jor(ai.dagT,0)) < G.t)){ai.dagT=G.t + 2;var m=((G.surv.WhereL((s)=>jand(jand(s.state == "normal",s.v37dag),s.v37dag.Any((x)=>x.by == k)))).SortJ((a,b)=>dist(a,k) - dist(b,k)))[0];if((jt(m) && dist(m,k) < 600)){ai.state="hunt";ai.lastX=m.x;ai.lastY=m.y;ai.huntT=3;ai.searchedHere=false;ai.path=null;}}
return false;
        }
        // [z8_v37.js]
        public static bool botSpring(Killer k, float dt)
        {
var ai=k.ai;
if((((k.stun > 0 || k.channel > 0) || jt(k.carry)) || (jor(k.powCd2,0)) > 0)){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
if(!jt(t)){return false;}
var d=dist(k,t);
if((((d > 90 && d < ST_KNIFE.RANGE - 30) && jt(clearPath(k.x,k.y,t.x,t.y,5))) && random() < dt * 1.4f)){var tt=(float)d / ST_KNIFE.SPD;k.face=Mathf.Atan2(t.y + (jor(ai.lastVY,0)) * tt * 30 - k.y,t.x + (jor(ai.lastVX,0)) * tt * 30 - k.x);killerPower2(k);return true;}
return false;
        }
        // [z8_v37.js] patch 4
        public static bool botKillerV31__4(Killer k, float dt)
        {
if((jt(isKrik(k)) && jt(botKrik(k,dt)))){return true;}
if((jt(isSuz(k)) && jt(botSuz(k,dt)))){return true;}
if((jt(isSpring(k)) && jt(botSpring(k,dt)))){return true;}
if(((((((((!jt(k.carry) && k.ai.state != "chase") && jt(G.v37)) && jt(G.v37.caul)) && G.v37.caul.hp > 0) && !jt(G.v37.caul.used)) && jt(jlen(G.v37.caul.@in))) && dist(k,G.v37.caul) < 230) && jt(los(k.x,k.y,G.v37.caul.x,G.v37.caul.y)))){var C=G.v37.caul;if(dist(k,C) < k.r + 30){k.face=Mathf.Atan2(C.y - k.y,C.x - k.x);killerAttack(k);k.wantX=k.wantY=0;return true;}aiGo(k,C.x,C.y,dt);return true;}
return botKillerV31__3(k,dt);
        }
        // [z8_v37.js]
        public static float hideItemChans(float f)
        {
return ()=>{var hid=new List<object>();if(jt(G)){foreach(var s in G.surv){if(jt(isAnyItemChan(s.chan))){hid.Add(new[]{s,s.chan});s.chan=null;}}}try{return f(f);}finally{foreach(var (s,c) in hid){if(!jt(s.chan)){s.chan=c;}}}};
        }
        // [z8_v37.js]
        public static O_CHAN_LBL CHAN_LBL=new O_CHAN_LBL{imed=new List<string>{"Перевязка…","#ff9aa8"},itool=new List<string>{"Ящик с инструментами…","#ffd08a"},isoup=new List<string>{"Ешь суп…","#ffd8a0"},ipull=new List<string>{"Вытаскиваешь кинжал…","#9fe0ff"},cook=new List<string>{"Варишь суп…","#ffcf8a"}};
        // [z8_v37.js]
        public static void drawV37Chans(Cv c, float t, float V, float inView)
        {
foreach(var s in G.surv){var ch=s.chan;if((!jt(isAnyItemChan(ch)) || s.state != "normal")){continue;}if((jt(inView) && !jt(inView(s.x,s.y,60)))){continue;}var vis=jor((s == V || G.role == 's'),jand(G.vis,canView(G.vis,s.x,s.y)));if(!jt(vis)){continue;}var f=(float)ch.t / ch.dur;c.save();if(ch.type == "imed"){c.strokeCol="rgba(245,240,230,.9)";c.lineWidth=2.4f;for(int i=0;i < 3;i++){var a0=t * 4 + i * 2.1f;c.beginPath();c.ellipse(s.x,s.y - 2 + i * 3 - 3,11,4,0,a0,a0 + 1.6f + f * 2.4f);c.stroke();}c.fillCol="#f4f2ec";rrect(c,s.x + 9,s.y - 22,10,10,2);c.fill();c.fillCol="#e0303a";c.fillRect(s.x + 12.8f,s.y - 20.5f,2.4f,7);c.fillRect(s.x + 10.5f,s.y - 18.2f,7,2.4f);}else {if(ch.type == "itool"){c.fillCol="#c0392b";c.fillRect(s.x + 8,s.y - 20,12,7);c.fillCol="#e74c3c";c.fillRect(s.x + 8,s.y - 20,12,2);if(random() < 0.2f){G.fx.Add(new Fx{type="spark",x=s.x + 14,y=s.y - 16,t=0.3f});}}else {if(ch.type == "isoup"){c.fillCol="#5a3a24";c.beginPath();c.ellipse(s.x + 12,s.y - 14,6,3,0,0,TAU);c.fill();c.fillCol=(ch.soup == "soup_b" ? "#c8283a" : (ch.soup == "soup_i" ? "#8a9aa0" : "#c8a070"));c.beginPath();c.ellipse(s.x + 12,s.y - 14.6f,4.6f,2,0,0,TAU);c.fill();for(int i=0;i < 3;i++){var ph=(t * 0.8f + i / 3f) % 1;c.fillCol="rgba(240,240,240," + 0.5f * (1 - ph) + ")";c.beginPath();c.arc(s.x + 10 + i * 2,s.y - 18 - ph * 12,1.4f,0,TAU);c.fill();}}else {if((ch.type == "ipull" && jt(ch.tgt))){c.strokeCol="rgba(160,224,255,.8)";c.setLineDash(new float[]{3,3});c.beginPath();c.moveTo(s.x,s.y);c.lineTo(ch.tgt.x,ch.tgt.y);c.stroke();c.setLineDash(new List<object>());}}}}c.restore();var L=CHAN_LBL[ch.type];if((s != G.you || G.role != 's')){c.font="bold 9px sans-serif";c.textAlign="center";c.fillCol=L[1];c.fillText(L[0],s.x,s.y - 36);}}
        }
        // [z8_v37.js]
        public static void drawV37ChanHUD(float V)
        {
var Y=G.you;
if(((G.role != 's' || V != Y) || !jt(isAnyItemChan(Y.chan)))){return;}
var ch=Y.chan;
var f=(float)ch.t / ch.dur;
var c=ctx;
var bw=Mathf.Min(300,W * 0.4f);var bx=W / 2f - bw / 2f;var by=H * 0.66f;
var L=CHAN_LBL[ch.type];
c.textAlign="center";
c.textBaseline="middle";
c.fillCol="rgba(0,0,0,.6)";
c.fillRect(bx - 10,by - 26,bw + 20,52);
c.font="bold 14px sans-serif";
c.fillCol=L[1];
c.fillText(L[0] + " " + jfixed(Mathf.Max(0,ch.dur - ch.t),1) + " с",W / 2f,by - 12);
if(ch.type == "imed"){c.save();c.translate(bx - 2,by - 12);c.fillCol="#f4f2ec";rrect(c,-12,-7,14,14,3);c.fill();c.fillCol="#e0303a";c.fillRect(-6.5f,-5,3,10);c.fillRect(-10,-1.5f,10,3);c.restore();}
c.fillCol="rgba(255,255,255,.15)";
c.fillRect(bx,by + 2,bw,6);
c.fillCol=L[1];
c.fillRect(bx,by + 2,bw * f,6);
c.font="10px sans-serif";
c.fillCol="#aaa";
c.fillText("сдвинь джойстик, чтобы прервать",W / 2f,by + 18);
c.textBaseline="alphabetic";
        }
        public static void __init_z8_v37_js()
        {
            try{ANIME_CHARS.suzuya=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.soup_g=new O_soup_g{name="Грибной суп",uses=1,desc="Съесть (3 с): лечит одно ранение, потом 5 с замедления",col="#c8a070"};}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.soup_i=new O_soup_i{name="Железный суп",uses=1,desc="Съесть (3 с): полное лечение, но яд медленно сводит здоровье примерно до половины и оставляет след",col="#8a9aa0"};}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.soup_b=new O_soup_b{name="Борщ",uses=1,desc="Съесть (3 с): полное лечение без минусов",col="#c8283a"};}catch(Exception _ex){Debug.LogException(_ex);}
            try{KMAP.springtrap.pow2=new O_pow2{name="Нож",cd=ST_KNIFE.CD,desc="Бросает ржавый нож прямо перед собой: попадание ранит выжившего (как удар). Со скином «Арима Спрингтрап» вместо ножа — меч."};}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var _d=hideItemChans(drawV32Above);drawV32Above=(c,t,V,inView)=>{var r=_d(f);if(jt(G)){drawV37Chans(c,t,V,inView);}return;};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var _h=hideItemChans(drawV32HUD);drawV32HUD=(V)=>{_h(f);if(jt(G)){drawV37ChanHUD(V);}};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{drawPriestTop=hideItemChans(drawPriestTop);}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{object raw=null;try{raw=rawSave();}catch(System.Exception e){}var pre39=!(!(((jt(raw) && typeof_(raw) == "object") && !jt(raw.v39))));var ch=false;foreach(var id in (jt(pre39) ? new string[]{"krik","e001"} : new string[]{"e001"})){if(!jt(S.unl.k.Contains(id))){S.unl.k.Add(id);ch=true;}}if(jt(ch)){save();}}();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
