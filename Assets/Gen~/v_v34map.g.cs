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
        // [v_v34map.js]
        public static List<float> WH_LOCK=new List<float>{43,5};
        // [v_v34map.js]
        public static List<float> WH_FLOOR_Y=new List<float>{12.5f * TS,27.5f * TS};
        // [v_v34map.js]
        public static float whFloorOfY(float y)
        {
return (y < WH_FLOOR_Y[0] ? 3 : (y < WH_FLOOR_Y[1] ? 2 : 1));
        }
        // [v_v34map.js]
        public static bool isWinslow()
        {
return !(!((jt(MAPDEF) && jt(MAPDEF.winslow))));
        }
        // [v_v34map.js]
        public static float floorOf(O_cam e)
        {
return (jt(isWinslow()) ? whFloorOfY(e.y) : 1);
        }
        // [v_v34map.js]
        public static bool whLockClosed()
        {
return (jt(isWinslow()) && objAt[(int)(I(WH_LOCK[0],WH_LOCK[1]))] == O.LOCKD);
        }
        // [v_v34map.js]
        public static void whResetLock()
        {
if(!jt(isWinslow())){return;}
var i=I(WH_LOCK[0],WH_LOCK[1]);
if(objAt[i] != O.LOCKD){objAt[i]=O.LOCKD;if(typeof_(invalidateMapCanvas) == "function"){invalidateMapCanvas();}}
        }
        // [v_v34map.js]
        public static void whOpenLock(float why)
        {
if((!jt(whLockClosed()) || !jt(G))){return;}
objAt[(int)(I(WH_LOCK[0],WH_LOCK[1]))]=0;
G.whLockOpen=true;
invalidateMapCanvas();
var x=WH_LOCK[0] * TS + 16;var y=WH_LOCK[1] * TS + 16;
AU.click();
AU.tone(520,0.3f,"triangle",0.12f * Mathf.Max(0.3f,vAt(x,y,700)));
AU.door(Mathf.Max(0.3f,vAt(x,y,700)));
G.fx.Add(new Fx{type="ring",x=x,y=y,t=0,col="#c0a0ff",r=60});
msg((why == "code" ? "Код подошёл: запертая комната на чердаке открыта!" : "Питание есть — запертая комната на чердаке открылась!"),"#d8c0ff");
jeach(new[]{(46,4,"med"),(49,6,"tool"),(50,9,"decoy")},(_p0)=>{var (tx,ty,type)=_p0;G.items.Add(new Item{type=type,x=tx * TS + 16,y=ty * TS + 16});});
makeNoise(x,y,300,"door",null);
        }
        // [v_v34map.js]
        public static void whBed(Cv c, float x, float y, float horiz)
        {
var px=x * TS;var py=y * TS;var w=(jt(horiz) ? TS * 2 : TS);var h=(jt(horiz) ? TS : TS * 2);
c.fillCol="rgba(0,0,0,.45)";
c.fillRect(px + 4,py + 5,w,h);
c.fillCol="#3a2414";
c.fillRect(px + 2,py + 1,w - 4,h - 2);
c.fillCol="#7a6a5a";
c.fillRect(px + 4,py + 3,w - 8,h - 6);
c.fillCol="#5a3a4a";
c.fillRect(px + 4,py + 18,w - 8,h - 21);
c.fillCol="rgba(0,0,0,.25)";
for(var k=py + 22;k < py + h - 4;k+=6){c.fillRect(px + 4,k,w - 8,1);}
c.fillCol="#d8d0c0";
rrect(c,px + 7,py + 5,w - 14,10,4);
c.fill();
        }
        // [v_v34map.js]
        public static void whDecor(Cv c)
        {
var M=MAPDEF;var E=M.EXTRA;
for(int i=0;i < jlen(E.BED);i+=2){whBed(c,E.BED[i][0],E.BED[i][1],(E.BED[(int)(i + 1)])[1] == E.BED[i][1]);}
foreach(var r in ROOMS){if(!jt(r.stairs)){continue;}var cx=(r.x + r.w / 2f) * TS;var cy=(r.y + r.h / 2f) * TS;c.fillCol="rgba(0,0,0,.6)";c.fillRect(cx - 22,cy - 8,44,16);c.fillCol="#ffd8a0";c.font="bold 9px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("↑" + r.stairs[0] + " · ↓" + r.stairs[1],cx,cy);}
for(int x=40;x <= 60;x+=4){var px=x * TS + 4;var py=21 * TS + 6;c.fillCol="#6a4a1a";c.fillRect(px,py - 14,22,18);c.fillCol="#1a1414";c.fillRect(px + 3,py - 11,16,12);c.fillCol="#4a3a32";c.beginPath();c.arc(px + 11,py - 6,4,0,TAU);c.fill();c.fillCol="#2a2028";c.fillRect(px + 5,py - 2,12,3);}
c.save();
c.translate(57 * TS + 16,31 * TS + 14);
c.rotate(-0.12f);
c.fillCol="#2a4a7a";
c.fillRect(-30,-9,46,18);
c.strokeCol="rgba(220,235,255,.8)";
c.lineWidth=1;
c.strokeRect(-27,-6,40,12);
c.beginPath();
c.arc(-14,0,4,0,TAU);
c.moveTo(-6,-5);
c.lineTo(8,5);
c.moveTo(-6,5);
c.lineTo(8,-5);
c.stroke();
c.restore();
c.save();
c.translate(55 * TS + 30,30 * TS + 26);
c.rotate(0.2f);
c.fillCol="#e8dcc0";
c.fillRect(-7,-5,14,10);
c.restore();
c.fillCol="rgba(60,30,24,.35)";
jeach(new[]{new float[]{10,0,53,0},new float[]{2,13,61,13},new float[]{1,28,62,28}},(_p0)=>{var (x0,y0,x1)=_p0;for(var x=x0;x <= x1;x++){if(tiles[(int)(I(x,y0))] == 1){c.fillRect(x * TS,y0 * TS + 4,TS - 1,6);}}});
jeach(new[]{("ЧЕРДАК",5,5.5f),("2 ЭТАЖ",0.2f,19.5f),("1 ЭТАЖ",0.2f,33)},(_p0)=>{var (t,x,y)=_p0;c.save();c.translate(x * TS + 12,y * TS);c.rotate(-PI / 2f);c.fillCol="rgba(255,220,170,.22)";c.font="bold 11px sans-serif";c.textAlign="center";c.fillText(t,0,0);c.restore();});
        }
        // [v_v34map.js] patch 1
        public static void drawLocker__1(Cv c, float px, float py, float shake)
        {
if(!jt(isWinslow())){{drawLocker__0(c,px,py,shake);return;}}
var x=px + ((jt(shake) ? Mathf.Sin(now() / 30f) * 1.5f : 0));
c.fillCol="rgba(0,0,0,.45)";
c.fillRect(x + 4,py + 5,26,28);
c.fillCol="#3a2414";
c.fillRect(x + 2,py + 1,28,29);
c.fillCol="#4e321c";
c.fillRect(x + 2,py + 1,28,4);
c.strokeCol="#1e1208";
c.lineWidth=1;
c.strokeRect(x + 3.5f,py + 5.5f,12,23);
c.strokeRect(x + 16.5f,py + 5.5f,12,23);
c.fillCol="#c8a040";
c.fillRect(x + 13,py + 16,2,3);
c.fillRect(x + 17,py + 16,2,3);
        }
        public static void __init_v_v34map_js()
        {
            try{O.BED=31;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.SHELF=32;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.FIREPL=33;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.SOFA=34;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.PIANO=35;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.BATH=36;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.DOLLS=37;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.COVER=38;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.BENCH=39;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.LOCKD=40;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.STOVE=41;}catch(Exception _ex){Debug.LogException(_ex);}
            try{O.CLOCK=42;}catch(Exception _ex){Debug.LogException(_ex);}
            try{SOLIDO.Add(1,1,1,1,1,1,1,1,1,1,1,1);}catch(Exception _ex){Debug.LogException(_ex);}
            try{MAPS.winslow=new O_winslow{id="winslow",name="Дом Винслоу",winslow=true,ROOMS=new List<O_ROOMS_e>{new O_ROOMS_e{id="attic",name="Чердак",x=10,y=1,w=18,h=10,floor="attic",wall="#3a2e22",fl=3},new O_ROOMS_e{id="workshop",name="Мастерская",x=29,y=1,w=14,h=10,floor="workshop",wall="#33302a",fl=3},new O_ROOMS_e{id="locked",name="Запертая комната",x=44,y=1,w=9,h=10,floor="oldrug",wall="#3a1e2a",fl=3},new O_ROOMS_e{id="st3_cor",name="Лестница на чердак",x=13,y=11,w=2,h=3,floor="stairs",wall="#2a2018",stairs=new List<float>{3,2}},new O_ROOMS_e{id="st4_cor",name="Лестница на чердак",x=39,y=11,w=2,h=3,floor="stairs",wall="#2a2018",stairs=new List<float>{3,2}},new O_ROOMS_e{id="wbed",name="Спальня Винслоу",x=2,y=14,w=14,h=4,floor="parquet",wall="#3a2a40",fl=2},new O_ROOMS_e{id="child",name="Детская",x=17,y=14,w=12,h=4,floor="kidrug",wall="#6a4a5a",fl=2},new O_ROOMS_e{id="bath",name="Ванная",x=30,y=14,w=7,h=4,floor="bathtile",wall="#3e5a56",fl=2},new O_ROOMS_e{id="aland_cor",name="Площадка у чердака",x=38,y=14,w=5,h=4,floor="parquet2",wall="#4a3426",fl=2},new O_ROOMS_e{id="guest",name="Гостевая спальня",x=44,y=14,w=18,h=4,floor="parquet2",wall="#2e3a4a",fl=2},new O_ROOMS_e{id="f2cor",name="Коридор второго этажа",x=2,y=19,w=60,h=2,floor="runner",wall="#4a2a22",fl=2},new O_ROOMS_e{id="bst_cor",name="Чёрная лестница",x=2,y=22,w=3,h=4,floor="planks2",wall="#3a2a1e",fl=2},new O_ROOMS_e{id="library",name="Библиотека",x=6,y=22,w=19,h=4,floor="parquet2",wall="#2a3a2a",fl=2},new O_ROOMS_e{id="land_cor",name="Лестничная площадка",x=26,y=22,w=12,h=4,floor="runner",wall="#4a2a22",fl=2},new O_ROOMS_e{id="gallery",name="Портретная галерея",x=39,y=22,w=23,h=4,floor="parquet",wall="#4a2030",fl=2},new O_ROOMS_e{id="st1_cor",name="Главная лестница",x=30,y=26,w=3,h=3,floor="stairs",wall="#2a2018",stairs=new List<float>{2,1}},new O_ROOMS_e{id="st2_cor",name="Чёрная лестница",x=2,y=26,w=2,h=3,floor="stairs",wall="#2a2018",stairs=new List<float>{2,1}},new O_ROOMS_e{id="kitchen",name="Кухня",x=1,y=29,w=11,h=7,floor="kitchen",wall="#4a4436",fl=1},new O_ROOMS_e{id="dining",name="Столовая",x=13,y=29,w=12,h=7,floor="parquet",wall="#4a1e22",fl=1},new O_ROOMS_e{id="hall",name="Холл",x=26,y=29,w=12,h=10,floor="marble",wall="#3a2a1e",fl=1},new O_ROOMS_e{id="living",name="Гостиная с камином",x=39,y=29,w=12,h=7,floor="oldrug",wall="#3a2a1a",fl=1},new O_ROOMS_e{id="study",name="Кабинет Винслоу",x=52,y=29,w=11,h=7,floor="parquet2",wall="#2a2a3a",fl=1},new O_ROOMS_e{id="f1cor",name="Галерея первого этажа",x=1,y=37,w=62,h=2,floor="runner",wall="#4a2a22",fl=1}},WALL_T=new List<List<float>>{},DOOR_T=new List<List<float>>{new float[]{28,8},new float[]{8,18},new float[]{22,18},new float[]{33,18},new float[]{52,18},new float[]{16,15},new float[]{43,16},new float[]{11,21},new float[]{45,21},new float[]{25,23},new float[]{6,36},new float[]{21,36},new float[]{48,36},new float[]{57,36},new float[]{25,32},new float[]{51,33}},OPEN_T=new List<List<float>>{new float[]{28,4},new float[]{28,5},WH_LOCK,new float[]{39,18},new float[]{40,18},new float[]{41,18},new float[]{2,21},new float[]{3,21},new float[]{4,21},new float[]{19,21},new float[]{20,21},new float[]{28,21},new float[]{29,21},new float[]{30,21},new float[]{31,21},new float[]{32,21},new float[]{33,21},new float[]{34,21},new float[]{55,21},new float[]{56,21},new float[]{5,24},new float[]{38,23},new float[]{38,24},new float[]{17,36},new float[]{18,36},new float[]{42,36},new float[]{43,36},new float[]{12,31},new float[]{12,32},new float[]{38,31},new float[]{38,32}},GATE_DEF=new List<O_GATE_DEF_e>{new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{0,37},new float[]{0,38}},side=-1,name="Чёрный ход"},new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{63,37},new float[]{63,38}},side=1,name="Парадная дверь"}},GEN_T=new List<List<float>>{new float[]{19,4},new float[]{36,7},new float[]{13,24},new float[]{24,15},new float[]{54,15},new float[]{9,33},new float[]{60,33}},LOCKER_T=new List<List<float>>{new float[]{10,1},new float[]{27,10},new float[]{29,10},new float[]{52,1},new float[]{2,14},new float[]{11,14},new float[]{28,14},new float[]{44,14},new float[]{61,14},new float[]{6,25},new float[]{24,25},new float[]{37,22},new float[]{61,25},new float[]{1,35},new float[]{11,35},new float[]{13,29},new float[]{24,35},new float[]{37,29},new float[]{39,35},new float[]{62,35}},TABLE_T=new List<List<float>>{new float[]{5,32},new float[]{6,32},new float[]{15,32},new float[]{16,32},new float[]{17,32},new float[]{19,32},new float[]{20,32},new float[]{21,32},new float[]{21,24}},ARCADE_T=new List<List<float>>{},COUNTER_T=new List<List<float>>{new float[]{5,29},new float[]{6,29},new float[]{7,29}},CRATE_T=new List<List<float>>{new float[]{10,10},new float[]{26,1},new float[]{27,1},new float[]{11,6}},DESK_T=new List<List<float>>{new float[]{56,31},new float[]{57,31},new float[]{58,31},new float[]{48,2},new float[]{49,2}},BOILER_T=new List<List<float>>{},RACK_T=new List<List<float>>{new float[]{41,1},new float[]{42,1}},PRIZE_T=new List<List<float>>{},BIG_T=new List<List<float>>{},CAR_T=new List<List<float>>{},BOOTH_T=new List<List<float>>{},STAND_T=new List<List<float>>{},TREE_T=new List<List<float>>{},EXTRA=new O_EXTRA{BED=new[]{new float[]{4,15},new float[]{4,16},new float[]{27,15},new float[]{27,16},new float[]{47,14},new float[]{47,15},new float[]{57,14},new float[]{57,15}},SHELF=new[]{new float[]{6,22},new float[]{7,22},new float[]{8,22},new float[]{14,22},new float[]{15,22},new float[]{16,22},new float[]{23,22},new float[]{24,22},new float[]{8,24},new float[]{9,24},new float[]{16,24},new float[]{17,24},new float[]{52,29},new float[]{53,29},new float[]{61,29},new float[]{62,29},new float[]{50,1}},FIREPL=new[]{new float[]{40,29},new float[]{41,29}},SOFA=new[]{new float[]{40,33},new float[]{41,33},new float[]{42,25},new float[]{43,25}},PIANO=new[]{new float[]{50,23},new float[]{51,23}},BATH=new[]{new float[]{35,14},new float[]{36,14}},DOLLS=new[]{new float[]{19,14},new float[]{20,14},new float[]{21,14}},COVER=new[]{new float[]{12,3},new float[]{13,3},new float[]{16,6},new float[]{17,6},new float[]{22,2},new float[]{23,2},new float[]{24,8},new float[]{20,8},new float[]{34,4},new float[]{35,4},new float[]{51,8}},BENCH=new[]{new float[]{31,1},new float[]{32,1},new float[]{33,1},new float[]{36,1},new float[]{37,1}},LOCKD=new float[]{WH_LOCK},STOVE=new[]{new float[]{9,29},new float[]{10,29}},CLOCK=new[]{new float[]{26,29},new float[]{26,22}}},VENT_PAIRS=new List<List<List<float>>>{new[]{new float[]{30,14},new float[]{1,32}},new[]{new float[]{30,8},new float[]{23,29}}},GRATE_T=new List<List<float>>{new float[]{15,9},new float[]{38,3},new float[]{6,15},new float[]{33,16},new float[]{50,17},new float[]{20,23},new float[]{48,24},new float[]{8,34},new float[]{19,34},new float[]{33,31},new float[]{45,33},new float[]{55,34}},SPEAKER_T=new List<List<float>>{new float[]{24,4},new float[]{40,9},new float[]{12,16},new float[]{49,16},new float[]{29,23},new float[]{60,22},new float[]{4,31},new float[]{29,34},new float[]{46,35},new float[]{54,33}},STAGE_Z=new O_STAGE_Z{x0=44,y0=29,x1=50,y1=30},STAGE_SLOTS=new List<List<float>>{new float[]{45,29},new float[]{47,29},new float[]{49,29},new float[]{46,30}},STAGE_TGT=new List<float>{47,30},curtain=new O_curtain{x0=44,x1=51,y=29},SURV_SPAWN=new List<List<float>>{new float[]{29,37},new float[]{31,38},new float[]{33,37},new float[]{35,38}},KILL_SPAWN=new List<float>{35,9},NOTE_SPOTS=new List<List<float>>{new float[]{20,6},new float[]{33,9},new float[]{6,17},new float[]{25,17},new float[]{34,16},new float[]{59,16},new float[]{14,23},new float[]{35,24},new float[]{58,24},new float[]{3,34},new float[]{22,30},new float[]{35,33},new float[]{46,34},new float[]{59,34},new float[]{40,19},new float[]{10,19},new float[]{25,7}},GLOW_T=new List<List<float>>{new float[]{40,29},new float[]{41,29}},LAMP_DEF=new List<List<float>>{(18,5,190,0.42f,2,"#d8c8a0"),(36,4,170,0.55f,1,"#ffe0a0"),(48,5,130,0.35f,2,"#c0a0ff"),(8,15.5f,150,0.45f,0,"#ffd0a0"),(22,15.5f,150,0.45f,1,"#ffb0d0"),(33,15.5f,110,0.45f,0,"#d0f0ff"),(40,15.5f,100,0.35f,2,"#ffd0a0"),(52,15.5f,190,0.45f,0,"#ffe0b0"),(12,19.5f,110,0.4f,0,"#ffd8a0"),(31,19.5f,110,0.4f,1,"#ffd8a0"),(50,19.5f,110,0.4f,0,"#ffd8a0"),(15,23.5f,190,0.45f,1,"#ffd890"),(31,23.5f,150,0.5f,0,"#ffe0b0"),(50,23.5f,190,0.45f,0,"#ffe0b0"),(6,32,170,0.5f,0,"#f0f0d0"),(19,31,170,0.55f,0,"#ffd8a0"),(31.5f,32,220,0.6f,0,"#ffe0b0"),(41,30.5f,160,0.6f,1,"#ff9a50"),(47,30,120,0.45f,0,"#ffb0d0"),(57,32,160,0.5f,2,"#c8e0ff"),(10,37.5f,120,0.4f,0,"#ffd8a0"),(50,37.5f,120,0.4f,2,"#ffd8a0")}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{MAPS.winslow.BED_HIDE=MAPS.winslow.EXTRA.BED.WhereL((p,i)=>i % 2 == 0);}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(MAPS.winslow.LAMP_DEF,(l)=>{l.fl=whFloorOfY(l[1] * TS + 16);});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
