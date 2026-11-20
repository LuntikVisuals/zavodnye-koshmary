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
        // [b19_v36.js]
        public static string ENNARD_DESC="После событий Sister Location Эннард бросил тело Майкла Афтона и уполз в канализацию. В 1991 году рабочие в Огайо нашли в трубах клубок проводов с клоунской маской и праздничным колпаком и продали его как металлолом. Ящик купил Артур Винслоу — к нему была приклеена записка: «Не собирайте его заново». Ящик отнесли в подвал Windup Wonderland. Через месяц он был пуст, а в вентиляции зашуршали провода. Голос Бэйби внутри всё ещё хочет к людям — поэтому Эннард притворяется человеком. Охрана жаловалась на «лишнего сотрудника» на камерах, а возле люков находили праздничный колпак. После пожара 1993 года он снова ушёл под землю — туда, где его история продолжается в каноне FNAF (Molten Freddy).";
        // [b19_v36.js]
        public static string MIKAMI_QUOTE="Я взрослел и понимал, что рождён для особой миссии. Есть люди, не достойные того, чтобы жить, само их существование вредит окружающим. Став старше, я понял, что плохих людей перевоспитывать бесполезно, их следовало попросту уничтожать";
        // [b19_v36.js]
        public static string MIKAMI_DESC="Обычный человек. 26 лет, очки, спортивное телосложение. В 1992 году подрядная охранная фирма прислала его ночным сторожем в Windup Wonderland. Он вёл журнал «нарушителей», ходил по парку без фонаря и знал наизусть, кто где оставил следы. Однажды ночью журнал перестал быть просто журналом. Его девиз: «" + MIKAMI_QUOTE + "»";
        // [b19_v36.js]
        public static string ENNARD_CREDIT="Ennard и Michael Afton — персонажи Five Nights at Freddy’s: Sister Location; все права принадлежат Скотту Коутону (Scott Cawthon). Рисунок оригинальный, неофициальный фан-трибьют.";
        // [b19_v36.js]
        public static string MIKAMI_CREDIT="Имя и девиз — отсылка к Death Note (Цугуми Оба, Такэси Обата); история, внешность и пиксельный меч в игре оригинальные.";
        // [b19_v36.js]
        public static Dictionary<string,float> STARS=new Dictionary<string,float>{{"marina",1},{"artem",1},{"lida",2},{"gleb",2},{"ksenia",2},{"pavel",2},{"rosa",2},{"cassidy",3},{"priest",4},{"musashi",4},{"jason",3},{"chorist",1},{"huntsman",2},{"announcer",2},{"midnight",2},{"moloch",2},{"springtrap",3},{"freddy",3},{"hippo86",3},{"catdog",5},{"spinner",3},{"grimy",3},{"dolly",4},{"ryuk",4},{"michael",3},{"ennard",4},{"mikami",3}};
        // [b19_v36.js]
        public static List<O_TEASERS_e> TEASERS=new List<O_TEASERS_e>{new O_TEASERS_e{id="t001",name="Эндоскелет 001",side="k",sil="endo",hint="Лёгкий, бегает как выживший и всё ускоряется. Не устаёт. После удара замедляется. Ранит до крови — и идёт по кровавому следу."},new O_TEASERS_e{id="tannouncer",name="Диктор",side="k",sil="speaker",hint="Рабочее название. Голос из громкоговорителей звучит всё ближе."},new O_TEASERS_e{id="tpierre",name="Пьер Микликанто",side="h",sil="chef",hint="Повар. Всю жизнь отдал кухне Windup Wonderland: ни одного плохого отзыва, три звезды Michelin, работал без выходных. Когда парк закрылся, а Винслоу пропал, стал фермером. Но что-то тянет его обратно."},new O_TEASERS_e{id="tnoli",name="Ноли",side="k",sil="noli",hint="О нём ничего не известно."},new O_TEASERS_e{id="tghoul",name="Гость из Tokyo Ghoul",side="k",sil="ghoul",hint="Ещё не решено."},new O_TEASERS_e{id="tjester",name="Шут",side="k",sil="jester",hint="Сезон 3 · «Остатки прошлого»."}};
        public static void __init_b19_v36_js()
        {
            try{NEWK.ennard=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{NEWK.mikami=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{DEF_SAVE.prof.avatar="";}catch(Exception _ex){Debug.LogException(_ex);}
            try{DEF_SAVE.prof.banner="";}catch(Exception _ex){Debug.LogException(_ex);}
            try{DEF_SAVE.own.banners=new List<string>{};}catch(Exception _ex){Debug.LogException(_ex);}
            try{DEF_SAVE.own.promo=new List<object>{};}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(DEF_SAVE.stats,new JO{{"braceHint",0},{"maxSeen",0},{"mimics",0},{"worms",0},{"wormHits",0},{"verdicts",0},{"deletes",0},{"promoUsed",0},{"mboxPerfect",0}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
