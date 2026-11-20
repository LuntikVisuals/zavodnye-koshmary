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
        // [b20_v37.js]
        public static string KRIK_DESC="Никто не знает, кто под маской. В октябре 1993 года по Brunville пошли звонки: голос в трубке спрашивал детей про их любимые фильмы ужасов, а потом в заброшенном Windup Wonderland видели фигуру в чёрном балахоне с бледной кричащей маской. Говорят, это просто фанат страшилок, который решил устроить своё кино. Только кино не заканчивается, пока он не скажет «стоп».";
        // [b20_v37.js]
        public static string SUZUYA_DESC="Худой парень с заплатками-швами на лице и заколками в волосах. Вырос в подвалах, где никто не объяснял, что больно, а что нет. В парк пришёл «поиграть» с аниматрониками, но играть интереснее с людьми. Кидает кровавые кинжалы и весело скачет вслед, пока у жертвы кончается кровь. Смеётся, даже когда ранен.";
        // [b20_v37.js]
        public static string E001_DESC="Самый первый эндоскелет Артур Винслоу, прототип 1985 года с инвентарным номером «001». Лёгкий, без костюма, бегает как человек. Тот самый, о котором говорит Father Maxim. Его вытащили из подсобки, но доделать не успели.";
        // [b20_v37.js]
        public static string PIERRE_DESC="Пьер Микликанто всю жизнь отдал кухне Windup Wonderland: ни одного плохого отзыва, три звезды Michelin, работал без выходных. Когда парк закрылся, а Винслоу пропал, Пьер стал фермером и выращивал свёклу и грибы. Но что-то тянет его обратно, к большому котлу на старой кухне.";
        // [b20_v37.js]
        public static string KRIK_CREDIT="Вдохновлено Scream (фильмы «Крик»). Маска, имя и рисунок в игре оригинальные; это не официальная маска Ghostface.";
        // [b20_v37.js]
        public static string SUZUYA_CREDIT="Вдохновлено Tokyo Ghoul (Суи Исида): дань персонажу Suzuya Juuzou. Рисунок, история и умения в игре оригинальные.";
        // [b20_v37.js]
        public static string ARIMA_CREDIT="Вдохновлено Tokyo Ghoul (Суи Исида): дань Arima Kishou. Рисунок, меч и реплики оригинальные (озвучка синтезирована и обработана, без пения).";
        public static void __init_b20_v37_js()
        {
            try{jeach(new string[]{"krik","suzuya","e001"},(id)=>{KMAP[id]=KILLERS.Find1((k)=>k.id == id);NEWK[id]=1;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(STARS,new JO{{"krik",3},{"suzuya",4},{"e001",2},{"pierre",3}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{for(var i=jlen(TEASERS) - 1;i >= 0;i--){if(jt((new string[]{"t001","tpierre","tghoul"}).Contains(TEASERS[i].id))){TEASERS.Splice(i,1);}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(DEF_SAVE.stats,new JO{{"krikGift",0},{"calls",0},{"scares",0},{"daggers",0},{"dagHits",0},{"pulls",0},{"soups",0},{"ingr",0},{"cauldBreak",0},{"knives",0}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
