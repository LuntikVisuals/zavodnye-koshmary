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
        // [zg_v401_load.js]
        public static O_V401L V401L=new O_V401L{MIN=2600,MAX=9000,FADE=380,PX=2.2e6f};
        // [zg_v401_load.js]
        public static float v401Load()
        {
if((jt(window.__noLoad) || (jt(navigator.webdriver) && !jt(window.__forceLoad)))){return null;}
var st=new O_st{t0=now(),done=false,shown=0,err=0,frames=0,maxBuf=0,tipI=0};
window.__v40load=st;
var ov=document.createElement("div");
ov.id="v40load";
ov.style.cssText="position:fixed;left:0;top:0;right:0;bottom:0;z-index:200;background:#07040d;transition:opacity .38s;touch-action:none;overflow:hidden;display:block;padding:0";
var cv=document.createElement("canvas");
cv.style.cssText="position:absolute;left:0;top:0;width:100%;height:100%;display:block";
ov.appendChild(cv);
(jor(document.body,document.documentElement)).appendChild(ov);
var c=cv.getContext("2d",new JO{{"alpha",false}});
var TIPS=jslice(V40_TIPS);
for(var i=jlen(TIPS) - 1;i > 0;i--){var j=Mathf.Floor(random() * (i + 1));(TIPS[i],TIPS[j])=(TIPS[j],TIPS[i]);}
var tips=jslice(TIPS,0,3);
float w=0;float h=0;float dpr=1;var need=true;float raf=0;float lastDraw=0;var stars=new List<object>();
bool size(){var iw=jor(jor(ov.clientWidth,innerWidth),0);var ih=jor(jor(ov.clientHeight,innerHeight),0);if((iw < 16 || ih < 16)){return false;}w=iw;h=ih;var d=Mathf.Min(jor(devicePixelRatio,1),2);if(w * h * d * d > V401L.PX){d=Mathf.Max(0.75f,Mathf.Sqrt((float)V401L.PX / (w * h)));}dpr=d;var bw=Mathf.Max(1,jround(w * d));var bh=Mathf.Max(1,jround(h * d));if((cv.width != bw || cv.height != bh)){cv.width=bw;cv.height=bh;}st.maxBuf=Mathf.Max(st.maxBuf,bw * bh);var R=(jt(mulberry) ? mulberry(777) : Math.random);stars=new List<object>{};var n=jround(clamp(w * h / 5000f,40,220));for(int i=0;i < n;i++){stars.Add(new[]{R(),R() * 0.62f,0.4f + R() * 1.3f,R() * 6.28f});}need=false;return true;}
void onRs(){need=true;}
addEventListener("resize",onRs);
addEventListener("orientationchange",onRs);
float ease(float x)=>(x < 0 ? 0 : (x > 1 ? 1 : x * x * (3 - 2 * x)));
float wrap(float t,float maxW){var ws=jsplit(t," ");var L=new List<object>();var cur="";foreach(var x in ws){var tr=(jt(cur) ? cur + " " + x : x);if((c.measureText(tr) > maxW && jt(cur))){L.Add(cur);cur=x;}else {cur=tr;}}if(jt(cur)){L.Add(cur);}return L;}
void key(float x,float y,float s,float a,string col){c.save();c.translate(x,y);c.rotate(a);c.fillCol=col;c.strokeCol=col;c.lineWidth=s * 0.16f;for(int i=0;i < 2;i++){c.save();c.rotate(i * PI);c.beginPath();c.ellipse(-s * 0.62f,0,s * 0.42f,s * 0.3f,0,0,6.283f);c.stroke();c.restore();}c.beginPath();c.arc(0,0,s * 0.2f,0,6.283f);c.fill();c.fillRect(-s * 0.07f,0,s * 0.14f,s * 0.85f);c.restore();}
void draw(float now){var T=(now - st.t0) / 1000f;var u=Mathf.Min(w,h) / 400f;var port=h > w;c.setTransform(dpr,0,0,dpr,0,0);var g=c.createLinearGradient(0,0,0,h);g.addColorStop(0,"#05030b");g.addColorStop(0.55f,"#1a0f2e");g.addColorStop(0.8f,"#2a1430");g.addColorStop(1,"#0a0509");c.fillCol=g;c.fillRect(0,0,w,h);foreach(var s in stars){c.globalAlpha=0.35f + 0.45f * Mathf.Abs(Mathf.Sin(T * 0.9f + s[3]));c.fillCol="#e8dcff";c.fillRect(s[0] * w,s[1] * h,s[2],s[2]);}c.globalAlpha=1;var mx=w * ((jt(port) ? 0.8f : 0.91f));var my=h * ((jt(port) ? 0.08f : 0.12f));var mr=u * ((jt(port) ? 24 : 20));g=c.createRadialGradient(mx,my,mr * 0.5f,mx,my,mr * 4);g.addColorStop(0,"rgba(255,214,170,0.22)");g.addColorStop(1,"rgba(255,214,170,0)");c.fillCol=g;c.fillRect(mx - mr * 4,my - mr * 4,mr * 8,mr * 8);c.fillCol="#f3dcc0";c.beginPath();c.arc(mx,my,mr,0,6.283f);c.fill();c.fillCol="#1a0f2e";c.beginPath();c.arc(mx + mr * 0.38f,my - mr * 0.12f,mr * 0.88f,0,6.283f);c.fill();var gy=h * ((jt(port) ? 0.68f : 0.7f));var sil="#0b0610";var fx=w * ((jt(port) ? 0.24f : 0.2f));var fr=Mathf.Min(w * ((jt(port) ? 0.2f : 0.15f)),h * 0.27f);var fy=gy - fr - u * 8;var ang=T * 0.12f;c.strokeCol=sil;c.lineWidth=Mathf.Max(2,u * 2.4f);c.beginPath();c.moveTo(fx - fr * 0.55f,gy);c.lineTo(fx,fy);c.lineTo(fx + fr * 0.55f,gy);c.stroke();c.beginPath();c.arc(fx,fy,fr,0,6.283f);c.stroke();c.lineWidth=Mathf.Max(1,u);c.beginPath();c.arc(fx,fy,fr * 0.86f,0,6.283f);c.stroke();for(int i=0;i < 12;i++){var a=ang + i / 12f * 6.283f;var cx=fx + Mathf.Cos(a) * fr;var cy=fy + Mathf.Sin(a) * fr;c.strokeCol=sil;c.beginPath();c.moveTo(fx,fy);c.lineTo(cx,cy);c.stroke();c.fillCol=sil;c.fillRect(cx - u * 5,cy,u * 10,u * 8);var on=(Mathf.Sin(T * 7 + i * 2.1f) > -0.6f && !((i == 4 && Mathf.Sin(T * 23) > 0.2f)));c.fillCol=(jt(on) ? "rgba(255,190,90,0.95)" : "rgba(120,60,30,0.6)");c.beginPath();c.arc(cx,cy,u * 1.7f,0,6.283f);c.fill();}var kx=w * ((jt(port) ? 0.8f : 0.8f));var kw=Mathf.Min(w * ((jt(port) ? 0.34f : 0.22f)),h * 0.4f);var kt=gy - kw * 0.78f;c.fillCol=sil;c.beginPath();c.moveTo(kx - kw * 0.5f,gy - kw * 0.42f);c.lineTo(kx,kt);c.lineTo(kx + kw * 0.5f,gy - kw * 0.42f);c.closePath();c.fill();c.fillRect(kx - kw * 0.46f,gy - kw * 0.44f,kw * 0.92f,kw * 0.07f);for(int i=0;i < 5;i++){c.fillRect(kx - kw * 0.42f + i * kw * 0.21f,gy - kw * 0.4f,Mathf.Max(2,u * 2),kw * 0.4f);}c.fillRect(kx - u,kt - u * 12,u * 2,u * 12);for(int i=0;i < 9;i++){var on=(Mathf.Floor(T * 6) + i) % 3 != 0;c.fillCol=(jt(on) ? "rgba(255,120,150,0.9)" : "rgba(90,30,50,0.6)");c.beginPath();c.arc(kx - kw * 0.46f + i * kw * 0.115f,gy - kw * 0.41f,u * 1.4f,0,6.283f);c.fill();}var hx=kx + Mathf.Sin(T * 1.2f) * kw * 0.3f;c.fillCol="#160c1c";c.fillRect(hx - u * 7,gy - kw * 0.2f + Mathf.Sin(T * 3) * u * 3,u * 14,u * 7);c.fillCol="#07040a";c.fillRect(0,gy,w,h - gy);g=c.createLinearGradient(0,gy - u * 30,0,gy);g.addColorStop(0,"rgba(80,30,90,0)");g.addColorStop(1,"rgba(80,30,90,0.25)");c.fillCol=g;c.fillRect(0,gy - u * 30,w,u * 30);var ax=w * ((jt(port) ? 0.53f : 0.5f));var aw=Mathf.Min(w * ((jt(port) ? 0.3f : 0.24f)),h * 0.36f);var ah=aw * 0.5f;c.fillCol=sil;c.fillRect(ax - aw * 0.5f,gy - ah,aw * 0.07f,ah);c.fillRect(ax + aw * 0.43f,gy - ah,aw * 0.07f,ah);c.strokeCol=sil;c.lineWidth=Mathf.Max(3,u * 5);c.beginPath();c.arc(ax,gy - ah,aw * 0.47f,PI,0);c.stroke();key(ax,gy - ah - aw * 0.47f - u * 4,Mathf.Max(u * 9,aw * 0.07f),Mathf.Sin(T * 1.5f) * 0.4f,sil);for(int i=0;i < 7;i++){var a=PI + (i + 0.5f) / 7f * PI;var on=Mathf.Sin(T * 5 + i) > -0.3f;c.fillCol=(jt(on) ? "rgba(255,200,110,0.9)" : "rgba(90,50,20,0.6)");c.beginPath();c.arc(ax + Mathf.Cos(a) * aw * 0.47f,gy - ah + Mathf.Sin(a) * aw * 0.47f,u * 1.6f,0,6.283f);c.fill();}var E=new[]{new float[]{0.07f,0.3f,0},new float[]{0.93f,0.4f,1.7f},new float[]{0.37f,0.15f,3.1f},new float[]{0.64f,0.25f,4.4f}};foreach(var e in E){var ph=(T + e[2]) % 5;if(ph > 4.2f){continue;}var ex=w * e[0];var ey=gy - u * 3 + ((jt(port) ? h * 0.06f : h * 0.05f)) * e[1];var a=(ph < 0.4f ? (float)ph / 0.4f : (ph > 3.8f ? ((float)(4.2f - ph)) / 0.4f : 1));c.fillCol="rgba(255,40,30," + jfixed(0.85f * a,3) + ")";c.shadowColor="#ff3020";c.shadowBlur=u * 6;var blink=(Mathf.Abs(Mathf.Sin(T * 0.7f + e[2])) < 0.05f ? 0.15f : 1);foreach(var dx in new float[]{-u * 4,u * 4}){c.beginPath();c.ellipse(ex + dx,ey,u * 1.9f,u * 1.6f * blink,0,0,6.283f);c.fill();}c.shadowBlur=0;}var tsz=Mathf.Min((float)w / ((jt(port) ? 9 : 15)),(float)h / ((jt(port) ? 12 : 7.5f)),96);var ty=(jt(port) ? h * 0.2f : h * 0.17f);c.textAlign="center";c.textBaseline="middle";c.font="bold " + jround(tsz) + "px Georgia,\"Times New Roman\",serif";var flick=(Mathf.Sin(T * 31) > 0.97f ? 0.55f : 1);c.shadowColor="rgba(255,150,60," + 0.8f * flick + ")";c.shadowBlur=tsz * 0.35f;c.fillCol="#ffe2b0";if(jt(port)){c.fillText("Windup",w / 2f,ty - tsz * 0.55f);c.fillText("Wonderland",w / 2f,ty + tsz * 0.55f);}else {c.fillText("Windup Wonderland",w / 2f,ty);}c.shadowBlur=0;c.font=jround(tsz * 0.26f) + "px sans-serif";c.fillCol="#c9a8e8";c.fillText("Сезон 4 · «Глубина»",w / 2f,ty + ((jt(port) ? tsz * 1.35f : tsz * 0.75f)));var P=st.p;var bw=Mathf.Min(w * 0.62f,u * 300);var bh=Mathf.Max(8,u * 7);var bx=(w - bw) / 2f;var by=(jt(port) ? h * 0.79f : h * 0.8f);c.fillCol="#1b1020";c.strokeCol="#b8894a";c.lineWidth=Mathf.Max(1.5f,u * 1.4f);c.beginPath();if(jt(c.roundRect)){c.roundRect(bx,by,bw,bh,bh / 2f);}else{c.rect(bx,by,bw,bh);}c.fill();c.stroke();if(P > 0){g=c.createLinearGradient(bx,0,bx + bw,0);g.addColorStop(0,"#c0602a");g.addColorStop(1,"#ffcf6a");c.fillCol=g;c.beginPath();var fw=Mathf.Max(bh,bw * P);if(jt(c.roundRect)){c.roundRect(bx,by,fw,bh,bh / 2f);}else{c.rect(bx,by,fw,bh);}c.fill();}for(int i=1;i < 10;i++){c.fillCol="rgba(20,8,20,0.5)";c.fillRect(bx + bw * i / 10f,by + 1,1,bh - 2);}key(bx - bh * 2.2f,by + bh / 2f,bh * 1.25f,PI / 2f + P * 6.283f * 3,"#d9a85a");c.font="bold " + jround(Mathf.Max(11,u * 9)) + "px sans-serif";c.fillCol="#ffdca0";c.textAlign="left";c.fillText(jround(P * 100) + "%",bx + bw + bh,by + bh / 2f);c.textAlign="center";var ti=Mathf.Min(jlen(tips) - 1,Mathf.Floor((now - st.t0) / 1500f));if(ti != st.tipI){st.tipI=ti;}var tf=(now - st.t0) % 1500 / 1500f;var ta=(ti < jlen(tips) - 1 ? Mathf.Min(1,tf * 6,(1 - tf) * 6) : Mathf.Min(1,tf * 6));var fs=jround(clamp(u * 8,11,22));c.font=fs + "px sans-serif";c.fillCol="rgba(220,200,240," + jfixed(ta,3) + ")";var L=wrap("Совет: " + tips[ti],Mathf.Min(w * 0.86f,fs * 34));jeach(jslice(L,0,3),(s,i)=>c.fillText(s,w / 2f,by + bh + fs * 1.9f + i * fs * 1.3f));if(P >= 1){c.fillCol="rgba(255,220,160," + jfixed(0.5f + 0.5f * Mathf.Sin(T * 6),3) + ")";c.font=jround(fs * 0.95f) + "px sans-serif";c.fillText("Заводим парк…",w / 2f,by - fs * 1.1f);}}
st.p=0;
void finish(){if(jt(st.done)){return;}st.done=true;st.shown=jround(now() - st.t0);ov.style.opacity="0";ov.style.pointerEvents="none";removeEventListener("resize",onRs);removeEventListener("orientationchange",onRs);setTimeout(()=>{try{ov.remove();}catch(System.Exception e){};cancelAnimationFrame(raf);try{dispatchEvent(new Event("v40loaddone"));}catch(System.Exception e){}},V401L.FADE);}
var watchdog=setTimeout(finish,V401L.MAX);
void tick(float now){if(jt(st.done)){return;}raf=requestAnimationFrame(tick);try{var el=now - st.t0;var ready=!(!jt(window.ZK));var target=ease((float)el / V401L.MIN) * ((jt(ready) ? 1 : 0.9f));st.p=Mathf.Max(st.p,Mathf.Min(1,target));if((jt(need) && !jt(size()))){return;}if(now - lastDraw >= 30){lastDraw=now;draw(now);st.frames++;}if((st.p >= 1 && el >= V401L.MIN + 250)){clearTimeout(watchdog);finish();}}catch(System.Exception e){st.err++;console.warn("v401 load",e);if(st.err > 3){clearTimeout(watchdog);finish();}}}
raf=requestAnimationFrame(tick);
return st;
        }
        // [zg_v401_load.js] patch 1
        public static void resize__1()
        {
var bad=!((innerWidth >= 16 && innerHeight >= 16));
if(jt(bad)){if(!jt(pend)){pend=true;requestAnimationFrame(()=>{pend=false;resize();});}if((W > 16 && H > 16)){return;}}
if(!jt(bad)){{resize__0();return;}}
var de=document.documentElement;var fw=jor(jor(jand(de,de.clientWidth),screen.width),800);var fh=jor(jor(jand(de,de.clientHeight),screen.height),450);
var d1=Obj_getOwnPropertyDescriptor(window,"innerWidth");var d2=Obj_getOwnPropertyDescriptor(window,"innerHeight");
try{Obj_defineProperty(window,"innerWidth",new JO{{"value",Mathf.Max(16,fw)},{"configurable",true}});Obj_defineProperty(window,"innerHeight",new JO{{"value",Mathf.Max(16,fh)},{"configurable",true}});{resize__0();return;}}finally{try{if(jt(d1)){Obj_defineProperty(window,"innerWidth",d1);}else {/*DELETE*/window.innerWidth;}if(jt(d2)){Obj_defineProperty(window,"innerHeight",d2);}else {/*DELETE*/window.innerHeight;}}catch(System.Exception e){}}
        }
        public static void __init_zg_v401_load_js()
        {
            try{try{window.__v401raw=rawSave();}catch(System.Exception e){window.__v401raw=null;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{try{v401Load();}catch(System.Exception e){console.warn("v401 load init",e);try{var o=document.getElementById("v40load");if(jt(o)){o.remove();}}catch(System.Exception _){}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{var pend=false;}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
