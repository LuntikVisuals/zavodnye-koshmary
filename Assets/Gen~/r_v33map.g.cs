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
        // [r_v33map.js]
        public static float RECT(float x0, float y0, float x1, float y1, float skip)
        {
var a=new List<object>();
for(var y=y0;y <= y1;y++){for(var x=x0;x <= x1;x++){if((!jt(skip) || !jt(skip(x,y)))){a.Add(new float[]{x,y});}}}
return a;
        }
        // [r_v33map.js]
        public static List<O_AN_STRUCT_e> AN_STRUCT=new List<O_AN_STRUCT_e>{new O_AN_STRUCT_e{x=3,y=2,w=4,h=3,kind="house"},new O_AN_STRUCT_e{x=12,y=6,w=4,h=3,kind="house"},new O_AN_STRUCT_e{x=7,y=7,w=2,h=2,kind="tower"},new O_AN_STRUCT_e{x=30,y=2,w=4,h=4,kind="pagoda"},new O_AN_STRUCT_e{x=38,y=6,w=4,h=3,kind="shrine"},new O_AN_STRUCT_e{x=16,y=35,w=3,h=2,kind="ruin"},new O_AN_STRUCT_e{x=25,y=36,w=2,h=2,kind="ruin"}};
        // [r_v33map.js]
        public static HashSet<string> AN_BRIDGE=new HashSet<object>((RECT(28,19,35,20)).SelectL((_p0)=>{var (x,y)=_p0;return y * 64 + x;}));
        // [r_v33map.js]
        public static string anWallKind(float x, float y)
        {
foreach(var (dx,dy) in new[]{new float[]{0,1},new float[]{0,-1},new float[]{1,0},new float[]{-1,0},new float[]{1,1},new float[]{-1,1},new float[]{1,-1},new float[]{-1,-1}}){var xx=x + dx;var yy=y + dy;if((!jt(inB(xx,yy)) || tiles[(int)(I(xx,yy))] == 1)){continue;}var r=ROOMS[roomOf[(int)(I(xx,yy))]];if((jt(r) && jt(r.wk))){return r.wk;}}
return null;
        }
        // [r_v33map.js]
        public static void anRoof(Cv c, O_AN_STRUCT_e s)
        {
var x=s.x * TS;var y=s.y * TS;var w=s.w * TS;var h=s.h * TS;
c.fillCol="rgba(0,0,0,.45)";
c.fillRect(x + 6,y + 8,w,h);
if((s.kind == "house" || s.kind == "shrine")){var col=(s.kind == "shrine" ? "#7a1e1a" : "#3a3a42");c.fillCol=shadeS(col,-0.25f);c.fillRect(x - 4,y - 2,w + 8,h + 2);c.fillCol=col;c.beginPath();c.moveTo(x - 6,y + h * 0.5f);c.lineTo(x + w * 0.12f,y - 2);c.lineTo(x + w * 0.88f,y - 2);c.lineTo(x + w + 6,y + h * 0.5f);c.lineTo(x + w * 0.88f,y + h - 4);c.lineTo(x + w * 0.12f,y + h - 4);c.closePath();c.fill();c.strokeCol=shadeS(col,-0.45f);c.lineWidth=1.5f;for(var i=x + 4;i < x + w;i+=6){c.beginPath();c.moveTo(i,y);c.lineTo(i,y + h - 5);c.stroke();}c.fillCol=shadeS(col,0.25f);c.fillRect(x + w * 0.12f,y + h * 0.5f - 2,w * 0.76f,4);c.fillCol="#2a1a10";c.fillRect(x,y + h - 6,w,6);if(s.kind == "shrine"){c.fillCol="#e8d8a0";c.fillRect(x + w / 2f - 6,y + h - 14,12,9);}}else {if(s.kind == "tower"){c.fillCol="#4a3220";c.fillRect(x,y,w,h);c.strokeCol="#2a1a10";c.lineWidth=2;c.strokeRect(x + 2,y + 2,w - 4,h - 4);c.beginPath();c.moveTo(x,y);c.lineTo(x + w,y + h);c.moveTo(x + w,y);c.lineTo(x,y + h);c.stroke();c.fillCol="#3a3a42";c.beginPath();c.moveTo(x - 6,y + h / 2f);c.lineTo(x + w / 2f,y - 8);c.lineTo(x + w + 6,y + h / 2f);c.lineTo(x + w / 2f,y + h - 6);c.closePath();c.fill();}else {if(s.kind == "pagoda"){var cx=x + w / 2f;var cy=y + h / 2f;for(int i=0;i < 5;i++){var r=(w / 2f + 8) * (1 - i * 0.17f);c.fillCol=(jt(i % 2) ? "#5a1814" : "#6a2018");c.beginPath();c.moveTo(cx - r,cy + r * 0.15f);c.quadraticCurveTo(cx - r * 0.7f,cy - r * 0.55f,cx,cy - r * 0.75f);c.quadraticCurveTo(cx + r * 0.7f,cy - r * 0.55f,cx + r,cy + r * 0.15f);c.quadraticCurveTo(cx + r * 0.6f,cy + r * 0.55f,cx,cy + r * 0.62f);c.quadraticCurveTo(cx - r * 0.6f,cy + r * 0.55f,cx - r,cy + r * 0.15f);c.closePath();c.fill();c.strokeCol="#2a0c0a";c.lineWidth=1.5f;c.stroke();}c.strokeCol="#c8a040";c.lineWidth=2;c.beginPath();c.moveTo(cx,cy - h * 0.55f);c.lineTo(cx,cy - h * 0.1f);c.stroke();for(int i=0;i < 4;i++){c.fillCol="#c8a040";c.beginPath();c.arc(cx,cy - h * 0.5f + i * 6,2.5f,0,TAU);c.fill();}}else {if(s.kind == "ruin"){c.fillCol="#2e2a26";c.fillRect(x,y,w,h);for(int i=0;i < 14;i++){c.fillCol=(jt(i % 2) ? "#3e3832" : "#34302a");c.fillRect(x + i * 37 % w,y + i * 23 % h,10,8);}c.fillCol="#1a1614";c.beginPath();c.moveTo(x,y);c.lineTo(x + w * 0.3f,y + 6);c.lineTo(x + w * 0.5f,y - 4);c.lineTo(x + w * 0.8f,y + 8);c.lineTo(x + w,y);c.lineTo(x + w,y + 4);c.lineTo(x,y + 4);c.closePath();c.fill();}}}}
        }
        // [r_v33map.js]
        public static void anTorii(Cv c, float x, float y, float vert)
        {
c.save();
c.translate(x,y);
if(jt(vert)){c.rotate(PI / 2f);}
c.fillCol="rgba(0,0,0,.45)";
c.fillRect(-40,6,80,8);
c.fillCol="#b8241e";
c.fillRect(-30,-4,6,18);
c.fillRect(24,-4,6,18);
c.fillCol="#1a0a0a";
c.beginPath();
c.moveTo(-44,-10);
c.quadraticCurveTo(0,-4,44,-10);
c.lineTo(42,-4);
c.quadraticCurveTo(0,1,-42,-4);
c.closePath();
c.fill();
c.fillCol="#c82a22";
c.fillRect(-36,-3,72,4);
c.restore();
        }
        // [r_v33map.js]
        public static void anDecor(Cv c)
        {
jeach(MAPDEF.STRUCT,(s)=>anRoof(c,s));
var sx=49 * TS;var sy=2 * TS;var sw=8 * TS;var sh=2 * TS;
c.fillCol="rgba(0,0,0,.4)";
c.beginPath();
c.ellipse(sx + sw / 2f + 6,sy + sh / 2f + 8,sw / 2f + 6,sh / 2f,0,0,TAU);
c.fill();
c.fillCol="#4a2e18";
c.beginPath();
c.moveTo(sx - 14,sy + sh / 2f);
c.quadraticCurveTo(sx + sw * 0.2f,sy - 4,sx + sw / 2f,sy + 2);
c.quadraticCurveTo(sx + sw * 0.8f,sy - 4,sx + sw + 14,sy + sh / 2f);
c.quadraticCurveTo(sx + sw * 0.8f,sy + sh + 4,sx + sw / 2f,sy + sh - 2);
c.quadraticCurveTo(sx + sw * 0.2f,sy + sh + 4,sx - 14,sy + sh / 2f);
c.closePath();
c.fill();
c.fillCol="#5e3c20";
c.beginPath();
c.ellipse(sx + sw / 2f,sy + sh / 2f,sw / 2f - 6,sh / 2f - 8,0,0,TAU);
c.fill();
c.strokeCol="#2a1a0c";
c.lineWidth=2;
for(int i=0;i < 7;i++){var ox=sx + 30 + i * 30;c.beginPath();c.moveTo(ox,sy + 6);c.lineTo(ox - 8,sy - 14);c.moveTo(ox,sy + sh - 6);c.lineTo(ox - 8,sy + sh + 14);c.stroke();}
for(int i=0;i < 8;i++){c.fillCol=(jt(i % 2) ? "#c8b890" : "#8a2a20");c.beginPath();c.arc(sx + 18 + i * 30,sy + 8,6,PI,TAU);c.fill();c.beginPath();c.arc(sx + 18 + i * 30,sy + sh - 8,6,0,PI);c.fill();}
c.fillCol="#d8ccb0";
c.fillRect(sx + sw / 2f - 46,sy + sh / 2f - 7,92,14);
c.fillCol="#9a2a22";
for(int i=0;i < 4;i++){c.fillRect(sx + sw / 2f - 46 + i * 23 + 6,sy + sh / 2f - 7,11,14);}
c.strokeCol="#2a1a0c";
c.lineWidth=4;
c.beginPath();
c.moveTo(sx - 14,sy + sh / 2f);
c.quadraticCurveTo(sx - 24,sy + sh / 2f - 10,sx - 18,sy + sh / 2f - 20);
c.moveTo(sx + sw + 14,sy + sh / 2f);
c.quadraticCurveTo(sx + sw + 24,sy + sh / 2f - 10,sx + sw + 18,sy + sh / 2f - 20);
c.stroke();
c.fillCol="#2a1a0c";
for(int y=1;y <= 3;y++){c.fillRect(58 * TS + 1,y * TS + 2,4,4);c.fillRect(60 * TS - 5,y * TS + 2,4,4);}
c.strokeCol="#b8241e";
c.lineWidth=3;
foreach(var yy in new float[]{19 * TS + 2,21 * TS - 2}){c.beginPath();c.moveTo(27.6f * TS,yy);c.quadraticCurveTo(32 * TS,yy + ((yy < 20 * TS ? -10 : 10)),36.4f * TS,yy);c.stroke();}
c.fillCol="#1a0a0a";
for(int x=28;x <= 36;x++){c.fillRect(x * TS - 2,19 * TS - 1,4,5);c.fillRect(x * TS - 2,21 * TS - 4,4,5);}
jeach(new[]{new float[]{29.2f,17.6f,0.3f},new float[]{34.3f,21.6f,2.6f},new float[]{30.5f,21.5f,-2.8f}},(_p0)=>{var (x,y,a)=_p0;c.save();c.translate(x * TS,y * TS);c.rotate(a);c.fillCol=(a > 0 ? "#e86a2a" : "#f0f0f0");c.beginPath();c.ellipse(0,0,7,3,0,0,TAU);c.fill();c.beginPath();c.moveTo(-6,0);c.lineTo(-11,-3);c.lineTo(-11,3);c.fill();c.fillCol="#e8442a";c.beginPath();c.arc(2,0,1.6f,0,TAU);c.fill();c.restore();});
var sz=STAGE_Z;
c.fillCol="rgba(20,14,10,.55)";
c.fillRect(sz.x0 * TS,sz.y0 * TS,(sz.x1 - sz.x0 + 1) * TS,(sz.y1 - sz.y0 + 1) * TS);
c.fillCol="#3a342e";
for(var x=sz.x0 * TS;x < (sz.x1 + 1) * TS;x+=24){c.fillRect(x,sz.y0 * TS,14,10);c.fillRect(x + 6,(sz.y1 + 1) * TS - 8,10,8);}
jeach(STAGE_SLOTS,(_p0)=>{var (x,y)=_p0;c.fillCol="#4a3220";c.fillRect(x * TS + 13,y * TS + 4,6,24);c.fillCol="#2a1a0c";c.fillRect(x * TS + 9,y * TS + 10,14,3);});
jeach(new[]{new float[]{35,35},new float[]{40,31},new float[]{43,37},new float[]{33,32}},(_p0)=>{var (x,y)=_p0;c.fillCol="rgba(8,6,4,.55)";c.beginPath();c.ellipse(x * TS + 16,y * TS + 16,22,15,0,0,TAU);c.fill();c.strokeCol="rgba(70,60,50,.6)";c.lineWidth=2;c.stroke();});
for(int x=48;x <= 61;x+=2){var col=(new string[]{"#8a2a20","#2a4a6a","#c8a040","#3a5a2a"})[(int)(x % 4)];c.fillCol=col;c.beginPath();c.arc(x * TS + 16,30 * TS - 4,9,0,TAU);c.fill();c.strokeCol="#1a120c";c.lineWidth=2;c.stroke();c.fillCol="#8a8a8a";c.beginPath();c.arc(x * TS + 16,30 * TS - 4,2.5f,0,TAU);c.fill();}
jeach(GATE_DEF,(g)=>{var (x,y)=g.tiles[0];var px=x * TS + ((g.side < 0 ? TS + 18 : -18));var py=(y + 1) * TS;anTorii(c,px,py,true);c.fillCol="#1a0a0a";c.fillRect(px - 46,y * TS - 40,92,15);c.strokeCol="#c82a22";c.lineWidth=1.5f;c.strokeRect(px - 46,y * TS - 40,92,15);c.fillCol="#ffd8c0";c.font="bold 8px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("АНИМЕ-ПАВИЛЬОН",px,y * TS - 32);});
anTorii(c,23 * TS + 16,11 * TS + 30,false);
anTorii(c,40 * TS + 16,11 * TS + 30,false);
var R=mulberry(808);
for(int i=0;i < 160;i++){var x=20 * TS + R() * 24 * TS;var y=((R() < 0.5f ? 1 : 15)) * TS + R() * 10 * TS;var t=tiles[(int)(I(Mathf.Floor((float)x / TS),Mathf.Floor((float)y / TS)))];if(t != 0){continue;}c.fillCol=(R() < 0.5f ? "rgba(255,190,210,.75)" : "rgba(240,160,190,.7)");c.beginPath();c.ellipse(x,y,2.2f,1.3f,R() * 3,0,TAU);c.fill();}
        }
        // [r_v33map.js]
        public static void anInk(Cv c)
        {
c.strokeCol="#000";
c.lineWidth=2.4f;
c.beginPath();
for(int y=0;y < MH;y++){for(int x=0;x < MW;x++){if(tiles[(int)(I(x,y))] != 1){continue;}if((y + 1 < MH && tiles[(int)(I(x,y + 1))] != 1)){c.moveTo(x * TS,(y + 1) * TS);c.lineTo((x + 1) * TS,(y + 1) * TS);}if((y > 0 && tiles[(int)(I(x,y - 1))] != 1)){c.moveTo(x * TS,y * TS);c.lineTo((x + 1) * TS,y * TS);}if((x + 1 < MW && tiles[(int)(I(x + 1,y))] != 1)){c.moveTo((x + 1) * TS,y * TS);c.lineTo((x + 1) * TS,(y + 1) * TS);}if((x > 0 && tiles[(int)(I(x - 1,y))] != 1)){c.moveTo(x * TS,y * TS);c.lineTo(x * TS,(y + 1) * TS);}}}
c.stroke();
c.lineWidth=1.4f;
c.beginPath();
for(int y=0;y < MH;y++){for(int x=0;x < MW;x++){var o=objAt[(int)(I(x,y))];if((((jt(o) && SOLIDO[o] == 1) && o != O.WATER) && o != O.SHIP)){c.rect(x * TS + 3,y * TS + 3,TS - 6,TS - 6);}}}
c.stroke();
        }
        public static void __init_r_v33map_js()
        {
            try{O.WATER=17;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.RAMEN=18;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.POST=19;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.SAKURA=20;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.LANTERN=21;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.SHIP=22;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.HAY=23;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.FENCE=24;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.FIRE=25;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.RUBBLE=26;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.BANNER=27;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.SWORDS=28;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.BARREL=29;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.STOOL=30;}catch(Exception _ex){Debug.LogException(_ex);}
            try{SOLIDO.Add(1,1,1,1,1,1,1,1,1,1,1,0,1,0);}catch(Exception _ex){Debug.LogException(_ex);}
            try{MAPS.anime=new O_anime{id="anime",name="Аниме-павильон",anime=true,ROOMS=new List<O_ROOMS_e>{new O_ROOMS_e{id="village",name="Деревня ниндзя",x=1,y=1,w=18,h=10,floor="dirt",wall="#3a2a1a",wk="bamboo"},new O_ROOMS_e{id="temple",name="Храм у сакуры",x=20,y=1,w=24,h=10,floor="stone",wall="#6a1a1a",wk="stone"},new O_ROOMS_e{id="dock",name="Причал викингов",x=45,y=1,w=18,h=10,floor="planks",wall="#3a2c20",wk="palisade"},new O_ROOMS_e{id="ncor",name="Аллея фонарей",x=1,y=12,w=62,h=2,floor="alley",wall="#24361e",wk="bamboo"},new O_ROOMS_e{id="ramen",name="Улица с раменной",x=1,y=15,w=15,h=11,floor="street",wall="#4a2a1a",wk="shoji"},new O_ROOMS_e{id="wcor",name="Западная тропа",x=17,y=14,w=2,h=13,floor="alley",wall="#24361e",wk="bamboo"},new O_ROOMS_e{id="garden",name="Сад с прудом и мостом",x=20,y=15,w=24,h=11,floor="gravel",wall="#3a3a3a",wk="stone"},new O_ROOMS_e{id="ecor",name="Восточная тропа",x=45,y=14,w=2,h=13,floor="alley",wall="#24361e",wk="bamboo"},new O_ROOMS_e{id="farm",name="Датская ферма",x=48,y=15,w=15,h=11,floor="field",wall="#4a3a22",wk="palisade"},new O_ROOMS_e{id="scor",name="Южная тропа",x=1,y=27,w=62,h=2,floor="alley",wall="#24361e",wk="bamboo"},new O_ROOMS_e{id="training",name="Тренировочная поляна",x=1,y=30,w=12,h=9,floor="grass2",wall="#24361e",wk="bamboo"},new O_ROOMS_e{id="fort",name="Разрушенный форт",x=14,y=30,w=17,h=9,floor="mud",wall="#3a3430",wk="ruinw"},new O_ROOMS_e{id="battle",name="Поле битвы",x=32,y=30,w=14,h=9,floor="mud",wall="#2e2a28",wk="ruinw"},new O_ROOMS_e{id="hall",name="Длинный дом",x=47,y=30,w=16,h=9,floor="longwood",wall="#3a2616",wk="palisade"}},STRUCT=AN_STRUCT,BRIDGE=AN_BRIDGE,WALL_T=(new List<object>()).ConcatL(/*...*/AN_STRUCT.SelectL((s)=>RECT(s.x,s.y,s.x + s.w - 1,s.y + s.h - 1))),DOOR_T=new List<List<float>>{new float[]{23,11},new float[]{40,11},new float[]{19,3},new float[]{44,8},new float[]{47,18},new float[]{55,26},new float[]{6,29},new float[]{54,29},new float[]{13,37},new float[]{31,35},new float[]{46,36}},OPEN_T=new List<List<float>>{new float[]{8,11},new float[]{9,11},new float[]{10,11},new float[]{52,11},new float[]{53,11},new float[]{54,11},new float[]{6,14},new float[]{7,14},new float[]{8,14},new float[]{30,14},new float[]{31,14},new float[]{32,14},new float[]{33,14},new float[]{55,14},new float[]{56,14},new float[]{16,21},new float[]{16,22},new float[]{19,18},new float[]{19,19},new float[]{44,21},new float[]{44,22},new float[]{5,26},new float[]{6,26},new float[]{25,26},new float[]{26,26},new float[]{37,26},new float[]{38,26},new float[]{15,29},new float[]{16,29},new float[]{28,29},new float[]{29,29},new float[]{38,29},new float[]{39,29}},GATE_DEF=new List<O_GATE_DEF_e>{new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{0,19},new float[]{0,20}},side=-1,name="Западные ворота"},new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{63,19},new float[]{63,20}},side=1,name="Восточные ворота"}},GEN_T=new List<List<float>>{new float[]{12,3},new float[]{40,2},new float[]{58,8},new float[]{24,22},new float[]{57,23},new float[]{7,37},new float[]{60,33}},LOCKER_T=new List<List<float>>{new float[]{1,1},new float[]{18,1},new float[]{20,1},new float[]{28,1},new float[]{43,10},new float[]{45,10},new float[]{62,9},new float[]{1,25},new float[]{15,25},new float[]{43,15},new float[]{62,25},new float[]{48,25},new float[]{12,30},new float[]{1,38},new float[]{14,38},new float[]{30,38},new float[]{32,38},new float[]{45,38},new float[]{62,38},new float[]{47,30}},TABLE_T=new List<List<float>>{},ARCADE_T=new List<List<float>>{},COUNTER_T=new List<List<float>>{},CRATE_T=new List<List<float>>{new float[]{8,2},new float[]{9,2},new float[]{46,9},new float[]{47,9}},DESK_T=new List<List<float>>{},BOILER_T=new List<List<float>>{},RACK_T=new List<List<float>>{},PRIZE_T=new List<List<float>>{},BIG_T=new List<List<float>>{},CAR_T=new List<List<float>>{},BOOTH_T=new List<List<float>>{},STAND_T=new List<List<float>>{},TREE_T=new List<List<float>>{new float[]{2,9},new float[]{16,3},new float[]{3,17}},EXTRA=new O_EXTRA{WATER=(RECT(46,1,62,3,(x,y)=>(x >= 58 && x <= 59))).ConcatL(RECT(28,17,35,22,(x,y)=>(y == 19 || y == 20))),SHIP=RECT(49,2,56,3),RAMEN=new[]{new float[]{2,15},new float[]{3,15},new float[]{4,15},new float[]{9,15},new float[]{10,15},new float[]{11,15}},STOOL=new[]{new float[]{2,16},new float[]{3,16},new float[]{4,16},new float[]{9,16},new float[]{10,16},new float[]{11,16},new float[]{52,32},new float[]{53,32},new float[]{54,32},new float[]{55,32},new float[]{56,32},new float[]{57,32},new float[]{52,36},new float[]{53,36},new float[]{54,36},new float[]{55,36},new float[]{56,36},new float[]{57,36}},SAKURA=new[]{new float[]{21,8},new float[]{27,8},new float[]{36,3},new float[]{21,16},new float[]{42,16},new float[]{21,24},new float[]{42,24},new float[]{26,24}},LANTERN=new[]{new float[]{25,16},new float[]{38,16},new float[]{24,7},new float[]{37,9},new float[]{6,24},new float[]{12,24}},POST=new[]{new float[]{3,32},new float[]{6,32},new float[]{9,32},new float[]{4,6},new float[]{15,10}},HAY=new[]{new float[]{50,17},new float[]{51,17},new float[]{60,23},new float[]{50,24}},FENCE=new[]{new float[]{49,21},new float[]{50,21},new float[]{51,21},new float[]{57,17},new float[]{58,17},new float[]{59,17}},FIRE=new[]{new float[]{53,34},new float[]{54,34},new float[]{55,34},new float[]{56,34},new float[]{38,35}},RUBBLE=new[]{new float[]{15,33},new float[]{28,33},new float[]{29,33},new float[]{34,36},new float[]{41,33},new float[]{20,37}},BANNER=new[]{new float[]{35,31},new float[]{43,31},new float[]{19,33}},SWORDS=new[]{new float[]{36,33},new float[]{39,37},new float[]{42,35},new float[]{33,34},new float[]{37,30},new float[]{44,34},new float[]{23,35}},BARREL=new[]{new float[]{61,31},new float[]{61,37},new float[]{48,9},new float[]{60,5}}},VENT_PAIRS=new List<List<List<float>>>{new[]{new float[]{3,38},new float[]{2,24}},new[]{new float[]{11,30},new float[]{21,10}},new[]{new float[]{61,37},new float[]{61,10}}},GRATE_T=new List<List<float>>{new float[]{5,8},new float[]{29,7},new float[]{41,5},new float[]{50,9},new float[]{10,13},new float[]{40,12},new float[]{12,20},new float[]{26,17},new float[]{38,24},new float[]{53,21},new float[]{22,27},new float[]{50,28},new float[]{8,34},new float[]{24,37},new float[]{40,34},new float[]{58,35}},SPEAKER_T=new List<List<float>>{new float[]{10,8},new float[]{33,8},new float[]{56,5},new float[]{9,23},new float[]{31,24},new float[]{54,23},new float[]{8,31},new float[]{27,37},new float[]{42,37},new float[]{52,35}},STAGE_Z=new O_STAGE_Z{x0=18,y0=30,x1=26,y1=32},STAGE_SLOTS=new List<List<float>>{new float[]{19,31},new float[]{21,31},new float[]{23,31},new float[]{25,31}},STAGE_TGT=new List<float>{22,31},curtain=new O_curtain{x0=0,x1=0,y=30},SURV_SPAWN=new List<List<float>>{new float[]{29,12},new float[]{31,13},new float[]{33,12},new float[]{35,13}},KILL_SPAWN=new List<float>{22,34},NOTE_SPOTS=new List<List<float>>{new float[]{2,6},new float[]{16,9},new float[]{22,3},new float[]{35,2},new float[]{42,9},new float[]{60,7},new float[]{13,22},new float[]{35,24},new float[]{61,17},new float[]{2,31},new float[]{11,37},new float[]{27,34},new float[]{44,31},new float[]{61,34},new float[]{20,25},new float[]{6,21}},GLOW_T=new List<List<float>>{new float[]{25,16},new float[]{38,16},new float[]{24,7},new float[]{37,9},new float[]{6,24},new float[]{12,24}},LAMP_DEF=new List<List<float>>{(9,5,190,0.5f,0,"#ffc890"),(25,6,130,0.45f,1,"#ff9a7a"),(37,3,130,0.45f,2,"#ffb0c8"),(53,6,180,0.55f,1,"#ffd0a0"),(6,12.5f,120,0.45f,0,"#ff9a60"),(20,12.5f,120,0.45f,1,"#ff9a60"),(44,12.5f,120,0.45f,0,"#ff9a60"),(58,12.5f,120,0.45f,2,"#ff9a60"),(8,19,160,0.6f,0,"#ffb070"),(31.5f,19.5f,200,0.6f,0,"#c0e0ff"),(24,18,120,0.4f,1,"#ffd0e0"),(39,23,120,0.4f,2,"#ffd0e0"),(55,20,170,0.55f,0,"#fff0c0"),(10,27.5f,120,0.45f,1,"#ff9a60"),(33,27.5f,130,0.5f,0,"#ff9a60"),(56,27.5f,120,0.45f,2,"#ff9a60"),(6,35,120,0.45f,2,"#ffe0b0"),(22,33,160,0.6f,0,"#ff8060"),(39,34,150,0.55f,1,"#ff7040"),(55,33,170,0.65f,0,"#ffa050"),(17.5f,20,100,0.4f,0,"#ffb070"),(45.5f,20,100,0.4f,2,"#ffb070")}};}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
