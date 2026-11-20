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
        // [zg_v401_pass.js]
        public static float V401_S4_IDX=3;
        // [zg_v401_pass.js]
        public static float V401_GOLD_S4=3000;
        // [zg_v401_pass.js]
        public static float V401_GOLD_REFUND=2000;
        // [zg_v401_pass.js] (redefined)
        public static float wwGoldPrice()
        {
return (seasonIdx() == V401_S4_IDX ? V401_GOLD_S4 : V39_GOLD_PRICE);
        }
        // [zg_v401_pass.js]
        public static float v401GoldRefund()
        {
var V=V40();
if(!jt(isObj(V.v401))){V.v401=new O_v401{};}
var W=V.v401;
if(jt(W.goldRefund)){return W.goldRefund;}
var bought=!(!(((jt(S.pass) && S.pass.season == V401_S4_IDX) && jt(S.pass.gold))));
var r=new O_r{at=JDate.now(),amt=(jt(bought) ? V401_GOLD_REFUND : 0)};
if(jt(bought)){S.coins=(((int)(S.coins))) + V401_GOLD_REFUND;V40_POPS.Add(new[]{"ВОЗВРАТ ЗА «ЗОЛОТУЮ» ЛИНИЮ","«Золотая» линия Сезона 4 теперь стоит 3000 монет. Ты купил её за 5000 — возвращаем разницу.",new[]{new JO{{"c",V401_GOLD_REFUND}}}});}
W.goldRefund=r;
save();
return r;
        }
        public static void __init_zg_v401_pass_js()
        {
            try{try{window.WW39.wwGoldPrice=wwGoldPrice;}catch(System.Exception e){}}catch(Exception _ex){Debug.LogException(_ex);}
            try{try{v401GoldRefund();}catch(System.Exception e){console.error("v401 gold refund",e);}}catch(Exception _ex){Debug.LogException(_ex);}
            try{STARS.michael=4;}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
