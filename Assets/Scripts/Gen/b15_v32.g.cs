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
        // [b15_v32.js]
        public static string PRIEST_STORY="Священник по имени Maxim проживал в церкви 3 года, сейчас ему 25, он не бреется. Светловолосый. Он искренне верит в Бога. У него была семья, и его сын всегда мечтал пойти в парк Windup Wonderland.";
        // [b15_v32.js]
        public static string PRIEST_QUOTE="«Это была его мечта, но я нищий священник… Я не мог себе этого позволить. Однажды мой сын с матерью пошли на день рождения подруги в тот парк, и таинственным образом мой сын засунул голову в пасть аниматроника под названием 001. После этого его убрали. После этого моя верующая жена повесилась, когда я был на исповеди… Мне нечего сказать. Но я приду туда не за местью, а чтобы показать свет людям, которые войдут туда.»";
        public static void __init_b15_v32_js()
        {
            try{LORE.Add(new JO{{"t","Священник"},{"p",new[]{PRIEST_STORY,"<span class=\"lq\">" + PRIEST_QUOTE + "</span>"}}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
