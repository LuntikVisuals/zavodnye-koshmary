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
        // [zc_v38e_meta.js]
        public static string V38_VERSION="4.0";
        // [zc_v38e_meta.js]
        public static float V38_VCODE=23;
        // [zc_v38e_meta.js]
        public static double S3_START=JDate.UTC(2026,9,17,9,0,0,0);
        // [zc_v38e_meta.js] patch 2
        public static float seasonIdx__2(float now)
        {
var n=jor(now,(typeof_(wwNow) == "function" ? wwNow() : JDate.now()));
var i=seasonIdx__1(n);
if(i < 1){return i;}
if(n < S3_START){return 1;}
return 2 + Mathf.Floor(((float)(n - S3_START)) / (PASS_DAYS * DAYMS));
        }
        // [zc_v38e_meta.js] patch 1
        public static float seasonEnd__1(float i)
        {
if(i < 1){return seasonEnd__0(i);}
return S3_START + (i - 1) * PASS_DAYS * DAYMS;
        }
        // [zc_v38e_meta.js]
        public static bool isS3()
        {
return !(!((jt(S.pass) && S.pass.season == 2)));
        }
        // [zc_v38e_meta.js]
        public static float s3Tier()
        {
var V=S.v38;
if(jt(isS3())){V.s3max=Mathf.Max(((int)(V.s3max)),passTier());}
return ((int)(V.s3max));
        }
        // [zc_v38e_meta.js]
        public static List<float> JM_TIERS=new List<float>{0,3,6,9,12,15,18,21,24,27,30,35,40,45,50};
        // [zc_v38e_meta.js]
        public static List<float> SG3_TIERS=new List<float>{5,15,25,35,45,50};
        // [zc_v38e_meta.js]
        public static Dictionary<string,object> S3_FREE=new Dictionary<string,object>{};
        // [zc_v38e_meta.js]
        public static Dictionary<string,object> S3_GOLD=new Dictionary<string,object>{};
        // [zc_v38e_meta.js] patch 1
        public static void checkSeason__1()
        {
var i=seasonIdx();
if(((jt(S.pass) && S.pass.season == 1) && i >= 2)){var got=new List<object>();var tier=passTier();for(int t=1;t <= tier;t++){if(!jt(S.pass.cf.Contains(t))){S.pass.cf.Add(t);var r=passFree(t);grant(r);got.Add(r);}if((jt(S.pass.gold) && !jt(S.pass.cg.Contains(t)))){S.pass.cg.Add(t);var r=passGold(t);grant(r);got.Add(r);}}S.v38.s2end=new O_s2end{n=jlen(got),shown=false,rw=jslice(mergeRw(got),0,14)};}
checkSeason__0();
s3Tier();
        }
        // [zc_v38e_meta.js]
        public static List<string> RW_KEYS=new List<string>{"sk","fr","bd","ti","ch","bn","kc","rc"};
        // [zc_v38e_meta.js]
        public static Ent rwParts__0(float r)
        {
var o=new List<object>();
if(jt(r.c)){o.Add(new JO{{"c",r.c}});}
if(jt(r.p)){o.Add(new JO{{"p",r.p}});}
foreach(var k in RW_KEYS){if(jt(r[k])){o.Add(new JO{{"k",r[k]}});}}
if(jt(r.sg)){o.Add(new JO{{"sg",r.sg}});}
if(jt(r.jl)){o.Add(new JO{{"jl",r.jl}});}
return o;
        }
        // [zc_v38e_meta.js] patch 3
        public static string rewardLabel__3(float r)
        {
var P=rwParts(r);
if(jlen(P) > 1){return string.Join(" + ",P.SelectL((x)=>rewardLabel(x)));}
if(jt(r.kc)){return "Аниматроник «" + KMAP[r.kc].name + "»";}
if(jt(r.rc)){return "Пластинка «" + ((jt(RECMAP[r.rc]) ? RECMAP[r.rc].name : r.rc)) + "»";}
if(jt(r.sg)){return "Глава «Сюжета» " + (3 + r.sg);}
if(jt(r.jl)){return "Маска заговорит";}
if((jt(r.bn) && jt(BN3[r.bn]))){return "Баннер профиля «" + BN3[r.bn].name + "»";}
return rewardLabel__2(r);
        }
        // [zc_v38e_meta.js] patch 3
        public static bool hasReward__3(float r)
        {
if(jt(r.kc)){return S.unl.k.Contains(r.kc);}
if(jt(r.rc)){return S.own.records.Contains(r.rc);}
if((jt(r.sg) || jt(r.jl))){return false;}
return hasReward__2(r);
        }
        // [zc_v38e_meta.js] patch 3
        public static float grant__3(float r)
        {
if((jt(r.kc) && !jt(S.unl.k.Contains(r.kc)))){S.unl.k.Add(r.kc);}
if((jt(r.rc) && !jt(S.own.records.Contains(r.rc)))){S.own.records.Add(r.rc);}
if((jt(r.sg) || jt(r.jl))){s3Tier();}
var x=Obj_assign(new JO{},r);
/*DELETE*/x.kc;
/*DELETE*/x.rc;
/*DELETE*/x.sg;
/*DELETE*/x.jl;
grant__2(x);
return rewardLabel(r);
        }
        // [zc_v38e_meta.js] patch 3
        public static void drawRewardIcon__3(El cv, float r, float t)
        {
var P=rwParts(r);
if(jlen(P) > 1){var main=jor(jor(P.Find1((x)=>(!jt(x.c) && !jt(x.jl))),P.Find1((x)=>!jt(x.c))),P[0]);drawRewardIcon(cv,main,t);var c=cv.getContext("2d");var w=cv.width;if((jt(r.c) && main != P[0])){c.fillCol="rgba(0,0,0,.65)";c.fillRect(0,0,w * 0.5f,w * 0.2f);c.fillCol="#ffd24a";c.font="bold " + jround(w * 0.16f) + "px sans-serif";c.textAlign="left";c.textBaseline="middle";c.fillText("$" + r.c,w * 0.03f,w * 0.1f);}return;}
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
if(jt(r.kc)){portrait(cv,"k",r.kc,new JO{{"noTag",1}});return;}
if(jt(r.rc)){c.clearRect(0,0,w,h);drawVinyl(cv,jor(RECMAP[r.rc],RECS[0]),0.6f,new JO{});return;}
if(jt(r.jl)){c.clearRect(0,0,w,h);c.save();c.translate(w / 2f,h * 0.45f);c.fillCol="#c8b090";c.beginPath();c.ellipse(0,0,w * 0.26f,h * 0.32f,0,0,TAU);c.fill();c.fillCol="#1a0c10";foreach(var s in new float[]{-1,1}){c.beginPath();c.ellipse(s * w * 0.1f,-h * 0.06f,w * 0.06f,h * 0.025f,s * 0.3f,0,TAU);c.fill();}c.strokeCol="#3a1a10";c.lineWidth=2;c.beginPath();c.moveTo(-w * 0.12f,h * 0.12f);c.quadraticCurveTo(0,h * 0.2f,w * 0.12f,h * 0.12f);c.stroke();c.restore();c.fillCol="#e070ff";c.font="bold " + jround(w * 0.16f) + "px sans-serif";c.textAlign="center";c.fillText("« »",w / 2f,h * 0.92f);return;}
if(jt(r.sg)){c.fillCol="#0a0608";c.fillRect(0,0,w,h);try{sgScene(c,w,h,jor(SG3_SCENE[(int)(r.sg - 1)],"ruins"),2,true);}catch(System.Exception e){}c.fillCol="rgba(0,0,0,.6)";c.fillRect(0,h * 0.72f,w,h * 0.28f);c.fillCol="#ffe0a0";c.font="bold " + jround(w * 0.15f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("Гл. " + (3 + r.sg),w / 2f,h * 0.86f);return;}
if((jt(r.bn) && jt(BN3[r.bn]))){c.clearRect(0,0,w,h);var b=document.createElement("canvas");b.width=w;b.height=jround(w * 0.45f);drawBanner(b,r.bn,t);c.drawImage(b,0,(h - b.height) / 2f);return;}
drawRewardIcon__2(cv,r,t);
        }
        // [zc_v38e_meta.js] patch 2
        public static void renderPass__2(float scroll)
        {
renderPass__1(scroll);
if(!jt(isS3())){return;}
try{var cols=(S_("passTrack")).querySelectorAll(".ptier");jeach(cols,(col,i)=>{var t=i + 1;if(t > PASS_TIERS){return;}var cells=col.querySelectorAll(".pcell");jeach(cells,(cell,j)=>{var r=(jt(j) ? passGold(t) : passFree(t));if(jlen(rwParts(r)) > 1){var sp=cell.querySelector("span");if(jt(sp)){sp.textContent=jrep(rewardLabel(Obj_assign(new JO{},r,new JO{{"c",0}})),new JRegex(@"^Скин ",""),"") + " +" + r.c;}}});});var ps=S_("passSeason");if((jt(ps) && !jt(ps.querySelector(".s3sub")))){var s=document.createElement("div");s.className="s3sub";s.style.cssText="font-size:11px;color:#c8a0d8";s.textContent="Уровни открывают главы «Сюжета», реплики Маски и Эхо (ур. 25). Шута можно купить в магазине.";ps.appendChild(s);}}catch(System.Exception e){console.error(e);}
        }
        // [zc_v38e_meta.js] patch 2
        public static void drawFrame__2(Cv c, string id, float w, float h, float t)
        {
if(!jt((new JRegex(@"^f3_","")).test(id))){{drawFrame__1(c,id,w,h,t);return;}}
t=jor(t,0);
var b=Mathf.Max(4,jround(w * 0.1f));
c.save();
void band(string col){c.fillCol=col;c.fillRect(0,0,w,b);c.fillRect(0,h - b,w,b);c.fillRect(0,0,b,h);c.fillRect(w - b,0,b,h);}
if(id == "f3_strings"){band("#1a0e22");c.strokeCol="rgba(230,220,255,.7)";c.lineWidth=1;for(int i=0;i < 7;i++){var x=w * (0.08f + i * 0.14f);var sw=Mathf.Sin(t * 1.3f + i) * w * 0.03f;c.beginPath();c.moveTo(x,0);c.quadraticCurveTo(x + sw,h * 0.15f,x + sw * 0.5f,b * 1.6f);c.stroke();}c.strokeCol="#8a60b0";c.lineWidth=2;c.strokeRect(b / 2f,b / 2f,w - b,h - b);}else {if(id == "f3_ash"){band("#1c120c");for(int i=0;i < 26;i++){var x=i * 53.7f % w;var y=h - (t * 18 + i * 29) % h;var inB=(((x < b || x > w - b) || y < b) || y > h - b);if(!jt(inB)){continue;}c.fillCol="rgba(255," + (120 + i * 13 % 90) + ",40," + (0.4f + 0.5f * Mathf.Pow(Mathf.Sin(t * 4 + i),2)) + ")";c.fillRect(x,y,2,2);}c.strokeCol="#3a2416";c.lineWidth=b * 0.3f;for(int i=0;i < 4;i++){c.beginPath();c.moveTo(0,b * 0.5f + i * h * 0.3f);c.lineTo(b,b * 0.3f + i * h * 0.3f);c.stroke();}c.strokeCol="#ff7a2a";c.globalAlpha=0.5f;c.lineWidth=1.5f;c.strokeRect(b,b,w - 2 * b,h - 2 * b);c.globalAlpha=1;}else {if(id == "f3_storm"){band("#0c1220");c.strokeCol="rgba(150,180,230,.35)";c.lineWidth=1;for(int i=0;i < 30;i++){var x=(i * 37 + t * 60) % w;var y=(i * 71 + t * 240) % h;c.beginPath();c.moveTo(x,y);c.lineTo(x - 2,y + 6);c.stroke();}var fl=Mathf.Sin(t * 0.9f) > 0.97f;if(jt(fl)){c.fillCol="rgba(220,235,255,.5)";band("rgba(220,235,255,.45)");}c.strokeCol="#8ab0ff";c.lineWidth=2;c.beginPath();c.moveTo(w * 0.8f,0);c.lineTo(w * 0.74f,b * 0.8f);c.lineTo(w * 0.79f,b * 0.8f);c.lineTo(w * 0.72f,b * 1.8f);c.stroke();}else {var g=c.createLinearGradient(0,0,w,h);g.addColorStop(0,"#2a0e30");g.addColorStop(1,"#0e1a22");c.fillCol=g;c.fillRect(0,0,w,b);c.fillRect(0,h - b,w,b);c.fillRect(0,0,b,h);c.fillRect(w - b,0,b,h);c.strokeCol="rgba(180,240,230,.55)";c.lineWidth=1;for(int i=0;i < 5;i++){var x=w * (0.15f + i * 0.18f);c.beginPath();c.moveTo(x,0);c.lineTo(x + Mathf.Sin(t + i) * 3,b * 1.4f);c.stroke();}c.fillCol="#c8b090";c.beginPath();c.ellipse(w / 2f,h - b * 0.55f,b * 0.55f,b * 0.45f,0,0,TAU);c.fill();c.fillCol="#1a0c10";c.fillRect(w / 2f - b * 0.3f,h - b * 0.65f,b * 0.18f,b * 0.08f);c.fillRect(w / 2f + b * 0.12f,h - b * 0.65f,b * 0.18f,b * 0.08f);c.strokeCol="#e070ff";c.lineWidth=1.5f;c.strokeRect(b / 2f,b / 2f,w - b,h - b);}}}
c.restore();
        }
        // [zc_v38e_meta.js]
        public static Dictionary<string,O_BN3_e> BN3=new Dictionary<string,O_BN3_e>{{"bn_s3_park",new O_BN3_e{name="Парк до пожара",col="#2a1a3a"}},{"bn_s3_fire",new O_BN3_e{name="Ночь пожара",col="#3a120a"}},{"bn_s3_echo",new O_BN3_e{name="Остатки прошлого",col="#10202a"}}};
        // [zc_v38e_meta.js] patch 1
        public static void drawBanner__1(El cv, string id, float t)
        {
var B=BN3[id];
if(!jt(B)){{drawBanner__0(cv,id,t);return;}}
t=jor(t,0);
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.clearRect(0,0,w,h);
var g=c.createLinearGradient(0,0,w,h);
g.addColorStop(0,B.col);
g.addColorStop(1,"#050407");
c.fillCol=g;
c.fillRect(0,0,w,h);
if(id == "bn_s3_park"){for(int i=0;i < 10;i++){c.fillCol="hsl(" + i * 36 + ",70%,60%)";c.globalAlpha=0.5f + 0.5f * Mathf.Sin(t * 2 + i);c.beginPath();c.arc(w * (0.05f + i * 0.1f),h * 0.18f,2,0,TAU);c.fill();}c.globalAlpha=1;c.fillCol="#120a18";c.beginPath();c.moveTo(w * 0.35f,h * 0.7f);c.lineTo(w * 0.5f,h * 0.3f);c.lineTo(w * 0.65f,h * 0.7f);c.fill();c.fillRect(w * 0.3f,h * 0.7f,w * 0.4f,h * 0.3f);c.fillCol="#ffd080";c.fillRect(w * 0.46f,h * 0.78f,w * 0.08f,h * 0.22f);}else {if(id == "bn_s3_fire"){for(int i=0;i < 14;i++){var x=w * (i / 13f);var fh=h * (0.3f + 0.25f * Mathf.Sin(t * 5 + i * 1.7f));c.fillCol="rgba(255," + (90 + i * 8) + ",20,.55)";c.beginPath();c.moveTo(x - w * 0.05f,h);c.quadraticCurveTo(x,h - fh * 1.4f,x + w * 0.05f,h);c.fill();}c.fillCol="#0a0405";c.fillRect(w * 0.2f,h * 0.45f,w * 0.6f,h * 0.1f);}else {c.strokeCol="rgba(180,240,230,.5)";for(int i=0;i < 9;i++){c.beginPath();c.moveTo(w * (0.1f + i * 0.1f),0);c.lineTo(w * (0.1f + i * 0.1f) + Mathf.Sin(t + i) * 4,h * 0.55f);c.stroke();}c.fillCol="#c8b090";c.beginPath();c.ellipse(w * 0.78f,h * 0.5f,h * 0.2f,h * 0.26f,0,0,TAU);c.fill();c.fillCol="#1a0c10";c.fillRect(w * 0.75f,h * 0.44f,h * 0.08f,h * 0.03f);c.fillRect(w * 0.79f,h * 0.44f,h * 0.08f,h * 0.03f);}}
c.fillCol="rgba(255,240,215,.75)";
c.font="bold " + jround(h * 0.12f) + "px serif";
c.textAlign="left";
c.fillText(B.name,w * 0.04f,h * 0.9f);
        }
        // [zc_v38e_meta.js]
        public static List<O_REC3_e> REC3=new List<O_REC3_e>{new O_REC3_e{id="r3_storm",proc="s3storm",name="Гроза над сценой",sub="Дождь, гром и далёкое пианино",by="Windup Wonderland · процедурная (Web Audio)",lic="оригинал игры",pass=1,col="#3a5a8a",ic="☈"},new O_REC3_e{id="r3_box",proc="s3box",name="Шкатулка Эхо",sub="Мелодия, которую он слушал до парка",by="Windup Wonderland · процедурная (Web Audio)",lic="оригинал игры",pass=1,col="#4aa0a0",ic="♫"},new O_REC3_e{id="r3_waltz",proc="s3waltz",name="Вальс нитей",sub="Медленный вальс Марионетки",by="Windup Wonderland · процедурная (Web Audio)",lic="оригинал игры",pass=1,col="#8a5ab0",ic="⚘"},new O_REC3_e{id="r3_hippo",proc="s3hippo",name="Первая песня",sub="Весёлый марш открытия парка, записанный на плёнку",by="Windup Wonderland · процедурная (Web Audio)",lic="оригинал игры",pass=1,col="#c08a3a",ic="♪"}};
        // [zc_v38e_meta.js]
        public static float s3seq(float mel, float beat, float voice)
        {
return ()=>{var s=new O_s{step=0,next=AU.now() + 0.15f};s.tick=()=>{var now=AU.now();while(s.next < now + 0.3f){var L=jlen(mel);var n=mel[(int)(s.step % L)];var d=Mathf.Max(0,s.next - now);if((n != null && n > -99)){voice(n,d,s.step);}s.next+=beat;s.step++;}};return s;};
        }
        // [zc_v38e_meta.js]
        public static float s3f(float n)
        {
return 220 * Mathf.Pow(2,n / 12f);
        }
        // [zc_v38e_meta.js]
        public static float withoutLockedPassRecs(float fn)
        {
var hid=new List<object>();
for(var i=jlen(RECS) - 1;i >= 0;i--){var r=RECS[i];if((jt(r.pass) && !jt(recOwned(r.id)))){hid.Add(new float[]{i,r});RECS.Splice(i,1);}}
try{return fn();}finally{foreach(var (i,r) in hid.reverse()){RECS.Splice(i,0,r);}}
        }
        // [zc_v38e_meta.js] patch 5
        public static float renderShop__5()
        {
var a=arguments;
return withoutLockedPassRecs(()=>/*apply*/renderShop__4(a));
        }
        // [zc_v38e_meta.js] patch 1
        public static float recUI__1()
        {
var a=arguments;
return withoutLockedPassRecs(()=>/*apply*/recUI__0(a));
        }
        // [zc_v38e_meta.js]
        public static Dictionary<string,object> V38_JM=new Dictionary<string,object>{};
        // [zc_v38e_meta.js]
        public static List<string> JM3=new List<string>{"Тише… ты слышишь? Замок упал.","Наконец-то. Тридцать лет с зашитым ртом.","Я был здесь ещё до пожара. Я всё видел.","Хиппо пел первым. Ему хлопали громче всех.","В ту ночь была буря. Свет мигнул — и мы проснулись другими.","Огонь начался на сцене. Я смеялся, потому что не умел плакать.","А потом исчез Эхо. Просто… исчез.","Его флешку нашли в пепле. Теперь приказы раздают компьютеры подрядчика.","Эхо собрали раньше парка. Тайлер Олбрайт не любил говорить, зачем.","Марионетка ждёт его каждую ночь. Эхо дружит с ним. Не со мной.","Ты думаешь, я злодей этой истории? Как смешно.","Остатки прошлого не горят. Они ждут.","Я запомнил всех, кто не смеялся.","Шоу почти готово. Осталось найти зрителей.","Занавес поднимается. Добро пожаловать в Остатки прошлого."};
        // [zc_v38e_meta.js]
        public static float jmUnlocked()
        {
var t=s3Tier();
return jlen(JM_TIERS.WhereL((x)=>x <= t));
        }
        // [zc_v38e_meta.js]
        public static bool jmFree()
        {
return seasonIdx() >= 2;
        }
        // [zc_v38e_meta.js]
        public static void jmSay(float n)
        {
JM.cap=JM3[(int)(n - 1)];
JM.capT=4.2f;
JM.talkT=Mathf.Min(4,1 + jlen(JM3[(int)(n - 1)]) * 0.06f);
JM.flare=1;
if(!jt(S.v38.jmHeard.Contains(n))){S.v38.jmHeard.Add(n);save();}
try{v38PlayLine("jm_" + n,0.9f);}catch(System.Exception e){}
        }
        // [zc_v38e_meta.js] patch 1
        public static void jmTap__1()
        {
var cd=JM.tapCd;
jmTap__0();
if((cd > 0 || !jt(jmFree()))){return;}
var n=jmUnlocked();
var fresh=new List<object>();
for(int i=1;i <= n;i++){if(!jt(S.v38.jmHeard.Contains(i))){fresh.Add(i);}}
jmSay((jt(jlen(fresh)) ? fresh[0] : 1 + (((int)(random() * n)))));
        }
        // [zc_v38e_meta.js] patch 1
        public static void jmUpdate__1(float dt, float t)
        {
jmUpdate__0(dt,t);
JM.talkT=Mathf.Max(0,(jor(JM.talkT,0)) - dt);
if((((jt(jmFree()) && mode == "menu") && JM.menuT > 2.5f) && !jt(JM.autoSaid))){JM.autoSaid=1;var n=jmUnlocked();for(int i=1;i <= n;i++){if(!jt(S.v38.jmHeard.Contains(i))){setTimeout(()=>{if(mode == "menu"){jmSay(i);}},300);break;}}}
        }
        // [zc_v38e_meta.js]
        public static float jm38Mouth(Cv c, O_jmBuild_r C, float t, float orig)
        {
if(!jt(jmFree())){return orig();}
var my=C.my;var L=C.b * 0.11f;
var op=(JM.talkT > 0 ? Mathf.Abs(Mathf.Sin(t * 14)) * L * 0.55f + L * 0.12f : L * 0.06f);
c.fillCol="#0a0405";
c.beginPath();
c.ellipse(0,my + L * 0.2f,C.a * 0.32f,op,0,0,TAU);
c.fill();
c.strokeCol="rgba(60,30,20,.9)";
c.lineWidth=L * 0.09f;
for(int i=-3;i <= 3;i++){var x=i * C.a * 0.09f;c.beginPath();c.moveTo(x,my - op - L * 0.15f);c.lineTo(x + L * 0.08f,my - op + L * 0.05f);c.stroke();c.beginPath();c.moveTo(x,my + op + L * 0.35f);c.lineTo(x - L * 0.08f,my + op + L * 0.15f);c.stroke();}
if(JM.talkT > 0){c.fillCol="rgba(224,112,255," + 0.25f * Mathf.Min(1,JM.talkT) + ")";c.beginPath();c.ellipse(0,my + L * 0.2f,C.a * 0.36f,op * 1.3f,0,0,TAU);c.fill();}
        }
        // [zc_v38e_meta.js]
        public static List<string> SG3_SCENE=new List<string>{"workshop","stage","strings","vanish","servers","finale"};
        // [zc_v38e_meta.js]
        public static List<O_SG3_e> SG3=new List<O_SG3_e>{new O_SG3_e{id="s3_workshop",t="Мастерская Олбрайта",sub="За два года до открытия парка",beats=new List<O_beats_e>{new O_beats_e{s="workshop",cap="Brunville, 1989. Гараж на окраине. Здесь ещё нет никакого парка."},new O_beats_e{s="workshop",ev="spark",cap="Тайлер Олбрайт паяет до рассвета. На верстаке — маленький тонкий каркас."},new O_beats_e{s="workshop",who="Тайлер Олбрайт",k="w",txt="Ещё один контакт… Вот так. Слышишь меня?"},new O_beats_e{s="workshop",ev="eyes",cap="Две бирюзовые точки загораются в темноте."},new O_beats_e{s="workshop",who="Эхо",k="e",txt="…слышу."},new O_beats_e{s="workshop",who="Тайлер Олбрайт",k="w",txt="Значит, будешь Эхо. Ты повторяешь всё, что я говорю. Пока что."},new O_beats_e{s="workshop",cap="Он не рассказал никому, для чего собрал первого робота. Даже тем, кто потом строил парк."}}},new O_SG3_e{id="s3_stage",t="Первая песня",sub="Открытие «Windup Wonderland»",beats=new List<O_beats_e>{new O_beats_e{s="stage",cap="Весна 1990-го. Ленточка перерезана, дети бегут к главной сцене."},new O_beats_e{s="stage",ev="cheer",cap="Первым на сцену выходит Хиппо — первый аниматроник парка. Зал хлопает."},new O_beats_e{s="stage",cap="Его песню крутят по радио всё лето. Про Хиппо пишут в газетах."},new O_beats_e{s="stage",ev="eyes",cap="Про Эхо не пишет никто. Его держат за кулисами, в мастерской под сценой."},new O_beats_e{s="stage",who="Эхо",k="e",txt="Почему мне нельзя на сцену?"},new O_beats_e{s="stage",who="Тайлер Олбрайт",k="w",txt="Потому что ты не для шоу. Ты будешь управлять парком."},new O_beats_e{s="stage",cap="Каждый вечер Эхо передаёт распоряжения через одного человека — Артура Винслоу."},new O_beats_e{s="stage",who="Артур Винслоу",k="w",txt="Свет на третьей сцене — в девять. Карусель закрыть. Так сказал… начальник."},new O_beats_e{s="stage",cap="Персонал думает, что приказы пишет дирекция. Про Эхо знает только Винслоу."}}},new O_SG3_e{id="s3_strings",t="Нити",sub="Друг за кулисами",beats=new List<O_beats_e>{new O_beats_e{s="strings",cap="Ночью, когда парк пуст, в мастерской просыпается ещё один."},new O_beats_e{s="strings",ev="strings",cap="Марионетка спускается на нитях с колосников и садится рядом с Эхо."},new O_beats_e{s="strings",who="Марионетка",k="p",txt="Опять один? Пойдём, я покажу тебе карусель, пока никого нет."},new O_beats_e{s="strings",who="Эхо",k="e",txt="Ты единственный, кто со мной разговаривает."},new O_beats_e{s="strings",ev="giggle",cap="Из темноты за ними следит маска в бубенцах. Шута в эту дружбу не позвали."},new O_beats_e{s="strings",who="Шут",k="j",txt="Хи-хи… Как трогательно. Посмотрим, сколько это продлится."},new O_beats_e{s="strings",cap="Эхо теперь откликается тебе: открыт аниматроник «Эхо» (25 уровень пропуска)."}}},new O_SG3_e{id="s3_vanish",t="Буря",sub="13 ноября 1993 · что было до пожара",beats=new List<O_beats_e>{new O_beats_e{s="storm",ev="strike",cap="Та самая ночь. Буря, обрыв линии, аварийные генераторы."},new O_beats_e{s="vanish",ev="glitch",cap="Все роботы перезагружаются с ошибкой. Все, кроме одного."},new O_beats_e{s="vanish",who="Марионетка",k="p",txt="Эхо? Эхо, ответь!"},new O_beats_e{s="vanish",ev="vanish",cap="Мастерская под сценой пуста. Оборванные провода, тёплый верстак — и маленькая флешка в разъёме."},new O_beats_e{s="vanish",who="Марионетка",k="p",txt="Он ушёл… а его флешка осталась. Всё, что он знал, всё, что он приказывал."},new O_beats_e{s="fire",ev="ignite",cap="Через несколько минут после того, как Эхо исчез, загорелась главная сцена."},new O_beats_e{s="fire",who="Шут",k="j",txt="Ха-ха… ха… Я смеюсь, потому что не умею по-другому."}}},new O_SG3_e{id="s3_servers",t="Приказы",sub="Годы спустя · новый владелец",beats=new List<O_beats_e>{new O_beats_e{s="servers",cap="Годы спустя пепелище покупает подрядчик. Он хочет запустить парк снова — дёшево и без людей."},new O_beats_e{s="servers",cap="В обгоревшей мастерской рабочие находят флешку. На ней — вся система распоряжений Эхо."},new O_beats_e{s="servers",ev="glitch",cap="Подрядчик велит перенести её в новые компьютеры под сценой. Вечером экран выводит: «ПРИКАЗ №1»."},new O_beats_e{s="servers",cap="Раньше Эхо говорил через Винслоу. Теперь вместо Винслоу — компьютеры. И они раздают приказы сами."},new O_beats_e{s="servers",who="Марионетка",k="p",txt="Это его голос. Его правила. Но его самого там нет."},new O_beats_e{s="servers",who="Шут",k="j",txt="Хи-хи… Флешка помнит всё. А вот кто теперь её слушает?"}}},new O_SG3_e{id="s3_finale",t="Остаток прошлого",sub="Финал сезона",beats=new List<O_beats_e>{new O_beats_e{s="finale",cap="Тридцать лет спустя. Пепелище. Ночь. Тишина."},new O_beats_e{s="finale",ev="strings",cap="С колосников, которых уже нет, свисает одна нить."},new O_beats_e{s="finale",ev="eyes",cap="Две бирюзовые точки загораются в темноте."},new O_beats_e{s="finale",who="Эхо",k="e",txt="Я всё ещё здесь."},new O_beats_e{s="finale",who="Марионетка",k="p",txt="Я ждал. Каждую ночь."},new O_beats_e{s="finale",who="Шут",k="j",txt="Ну что ж. Значит, представление продолжается."},new O_beats_e{s="finale",ev="card",cap="Остатки прошлого не горят. Они ждут."}}}};
        // [zc_v38e_meta.js]
        public static float SG_BASE=3;
        // [zc_v38e_meta.js]
        public static float sg3Need(float i)
        {
return SG3_TIERS[(int)(i - SG_BASE)];
        }
        // [zc_v38e_meta.js] patch 1
        public static float sgOpenIdx__1()
        {
var n=sgOpenIdx__0();
var t=s3Tier();
while((((n > SG_BASE && n <= jlen(SG_CH)) && t < sg3Need(n - 1)) && !jt(sgData().seen.Contains((SG_CH[(int)(n - 1)]).id)))){n--;}
return n;
        }
        // [zc_v38e_meta.js] patch 1
        public static void sgRenderSel__1()
        {
sgRenderSel__0();
var d=sgData();var n=sgOpenIdx();var L=S_("sgList");var t=s3Tier();
for(var i=SG_BASE;i < jlen(SG_CH);i++){if(i < n){continue;}var b=L.children[i];if(!jt(b)){continue;}var need=sg3Need(i);if(t >= need){continue;}var sp=b.querySelector(".sgTx span");if(jt(sp)){sp.textContent="Уровень " + need + " пропуска «Остатки прошлого»";}b.onclick=(_e)=>{AU.click();toast("Глава откроется на " + need + " уровне пропуска сезона «Остатки прошлого»",2000);};}
        }
        // [zc_v38e_meta.js] patch 1
        public static void sgThumb__1(El cv, float i, float open)
        {
if((i < SG_BASE || !jt(open))){{sgThumb__0(cv,i,open);return;}}
var c=cv.getContext("2d");
c.fillCol="#050205";
c.fillRect(0,0,cv.width,cv.height);
sgScene(c,cv.width,cv.height,SG3_SCENE[(int)(i - SG_BASE)],3,true);
        }
        // [zc_v38e_meta.js]
        public static void sg3Bg(Cv c, float w, float h, float a, float b)
        {
var g=c.createLinearGradient(0,0,0,h);
g.addColorStop(0,a);
g.addColorStop(1,b);
c.fillCol=g;
c.fillRect(0,0,w,h);
        }
        // [zc_v38e_meta.js]
        public static void sg3Eyes(Cv c, float x, float y, float r, float t, string col)
        {
var a=0.6f + 0.4f * Mathf.Sin(t * 2);
glowDot(c,x - r,y,r * 0.45f,jor(col,"#5affe0"),a);
glowDot(c,x + r,y,r * 0.45f,jor(col,"#5affe0"),a);
        }
        // [zc_v38e_meta.js]
        public static void sg3Echo(Cv c, float x, float y, float s, float t)
        {
c.save();
c.translate(x,y);
c.fillCol="#1c2a30";
c.beginPath();
c.ellipse(0,0,s * 0.22f,s * 0.5f,0,0,TAU);
c.fill();
c.fillCol="#d8e4e0";
c.beginPath();
c.ellipse(0,-s * 0.62f,s * 0.2f,s * 0.24f,0,0,TAU);
c.fill();
c.fillCol="#0a1012";
c.beginPath();
c.ellipse(-s * 0.07f,-s * 0.65f,s * 0.05f,s * 0.03f,0,0,TAU);
c.ellipse(s * 0.07f,-s * 0.65f,s * 0.05f,s * 0.03f,0,0,TAU);
c.fill();
sg3Eyes(c,0,-s * 0.65f,s * 0.07f,t);
c.strokeCol="rgba(180,240,230,.5)";
c.lineWidth=1;
for(int i=-2;i <= 2;i++){c.beginPath();c.moveTo(i * s * 0.1f,-s * 0.4f);c.lineTo(i * s * 0.15f,-s * 1.6f);c.stroke();}
c.restore();
        }
        // [zc_v38e_meta.js]
        public static void sg3Puppet(Cv c, float x, float y, float s, float t)
        {
c.save();
c.translate(x,y + Mathf.Sin(t * 1.5f) * s * 0.05f);
c.strokeCol="rgba(240,240,255,.6)";
c.lineWidth=1;
foreach(var dx in new float[]{-0.2f,0,0.2f}){c.beginPath();c.moveTo(dx * s,-s * 0.7f);c.lineTo(dx * s * 1.5f,-s * 2);c.stroke();}
c.fillCol="#101014";
c.fillRect(-s * 0.12f,-s * 0.3f,s * 0.24f,s * 0.9f);
c.strokeCol="#e8e8f0";
c.lineWidth=s * 0.03f;
for(int i=0;i < 3;i++){c.beginPath();c.moveTo(-s * 0.12f,s * (0.0f + i * 0.2f));c.lineTo(s * 0.12f,s * (0.0f + i * 0.2f));c.stroke();}
c.fillCol="#f0f0f4";
c.beginPath();
c.ellipse(0,-s * 0.48f,s * 0.17f,s * 0.2f,0,0,TAU);
c.fill();
c.fillCol="#000";
c.beginPath();
c.ellipse(-s * 0.06f,-s * 0.5f,s * 0.04f,s * 0.05f,0,0,TAU);
c.ellipse(s * 0.06f,-s * 0.5f,s * 0.04f,s * 0.05f,0,0,TAU);
c.fill();
c.fillCol="#c03050";
c.beginPath();
c.arc(-s * 0.1f,-s * 0.4f,s * 0.03f,0,TAU);
c.arc(s * 0.1f,-s * 0.4f,s * 0.03f,0,TAU);
c.fill();
c.restore();
        }
        // [zc_v38e_meta.js]
        public static void sg3Mask(Cv c, float x, float y, float s, float t)
        {
c.save();
c.translate(x,y);
c.fillCol="#c8b090";
c.beginPath();
c.ellipse(0,0,s * 0.3f,s * 0.38f,0,0,TAU);
c.fill();
c.fillCol="#1a0c10";
c.beginPath();
c.ellipse(-s * 0.11f,-s * 0.06f,s * 0.08f,s * 0.03f,0.3f,0,TAU);
c.ellipse(s * 0.11f,-s * 0.06f,s * 0.08f,s * 0.03f,-0.3f,0,TAU);
c.fill();
sg3Eyes(c,0,-s * 0.06f,s * 0.11f,t,"#ffa060");
c.strokeCol="#3a1a10";
c.lineWidth=s * 0.03f;
c.beginPath();
c.moveTo(-s * 0.14f,s * 0.16f);
c.quadraticCurveTo(0,s * 0.24f,s * 0.14f,s * 0.16f);
c.stroke();
c.fillCol="#6a2a8a";
c.beginPath();
c.moveTo(-s * 0.3f,-s * 0.2f);
c.lineTo(-s * 0.55f,-s * 0.5f);
c.lineTo(-s * 0.1f,-s * 0.36f);
c.moveTo(s * 0.3f,-s * 0.2f);
c.lineTo(s * 0.55f,-s * 0.5f);
c.lineTo(s * 0.1f,-s * 0.36f);
c.fill();
c.fillCol="#e0c040";
c.beginPath();
c.arc(-s * 0.55f,-s * 0.5f,s * 0.04f,0,TAU);
c.arc(s * 0.55f,-s * 0.5f,s * 0.04f,0,TAU);
c.fill();
c.restore();
        }
        // [zc_v38e_meta.js]
        public static void sg3Scene(Cv c, float w, float h, float sc, float t)
        {
var s=h * 0.4f;
if(sc == "workshop"){sg3Bg(c,w,h,"#1a1410","#060404");c.fillCol="rgba(255,220,150,.12)";c.beginPath();c.moveTo(w * 0.45f,0);c.lineTo(w * 0.3f,h);c.lineTo(w * 0.75f,h);c.lineTo(w * 0.55f,0);c.fill();c.fillCol="#3a2a1a";c.fillRect(w * 0.2f,h * 0.7f,w * 0.6f,h * 0.06f);c.fillRect(w * 0.24f,h * 0.76f,w * 0.03f,h * 0.24f);c.fillRect(w * 0.73f,h * 0.76f,w * 0.03f,h * 0.24f);c.fillCol="#bfc4c8";for(int i=0;i < 6;i++){c.fillRect(w * (0.25f + i * 0.03f),h * 0.66f,w * 0.01f,h * 0.04f);}sg3Echo(c,w * 0.56f,h * 0.62f,s * 0.4f,t);if(Mathf.Sin(t * 9) > 0.6f){c.fillCol="#fff8c0";c.beginPath();c.arc(w * 0.45f,h * 0.68f,2 + random() * 3,0,TAU);c.fill();}c.fillCol="#120c08";c.beginPath();c.arc(w * 0.36f,h * 0.48f,s * 0.13f,0,TAU);c.fill();c.fillRect(w * 0.36f - s * 0.12f,h * 0.48f + s * 0.1f,s * 0.24f,s * 0.45f);}else {if(sc == "stage"){sg3Bg(c,w,h,"#2a0e18","#08040a");c.fillCol="#5a1020";c.fillRect(0,0,w * 0.15f,h * 0.75f);c.fillRect(w * 0.85f,0,w * 0.15f,h * 0.75f);c.fillCol="#3a2414";c.fillRect(0,h * 0.72f,w,h * 0.06f);c.fillCol="rgba(255,240,180,.15)";c.beginPath();c.moveTo(w * 0.5f,0);c.lineTo(w * 0.36f,h * 0.72f);c.lineTo(w * 0.64f,h * 0.72f);c.fill();c.save();c.translate(w * 0.5f,h * 0.55f);c.fillCol="#7a8aa8";c.beginPath();c.ellipse(0,0,s * 0.3f,s * 0.32f,0,0,TAU);c.fill();c.beginPath();c.ellipse(0,-s * 0.35f,s * 0.26f,s * 0.2f,0,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(-s * 0.1f,-s * 0.4f,s * 0.05f,0,TAU);c.arc(s * 0.1f,-s * 0.4f,s * 0.05f,0,TAU);c.fill();c.fillCol="#000";c.beginPath();c.arc(-s * 0.1f,-s * 0.4f,s * 0.02f,0,TAU);c.arc(s * 0.1f,-s * 0.4f,s * 0.02f,0,TAU);c.fill();c.fillCol="#e04060";c.fillRect(-s * 0.08f,-s * 0.12f,s * 0.16f,s * 0.05f);c.restore();for(int i=0;i < 14;i++){c.fillCol="#0c0608";c.beginPath();c.arc(w * (0.04f + i * 0.07f),h * 0.92f + Mathf.Sin(t * 6 + i) * 3,h * 0.05f,0,TAU);c.fill();}sg3Eyes(c,w * 0.9f,h * 0.82f,4,t);}else {if(sc == "strings"){sg3Bg(c,w,h,"#140e1c","#040306");sg3Echo(c,w * 0.36f,h * 0.72f,s * 0.45f,t);sg3Puppet(c,w * 0.6f,h * 0.62f,s * 0.5f,t);c.globalAlpha=0.6f + 0.4f * Mathf.Sin(t * 0.7f);sg3Mask(c,w * 0.9f,h * 0.3f,s * 0.3f,t);c.globalAlpha=1;}else {if(sc == "vanish"){sg3Bg(c,w,h,"#0c1014","#030405");c.fillCol="#2a2018";c.fillRect(w * 0.25f,h * 0.7f,w * 0.5f,h * 0.06f);c.strokeCol="#5a5040";c.lineWidth=2;for(int i=0;i < 5;i++){c.beginPath();c.moveTo(w * (0.3f + i * 0.1f),0);c.quadraticCurveTo(w * (0.32f + i * 0.1f),h * 0.3f,w * (0.28f + i * 0.1f) + Mathf.Sin(t * 3 + i) * 4,h * 0.5f);c.stroke();}if(random() < 0.2f){c.fillCol="rgba(90,255,224,.25)";c.fillRect(0,random() * h,w,3);}sg3Puppet(c,w * 0.8f,h * 0.6f,s * 0.45f,t);}else {if(sc == "servers"){sg3Bg(c,w,h,"#06100a","#020403");for(int i=0;i < 4;i++){c.fillCol="#10180f";c.fillRect(w * (0.1f + i * 0.21f),h * 0.2f,w * 0.16f,h * 0.65f);for(int j=0;j < 8;j++){c.fillCol=(Mathf.Sin(t * 5 + i * 3 + j) > 0.3f ? "#3aff6a" : "#0a3a14");c.fillRect(w * (0.12f + i * 0.21f),h * (0.25f + j * 0.07f),4,3);}}c.fillCol="rgba(0,0,0,.7)";c.fillRect(w * 0.2f,h * 0.82f,w * 0.6f,h * 0.1f);c.fillCol="#5aff7a";c.font="bold " + jround(h * 0.07f) + "px monospace";c.textAlign="center";c.textBaseline="middle";c.fillText((jt(Mathf.Floor(t * 2) % 2) ? "> ПРИКАЗ №1_" : "> ПРИКАЗ №1"),w * 0.5f,h * 0.87f);}else {sg3Bg(c,w,h,"#0a0608","#020102");c.fillCol="#1a120c";for(int i=0;i < 9;i++){c.fillRect(w * (0.05f + i * 0.1f),h * (0.7f + i * 37 % 10 / 50f),w * 0.08f,h * 0.3f);}c.strokeCol="rgba(220,230,255,.6)";c.lineWidth=1;c.beginPath();c.moveTo(w * 0.5f,0);c.lineTo(w * 0.5f,h * 0.5f);c.stroke();sg3Echo(c,w * 0.36f,h * 0.75f,s * 0.42f,t);sg3Puppet(c,w * 0.62f,h * 0.6f,s * 0.45f,t);sg3Mask(c,w * 0.86f,h * 0.3f,s * 0.28f,t);}}}}}
        }
        // [zc_v38e_meta.js]
        public static HashSet<string> SG3_SC=new HashSet<object>(new string[]{"workshop","stage","strings","vanish","servers","finale"});
        // [zc_v38e_meta.js] patch 1
        public static void sgScene__1(Cv c, float w, float h, float sc, float t, float thumb, float dt)
        {
if(!jt(SG3_SC.has(sc))){{sgScene__0(c,w,h,sc,t,thumb,dt);return;}}
c.save();
try{sg3Scene(c,w,h,sc,jor(t,0));}finally{c.restore();}
        }
        // [zc_v38e_meta.js] patch 3
        public static void setMode__3(float m)
        {
setMode__2(m);
if(m == "menu"){var e=jand(S.v38,S.v38.s2end);if((jt(e) && !jt(e.shown))){e.shown=true;save();setTimeout(()=>{rewardPopup("СЕЗОН 2 «ПУТЬ МЕЧА» ЗАВЕРШЁН","Полученные награды остаются у тебя. Начался Сезон 3 «Остатки прошлого»!" + ((jt(e.n) ? " Незабранные награды выданы автоматически." : "")),(jt(jlen(e.rw)) ? e.rw : (new[]{new JO{{"c",0}}}).WhereL((x)=>x.c)));},600);}if(S.v38.verSeen != V38_VERSION){S.v38.verSeen=V38_VERSION;save();setTimeout(()=>toast("Windup Wonderland v" + V38_VERSION + ": Сезон 4 «Глубина», Аквапарк, Утопленник, Артур Винслоу, Территория и жемчуг",3600),900);}}
        }
        // [zc_v38e_meta.js] patch 1
        public static float recRender__1()
        {
var a=arguments;
return withoutLockedPassRecs(()=>/*apply*/recRender__0(a));
        }
        // [zc_v38e_meta.js]
        public static float ROLE_ROUNDS=10;
        // [zc_v38e_meta.js]
        public static float ROLE_CD=24 * 3600 * 1000;
        // [zc_v38e_meta.js]
        public static double rNow()
        {
return JDate.now();
        }
        // [zc_v38e_meta.js]
        public static float roleCdLeft()
        {
return Mathf.Max(0,(jor(S.v38.roleCd,0)) - rNow());
        }
        // [zc_v38e_meta.js]
        public static string roleRefuse()
        {
var V=S.v38;
if(((V.roleRefuse == "k" || V.roleRefuse == "s") && (((int)(V.roleLeft))) > 0)){return V.roleRefuse;}
return "";
        }
        // [zc_v38e_meta.js]
        public static void roleStop(float startCd)
        {
var V=S.v38;
if(jt(startCd)){V.roleCd=rNow() + ROLE_CD;}
V.roleRefuse="";
V.roleLeft=0;
save();
        }
        // [zc_v38e_meta.js] patch 7
        public static void startNight__7(float forced, O_beats_e opt)
        {
if(((!jt(forced) && !((jt(opt) && jt(opt.ev)))) && !jt(window.__forceRole))){var r=roleRefuse();if(jt(r)){forced=(r == "k" ? "s" : "k");var V=S.v38;V.roleLeft--;V.roleUsed=(((int)(V.roleUsed))) + 1;if(V.roleLeft <= 0){roleStop(true);}else {save();}}}
{/*call*/startNight__6(forced,opt);return;}
        }
        // [zc_v38e_meta.js]
        public static void roleRefUI()
        {
var k=S_("sRefK");var s=S_("sRefS");var inf=S_("sRefInfo");
if(!jt(k)){return;}
var r=roleRefuse();var cd=roleCdLeft();
k.classList.toggle("on",r == "k");
s.classList.toggle("on",r == "s");
k.classList.toggle("dis",!(!jt(cd)));
s.classList.toggle("dis",!(!jt(cd)));
k.style.opacity=s.style.opacity=(jt(cd) ? "0.45" : "");
inf.textContent=(jt(cd) ? "Отказ недоступен ещё " + fmtLeft(cd) + " (перерыв 24 ч после 10 раундов)" : (jt(r) ? "Осталось " + S.v38.roleLeft + " " + ((S.v38.roleLeft == 1 ? "раунд" : (S.v38.roleLeft < 5 ? "раунда" : "раундов"))) + ", затем перерыв 24 ч" : "Отказ действует 10 раундов, потом 24 ч перерыв. Нельзя отказаться от обеих ролей."));
var n=S_("lobNote");
if(jt(n)){n.innerHTML=(r == "k" ? "Ты отказался от роли <b style=\"color:#f55\">аниматроника</b> — ещё " + S.v38.roleLeft + " р. играешь выжившим." : (r == "s" ? "Ты отказался от роли <b style=\"color:#7fe0ff\">выжившего</b> — ещё " + S.v38.roleLeft + " р. играешь аниматроником." : "Сторона выбирается <b style=\"color:#f55\">случайно</b> в начале каждой ночи. Подготовь персонажа для обеих!"));}
        }
        // [zc_v38e_meta.js] patch 3
        public static void openLobby__3()
        {
openLobby__2();
roleRefUI();
        }
        public static void __init_zc_v38e_meta_js()
        {
            try{/*CALL*/()=>{try{var raw=rawSave();if((jt(raw) && typeof_(raw) == "object")){if(((jt(raw.sg) && typeof_(raw.sg) == "object") && (!jt(S.sg) || !jt(jlen(jor(S.sg.seen,new List<object>())))))){S.sg=raw.sg;}if((jt(raw.v38) && typeof_(raw.v38) == "object")){S.v38=raw.v38;}}}catch(System.Exception e){}if((!jt(S.v38) || typeof_(S.v38) != "object")){S.v38=new O_v38{};}var V=S.v38;V.s3max=((int)(V.s3max));V.jmHeard=(jt((V.jmHeard is System.Collections.IList)) ? V.jmHeard : new List<object>());/*DELETE*/V.camp;}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{try{jeach(document.querySelectorAll(".ver"),(e)=>e.textContent="v" + V38_VERSION);}catch(System.Exception e){}try{window.WW_VERSION_V38=V38_VERSION;}catch(System.Exception e){}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{string fx(Surv s)=>(typeof_(s) == "string" ? jrep(s,new JRegex(@"Артур Винслоу","g"),"Артур Винслоу") : s);foreach(var ch in SG_CH){foreach(var b in ch.beats){b.who=fx(b.who);b.cap=fx(b.cap);b.txt=fx(b.txt);}}for(int i=0;i < jlen(SG_LORE_P);i++){SG_LORE_P[i]=fx(SG_LORE_P[i]);}foreach(var L in LORE){if(jt((L.p is System.Collections.IList))){L.p=L.p.SelectL(fx);}if(typeof_(L.p) == "string"){L.p=fx(L.p);}L.t=fx(L.t);}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{SEASON_NAMES[2]="Остатки прошлого";}catch(Exception _ex){Debug.LogException(_ex);}
            try{for(int t=1;t <= 50;t++){S3_FREE[t]=new JO{{"c",(t == 10 ? 400 : (t == 20 ? 600 : (t == 30 ? 800 : (t == 40 ? 1000 : (t == 50 ? 500 : (t % 5 == 0 ? 100 : 40))))))}};S3_GOLD[t]=new JO{{"c",(t % 5 == 0 ? 160 : 80)}};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(JM_TIERS,(t,i)=>{if(t >= 1){S3_FREE[t].jl=i + 1;}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(SG3_TIERS,(t,i)=>S3_FREE[t].sg=i + 1);}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_FREE[10],new JO{{"bd","b_s3"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_FREE[20],new JO{{"ti","remember"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_FREE[25],new JO{{"kc","echo"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_FREE[30],new JO{{"rc","r3_storm"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_FREE[40],new JO{{"fr","f3_ash"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_FREE[50],new JO{{"bd","b_s3fin"},{"ti","remnant"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[1],new JO{{"bn","bn_s3_park"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[5],new JO{{"rc","r3_box"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[10],new JO{{"fr","f3_strings"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[15],new JO{{"c",300}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[20],new JO{{"bn","bn_s3_fire"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[25],new JO{{"rc","r3_waltz"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[30],new JO{{"bd","b_s3gold"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[35],new JO{{"fr","f3_storm"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[40],new JO{{"rc","r3_hippo"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[45],new JO{{"c",500}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S3_GOLD[50],new JO{{"fr","f3_remnant"},{"bn","bn_s3_echo"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{foreach(var (T,S3T) in new[]{new float[]{PASS_FREE_N,S3_FREE},new float[]{PASS_GOLD_N,S3_GOLD}}){for(int t=1;t <= 50;t++){var orig=T[t];Obj_defineProperty(T,t,new JO{{"configurable",true},{"enumerable",true},{"get",()=>{return;}}});}}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_s3",new JO{{"name","Помнящий"},{"desc","Сезон «Остатки прошлого», уровень 10."},{"icon","eye"},{"col","#b080d0"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_s3gold",new JO{{"name","Золотая память"},{"desc","«Золотая» линия сезона «Остатки прошлого»."},{"icon","crown"},{"col","#ffd24a"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_s3fin",new JO{{"name","Остаток прошлого"},{"desc","Сезон «Остатки прошлого» пройден до 50 уровня."},{"icon","mask"},{"col","#e070ff"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{TITLES.remember="Помнящий";}catch(Exception _ex){Debug.LogException(_ex);}
            try{TITLES.remnant="Остаток прошлого";}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new[]{new JO{{"id","f3_strings"},{"name","Нити Марионетки"},{"src","pass"},{"desc","Тонкие нити тянутся из темноты (анимированная). Сезон 3."}},new JO{{"id","f3_ash"},{"name","Пепел 1993"},{"src","pass"},{"desc","Обгоревшие доски сцены и тлеющие искры. Сезон 3."}},new JO{{"id","f3_storm"},{"name","Гроза над парком"},{"src","pass"},{"desc","Молния и дождь ночи 13 ноября (анимированная). Сезон 3."}},new JO{{"id","f3_remnant"},{"name","Остаток прошлого"},{"src","pass"},{"desc","Маска без замка и нити Эхо. Финал сезона 3."}}},(f)=>{FRAMES.Add(f);FRMAP[f.id]=f;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(REC3,(r)=>{RECS.Add(r);RECMAP[r.id]=r;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{PROC.s3box=s3seq(new[]{12,15,19,24,22,19,15,17,14,10,12,null,12,15,19,22,24,27,26,22,19,null,17,15},0.38f,(n,d,i)=>{recT(s3f(n),1.6f,"triangle",0.05f,new JO{{"attack",0.003f},{"delay",d},{"det",-6}});recT(s3f(n) * 2.01f,0.5f,"sine",0.012f,new JO{{"delay",d}});if(i % 6 == 0){recT(s3f(n - 24),2,"sine",0.03f,new JO{{"delay",d}});}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{PROC.s3waltz=s3seq(new[]{0,7,10,null,7,10,-2,5,9,null,5,9,-5,3,7,null,3,7,-7,2,5,2,5,7},0.42f,(n,d,i)=>{var bass=i % 3 == 0;recT(s3f(n - ((jt(bass) ? 12 : 0))),(jt(bass) ? 1.4f : 0.7f),(jt(bass) ? "sine" : "triangle"),(jt(bass) ? 0.05f : 0.035f),new JO{{"attack",0.01f},{"delay",d},{"det",Mathf.Sin(i) * 12}});});}catch(Exception _ex){Debug.LogException(_ex);}
            try{PROC.s3hippo=s3seq(new[]{12,12,16,19,17,16,14,12,9,12,14,null,12,16,19,24,21,19,17,16,14,16,12,null},0.24f,(n,d,i)=>{recT(s3f(n),0.3f,"square",0.02f,new JO{{"lp",1400},{"delay",d},{"det",rnd(-15,15)}});if(i % 2 == 0){recT(s3f((i % 4 == 0 ? -12 : -5)),0.25f,"triangle",0.04f,new JO{{"delay",d}});}if(i % 4 == 2){recN(0.05f,0.02f,new JO{{"f",5000},{"delay",d}});}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{PROC.s3storm=()=>{var s=new O_s{next=AU.now() + 0.2f,step=0,th=rnd(6,12)};var mel=new[]{7,null,3,null,0,null,-2,null,0,3,null,null};s.tick=()=>{var now=AU.now();while(s.next < now + 0.3f){var d=Mathf.Max(0,s.next - now);recN(0.6f,0.012f,new JO{{"f",900},{"q",0.7f},{"delay",d}});var n=mel[(int)(s.step % jlen(mel))];if(n != null){recT(s3f(n),2.2f,"sine",0.04f,new JO{{"attack",0.02f},{"delay",d}});}s.th-=0.6f;if(s.th <= 0){s.th=rnd(8,16);recN(2.5f,0.07f,new JO{{"f",180},{"type","lowpass"},{"delay",d}});recT(48,2.4f,"sine",0.05f,new JO{{"slide",30},{"delay",d}});}s.next+=0.6f;s.step++;}};return;};}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(JM3,(s,i)=>V38_JM[(int)("jm_" + (i + 1))]=s);}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{try{var src=jstr(jmDraw);var a=src.IndexOf("// padlock through the stitched mouth");var b=src.IndexOf("// small plaque");if((a < 0 || b < 0)){return;}var seg=jslice(src,a,b);var cut=seg.lastIndexOf("c.restore();");var inner=jslice(seg,0,cut);var ns=jslice(src,0,a) + "jm38Mouth(c,C,t,()=>{" + inner + "});\n " + jslice(seg,cut) + jslice(src,b);jmDraw=/*CALL*/new Function("return " + ns)();}catch(System.Exception e){console.error("jm38",e);}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(SG3,(ch)=>SG_CH.Add(ch));}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var SPK=new O_SPK{e=new string[]{"#9fe0d0","#3a8a80"},p=new string[]{"#e8e0ff","#8a7ab0"},j=new string[]{"#e070ff","#7a3a9a"}};var _dr=(typeof_(sgDrawBox) == "function" ? null : null);/*expr*/;/*expr*/;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{try{var set=document.querySelector("#settings .set");if((!jt(set) || jt(S_("sRefK")))){return;}var l=document.createElement("span");l.textContent="Роль в матче";var box=document.createElement("div");box.innerHTML="<div class=\"row\" style=\"flex-wrap:wrap\"><div class=\"tog\" id=\"sRefK\">Отказаться от роли убийцы</div><div class=\"tog\" id=\"sRefS\">Отказаться от роли выжившего</div></div><div id=\"sRefInfo\" style=\"font-size:11px;color:#cba;margin-top:2px\"></div>";set.appendChild(l);set.appendChild(box);void tg(float v){AU.init();var V=S.v38;if(jt(roleCdLeft())){toast("Отказ от роли снова будет доступен через " + fmtLeft(roleCdLeft()),1800);return;}var cur=roleRefuse();if(cur == v){roleStop((((int)(V.roleUsed))) > 0);toast(((((int)(V.roleUsed))) > 0 ? "Отказ выключен. Перерыв 24 ч" : "Отказ выключен"),1600);}else {V.roleRefuse=v;if(!jt(cur)){V.roleLeft=ROLE_ROUNDS;V.roleUsed=0;}save();toast((v == "k" ? "Теперь ты выживший (" + V.roleLeft + " р.)" : "Теперь ты аниматроник (" + V.roleLeft + " р.)"),1600);}roleRefUI();}(S_("sRefK")).onclick=(_e)=>tg("k");(S_("sRefS")).onclick=(_e)=>tg("s");roleRefUI();setInterval(()=>{if(mode == "settings"){roleRefUI();}},1000);}catch(System.Exception e){console.error(e);}}();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
