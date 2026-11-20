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
        // [j_ui.js]
        public static string mode="menu";
        // [j_ui.js]
        public static string prevMode="menu";
        // [j_ui.js]
        public static string collSide="h";
        // [j_ui.js]
        public static string collSel=null;
        // [j_ui.js]
        public static float revealT=0;
        // [j_ui.js]
        public static string revealRole=null;
        // [j_ui.js]
        public static bool revealDone=false;
        // [j_ui.js]
        public static float lastTs=0;
        // [j_ui.js]
        public static float acc=0;
        // [j_ui.js]
        public static float STEP=1 / 60f;
        // [j_ui.js]
        public static List<string> SCREENS=new List<string>{"menu","lobby","coll","stats","settings","about","story","reveal","results","pause","confirm","profile","shop","pass","ach","hallo"};
        // [j_ui.js]
        public static void show(string id)
        {
jeach(SCREENS,(s)=>((S_(s)).classList).toggle("hidden",s != id));
((S_("hud")).classList).add("hidden");
        }
        // [j_ui.js]
        public static void setMode__0(float m)
        {
mode=m;
if(m == "game"){jeach(SCREENS,(s)=>((S_(s)).classList).add("hidden"));((S_("hud")).classList).remove("hidden");}else {show(m);}
updCoins();
if(m == "menu"){renderMenuV3();}
        }
        // [j_ui.js]
        public static void updCoins__0()
        {
jeach(document.querySelectorAll(".cval"),(e)=>e.textContent=S.coins);
updPumps();
        }
        // [j_ui.js]
        public static void fade(float cb)
        {
var f=S_("fade");
f.style.opacity=1;
setTimeout(()=>{cb();f.style.opacity=0;},330);
        }
        // [j_ui.js]
        public static Dictionary<string,O_BTN_ROLE_e> BTN_ROLE=new Dictionary<string,O_BTN_ROLE_e>{{"s",new O_BTN_ROLE_e{b1=new List<string>{"act","hand","Действие"},b2=new List<string>{"run","run","Бег"},b3=new List<string>{"abl","star","Умение"},b4=new List<string>{"item","box","Предмет"},b5=new List<string>{"none","star",""},b6=new List<string>{"none","star",""}}},{"k",new O_BTN_ROLE_e{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","eye","Сила"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","eye2","Сила 2"},b6=new List<string>{"pow3","order","Приказ"}}}};
        // [j_ui.js]
        public static Dictionary<string,object> BTN_NAME=new Dictionary<string,object>{};
        // [j_ui.js]
        public static void setupButtons__0(float role)
        {
BTN_NAME=new O_BTN_NAME{};
var ch0=((jt(G) && jt(G.you)) ? G.you.ch : null);
var m=(((role == "s" && jt(ch0)) && ch0.id == "musashi") ? BTN_ROLE.s4 : (((role == "s" && jt(ch0)) && jt(ch0.abil2)) ? BTN_ROLE.s3 : BTN_ROLE[role]));
foreach(var id in new string[]{"b1","b2","b3","b4","b5","b6"}){var el=S_(id);var (name,ic,label)=m[id];BTN_NAME[id]=name;el.querySelector("svg").outerHTML=SVG[ic];el.querySelector("span").textContent=label;el.dataset.def=label;}
var ch=((jt(G) && jt(G.you)) ? G.you.ch : null);
((S_("b5")).classList).toggle("hidden",!((((role == "k" && jt(ch)) && jt(ch.pow2)) || ((role == "s" && jt(ch)) && jt(ch.abil2)))));
((S_("b6")).classList).toggle("hidden",!((((role == "k" && jt(ch)) && jt(ch.pow3)) || ((role == "s" && jt(ch)) && jt(ch.abil3)))));
((S_("b4")).classList).toggle("hidden",!(!(((role == "s" && jt(ch)) && jt(ch.noItems)))));
        }
        // [j_ui.js]
        public static void updateButtons__0()
        {
if(!jt(G)){return;}
var Y=G.you;
void set(string id,string label,float cd,float off,float hot,float count){var el=S_(id);var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));var cn=el.querySelector(".cn");if(jt(cn)){if(jt(count)){cn.classList.remove("hidden");cn.textContent=count;}else {cn.classList.add("hidden");}}}
if(G.role == 's'){var c=Y.ctx;var l1=(jt(c) ? c.label : "Действие");if(Y.state == "hidden"){l1="Выйти";}if(Y.state == "carried"){l1="Вырваться!";}if(jt(Y.act)){l1=(Y.act.type == "brace" ? "Держу дверь!" : (Y.act.type == "doorpress" ? "Держи…" : "Держи…"));}set("b1",l1,0,((!jt(c) && Y.state == "normal") && !jt(Y.act)),(!(!jt(c)) || Y.state == "carried"));set("b2",(jt(Y.exhausted) ? "Устал" : "Бег"),(jt(Y.exhausted) ? 1 - (float)Y.stamina / 0.4f : 0),Y.exhausted,IN.btn.run);var chn=Y.chan;set("b3",((jt(chn) && chn.type == "cross") ? "Ставлю…" : (jt(Y.dash) ? "Рывок!" : Y.ch.abil.name)),(float)Y.abCd / Y.ch.abil.cd,(Y.abCd > 0 || !(!jt(chn))),((Y.abCd <= 0 && Y.state == "normal") && !jt(chn)));if(jt(Y.ch.abil2)){set("b5",((jt(chn) && chn.type == "pray") ? "Молюсь…" : Y.ch.abil2.name),((float)(jor(Y.abCd2,0))) / Y.ch.abil2.cd,((jor(Y.abCd2,0)) > 0 || !(!jt(chn))),((!(Y.abCd2 > 0) && Y.state == "normal") && !jt(chn)));set("b6",((jt(chn) && chn.type == "mpray") ? "Молюсь…" : (Y.holy > 0 ? "Сила " + Mathf.Ceil(Y.holy) + " с" : Y.ch.abil3.name)),((float)(jor(Y.abCd3,0))) / Y.ch.abil3.cd,((jor(Y.abCd3,0)) > 0 || !(!jt(chn))),((!(Y.abCd3 > 0) && Y.state == "normal") && !jt(chn)));}set("b4",(jt(Y.item) ? ITEMS[Y.item.type].name : "Пусто"),0,!jt(Y.item),false,(jt(Y.item) ? Y.item.uses : 0));}else {var c=Y.ctx;set("b1","Удар",(float)Y.atkCd / 1.6f,jor(Y.atkCd > 0,Y.carry),false);set("b2","Рывок",(float)Y.lungeCd / 3.5f,jor(Y.lungeCd > 0,Y.carry),false);set("b3",Y.ch.pow.name,(float)Y.powCd / Y.ch.pow.cd,Y.powCd > 0,Y.powCd <= 0);set("b4",(jt(c) ? c.label : "Действие"),0,(!jt(c) || c.type == "none"),(!(!jt(c)) && c.type != "none"));if(jt(Y.ch.pow2)){var L2=pow2Label(Y);set("b5",L2.label,(float)Y.powCd2 / Y.ch.pow2.cd,L2.off,L2.hot);}if(jt(Y.ch.pow3)){set("b6","Приказ: " + ORDER_NAME[jor(G.cdOrder,"follow")],0,false,false);}}
        }
        // [j_ui.js]
        public static El joy=S_("joy");
        // [j_ui.js]
        public static El joyk=S_("joyk");
        // [j_ui.js]
        public static El jz=S_("joyzone");
        // [j_ui.js]
        public static object joyId=null;
        // [j_ui.js]
        public static float joyX=0;
        // [j_ui.js]
        public static float joyY=0;
        // [j_ui.js]
        public static void joyHome()
        {
joy.style.left=70 + (jand(window.screen,0)) + "px";
joy.style.top=H - 80 + "px";
joyk.style.transform="translate(0,0)";
        }
        // [j_ui.js]
        public static void joyEnd(Ent e)
        {
if(e.pointerId != joyId){return;}
joyId=null;
IN.mx=IN.my=0;
IN.joy=false;
joy.classList.remove("on");
joyHome();
        }
        // [j_ui.js]
        public static void inputReset()
        {
joyId=null;
IN.mx=IN.my=0;
IN.joy=false;
IN.btn=new O_btn{};
IN.keys=new O_keys{};
joy.classList.remove("on");
joyHome();
foreach(var id in new string[]{"b1","b2","b3","b4","b5","b6"}){var el=S_(id);if(jt(el)){el.classList.remove("down");}}
        }
        // [j_ui.js]
        public static Dictionary<string,O_KEYMAP_e> KEYMAP=new Dictionary<string,O_KEYMAP_e>{{"s",new O_KEYMAP_e{ShiftLeft="run",ShiftRight="run",KeyE="act",KeyQ="abl",KeyR="abl2",KeyT="abl3",Space="item",KeyF="item",Enter="act"}},{"k",new O_KEYMAP_e{Space="atk",KeyJ="atk",ShiftLeft="lunge",ShiftRight="lunge",KeyQ="pow",KeyE="act",KeyF="act",Enter="act",KeyR="pow2",KeyT="pow3"}}};
        // [j_ui.js]
        public static float scrollableAncestor(El el)
        {
while((jt(el) && el != document.body)){if(el.nodeType == 1){var cs=getComputedStyle(el);if(((jt((new JRegex(@"(auto|scroll)","")).test(cs.overflowY)) && el.scrollHeight > el.clientHeight + 1) || (jt((new JRegex(@"(auto|scroll)","")).test(cs.overflowX)) && el.scrollWidth > el.clientWidth + 1))){return el;}}el=el.parentNode;}
return null;
        }
        // [j_ui.js]
        public static void goMenu()
        {
G=null;
AU.applyVol();
if(jt(MG)){closeMinigame("cancel");}
AU.setDrone(0.45f,0);
fade(()=>setMode("menu"));
        }
        // [j_ui.js]
        public static string mapName(string id)
        {
return (jor(MAPS[id],MAPS.pizza)).name;
        }
        // [j_ui.js]
        public static O_lastOpt lastOpt=new O_lastOpt{};
        // [j_ui.js]
        public static void startNight__0(float forced, Game opt)
        {
AU.init();
opt=jor(opt,new JO{});
if((!jt(opt.ev) && S.rank.mode == "ranked")){opt.ranked=true;}
if((!jt(opt.ev) && opt.duo == null)){opt.duo=(jor(window.__forceTeam,S.set.team)) == "2v6";}
lastOpt=opt;
var role=(jt(opt.ev) ? "s" : jor(jor(forced,window.__forceRole),(random() < 0.5f ? "s" : "k")));
S.roles.Add(role);
S.roles=jslice(S.roles,-20);
var mp=pickMap(opt.ev);
S.lastMap=mp;
save();
loadMap(mp,jor(eventActive(),!(!jt(opt.ev))));
newRound(role,opt);
setupButtons(role);
revealRole=role;
revealT=0;
revealDone=false;
(S_("revRole")).textContent="";
(S_("revRole")).className="";
((S_("revInfo")).classList).remove("on");
((S_("revTap")).style).opacity=0;
(S_("revPre")).textContent=((jt(opt.ev) ? "🎃 Ночь Хэллоуина · Парк" : ((jt(G.ranked) ? "Рейтинг · " : "")) + ((jt(G.duo) ? "2 на 6 · " : "")) + "Карта «" + mapName(mp) + "»")) + " · твоя роль:";
setMode("reveal");
        }
        // [j_ui.js]
        public static float revTick=0;
        // [j_ui.js]
        public static void updateReveal(float dt)
        {
revealT+=dt;
var el=S_("revRole");
if(revealT < 2.6f){var sp=Mathf.Max(0.06f,0.06f + Mathf.Pow((float)revealT / 2.6f,3) * 0.4f);revTick-=dt;if(revTick <= 0){revTick=sp;var cur=(jt(el.classList.contains("s")) ? "k" : "s");el.className=cur;el.textContent=(cur == "s" ? "ВЫЖИВШИЙ" : "АНИМАТРОНИК");AU.tick();AU.tone((cur == "s" ? 600 : 300),0.05f,"square",0.05f);}}else {if(!jt(revealDone)){revealDone=true;el.className=revealRole;el.textContent=(revealRole == "s" ? (jt(FEM[G.you.ch.id]) ? "ВЫЖИВШАЯ" : "ВЫЖИВШИЙ") : "АНИМАТРОНИК");AU.stinger();var f=S_("revFlash");f.style.transition="none";f.style.opacity=0.9f;requestAnimationFrame(()=>{f.style.transition="opacity .8s";f.style.opacity=0;});var ch=G.you.ch;var KN=string.Join(" и ",(G.killers.WhereL((k)=>k.half != "cat")).SelectL((k)=>k.ch.name));var partner=((jt(G.duo) && revealRole == "k") ? KMAP[G.partnerId] : null);portrait(S_("revCv"),revealRole,ch.id,new JO{{"jaw",0.3f}});var goal=(jt(G.ev) ? "Цель: собери как можно больше <b style=\"color:#ffa030\">тыкв</b> до рассвета (2:30) и не попадись <b style=\"color:#e8e4d8\">Джейсону</b>. Он медленный, но появляется за спиной, когда на него не смотрят." : (revealRole == "s" ? "Цель: почини <b>" + G.gensNeed + " из " + jlen(G.gens) + "</b> генераторов, открой ворота и сбеги до рассвета" + ((jt(G.duo) ? " (вас шестеро)" : "")) + ". Против тебя: <b style=\"color:#f66\">" + KN + "</b>." : (jt(G.duo) ? "Цель: вместе с напарником <b style=\"color:#f66\">" + ((jt(partner) ? partner.name : "")) + "</b> (бот) поймай <b>4 из 6 выживших</b>. Отнеси упавших на <b>сцену</b>." : "Цель: поймай всех <b>4 выживших</b>, пока они не починили генераторы. Отнеси упавших на <b>сцену</b>.")));var ab=(revealRole == "s" ? ch.abil : ch.pow);var ab2=(((revealRole == "k" && jt(ch.pow2)) && ch.id != "catdog") ? ch.pow2 : null);var ab3=(((revealRole == "k" && jt(ch.pow3)) && ch.id != "catdog") ? ch.pow3 : null);(S_("revText")).innerHTML="<div class=\"nm\">" + ((revealRole == "s" ? FULLNAME(ch) : ch.name)) + " <span style=\"font-size:13px;color:#e89\">" + ch.title + "</span></div><div>" + goal + "</div><div style=\"margin-top:4px\"><b style=\"color:#ffcf6a\">" + ab.name + ":</b> " + ab.desc + "</div>" + ((jt(ab2) ? "<div style=\"margin-top:2px\"><b style=\"color:#ffcf6a\">" + ab2.name + ":</b> " + ab2.desc + "</div>" : "")) + ((jt(ab3) ? "<div style=\"margin-top:2px\"><b style=\"color:#ffcf6a\">" + ab3.name + ":</b> " + ab3.desc + "</div>" : "")) + (((revealRole == "k" && ch.id == "ryuk") ? "<div style=\"margin-top:3px;font-size:10px;color:#b8a070\">Фан-трибьют. " + RYUK_CREDIT + " Рисунок оригинальный.</div>" : "")) + (((revealRole == "s" && ch.id == "musashi") ? "<div style=\"margin-top:2px;font-size:11.5px\"><b style=\"color:#ffcf6a\">" + ch.abil2.name + "</b>: дуга перед собой — оглушение 1 с и замедление. <b style=\"color:#ffcf6a\">" + ch.abil3.name + "</b>: 8 с — лечит только себя. <b style=\"color:#ff9a8a\">Не чинит генераторы, без фонаря и предметов</b> — охраняй тех, кто чинит.</div><div style=\"margin-top:3px;font-size:10px;color:#b8a070\">" + VAGABOND_CREDIT + "</div>" : ((revealRole == "s" && jt(ch.abil2)) ? "<div style=\"margin-top:2px;font-size:11.5px\"><b style=\"color:#ffcf6a\">" + ch.abil2.name + "</b> (кнопка над «Предметом»): 8 с молитвы — лечит всех. <b style=\"color:#9fd8ff\">" + ch.abil3.name + "</b>: +35% скорости на 6 с.</div>" : ""))) + (((ch.id == "catdog" && revealRole == "k") ? "<div style=\"margin-top:2px;font-size:11.5px\">" + ch.pas + " Кнопки «Сменить» и «Приказ».</div>" : "")) + ((jt(ch.fnafRef) ? "<div style=\"margin-top:4px;font-size:10px;color:#b8a070\">Freddy Fazbear’s Pizza — отсылка к Five Nights at Freddy’s © Scott Cawthon. Grimy — оригинальный персонаж автора игры.</div>" : "")) + ((jt(ch.fnaf) ? "<div style=\"margin-top:4px;font-size:10px;color:#b8a070\">Персонаж Five Nights at Freddy’s © Scott Cawthon. Неофициальный фан-трибьют.</div>" : "")) + (((jt(ch.fanJ) || jt(G.ev)) ? "<div style=\"margin-top:4px;font-size:10px;color:#b8a070\">Джейсон Вурхиз — персонаж фильмов Friday the 13th; все права принадлежат их правообладателям.</div>" : ""));((S_("revInfo")).classList).add("on");((S_("revTap")).style).opacity=1;(S_("revPre")).textContent="Твоя роль в эту ночь:";}}
if((jt(revealDone) && revealT > 9)){beginGame();}
        }
        // [j_ui.js]
        public static void beginGame__0()
        {
if(mode != "reveal"){return;}
fade(()=>{if(((!jt(G) || jt(G.over)) || mode != "reveal")){return;}setMode("game");joyHome();IN.btn=new O_btn{};IN.pressed=new O_pressed{};toast(((G.role == 'k' && G.you.ch.id == "catdog") ? "Ты — пёс (глухой). «Сменить» — стать кошкой, «Приказ» — команда второй половине" : (jt(G.ev) ? "Собирай тыквы (оранжевые значки по краям экрана)!" : ((G.role == 's' && jt(G.you.ch.noRepair)) ? "Ты не чинишь генераторы и ходишь без фонаря: держись рядом с теми, кто чинит, и встречай аниматроника «Рывком»" : (G.role == 's' ? "Найди генераторы (жёлтые значки). Двери можно держать: зажми «Действие» у закрытой двери" : "Ищи выживших: следы, шум и свет фонариков")))),2800);});
        }
        // [j_ui.js]
        public static void pauseGame__0()
        {
if(mode != "game"){return;}
mode="pause";
((S_("pause")).classList).remove("hidden");
        }
        // [j_ui.js]
        public static void resumeGame()
        {
((S_("pause")).classList).add("hidden");
mode="game";
lastTs=0;
        }
        // [j_ui.js]
        public static void forceEnd__0()
        {
if((!jt(G) || jt(G.over))){return;}
G.surrender=true;
foreach(var s in G.surv){if((s.state != "dead" && s.state != "escaped")){if(G.role == 's'){if(jt(s.hide)){s.hide.occ=null;s.hide=null;}s.state="dead";s.fate="time";}else {s.state="escaped";s.fate="esc";}}}
G.over=true;
endRound();
        }
        // [j_ui.js]
        public static void confirmBox(string text, float yes)
        {
(S_("cfText")).textContent=text;
((S_("confirm")).classList).remove("hidden");
(S_("cfYes")).onclick=(_e)=>{((S_("confirm")).classList).add("hidden");yes();};
(S_("cfNo")).onclick=(_e)=>((S_("confirm")).classList).add("hidden");
        }
        // [j_ui.js]
        public static void endRound__0()
        {
if(jt(MG)){closeMinigame("cancel");}
var role=G.role;var st=G.stats;var D=G.diff;
var esc=jlen(G.surv.WhereL((s)=>s.state == "escaped"));var dead=jlen(G.surv.WhereL((s)=>s.state == "dead"));
var NS=jlen(G.surv);var WD=(NS >= 6 ? 4 : 3);var DD=(NS >= 6 ? 3 : 2);var TE=(NS >= 6 ? 3 : 2);
var KN=string.Join(" и ",(G.killers.WhereL((k)=>k.half != "cat")).SelectL((k)=>k.ch.name));
string title=null;string col=null;string sub=null;float coins=0;var win=false;
if(role == "s"){var you=G.you;if(you.state == "escaped"){title="ТЫ ВЫЖИЛ" + ((jt(FEM[you.ch.id]) ? "А" : "")) + "!";col="#7fff9a";win=true;coins+=60;}else {if(esc >= TE){title="КОМАНДА СПАСЛАСЬ";col="#ffd45a";coins+=25;}else {title="ПОЙМАН" + ((jt(FEM[you.ch.id]) ? "А" : ""));col="#ff4a5a";}}sub=((jt(FEM[you.ch.id]) ? "Выжившая " : "Выживший ")) + you.ch.name + " против " + KN + " · сбежало " + esc + " из " + NS + ((jt(G.duo) ? " · режим «2 на 6»" : ""));coins+=G.mgCount.wires * 6 + G.mgCount.arcade * 8 + (jor(G.mgCount.mbox,0)) * 6 + st.gens * 10 + st.rescues * 25 + st.revives * 15 + st.stuns * 10 + esc * 5;if(jt(G.ev)){coins=jround(coins * 0.5f) + G.pk * 2;if(you.state == "escaped"){title="ДОЖИЛ" + ((jt(FEM[you.ch.id]) ? "А" : "")) + " ДО РАССВЕТА!";col="#ffb050";}sub="Ночь Хэллоуина · тыкв собрано: " + G.pk + " · против " + KN;}}else {if(dead >= WD){title=(jt(G.duo) ? "ПОБЕДА АНИМАТРОНИКОВ" : "ПОБЕДА АНИМАТРОНИКА");col="#ff4a5a";win=true;coins+=50;}else {if(dead == DD){title="НИЧЬЯ";col="#ffd45a";coins+=20;}else {title="ОНИ СБЕЖАЛИ";col="#9fb0ff";}}sub=((jt(G.duo) ? "Аниматроники " + KN : "Аниматроник " + G.you.ch.name)) + " · поймано " + dead + " из " + NS + ((jt(G.duo) ? " · режим «2 на 6»" : ""));coins+=st.hits * 5 + st.downs * 12 + st.elims * 20;}
if(jt(G.surrender)){coins=Mathf.Floor(coins * 0.3f);}
coins=Mathf.Max(3,jround((Mathf.Max(5,jround(coins * D.coin)) + (jor(st.trapCoins,0))) * 0.5f));
S.coins+=coins;
S.stats.coinsTotal+=coins;
S.stats.rounds++;
if(role == "s"){S.stats.surv++;if((G.you.state == "escaped" && !jt(G.ev))){S.stats.esc++;}S.stats.gens+=st.gens;S.stats.rescues+=st.rescues + st.revives;S.stats.stuns+=st.stuns;S.stats.hidden+=st.hides;if(((((G.you.state == "escaped" && !jt(G.ev)) && st.gens == 0) && G.mgCount.wires + G.mgCount.arcade + (jor(G.mgCount.mbox,0)) == 0) && !jt(G.surrender))){S.stats.nogenEsc++;}S.stats.braceT+=st.braceT;S.stats.braceBest=Mathf.Max(S.stats.braceBest,st.braceT);S.stats.notesRound=Mathf.Max(S.stats.notesRound,G.notesFound);}else {S.stats.kill++;if(jt(win)){S.stats.kwins++;}S.stats.downs+=st.downs;S.stats.elims+=st.elims;S.stats.hits+=st.hits;if((((dead == 4 && !jt(G.duo)) && G.t <= 120) && !jt(G.surrender))){S.stats.blitz++;}}
if(jt(G.duo)){S.stats.duoRounds++;}
S.stats.trapsCleared+=jor(st.traps,0);
S.stats.tentEsc+=jor(st.tentEsc,0);
S.stats.portals+=jor(st.portals,0);
if(G.map == "park"){S.stats.parkRounds++;}
if(G.map == "anime"){S.stats.animeRounds=(jor(S.stats.animeRounds,0)) + 1;}
float pk=0;
if(jt(G.ev)){pk=G.pk + ((G.you.state == "escaped" ? 5 : 0));S.pumpkins+=pk;S.stats.pumpTotal+=G.pk;S.stats.pumpBest=Mathf.Max(S.stats.pumpBest,G.pk);S.stats.evRounds++;if((G.you.state == "escaped" && !jt(G.surrender))){S.stats.evSurv++;}}
var PR=progressRound(new JO{{"win",win},{"esc",esc},{"dead",dead},{"coins",coins},{"WD",WD},{"DD",DD},{"TE",TE}});
save();
G.result=new O_result{title=title,coins=coins,win=win};
(S_("resTitle")).textContent=title;
((S_("resTitle")).style).color=col;
((S_("resTitle")).style).textShadow="0 0 18px " + col;
(S_("resSub")).textContent=sub;
var fates=S_("resFates");
fates.innerHTML="";
fates.classList.toggle("six",NS >= 6);
foreach(var s in G.surv){var d=document.createElement("div");d.className="fate";var c=document.createElement("canvas");c.width=92;c.height=92;portrait(c,"s",s.ch.id,new JO{{"mood",(s.state == "escaped" ? "" : "scared")}});d.appendChild(c);var f=(s.state == "escaped" ? "<span style=\"color:#7fff9a\">сбежал" + ((jt(FEM[s.ch.id]) ? "а" : "")) + "</span>" : "<span style=\"color:#ff6a7a\">" + ((s.fate == "stage" ? "сцена" : (s.fate == "tent" ? "шатёр" : (s.fate == "time" ? "не успел" + ((jt(FEM[s.ch.id]) ? "а" : "")) : "пойман" + ((jt(FEM[s.ch.id]) ? "а" : "")))))) + "</span>");var tx=document.createElement("div");tx.innerHTML="<b>" + s.ch.name + ((s == G.you ? " (ты)" : "")) + "</b><br>" + f;d.appendChild(tx);fates.appendChild(d);}
var L=new List<object>();
if(role == "s"){L.Add("Мини-игры: «Провода» × " + G.mgCount.wires + ", «Автомат» × " + G.mgCount.arcade + ", «Шкатулка» × " + (jor(G.mgCount.mbox,0)) + " · генераторов запущено тобой: " + st.gens);L.Add("Спасено/поднято: " + (st.rescues + st.revives) + ((jt(st.rescues + st.revives) ? " <b style=\"color:#7fe0ff\">(+" + (st.rescues * 30 + st.revives * 20) + " опыта, +" + (st.rescues * 25 + st.revives * 15) + " монет за помощь)</b>" : "")) + " · ослеплений: " + st.stuns + " · пряток: " + st.hides + ((jt(G.notesFound) ? " · записок найдено: " + G.notesFound : "")) + ((jt(st.traps) ? " · ловушек убрано: " + st.traps + ((jt(st.trapCoins) ? " (+" + st.trapCoins + " монет)" : "")) : "")));}else {L.Add("Ударов: " + st.hits + " · уронено: " + st.downs + " · поймано: " + st.elims);L.Add("Генераторов запущено выжившими: " + Mathf.Min(G.gensDone,G.gensNeed) + "/" + G.gensNeed);}
L.Add("<span class=\"coins\"><span class=\"coin-ico\"></span>+" + coins + "</span> монет (всего " + S.coins + ") · " + ((jt(G.ranked) ? "Рейтинг" : "сложность: " + D.name)) + " · карта: " + mapName(G.map) + ((st.braceT >= 1 ? " · дверь удержана " + jfixed(st.braceT,1) + " с" : "")));
if(jt(G.ev)){L.Add("<span class=\"pumps\"><span class=\"pump-ico\"></span>+" + pk + "</span> тыкв (всего " + S.pumpkins + ")" + ((G.you.state == "escaped" ? " · +5 за рассвет" : "")));}
jeach(PR.lines,(x)=>L.Add(x));
(S_("resList")).innerHTML=string.Join("<br>",L);
((S_("speedBtn")).classList).add("hidden");
AU.applyVol();
AU.setDrone(0.4f,0);
if(jt(win)){AU.chime();}else {AU.stinger();}
var rsc=(role == "s" ? st.rescues * 25 + st.revives * 15 : 0);var rsx=(role == "s" ? st.rescues * 30 + st.revives * 20 : 0);
var g0=G;
setTimeout(()=>{if(G != g0){return;}setMode("results");if(jt(rsc)){rewardPopup("СПАСАТЕЛЬ","За помощь команде: +" + rsx + " опыта (идёт в уровень и пропуск)",new[]{new JO{{"c",rsc}}});}jeach(PR.pops,(p)=>rewardPopup(p.title,p.sub,p.items));},(jt(G.surrender) ? Mathf.Max(50,(0.4f - G.t) * 1000) : 600));
        }
        // [j_ui.js]
        public static string storyTab="lore";
        // [j_ui.js]
        public static float storySel=0;
        // [j_ui.js]
        public static void openStory()
        {
setMode("story");
renderStory();
        }
        // [j_ui.js]
        public static void renderStory()
        {
((S_("tabLore")).classList).toggle("on",storyTab == "lore");
((S_("tabNotes")).classList).toggle("on",storyTab == "notes");
var have=jlen(S.notes);
(S_("tabNotes")).textContent="Записки " + have + "/" + jlen(NOTES);
var L=S_("storyList");var T=S_("storyText");
L.innerHTML="";
if(storyTab == "lore"){storySel=clamp(storySel,0,jlen(LORE) - 1);jeach(LORE,(pg,i)=>{var d=document.createElement("div");d.textContent=i + 1 + ". " + pg.t;if(i == storySel){d.className="on";}d.onclick=(_e)=>{storySel=i;AU.click();renderStory();};L.appendChild(d);});var pg=LORE[storySel];T.innerHTML="<h3>" + pg.t + "</h3>" + string.Join("",pg.p.SelectL((x)=>"<p>" + x + "</p>")) + "<div class=\"row\" style=\"justify-content:space-between;margin-top:6px\"><button class=\"btn alt small" + ((storySel > 0 ? "" : " dis")) + "\" id=\"stPrev\">◀ Назад</button><span style=\"font-size:11px;color:#887\">" + (storySel + 1) + " / " + jlen(LORE) + "</span><button class=\"btn alt small" + ((storySel < jlen(LORE) - 1 ? "" : " dis")) + "\" id=\"stNext\">Далее ▶</button></div>";(S_("stPrev")).onclick=(_e)=>{storySel--;AU.click();renderStory();};(S_("stNext")).onclick=(_e)=>{storySel++;AU.click();renderStory();};}else {storySel=clamp(storySel,0,jlen(NOTES) - 1);jeach(NOTES,(n,i)=>{var own=S.notes.Contains(n.id);var d=document.createElement("div");d.textContent=(jt(own) ? i + 1 + ". " + n.t : i + 1 + ". ???");d.className=((i == storySel ? "on " : "")) + ((jt(own) ? "" : "lk"));d.onclick=(_e)=>{storySel=i;AU.click();renderStory();};L.appendChild(d);});var n=NOTES[storySel];T.innerHTML=(jt(S.notes.Contains(n.id)) ? "<h3>" + n.t + "</h3><div class=\"paper\">" + n.b + "</div>" : "<h3>???</h3><p style=\"color:#998\">Эта записка ещё не найдена. Записки лежат на карте — подбирай их, когда играешь за выживших (кнопка «Действие» → «Записка»).</p><p style=\"color:#776;font-size:12px\">Найдено: " + have + " из " + jlen(NOTES) + ".</p>");}
T.scrollTop=0;
        }
        // [j_ui.js]
        public static void diffSel(El el, float onChange)
        {
if(!jt(el)){return;}
var i=wwBotTierIdx();var r=rankOf(S.rank.rp);
el.innerHTML="";
var s=document.createElement("span");
s.className="on wwTier";
s.textContent="Боты: " + BOT_TIERS[i].name;
s.title="Сложность ботов зависит от ранга («" + r.name + "»)";
s.onclick=(_e)=>toast("Сложность ботов зависит от твоего ранга «" + r.name + "»: Нуб → Нормальный → Профи → Бог",2200);
el.appendChild(s);
        }
        // [j_ui.js]
        public static List<List<string>> MAP_OPTS=new List<List<string>>{new string[]{"pizza","Пиццерия"},new string[]{"park","Парк"},new string[]{"winslow","Дом Винслоу"},new string[]{"anime","Аниме-павильон"},new string[]{"rot","Чередовать"}};
        // [j_ui.js]
        public static void mapSel(El el)
        {
el.innerHTML="";
if((S.set.map == "anime" && !jt(animeOn()))){S.set.map="rot";}
jeach(MAP_OPTS.WhereL((o)=>jor(o[0] != "anime",animeOn())),(_p0)=>{var (id,n)=_p0;var s=document.createElement("span");s.textContent=n;s.className=(S.set.map == id ? "on" : "");s.onclick=(_e)=>{S.set.map=id;save();AU.click();mapSel(el);};el.appendChild(s);});
        }
        // [j_ui.js]
        public static void teamSel(El el)
        {
el.innerHTML="";
jeach(new[]{new string[]{"1v4","1 на 4"},new string[]{"2v6","2 на 6"}},(_p0)=>{var (id,n)=_p0;var s=document.createElement("span");s.textContent=n;s.className=(S.set.team == id ? "on" : "");s.onclick=(_e)=>{S.set.team=id;save();AU.click();teamSel(el);};el.appendChild(s);});
        }
        // [j_ui.js]
        public static void openLobby__0()
        {
G=null;
setMode("lobby");
teamSel(S_("lobTeam"));
var H0=HMAP[S.sel.h];
portrait(S_("lobH"),"s",S.sel.h,new JO{{"mine",1}});
portrait(S_("lobK"),"k",S.sel.k,new JO{{"jaw",0.15f},{"mine",1}});
(S_("lobHn")).textContent=H0.name + ((jt(H0.nick) ? " «" + H0.nick + "»" : "")) + " · " + H0.title;
(S_("lobKn")).textContent=KMAP[(int)S.sel.k].name + " · " + KMAP[(int)S.sel.k].title;
diffSel(S_("lobDiff"));
mapSel(S_("lobMap"));
var rk=S.rank.mode == "ranked";
((S_("lobCas")).classList).toggle("on",!jt(rk));
((S_("lobRk")).classList).toggle("on",rk);
((S_("lobRkInfo")).classList).toggle("hidden",!jt(rk));
((S_("lobDiffL")).classList).toggle("hidden",rk);
(S_("lobGo")).textContent=(jt(rk) ? "Рейтинговая ночь" : "Начать ночь");
if(jt(rk)){var r=rankOf(S.rank.rp);var c=(S_("lobRkCv")).getContext("2d");c.clearRect(0,0,64,64);drawRankIcon(c,r.ri,r.tier,32,32,28);var D=BOT_TIERS[(int)(wwBotTierIdx())];(S_("lobRkTx")).innerHTML="<b style=\"color:" + RANKS[(int)r.ri].col + ";font-size:15px\">" + r.full + "</b> · " + S.rank.rp + " RP" + ((r.ri < 5 ? " · до следующего: " + (100 - S.rank.rp % 100) + " RP" : "")) + "<br><span style=\"color:#aa9\">Боты сильнее с каждым рангом (сейчас: «" + D.name + "»). Победа даёт RP, поражение отнимает.</span>";}
        }
        // [j_ui.js]
        public static string collBack="menu";
        // [j_ui.js]
        public static void openColl(string side, float back)
        {
collSide=side;
collBack=jor(back,"menu");
collSel=(side == "h" ? S.sel.h : S.sel.k);
setMode("coll");
renderColl();
        }
        // [j_ui.js]
        public static float charOwned(string side, O_dpad ch)
        {
return S.unl[side].Contains(ch.id);
        }
        // [j_ui.js]
        public static void renderColl__0()
        {
((S_("tabH")).classList).toggle("on",collSide == "h");
((S_("tabK")).classList).toggle("on",collSide == "k");
var list=((collSide == "h" ? HUNTERS : KILLERS)).WhereL((c)=>chVisible(c.id));
if(!jt(list.Any((x)=>x.id == collSel))){collSel=list[0].id;}
var grid=S_("collGrid");
grid.innerHTML="";
foreach(var ch in list){var own=S.unl[collSide].Contains(ch.id);var d=document.createElement("div");d.className="card" + ((jt(own) ? "" : " locked")) + ((ch.id == collSel ? " sel" : "")) + ((((collSide == "h" ? S.sel.h : S.sel.k)) == ch.id ? " cur" : ""));var c=document.createElement("canvas");c.width=150;c.height=150;portrait(c,(collSide == "h" ? "s" : "k"),ch.id,new JO{{"mine",1}});d.appendChild(c);var n=document.createElement("div");n.textContent=ch.name;if(jt(ch.fnaf)){var tg=document.createElement("span");tg.className="fnaf-tag";tg.textContent="FNAF";n.appendChild(tg);}d.appendChild(n);if(!jt(own)){var l=document.createElement("div");l.className="lock";l.innerHTML=(jt(ch.passTier) ? "🎫 ур. " + ch.passTier : (jt(ch.@event) ? "🎃" + ch.@event : "<span class=\"coin-ico\"></span>" + ch.price));d.appendChild(l);}else {var m=mastOf(ch.id);if(jt(m.lvl)){var l=document.createElement("div");l.className="lock";l.style.color="#ffd24a";l.textContent="★" + m.lvl;d.appendChild(l);}}d.onclick=(_e)=>{collSel=ch.id;renderColl();AU.click();};grid.appendChild(d);}
var ch=jor(list.Find1((x)=>x.id == collSel),list[0]);
var own=S.unl[collSide].Contains(ch.id);
var cur=((collSide == "h" ? S.sel.h : S.sel.k)) == ch.id;
var det=S_("collDet");
var labels=(collSide == "h" ? new string[]{"Скорость","Выносливость","Ремонт","Скрытность"} : new string[]{"Скорость","Зрение","Опасность"});
var ab=(collSide == "h" ? ch.abil : ch.pow);
det.innerHTML="<div class=\"dh\"><canvas width=\"200\" height=\"200\" id=\"detCv\"></canvas><div><div class=\"nm\">" + ((collSide == "h" ? FULLNAME(ch) : ch.name)) + "</div><div class=\"tt\">" + ch.title + "</div><div style=\"margin-top:4px\">" + descHTML(ch) + "</div><div class=\"row\" style=\"margin-top:5px\">" + ((jt(cur) ? "<button class=\"btn small dis\">Выбран</button>" : (jt(own) ? "<button class=\"btn small\" id=\"detSel\">Выбрать</button>" : (jt(ch.passTier) ? "<button class=\"btn small\" id=\"detPass\">Награда пропуска Сезон 2, ур. " + ch.passTier + "</button>" : (jt(ch.@event) ? "<button class=\"btn hallo small\" id=\"detEv\">Тыквенная лавка · 🎃" + ch.@event + "</button>" : "<button class=\"btn gold small" + ((S.coins < ch.price ? " dis" : "")) + "\" id=\"detBuy\">Купить за " + ch.price + "</button>"))))) + "</div></div></div>" + mastHTML(ch.id) + string.Join("",labels.SelectL((l,i)=>"<div class=\"stat\"><b>" + l + "</b><div class=\"bar\"><i style=\"width:" + ch.st[i] * 20 + "%\"></i></div></div>")) + "<div class=\"abil\"><b>" + ab.name + "</b> (перезарядка " + ab.cd + " с): " + ab.desc + "</div>" + (((collSide == "h" && jt(ch.abil2)) ? "<div class=\"abil\"><b>" + ch.abil2.name + "</b> (перезарядка " + ch.abil2.cd + " с): " + ch.abil2.desc + "</div><div class=\"abil\"><b>" + ch.abil3.name + "</b> (перезарядка " + ch.abil3.cd + " с): " + ch.abil3.desc + "</div>" : "")) + ((collSide == "h" ? "<div class=\"abil\"><b>Особенность:</b> " + ch.pas + ((jt(ch.item) ? " Стартовый предмет: " + ITEMS[ch.item].name + "." : "")) + "</div>" + ((jt(ch.fanV) ? "<div class=\"abil\" style=\"border-color:#8a6a2a;color:#e8d0a0;font-size:11px\">Фан-трибьют. " + VAGABOND_CREDIT + " Рисунок оригинальный.</div>" : "")) : ((jt(ch.pow2) ? "<div class=\"abil\"><b>" + ch.pow2.name + "</b>" + ((ch.pow2.cd >= 2 ? " (перезарядка " + ch.pow2.cd + " с)" : "")) + ": " + ch.pow2.desc + "</div>" : "")) + ((jt(ch.pow3) ? "<div class=\"abil\"><b>" + ch.pow3.name + "</b>: " + ch.pow3.desc + "</div>" : "")) + ((jt(ch.pas) ? "<div class=\"abil\"><b>Особенность:</b> " + ch.pas + "</div>" : "")) + (((jt(ch.fanV) && ch.id == "ryuk") ? "<div class=\"abil\" style=\"border-color:#8a6a2a;color:#e8d0a0;font-size:11px\">Фан-трибьют. " + RYUK_CREDIT + " Рисунок оригинальный.</div>" : "")) + "<div class=\"abil\"><b>Всегда:</b> удар (2 удара = выживший падает), рывок-выпад, переноска на сцену.</div>" + ((jt(ch.fnafRef) ? "<div class=\"abil\" style=\"border-color:#8a6a2a;color:#e8d0a0;font-size:11px\">Freddy Fazbear’s Pizza — отсылка к Five Nights at Freddy’s; все права принадлежат Скотту Коутону (Scott Cawthon). Grimy — оригинальный персонаж автора игры. Неофициальная фан-игра.</div>" : "")) + ((jt(ch.fnaf) ? "<div class=\"abil\" style=\"border-color:#8a6a2a;color:#e8d0a0;font-size:11px\">" + CREDIT_TEXT + "</div>" : "")))) + ((jt(ch.fanJ) ? "<div class=\"abil\" style=\"border-color:#8a6a2a;color:#e8d0a0;font-size:11px\">Джейсон Вурхиз — персонаж фильмов Friday the 13th; все права принадлежат их правообладателям. Неофициальная бесплатная фан-игра.</div>" : "")) + "";
portrait(S_("detCv"),(collSide == "h" ? "s" : "k"),ch.id,new JO{{"jaw",0.2f},{"mine",1}});
fillSkinRow(ch.id,(collSide == "h" ? "s" : "k"));
var ev=S_("detEv");
if(jt(ev)){ev.onclick=(_e)=>{AU.click();openHallo();};}
var dp=S_("detPass");
if(jt(dp)){dp.onclick=(_e)=>{AU.click();openPass();};}
var sb=S_("detSel");
if(jt(sb)){sb.onclick=(_e)=>{if(collSide == "h"){S.sel.h=ch.id;}else {S.sel.k=ch.id;}save();AU.click();renderColl();};}
var bb=S_("detBuy");
if(jt(bb)){bb.onclick=(_e)=>{if(((S.coins < ch.price || jt(ch.@event)) || !(ch.price > 0))){return;}S.coins-=ch.price;S.unl[collSide].Add(ch.id);if(collSide == "h"){S.sel.h=ch.id;}else {S.sel.k=ch.id;}save();AU.chime();toast(ch.name + " теперь твой!");updCoins();renderColl();};}
        }
        // [j_ui.js]
        public static void openStats()
        {
setMode("stats");
var s=S.stats;
string box(float v,float l)=>"<div class=\"stbox\"><b>" + v + "</b><span>" + l + "</span></div>";
var lastRoles=string.Join(" ",(jslice(S.roles,-10)).SelectL((r)=>(r == "s" ? "В" : "А")));
(S_("statGrid")).innerHTML=box(s.rounds,"ночей сыграно") + box(s.surv,"раз выжившим") + box(s.kill,"раз аниматроником") + box(s.esc,"побегов") + box((jt(s.surv) ? jround((float)s.esc / s.surv * 100) + "%" : "—"),"процент выживания") + box(s.gens,"генераторов запущено") + box(s.rescues,"спасений") + box(s.kwins,"побед аниматроником") + box(s.elims,"выживших поймано") + box(s.downs,"выживших уронено") + box(s.coinsTotal,"монет заработано") + box(jor(lastRoles,"—"),"последние роли (В/А)");
        }
        // [j_ui.js]
        public static void openSettings()
        {
((S_("settings")).style).zIndex=(prevMode == "pause" ? 26 : 20);
((S_("settings")).classList).remove("hidden");
if(prevMode == "menu"){setMode("settings");}
(S_("sSnd")).value=jround(S.set.snd * 100);
(S_("sMus")).value=jround(S.set.mus * 100);
(S_("sSens")).value=jround(S.set.sens * 100);
(S_("sBright")).value=jround(S.set.bright * 100);
diffSel(S_("sDiff"));
((S_("sVib")).classList).toggle("on",S.set.vib);
((S_("sShake")).classList).toggle("on",S.set.shake);
mangaSel();
        }
        // [j_ui.js]
        public static bool rotDismissed=false;
        // [j_ui.js]
        public static void checkRotate()
        {
var portraitMode=(innerHeight > innerWidth && (In("ontouchstart",window) || navigator.maxTouchPoints > 0));
((S_("rotate")).classList).toggle("hidden",!((jt(portraitMode) && !jt(rotDismissed))));
        }
        // [j_ui.js]
        public static void frame(float ts)
        {
requestAnimationFrame(frame);
if(!jt(lastTs)){lastTs=ts;}
var dt=Mathf.Min(0.1f,(ts - lastTs) / 1000f);
lastTs=ts;
try{recTick(dt);if((mode == "game" && jt(G))){var scale=jor(G.timeScale,1);acc+=dt * scale;float n=0;while((acc >= STEP && n < 12)){updateGame(STEP);acc-=STEP;n++;IN.pressed=new O_pressed{};}if(n >= 12){acc=0;}if(jt(G)){renderGame(dt);renderMinigame();updateButtons();var y=G.you;((S_("speedBtn")).classList).toggle("hidden",!(((G.role == 's' && (y.state == "dead" || y.state == "escaped")) && !jt(G.over))));}}else {if((mode == "pause" && jt(G))){renderGame(0);renderMinigame();}else {if(mode == "reveal"){updateReveal(dt);}renderMenuBG(ts / 1000f,dt);screenTick(ts / 1000f,dt);}}}catch(System.Exception err){console.error(err);if(!jt(frame._e)){frame._e=1;toast("Ошибка: " + err.message,4000);}}
        }
        public static void __init_j_ui_js()
        {
            try{BTN_ROLE.s4=new O_s4{b1=new List<string>{"act","hand","Действие"},b2=new List<string>{"run","run","Бег"},b3=new List<string>{"abl","bokken","Рывок"},b4=new List<string>{"item","box","Нет предметов"},b5=new List<string>{"abl2","slash","Ёкогири"},b6=new List<string>{"abl3","pray","Молитва"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.s3=new O_s3{b1=new List<string>{"act","hand","Действие"},b2=new List<string>{"run","run","Бег"},b3=new List<string>{"abl","cross","Крест"},b4=new List<string>{"item","box","Предмет"},b5=new List<string>{"abl2","pray","Молитва"},b6=new List<string>{"abl3","water","Святая вода"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var id in new string[]{"b1","b2","b3","b4","b5","b6"}){var el=S_(id);var ptrs=new HashSet<object>();void down(Ent e){e.preventDefault();AU.init();ptrs.add(e.pointerId);try{el.setPointerCapture(e.pointerId);}catch(System.Exception x){}var n=BTN_NAME[id];if(!jt(n)){return;}IN.btn[n]=true;IN.pressed[n]=true;el.classList.add("down");}void up(Ent e){ptrs.delete(e.pointerId);if(jt(ptrs.size)){return;}var n=BTN_NAME[id];if(jt(n)){IN.btn[n]=false;}el.classList.remove("down");}el.addEventListener("pointerdown",down);el.addEventListener("pointerup",up);el.addEventListener("pointercancel",up);el.addEventListener("lostpointercapture",up);}}catch(Exception _ex){Debug.LogException(_ex);}
            try{jz.addEventListener("pointerdown",(e)=>{e.preventDefault();AU.init();if(joyId != null){return;}joyId=e.pointerId;try{jz.setPointerCapture(e.pointerId);}catch(System.Exception x){}joyX=e.clientX;joyY=e.clientY;joy.style.left=joyX + "px";joy.style.top=joyY + "px";joy.classList.add("on");IN.joy=true;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jz.addEventListener("pointermove",(e)=>{if(e.pointerId != joyId){return;}float R=48;var dx=e.clientX - joyX;var dy=e.clientY - joyY;var d=hypot(dx,dy);if(d > R){dx=(float)dx / d * R;dy=(float)dy / d * R;}joyk.style.transform="translate(" + dx + "px," + dy + "px)";var sens=S.set.sens;var mx=(float)dx / R * sens * 1.15f;var my=(float)dy / R * sens * 1.15f;var m=hypot(mx,my);if(m > 1){mx/=m;my/=m;}if(m < 0.12f){mx=0;my=0;}IN.mx=mx;IN.my=my;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jz.addEventListener("pointerup",joyEnd);}catch(Exception _ex){Debug.LogException(_ex);}
            try{jz.addEventListener("pointercancel",joyEnd);}catch(Exception _ex){Debug.LogException(_ex);}
            try{jz.addEventListener("lostpointercapture",joyEnd);}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("touchcancel",inputReset);}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("pagehide",inputReset);}catch(Exception _ex){Debug.LogException(_ex);}
            try{document.addEventListener("visibilitychange",()=>{if(jt(document.hidden)){inputReset();}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("touchend",(e)=>{if(((jt(e.touches) && jlen(e.touches) == 0) && (joyId != null || jt(Obj_values(IN.btn).Any(Boolean))))){setTimeout(()=>{if(!jt(jlen(e.touches))){var t=document.querySelectorAll(":active");inputReset();}},0);}},new JO{{"passive",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("keydown",(e)=>{AU.init();if((e.code == "Escape" || e.code == "KeyP")){if(mode == "game"){pauseGame();e.preventDefault();return;}else {if(mode == "pause"){resumeGame();return;}}}if(jt(IN.keys[e.code])){if(mode == "game"){e.preventDefault();}return;}IN.keys[e.code]=true;if((mode == "game" && jt(G))){var n=KEYMAP[G.role][e.code];if(jt(n)){IN.btn[n]=true;IN.pressed[n]=true;e.preventDefault();}if(jt(e.code.StartsWith("Arrow"))){e.preventDefault();}}if(((mode == "reveal" && jt(revealDone)) && (e.code == "Space" || e.code == "Enter"))){beginGame();}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("keyup",(e)=>{IN.keys[e.code]=false;if(jt(G)){var n=KEYMAP[G.role][e.code];if(jt(n)){IN.btn[n]=false;}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("blur",()=>{inputReset();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new string[]{"gesturestart","gesturechange","dblclick","contextmenu"},(ev)=>document.addEventListener(ev,(e)=>e.preventDefault(),new JO{{"passive",false}}));}catch(Exception _ex){Debug.LogException(_ex);}
            try{document.addEventListener("touchmove",(e)=>{if(((mode == "game" || !jt(e.target.closest)) || !(((jt(e.target.closest(".panel")) || jt(e.target.closest(".recBox"))) || jt(scrollableAncestor(e.target)))))){e.preventDefault();}},new JO{{"passive",false}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{document.addEventListener("touchstart",(e)=>{if(((jlen(e.touches) > 1 && jt(e.target.closest)) && jt(e.target.closest(".panel")))){e.preventDefault();}},new JO{{"passive",false}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("reveal")).addEventListener("pointerdown",()=>{if((jt(revealDone) && revealT > 3.2f)){beginGame();}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("pauseBtn")).addEventListener("click",pauseGame);}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("pResume")).addEventListener("click",resumeGame);}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("pSet")).addEventListener("click",()=>{prevMode="pause";openSettings();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("pQuit")).addEventListener("click",()=>confirmBox("Сдаться? Награда за ночь будет меньше.",()=>{((S_("pause")).classList).add("hidden");mode="game";forceEnd();}));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("speedBtn")).addEventListener("click",()=>{if(!jt(G)){return;}G.timeScale=(G.timeScale > 1 ? 1 : 5);(S_("speedBtn")).textContent=(G.timeScale > 1 ? "Обычная скорость" : "Ускорить ×5");});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("resMenu")).addEventListener("click",()=>goMenu());}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("resAgain")).addEventListener("click",()=>{var ev=lastOpt.ev;fade(()=>(jt(ev) ? openHallo() : openLobby()));});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mPlay")).addEventListener("click",()=>{AU.init();openLobby();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mColl")).addEventListener("click",()=>{AU.init();openColl("h",null);});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mStats")).addEventListener("click",()=>{AU.init();openStats();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mSet")).addEventListener("click",()=>{AU.init();prevMode="menu";openSettings();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mAbout")).addEventListener("click",()=>{AU.init();setMode("about");(S_("aboutCredit")).textContent=creditText();((S_("aboutAnime")).classList).toggle("hidden",!jt(animeOn()));});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mProf")).addEventListener("click",()=>{AU.init();openProfile();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mShop")).addEventListener("click",()=>{AU.init();openShop();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mPass")).addEventListener("click",()=>{AU.init();openPass();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mAch")).addEventListener("click",()=>{AU.init();openAch();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mHallo")).addEventListener("click",()=>{AU.init();openHallo();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("aboutBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mStory")).addEventListener("click",()=>{AU.init();storyTab="lore";storySel=0;openStory();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("storyBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("tabLore")).addEventListener("click",()=>{storyTab="lore";storySel=0;renderStory();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("tabNotes")).addEventListener("click",()=>{storyTab="notes";storySel=0;renderStory();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("menuCredit")).textContent=creditText();}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("aboutCredit")).textContent=creditText();}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobCas")).addEventListener("click",()=>{S.rank.mode="casual";save();AU.click();openLobby();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobRk")).addEventListener("click",()=>{S.rank.mode="ranked";save();AU.click();openLobby();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobGo")).addEventListener("click",()=>startNight());}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobHc")).addEventListener("click",()=>openColl("h","lobby"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobKc")).addEventListener("click",()=>openColl("k","lobby"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("tabH")).addEventListener("click",()=>{collSide="h";collSel=S.sel.h;renderColl();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("tabK")).addEventListener("click",()=>{collSide="k";collSel=S.sel.k;renderColl();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("collBack")).addEventListener("click",()=>{if(collBack == "lobby"){openLobby();}else {setMode("menu");}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("statsBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sSnd")).addEventListener("input",(e)=>{S.set.snd=e.target.value / 100f;AU.applyVol();save();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sMus")).addEventListener("input",(e)=>{S.set.mus=e.target.value / 100f;AU.applyVol();save();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sSens")).addEventListener("input",(e)=>{S.set.sens=e.target.value / 100f;save();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sBright")).addEventListener("input",(e)=>{S.set.bright=e.target.value / 100f;save();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sVib")).addEventListener("click",()=>{S.set.vib=!jt(S.set.vib);save();openSettings();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sShake")).addEventListener("click",()=>{S.set.shake=!jt(S.set.shake);save();openSettings();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sReset")).addEventListener("click",()=>confirmBox("Сбросить монеты, персонажей и статистику?",()=>{var set=S.set;localStorage.removeItem(SKEY);loadSave();S.set=set;save();updCoins();toast("Прогресс сброшен");}));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("setBack")).addEventListener("click",()=>{if(prevMode == "pause"){((S_("settings")).classList).add("hidden");}else {setMode("menu");}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("rotOk")).addEventListener("click",()=>{rotDismissed=true;checkRotate();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.__gameBack=()=>{if(!jt(((S_("confirm")).classList).contains("hidden"))){((S_("confirm")).classList).add("hidden");return;}if(jt(rwOpen)){nextRw();return;}if((jt(MG) && MG.type != "tent")){closeMinigame("cancel");return;}if(mode == "game"){pauseGame();return;}if(mode == "pause"){if(!jt(((S_("settings")).classList).contains("hidden"))){((S_("settings")).classList).add("hidden");return;}resumeGame();return;}if(mode == "reveal"){return;}if(jt((new string[]{"lobby","coll","stats","settings","about","story","results","profile","shop","pass","ach","hallo"}).Contains(mode))){if((mode == "coll" && collBack == "lobby")){openLobby();}else {goMenu();}return;}return;};}catch(Exception _ex){Debug.LogException(_ex);}
            try{document.addEventListener("visibilitychange",()=>{if(jt(document.hidden)){if(mode == "game"){pauseGame();}if((jt(AU.ctx) && AU.ctx.state == "running")){AU.ctx.suspend();}}else {if(jt(AU.ctx)){AU.ctx.resume();}}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
