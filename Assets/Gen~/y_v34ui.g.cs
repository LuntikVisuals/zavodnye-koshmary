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
        // [y_v34ui.js] patch 1
        public static void setupButtons__1(float role)
        {
var ch=((jt(G) && jt(G.you)) ? G.you.ch : null);
if(((role == "k" && jt(ch)) && ch.id == "ryuk")){var keep=BTN_ROLE.k;BTN_ROLE.k=BTN_ROLE.kr;try{setupButtons__0(role);}finally{BTN_ROLE.k=keep;}return;}
setupButtons__0(role);
        }
        // [y_v34ui.js] patch 1
        public static void updateButtons__1()
        {
updateButtons__0();
if((!jt(G) || G.role != 'k')){return;}
var Y=G.you;
if(!jt(isRyuk(Y))){return;}
void set(string id,string label,float cd,float off,float hot){var el=S_(id);var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));}
set("b3",(Y.flyT > 0 ? "Полёт " + Mathf.Ceil(Y.flyT) + " с" : "Полёт"),(float)Y.powCd / Y.ch.pow.cd,(Y.powCd > 0 || Y.flyT > 0),(Y.powCd <= 0 && Y.flyT <= 0));
set("b5",(Y.ryAct == "apple" ? "Ем…" : (jt(Y.str1) ? "Сила 1!" : "Яблоко")),((float)(jor(Y.powCd2,0))) / Y.ch.pow2.cd,jor((jor(Y.powCd2,0)) > 0,Y.str1),Y.str1);
var tg=((jor(Y.powCd3,0)) <= 0 ? ryBookTarget(Y) : null);
set("b6",(Y.ryAct == "book" ? "Пишу…" : (jt(tg) ? "Тетрадь: " + tg.ch.name : "Тетрадь")),((float)(jor(Y.powCd3,0))) / Y.ch.pow3.cd,((jor(Y.powCd3,0)) > 0 || !jt(tg)),!(!jt(tg)));
        }
        // [y_v34ui.js] patch 1
        public static string v31KillerStatus__1(Ent Y)
        {
if(!jt(isRyuk(Y))){return v31KillerStatus__0(Y);}
string cd(float v)=>(v > 0 ? Mathf.Ceil(v) + " с" : "готов");
return ((Y.flyT > 0 ? "Полёт " + Mathf.Ceil(Y.flyT) + " с" : "Полёт: " + cd(Y.powCd))) + " · " + ((jt(Y.str1) ? "«Сила 1» — следующий удар роняет" : "Яблоко: " + cd(Y.powCd2))) + " · Тетрадь: " + cd(Y.powCd3) + ((ryRageOf(Y) >= RY.RAGE_X ? " · ЯРОСТЬ: видишь всех" : ""));
        }
        // [y_v34ui.js]
        public static string descHTML__0(Ch ch)
        {
if(jt(ch.quote)){var q="Его девиз: «" + ch.quote + "»";return (jrep(ch.desc,q,"")).Trim() + "<div style=\"margin-top:5px;font-style:italic;color:#ffe9b0;border-left:2px solid #c8a050;padding-left:6px\">«" + ch.quote + "»<span style=\"font-style:normal;color:#b8a070;font-size:10px\"> — девиз</span></div>";}
return ch.desc;
        }
        // [y_v34ui.js] patch 1
        public static void renderShop__1()
        {
renderShop__0();
if((shopTab != "chars" || !jt(animeOn()))){return;}
var g=S_("shopGrid");
var own=S.unl.h.Contains("musashi");
var j=el("div","it" + ((jt(own) ? " on" : "")),"<div class=\"nm\">Musashi</div><div>Выживший «Боец» — " + ((jt(own) ? "уже твой." : "Награда пропуска Сезон 2, ур. " + MUS_PASS_TIER + " (бесплатная линия).")) + "</div>");
var c=mkCv(96);
portrait(c,"s","musashi",new JO{{"noTag",1}});
j.prepend(c);
if(!jt(own)){j.onclick=(_e)=>{AU.click();openPass();};}
g.appendChild(j);
        }
        // [y_v34ui.js] patch 2
        public static void startNight__2()
        {
if((!jt(chVisible(S.sel.k)) || !jt(S.unl.k.Contains(S.sel.k)))){S.sel.k="chorist";}
{startNight__1();return;}
        }
        // [y_v34ui.js] patch 2
        public static void openLobby__2()
        {
if(!jt(chVisible(S.sel.k))){S.sel.k="chorist";}
openLobby__1();
        }
        // [y_v34ui.js] patch 1
        public static void ensureAnimeLore__1()
        {
var was=_animeLore;
ensureAnimeLore__0();
if((!jt(was) && jt(_animeLore))){LORE.Add(new JO{{"t","Бог смерти"},{"p",new[]{RYUK_DESC,"Ему скучно. Он ест яблоки, летает над крышами павильона и иногда открывает чёрную тетрадь. Тем, кому удаётся вырваться из его когтей, ещё долго мерещатся его глаза.","<span class=\"lq\">Фан-трибьют. " + RYUK_CREDIT + " Рисунок оригинальный.</span>"}}});}
        }
        public static void __init_y_v34ui_js()
        {
            try{BTN_ROLE.kr=new O_kr{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","wing","Полёт"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","apple","Яблоко"},b6=new List<string>{"pow3","book","Тетрадь"}};}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
