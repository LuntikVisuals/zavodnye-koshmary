/* ===== Patch 5.1: «Рыцарь» data (loaded right after zg_v40a_chars.js, before b2_meta, so mastery skins and badges are generated
   like for every other character). Limited character, bought for roses (zz_p51_knight.js). All text is original. ===== */
const KNIGHT_DESC='Рыцарь — страж ночного Замка. Доспехи помнят турниры, которых не было, а огромный меч — клятву, которую он дал Королю: '+
 '«Никто не уйдёт из Замка без позволения». Он не прячется и не крадётся — он объявляет охоту, втыкает в землю свои флаги и называет всё вокруг своим. '+
 'Говорят, в Средневековье у него был бы огромный меч. В Замке он у него уже есть.';
KILLERS.push({id:'knight',name:'Рыцарь',title:'Ограниченный · Замок',price:0,limited:true,roses:WW51.KNIGHT.roses.knight,col:'#7a828c',col2:'#8a1420',eye:'#ff5a3a',skin:'#c8ccd2',spd:WW51.KNIGHT.spd,vis:1,
 pow:{name:'Голову с плеч!',cd:WW51.KNIGHT.dashCd,desc:'Короткий рывок вперёд и рубящий удар мечом сверху вниз. Попадание — обычный удар.'},
 pow2:{name:'Взгляд силы',cd:WW51.KNIGHT.rageCd,desc:'Ярость на 20 с: +15% к скорости, восстановление после удара на 6% быстрее.'},
 pow3:{name:'Моё!',cd:WW51.KNIGHT.flagCd,desc:'3 с втыкает флаг (до 3, каждый тип один раз). Первый: Рыцарю +5% к скорости, выносливость выживших рядом постепенно переходит к нему, за каждого выжившего в радиусе ещё +3%. Второй: в радиусе удары на 2% быстрее, а когда все генераторы починены — на 7%. Третий: в радиусе способности перезаряжаются на 5% быстрее. Радиус 8 м, перезарядка 15 с. Выживший ломает флаг за 6 с — этот тип недоступен 30 с.'},
 pas:'«Клятва Королю»: на карте Замок выжившие получают задания Короля и награду розами.',
 desc:KNIGHT_DESC,st:[3,3,4],stars:3});
KMAP.knight=KILLERS[KILLERS.length-1];NEWK.knight=1;
Object.assign(STARS,{knight:3});
if(typeof MS_THEME!=='undefined')MS_THEME.knight=['Рыцарская честь','light','#20202a','#ffd27a','#fff4d0'];
