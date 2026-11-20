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
        // [zc_v38d_voice.js]
        public static Dictionary<string,string> V38_LINES=new Dictionary<string,string>{{"j_start1","Представление начинается!"},{"j_start2","Кто хочет посмеяться?"},{"j_chase1","Куда же ты? Шоу только началось!"},{"j_chase2","Беги-беги, так даже веселее!"},{"j_hit1","Ха! Попался!"},{"j_hit2","Смешно, правда?"},{"j_catch1","Аплодисменты!"},{"j_catch2","Вот и конец номера."},{"j_box","Сюрприз!"},{"j_tp","А вот и я!"},{"j_fake","Почти получилось… почти!"},{"j_esc1","Ничего… я запомню."},{"j_esc2","Это была не смешная шутка."},{"j_win","Занавес!"},{"e_start1","Я всё ещё здесь…"},{"e_start2","Вы забыли обо мне."},{"e_chase1","От меня не уйти."},{"e_chase2","Я слышу каждый твой шаг."},{"e_hit1","Тише…"},{"e_hit2","Больно? Мне тоже было."},{"e_catch1","Теперь ты моя кукла."},{"e_catch2","Засыпай."},{"e_threads","Иди ко мне."},{"e_box","Послушай мою музыку…"},{"e_esc","Ты вернёшься."},{"e_win","Тишина… наконец-то."}};
        // [zc_v38d_voice.js]
        public static Dictionary<string,O_V38_EV_e> V38_EV=new Dictionary<string,O_V38_EV_e>{{"jester",new O_V38_EV_e{start=new List<string>{"j_start1","j_start2"},chase=new List<string>{"j_chase1","j_chase2"},hit=new List<string>{"j_hit1","j_hit2"},@catch=new List<string>{"j_catch1","j_catch2"},box=new string[]{"j_box"},tp=new string[]{"j_tp"},fake=new List<string>{"j_fake"},escape=new List<string>{"j_esc1","j_esc2"},win=new List<string>{"j_win"}}},{"echo",new O_V38_EV_e{start=new List<string>{"e_start1","e_start2"},chase=new List<string>{"e_chase1","e_chase2"},hit=new List<string>{"e_hit1","e_hit2"},@catch=new List<string>{"e_catch1","e_catch2"},threads=new List<string>{"e_threads"},box=new string[]{"e_box"},escape=new List<string>{"e_esc"},win=new List<string>{"e_win"}}}};
        // [zc_v38d_voice.js]
        public static Dictionary<string,string> V38_COL=new Dictionary<string,string>{{"j","#e070ff"},{"e","#9fe0d0"},{"jm","#e070ff"}};
        // [zc_v38d_voice.js]
        public static Dictionary<string,string> V38_WHO=new Dictionary<string,string>{{"j","Шут"},{"e","Эхо"},{"jm","Маска"}};
        // [zc_v38d_voice.js]
        public static Dictionary<string,float> V38_PRIO=new Dictionary<string,float>{{"start",1},{"win",1},{"catch",1}};
        // [zc_v38d_voice.js]
        public static object v38VoiceCur=null;
        // [zc_v38d_voice.js]
        public static O_v38PlayLine_r v38PlayLine(string id, float vol)
        {
var pre=(jsplit(id,"_"))[0];
try{if((typeof_(Audio) != "undefined" && !(((typeof_(navigator) != "undefined" && jt(navigator.webdriver)) && jt(window.__noVoice))))){var a=new Audio("voice/" + id + ".ogg");a.volume=Mathf.Max(0,Mathf.Min(1,((S.set.snd == null ? 0.8f : S.set.snd)) * ((float.IsNaN(vol) ? 1 : vol))));if((jt(v38VoiceCur) && !jt(v38VoiceCur.ended))){try{v38VoiceCur.pause();}catch(System.Exception e){}};v38VoiceCur=a;var p=a.play();if((jt(p) && jt(p.@catch))){p.@catch(()=>{});}}}catch(System.Exception e){}
return new O_v38PlayLine_r{txt=jor(jor(V38_LINES[id],jand(typeof_(V38_JM) != "undefined",V38_JM[id])),""),who=jor(V38_WHO[pre],""),col=jor(V38_COL[pre],"#fff")};
        }
        // [zc_v38d_voice.js]
        public static void v38Voice(Ent k, float ev)
        {
if(((!jt(G) || !jt(k)) || !jt(k.ch))){return;}
var id=k.ch.id;
var set=id;
var tb=V38_EV[set];
if(!jt(tb)){return;}
var L=tb[ev];
if(!jt(L)){return;}
var now=jor(G.t,0);
k.v38vT=jor(k.v38vT,-99);
if((!jt(V38_PRIO[ev]) && now - k.v38vT < ((ev == "chase" ? 9 : 3.2f)))){return;}
var me=G.you == k;var ls=(typeof_(listener) == "function" ? listener() : null);var d=(jt(ls) ? hypot(ls.x - k.x,ls.y - k.y) : 0);
if(((!jt(me) && !jt(V38_PRIO[ev])) && d > 620)){return;}
k.v38vT=now;
var line=L[(int)(((int)(random() * jlen(L))))];
var vol=((jt(me) || jt(V38_PRIO[ev])) ? 1 : Mathf.Max(0.25f,1 - d / 700f));
var r=v38PlayLine(line,vol);
G.v38sub=new O_v38sub{t=2.8f,txt=r.txt,who=r.who,col=r.col};
if(jt(G.v38stats)){G.v38stats.lines=(jor(G.v38stats.lines,0)) + 1;}
        }
        // [zc_v38d_voice.js] patch 1
        public static void drawV38HUD__1(float V)
        {
drawV38HUD__0(V);
var s=G.v38sub;
if((!jt(s) || s.t <= 0)){return;}
s.t-=1 / 60f;
var c=ctx;var txt=s.who + ": «" + s.txt + "»";
c.save();
c.globalAlpha=Mathf.Min(1,s.t * 2);
c.font="bold 13px sans-serif";
c.textAlign="center";
var w=c.measureText(txt) + 20;
c.fillCol="rgba(0,0,0,.6)";
c.fillRect(W / 2f - w / 2f,46,w,22);
c.fillCol=s.col;
c.fillText(txt,W / 2f,62);
c.restore();
        }
    }
}
