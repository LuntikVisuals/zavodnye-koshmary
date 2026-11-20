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
        // [zg_v40a_chars.js]
        public static string ARTHUR_DESC="Артур Винслоу построил Windup Wonderland своими руками — от первой карусели до труб аквапарка. Он не убийца. На закрытом испытании аквапарка он бросился спасать ночного техника, не зная, что тот виновен в смерти сына священника, и «Утопленник» раздавил ему руку. Руку заменили железной, а аквапарк Артур законсервировал, так и не открыв. Но вина держит крепче любых болтов: душа Артура привязана к парку. Каждую ночь он возвращается, чтобы разрушить то, что построил.";
        // [zg_v40a_chars.js]
        public static string DROWNED_DESC="Утопленник — робот-аниматроник, талисман аквапарка Windup Wonderland: весёлый водолаз в медном шлеме, который должен был махать детям у горок. Аквапарк так и не открылся. На закрытом ночном испытании он утащил под воду ночного техника — того самого, кто когда-то поспорил с сыном священника на двести долларов у пасти 001. Это была расплата. С тех пор корпус проржавел, шлем помутнел, а в бассейнах по ночам что-то булькает. Он ждёт в воде. Он помнит каждый всплеск.";
        // [zg_v40a_chars.js]
        public static O_MS_THEME MS_THEME=new O_MS_THEME{marina=new string[]{"Гроза","storm","#24344a","#7fd0ff","#bfefff"},artem=new string[]{"Неон","circuit","#141a2a","#3affd8","#aaffee"},lida=new string[]{"Сакура","bloom","#4a2a3a","#ffb0d0","#ffe0ee"},gleb=new string[]{"Пламя","flame","#3a1a10","#ff8a2a","#ffd27a"},ksenia=new string[]{"Иней","frost","#22344a","#bfe8ff","#e8fbff"},pavel=new string[]{"Звездочёт","star","#141838","#ffd24a","#fff2b0"},rosa=new string[]{"Шиповник","bloom","#3a1018","#ff4a6a","#ffc0c8"},cassidy=new string[]{"Закат","flame","#3a2010","#ffb040","#ffe0a0"},priest=new string[]{"Свет","light","#2a2418","#ffe8a0","#fffbe8"},musashi=new string[]{"Буря клинков","storm","#1a2028","#dfe8ff","#ffffff"},jason=new string[]{"Тень","shadow","#101016","#8a7aff","#c8c0ff"},arthur=new List<string>{"Чертёж","circuit","#14284a","#7fb8ff","#d0e8ff"},chorist=new List<string>{"Реквием","star","#1a1030","#c08aff","#eedcff"},huntsman=new string[]{"Чаща","bloom","#14301a","#7fe07a","#d8ffd0"},announcer=new List<string>{"Помехи","circuit","#10200f","#6aff6a","#d0ffd0"},midnight=new List<string>{"Затмение","shadow","#08080e","#5a6aff","#b0c0ff"},moloch=new List<string>{"Магма","flame","#2a0a06","#ff4a1a","#ffb07a"},springtrap=new string[]{"Тлен","shadow","#1a2014","#a8e05a","#e0ffb0"},freddy=new List<string>{"Шоу кошмаров","star","#2a1808","#ffc040","#fff0c0"},hippo86=new string[]{"Болото","abyss","#14281e","#5ad0a0","#c8fff0"},catdog=new string[]{"Химера","flame","#24102e","#d06aff","#f0c8ff"},spinner=new string[]{"Шёлк","frost","#202028","#e8e8ff","#ffffff"},grimy=new string[]{"Слизь","abyss","#142a10","#9aff4a","#e0ffc0"},dolly=new string[]{"Фарфор","frost","#3a2a34","#ffc8e0","#fff0f6"},ryuk=new string[]{"Яблоко","shadow","#140a10","#ff3a4a","#ffb0b8"},michael=new string[]{"Безмолвие","shadow","#16181c","#c8ccd8","#ffffff"},ennard=new List<string>{"Провода","circuit","#181420","#ff6aa0","#ffd0e0"},mikami=new List<string>{"Тетрадь","shadow","#0e0e12","#e8e8ea","#ffffff"},krik=new List<string>{"Эхо крика","storm","#1a1a22","#ff5a5a","#ffd0d0"},suzuya=new List<string>{"Шов","bloom","#2a1420","#ff7ab0","#ffd8ea"},e001=new List<string>{"Ядро","circuit","#200a0a","#ff3a3a","#ffc0a0"},pierre=new List<string>{"Арлекин","star","#201028","#ff8ad8","#ffe0f4"},jester=new List<string>{"Маскарад","star","#24122e","#ffd040","#fff0b0"},echo=new List<string>{"Нити","frost","#1e2230","#9fe8ff","#e8fbff"},drowned=new string[]{"Бездна","abyss","#0a1a24","#3affd8","#c8fff4"}};
        // [zg_v40a_chars.js]
        public static List<string> MS_DEF=new List<string>{"Мейнстоун","shadow","#141418","#c8c0ff","#ffffff"};
        // [zg_v40a_chars.js]
        public static float msThemeName(string id)
        {
return (jor(MS_THEME[id],MS_DEF))[0];
        }
        public static void __init_zg_v40a_chars_js()
        {
            try{NEWK.drowned=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(STARS,new JO{{"arthur",3},{"drowned",3}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
