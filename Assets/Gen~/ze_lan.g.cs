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
        // [ze_lan.js]
        public static float LAN_PROTO=1;
        // [ze_lan.js]
        public static float LAN_PORT=47391;
        // [ze_lan.js]
        public static float LAN_SNAP_MS=83;
        // [ze_lan.js]
        public static float LAN_IN_MS=50;
        // [ze_lan.js]
        public static float LAN_TIMEOUT=7000;
        // [ze_lan.js]
        public static O_LAN LAN=new O_LAN{role="",ws=null,key="",ip="",port=LAN_PORT,peers=new O_peers{},order=new List<object>(),lobby=null,myId=0,inMatch=false,go=false,cfg=new O_cfg{map="rot",team="1v4",ranked=false},found=new List<object>{},status="",snapT=null,inT=0,pend=new O_pend{},lastSnap=0,REG=new O_REG{},ctlPeer=null,slotTok="",myRole="s",nick="",seq=0,ended=false,hostLost=false,netIdN=0};
        // [ze_lan.js]
        public static float lanNative()
        {
try{return jor(jor(window.WWLan,window.__wwLanShim),null);}catch(System.Exception e){return null;}
        }
        // [ze_lan.js]
        public static bool lanCanHost()
        {
return !(!jt(lanNative()));
        }
        // [ze_lan.js]
        public static string lanIpToCode(float ip)
        {
var p=(jsplit(jstr(jor(ip,"")),".")).SelectL(Number);
if((jlen(p) != 4 || jt(p.Any((x)=>!((x >= 0 && x <= 255)))))){return "";}
return (jstr(((p[0] * 256 + p[1]) * 256 + p[2]) * 256 + p[3] >>> 0)).ToUpper();
        }
        // [ze_lan.js]
        public static string lanCodeToIp(Cv c)
        {
c=(jstr(jor(c,""))).Trim();
if(jt((new JRegex(@"^\d{1,3}(\.\d{1,3}){3}(:\d+)?$","")).test(c))){return (jsplit(c,":"))[0];}
if(!jt((new JRegex(@"^[0-9A-Za-z]{1,7}$","")).test(c))){return "";}
var n=parseInt(c);
if(((!jt(isFinite(n)) || n < 0) || n > 0xffffffff)){return "";}
return string.Join(".",new[]{n >>> 24,n >>> 16 & 255,n >>> 8 & 255,n & 255});
        }
        // [ze_lan.js]
        public static float lanNickOk(float n)
        {
n=(jrep(jstr(jor(n,"")),new JRegex(@"\s+","g")," ")).Trim();
if(((jlen(n) < 2 || jlen(n) > 16) || !jt((new JRegex(@"^[\p{L}\p{N} _\-.]+$","u")).test(n)))){return null;}
var low=jrep(n.ToLower(),new JRegex(@"[\s_\-.0-9]","g"),"");
if(jt((new string[]{"хуй","пизд","ебат","ебан","бляд","сука","fuck","shit","bitch","nigg","cunt","hitler","nazi"}).Any((b)=>low.Contains(b)))){return null;}
return n;
        }
        // [ze_lan.js]
        public static void lanSend(float o)
        {
var w=LAN.ws;
if((jt(w) && w.readyState == 1)){try{w.send(Json.Write(o));}catch(System.Exception e){}}
        }
        // [ze_lan.js]
        public static void lanTo(string id, float o)
        {
var w=LAN.ws;
if((!jt(w) || w.readyState != 1)){return;}
try{w.send("@" + ((id == "*" ? "*" : jstr(((int)(id))))) + "|" + Json.Write(o));}catch(System.Exception e){}
        }
        // [ze_lan.js]
        public static void lanStatus(float t)
        {
LAN.status=t;
var e=S_("lanStat");
if(jt(e)){e.textContent=t;}
        }
        // [ze_lan.js]
        public static string lanOkH(string id)
        {
return ((typeof_(id) == "string" && jt(HMAP[id])) ? id : null);
        }
        // [ze_lan.js]
        public static string lanOkK(string id)
        {
return ((((typeof_(id) == "string" && jt(KMAP[id])) && id != "catdog") && id != "jasonk") ? id : null);
        }
        // [ze_lan.js]
        public static string lanOkSk(string id, float sk)
        {
return (((jt(sk) && jt(SKINS[sk])) && SKINS[sk].ch == id) ? sk : "");
        }
        // [ze_lan.js]
        public static string lanOwnH(string id)
        {
return (((jt(lanOkH(id)) && jt(S.unl.h.Contains(id))) && jt(chVisible(id))) ? id : null);
        }
        // [ze_lan.js]
        public static string lanOwnK(string id)
        {
return (((jt(lanOkK(id)) && jt(S.unl.k.Contains(id))) && jt(chVisible(id))) ? id : null);
        }
        // [ze_lan.js]
        public static O_lanMyChoice_r lanMyChoice()
        {
var sc=jor(jor(jor(lanOwnH(S.sel.h),lanOwnH("marina")),S.unl.h.Find1(lanOwnH)),"marina");var kc=jor(jor(jor(lanOwnK(S.sel.k),lanOwnK("chorist")),S.unl.k.Find1(lanOwnK)),"chorist");
return new O_lanMyChoice_r{sc=sc,kc=kc,sks=jor(curSkin(sc),""),skk=jor(curSkin(kc),"")};
        }
        // [ze_lan.js]
        public static string lanEffPref()
        {
var r=(typeof_(roleRefuse) == "function" ? roleRefuse() : "");
var p=jor(LAN.cfg.pref,"any");
if(r == "k"){return "s";}
if(r == "s"){return "k";}
return p;
        }
        // [ze_lan.js]
        public static float lanTicket(float o)
        {
if(typeof_(o.tk) != "number"){o.tk=random();}
return o.tk;
        }
        // [ze_lan.js]
        public static float lanResolve(float pool, float duo)
        {
var NS=(jt(duo) ? 6 : 4);var NK=(jt(duo) ? 2 : 1);
float by(float a)=>jslice(a).SortJ((x,y)=>lanTicket(x) - lanTicket(y));
var R=new O_R{K=new List<object>{},S=new List<object>(),why=new O_why{}};
var ks=by(pool.WhereL((h)=>h.pref == "k"));
jeach(ks,(h,i)=>{if(i < NK){R.K.Add(h);}else {R.S.Add(h);R.why[h.id]="жребий: аниматроников " + NK + ", хотят " + jlen(ks);}});
var any=by(pool.WhereL((h)=>h.pref == "any"));
if(((!jt(jlen(R.K)) && jt(jlen(any))) && jlen(pool) > 1)){var h=jshift(any);R.K.Add(h);R.why[h.id]="«любая роль» → аниматроник";}
foreach(var h in any){R.S.Add(h);}
foreach(var h in pool){if(h.pref == "s"){R.S.Add(h);}}
while((jlen(R.S) > NS && jlen(R.K) < NK)){var c=jor(jor(jor((by(R.S.WhereL((h)=>h.pref == "any")))[0],(by(R.S.WhereL((h)=>(!jt(R.why[h.id]) && !jt(h.@ref)))))[0]),(by(R.S.WhereL((h)=>!jt(h.@ref))))[0]),by(R.S)[0]);R.S.Splice(R.S.IndexOf(c),1);R.K.Add(c);R.why[c.id]="мест выживших только " + NS + " — жребий";}
var usedS=new HashSet<object>();var usedK=new HashSet<object>();
R.ch=new O_ch{};
float pri(float L,float r)=>((by(L).SelectL((h,i)=>new float[]{h,i})).SortJ((x,y)=>jor(((x[0].pref == r ? 0 : 1)) - ((y[0].pref == r ? 0 : 1)),x[1] - y[1]))).SelectL((x)=>x[0]);
foreach(var h in pri(R.S,"s")){if(!jt(usedS.has(h.sc))){usedS.add(h.sc);R.ch[h.id]=new JO{{"id",h.sc},{"sk",jor(h.sks,"")}};}}
foreach(var h in pri(R.K,"k")){if(!jt(usedK.has(h.kc))){usedK.add(h.kc);R.ch[h.id]=new JO{{"id",h.kc},{"sk",jor(h.skk,"")}};}}
foreach(var h in R.S){if(!jt(R.ch[h.id])){var id=jor((shuffle((HUNTERS.WhereL((x)=>(x.id != "jason" && !jt(usedS.has(x.id))))).SelectL((x)=>x.id)))[0],"marina");usedS.add(id);R.ch[h.id]=new JO{{"id",id},{"sk",""},{"taken",1}};R.why[h.id]=((jt(R.why[h.id]) ? R.why[h.id] + "; " : "")) + (jor(HMAP[h.sc],new JO{})).name + " уже занят(а)";}}
foreach(var h in R.K){if(!jt(R.ch[h.id])){var id=jor((shuffle((KILLERS.WhereL((x)=>(jt(lanOkK(x.id)) && !jt(usedK.has(x.id))))).SelectL((x)=>x.id)))[0],"chorist");usedK.add(id);R.ch[h.id]=new JO{{"id",id},{"sk",""},{"taken",1}};R.why[h.id]=((jt(R.why[h.id]) ? R.why[h.id] + "; " : "")) + (jor(KMAP[h.kc],new JO{})).name + " уже занят";}}
R.@as=new O_as{};
foreach(var h in R.K){(R.@as)[h.id]="k";}
foreach(var h in R.S){(R.@as)[h.id]="s";}
return R;
        }
        // [ze_lan.js]
        public static float lanPool()
        {
var me=lanMyChoice();
LAN.hostTk=jor(LAN.hostTk,new JO{});
return lanPeerList().SelectL((h)=>(jt(h.host) ? Obj_assign(new JO{},h,me,new JO{{"tk",lanTicket(LAN.hostTk)}}) : Obj_assign(new JO{},h,new JO{{"sc",LAN.peers[h.id].sc},{"kc",LAN.peers[h.id].kc},{"sks",LAN.peers[h.id].sks},{"skk",LAN.peers[h.id].skk},{"tk",lanTicket(LAN.peers[h.id])}})));
        }
        // [ze_lan.js]
        public static void lanHostOpen()
        {
var N=lanNative();
if(!jt(N)){lanStatus("Хостить можно только в Android-приложении");return;}
var nick=jor(jor(lanNickOk((S_("lanNick")).value),lanNickOk(S.prof.name)),"Хост");
LAN.nick=nick;
localStorage.setItem("zk_lan_nick",nick);
object r=null;
try{r=Json.Parse(jor(N.startHost(nick,(LAN.cfg.team == "2v6" ? 8 : 5)),"null"));}catch(System.Exception e){}
if((!jt(r) || !jt(r.ok))){lanStatus("Не удалось запустить сервер" + (((jt(r) && jt(r.err)) ? ": " + r.err : "")) + ". Проверь Wi-Fi.");return;}
LAN.role="host";
LAN.key=r.key;
LAN.ip=jor(r.ip,"");
LAN.port=jor(r.port,LAN_PORT);
LAN.peers=new O_peers{};
LAN.order=new List<object>();
LAN.inMatch=false;
var ws=new WebSocket("ws://127.0.0.1:" + LAN.port + "/host?key=" + encodeURIComponent(r.key));
LAN.ws=ws;
lanStatus("Запуск…");
ws.onopen=(_e)=>{lanStatus("Комната открыта");lanHostLobby();};
ws.onmessage=(e)=>{float d=0;try{d=Json.Parse(e.data);}catch(System.Exception x){return;}lanHostMsg(d);};
ws.onclose=(_e)=>{if(LAN.role != "host"){return;}var was=LAN.inMatch;lanReset();lanStatus("Сервер остановлен");lanRender();if(((jt(was) && jt(G)) && !jt(G.over))){toast("Локальный сервер остановлен — матч окончен",2600);lanEndLocal();}};
lanRender();
        }
        // [ze_lan.js]
        public static void lanHostClose()
        {
var N=lanNative();
try{lanTo("*",new JO{{"k","kick"},{"why","host_left"}});}catch(System.Exception e){}
LAN.role="";
try{if(jt(LAN.ws)){LAN.ws.close();}}catch(System.Exception e){}
try{if(jt(N)){N.stopHost();}}catch(System.Exception e){}
lanReset();
lanRender();
        }
        // [ze_lan.js]
        public static void lanReset()
        {
clearInterval(LAN.snapT);
LAN.snapT=null;
LAN.ws=null;
LAN.role="";
LAN.peers=new O_peers{};
LAN.order=new List<object>();
LAN.lobby=null;
LAN.inMatch=false;
LAN.go=false;
LAN.REG=new O_REG{};
        }
        // [ze_lan.js]
        public static List<O__none_e> lanPeerList()
        {
var me=lanMyChoice();
var L=new[]{new O_L_e{id=0,nick=LAN.nick,pref=lanEffPref(),host=true,fid=frMyId(),@ref=!(!((typeof_(roleRefuse) == "function" && jt(roleRefuse()))))}};
foreach(var id in LAN.order){var p=LAN.peers[id];if((jt(p) && jt(p.hello))){L.Add(new JO{{"id",p.id},{"nick",p.nick},{"pref",p.pref},{"host",false},{"fid",jor(p.fid,"")},{"ref",!(!jt(p.@ref))}});}}
/*expr*/;
return L;
        }
        // [ze_lan.js]
        public static void lanHostLobby()
        {
if(LAN.role != "host"){return;}
var max=(LAN.cfg.team == "2v6" ? 8 : 5);
var pool=lanPool();
var Rz=lanResolve(pool,LAN.cfg.team == "2v6");
LAN.res=Rz;
var players=pool.SelectL((h)=>{var c=jor(Rz.ch[h.id],new JO{});var @as=jor((Rz.@as)[h.id],"s");var ch=(@as == "k" ? KMAP[c.id] : HMAP[c.id]);return;});
var lob=new O_lob{k="lobby",players=players,cfg=new O_cfg{map=LAN.cfg.map,team=LAN.cfg.team,ranked=!(!jt(LAN.cfg.ranked))},max=max,state=(jt(LAN.inMatch) ? "play" : "lobby"),host=LAN.nick};
LAN.lobby=Obj_assign(new JO{},lob,new JO{{"you",0}});
foreach(var id in LAN.order){if((jt(LAN.peers[id]) && jt(LAN.peers[id].hello))){lanTo(id,Obj_assign(new JO{},lob,new JO{{"you",id}}));}}
try{var N=lanNative();if((jt(N) && jt(N.updateBeacon))){N.updateBeacon(Json.Write(new JO{{"name",LAN.nick},{"n",jlen(players)},{"max",max},{"state",lob.state}}));}}catch(System.Exception e){}
lanRender();
        }
        // [ze_lan.js]
        public static void lanHostMsg(float d)
        {
if(d.k == "pj"){LAN.peers[d.id]=new JO{{"id",d.id},{"hello",false},{"nick",""},{"pref","any"},{"inp",new JO{{"mx",0},{"my",0},{"btn",new JO{}},{"pressed",new JO{}}}},{"mg",-1},{"mgT",0}};return;}
if(d.k == "pl"){lanPeerGone(d.id);return;}
if(d.k != "pm"){return;}
var P=LAN.peers[d.id];
if(!jt(P)){return;}
var m=d.d;
if((!jt(m) || typeof_(m) != "object")){return;}
if(m.k == "hello"){if((m.v != LAN_PROTO || m.ver != V38_VERSION)){lanTo(d.id,new JO{{"k","kick"},{"why","version"},{"ver",V38_VERSION}});return;}var max=(LAN.cfg.team == "2v6" ? 8 : 5);if(jlen(lanPeerList()) >= max){lanTo(d.id,new JO{{"k","kick"},{"why","full"}});return;}if(jt(LAN.inMatch)){lanTo(d.id,new JO{{"k","kick"},{"why","in_progress"}});return;}P.hello=true;P.fid=(jt((new JRegex(@"^[0-9a-f]{12}$","")).test(m.fid)) ? m.fid : "");P.nick=jor(lanNickOk(m.nick),"Игрок " + d.id);lanHostPeerPrefs(P,m);if(!jt(LAN.order.Contains(d.id))){LAN.order.Add(d.id);}lanHostLobby();msgLobby(P.nick + " подключился");return;}
if(!jt(P.hello)){return;}
if(m.k == "fr"){frHostRoute(P,m);return;}
if(m.k == "pref"){lanHostPeerPrefs(P,m);lanHostLobby();return;}
if(m.k == "in"){var I=P.inp;I.mx=clamp(jor(jnum(m.mx),0),-1,1);I.my=clamp(jor(jnum(m.my),0),-1,1);I.btn=(jt(isObj(m.b)) ? new JO{{"act",!(!jt(m.b.act))},{"run",!(!jt(m.b.run))}} : new JO{});if(jt((m.p is System.Collections.IList))){foreach(var a in m.p){if((typeof_(a) == "string" && jlen(a) < 8)){I.pressed[a]=true;}}}P.mg=(typeof_(m.mg) == "number" ? ((int)(m.mg)) : -1);P.lastIn=JDate.now();return;}
if(m.k == "mg"){lanHostMg(P,m);return;}
if(m.k == "bye"){lanPeerGone(d.id);return;}
        }
        // [ze_lan.js]
        public static void msgLobby(float t)
        {
lanStatus(t);
        }
        // [ze_lan.js]
        public static void lanHostPeerPrefs(float P, float m)
        {
P.pref=((m.pref == "k" || m.pref == "s") ? m.pref : "any");
P.@ref=(!(!jt(m.@ref)) && P.pref != "any");
P.sc=jor(lanOkH(m.sc),"marina");
P.kc=jor(lanOkK(m.kc),"chorist");
P.sks=lanOkSk(P.sc,m.sks);
P.skk=lanOkSk(P.kc,m.skk);
        }
        // [ze_lan.js]
        public static void lanPeerGone(string id)
        {
var P=LAN.peers[id];
if(!jt(P)){return;}
/*DELETE*/LAN.peers[id];
LAN.order=LAN.order.WhereL((x)=>x != id);
if((jt(LAN.inMatch) && jt(G))){foreach(var e in G.surv.ConcatL(G.killers)){if(e.netHuman == id){e.netHuman=0;e.bot=true;e.netNick="";if(jt(e.ai)){e.ai.path=null;e.ai.repath=0;if(e.kind == 's'){e.ai.repairGen=null;}}e.repairing=null;msg((jor(P.nick,"Игрок")) + " вышел — его место занял бот","#ffd27a");toast((jor(P.nick,"Игрок")) + " отключился — его место занял бот",2000);}}}
if(jt(P.hello)){lanHostLobby();}
        }
        // [ze_lan.js]
        public static void lanHostStart()
        {
if((LAN.role != "host" || jt(LAN.inMatch))){return;}
var humans=lanPeerList();
if(jlen(humans) < 2){lanStatus("Нужно минимум 2 игрока");return;}
var duo=LAN.cfg.team == "2v6";var NS=(jt(duo) ? 6 : 4);var NK=(jt(duo) ? 2 : 1);
var me=lanMyChoice();
var pool=humans.SelectL((h)=>(jt(h.host) ? Obj_assign(new JO{},h,new JO{{"sc",me.sc},{"kc",me.kc},{"sks",me.sks},{"skk",me.skk}}) : Obj_assign(new JO{},h,(jt(LAN.peers[h.id]) ? new JO{{"sc",LAN.peers[h.id].sc},{"kc",LAN.peers[h.id].kc},{"sks",LAN.peers[h.id].sks},{"skk",LAN.peers[h.id].skk}} : new JO{}))));
var Rz=lanResolve(pool,duo);
var killers=Rz.K;var survs=Rz.S;
if((jlen(survs) > NS || jlen(killers) > NK)){lanStatus("Слишком много игроков для этого режима");return;}
var hostK=killers.Any((h)=>h.host);
var role=(jt(hostK) ? "k" : "s");
var sOrder=jslice(survs).SortJ((a,b)=>((jt(b.host) ? 1 : 0)) - ((jt(a.host) ? 1 : 0)));
var used=new HashSet<object>();
var slotsS=new List<object>();
foreach(var h in sOrder){var c=Rz.ch[h.id];slotsS.Add(new JO{{"h",h},{"id",c.id},{"sk",c.sk}});used.add(c.id);}
var free=shuffle((HUNTERS.WhereL((x)=>((x.id != "jason" && jt(chVisible(x.id))) && !jt(used.has(x.id))))).SelectL((x)=>x.id));
var planS=new List<object>();
for(int i=0;i < NS;i++){planS.Add((jt(slotsS[i]) ? new JO{{"id",slotsS[i].id},{"sk",slotsS[i].sk},{"peer",(jt(slotsS[i].h.host) ? 0 : slotsS[i].h.id)}} : new JO{{"id",jor(jshift(free),"marina")},{"sk",""},{"peer",-1}}));}
var kOrder=jslice(killers).SortJ((a,b)=>((jt(b.host) ? 1 : 0)) - ((jt(a.host) ? 1 : 0)));
var planK=new List<object>();
var kUsed=new HashSet<object>();
foreach(var h in kOrder){var c=Rz.ch[h.id];kUsed.add(c.id);planK.Add(new JO{{"id",c.id},{"sk",c.sk},{"peer",(jt(h.host) ? 0 : h.id)}});}
if((jt(duo) && jlen(planK) < 2)){var pk=(shuffle((KILLERS.WhereL((x)=>((jt(lanOkK(x.id)) && jt(chVisible(x.id))) && !jt(kUsed.has(x.id))))).SelectL((x)=>x.id)))[0];if((jt(pk) && jlen(planK) == 1)){planK.Add(new JO{{"id",pk},{"sk",""},{"peer",-1}});}}
foreach(var p in pool){/*DELETE*/p.tk;}
foreach(var id in LAN.order){if(jt(LAN.peers[id])){/*DELETE*/LAN.peers[id].tk;}}
LAN.hostTk=new O_hostTk{};
var map=(LAN.cfg.map == "rot" ? pickMap(false) : LAN.cfg.map);
LAN.plan=new O_plan{S=planS,K=planK,map=map,duo=duo};
LAN.ranked=!(!jt(LAN.cfg.ranked));
lanBuildWorld(role,map,duo,LAN.plan,LAN.ranked);
jeach(G.surv,(e,i)=>{var p=planS[i];if((jt(p) && p.peer > 0)){e.netHuman=p.peer;e.bot=false;e.netNick=jor((jor(LAN.peers[p.peer],new JO{})).nick,"");}});
var kh=G.killers.WhereL((k)=>k.half != "cat");
jeach(planK,(p,j)=>{var e=kh[j];if((jt(e) && p.peer > 0)){e.netHuman=p.peer;e.bot=false;e.netNick=jor((jor(LAN.peers[p.peer],new JO{})).nick,"");}});
if(jt(G.you)){G.you.netNick=LAN.nick;}
LAN.inMatch=true;
LAN.go=false;
LAN.ended=false;
LAN.seq=0;
lanAssignIds();
foreach(var id in LAN.order){var P=LAN.peers[id];if((!jt(P) || !jt(P.hello))){continue;}var e=G.surv.ConcatL(G.killers).Find1((x)=>x.netHuman == id);if(!jt(e)){lanTo(id,new JO{{"k","kick"},{"why","no_slot"}});continue;}P.inp=new O_inp{mx=0,my=0,btn=new O_btn{},pressed=new O_pressed{}};P.mg=-1;P.lastIn=JDate.now();P.stats=new Stats{gens=0,hits=0,downs=0,elims=0,rescues=0,stuns=0};lanTo(id,new JO{{"k","start"},{"map",map},{"duo",duo},{"ranked",LAN.ranked},{"role",e.kind},{"tok","e" + e.netId},{"snap",lanSnapshot(true)}});}
clearInterval(LAN.snapT);
LAN.snapT=setInterval(lanHostTick,LAN_SNAP_MS);
setTimeout(()=>{if((!jt(LAN.inMatch) || !jt(G))){return;}LAN.go=true;LAN.goAt=JDate.now();foreach(var id in LAN.order){var P=LAN.peers[id];if(jt(P)){P.lastIn=JDate.now();}}lanTo("*",new JO{{"k","go"}});beginGame();},6500);
lanClose();
lanHostLobby();
        }
        // [ze_lan.js]
        public static void lanBuildWorld(float role, float map, float duo, O_R plan, float ranked)
        {
var keep=new O_keep{mode=S.rank.mode,last=S.lastMap,roles=jslice(S.roles),fm=window.__forceMap,fk=window.__forceKiller,fp=window.__forcePartner};
S.rank.mode="casual";
window.__forceMap=map;
var mk=mkSurv;var ak=addKillerEnt;
float kc=0;
if(jt(plan)){window.__forceKiller=(role == "k" ? null : jand(plan.K[0],plan.K[0].id));window.__forcePartner=(jt(duo) ? jor(jand(plan.K[1],plan.K[1].id),null) : null);if((role == "k" && jt(plan.K[0]))){keep.selk=S.sel.k;S.sel.k=plan.K[0].id;}mkSurv=(id,bot,i)=>{var p=plan.S[i];if(jt(p)){id=p.id;bot=p.peer != 0;}var e=/*call*/mk(id,bot,i);if(((jt(p) && p.peer > 0) && jt(p.sk))){e.ch=skinnedCh(id,p.sk);}return;};addKillerEnt=(id,bot,sk,sp)=>{var p=plan.K[kc];if(jt(p)){id=p.id;if(p.peer != 0){bot=true;}if((p.peer > 0 && !jt(sk))){sk=jor(p.sk,"");}}kc++;{/*call*/ak(id,bot,sk,sp);return;}};}
try{startNight(role,new JO{{"duo",duo},{"ranked",!(!jt(ranked))}});}finally{if(keep.selk != null){S.sel.k=keep.selk;}mkSurv=mk;addKillerEnt=ak;S.rank.mode=keep.mode;S.lastMap=keep.last;S.roles=keep.roles;window.__forceMap=keep.fm;window.__forceKiller=keep.fk;window.__forcePartner=keep.fp;save();}
G.lan=true;
G.timeScale=1;
G.ranked=!(!jt(ranked));
if(((jt(ranked) && typeof_(roleRefuse) == "function") && jt(roleRefuse()))){var V=S.v38;V.roleLeft--;V.roleUsed=(((int)(V.roleUsed))) + 1;if(V.roleLeft <= 0){roleStop(true);}else {save();}}
        }
        // [ze_lan.js]
        public static void lanAssignIds()
        {
if(!jt(G)){return;}
foreach(var e in G.surv.ConcatL(G.killers)){if(!jt(e.netId)){e.netId=++LAN.netIdN;}}
        }
        // [ze_lan.js]
        public static void lanCtl(float orig, Ent e, float dt)
        {
var P=LAN.peers[e.netHuman];
var I=(jt(P) ? P.inp : new JO{{"mx",0},{"my",0},{"btn",new JO{}},{"pressed",new JO{}}});
var sv=new O_sv{mx=IN.mx,my=IN.my,btn=IN.btn,pressed=IN.pressed,keys=IN.keys};var mg=MG;var you=G.you;var kil=G.killer;var st=Obj_assign(new JO{},S.stats);var fx=new[]{G.shake,G.flash,G.redFlash,G.jump};
IN.mx=I.mx;
IN.my=I.my;
IN.btn=jor(I.btn,new JO{});
IN.pressed=jor(I.pressed,new JO{});
IN.keys=new O_keys{};
MG=null;
LAN.ctlPeer=P;
if(e.kind == 'k'){G.you=e;}
try{orig(e,dt);}catch(System.Exception x){console.error("lanCtl",x);}finally{IN.mx=sv.mx;IN.my=sv.my;IN.btn=sv.btn;IN.pressed=sv.pressed;IN.keys=sv.keys;MG=mg;LAN.ctlPeer=null;if(jt(G)){G.you=you;G.killer=kil;(G.shake,G.flash,G.redFlash,G.jump)=fx;};foreach(var k in keys(st)){S.stats[k]=st[k];}foreach(var k in Obj_keys(S.stats)){if(!(In(k,st))){/*DELETE*/S.stats[k];}}if(jt(P)){P.inp.pressed=new O_pressed{};}}
if(e.kind == 's'){var g=((jt(P) && P.mg >= 0) ? G.gens[P.mg] : null);if((((((jt(g) && !jt(g.done)) && e.state == "normal") && dist(e,g) < 72) && !jt(e.act)) && !jt(e.chan))){e.repairing=g;g.rep++;e.wantX=e.wantY=0;}else {e.repairing=null;}}
        }
        // [ze_lan.js] patch 3
        public static float controlSurvPlayer__3(Ent s, float dt)
        {
if((((LAN.role == "host" && jt(G)) && jt(G.lan)) && jt(s.netHuman))){return lanCtl(controlSurvPlayer__2,s,dt);}
return controlSurvPlayer__2(s,dt);
        }
        // [ze_lan.js] patch 2
        public static float controlKillerPlayer__2(Ent k, float dt)
        {
if((((LAN.role == "host" && jt(G)) && jt(G.lan)) && jt(k.netHuman))){return lanCtl(controlKillerPlayer__1,k,dt);}
return controlKillerPlayer__1(k,dt);
        }
        // [ze_lan.js] patch 1
        public static void toast__1(float t, float ms)
        {
if(jt(LAN.ctlPeer)){lanTo(LAN.ctlPeer.id,new JO{{"k","toast"},{"t",jstr(t)},{"ms",jor(ms,0)}});return;}
{toast__0(t,ms);return;}
        }
        // [ze_lan.js]
        public static void lanHostMg(float P, float m)
        {
if(((!jt(LAN.inMatch) || !jt(G)) || jt(G.over))){return;}
var e=G.surv.Find1((s)=>s.netHuman == P.id);
if(!jt(e)){return;}
var now=JDate.now();
if(m.type == "tent"){if((e.state == "tent" && m.res != "cancel")){try{tentResult(e,m.res == "success");}catch(System.Exception x){console.error(x);}}return;}
var g=G.gens[(int)(((int)(m.gi)))];
if(((((!jt(g) || jt(g.done)) || jt(G.power)) || e.state != "normal") || dist(e,g) > 90)){return;}
var stepStart=Mathf.Floor((float)g.prog / 0.5f + 1e-6f) * 0.5f;
if(m.res == "success"){if(now - (jor(P.mgT,0)) < 1800){return;}P.mgT=now;genStepComplete(g,e);if((jt(g.done) && jt(P.stats))){P.stats.gens++;}}else {if(m.res == "fail"){makeNoise(g.x,g.y,620,"fail",e);G.fx.Add(new Fx{type="spark",x=g.x,y=g.y,t=0});g.prog=Mathf.Max(stepStart,g.prog - 0.03f);}else {var p=clamp(jor(jnum(m.p),0),0,1);g.prog=Mathf.Min(stepStart + 0.45f,g.prog + 0.5f * p * 0.5f);}}
        }
        // [ze_lan.js] patch 6
        public static float hurtSurv__6(float s, Ent k)
        {
var r=hurtSurv__5(s,k);
try{if((((((jt(r) && LAN.role == "host") && jt(G)) && jt(G.lan)) && jt(k)) && jt(k.netHuman))){var P=LAN.peers[k.netHuman];if((jt(P) && jt(P.stats))){P.stats.hits++;}}}catch(System.Exception e){}
return r;
        }
        // [ze_lan.js] patch 5
        public static float downSurv__5(float s, Ent k)
        {
var r=downSurv__4(s,k);
try{if(((((LAN.role == "host" && jt(G)) && jt(G.lan)) && jt(k)) && jt(k.netHuman))){var P=LAN.peers[k.netHuman];if((jt(P) && jt(P.stats))){P.stats.downs++;}}}catch(System.Exception e){}
return r;
        }
        // [ze_lan.js] patch 6
        public static float stunKiller__6(float k, float t, Ent by)
        {
var r=stunKiller__5(k,t,by);
try{if(((((LAN.role == "host" && jt(G)) && jt(G.lan)) && jt(by)) && jt(by.netHuman))){var P=LAN.peers[by.netHuman];if((jt(P) && jt(P.stats))){P.stats.stuns++;}}}catch(System.Exception e){}
return r;
        }
        // [ze_lan.js]
        public static void lanHostTick()
        {
if(((LAN.role != "host" || !jt(LAN.inMatch)) || !jt(G))){return;}
if(jt(G.over)){return;}
lanAssignIds();
lanTo("*",lanSnapshot(false));
var now=JDate.now();
if((jt(LAN.go) && now - (jor(LAN.goAt,now)) > 15000)){foreach(var id in LAN.order){var P=LAN.peers[id];if(((jt(P) && jt(P.lastIn)) && now - P.lastIn > 15000)){lanTo(id,new JO{{"k","kick"},{"why","timeout"}});lanPeerGone(id);}}}
        }
        // [ze_lan.js]
        public static HashSet<string> LAN_SKIP=new HashSet<object>(new string[]{"ai","path","explored","vis","cam","you","role","jump","shake","flash","redFlash","timeScale","spect","heartT","beat","lastSting","notes","notesFound","stats","mgCount","ctx","netIn","lan","__hk","scared","surrender","v38sub"});
        // [ze_lan.js]
        public static Dictionary<string,object> lanTokMap()
        {
var M=new Dictionary<object,object>();
if(!jt(G)){return M;}
foreach(var e in G.surv.ConcatL(G.killers)){if(jt(e.netId)){M.set(e,"e" + e.netId);}}
jeach(G.gens,(o,i)=>M.set(o,"g" + i));
jeach(G.gates,(o,i)=>M.set(o,"t" + i));
jeach(G.hides,(o,i)=>M.set(o,"h" + i));
jeach(G.vents,(o,i)=>M.set(o,"v" + i));
jeach(DOORLIST,(o,i)=>M.set(o,"d" + i));
return M;
        }
        // [ze_lan.js]
        public static bool lanIsCh(Ch o)
        {
return jand((jt(o) && typeof_(o.id) == "string"),jor((HMAP[o.id] == o || KMAP[o.id] == o),((jt(o.@base) && jt(o.skinId)) && (HMAP[o.id] == o.@base || KMAP[o.id] == o.@base))));
        }
        // [ze_lan.js]
        public static O_lanSer_r lanSer(Ch v, float M, float depth, float top)
        {
if(v == null){return null;}
var t=typeof_(v);
if(t == "number"){return (jt(isFinite(v)) ? jround(v * 100) / 100f : 0);}
if((t == "string" || t == "boolean")){return v;}
if(t != "object"){return null;}
if(depth > 7){return null;}
if(jt((v is System.Collections.IList))){var a=new float[(int)(jlen(v))];for(int i=0;i < jlen(v);i++){var x=lanSer(v[i],M,depth + 1);a[i]=(x == null ? null : x);}return a;}
if(((((jt(ArrayBuffer.isView(v)) || (v is Map)) || (v is Set)) || (typeof_(Node) != "undefined" && (v is Node))) || (typeof_(HTMLCanvasElement) != "undefined" && (v is HTMLCanvasElement)))){return null;}
if(!jt(top)){var tok=M.get(v);if(jt(tok)){return new JO{{"$",tok}};}}
if(jt(lanIsCh(v))){return new JO{{"$c",new[]{v.id,jor(v.skinId,"")}}};}
var o=new O_o{};
foreach(var k in keys(v)){if(jt(LAN_SKIP.has(k))){continue;}var x=lanSer(v[k],M,depth + 1);if(x != null){o[k]=x;}}
return o;
        }
        // [ze_lan.js]
        public static O_lanSnapshot_r lanSnapshot(float full)
        {
var M=lanTokMap();
var R=new O_R{};
foreach(var (obj,tok) in M){R[tok]=lanSer(obj,M,0,true);}
var g=new O_g{};
foreach(var k in keys(G)){if(jt(LAN_SKIP.has(k))){continue;}var x=lanSer(G[k],M,0);if(x != null){g[k]=x;}}
var nm=new O_nm{};
foreach(var e in G.surv.ConcatL(G.killers)){if((jt(e.netId) && (jt(e.netNick) || e == G.you))){nm[(int)("e" + e.netId)]=(e == G.you ? LAN.nick : e.netNick);}}
return new O_lanSnapshot_r{k="snap",n=++LAN.seq,R=R,G=g,nm=nm,full=!(!jt(full))};
        }
        // [ze_lan.js]
        public static void lanJoin(float ipOrCode)
        {
var ip=lanCodeToIp(ipOrCode);
if(!jt(ip)){lanStatus("Неверный код или IP");return;}
if(location.protocol == "https:"){lanStatus("Браузер по https не пускает в локальную сеть — открой игру в Android-приложении");return;}
var nick=jor(lanNickOk((S_("lanNick")).value),lanNickOk(S.prof.name));
if(!jt(nick)){lanStatus("Введи ник (2–16 символов)");return;}
LAN.nick=nick;
localStorage.setItem("zk_lan_nick",nick);
lanLeaveClient(true);
LAN.role="client";
LAN.hostLost=false;
float ws=0;
try{ws=new WebSocket("ws://" + ip + ":" + LAN_PORT + "/peer");}catch(System.Exception e){lanStatus("Не удалось подключиться");LAN.role="";return;}
LAN.ws=ws;
LAN.ip=ip;
lanStatus("Подключение к " + ip + "…");
var to=setTimeout(()=>{if(ws.readyState != 1){try{ws.close();}catch(System.Exception e){}lanStatus("Хост не отвечает (" + ip + ")");}},6000);
ws.onopen=(_e)=>{clearTimeout(to);var c=lanMyChoice();lanSend(new JO{{"k","hello"},{"v",LAN_PROTO},{"ver",V38_VERSION},{"nick",nick},{"fid",frMyId()},{"pref",lanEffPref()},{"ref",!(!jt(roleRefuse()))},{"sc",c.sc},{"kc",c.kc},{"sks",c.sks},{"skk",c.skk}});lanStatus("Подключено");};
ws.onmessage=(e)=>{float d=0;try{d=Json.Parse(e.data);}catch(System.Exception x){return;}lanClientMsg(d);};
ws.onclose=(_e)=>{clearTimeout(to);if(LAN.ws != ws){return;}var was=LAN.inMatch;LAN.ws=null;LAN.role="";LAN.lobby=null;LAN.inMatch=false;lanRender();if((((jt(was) && jt(G)) && !jt(G.over)) && !jt(LAN.ended))){LAN.hostLost=true;toast("Связь с хостом потеряна — матч окончен",3000);lanEndLocal();}else {if(!jt(LAN.kicked)){lanStatus("Отключено от хоста");}}LAN.kicked=false;};
        }
        // [ze_lan.js]
        public static void lanLeaveClient(float quiet)
        {
if(LAN.role != "client"){return;}
var ws=LAN.ws;
LAN.ws=null;
LAN.role="";
LAN.lobby=null;
try{if((jt(ws) && ws.readyState == 1)){ws.send(Json.Write(new JO{{"k","bye"}}));}if(jt(ws)){ws.close();}}catch(System.Exception e){}
if(!jt(quiet)){lanStatus("Ты вышел из комнаты");}
lanRender();
        }
        // [ze_lan.js]
        public static Dictionary<string,string> LAN_KICK=new Dictionary<string,string>{{"version","Другая версия игры у хоста"},{"full","Комната заполнена"},{"in_progress","В комнате уже идёт матч"},{"host_left","Хост закрыл комнату"},{"timeout","Нет связи (тайм-аут)"},{"no_slot","Нет свободного места"}};
        // [ze_lan.js]
        public static void lanClientMsg(float d)
        {
if(d.k == "lobby"){LAN.lobby=d;LAN.myId=d.you;lanRender();return;}
if(d.k == "kick"){LAN.kicked=true;lanStatus(jor(LAN_KICK[d.why],"Отключено"));if((((jt(LAN.inMatch) && jt(G)) && !jt(G.over)) && !jt(LAN.go))){toast(jor(LAN_KICK[d.why],"Матч прерван"),2600);LAN.inMatch=false;try{if(jt(MG)){MG=null;mgEl.classList.add("hidden");}G.over=true;G.lanEndDone=true;goMenu();}catch(System.Exception e){console.error(e);}return;}if(((jt(LAN.inMatch) && jt(G)) && !jt(G.over))){toast(jor(LAN_KICK[d.why],"Матч прерван"),2600);LAN.inMatch=false;lanEndLocal();}return;}
if(d.k == "start"){lanClientStart(d);return;}
if(d.k == "go"){LAN.go=true;beginGame();return;}
if(d.k == "snap"){if((jt(LAN.inMatch) && jt(G))){lanApply(d);}return;}
if(d.k == "toast"){if(jt(LAN.inMatch)){toast(d.t,jor(d.ms,null));}return;}
if(d.k == "end"){lanClientEnd(d);return;}
if(d.k == "fr"){frIncoming(d);return;}
        }
        // [ze_lan.js]
        public static void lanClientStart(float d)
        {
AU.init();
if(jt(MG)){closeMinigame("cancel");}
lanClose();
LAN.inMatch=true;
LAN.go=false;
LAN.ended=false;
LAN.REG=new O_REG{};
LAN.myRole=(d.role == 'k' ? "k" : "s");
LAN.slotTok=d.tok;
LAN.lastSnap=JDate.now();
lanBuildWorld(LAN.myRole,d.map,!(!jt(d.duo)),null,!(!jt(d.ranked)));
G.notes=new List<string>{};
G.stats=jor(G.stats,new JO{});
jeach(G.gens,(o,i)=>LAN.REG[(int)("g" + i)]=o);
jeach(G.gates,(o,i)=>LAN.REG[(int)("t" + i)]=o);
jeach(G.hides,(o,i)=>LAN.REG[(int)("h" + i)]=o);
jeach(G.vents,(o,i)=>LAN.REG[(int)("v" + i)]=o);
jeach(DOORLIST,(o,i)=>LAN.REG[(int)("d" + i)]=o);
lanApply(d.snap);
var y=LAN.REG[d.tok];
if(jt(y)){G.you=y;if(LAN.myRole == "k"){G.killer=y;}G.role=LAN.myRole;G.cam.x=y.x;G.cam.y=y.y;revealRole=LAN.myRole;}
try{setupButtons(LAN.myRole);}catch(System.Exception e){console.error(e);}
(S_("revPre")).textContent="По Wi-Fi · Карта «" + mapName(d.map) + "» · твоя роль:";
lanRender();
        }
        // [ze_lan.js]
        public static O_lanNewEnt_r lanNewEnt(float tok)
        {
return new O_lanNewEnt_r{ai=new AI{path=null,state="patrol",tgt=null,lastX=0,lastY=0},netTok=tok};
        }
        // [ze_lan.js]
        public static Ent lanDes(float v)
        {
if((float.IsNaN(v) || typeof_(v) != "object")){return v;}
if(jt((v is System.Collections.IList))){return v.SelectL(lanDes);}
if(jt(v.S_)){return jor(LAN.REG[v.S_],LAN.REG[v.S_]=lanNewEnt(v.S_));}
if(jt(v.S_c)){return jor(jor(jor(skinnedCh((v.S_c)[0],(v.S_c)[1]),HMAP[(v.S_c)[0]]),KMAP[(v.S_c)[0]]),HMAP.marina);}
var o=new O_o{};
foreach(var k in keys(v)){o[k]=lanDes(v[k]);}
return o;
        }
        // [ze_lan.js]
        public static void lanApply(O_lanSnapshot_r d)
        {
if(!jt(G)){return;}
LAN.lastSnap=JDate.now();
var you=G.you;var prevHp=jand(you,you.hp);var prevSt=jand(you,you.state);var prevPower=G.power;
foreach(var tok in keys(d.R)){var f=d.R[tok];var o=jor(LAN.REG[tok],LAN.REG[tok]=lanNewEnt(tok));var isE=tok[0] == "e";var prev=jor(o.__hk,new List<object>());var fresh=o.x == null;foreach(var k in keys(f)){var v=lanDes(f[k]);if(((jt(isE) && (k == "x" || k == "y")) && !jt(fresh))){if(k == "x"){o.netTx=v;}else {o.netTy=v;}continue;}o[k]=v;}if(jt(isE)){if(jt(fresh)){o.netTx=o.x;o.netTy=o.y;}if(!jt(o.ai)){o.ai=new AI{path=null,state="patrol"};}}foreach(var k in prev){if(((!(In(k,f)) && k != "x") && k != "y")){/*DELETE*/o[k];}}Obj_defineProperty(o,"__hk",new JO{{"value",Obj_keys(f)},{"enumerable",false},{"configurable",true},{"writable",true}});}
foreach(var k in keys(d.G)){G[k]=lanDes(d.G[k]);}
foreach(var tok in keys(jor(d.nm,new JO{}))){var e=LAN.REG[tok];if(jt(e)){e.netNick=d.nm[tok];}}
var y=LAN.REG[LAN.slotTok];
if(jt(y)){G.you=y;G.role=LAN.myRole;if(LAN.myRole == "k"){G.killer=y;}if(y.netTx != null){var er=hypot(y.netTx - y.x,y.netTy - y.y);if((er > 44 || !jt(lanPredicts(y)))){y.x=y.netTx;y.y=y.netTy;}else {y.x+=(y.netTx - y.x) * 0.25f;y.y+=(y.netTy - y.y) * 0.25f;}}}
G.timeScale=1;
if((jt(y) && you == y)){if((typeof_(prevHp) == "number" && y.hp < prevHp)){G.redFlash=Mathf.Max(jor(G.redFlash,0),0.6f);G.shake=Mathf.Max(jor(G.shake,0),0.3f);vib(80);if((jt(MG) && MG.type != "tent")){closeMinigame("cancel");}}if((((prevSt == "normal" && y.state != "normal") && jt(MG)) && !((MG.type == "tent" && y.state == "tent")))){closeMinigame("cancel");}}
if(((jt(MG) && jt(MG.gen)) && jt(MG.gen.done))){closeMinigame("cancel");}
if((!jt(prevPower) && jt(G.power))){try{AU.siren();}catch(System.Exception e){}toast((G.role == 's' ? "Питание есть! Беги к выходу и открой ворота" : "Питание восстановлено! Охраняй выходы!"),2600);}
        }
        // [ze_lan.js]
        public static bool lanPredicts(Ent y)
        {
if((jt(MG) && y.kind == 's')){return false;}
if(y.kind == 's'){return ((((((y.state == "normal" && !jt(y.act)) && !jt(y.chan)) && !(y.v38stun > 0)) && !(y.v38sleep > 0)) && !jt(y.v38pup)) || y.state == "downed");}
return ((((!(y.stun > 0) && !(y.channel > 0)) && !jt(y.search)) && !(y.count > 0)) && !jt(y.gone));
        }
        // [ze_lan.js]
        public static void lanClientUpdate(float dt)
        {
if((!jt(G) || jt(G.over))){return;}
G.t+=dt;
if(G.endT < 0){G.timer=Mathf.Max(0,G.timer - dt);}
G.shake=Mathf.Max(0,(jor(G.shake,0)) - dt * 2);
G.flash=Mathf.Max(0,(jor(G.flash,0)) - dt * 2.5f);
G.redFlash=Mathf.Max(0,(jor(G.redFlash,0)) - dt * 1.8f);
if(jt(G.jump)){G.jump.t+=dt;if(G.jump.t > G.jump.dur){G.jump=null;}}
try{updateLamps(dt);}catch(System.Exception e){}
var y=G.you;
var v=inputVec();
foreach(var k in keys(IN.pressed)){if(jt(IN.pressed[k])){LAN.pend[k]=true;}}
if(jt(y)){if(((jt(lanPredicts(y)) && y.state != "dead") && y.state != "escaped")){y.wantX=v.x;y.wantY=v.y;y.sprint=((y.kind == 's' && !(!jt(IN.btn.run))) && v.m > 0.2f);try{integrate(y,dt);}catch(System.Exception e){}}else {y.wantX=y.wantY=0;}try{y.ctx=(y.kind == 's' ? (y.state == "normal" ? findInteractS(y) : null) : findInteractK(y));}catch(System.Exception e){y.ctx=null;}if((((((y.kind == 's' && jt(IN.pressed.act)) && jt(y.ctx)) && y.ctx.type == "gen") && !jt(MG)) && !jt(y.ch.noRepair))){try{openMinigame(y.ctx.o.mgNext,y.ctx.o);}catch(System.Exception e){console.error(e);}}if(((y.kind == 's' && y.state == "tent") && !jt(MG))){try{openMinigame("tent",null);}catch(System.Exception e){}}}
foreach(var e in G.surv.ConcatL(G.killers)){if((e == y || e.netTx == null)){continue;}var d=hypot(e.netTx - e.x,e.netTy - e.y);if(d > 160){e.x=e.netTx;e.y=e.netTy;}else {var a=Mathf.Min(1,dt * 14);e.x+=(e.netTx - e.x) * a;e.y+=(e.netTy - e.y) * a;}}
if(jt(MG)){updateMinigame(dt);}
try{updateAudioState(dt);}catch(System.Exception e){}
if(((G.role == 's' && jt(y)) && (y.state == "dead" || y.state == "escaped"))){if(((!jt(G.spect) || G.spect.state == "dead") || G.spect.state == "escaped")){G.spect=jor(aliveSurv()[0],null);}}
LAN.inT-=dt;
var pressed=Obj_keys(LAN.pend);
if((LAN.inT <= 0 || jt(jlen(pressed)))){LAN.inT=LAN_IN_MS / 1000f;lanSend(new JO{{"k","in"},{"mx",jnum(jfixed(v.x,2))},{"my",jnum(jfixed(v.y,2))},{"b",new JO{{"act",!(!jt(IN.btn.act))},{"run",!(!jt(IN.btn.run))}}},{"p",pressed},{"mg",((jt(MG) && jt(MG.gen)) ? G.gens.IndexOf(MG.gen) : -1)}});LAN.pend=new O_pend{};}
if((JDate.now() - LAN.lastSnap > LAN_TIMEOUT && jt(LAN.go))){LAN.hostLost=true;toast("Хост не отвечает — матч окончен",3000);var w=LAN.ws;LAN.inMatch=false;try{if(jt(w)){w.close();}}catch(System.Exception e){}lanEndLocal();}
        }
        // [ze_lan.js] patch 2
        public static float updateGame__2(float dt)
        {
if((((LAN.role == "client" && jt(LAN.inMatch)) && jt(G)) && jt(G.lan))){return lanClientUpdate(dt);}
if((jt(G) && jt(G.lan))){G.timeScale=1;}
return updateGame__1(dt);
        }
        // [ze_lan.js] patch 1
        public static void closeMinigame__1(float reason)
        {
if(!(((((LAN.role == "client" && jt(LAN.inMatch)) && jt(G)) && jt(G.lan)) && jt(MG)))){{closeMinigame__0(reason);return;}}
var g=MG.gen;var type=MG.type;var p=mgPartial();
MG=null;
mgEl.classList.add("hidden");
mgEl.classList.remove("warn");
if(jt(G.you)){G.you.repairing=null;}
lanSend(new JO{{"k","mg"},{"type",type},{"gi",(jt(g) ? G.gens.IndexOf(g) : -1)},{"res",(reason == "success" ? "success" : (reason == "fail" ? "fail" : "cancel"))},{"p",jnum(jfixed(p,3))}});
if((type != "tent" && jt(g))){if(reason == "success"){G.mgCount[type]=(jor(G.mgCount[type],0)) + 1;toast("Этап ремонта готов!");}else {if(reason == "fail"){toast("Сбой! Громкий шум мог привлечь аниматроника…",2200);G.shake=0.3f;vib(100);}}}
        }
        // [ze_lan.js]
        public static void lanClientEnd(float d)
        {
if((!jt(G) || !jt(G.lan))){LAN.inMatch=false;return;}
if(jt(d.snap)){lanApply(d.snap);}
LAN.ended=true;
LAN.inMatch=false;
LAN.lastMatch=true;
if(jt(d.st)){foreach(var k in keys(d.st)){if(typeof_(d.st[k]) == "number"){G.stats[k]=(jor(G.stats[k],0)) + d.st[k];}}}
foreach(var k in new string[]{"gens","hits","downs","elims","rescues","revives","stuns","braceT","traps"}){if(typeof_(G.stats[k]) != "number"){G.stats[k]=0;}}
if(d.why == "host_quit"){toast((jt(G.ranked) ? "Хост сдался — победа засчитана" : "Хост завершил матч"),2400);lanHostForfeit();}
if(jt(MG)){closeMinigame("cancel");}
if(!jt(G.lanEndDone)){G.lanEndDone=true;G.over=true;endRound();}
        }
        // [ze_lan.js]
        public static void lanHostForfeit()
        {
if(((jt(G) && jt(G.ranked)) && LAN.role != "host")){G.lanHostForfeit=true;G.surrender=false;}
        }
        // [ze_lan.js]
        public static void lanEndLocal()
        {
LAN.inMatch=false;
LAN.lastMatch=true;
if((!jt(G) || jt(G.lanEndDone))){return;}
if((LAN.role != "host" && jt(LAN.hostLost))){lanHostForfeit();}
G.lanEndDone=true;
if(jt(MG)){try{MG=null;mgEl.classList.add("hidden");}catch(System.Exception e){}}
G.over=true;
try{endRound();}catch(System.Exception e){console.error(e);goMenu();}
        }
        // [ze_lan.js] patch 5
        public static float endRound__5()
        {
var lan=jand(G,G.lan);
if(((jt(lan) && LAN.role == "host") && jt(LAN.inMatch))){LAN.inMatch=false;LAN.lastMatch=true;clearInterval(LAN.snapT);LAN.snapT=null;var snap=lanSnapshot(false);foreach(var id in LAN.order){var P=LAN.peers[id];if((jt(P) && jt(P.hello))){lanTo(id,new JO{{"k","end"},{"snap",snap},{"st",jor(P.stats,new JO{})},{"why",(jt(G.surrender) ? "host_quit" : "")}});}}setTimeout(lanHostLobby,300);}
var r=endRound__4();
if(jt(lan)){(S_("resAgain")).textContent=(jt(LAN.role) ? "В комнату" : "Ещё ночь");}
return r;
        }
        // [ze_lan.js] patch 2
        public static void forceEnd__2()
        {
if((((jt(G) && jt(G.lan)) && LAN.role == "client") && jt(LAN.inMatch))){LAN.ended=true;lanLeaveClient(true);LAN.inMatch=false;LAN.lastMatch=true;G.surrender=true;G.over=true;endRound();return;}
{forceEnd__1();return;}
        }
        // [ze_lan.js] patch 2
        public static void beginGame__2()
        {
if(((jt(G) && jt(G.lan)) && !jt(LAN.go))){return;}
{beginGame__1();return;}
        }
        // [ze_lan.js] patch 1
        public static void pauseGame__1()
        {
if((jt(G) && jt(G.lan))){if(mode == "game"){((S_("pause")).classList).remove("hidden");}return;}
{pauseGame__0();return;}
        }
        // [ze_lan.js] patch 6
        public static void drawV32HUD__6(float V)
        {
drawV32HUD__5(V);
try{if((!jt(G) || !jt(G.lan))){return;}var c=ctx;c.save();c.font="bold 10px sans-serif";c.textAlign="center";foreach(var e in G.surv.ConcatL(G.killers)){if(((((!jt(e.netNick) || e == G.you) || e.state == "dead") || e.state == "escaped") || e.state == "hidden")){continue;}var sx=(e.x - G.cam.x) * VS + W / 2f;var sy=(e.y - G.cam.y) * VS + H / 2f - 28 * VS;if((((sx < 0 || sy < 0) || sx > W) || sy > H)){continue;}if(((G.role == 's' && e.kind == 'k') && !((jt(G.vis) && jt(canView(G.vis,e.x,e.y)))))){continue;}if(((G.role == 'k' && e.kind == 's') && !((jt(G.vis) && jt(canView(G.vis,e.x,e.y)))))){continue;}c.fillCol="rgba(0,0,0,.5)";var w=c.measureText(e.netNick) + 8;c.fillRect(sx - w / 2f,sy - 9,w,12);c.fillCol=(e.kind == 'k' ? "#ff9a9a" : "#bfe8ff");c.fillText(e.netNick,sx,sy);}c.restore();}catch(System.Exception e){}
        }
        // [ze_lan.js]
        public static void lanFillSel()
        {
var sS=S_("lanSelS");var sK=S_("lanSelK");
if(!jt(sS)){return;}
var c=lanMyChoice();
string opt(float arr,float own,float cur,float k)=>string.Join("",(arr.WhereL((x)=>own(x.id))).SelectL((x)=>"<option value=\"" + x.id + "\"" + ((x.id == cur ? " selected" : "")) + ">" + ((jt(k) ? "🔪 " : "🙂 ")) + esc(x.name) + ((jt(curSkin(x.id)) ? " ★" : "")) + "</option>"));
var hs=opt(HUNTERS,lanOwnH,c.sc,0);var ks=opt(KILLERS,lanOwnK,c.kc,1);
if(sS.dataset.h != hs){sS.innerHTML=hs;sS.dataset.h=hs;}
if(sK.dataset.h != ks){sK.innerHTML=ks;sK.dataset.h=ks;}
sS.value=c.sc;
sK.value=c.kc;
        }
        // [ze_lan.js]
        public static void lanChoiceChanged()
        {
if(LAN.role == "client"){lanSend(Obj_assign(new JO{{"k","pref"},{"pref",lanEffPref()},{"ref",!(!jt(roleRefuse()))}},lanMyChoice()));}else {if(LAN.role == "host"){lanHostLobby();}}
lanRender();
        }
        // [ze_lan.js]
        public static object lanPollT=null;
        // [ze_lan.js]
        public static void lanOpen()
        {
(S_("lanNick")).value=jor(jor(localStorage.getItem("zk_lan_nick"),S.prof.name),"");
((S_("lan")).classList).remove("hidden");
var N=lanNative();
try{if((jt(N) && jt(N.startDiscovery))){N.startDiscovery();}}catch(System.Exception e){}
clearInterval(lanPollT);
lanPollT=setInterval(lanPoll,1000);
lanPoll();
lanRender();
        }
        // [ze_lan.js]
        public static void lanClose()
        {
((S_("lan")).classList).add("hidden");
clearInterval(lanPollT);
lanPollT=null;
        }
        // [ze_lan.js]
        public static void lanPoll()
        {
var N=lanNative();
if((!jt(N) || !jt(N.discovered))){LAN.found=new List<object>{};lanRender();return;}
var L=new List<object>();
try{L=Json.Parse(jor(N.discovered(),"[]"));}catch(System.Exception e){}
LAN.found=(jt((L is System.Collections.IList)) ? jslice(L.WhereL((x)=>(jt(x) && typeof_(x.ip) == "string")),0,8) : new List<object>());
lanRender();
        }
        // [ze_lan.js]
        public static void lanRender()
        {
if(!jt(S_("lan"))){return;}
var host=LAN.role == "host";var cli=LAN.role == "client";var L=LAN.lobby;
var note=S_("lanHostNote");
var can=lanCanHost();
note.classList.toggle("hidden",can);
if(!jt(can)){note.textContent=(location.protocol == "https:" ? "Веб-версия не может быть хостом и не видит локальную сеть. Локальная игра работает в Android-приложении." : "Веб-версия не может быть хостом. Подключиться к телефону-хосту можно по коду или IP.");}
((S_("lanHost")).classList).toggle("dis",!jt(can));
((S_("lanIdle")).classList).toggle("hidden",jor(host,cli));
((S_("lanRoom")).classList).toggle("hidden",!((jt(host) || jt(cli))));
jeach(document.querySelectorAll("#lan [data-pref]"),(t)=>t.classList.toggle("on",t.dataset.pref == (jor(LAN.cfg.pref,"any"))));
((S_("lanCfg")).classList).toggle("hidden",!jt(host));
((S_("lanStart")).classList).toggle("hidden",!jt(host));
if(jt(host)){(S_("lanRoomCode")).textContent=jor(lanIpToCode(LAN.ip),"—");(S_("lanRoomIp")).textContent="IP: " + (jor(LAN.ip,"нет Wi-Fi")) + " · друзья вводят код или IP";(S_("lanMap")).value=LAN.cfg.map;(S_("lanTeam")).value=LAN.cfg.team;(S_("lanRank")).value=(jt(LAN.cfg.ranked) ? "1" : "0");var n=jlen(lanPeerList());((S_("lanStart")).classList).toggle("dis",jor(n < 2,LAN.inMatch));(S_("lanHint")).textContent=(jt(LAN.inMatch) ? "Идёт матч…" : (n < 2 ? "Ждём игроков…" : ""));}else {if(jt(cli)){(S_("lanRoomCode")).textContent=lanIpToCode(LAN.ip);(S_("lanRoomIp")).textContent="Хост: " + ((jt(L) ? L.host : "…")) + " · " + LAN.ip + ((jt(L) ? " · " + ((jt(L.cfg.ranked) ? "РЕЙТИНГ · " : "")) + ((L.cfg.team == "2v6" ? "2 на 6" : "1 на 4")) + (((L.cfg.map != "rot" && jt(MAPS[L.cfg.map])) ? " · " + MAPS[L.cfg.map].name : "")) : ""));(S_("lanHint")).textContent=((jt(L) && L.state == "play") ? "Идёт матч…" : "Ждём, когда хост начнёт");}}
lanFillSel();
var P=(jt(host) ? jor(jand(LAN.lobby,LAN.lobby.players),lanPeerList()) : (jt(L) ? L.players : new List<object>()));
var max=(jt(host) ? (LAN.cfg.team == "2v6" ? 8 : 5) : (jt(L) ? L.max : 0));
var pref=new O_pref{s="выживший",k="аниматроник",any="любая роль"};
(S_("lanPlayers")).innerHTML=string.Join("",P.SelectL((p)=>"<div class=\"pl\"><span>" + ((jt(p.host) ? "👑 " : "")) + esc(p.nick) + ((((jt(host) && p.id == 0) || ((jt(cli) && jt(L)) && p.id == L.you)) ? " (ты)" : "")) + "</span><span class=\"muted\">" + ((jt(p.@as) ? "<b style=\"color:" + ((p.@as == "k" ? "#ff9a9a" : "#bfe8ff")) + "\">" + ((p.@as == "k" ? "Аниматроник" : "Выживший")) + "</b> · " + esc(jor(p.chn,"")) + ((jt(p.why) ? " <span style=\"color:#ffd27a\">(" + esc(p.why) + ")</span>" : "")) + (((p.pref != "any" && p.pref != p.@as) ? " ✗" : "")) : jor(pref[p.pref],""))) + "</span></div>")) + (((jt(jlen(P)) && max > jlen(P)) ? "<div class=\"muted\">Свободно: " + (max - jlen(P)) + " (боты)</div>" : "")) + ((!jt(jlen(P)) ? "<div class=\"muted\">Создай комнату или войди в чужую</div>" : ""));
var F=S_("lanFound");
F.innerHTML=(jt(jlen(LAN.found)) ? string.Join("",LAN.found.SelectL((f,i)=>"<div class=\"pl\"><span>" + esc(jor(f.name,"Хост")) + " · " + (((int)(f.n))) + "/" + (((int)(f.max))) + ((f.state == "play" ? " · идёт матч" : "")) + "</span><button class=\"btn small\" data-fi=\"" + i + "\">Войти</button></div>")) : "<div class=\"muted\">" + ((jt(lanNative()) ? "Ищем комнаты в этой сети…" : "Поиск доступен в Android-приложении")) + "</div>");
jeach(F.querySelectorAll("[data-fi]"),(b)=>b.onclick=(_e)=>{var f=LAN.found[jnum(b.dataset.fi)];if(jt(f)){lanJoin(f.ip);}});
try{frDecor(P,host,L);}catch(System.Exception e){console.error(e);}
        }
        public static void __init_ze_lan_js()
        {
            try{(S_("speedBtn")).addEventListener("click",(e)=>{if((jt(G) && jt(G.lan))){G.timeScale=1;((S_("speedBtn")).classList).add("hidden");}},true);}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("resAgain")).addEventListener("click",(e)=>{if((jt(LAN.lastMatch) && (jt(LAN.role) || jt(LAN.lastMatch)))){LAN.lastMatch=false;e.stopImmediatePropagation();G=null;setMode("menu");lanOpen();}},true);}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("resMenu")).addEventListener("click",()=>{LAN.lastMatch=false;},true);}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var st=document.createElement("style");st.textContent="#lan{position:fixed;inset:0;z-index:60;background:rgba(5,3,8,.94);display:flex;align-items:center;justify-content:center;color:#ffe9c9}#lan.hidden{display:none}" + "#lan .lanBox{width:min(96vw,860px);max-height:94vh;overflow:auto;display:flex;gap:10px;padding:8px 10px;border:2px solid #56607a;border-radius:12px;background:#110c14;box-sizing:border-box}" + "#lan .col{flex:1;min-width:0;display:flex;flex-direction:column;gap:5px}#lan h3{margin:0;font-size:15px;color:#ffcf6a;letter-spacing:1px}" + "#lan input,#lan select{font-family:inherit;font-size:13px;padding:5px 7px;border-radius:8px;border:1px solid #56607a;background:#07060a;color:#ffe9c9;min-width:0}" + "#lan .row{display:flex;gap:5px;align-items:center;flex-wrap:wrap}#lan .row input{flex:1 1 90px}#lan .muted{font-size:11px;color:#9a8f9c;line-height:1.25}" + "#lan .pl{display:flex;justify-content:space-between;gap:6px;padding:3px 6px;border-radius:6px;background:#1c1520;font-size:12px;min-width:0}#lan .pl span{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}" + "#lan .code{font-size:20px;letter-spacing:3px;color:#fff;font-weight:bold}#lan .tg{padding:3px 8px;border-radius:7px;border:1px solid #56607a;font-size:12px;cursor:pointer}#lan .tg.on{background:#5a3a10;border-color:#ffcf6a;color:#fff}" + "#lan .note{font-size:12px;color:#ffd27a;border:1px dashed #8a6a2a;border-radius:8px;padding:5px 7px}" + "@media (max-height:340px){#lan .lanBox{gap:6px;padding:5px 6px}#lan h3{font-size:13px}#lan .code{font-size:16px}#lan .muted{font-size:10px}#lan .pl{font-size:11px;padding:2px 5px}#lan input,#lan select{font-size:12px;padding:3px 6px}#lan .btn.small{padding:3px 8px;font-size:12px}}";document.head.appendChild(st);var d=document.createElement("div");d.id="lan";d.className="hidden";d.innerHTML="<div class=\"lanBox\"><div class=\"col\"><div class=\"row\" style=\"justify-content:space-between\"><h3>ПО WI-FI</h3><button class=\"btn alt small\" id=\"lanClose\">Назад</button></div>" + "<div class=\"row\"><input id=\"lanNick\" maxlength=\"16\" placeholder=\"Ник (2–16)\"></div>" + "<div class=\"row\"><span class=\"muted\">Роль:</span><span class=\"tg\" data-pref=\"any\">Любая</span><span class=\"tg\" data-pref=\"s\">Выживший</span><span class=\"tg\" data-pref=\"k\">Аниматроник</span></div>" + "<div class=\"row\"><span class=\"muted\">Герой:</span><select id=\"lanSelS\" style=\"flex:1 1 0\"></select><select id=\"lanSelK\" style=\"flex:1 1 0\"></select></div>" + "<div id=\"lanHostNote\" class=\"note hidden\"></div>" + "<div id=\"lanIdle\"><div class=\"row\"><button class=\"btn small\" id=\"lanHost\">Создать комнату</button><span class=\"muted\">Твой телефон станет хостом</span></div>" + "<div class=\"row\" style=\"margin-top:4px\"><input id=\"lanCode\" maxlength=\"21\" placeholder=\"Код или IP хоста\"><button class=\"btn alt small\" id=\"lanJoin\">Войти</button></div>" + "<div class=\"muted\" style=\"margin-top:2px\">Комнаты рядом:</div><div id=\"lanFound\" class=\"col\"></div></div>" + "<div id=\"lanRoom\" class=\"hidden\"><div class=\"row\" style=\"justify-content:space-between\"><span>Код: <span class=\"code\" id=\"lanRoomCode\"></span></span><button class=\"btn alt small\" id=\"lanLeave\">Выйти</button></div>" + "<div class=\"muted\" id=\"lanRoomIp\"></div><div id=\"lanCfg\" class=\"row\"><select id=\"lanMap\"><option value=\"rot\">Карта: по очереди</option></select><select id=\"lanTeam\"><option value=\"1v4\">1 на 4</option><option value=\"2v6\">2 на 6</option></select><select id=\"lanRank\"><option value=\"0\">Обычный</option><option value=\"1\">Рейтинг</option></select></div>" + "<div class=\"row\"><button class=\"btn small\" id=\"lanStart\">Начать матч</button><span class=\"muted\" id=\"lanHint\"></span></div></div>" + "<div class=\"muted\" id=\"lanStat\"></div></div><div class=\"col\"><h3>ИГРОКИ</h3><div id=\"lanPlayers\" class=\"col\"></div><div class=\"muted\">Пустые места займут боты. Все телефоны должны быть в одной сети Wi-Fi; хост держит игру открытой.</div></div></div>";document.body.appendChild(d);var mb=document.createElement("button");mb.className="btn alt";mb.id="mLan";mb.textContent="По Wi-Fi";var pb=S_("mPlay");if(jt(pb)){var row=document.createElement("div");row.id="mPlayRow";row.style.cssText="display:flex;gap:5px;grid-column:1/-1;min-width:0";pb.parentNode.insertBefore(row,pb);row.appendChild(pb);row.appendChild(mb);pb.style.flex="2 1 0";pb.style.minWidth="0";mb.style.flex="1 1 0";mb.style.minWidth="0";}mb.addEventListener("click",()=>{AU.init();if(jt(AU.click)){AU.click();}lanOpen();});(S_("lanClose")).onclick=lanClose;(S_("lanHost")).onclick=(_e)=>lanHostOpen();(S_("lanJoin")).onclick=(_e)=>lanJoin((S_("lanCode")).value);(S_("lanLeave")).onclick=(_e)=>{if(LAN.role == "host"){lanHostClose();}else {lanLeaveClient();}};(S_("lanStart")).onclick=(_e)=>lanHostStart();jeach(d.querySelectorAll("[data-pref]"),(t)=>t.onclick=(_e)=>{LAN.cfg.pref=t.dataset.pref;localStorage.setItem("zk_lan_pref",LAN.cfg.pref);if(LAN.role == "client"){var c=lanMyChoice();lanSend(Obj_assign(new JO{{"k","pref"},{"pref",lanEffPref()},{"ref",!(!jt(roleRefuse()))}},c));}else {if(LAN.role == "host"){lanHostLobby();}}lanRender();});var ms=S_("lanMap");foreach(var id in new string[]{"pizza","park","winslow","anime","aqua"}){if(jt(MAPS[id])){var o=document.createElement("option");o.value=id;o.textContent="Карта: " + MAPS[id].name;ms.appendChild(o);}}ms.onchange=(_e)=>{LAN.cfg.map=ms.value;lanHostLobby();};(S_("lanRank")).onchange=(_e)=>{LAN.cfg.ranked=(S_("lanRank")).value == "1";lanHostLobby();};(S_("lanTeam")).onchange=(_e)=>{var v=(S_("lanTeam")).value;if((v == "1v4" && jlen(lanPeerList()) > 5)){toast("В комнате больше 5 игроков");(S_("lanTeam")).value="2v6";return;}LAN.cfg.team=v;lanHostLobby();};LAN.cfg.pref=jor(localStorage.getItem("zk_lan_pref"),"any");}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lanSelS")).onchange=(_e)=>{var v=lanOwnH((S_("lanSelS")).value);if(jt(v)){S.sel.h=v;save();}lanChoiceChanged();};}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lanSelK")).onchange=(_e)=>{var v=lanOwnK((S_("lanSelK")).value);if(jt(v)){S.sel.k=v;save();}lanChoiceChanged();};}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.__lanBack=()=>{if(!jt(((S_("lan")).classList).contains("hidden"))){lanClose();return;}return;};}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var o=window.__gameBack;window.__gameBack=()=>{if(jt(window.__lanBack())){return;}return;};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.ZK_LAN=new O_ZK_LAN{LAN=LAN,lanResolve=lanResolve,lanMyChoice=lanMyChoice,lanHostOpen=lanHostOpen,lanHostStart=lanHostStart,lanJoin=lanJoin,lanSnapshot=lanSnapshot,lanApply=lanApply,lanIpToCode=lanIpToCode,lanCodeToIp=lanCodeToIp,lanOpen=lanOpen,lanClose=lanClose,lanLeaveClient=lanLeaveClient,lanHostClose=lanHostClose};}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var st=document.createElement("style");st.textContent="#lan .pl{flex-wrap:wrap}#lan .pl>span.muted{white-space:normal;overflow:visible}";document.head.appendChild(st);}();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
