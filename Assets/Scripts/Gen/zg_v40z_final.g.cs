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
        public static void __init_zg_v40z_final_js()
        {
            try{/*CALL*/()=>{try{var raw=jor(rawSave(),new JO{});var ro=jor(raw.own,new JO{});void fix(string key,float reg){var cur=(jt((S.own[key] is System.Collections.IList)) ? S.own[key] : new List<object>());var add=((jt((ro[key] is System.Collections.IList)) ? ro[key] : new List<object>())).WhereL((id)=>((typeof_(id) == "string" && jt(reg(id))) && !jt(cur.Contains(id))));S.own[key]=cur.ConcatL(add);}fix("skins",(id)=>(!(!jt(SKINS[id])) && !jt(V40_PRE.sk.has(id))));fix("frames",(id)=>(!(!jt(FRMAP[id])) && !jt(V40_PRE.fr.has(id))));fix("badges",(id)=>(!(!jt(BADGES[id])) && !jt(V40_PRE.bd.has(id))));if(jt(raw.prof)){if(((jt(raw.prof.frame) && jt(S.own.frames.Contains(raw.prof.frame))) && jt(FRMAP[raw.prof.frame]))){S.prof.frame=raw.prof.frame;}if(jt((raw.prof.badges is System.Collections.IList))){var b=jslice(raw.prof.badges.WhereL((x)=>S.own.badges.Contains(x)),0,2);if(jt(jlen(b))){S.prof.badges=b;}}if((typeof_(raw.prof.banner) == "string" && jt(S.own.banners.Contains(raw.prof.banner)))){S.prof.banner=raw.prof.banner;}}if(jt(isObj(raw.skin))){foreach(var (ch,sid) in Obj_entries(raw.skin)){if((((typeof_(sid) == "string" && jt(SKINS[sid])) && jt(S.own.skins.Contains(sid))) && !jt(S.skin[ch]))){S.skin[ch]=sid;}}}var V40_CH=new O_V40_CH{h=new string[]{"arthur"},k=new string[]{"drowned"}};foreach(var sd in new string[]{"h","k"}){if((jt(raw.unl) && jt((raw.unl[sd] is System.Collections.IList)))){foreach(var id in raw.unl[sd]){if(((jt(V40_CH[sd].Contains(id)) && jt(((sd == "h" ? HMAP : KMAP))[id])) && !jt(S.unl[sd].Contains(id)))){S.unl[sd].Add(id);}}}}if(jt(raw.sel)){if((jt(raw.sel.h) && jt(S.unl.h.Contains(raw.sel.h)))){S.sel.h=raw.sel.h;}if((jt(raw.sel.k) && jt(S.unl.k.Contains(raw.sel.k)))){S.sel.k=raw.sel.k;}}if(jt((raw.notes is System.Collections.IList))){foreach(var id in raw.notes){if(((typeof_(id) == "string" && jt(NOTEMAP[id])) && !jt(S.notes.Contains(id)))){S.notes.Add(id);}}}if(jt(isObj(raw.mast))){foreach(var (id,m) in Obj_entries(raw.mast)){if(((((jt(HMAP[id]) || jt(KMAP[id])) && jt(isObj(m))) && typeof_(m.lvl) == "number") && (!jt(S.mast[id]) || S.mast[id].lvl < m.lvl))){S.mast[id]=new JO{{"xp",Mathf.Max(0,((int)(m.xp)))},{"lvl",clamp(Mathf.Floor(m.lvl),0,MAST_MAX)}};}}}}catch(System.Exception e){console.error("v40 restore",e);}try{v40Migrate();}catch(System.Exception e){console.error("v40 migrate",e);}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{setTimeout(()=>{try{v40ShowPops();}catch(System.Exception e){}},950);}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
