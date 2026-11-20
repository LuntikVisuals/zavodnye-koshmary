// drawHUD — port of i_render.js drawHUD (v4.0.1 final; no later wrappers replace it)
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;
namespace WW
{
    public static partial class Dr
    {
        public static void drawHUD(Cv c, Ent V)
        {

 float top=8;
 c.textBaseline="middle";
 // timer & gens panel
 c.fillCol="rgba(0,0,0,.55)";c.beginPath();c.rrect(8,top,178,46,8);c.fill();
 c.font="bold 18px sans-serif";c.textAlign="left";c.fillCol=G.timer<30?"#ff5a5a":"#f2e6d0";c.fillText(fmtT(G.timer),16,top+14);
 c.font="11px sans-serif";c.fillCol="#aa9";c.fillText(G.power?"выход открыт":"до рассвета",74,top+14);
 c.font="bold 14px sans-serif";
 {c.fillCol=G.power?"#7fff9a":"#ffd23a";c.fillText("⚙ "+Mathf.Min(G.gensDone,G.gensNeed)+"/"+G.gensNeed+(G.power?"  ПИТАНИЕ ЕСТЬ":" генераторов"),16,top+34);}
 if(G.role=='s'&&!G.ev){c.fillCol="rgba(0,0,0,.55)";c.beginPath();c.rrect(8,top+50,112,18,6);c.fill();c.font="bold 11px sans-serif";c.fillCol=G.notes.Count>0?"#9fdcff":"#7a8a94";c.fillText("📜 Записки "+Save.NotesCount+"/"+Save.NOTES.Count,14,top+59);}
 // team
 float x=196;foreach(var s in G.surv){
  c.fillCol="rgba(0,0,0,.55)";c.beginPath();c.arc(x+15,top+17,16,0,TAU);c.fill();
  var st=s.state;var col="#5f5";if(s.hp==1)col="#fd3";if(st=="downed"||st=="carried")col="#f83";if(st=="stage")col="#f33";if(st=="dead")col="#555";if(st=="escaped")col="#3cf";
  c.fillCol=s.ch.col;c.beginPath();c.arc(x+15,top+17,12,0,TAU);c.fill();
  c.fillCol="#fff";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText(st=="dead"?"✕":st=="escaped"?"✓":s.ch.name.Substring(0,1),x+15,top+18);
  c.strokeCol=col;c.lineWidth=3;c.beginPath();float f=1;if(st=="downed")f=s.bleed/45;if(st=="stage")f=s.stageT/(s.stageMax!=0?s.stageMax:(G.duo?50:40));if(st=="carried")f=1-s.wiggle;c.arc(x+15,top+17,14.5f,-PI/2,-PI/2+TAU*clamp(f,0,1));c.stroke();
  if(s==G.you){c.fillCol="#fff";c.font="8px sans-serif";c.fillText("ТЫ",x+15,top+38);}
  x+=36;}
 // messages
 c.textAlign="center";c.font="bold 14px sans-serif";
 for(int i=0;i<G.msgs.Count;i++){var m=G.msgs[i];var a=Mathf.Min(1,(4.5f-m.t)/0.6f);c.globalAlpha=a;c.fillCol="rgba(0,0,0,.55)";var w=c.measureText(m.text)+20;c.fillRect(W/2-w/2,top+56+i*22,w,20);c.fillCol=m.col;c.fillText(m.text,W/2,top+66+i*22);}c.globalAlpha=1;
 // room name
 c.textAlign="left";c.font="11px sans-serif";c.fillCol="rgba(220,210,190,.6)";c.fillText(roomNameAt(V.x,V.y),16,top+(G.role=='s'&&!G.ev?80:58));
 // stamina / status
 var Y=G.you;var Ys=Y as Surv;var Yk=Y as Killer;
 if(Ys!=null&&Ys.act!=null&&Ys.act.type=="brace"){c.font="bold 13px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.6)";var tx2="Держишь дверь! "+(G.t-((Door)Ys.act.o).hitT<0.4f?"Аниматроник ломится!":"Отпусти кнопку — откроешь");float w2=c.measureText(tx2)+20;c.fillRect(W/2-w2/2,H*0.66f-12,w2,24);c.fillCol="#ffd0a0";c.fillText(tx2,W/2,H*0.66f);}
 if(Ys!=null&&Ys.state=="normal"&&(Ys.stamina<1||Ys.boost>0)){float w=130;c.fillCol="rgba(0,0,0,.6)";c.fillRect(W/2-w/2,H-22,w,8);c.fillCol=Ys.exhausted?"#a33":Ys.boost>0?"#7fe0ff":"#e8e8e8";c.fillRect(W/2-w/2+1,H-21,(w-2)*(Ys.boost>0?1:Ys.stamina),6);c.fillCol="#bbb";c.font="9px sans-serif";c.textAlign="center";c.fillText(Ys.exhausted?"одышка…":"выносливость",W/2,H-30);}
 if(Ys!=null){var Y_=Ys;var st="";if(Ys.state=="downed")st="Ты упал"+(Game.FEM.Contains(Ys.ch.id)?"а":"")+"! Ползи к друзьям — они могут поднять. "+Mathf.Ceil(Ys.bleed)+" с";else if(Ys.state=="carried")st="Тебя несут! Жми любую кнопку, чтобы вырваться";else if(Ys.state=="stage")st="Ты на сцене! Ждём спасения… "+Mathf.Ceil(Ys.stageT)+" с";else if(Ys.state=="tent")st="Ты в шатре Hippo! Найди выход из лабиринта";else if(Ys.cocoon>0)st="Кокон паутины! Жми кнопки, чтобы вырваться… "+Ys.cocoon.ToString("0.0")+" с";else if(Ys.trapped>0)st="Капкан! Не двинуться…";else if(Ys.invis>0)st="Не дышать: тебя не видно "+Mathf.Ceil(Ys.invis)+" с";
  if(st!=""){c.font="bold 14px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.6)";float w=c.measureText(st)+20;c.fillRect(W/2-w/2,H*0.74f-12,w,24);c.fillCol="#ffd0a0";c.fillText(st,W/2,H*0.74f);}
  if(Ys.state=="dead"||Ys.state=="escaped"){c.font="bold 15px sans-serif";c.textAlign="center";c.fillCol="#fff";c.fillText((Ys.state=="escaped"?"Ты спасся! ":Ys.fate=="tent"?"ВЫБЫЛ: пойман в шатре. ":"Ты выбыл. ")+(G.spect!=null?"Наблюдение: "+G.spect.ch.name:""),W/2,H-24);}
 }else{var st="";if(Yk.carry!=null)st=Game.inStage(Yk.x,Yk.y)?"Нажми «На сцену»!":"Неси "+Yk.carry.ch.name+" на сцену ("+Mathf.Round((1-Yk.carry.wiggle)*100)+"%)";else if(Yk.stun>0)st="Ослеплён!";else if(Yk.count>0)st="Глаза закрыты… считаешь: "+Mathf.Max(1,6-Mathf.Ceil(Yk.count));else if(Yk.mergeT>0)st="Соединение: одно тело ещё "+Mathf.Ceil(Yk.mergeT)+" с";else if(NEWK.Contains(Yk.ch.id))st=v31KillerStatus(Yk);else if(Yk.channel>0&&Yk.ch.id=="springtrap")st="Ползёшь по вентиляции…";else if(Yk.unseen>0)st="Шоу во тьме: тебя не видно "+Mathf.Ceil(Yk.unseen)+" с";else if(Yk.ch.id=="huntsman")st="Капканы: "+G.traps.Count+"/3";else if(Yk.ch.id=="springtrap"&&Yk.powCd<=0)st=GRATES.Any(v=>dxy(Yk.x,Yk.y,v.x,v.y)<170&&los(Yk.x,Yk.y,v.x,v.y))?"Решётка рядом — жми «Вентиляция»":"Найди решётку вентиляции в полу";if(G.revealSurv>0)st="Реквием: выжившие видны "+Mathf.Ceil(G.revealSurv)+" с";
  if(st!=""){c.font="bold 13px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.55)";float w=c.measureText(st)+20;c.fillRect(W/2-w/2,H-34,w,22);c.fillCol="#ffb0b0";c.fillText(st,W/2,H-23);}}
 c.textBaseline="alphabetic";

        }
        public static void drawJump(Cv c, Jump j)
        {
            float f = j.t / j.dur; c.fillCol = "#000"; c.fillRect(0, 0, W, H);
            if (random() < 0.4f) { c.fillCol = "rgba(160,0,0,.5)"; c.fillRect(0, 0, W, H); }
            float s = H * (0.42f + f * 0.55f); float jx = rnd(-1, 1) * 18, jy = rnd(-1, 1) * 18;
            drawAnimFace(c, j.id, W / 2 + jx, H * 0.52f + jy + (ANIM_TALL.Contains(j.id) ? s * 0.2f : 0), s, Time.realtimeSinceStartup, 0.5f + 0.5f * Mathf.Abs(Mathf.Sin(j.t * 22)), 1, j.ch);
            if (f > 0.8f) { c.fillCol = "rgba(0,0,0," + ((f - 0.8f) / 0.2f) + ")"; c.fillRect(0, 0, W, H); }
            c.globalAlpha = 0.15f; for (float y = 0; y < H; y += 4) { c.fillCol = "#000"; c.fillRect(0, y, W, 2); } c.globalAlpha = 1;
        }
        public static readonly System.Collections.Generic.HashSet<string> ANIM_TALL = new System.Collections.Generic.HashSet<string> { "huntsman", "springtrap" };
        public static string v31KillerStatus(Killer k) => "";
    }
}
