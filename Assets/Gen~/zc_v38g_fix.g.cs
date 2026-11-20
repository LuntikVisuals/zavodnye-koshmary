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
        // [zc_v38g_fix.js]
        public static string ARIMA_ID="x_springtrap_arima";
        // [zc_v38g_fix.js]
        public static float ARIMA_REFUND=1200;
        // [zc_v38g_fix.js]
        public static float wwArimaPassClaimed()
        {
bool c(O_pass p)=>jand(jand((jt(isObj(p)) && p.season == 1),(p.cg is System.Collections.IList)),p.cg.Contains(45));
return jor(c(S.pass),c(jand(S.passHist,S.passHist[1])));
        }
        // [zc_v38g_fix.js]
        public static void wwArimaFix()
        {
if((!jt(S) || !jt(SKINS[ARIMA_ID]))){return;}
var own=S.own.skins.Contains(ARIMA_ID);var claimed=wwArimaPassClaimed();
if(!jt(S.fix374)){var shopRec=jand((S.shop.bought is System.Collections.IList),S.shop.bought.Contains("sk:" + ARIMA_ID));if((!jt(claimed) && (jt(own) || jt(shopRec)))){S.coins+=ARIMA_REFUND;S.own.skins=S.own.skins.WhereL((x)=>x != ARIMA_ID);if(S.skin.springtrap == ARIMA_ID){/*DELETE*/S.skin.springtrap;}S.fix374=2;setTimeout(()=>{try{toast("«Арима Спрингтрап» теперь только в Сезоне 2 (ур. 45). Возвращено " + ARIMA_REFUND + " монет",4500);updCoins();}catch(System.Exception e){}},1500);}else {S.fix374=1;}}
if((jt(claimed) && !jt(S.own.skins.Contains(ARIMA_ID)))){S.own.skins.Add(ARIMA_ID);}
        }
        public static void __init_zc_v38g_fix_js()
        {
            try{/*CALL*/()=>{try{var raw=jor(rawSave(),new JO{});var ro=jor(raw.own,new JO{});void fix(string key,float reg){var cur=(jt((S.own[key] is System.Collections.IList)) ? S.own[key] : new List<object>());var add=((jt((ro[key] is System.Collections.IList)) ? ro[key] : new List<object>())).WhereL((id)=>(jt(reg[id]) && !jt(cur.Contains(id))));S.own[key]=cur.ConcatL(add).WhereL((id)=>reg[id]);}fix("skins",SKINS);fix("frames",FRMAP);fix("badges",BADGES);if(jt(raw.prof)){if((jt(raw.prof.frame) && jt(S.own.frames.Contains(raw.prof.frame)))){S.prof.frame=raw.prof.frame;}if(jt((raw.prof.badges is System.Collections.IList))){S.prof.badges=jslice(raw.prof.badges.WhereL((b)=>S.own.badges.Contains(b)),0,2);}}if((jt(raw.skin) && typeof_(raw.skin) == "object")){foreach(var (ch,sid) in Obj_entries(raw.skin)){if(((jt(SKINS[sid]) && jt(S.own.skins.Contains(sid))) && !jt(S.skin[ch]))){S.skin[ch]=sid;}}}S.fix374=(typeof_(raw.fix374) == "number" ? raw.fix374 : 0);}catch(System.Exception e){console.error("v38 own fix",e);}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(jt(SKINS[ARIMA_ID])){SKINS[ARIMA_ID].src="pass";/*DELETE*/SKINS[ARIMA_ID].price;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{try{wwArimaFix();}catch(System.Exception e){console.error(e);}}catch(Exception _ex){Debug.LogException(_ex);}
            try{save();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
