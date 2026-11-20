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
        // [zf_friends.js]
        public static string frMyId()
        {
var V=S.v39;
if(!jt((new JRegex(@"^[0-9a-f]{12}$","")).test(jor(V.fid,"")))){var a=new Uint8Array(6);try{crypto.getRandomValues(a);}catch(System.Exception e){for(int i=0;i < 6;i++){a[i]=((int)(random() * 256));}}V.fid=string.Join("",(new[]{/*SPREAD*/a}).SelectL((x)=>jstr(x).PadStart(2,"0")));save();}
return V.fid;
        }
        // [zf_friends.js]
        public static List<object> frList()
        {
var V=S.v39;
if(!jt((V.friends is System.Collections.IList))){V.friends=new List<object>{};}
V.friends=jslice(V.friends.WhereL((f)=>jand(f,(new JRegex(@"^[0-9a-f]{12}$","")).test(f.fid))),0,100);
return V.friends;
        }
        // [zf_friends.js]
        public static string frNick()
        {
return jor(jor(jor(LAN.nick,lanNickOk(localStorage.getItem("zk_lan_nick"))),lanNickOk(S.prof.name)),"Игрок");
        }
        // [zf_friends.js]
        public static O_FR FR=new O_FR{@out=new O_out{},online=new O_online{},q=new List<O_q_e>{},last=new O_last{}};
        // [zf_friends.js]
        public static float frIsFriend(float fid)
        {
return frList().Any((f)=>f.fid == fid);
        }
        // [zf_friends.js]
        public static void frAdd(float fid, float nick)
        {
if((!jt((new JRegex(@"^[0-9a-f]{12}$","")).test(fid)) || fid == frMyId())){return;}
var L=frList();
var f=L.Find1((x)=>x.fid == fid);
if(jt(f)){f.nick=jor(lanNickOk(nick),f.nick);}else {L.Add(new JO{{"fid",fid},{"nick",jor(lanNickOk(nick),"Игрок")},{"since",JDate.now()}});}
save();
        }
        // [zf_friends.js]
        public static void frRemove(float fid)
        {
S.v39.friends=frList().WhereL((f)=>f.fid != fid);
save();
frRenderPanel();
        }
        // [zf_friends.js]
        public static void frSendTo(float peerId, float o)
        {
if(LAN.role == "host"){lanTo(peerId,Obj_assign(new JO{{"k","fr"},{"from",0},{"fid",frMyId()},{"nick",frNick()}},o));}else {if(LAN.role == "client"){lanSend(Obj_assign(new JO{{"k","fr"},{"to",peerId}},o));}}
        }
        // [zf_friends.js]
        public static void frRequest(O_L_e p)
        {
if(((!jt(p) || !jt(p.fid)) || jt(frIsFriend(p.fid)))){return;}
(FR.@out)[p.fid]=JDate.now();
frSendTo(p.id,new JO{{"a","req"}});
toast("Запрос в друзья отправлен: " + p.nick);
lanRender();
        }
        // [zf_friends.js]
        public static void frHostRoute(Ch P, Ent m)
        {
if((!jt(P.fid) || !jt((new string[]{"req","yes","no"}).Contains(m.a)))){return;}
var now=JDate.now();
if(now - (jor(P.frT,0)) < 400){return;}
P.frT=now;
var d=new O_d{k="fr",a=m.a,from=P.id,fid=P.fid,nick=P.nick};
var to=((int)(m.to));
if(to == 0){frIncoming(d);return;}
var T=LAN.peers[to];
if((jt(T) && jt(T.hello))){lanTo(to,d);}
        }
        // [zf_friends.js]
        public static void frIncoming(O_d d)
        {
if((!jt(d) || !jt((new JRegex(@"^[0-9a-f]{12}$","")).test(jor(d.fid,""))))){return;}
if(d.a == "req"){if(jt(frIsFriend(d.fid))){frAdd(d.fid,d.nick);frSendTo(d.from,new JO{{"a","yes"}});return;}frAsk((jor(esc(d.nick),"Игрок")) + " хочет добавить тебя в друзья",()=>{frAdd(d.fid,d.nick);frSendTo(d.from,new JO{{"a","yes"}});toast(d.nick + " теперь в друзьях");lanRender();},()=>frSendTo(d.from,new JO{{"a","no"}}));return;}
if(!jt((FR.@out)[d.fid])){return;}
/*DELETE*/(FR.@out)[d.fid];
if(d.a == "yes"){frAdd(d.fid,d.nick);toast(d.nick + " принял запрос — теперь вы друзья");}else {toast(d.nick + " отклонил запрос в друзья");}
lanRender();
        }
        // [zf_friends.js]
        public static void frAsk(float html, float yes, float no)
        {
FR.q.Add(new O_q_e{html=html,yes=yes,no=no});
frShowQ();
        }
        // [zf_friends.js]
        public static void frShowQ()
        {
var e=S_("frPop");
if((!jt(e.classList.contains("hidden")) || !jt(jlen(FR.q)))){return;}
var it=jshift(FR.q);
(S_("frPopT")).innerHTML=it.html;
e.classList.remove("hidden");
void done(float f){e.classList.add("hidden");try{if(jt(f)){f();}}catch(System.Exception x){console.error(x);}setTimeout(frShowQ,200);}
(S_("frYes")).onclick=(_e)=>{AU.click();done(it.yes);};
(S_("frNo")).onclick=(_e)=>{AU.click();done(it.no);};
        }
        // [zf_friends.js]
        public static string frBtn(O_L_e p, float mine)
        {
if((jt(mine) || !jt(p.fid))){return "";}
if(jt(frIsFriend(p.fid))){return "<span class=\"muted\">друг</span>";}
if(jt((FR.@out)[p.fid])){return "<span class=\"muted\">запрос…</span>";}
return "<button class=\"btn alt small\" data-frq=\"" + p.id + "\">В друзья</button>";
        }
        // [zf_friends.js]
        public static void frDecor(float P, float host, Game L)
        {
var rows=document.querySelectorAll("#lanPlayers .pl");
jeach(P,(p,i)=>{var r=rows[i];if(!jt(r)){return;}var mine=jor((jt(host) && p.id == 0),((!jt(host) && jt(L)) && p.id == L.you));var s=document.createElement("span");s.innerHTML=frBtn(p,mine);r.appendChild(s);});
jeach(document.querySelectorAll("#lanPlayers [data-frq]"),(b)=>b.onclick=(_e)=>{AU.click();frRequest(P.Find1((p)=>p.id == jnum(b.dataset.frq)));});
        }
        // [zf_friends.js] patch 6
        public static float endRound__6()
        {
var lan=jand(G,G.lan);
var r=endRound__5();
if(jt(lan)){jeach(new float[]{400,1500,3500},(t)=>setTimeout(frResults,t));}
return r;
        }
        // [zf_friends.js]
        public static void frResults()
        {
var box=S_("resList");
if((!jt(box) || !jt(LAN.role))){return;}
var host=LAN.role == "host";var L=LAN.lobby;
var P=(jt(host) ? lanPeerList() : (jt(L) ? L.players : new List<object>()));
var others=P.WhereL((p)=>jand(!(((jt(host) && p.id == 0) || ((!jt(host) && jt(L)) && p.id == L.you))),p.fid));
if(!jt(jlen(others))){return;}
var d=S_("frRes");
if(!jt(d)){d=el("div","");d.id="frRes";box.appendChild(d);}
d.innerHTML="<div class=\"muted\" style=\"margin-top:4px\">Игроки матча:</div>" + string.Join("",others.SelectL((p)=>"<div class=\"pl\" style=\"display:flex;gap:6px;align-items:center\"><span>" + esc(p.nick) + "</span>" + frBtn(p,false) + "</div>"));
jeach(d.querySelectorAll("[data-frq]"),(b)=>b.onclick=(_e)=>{frRequest(others.Find1((p)=>p.id == jnum(b.dataset.frq)));frResults();});
        }
        // [zf_friends.js]
        public static void frOpen()
        {
var l=S_("lan");
FR.lanWas=(jt(l) && !jt(l.classList.contains("hidden")));
if(jt(FR.lanWas)){l.classList.add("hidden");}
((S_("frPanel")).classList).remove("hidden");
frRenderPanel();
        }
        // [zf_friends.js]
        public static void frClosePanel()
        {
((S_("frPanel")).classList).add("hidden");
if(jt(FR.lanWas)){FR.lanWas=false;((S_("lan")).classList).remove("hidden");lanRender();}
        }
        // [zf_friends.js]
        public static void frRenderPanel()
        {
var g=S_("frListBox");
if((!jt(g) || jt(((S_("frPanel")).classList).contains("hidden")))){return;}
var N=lanNative();
var L=frList();
var host=LAN.role == "host";
(S_("frMe")).textContent="Твой ник: " + frNick() + " · ID " + frMyId().ToUpper();
g.innerHTML=(!jt(jlen(L)) ? "<div class=\"muted\">Друзей пока нет. Добавляй игроков в комнате или после матча.</div>" : string.Join("",L.SelectL((f)=>{var on=FR.online[f.fid];return;})) + ((jt(N) ? "" : "<div class=\"muted\">Статус «в сети» и приглашения работают в Android-приложении.</div>")) + (((jt(N) && !jt(host)) ? "<div class=\"muted\">Создай комнату, чтобы приглашать друзей.</div>" : "")));
jeach(g.querySelectorAll("[data-del]"),(b)=>b.onclick=(_e)=>{var f=L.Find1((x)=>x.fid == b.dataset.del);confirmBox("Удалить " + ((jt(f) ? f.nick : "друга")) + " из друзей?",()=>frRemove(b.dataset.del));});
jeach(g.querySelectorAll("[data-inv]"),(b)=>b.onclick=(_e)=>frInvite(b.dataset.inv));
        }
        // [zf_friends.js]
        public static void frInvite(float fid)
        {
var on=FR.online[fid];var N=lanNative();
if(((!jt(on) || !jt(N)) || LAN.role != "host")){return;}
var ok=N.sendUdp(on.ip,Json.Write(new JO{{"t","inv"},{"fid",frMyId()},{"nick",frNick()}}));
toast((jt(ok) ? "Приглашение отправлено" : "Не удалось отправить приглашение"));
        }
        // [zf_friends.js]
        public static void frPoll()
        {
var N=lanNative();
if((!jt(N) || !jt(N.presence))){return;}
try{N.startPresence(Json.Write(new JO{{"fid",frMyId()},{"nick",frNick()}}));N.startDiscovery();}catch(System.Exception e){}
var P=new List<object>();
try{P=Json.Parse(jor(N.presence(),"[]"));}catch(System.Exception e){}
FR.online=new O_online{};
foreach(var p in P){if(((jt(p) && jt((new JRegex(@"^[0-9a-f]{12}$","")).test(p.fid))) && jt(frIsFriend(p.fid)))){FR.online[p.fid]=p;var f=frList().Find1((x)=>x.fid == p.fid);if(((jt(f) && jt(lanNickOk(p.nick))) && f.nick != p.nick)){f.nick=p.nick;save();}}}
var B=new List<object>();
try{B=Json.Parse(jor(N.inbox(),"[]"));}catch(System.Exception e){}
foreach(var m in B){if(((!jt(m) || !jt(frIsFriend(m.fid))) || typeof_(m.ip) != "string")){continue;}var nick=esc(jor(lanNickOk(m.nick),"Друг"));if(m.t == "inv"){if((jt(LAN.inMatch) || jt(LAN.role))){continue;}var ip=m.ip;frAsk(nick + " зовёт тебя в свою комнату",()=>{N.sendUdp(ip,Json.Write(new JO{{"t","invr"},{"a","yes"},{"fid",frMyId()},{"nick",frNick()}}));if((mode != "menu" && !((jt(G) && jt(G.over))))){setMode("menu");}lanOpen();lanJoin(ip);},()=>N.sendUdp(ip,Json.Write(new JO{{"t","invr"},{"a","no"},{"fid",frMyId()},{"nick",frNick()}})));}else {if(m.t == "invr"){toast(nick + ((m.a == "yes" ? " принял приглашение" : " отклонил приглашение")));}}}
frRenderPanel();
        }
        public static void __init_zf_friends_js()
        {
            try{/*CALL*/()=>{var d=document.createElement("div");d.id="frPop";d.className="popup hidden";d.style.cssText="position:absolute;left:50%;top:12%;transform:translateX(-50%);z-index:70;background:#1a0f16;border:1px solid #8a3a4a;border-radius:12px;padding:10px 14px;color:#ffe;text-align:center;max-width:86%;box-shadow:0 6px 24px #000";d.innerHTML="<div id=\"frPopT\" style=\"margin-bottom:8px;font-size:14px\"></div><button class=\"btn small\" id=\"frYes\">Принять</button> <button class=\"btn alt small\" id=\"frNo\">Отклонить</button>";document.body.appendChild(d);var p=document.createElement("div");p.id="frPanel";p.className="hidden";p.style.cssText="position:absolute;inset:0;z-index:45;background:#070308;display:flex;align-items:center;justify-content:center";p.innerHTML="<div style=\"max-width:520px;width:92%;max-height:92%;overflow:auto;background:#140b12;border:1px solid #6a2a36;border-radius:12px;padding:10px 14px;color:#ffe\"><div style=\"display:flex;justify-content:space-between;align-items:center\"><h3 style=\"margin:0;color:#ffcf4a\">ДРУЗЬЯ</h3><button class=\"btn alt small\" id=\"frClose\">Назад</button></div><div class=\"muted\" id=\"frMe\"></div><div id=\"frListBox\" class=\"col\" style=\"margin-top:6px\"></div></div>";document.body.appendChild(p);(S_("frClose")).onclick=(_e)=>{AU.click();frClosePanel();};var b=el("button","btn alt small","Друзья");b.id="lanFriends";var c=S_("lanClose");if(jt(c)){c.parentElement.insertBefore(b,c);}b.onclick=(_e)=>{AU.click();frOpen();};frMyId();setInterval(frPoll,1500);setTimeout(frPoll,300);}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var o=window.__gameBack;window.__gameBack=()=>{if(!jt(((S_("frPanel")).classList).contains("hidden"))){frClosePanel();return;}return;};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.ZK_FR=new O_ZK_FR{FR=FR,frMyId=frMyId,frList=frList,frAdd=frAdd,frRemove=frRemove,frRequest=frRequest,frInvite=frInvite,frPoll=frPoll,frOpen=frOpen};}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
