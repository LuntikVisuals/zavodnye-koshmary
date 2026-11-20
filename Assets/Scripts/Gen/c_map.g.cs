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
        // [c_map.js]
        public static float TS=32;
        // [c_map.js]
        public static float MW=64;
        // [c_map.js]
        public static float MH=40;
        // [c_map.js]
        public static float NT=MW * MH;
        // [c_map.js]
        public static object tiles=new Uint8Array(NT);
        // [c_map.js]
        public static object roomOf=(new Int8Array(NT)).fill(-1);
        // [c_map.js]
        public static object objAt=new Uint8Array(NT);
        // [c_map.js]
        public static List<float> SOLIDO=new List<float>{0,1,1,1,1,1,1,0,1,1,1,1,1,1,1,1,1};
        // [c_map.js]
        public static Dictionary<string,object> MAPS=new Dictionary<string,object>{};
        // [c_map.js]
        public static string CUR_MAP="";
        // [c_map.js]
        public static bool CUR_HALLO=false;
        // [c_map.js]
        public static object MAPDEF=null;
        // [c_map.js]
        public static List<O_ROOMS_e> ROOMS;
        // [c_map.js]
        public static List<List<float>> DOOR_T;
        // [c_map.js]
        public static List<List<float>> OPEN_T;
        // [c_map.js]
        public static List<O_GATE_DEF_e> GATE_DEF;
        // [c_map.js]
        public static List<List<float>> GEN_T;
        // [c_map.js]
        public static List<List<float>> LOCKER_T;
        // [c_map.js]
        public static List<List<float>> TABLE_T;
        // [c_map.js]
        public static List<List<float>> ARCADE_T;
        // [c_map.js]
        public static List<List<float>> COUNTER_T;
        // [c_map.js]
        public static List<List<float>> CRATE_T;
        // [c_map.js]
        public static List<List<float>> DESK_T;
        // [c_map.js]
        public static List<List<float>> BOILER_T;
        // [c_map.js]
        public static List<List<float>> RACK_T;
        // [c_map.js]
        public static List<List<float>> PRIZE_T;
        // [c_map.js]
        public static List<List<List<float>>> VENT_PAIRS;
        // [c_map.js]
        public static List<List<float>> GRATE_T;
        // [c_map.js]
        public static List<List<float>> SPEAKER_T;
        // [c_map.js]
        public static O_STAGE_Z STAGE_Z;
        // [c_map.js]
        public static List<List<float>> STAGE_SLOTS;
        // [c_map.js]
        public static List<float> STAGE_TGT;
        // [c_map.js]
        public static List<List<float>> SURV_SPAWN;
        // [c_map.js]
        public static List<float> KILL_SPAWN;
        // [c_map.js]
        public static List<List<float>> LAMP_DEF;
        // [c_map.js]
        public static List<List<float>> NOTE_SPOTS;
        // [c_map.js]
        public static List<List<float>> GLOW_T;
        // [c_map.js]
        public static List<object> WALL_T;
        // [c_map.js]
        public static List<object> BIG_T;
        // [c_map.js]
        public static List<object> CAR_T;
        // [c_map.js]
        public static List<object> BOOTH_T;
        // [c_map.js]
        public static List<object> STAND_T;
        // [c_map.js]
        public static List<object> TREE_T;
        // [c_map.js]
        public static List<string> MAP_KEYS=new List<string>{"ROOMS","DOOR_T","OPEN_T","GATE_DEF","GEN_T","LOCKER_T","TABLE_T","ARCADE_T","COUNTER_T","CRATE_T","DESK_T","BOILER_T","RACK_T","PRIZE_T","VENT_PAIRS","GRATE_T","SPEAKER_T","STAGE_Z","STAGE_SLOTS","STAGE_TGT","SURV_SPAWN","KILL_SPAWN","LAMP_DEF","NOTE_SPOTS","GLOW_T","WALL_T","BIG_T","CAR_T","BOOTH_T","STAND_T","TREE_T"};
        // [c_map.js]
        public static List<object> STATIC_GLOW=new List<object>{};
        // [c_map.js]
        public static List<object> LAMPS=new List<object>{};
        // [c_map.js]
        public static object litGrid=new Float32Array(NT);
        // [c_map.js]
        public static Dictionary<string,object> DOORS=new Dictionary<string,object>{};
        // [c_map.js]
        public static Dictionary<string,object> GATEMAP=new Dictionary<string,object>{};
        // [c_map.js]
        public static List<object> DOORLIST=new List<object>{};
        // [c_map.js]
        public static bool lampCalc=false;
        // [c_map.js]
        public static void resetDoors()
        {
DOORS=new O_DOORS{};
DOORLIST=new List<object>{};
jeach(DOOR_T,(_p0)=>{var (x,y)=_p0;var d=new O_d{x=x,y=y,i=I(x,y),open=random() < 0.55f,broken=false,push=0,last=0,anim=0,vert=(tiles[(int)(I(x,y - 1))] == 1 && tiles[(int)(I(x,y + 1))] == 1)};d.anim=(jt(d.open) ? 1 : 0);DOORS[(int)d.i]=d;DOORLIST.Add(d);});
GATEMAP=new O_GATEMAP{};
        }
        // [c_map.js]
        public static object exploreCb=null;
        // [c_map.js]
        public static O_PF PF=new O_PF{g=new Float32Array(NT),from=new Int32Array(NT),stamp=new Int32Array(NT),closed=new Int32Array(NT),cur=1,heap=new List<object>{}};
        // [c_map.js]
        public static float PF_BLOCK=-1;
        // [c_map.js]
        public static object HAZ=new Float32Array(NT);
        // [c_map.js]
        public static void star(Cv c, float x, float y, float r)
        {
c.beginPath();
for(int i=0;i < 10;i++){var a=i / 10f * TAU - PI / 2f;var rr=(jt(i % 2) ? r * 0.45f : r);c.lineTo(x + Mathf.Cos(a) * rr,y + Mathf.Sin(a) * rr);}
c.closePath();
c.fill();
        }
        // [c_map.js]
        public static void partyHat(Cv c, float x, float y, float a, float R)
        {
c.save();
c.translate(x,y);
c.rotate(a);
c.fillCol=pick(new string[]{"#e84","#4ae","#e4a","#9e4"});
c.beginPath();
c.moveTo(-6,5);
c.lineTo(6,5);
c.lineTo(0,-9);
c.closePath();
c.fill();
c.fillCol="#fff";
c.fillRect(-5,0,10,2);
c.restore();
        }
        // [c_map.js]
        public static void drawLocker__0(Cv c, float px, float py, float shake)
        {
var x=px + ((jt(shake) ? Mathf.Sin(now() / 30f) * 1.5f : 0));
c.fillCol="rgba(0,0,0,.45)";
c.fillRect(x + 4,py + 5,26,28);
c.fillCol="#3d4c58";
c.fillRect(x + 3,py + 1,26,29);
c.fillCol="#55697a";
c.fillRect(x + 3,py + 1,26,4);
c.strokeCol="#222c33";
c.lineWidth=1;
c.strokeRect(x + 3.5f,py + 1.5f,25,28);
c.beginPath();
c.moveTo(x + 16,py + 5);
c.lineTo(x + 16,py + 30);
c.stroke();
c.fillCol="#1a2228";
for(int k=0;k < 3;k++){c.fillRect(x + 6,py + 9 + k * 3,7,1.5f);c.fillRect(x + 19,py + 9 + k * 3,7,1.5f);}
c.fillCol="#aab";
c.fillRect(x + 13,py + 18,2,5);
c.fillRect(x + 17,py + 18,2,5);
        }
        // [c_map.js]
        public static bool isHedgeWall(float x, float y)
        {
foreach(var (dx,dy) in new[]{new float[]{0,1},new float[]{0,-1},new float[]{1,0},new float[]{-1,0}}){var xx=x + dx;var yy=y + dy;if((!jt(inB(xx,yy)) || tiles[(int)(I(xx,yy))] == 1)){continue;}var r=ROOMS[roomOf[(int)(I(xx,yy))]];if((jt(r) && !jt(r.hedge))){return false;}}
return true;
        }
        // [c_map.js]
        public static void jackO(Cv c, float x, float y, float r, float lit)
        {
c.fillCol="#d8701a";
c.beginPath();
c.ellipse(x - r * 0.45f,y,r * 0.6f,r * 0.85f,0,0,TAU);
c.ellipse(x + r * 0.45f,y,r * 0.6f,r * 0.85f,0,0,TAU);
c.fill();
c.fillCol="#e8842a";
c.beginPath();
c.ellipse(x,y,r * 0.6f,r * 0.9f,0,0,TAU);
c.fill();
c.fillCol="#3a6a1a";
c.fillRect(x - 1,y - r - 2,2.5f,3.5f);
c.fillCol=(jt(lit) ? "#ffe066" : "#3a1a06");
c.beginPath();
c.moveTo(x - r * 0.55f,y - r * 0.15f);
c.lineTo(x - r * 0.2f,y - r * 0.15f);
c.lineTo(x - r * 0.38f,y - r * 0.45f);
c.closePath();
c.moveTo(x + r * 0.55f,y - r * 0.15f);
c.lineTo(x + r * 0.2f,y - r * 0.15f);
c.lineTo(x + r * 0.38f,y - r * 0.45f);
c.closePath();
c.fill();
c.beginPath();
c.moveTo(x - r * 0.5f,y + r * 0.25f);
c.lineTo(x + r * 0.5f,y + r * 0.25f);
c.lineTo(x + r * 0.3f,y + r * 0.5f);
c.lineTo(x,y + r * 0.35f);
c.lineTo(x - r * 0.3f,y + r * 0.5f);
c.closePath();
c.fill();
        }
        public static void __init_c_map_js()
        {
            try{MAPS.pizza=new O_pizza{id="pizza",name="Пиццерия",ROOMS=new List<O_ROOMS_e>{new O_ROOMS_e{id="back",name="Закулисье",x=1,y=1,w=17,h=8,floor="concrete",wall="#3b3436"},new O_ROOMS_e{id="stage",name="Сцена",x=19,y=1,w=26,h=8,floor="wood",wall="#4a0f1c"},new O_ROOMS_e{id="store",name="Склад",x=46,y=1,w=17,h=8,floor="concrete",wall="#3a3a33"},new O_ROOMS_e{id="ncor",name="Северный коридор",x=1,y=10,w=62,h=2,floor="hall",wall="#4b2a20"},new O_ROOMS_e{id="arc",name="Игровой зал",x=1,y=13,w=15,h=13,floor="carpet",wall="#2b1a48"},new O_ROOMS_e{id="wcor",name="Западный проход",x=17,y=12,w=2,h=15,floor="hall",wall="#4b2a20"},new O_ROOMS_e{id="dine",name="Обеденный зал",x=20,y=13,w=24,h=13,floor="checker",wall="#5c1f2e"},new O_ROOMS_e{id="ecor",name="Восточный проход",x=45,y=12,w=2,h=15,floor="hall",wall="#4b2a20"},new O_ROOMS_e{id="kit",name="Кухня",x=48,y=13,w=15,h=13,floor="tile",wall="#7d8a8c"},new O_ROOMS_e{id="scor",name="Южный коридор",x=1,y=27,w=62,h=2,floor="hall",wall="#4b2a20"},new O_ROOMS_e{id="off",name="Офис охраны",x=1,y=30,w=12,h=9,floor="office",wall="#3c4450"},new O_ROOMS_e{id="party",name="Праздничная комната",x=14,y=30,w=17,h=9,floor="party",wall="#1f5050"},new O_ROOMS_e{id="prize",name="Призовой уголок",x=32,y=30,w=14,h=9,floor="carpet2",wall="#5a3a10"},new O_ROOMS_e{id="boil",name="Котельная",x=47,y=30,w=16,h=9,floor="concrete",wall="#3a2a20"}},DOOR_T=new List<List<float>>{new float[]{7,9},new float[]{18,4},new float[]{45,6},new float[]{55,9},new float[]{4,26},new float[]{47,16},new float[]{58,12},new float[]{6,29},new float[]{13,35},new float[]{56,29}},OPEN_T=new List<List<float>>{new float[]{28,9},new float[]{29,9},new float[]{35,9},new float[]{36,9},new float[]{8,12},new float[]{9,12},new float[]{16,18},new float[]{16,19},new float[]{19,16},new float[]{19,17},new float[]{44,21},new float[]{44,22},new float[]{30,12},new float[]{31,12},new float[]{32,12},new float[]{33,12},new float[]{25,26},new float[]{26,26},new float[]{37,26},new float[]{38,26},new float[]{52,26},new float[]{53,26},new float[]{21,29},new float[]{22,29},new float[]{38,29},new float[]{39,29},new float[]{46,35}},GATE_DEF=new List<O_GATE_DEF_e>{new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{0,10},new float[]{0,11}},side=-1,name="Западный выход"},new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{63,27},new float[]{63,28}},side=1,name="Восточный выход"}},GEN_T=new List<List<float>>{new float[]{9,4},new float[]{56,4},new float[]{8,19},new float[]{55,21},new float[]{8,34},new float[]{22,34},new float[]{55,34}},LOCKER_T=new List<List<float>>{new float[]{12,1},new float[]{13,1},new float[]{19,8},new float[]{44,8},new float[]{46,8},new float[]{61,1},new float[]{1,13},new float[]{1,25},new float[]{15,25},new float[]{20,13},new float[]{43,25},new float[]{62,25},new float[]{48,25},new float[]{1,38},new float[]{12,30},new float[]{30,38},new float[]{14,30},new float[]{45,38},new float[]{32,30},new float[]{62,38},new float[]{47,38}},TABLE_T=new List<List<float>>{new float[]{23,16},new float[]{27,16},new float[]{36,16},new float[]{40,16},new float[]{23,22},new float[]{27,22},new float[]{36,22},new float[]{40,22},new float[]{31,19},new float[]{17,32},new float[]{27,32},new float[]{18,37},new float[]{26,37}},ARCADE_T=new List<List<float>>{new float[]{3,13},new float[]{4,13},new float[]{5,13},new float[]{11,13},new float[]{12,13},new float[]{13,13},new float[]{4,21},new float[]{5,21},new float[]{11,21},new float[]{12,21}},COUNTER_T=new List<List<float>>{new float[]{49,14},new float[]{50,14},new float[]{51,14},new float[]{52,14},new float[]{53,14},new float[]{56,17},new float[]{57,17},new float[]{58,17},new float[]{60,22},new float[]{61,22}},CRATE_T=new List<List<float>>{new float[]{48,2},new float[]{49,2},new float[]{48,3},new float[]{52,6},new float[]{53,6},new float[]{60,5},new float[]{60,6},new float[]{3,3},new float[]{4,3},new float[]{14,6},new float[]{59,36},new float[]{50,37}},DESK_T=new List<List<float>>{new float[]{4,31},new float[]{5,31},new float[]{6,31}},BOILER_T=new List<List<float>>{new float[]{50,31},new float[]{51,31},new float[]{60,31},new float[]{61,31}},RACK_T=new List<List<float>>{new float[]{2,1},new float[]{3,1},new float[]{4,1},new float[]{6,1}},PRIZE_T=new List<List<float>>{new float[]{35,32},new float[]{36,32},new float[]{37,32},new float[]{38,32},new float[]{39,32},new float[]{40,32},new float[]{41,32}},VENT_PAIRS=new List<List<List<float>>>{new[]{new float[]{2,31},new float[]{2,7}},new[]{new float[]{62,14},new float[]{61,37}},new[]{new float[]{2,24},new float[]{15,38}}},GRATE_T=new List<List<float>>{new float[]{22,6},new float[]{42,7},new float[]{9,6},new float[]{58,3},new float[]{9,17},new float[]{33,24},new float[]{52,19},new float[]{17,22},new float[]{45,18},new float[]{9,36},new float[]{24,36},new float[]{40,35},new float[]{54,37},new float[]{30,10},new float[]{30,28}},SPEAKER_T=new List<List<float>>{new float[]{15,6},new float[]{40,6},new float[]{58,7},new float[]{8,24},new float[]{31,24},new float[]{52,24},new float[]{10,37},new float[]{28,31},new float[]{43,36},new float[]{50,35}},STAGE_Z=new O_STAGE_Z{x0=24,y0=1,x1=39,y1=4},STAGE_SLOTS=new List<List<float>>{new float[]{27,2},new float[]{30,2},new float[]{33,2},new float[]{36,2}},SURV_SPAWN=new List<List<float>>{new float[]{29,27},new float[]{31,28},new float[]{33,27},new float[]{35,28}},KILL_SPAWN=new List<float>{31,6},NOTE_SPOTS=new List<List<float>>{new float[]{10,35},new float[]{7,37},new float[]{4,36},new float[]{29,20},new float[]{52,28},new float[]{55,5},new float[]{22,31},new float[]{61,20},new float[]{10,5},new float[]{33,6},new float[]{14,22},new float[]{40,25},new float[]{58,24},new float[]{42,37},new float[]{17,2},new float[]{3,28}},GLOW_T=new List<List<float>>{new float[]{3,13},new float[]{4,13},new float[]{5,13},new float[]{11,13},new float[]{12,13},new float[]{13,13},new float[]{4,21},new float[]{5,21},new float[]{11,21},new float[]{12,21},new float[]{5,31}},STAGE_TGT=new List<float>{31,3},curtain=new O_curtain{x0=19,x1=45,y=1},WALL_T=new List<List<float>>{},BIG_T=new List<List<float>>{},CAR_T=new List<List<float>>{},BOOTH_T=new List<List<float>>{},STAND_T=new List<List<float>>{},TREE_T=new List<List<float>>{},LAMP_DEF=new List<List<float>>{(9,4,150,0.5f,2,"#ffd9a0"),(25,4,170,0.75f,0,"#ffb0d0"),(38,4,170,0.7f,1,"#a0c8ff"),(54,4,140,0.5f,1,"#fff0c0"),(10,10.5f,120,0.45f,1,"#ffe0b0"),(30,10.5f,130,0.5f,0,"#ffe0b0"),(50,10.5f,120,0.45f,2,"#ffe0b0"),(8,17,170,0.6f,1,"#d0a0ff"),(8,23,120,0.5f,0,"#a0e0ff"),(25,16,160,0.62f,0,"#ffe2b0"),(38,16,160,0.6f,1,"#ffe2b0"),(25,23,160,0.55f,2,"#ffe2b0"),(38,23,160,0.62f,0,"#ffe2b0"),(55,17,170,0.7f,0,"#e8f4ff"),(55,23,120,0.5f,1,"#e8f4ff"),(12,27.5f,120,0.45f,1,"#ffe0b0"),(32,27.5f,130,0.5f,0,"#ffe0b0"),(52,27.5f,120,0.45f,1,"#ffe0b0"),(6,34,130,0.7f,0,"#fff0c8"),(22,34,160,0.55f,1,"#a0fff0"),(38,35,150,0.6f,0,"#ffe080"),(55,34,140,0.5f,2,"#ffa060"),(17.5f,19,100,0.4f,0,"#ffe0b0"),(45.5f,19,100,0.4f,2,"#ffe0b0")}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{MAPS.park=new O_park{id="park",name="Парк",outdoor=true,ROOMS=new List<O_ROOMS_e>{new O_ROOMS_e{id="wheel",name="Колесо обозрения",x=1,y=1,w=18,h=10,floor="grass",wall="#1d3a22",hedge=1},new O_ROOMS_e{id="haunt",name="Дом страха",x=20,y=1,w=24,h=10,floor="haunt",wall="#3a1838"},new O_ROOMS_e{id="bumper",name="Автодром",x=45,y=1,w=18,h=10,floor="rink",wall="#2a3a4a"},new O_ROOMS_e{id="ncor",name="Северная аллея",x=1,y=12,w=62,h=2,floor="path",wall="#1d3a22",hedge=1},new O_ROOMS_e{id="tickets",name="Кассы у ворот",x=1,y=15,w=15,h=11,floor="cobble",wall="#5a3a22"},new O_ROOMS_e{id="wcor",name="Западная дорожка",x=17,y=14,w=2,h=13,floor="path",wall="#1d3a22",hedge=1},new O_ROOMS_e{id="plaza",name="Площадь с каруселью",x=20,y=15,w=24,h=11,floor="cobble",wall="#1d3a22",hedge=1},new O_ROOMS_e{id="ecor",name="Восточная дорожка",x=45,y=14,w=2,h=13,floor="path",wall="#1d3a22",hedge=1},new O_ROOMS_e{id="food",name="Фуд-корт",x=48,y=15,w=15,h=11,floor="deck",wall="#6a2a1a"},new O_ROOMS_e{id="scor",name="Южная аллея",x=1,y=27,w=62,h=2,floor="path",wall="#1d3a22",hedge=1},new O_ROOMS_e{id="tunnel",name="Техтоннели",x=1,y=30,w=12,h=9,floor="concrete",wall="#2e2e30"},new O_ROOMS_e{id="pizza",name="Пиццерия Windup",x=14,y=30,w=17,h=9,floor="checker",wall="#5c1f2e"},new O_ROOMS_e{id="gallery",name="Тир",x=32,y=30,w=14,h=9,floor="carpet2",wall="#5a3a10"},new O_ROOMS_e{id="shed",name="Мастерская",x=47,y=30,w=16,h=9,floor="concrete",wall="#3a2a20"}},WALL_T=new List<List<float>>{new float[]{27,1},new float[]{27,2},new float[]{27,3},new float[]{27,4},new float[]{27,5},new float[]{27,6},new float[]{27,7},new float[]{36,4},new float[]{36,5},new float[]{36,6},new float[]{36,7},new float[]{36,8},new float[]{36,9},new float[]{36,10},new float[]{1,32},new float[]{2,32},new float[]{3,32},new float[]{4,32},new float[]{5,32},new float[]{6,32},new float[]{7,32},new float[]{8,32},new float[]{9,32},new float[]{4,35},new float[]{5,35},new float[]{6,35},new float[]{7,35},new float[]{8,35},new float[]{9,35},new float[]{10,35},new float[]{11,35},new float[]{12,35}},DOOR_T=new List<List<float>>{new float[]{23,11},new float[]{40,11},new float[]{19,3},new float[]{44,8},new float[]{47,18},new float[]{55,26},new float[]{6,29},new float[]{54,29},new float[]{13,37},new float[]{31,35},new float[]{46,36}},OPEN_T=new List<List<float>>{new float[]{8,11},new float[]{9,11},new float[]{10,11},new float[]{52,11},new float[]{53,11},new float[]{54,11},new float[]{6,14},new float[]{7,14},new float[]{8,14},new float[]{30,14},new float[]{31,14},new float[]{32,14},new float[]{33,14},new float[]{55,14},new float[]{56,14},new float[]{16,21},new float[]{16,22},new float[]{19,18},new float[]{19,19},new float[]{44,21},new float[]{44,22},new float[]{5,26},new float[]{6,26},new float[]{25,26},new float[]{26,26},new float[]{37,26},new float[]{38,26},new float[]{15,29},new float[]{16,29},new float[]{28,29},new float[]{29,29},new float[]{38,29},new float[]{39,29}},GATE_DEF=new List<O_GATE_DEF_e>{new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{0,19},new float[]{0,20}},side=-1,name="Западные ворота"},new O_GATE_DEF_e{tiles=new List<List<float>>{new float[]{63,19},new float[]{63,20}},side=1,name="Восточные ворота"}},GEN_T=new List<List<float>>{new float[]{4,4},new float[]{40,2},new float[]{58,8},new float[]{24,22},new float[]{57,23},new float[]{7,37},new float[]{55,33}},LOCKER_T=new List<List<float>>{new float[]{1,1},new float[]{18,1},new float[]{20,1},new float[]{28,1},new float[]{43,10},new float[]{62,1},new float[]{45,10},new float[]{1,25},new float[]{15,25},new float[]{43,15},new float[]{62,25},new float[]{48,25},new float[]{12,30},new float[]{1,38},new float[]{14,38},new float[]{30,38},new float[]{32,38},new float[]{45,38},new float[]{62,38},new float[]{47,30}},TABLE_T=new List<List<float>>{new float[]{51,19},new float[]{55,21},new float[]{59,19},new float[]{52,23},new float[]{16,35},new float[]{20,36},new float[]{24,36}},ARCADE_T=new List<List<float>>{new float[]{30,36},new float[]{30,37}},COUNTER_T=new List<List<float>>{},CRATE_T=new List<List<float>>{new float[]{22,7},new float[]{25,3},new float[]{30,9},new float[]{33,3},new float[]{39,8},new float[]{42,5},new float[]{50,32},new float[]{51,32},new float[]{60,31},new float[]{48,37}},DESK_T=new List<List<float>>{},BOILER_T=new List<List<float>>{new float[]{2,30},new float[]{12,33},new float[]{1,36},new float[]{12,38}},RACK_T=new List<List<float>>{new float[]{57,30},new float[]{58,30},new float[]{59,30}},PRIZE_T=new List<List<float>>{new float[]{34,32},new float[]{35,32},new float[]{36,32},new float[]{37,32},new float[]{40,32},new float[]{41,32},new float[]{42,32},new float[]{43,32}},BIG_T=new List<List<float>>{new float[]{30,18},new float[]{31,18},new float[]{32,18},new float[]{33,18},new float[]{30,19},new float[]{31,19},new float[]{32,19},new float[]{33,19},new float[]{30,20},new float[]{31,20},new float[]{32,20},new float[]{33,20},new float[]{30,21},new float[]{31,21},new float[]{32,21},new float[]{33,21},new float[]{9,6},new float[]{10,6},new float[]{9,7},new float[]{10,7}},CAR_T=new List<List<float>>{new float[]{48,3},new float[]{51,6},new float[]{55,2},new float[]{59,4},new float[]{49,8}},BOOTH_T=new List<List<float>>{new float[]{3,15},new float[]{4,15},new float[]{10,15},new float[]{11,15}},STAND_T=new List<List<float>>{new float[]{50,15},new float[]{51,15},new float[]{59,15},new float[]{60,15}},TREE_T=new List<List<float>>{new float[]{21,16},new float[]{42,16},new float[]{21,24},new float[]{42,24},new float[]{14,17},new float[]{2,9},new float[]{16,3},new float[]{3,17}},VENT_PAIRS=new List<List<List<float>>>{new[]{new float[]{3,38},new float[]{2,24}},new[]{new float[]{11,30},new float[]{21,10}},new[]{new float[]{61,37},new float[]{61,10}}},GRATE_T=new List<List<float>>{new float[]{5,8},new float[]{30,5},new float[]{41,5},new float[]{50,9},new float[]{10,13},new float[]{40,12},new float[]{12,20},new float[]{26,17},new float[]{38,24},new float[]{53,21},new float[]{22,27},new float[]{50,28},new float[]{8,33},new float[]{24,37},new float[]{40,34},new float[]{58,36}},SPEAKER_T=new List<List<float>>{new float[]{14,6},new float[]{33,8},new float[]{56,5},new float[]{9,23},new float[]{31,24},new float[]{54,23},new float[]{8,31},new float[]{27,37},new float[]{42,37},new float[]{52,35}},STAGE_Z=new O_STAGE_Z{x0=18,y0=30,x1=26,y1=32},STAGE_SLOTS=new List<List<float>>{new float[]{19,31},new float[]{21,31},new float[]{23,31},new float[]{25,31}},STAGE_TGT=new List<float>{22,31},curtain=new O_curtain{x0=17,x1=28,y=30},SURV_SPAWN=new List<List<float>>{new float[]{29,12},new float[]{31,13},new float[]{33,12},new float[]{35,13}},KILL_SPAWN=new List<float>{22,34},NOTE_SPOTS=new List<List<float>>{new float[]{3,2},new float[]{16,9},new float[]{22,3},new float[]{33,2},new float[]{42,9},new float[]{61,3},new float[]{13,22},new float[]{35,24},new float[]{61,17},new float[]{2,31},new float[]{11,37},new float[]{29,33},new float[]{44,31},new float[]{61,34},new float[]{20,25},new float[]{6,23}},GLOW_T=new List<List<float>>{new float[]{30,36},new float[]{30,37}},LAMP_DEF=new List<List<float>>{(10,4.5f,200,0.55f,0,"#ffd0ff"),(23,5,110,0.35f,2,"#a0ff9a"),(31,3,110,0.35f,1,"#b090ff"),(40,7,110,0.35f,2,"#ff7050"),(54,5,180,0.6f,1,"#80d0ff"),(6,12.5f,120,0.45f,0,"#ffe0a0"),(20,12.5f,120,0.45f,1,"#ffe0a0"),(44,12.5f,120,0.45f,0,"#ffe0a0"),(58,12.5f,120,0.45f,2,"#ffe0a0"),(8,19,150,0.55f,0,"#ffe2b0"),(31.5f,19.5f,210,0.7f,0,"#ffc0e0"),(24,16,120,0.4f,1,"#ffe2b0"),(39,24,120,0.4f,2,"#ffe2b0"),(55,19,170,0.6f,0,"#fff0c0"),(10,27.5f,120,0.45f,1,"#ffe0b0"),(33,27.5f,130,0.5f,0,"#ffe0b0"),(56,27.5f,120,0.45f,2,"#ffe0b0"),(6,31,90,0.4f,2,"#ffb060"),(22,32,160,0.65f,0,"#ffb0d0"),(22,36,120,0.45f,1,"#ffe2b0"),(38,33,140,0.55f,1,"#ffe080"),(55,34,140,0.5f,2,"#ffa060"),(17.5f,20,100,0.4f,0,"#ffe0b0"),(45.5f,20,100,0.4f,2,"#ffe0b0")}};}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
