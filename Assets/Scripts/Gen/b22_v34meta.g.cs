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
        // [b22_v34meta.js]
        public static List<string> HOUSE_NOTES=new List<string>{"n16","n17","n18","n19","n20"};
        public static void __init_b22_v34meta_js()
        {
            try{PASS2_FREE[23]=PASS2_FREE[25];}catch(Exception _ex){Debug.LogException(_ex);}
            try{PASS2_FREE[MUS_PASS_TIER]=new JO{{"ch","musashi"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{NOTES.Add(new JO{{"id","n16"},{"house",1},{"t","Дневник Винслоу: март 1985"},{"b","Купил старый дом на холме за Brunville — три этажа скрипа и сквозняков. Риелтор отводил глаза и сбавлял цену. Неважно. В кабинете будет чертёжная, на чердаке — мастерская. Первый аниматроник родится здесь, а не на заводе."}},new JO{{"id","n17"},{"house",1},{"t","Чертёж: проект «Кукла», лист 4 из 9"},{"b","Корпус — фарфор, суставы на пружинах. Глаза: камеры, ночной режим. Голосовой модуль: запись голоса дочери, 11 минут. Пометка карандашом на полях: «Чтобы ей не было страшно в темноте. Чтобы она никогда не была одна»."}},new JO{{"id","n18"},{"house",1},{"t","Письмо из школы (1991)"},{"b","Уважаемый мистер Винслоу! Ваша дочь снова рассказывала классу, что кукла в её комнате по ночам разговаривает с ней — вашим голосом. Девочка почти не спит. Просим вас зайти к школьному психологу. С уважением, классный руководитель."}},new JO{{"id","n19"},{"house",1},{"t","Дневник Винслоу: октябрь 1993"},{"b","Детскую я запер. Куклы на полке всё равно поворачивают головы к двери. Всё, что осталось от проекта, — в комнате на чердаке, под кодовым замком. Код — год, когда всё началось. Если со мной что-то случится, пусть дом молчит."}},new JO{{"id","n20"},{"house",1},{"t","Записка на двери чердака"},{"b","Не поднимайтесь на чердак после полуночи. Там под простынями лежат запчасти — руки, маски, пружины. Утром они лежат не так, как вечером. Будто что-то пытается собрать себя заново."}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(NOTES,(n)=>NOTEMAP[n.id]=n);}catch(Exception _ex){Debug.LogException(_ex);}
            try{LORE.Add(new JO{{"t","Дом Винслоу"},{"p",new string[]{"На окраине Brunville, на холме за старой железной дорогой, стоит трёхэтажный дом Артур Винслоу. Здесь, в кабинете на первом этаже и в мастерской на чердаке, родились первые чертежи аниматроников Windup Wonderland.","После 1993 года дом опечатали вместе с центром. Соседи говорят, что по ночам в окнах детской горит свет, а на чердаке кто-то работает отвёрткой.","Код от запертой комнаты на чердаке спрятан в записках Винслоу. Комната открывается и сама — когда в доме снова появляется питание."}}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
