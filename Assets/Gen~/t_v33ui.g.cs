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
        // [t_v33ui.js]
        public static float _v33Last=-1;
        // [t_v33ui.js]
        public static object _v33Anime=animeOn();
        // [t_v33ui.js] patch 1
        public static void screenTick__1(float t, float dt)
        {
screenTick__0(t,dt);
var now=JDate.now();var sec=Mathf.Floor(now / 1000f);
if(sec == _v33Last){return;}
_v33Last=sec;
jeach(document.querySelectorAll(".cdlive"),(e)=>{e.textContent=fmtLeft(jnum(e.dataset.end) - now);});
jeach(document.querySelectorAll(".cddays"),(e)=>{e.textContent=ruDays(Mathf.Max(1,Mathf.Ceil(((float)(jnum(e.dataset.end) - now)) / DAYMS)));});
var a=animeOn();
if((a != _v33Anime || (jt(S.pass) && S.pass.season != seasonIdx()))){_v33Anime=a;checkSeason();if((typeof_(mode) != "undefined" && mode != "game")){if(mode == "menu"){renderMenuV3();}else {refreshScreen();}}}
        }
        // [t_v33ui.js]
        public static void mangaSel()
        {
var on=animeOn();
jeach(new string[]{"sMangaL","sMangaRow"},(id)=>((S_(id)).classList).toggle("hidden",!jt(on)));
((S_("sMangaOn")).classList).toggle("on",!(!jt(S.set.manga)));
((S_("sMangaOff")).classList).toggle("on",!jt(S.set.manga));
lobMangaSel();
        }
        // [t_v33ui.js]
        public static void lobMangaSel()
        {
var on=animeOn();
((S_("lobMangaW")).classList).toggle("hidden",!jt(on));
((S_("lobManga")).classList).toggle("on",!(!jt(S.set.manga)));
(S_("lobManga")).textContent=(jt(S.set.manga) ? "Манга ✓" : "Манга");
        }
        // [t_v33ui.js] patch 1
        public static void openLobby__1()
        {
if(!jt(chVisible(S.sel.h))){S.sel.h="marina";}
openLobby__0();
lobMangaSel();
        }
        // [t_v33ui.js]
        public static bool _animeLore=false;
        // [t_v33ui.js]
        public static void ensureAnimeLore__0()
        {
if((jt(_animeLore) || !jt(animeOn()))){return;}
_animeLore=true;
LORE.Add(new JO{{"t","Аниме-павильон"},{"p",new[]{"В дальнем конце парка стоял павильон, который так и не успели открыть: деревня ниндзя из фанерных домиков, храм с искусственной сакурой и красными мостиками, причал с драккаром, датская ферма, разрушенный форт и поле битвы из папье-маше.","После закрытия Windup Wonderland свет в павильоне включался сам по себе — и каждый раз по аллее фонарей проходила одна и та же тихая фигура.","<span class=\"lq\">" + ANIME_MAP_CREDIT + "</span>"}}},new JO{{"t","Странствующий мечник"},{"p",new[]{MUSASHI_DESC,"Он не чинит генераторы и не носит фонарь. Он просто стоит рядом с теми, кто чинит, — и ждёт, когда из темноты выйдет противник.","<span class=\"lq\">" + VAGABOND_CREDIT + "</span>"}}});
        }
        // [t_v33ui.js] patch 1
        public static void startNight__1()
        {
if(!jt(chVisible(S.sel.h))){S.sel.h="marina";}
if((S.set.map == "anime" && !jt(animeOn()))){S.set.map="rot";}
{startNight__0();return;}
        }
        public static void __init_t_v33ui_js()
        {
            try{/*CALL*/()=>{var st=document.createElement("style");st.textContent=".teaser{flex:0 0 232px;height:168px;position:relative;border-radius:10px;overflow:hidden;border:2px solid #000;box-shadow:0 0 0 2px #e8d8c0,0 0 14px rgba(255,90,60,.45);cursor:pointer;margin-left:8px;align-self:flex-end}" + ".teaser canvas{position:absolute;inset:0;width:100%;height:100%}" + ".teaser .ttl{position:absolute;left:0;right:0;top:6px;text-align:center;font:900 17px/1 Impact,\"Arial Black\",sans-serif;color:#fff;letter-spacing:.5px;text-shadow:-2px -2px 0 #000,2px -2px 0 #000,-2px 2px 0 #000,2px 2px 0 #000,0 0 8px #000}" + ".teaser .tsub{position:absolute;left:4px;right:4px;bottom:5px;text-align:center;font-size:11px;line-height:1.25;color:#fff;background:rgba(0,0,0,.62);border-radius:6px;padding:3px 4px}" + ".teaser .tsub b{color:#ffcf6a}.teaser .cdlive{font-family:monospace;color:#ffd8c0}";document.head.appendChild(st);}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sMangaOn")).addEventListener("click",()=>{S.set.manga=true;save();AU.click();mangaSel();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sMangaOff")).addEventListener("click",()=>{S.set.manga=false;save();AU.click();mangaSel();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobManga")).addEventListener("click",()=>{S.set.manga=!jt(S.set.manga);save();AU.click();lobMangaSel();toast((jt(S.set.manga) ? "Режим «Манга»: чёрно-белая тушь, растр и звукоподражания" : "Обычная картинка"),1400);});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
