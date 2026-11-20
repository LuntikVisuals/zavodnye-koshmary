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
        // [b16_v33.js]
        public static double ANIME_DATE=JDate.UTC(2026,9,16,20,0,0,0);
        // [b16_v33.js]
        public static double HALLO_START=(new JDate(2026,9,1,0,0,0,0)).getTime();
        // [b16_v33.js]
        public static object ANIME_DEBUG=/*CALL*/()=>{try{var dbg=jor((location.protocol == "file:" && !jt((new JRegex(@"android_asset","")).test(location.href))),(new JRegex(@"^(localhost|127\.0\.0\.1)$","")).test(location.hostname));return;}catch(System.Exception e){return;}}();
        // [b16_v33.js]
        public static Dictionary<string,float> ANIME_CHARS=new Dictionary<string,float>{{"musashi",1}};
        // [b16_v33.js]
        public static bool chVisible(string id)
        {
if((!jt(ANIME_CHARS[id]) || jt(animeOn()))){return true;}
try{return !(!(((jt(S) && jt(S.unl)) && (jt((jor(S.unl.h,new List<object>())).Contains(id)) || jt((jor(S.unl.k,new List<object>())).Contains(id))))));}catch(System.Exception e){return false;}
        }
        // [b16_v33.js]
        public static string MUSASHI_DESC="Странствующий мечник. Говорят, он забрёл в павильон парка, приняв темноту за ещё одного противника. Вместо стального меча у него деревянный боккэн — вырезанный из весла. Генераторы для него — чужое дело, фонарь он не носит, а подобранное считает лишним грузом: только боккэн, дыхание и шаг.";
        // [b16_v33.js]
        public static string VAGABOND_CREDIT="Миямото Мусаси в образе из манги Vagabond; права на Vagabond принадлежат Такэхико Иноуэ.";
        // [b16_v33.js]
        public static string ANIME_MAP_CREDIT="Локации вдохновлены Naruto (М. Кисимото), Berserk (К. Миура), Vinland Saga (М. Юкимура), Vagabond (Т. Иноуэ).";
        // [b16_v33.js]
        public static string creditText__0()
        {
return CREDIT_TEXT + ((jt(animeOn()) ? " " + VAGABOND_CREDIT + " " + ANIME_MAP_CREDIT + " Все рисунки — оригинальные, нарисованы кодом." : ""));
        }
    }
}
