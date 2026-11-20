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
        // [zg_v40d_map.js]
        public static bool isAqua()
        {
return !(!((jt(MAPDEF) && jt(MAPDEF.aqua))));
        }
        // [zg_v40d_map.js] (redefined)
        public static string pickMap(float ev)
        {
if(jt(ev)){return "park";}
if(jt(window.__forceMap)){return window.__forceMap;}
var m=S.set.map;
if((((m == "pizza" || m == "park") || m == "winslow") || m == "aqua")){return m;}
if(m == "anime"){return (jt(animeOn()) ? "anime" : "park");}
var rot=(jt(animeOn()) ? new string[]{"pizza","park","winslow","anime","aqua"} : new string[]{"pizza","park","winslow","aqua"});
var i=rot.IndexOf(S.lastMap);
return rot[(int)((i + 1) % jlen(rot))];
        }
        // [zg_v40d_map.js] patch 2
        public static void drawV31World__2(Cv c, float t, float inView, float V)
        {
drawV31World__1(c,t,inView,V);
if(!jt(isAqua())){return;}
foreach(var (x,y,w,h) in MAPDEF.WATER){var X=x * TS;var Y=y * TS;var Wd=w * TS;var Hd=h * TS;if(!jt(inView(X + Wd / 2f,Y + Hd / 2f,Mathf.Max(Wd,Hd)))){continue;}c.save();c.beginPath();c.rect(X,Y,Wd,Hd);c.clip();c.strokeCol="rgba(170,230,255,.16)";c.lineWidth=1.5f;for(int i=0;i < Mathf.Ceil(w * h / 5f);i++){var px=X + (i * 53.3f + t * 9) % Wd;var py=Y + i * 37.1f % Hd;c.beginPath();c.moveTo(px - 7,py);c.quadraticCurveTo(px,py - 3 + Mathf.Sin(t * 2 + i) * 2,px + 7,py);c.stroke();}c.restore();}
        }
        // [zg_v40d_map.js] patch 2
        public static O_findInteractK_r findInteractK__2(Ent k)
        {
var r=findInteractK__1(k);
if((((jt(r) || !jt(isAqua())) || jt(k.carry)) || jt(k.v40soul))){return r;}
foreach(var pr in MAPDEF.PIPES){for(int e=0;e < 2;e++){var (x,y)=pr[e];var (x2,y2)=pr[(int)(1 - e)];if(dxy(k.x,k.y,x * TS + 16,y * TS + 16) < 36){return new O_findInteractK_r{type="kvent",o=new O_o{to=new O_to{x=x2 * TS + 16,y=y2 * TS + 16}},label="В трубу"};}}}
return r;
        }
        // [zg_v40d_map.js]
        public static List<string> AQUA_NOTES=new List<string>{"n40a","n40b","n40c","n40d","n40e","n40f"};
        // [zg_v40d_map.js] patch 8
        public static float startNight__8(float role, float opt)
        {
var r=startNight__7(role,opt);
try{if(((jt(G) && jt(G.notes)) && jt(jlen(G.notes)))){var used=new HashSet<object>(G.notes.SelectL((n)=>n.id));if(jt(isAqua())){var al=shuffle(AQUA_NOTES.WhereL((id)=>!jt(S.notes.Contains(id))));foreach(var n in G.notes){if((jt(NOTEMAP[n.id]) && jt(NOTEMAP[n.id].aqua))){continue;}var id=al.Find1((x)=>!jt(used.has(x)));if(jt(id)){used.delete(n.id);used.add(id);n.id=id;}}}else {var pool=shuffle((NOTES.WhereL((n)=>(((!jt(n.aqua) && !jt(n.house)) && !jt(S.notes.Contains(n.id))) && !jt(used.has(n.id))))).SelectL((n)=>n.id));G.notes=G.notes.WhereL((n)=>{if(!((jt(NOTEMAP[n.id]) && jt(NOTEMAP[n.id].aqua)))){return true;}var id=jshift(pool);if(jt(id)){n.id=id;return true;}return false;});}}}catch(System.Exception e){console.error(e);}
return r;
        }
        public static void __init_zg_v40d_map_js()
        {
            try{/*CALL*/()=>{var P=MAPS.pizza;float R(string id,string name,float x,float y,float w,float h,float floor,float wall)=>new JO{{"id",id},{"name",name},{"x",x},{"y",y},{"w",w},{"h",h},{"floor",floor},{"wall",wall}};MAPS.aqua=Obj_assign(new JO{},P,new JO{{"id","aqua"},{"name","Аквапарк"},{"aqua",true},{"ROOMS",new[]{R("back","Касса и вестибюль",1,1,17,8,"aquatile","#2a4a5a"),R("stage","Сцена у горок",19,1,26,8,"pooldeck","#1a3a5a"),R("store","Раздевалки",46,1,17,8,"tile","#3a5a6a"),R("ncor","Северная галерея",1,10,62,2,"pooldeck","#24404e"),R("arc","Волновой бассейн",1,13,15,13,"aquatile","#1e3e50"),R("wcor","Западный мостик",17,12,2,15,"pooldeck","#24404e"),R("dine","Главный бассейн",20,13,24,13,"aquatile","#1a3a4e"),R("ecor","Восточный мостик",45,12,2,15,"pooldeck","#24404e"),R("kit","Детский бассейн",48,13,15,13,"aquatile","#2a4a5e"),R("scor","Южная галерея",1,27,62,2,"pooldeck","#24404e"),R("off","Насосная",1,30,12,9,"concrete","#2e3a40"),R("party","Кафе «Волна»",14,30,17,9,"party","#1f4a50"),R("prize","Тоннель горок",32,30,14,9,"pooldeck","#173048"),R("boil","Служебный коридор",47,30,16,9,"concrete","#2a3238")}},{"WATER",new[]{new float[]{3,14,5,10},new float[]{24,15,16,8},new float[]{49,15,5,6},new float[]{40,5,4,3},new float[]{33,33,12,2}}},{"TABLE_T",new[]{new float[]{17,32},new float[]{27,32},new float[]{18,37},new float[]{26,37}}},{"ARCADE_T",new List<object>()},{"COUNTER_T",new[]{new float[]{20,31},new float[]{21,31},new float[]{22,31}}},{"CRATE_T",new[]{new float[]{48,2},new float[]{49,2},new float[]{60,5},new float[]{60,6},new float[]{3,3},new float[]{14,6},new float[]{59,36},new float[]{50,37}}},{"DESK_T",new[]{new float[]{4,31},new float[]{5,31},new float[]{6,31}}},{"BOILER_T",new[]{new float[]{2,31},new float[]{3,31},new float[]{10,31},new float[]{11,31}}},{"RACK_T",new[]{new float[]{57,1},new float[]{58,1},new float[]{59,1},new float[]{60,1}}},{"PRIZE_T",new List<object>()},{"GLOW_T",new[]{new float[]{5,31}}},{"NOTE_SPOTS",new[]{new float[]{10,35},new float[]{7,37},new float[]{4,36},new float[]{19,20},new float[]{52,28},new float[]{55,5},new float[]{22,31},new float[]{61,20},new float[]{10,5},new float[]{33,6},new float[]{14,22},new float[]{42,25},new float[]{58,24},new float[]{42,37},new float[]{17,2},new float[]{3,28}}},{"LAMP_DEF",new[]{(9,4,150,0.5f,2,"#bfe8ff"),(25,4,170,0.7f,0,"#9fd8ff"),(38,4,170,0.7f,1,"#7fffe0"),(54,4,140,0.5f,1,"#e8f8ff"),(10,10.5f,120,0.45f,1,"#c8f0ff"),(30,10.5f,130,0.5f,0,"#c8f0ff"),(50,10.5f,120,0.45f,2,"#c8f0ff"),(8,17,170,0.6f,1,"#7fd8ff"),(8,23,120,0.5f,0,"#a0e0ff"),(25,16,160,0.55f,0,"#9fe8ff"),(38,16,160,0.55f,1,"#9fe8ff"),(25,23,160,0.5f,2,"#9fe8ff"),(38,23,160,0.55f,0,"#9fe8ff"),(55,17,170,0.6f,0,"#e8f4ff"),(55,23,120,0.5f,1,"#e8f4ff"),(12,27.5f,120,0.45f,1,"#c8f0ff"),(32,27.5f,130,0.5f,0,"#c8f0ff"),(52,27.5f,120,0.45f,1,"#c8f0ff"),(6,34,130,0.6f,0,"#fff0c8"),(22,34,160,0.55f,1,"#a0fff0"),(38,35,150,0.6f,0,"#7fd8ff"),(55,34,140,0.5f,2,"#ffd0a0"),(17.5f,19,100,0.4f,0,"#c8f0ff"),(45.5f,19,100,0.4f,2,"#c8f0ff")}}});var A=MAPS.aqua;A.GATE_DEF=P.GATE_DEF.SelectL((g)=>Obj_assign(new JO{},g,new JO{{"name",(g.side < 0 ? "Западный выход к парковке" : "Восточный выход к парку")}}));float inW(float x,float y)=>A.WATER.Any((r)=>(((x >= r[0] && x < r[0] + r[2]) && y >= r[1]) && y < r[1] + r[3]));foreach(var k in new string[]{"LOCKER_T","GEN_T","GRATE_T","SPEAKER_T","NOTE_SPOTS"}){A[k]=A[k].WhereL((_p0)=>{var (x,y)=_p0;return !jt(inW(x,y));});}A.VENT_PAIRS=P.VENT_PAIRS.ConcatL(new[]{new[]{new float[]{44,24},new float[]{20,24}}});A.PIPES=A.VENT_PAIRS;}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{if((typeof_(MAP_OPTS) != "undefined" && !jt(MAP_OPTS.Any((o)=>o[0] == "aqua")))){MAP_OPTS.Splice(jlen(MAP_OPTS) - 1,0,new string[]{"aqua","Аквапарк"});}}catch(Exception _ex){Debug.LogException(_ex);}
            try{NOTES.Add(new JO{{"id","n40a"},{"aqua",1},{"t","Чертёж: аквапарк «Windup Aqua», лист 1"},{"b","Подпись внизу: А. Винслоу, 1992. Волновой бассейн, две горки, тоннель, детская зона. На полях карандашом: «Открыть к лету. Пусть у парка будет вода — дети любят воду». Летом аквапарк так и не открылся."}},new JO{{"id","n40b"},{"aqua",1},{"t","Памятка спасателя"},{"b","Не заходить в главный бассейн после закрытия. Не включать волны без инженера. Если в воде у горок что-то шевелится — это фильтр. Наверное. Свет в тоннеле горок не чинить: заявка подана в 1993 году."}},new JO{{"id","n40c"},{"aqua",1},{"t","Накладная склада"},{"b","Талисман аквапарка «Утопленник» — 1 шт. Водонепроницаемый корпус, медный шлем, жаберные фильтры. Запрограммирован «искать детей в воде и помогать им выбраться». Пометка инженера: «Слово \"помогать\" прошивка понимает странно. Он запоминает, кто и кому сделал больно в воде и рядом с ней»."}},new JO{{"id","n40d"},{"aqua",1},{"t","Расписание открытия"},{"b","Открытие аквапарка: 1 июня. Перенос: 1 июля. Перенос: «после проверки талисмана». Ниже кто-то дописал маркером: «Никогда». Билеты на первый сеанс так и лежат в кассе — 500 штук, все с синей печатью."}},new JO{{"id","n40e"},{"aqua",1},{"t","Журнал закрытого испытания"},{"b","Ночь испытаний. Талисман «Утопленник» сошёл с площадки у горок, прошёл мимо всех и направился прямо к ночному технику. Утащил его под воду главного бассейна. Мистер Винслоу прыгнул следом, пытался его вытащить. Аниматроник раздавил ему руку. Техника не нашли. Испытание признано неудачным. В шкафчике техника нашли конверт с двумястами долларами."}},new JO{{"id","n40f"},{"aqua",1},{"t","Последняя страница журнала"},{"b","Случай замят. Аквапарк законсервирован, воду не спускать, вход заварить. Мистеру Винслоу поставили железную руку. Он приходит сюда по ночам и смотрит на воду. Говорит, что парк взял с него свою цену, а с техника — свою. Как и просила та молитва."}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var n in jslice(NOTES,-6)){NOTEMAP[n.id]=n;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{try{foreach(var ch in SG_CH){var p=new List<object>();foreach(var b in jor(ch.beats,new List<object>())){if(jt(b.txt)){p.Add("<b>" + esc(jor(b.who,"")) + ":</b> " + esc(b.txt));}else {if(jt(b.cap)){p.Add(esc(b.cap));}}}if(jt(jlen(p))){LORE.Add(new JO{{"t","Сюжет · " + ch.t},{"p",p}});}}}catch(System.Exception e){console.error("v40 lore",e);}}catch(Exception _ex){Debug.LogException(_ex);}
            try{LORE.Add(new JO{{"t","Ночной техник"},{"p",new string[]{"Молодой ночной техник парка знал машины лучше всех — и знал, что эндоскелет «001» неисправен: челюсти иногда смыкались сами. Об этом он не сказал никому.","Однажды днём он сам подвёл к 001 сына священника Максима. Мальчик погиб, вину записали на машину, и 001 убрали в подсобку. Техник остался на работе, как будто ничего не случилось."}}},new JO{{"t","Спор на 200 долларов"},{"p",new string[]{"«Спорим на двести долларов, что ты не продержишь голову в пасти у 001 целую минуту?» — так техник сказал сыну Максима. Мальчик был смелым и согласился. Минуты не прошло.","Двести долларов так и остались у техника. Он хранил их в конверте в ящике сторожки и никому не показывал. Тайну он унёс с собой — под воду главного бассейна."}}},new JO{{"t","Молитва Максима"},{"p",new string[]{"Священник Максим не знал, кто подвёл его сына к 001. Он долго молился за парк, где сын мечтал побывать, — чтобы аниматроники больше никого не тронули и чтобы виновный однажды ответил за смерть мальчика.","Парк услышал молитву по-своему. Колонки до сих пор повторяют её ночами — медленнее, ниже, с чужими паузами. Артур Винслоу уверен: то, что случилось в аквапарке, и было ответом на эту молитву."}}},new JO{{"t","Аквапарк «Windup Aqua»"},{"p",new string[]{"В 1992 году Артур Винслоу начал строить рядом с парком крытый аквапарк: волновой бассейн, две горки, тоннель и детскую зону. Открыть его хотели к лету.","Парк закрылся раньше. Бассейны так и не наполнили до конца, плитка потрескалась, а в трубах между залами до сих пор стоит вода."}}},new JO{{"t","Утопленник"},{"p",new string[]{"Талисман аквапарка — робот-аниматроник в медном водолазном шлеме: водонепроницаемый корпус, жаберные фильтры. Его запрограммировали «искать детей в воде и помогать им выбраться». Человеком он не был никогда.","Летом 1993 года, на закрытом ночном испытании, он сошёл с площадки у горок, нашёл в темноте ночного техника — того самого, кто поспорил с сыном Максима, — и утянул его под воду главного бассейна. Это была не поломка, а расплата. Техника так и не нашли. Теперь Утопленник ныряет в одной воде и выныривает в другой — в бассейнах, а на других картах в лужах."}}},new JO{{"t","Железная рука Артура"},{"p",new string[]{"Когда Утопленник утянул техника под воду, Артур Винслоу прыгнул в бассейн следом: он спасал человека, даже не зная, что тот сделал. Аниматроник раздавил ему руку. Техника спасти не удалось.","Артуру поставили железную руку, а аквапарк он законсервировал, так и не открыв. Артур не убийца, но вина держит его в парке: ночами он смотрит на воду. Железной рукой он теперь разжимает хватку любого робота, а на связке у него ключ от каждой двери парка."}}},new JO{{"t","Территория"},{"p",new string[]{"Участок за оградой парка, где Винслоу когда-то хотел разбить сад для гостей. Теперь он твой: грядки для звёздных семян, скамейки, фонари, клумбы и фонтан.","Чем лучше выглядит твой парк, тем выше его рейтинг. Говорят, если он станет лучшим, Артур Винслоу сам придёт посмотреть — и останется на смену."}}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
