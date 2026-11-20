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
        // [z9c_shopfix.js]
        public static O_PREV PREV=new O_PREV{cache=new Dictionary<object,object>(),warm=false};
        // [z9c_shopfix.js]
        public static string prevKey(float sk, float s)
        {
return sk + "|" + s;
        }
        // [z9c_shopfix.js]
        public static bool prevAnimated(float sk)
        {
var k=SKINS[sk];
return !(!(((jt(k) && jt(k.fx)) && k.fx != "rust")));
        }
        // [z9c_shopfix.js]
        public static float prevFxBase(float sk, float size)
        {
var key="NF|" + sk + "|" + size;
var b=PREV.cache.get(key);
if(!jt(b)){b=document.createElement("canvas");b.width=b.height=size;var f=skinPortraitFX;skinPortraitFX=()=>{};try{drawRewardIcon(b,new JO{{"sk",sk}},0);}finally{skinPortraitFX=f;}PREV.cache.set(key,b);}
return b;
        }
        // [z9c_shopfix.js]
        public static void prevFxFrame(El c, float sk, float t)
        {
var k=SKINS[sk];
var b=prevFxBase(sk,c.width);
var x=c.getContext("2d");
x.clearRect(0,0,c.width,c.height);
x.drawImage(b,0,0);
try{var chx=skinnedCh(k.ch,sk);skinPortraitFX(x,chx.fx,c.width,c.height,t,chx);}catch(System.Exception e){}
        }
        // [z9c_shopfix.js]
        public static float prevBase(float sk, float size)
        {
var key=prevKey(sk,size);
var b=PREV.cache.get(key);
if(!jt(b)){b=document.createElement("canvas");b.width=b.height=size;drawRewardIcon(b,new JO{{"sk",sk}},1.2f);PREV.cache.set(key,b);}
return b;
        }
        // [z9c_shopfix.js] patch 2
        public static float rewardCanvas__2(O_r r, float size)
        {
if((((jt(r) && jt(r.ch)) && !jt(r.sk)) && jt(PREV.inShop))){var c=mkCv(jor(size,96));portrait(c,(jt(HMAP[r.ch]) ? "s" : "k"),r.ch,new JO{{"noTag",1}});return c;}
if(((!jt(r) || !jt(r.sk)) || !jt(SKINS[r.sk]))){return rewardCanvas__1(r,size);}
var s=jor(size,96);
var c=mkCv(s);
var b=prevBase(r.sk,s);
c.getContext("2d").drawImage(b,0,0,c.width,c.height);
if(jt(prevAnimated(r.sk))){ANIMS.Add(new JO{{"cv",c},{"lazy",1},{"fn",(t)=>prevFxFrame(c,r.sk,t)}});}
return c;
        }
        // [z9c_shopfix.js] patch 1
        public static void regAnim__1(Cv cv, float fn)
        {
ANIMS=ANIMS.WhereL((a)=>a.cv != cv);
{regAnim__0(cv,fn);return;}
        }
        // [z9c_shopfix.js]
        public static bool prevClipOK(Cv cv, float r)
        {
var g=cv.closest("#shopGrid,.grid,#passTrack");
if(!jt(g)){return true;}
var q=g.getBoundingClientRect();
return (((r.bottom > q.top && r.top < q.bottom) && r.right > q.left) && r.left < q.right);
        }
        // [z9c_shopfix.js] (redefined)
        public static void screenTick__0(float t, float dt)
        {
animT-=dt;
if(animT > 0){return;}
animT=(mode == "shop" ? 1 / 30f : 1 / 15f);
ANIMS=ANIMS.WhereL((a)=>a.cv.isConnected);
var vw=innerWidth;var vh=innerHeight;
var vis=new List<object>();
foreach(var a in ANIMS){var r=a.cv.getBoundingClientRect();if(((((r.width <= 0 || r.bottom < 0) || r.top > vh) || r.right < 0) || r.left > vw)){continue;}if(!jt(prevClipOK(a.cv,r))){continue;}if(jt(a.lazy)){vis.Add(a);}else {a.fn(t);}}
if(jt(jlen(vis))){var end=now() + ((PREV.busyUntil > now() ? 0 : 5));float n=0;PREV.rr=(jor(PREV.rr,0)) % jlen(vis);while(n < jlen(vis)){var a=vis[(int)((PREV.rr + n) % jlen(vis))];a.fn(t);n++;if(now() > end){break;}}PREV.rr+=n;}
        }
        // [z9c_shopfix.js]
        public static void prevWarm()
        {
if(jt(PREV.warm)){return;}
PREV.warm=true;
var list=(Obj_values(SKINS).WhereL((s)=>s.src == "shop")).SelectL((s)=>s.id);
try{foreach(var o in dailyOffers()){if(jt(o.sk)){list.Unshift(o.sk);}}}catch(System.Exception e){}
float i=0;
void step(){var end=now() + 6;while((i < jlen(list) && now() < end)){try{prevBase(list[i],96);if(jt(prevAnimated(list[i]))){prevFxBase(list[i],96);}}catch(System.Exception e){}i++;}if(i < jlen(list)){setTimeout(step,16);}}
setTimeout(step,0);
        }
        // [z9c_shopfix.js] patch 4
        public static void renderShop__4()
        {
ANIMS=ANIMS.WhereL((a)=>a.cv.isConnected);
prevWarm();
PREV.inShop=1;
PREV.busyUntil=now() + 120;
try{{renderShop__3();return;}}finally{PREV.inShop=0;}
        }
        // [z9c_shopfix.js] patch 4
        public static void portrait__4(El cv, string side, string id, Ch opt)
        {
if((((((!jt(PREV.inShop) || !jt(opt)) || !jt(opt.noTag)) || jt(opt.skin)) || jt(opt.jaw)) || jt(opt.mood))){{portrait__3(cv,side,id,opt);return;}}
var key="P|" + side + "|" + id + "|" + cv.width + "x" + cv.height;
var b=PREV.cache.get(key);
if(!jt(b)){b=document.createElement("canvas");b.width=cv.width;b.height=cv.height;portrait__3(b,side,id,opt);PREV.cache.set(key,b);}
var c=cv.getContext("2d");
c.clearRect(0,0,cv.width,cv.height);
c.drawImage(b,0,0);
        }
        // [z9c_shopfix.js] patch 6
        public static void renderColl__6()
        {
renderColl__5();
try{var det=S_("collDet");if((!jt(det) || !jt(collSel))){return;}var side=(collSide == "h" ? "s" : "k");var id=collSel;var big=S_("detCv");if(jt(big)){ANIMS=ANIMS.WhereL((a)=>a.cv != big);ANIMS.Add(new JO{{"cv",big},{"lazy",1},{"fn",()=>portrait(big,side,id,new JO{{"jaw",0.2f},{"mine",1}})}});}var row=S_("skRow");if(jt(row)){var list=(new string[]{""}).ConcatL((Obj_values(SKINS).WhereL((s)=>jand(s.ch == id,jor(jor(!jt(s.anime),animeOn()),S.own.skins.Contains(s.id))))).SelectL((s)=>s.id));jeach(row.querySelectorAll(".sk canvas"),(c,i)=>{var sid=list[i];if((jt(sid) && jt(prevAnimated(sid)))){ANIMS.Add(new JO{{"cv",c},{"lazy",1},{"fn",(t)=>prevFxFrame(c,sid,t)}});}});}}catch(System.Exception e){console.error(e);}
        }
        public static void __init_z9c_shopfix_js()
        {
            try{setTimeout(()=>{try{prevWarm();}catch(System.Exception e){}},2500);}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
