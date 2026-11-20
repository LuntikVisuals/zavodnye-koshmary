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
        // [zg_v401_ms.js]
        public static List<string> V401_MS_CH=new List<string>{"announcer","artem","cassidy","catdog","chorist","dolly","e001","echo","ennard","freddy","gleb","grimy","hippo86","huntsman","jason","jester","krik","ksenia","lida","marina","michael","midnight","mikami","moloch","musashi","pavel","pierre","priest","rosa","ryuk","spinner","springtrap","suzuya"};
        // [zg_v401_ms.js]
        public static List<float> V401_MS_PRICE=new List<float>{0,80,100,120,150,180};
        // [zg_v401_ms.js]
        public static float v401MsReached(string id)
        {
var m=jand(S.mast,S.mast[id]);
return Mathf.Max(0,Mathf.Min(6,Mathf.Floor((jor(jand(m,m.lvl),0)) / 10f)));
        }
        // [zg_v401_ms.js]
        public static bool v401OldMsUnlocked(float sk)
        {
var s=SKINS[sk];
return ((!(!jt(s)) && s.src == "oldms") && v401MsReached(s.ch) >= s.tier);
        }
        // [zg_v401_ms.js] patch 1
        public static void buyCoins__1(O_48 r, float price, float onBuy)
        {
var s=jand(jand(r,r.sk),SKINS[r.sk]);
if((jt(s) && s.src == "oldms")){if(jt(S.own.skins.Contains(s.id))){toast("Уже есть");return;}if(!jt(v401OldMsUnlocked(s.id))){toast("Нужен мейнстоун " + s.tier + " (" + s.tier * 10 + " ур. мастерства)",1800);return;}price=s.price;}
{/*call*/buyCoins__0(r,price,onBuy);return;}
        }
        // [zg_v401_ms.js] patch 7
        public static void renderShop__7()
        {
var tb=S_("stOldMs");
if(shopTab != "oldms"){if(jt(tb)){tb.classList.remove("on");}{renderShop__6();return;}}
jeach(document.querySelectorAll("#shop .tabs .tab"),(e)=>e.classList.toggle("on",e == tb));
var g=S_("shopGrid");
g.innerHTML="";
var hd=el("div","","<div style=\"font-size:12px;color:#cba\">Старые скины Мейнстоунов (до 4.0). Скин Мейнстоуна N можно купить, когда у персонажа есть Мейнстоун N (каждые 10 ур. мастерства).</div>");
hd.style.gridColumn="1/-1";
g.appendChild(hd);
foreach(var (side,c) in ALLCH()){if((!jt(V401_MS_CH.Contains(c.id)) || !jt(chVisible(c.id)))){continue;}var n=v401MsReached(c.id);var h=el("div","v401msh","<b style=\"color:#ffd24a\">" + esc((side == "h" ? FULLNAME(c) : c.name)) + "</b> <span style=\"color:#a99;font-size:11px\">· Мейнстоун " + ((jt(n) ? ROMAN[n] : "—")) + " (мастерство " + (((int)(jand(S.mast[c.id],S.mast[c.id].lvl)))) + ")</span>");h.style.cssText="grid-column:1/-1;font-size:13px;margin-top:6px;text-align:left";g.appendChild(h);for(int t=1;t <= 5;t++){var id="m_" + c.id + "_" + t;var s=SKINS[id];if(!jt(s)){continue;}var it=shopItem(new JO{{"sk",id}},s.price);it.dataset.sk=id;if((!jt(S.own.skins.Contains(id)) && !jt(v401OldMsUnlocked(id)))){it.classList.add("v401lk");var b=it.querySelector("button");if(jt(b)){b.remove();}var l=el("div","v401need","🔒 Нужен мейнстоун " + t);it.appendChild(l);it.onclick=(_e)=>toast("Нужен мейнстоун " + t + " (" + t * 10 + " ур. мастерства)",1600);}g.appendChild(it);}}
        }
        // [zg_v401_ms.js]
        public static Dictionary<string,string> V401_MOTIF=new Dictionary<string,string>{{"shadow","тени"},{"circuit","схемы"},{"flame","язычки пламени"},{"frost","снежинки инея"},{"bloom","цветы"},{"storm","молнии"},{"abyss","пузыри"},{"light","лучи"},{"star","звёзды"}};
        // [zg_v401_ms.js]
        public static float v401StageInfo(string id, float st)
        {
var T=msTheme(id);var mo=jor(V401_MOTIF[T.motif],"символы");
var L=new List<object>();
L.Add("Окраска в цвета темы «" + esc(T.name) + "» (насыщенность " + (25 + st * 10) + "%)");
L.Add((st >= 2 ? "Частицы на портрете: " + mo + " ×" + 3 * st : "Тонкий светящийся ободок портрета"));
if(st >= 3){L.Add("Светящаяся аура и глаза цвета темы; в матче — свет темы вокруг тебя");}
if(st >= 4){L.Add("Кружащие символы вокруг портрета (" + (st - 3) * 2 + "), волосы в цвет темы");}
if(st >= 5){L.Add("Светящаяся корона над головой");}
if(st >= 6){L.Add("Бегущий блик по портрету и двойное кольцо в матче");}
L.Add("В матче: кольцо и " + Mathf.Min(st,5) + " " + mo + " вокруг персонажа");
L.Add("Эффект поимки: вспышка из " + (4 + st * 2) + " символов (" + mo + ")");
return L;
        }
        // [zg_v401_ms.js]
        public static O_V401PV V401PV=new O_V401PV{id=null,st=1};
        // [zg_v401_ms.js]
        public static void v401FillMsPreview(string id, string side)
        {
var box=S_("v401ms");
if(!jt(box)){return;}
var sk=SKINS[(int)("ms_" + id)];
if(!jt(sk)){box.innerHTML="";return;}
var got=v401MsReached(id);
if(V401PV.id != id){V401PV=new O_V401PV{id=id,st=Mathf.Min(6,Mathf.Max(1,got + 1))};}
var st=V401PV.st;var @lock=st > got;
var T=msTheme(id);
box.innerHTML="<b style=\"color:#ffd24a\">Скин Мейнстоуна: " + esc(T.name) + "</b> <span style=\"color:#a99\">· " + ((got >= 6 ? "все стадии открыты" : "следующая стадия: " + ROMAN[(int)(Mathf.Min(6,got + 1))] + " на " + Mathf.Min(6,got + 1) * 10 + " ур.")) + "</span>" + "<div class=\"r\"><canvas width=\"192\" height=\"192\" id=\"v401msCv\"></canvas><div><div style=\"font-weight:bold;color:#ffe9c9\">" + esc(T.name) + " · Мейнстоун " + ROMAN[st] + " " + ((jt(@lock) ? "<span style=\"color:#ffb070\">🔒 " + st * 10 + " ур. мастерства</span>" : "<span style=\"color:#7fff9a\">✔ открыто</span>")) + "</div><ul>" + string.Join("",(v401StageInfo(id,st)).SelectL((x)=>"<li>" + x + "</li>")) + "</ul></div></div>" + "<div class=\"v401pips\">" + string.Join("",(new float[]{1,2,3,4,5,6}).SelectL((i)=>"<div data-st=\"" + i + "\" class=\"" + ((i > got ? "lk" : "")) + ((i == st ? " on" : "")) + "\">" + ((i > got ? "🔒" : "")) + ROMAN[i] + "</div>")) + "</div>";
var cv=S_("v401msCv");
regAnim(cv,()=>{if(jt(cv.isConnected)){portrait(cv,side,id,new JO{{"skin","ms_" + id + "_s" + st},{"noTag",1}});}});
if(jt(@lock)){cv.style.filter="grayscale(.35) brightness(.8)";}
jeach(box.querySelectorAll(".v401pips div"),(d)=>d.onclick=(_e)=>{AU.click();V401PV.st=jnum(d.dataset.st);v401FillMsPreview(id,side);});
        }
        // [zg_v401_ms.js] patch 1
        public static string mastHTML__1(string id)
        {
return jrep(mastHTML__0(id),new JRegex(@"<\/div>$",""),"<div class=\"v401ms\" id=\"v401ms\"></div></div>");
        }
        // [zg_v401_ms.js] patch 1
        public static float fillSkinRow__1(string id, string side)
        {
var r=fillSkinRow__0(id,side);
try{v401FillMsPreview(id,side);}catch(System.Exception e){console.error("v401 ms preview",e);}
return r;
        }
        // [zg_v401_ms.js]
        public static float v401MsMigrate()
        {
var V=V40();
if(!jt(isObj(V.v401))){V.v401=new O_v401{};}
var W=V.v401;
if(jt(W.msGrant)){return W.msGrant;}
var raw=(window.__v401raw != null ? window.__v401raw : rawSave());
var res=new O_res{at=JDate.now(),list=new List<object>{},src="fresh"};
if((jt(raw) && jt(isObj(raw)))){var pre40=!((jt(isObj(raw.v40)) && raw.v40.ver >= 40));res.src=(jt(pre40) ? "pre40" : "v40");var mast=(jt(pre40) ? (jt(isObj(raw.mast)) ? raw.mast : new JO{}) : S.mast);var rown=((jt(raw.own) && jt((raw.own.skins is System.Collections.IList))) ? raw.own.skins : new List<object>());foreach(var id in V401_MS_CH){var m=mast[id];var lv=((jt(m) && typeof_(m.lvl) == "number") ? m.lvl : 0);var N=Mathf.Max(0,Mathf.Min(5,Mathf.Floor(lv / 10f)));for(int t=1;t <= 5;t++){if(jt(rown.Contains("m_" + id + "_" + t))){N=Mathf.Max(N,t);}}for(int t=1;t <= N;t++){var sk="m_" + id + "_" + t;if((jt(SKINS[sk]) && !jt(S.own.skins.Contains(sk)))){S.own.skins.Add(sk);res.list.Add(sk);}}}}
res.restored=jslice(jor(window.__v401rest,new List<object>()));
W.msGrant=res;
save();
var shown=new[]{/*SPREAD*/new HashSet<object>(res.restored.ConcatL(res.list))};
if(jt(jlen(shown))){V40_POPS.Add(new[]{"СТАРЫЕ СКИНЫ МЕЙНСТОУНОВ","Твои Мейнстоуны до 4.0 сохранены: " + jlen(shown) + " старых скинов мастерства снова твои (бесплатно): " + string.Join(", ",shown.SelectL((x)=>SKINS[x].name + " · " + (jor(HMAP[SKINS[x].ch],KMAP[SKINS[x].ch])).name)) + ".",shown.SelectL((sk)=>new JO{{"sk",sk}})});}
return res;
        }
        public static void __init_zg_v401_ms_js()
        {
            try{/*CALL*/()=>{foreach(var (side,c) in ALLCH()){if(!jt(V401_MS_CH.Contains(c.id))){continue;}jeach(MAST_FX,(fx,t)=>{var id="m_" + c.id + "_" + (t + 1);if(!jt(SKINS[id])){addSkin(id,side,c.id,fx,"oldms",new JO{{"tier",t + 1},{"price",V401_MS_PRICE[(int)(t + 1)]},{"name",SKIN_FX[fx].name + " · Мейнстоун " + ROMAN[(int)(t + 1)]}});}});}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var tabs=document.querySelector("#shop .tabs");if((!jt(tabs) || jt(S_("stOldMs")))){return;}var t=document.createElement("div");t.className="tab";t.id="stOldMs";t.textContent="Мейнстоуны";tabs.appendChild(t);t.addEventListener("click",()=>{shopTab="oldms";AU.click();renderShop();});}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var st=document.createElement("style");st.textContent=".it.v401lk canvas{filter:grayscale(.75) brightness(.6)}.v401need{font-size:11px;color:#ffb070;font-weight:bold;margin-top:4px}" + ".v401ms{margin-top:8px;padding:8px;border:1px solid #5a3a20;border-radius:10px;background:rgba(40,24,10,.35);text-align:left;font-size:11.5px;color:#e8dcd2}.v401ms .r{display:flex;gap:10px;align-items:flex-start}.v401ms canvas{width:96px;height:96px;flex:0 0 auto;border-radius:8px}" + ".v401pips{display:flex;gap:5px;flex-wrap:wrap;margin-top:6px}.v401pips div{min-width:34px;padding:4px 6px;border:1px solid #6a4a2a;border-radius:7px;text-align:center;cursor:pointer;font-weight:bold;color:#ffd9b0;background:#1a1012}.v401pips div.lk{color:#887;border-color:#443}.v401pips div.on{outline:2px solid #ffd24a}" + ".v401ms ul{margin:4px 0 0;padding-left:1.1em}.v401ms li{margin:1px 0}";document.head.appendChild(st);}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{try{var raw=window.__v401raw;if((!jt(raw) || !jt(isObj(raw)))){return;}var ro=((jt(raw.own) && jt((raw.own.skins is System.Collections.IList))) ? raw.own.skins : new List<object>());float nch=0;foreach(var id in ro){if(((((typeof_(id) == "string" && jt((new JRegex(@"^m_","")).test(id))) && jt(SKINS[id])) && SKINS[id].src == "oldms") && !jt(S.own.skins.Contains(id)))){S.own.skins.Add(id);nch++;(window.__v401rest=jor(window.__v401rest,new List<object>())).Add(id);}}if(jt(isObj(raw.skin))){foreach(var (ch,sid) in Obj_entries(raw.skin)){if((((((typeof_(sid) == "string" && jt((new JRegex(@"^m_","")).test(sid))) && jt(SKINS[sid])) && SKINS[sid].ch == ch) && jt(S.own.skins.Contains(sid))) && (!jt(S.skin[ch]) || S.skin[ch] == ""))){S.skin[ch]=sid;nch++;}}}if(jt(nch)){save();}}catch(System.Exception e){console.error("v401 ms restore",e);}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{try{v401MsMigrate();}catch(System.Exception e){console.error("v401 ms migrate",e);}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
