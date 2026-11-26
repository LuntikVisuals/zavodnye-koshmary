/* ===== Patch 5.1 map «Замок» (item 3). A night castle on the proven 64×40 room skeleton (doors, gates, vents and the cage
   stage are known-good, like «Аквапарк»), rebuilt inside: DBD-style loops (jungle gyms of hedge in the garden and yard, pillars
   in the throne room, long feast tables, stable stalls, barrel stacks in the cellar), a moat with a drawbridge, the princess
   tower, the throne room, the cellar, wall torches. Outdoor parts get rain — VISUAL ONLY (no vision penalty).
   Nothing here changes a game number; the map only places existing objects. ===== */
const isCastle=()=>!!(MAPDEF&&MAPDEF.castle);
(function(){const P=MAPS.pizza;const R=(id,name,x,y,w,h,floor,wall,o)=>Object.assign({id,name,x,y,w,h,floor,wall},o||{});
 const rect=(x0,y0,x1,y1,skip)=>{const a=[];for(let y=y0;y<=y1;y++)for(let x=x0;x<=x1;x++)if(!(skip&&skip(x,y)))a.push([x,y]);return a};
 // DBD "jungle gym": a square of walls with two gaps in opposite corners = two L walls you can loop around and through
 const gym=(x0,y0,x1,y1)=>rect(x0,y0,x1,y1,(x,y)=>{const edge=x===x0||x===x1||y===y0||y===y1;if(!edge)return true;
  if(y===y0&&x>=x1-1)return true;if(x===x1&&y<=y0+1)return true;if(y===y1&&x<=x0+1)return true;if(x===x0&&y>=y1-1)return true;return false});
 const OUT={outdoor:1};
 const C=MAPS.castle=Object.assign({},P,{id:'castle',name:'Замок',castle:true,
  ROOMS:[R('tower','Башня принцессы',1,1,17,8,'cwood','#4e3a4a'),R('stage','Темница',19,1,26,8,'ccell','#2c2826'),R('armory','Оружейная',46,1,17,8,'cflag','#3a3430'),
   R('ncor','Северная галерея',1,10,62,2,'cflag','#3e3731'),R('garden','Королевский сад',1,13,15,13,'cgrass','#24301e',OUT),R('wcor','Западная галерея',17,12,2,15,'cflag','#3e3731'),
   R('throne','Тронный зал',20,13,24,13,'cthrone','#4a1620'),R('ecor','Восточная галерея',45,12,2,15,'cflag','#3e3731'),R('yard','Внутренний двор',48,13,15,13,'ccobble','#3a3631',OUT),
   R('scor','Южная галерея',1,27,62,2,'cflag','#3e3731'),R('cellar','Погреб',1,30,12,9,'ccellar','#2a2420'),R('feast','Пиршественный зал',14,30,17,9,'cwood','#4a2a1a'),
   R('bridge','Ров и подъёмный мост',32,30,14,9,'cmud','#33302c',OUT),R('stable','Конюшня',47,30,16,9,'cstraw','#4a3a24',OUT)],
  WALL_T:[].concat(
   rect(23,16,24,17),rect(39,16,40,17),rect(23,21,24,22),rect(39,21,40,22),[[31,24],[32,24]], // throne room: 4 pillars + the throne
   gym(3,15,8,20),[[11,23],[12,23],[13,23],[13,22],[13,21]],                                   // garden: hedge jungle gym + an L hedge
   gym(50,15,55,20),rect(59,17,60,18),                                                         // yard: jungle gym + the well
   rect(50,30,50,32),rect(53,30,53,32),rect(59,30,59,32),rect(51,35,54,35),[[51,36],[51,37]],rect(57,37,60,37),[[60,35],[60,36]], // stable: stalls + two L walls
   rect(51,5,52,6)),                                                                           // armory: armour display
  GEN_T:[[9,4],[56,4],[12,17],[57,23],[8,34],[22,34],[55,34]],
  TABLE_T:[[17,32],[27,32],[18,37],[26,37]],ARCADE_T:[],
  COUNTER_T:[].concat(rect(17,34,20,34),rect(24,34,27,34),rect(32,33,45,34,(x)=>x===38||x===39),[[2,2],[3,2],[2,3],[3,3]]), // feast tables, the moat, the princess bed
  CRATE_T:[[9,31],[10,31],[10,32],[4,33],[5,33],[4,34],[48,37],[61,31],[35,37],[36,37]],DESK_T:[],BOILER_T:[],
  RACK_T:[[5,38],[6,38],[7,38],[49,1],[50,1],[59,1],[60,1]],PRIZE_T:[],BIG_T:[],CAR_T:[],BOOTH_T:[],STAND_T:[],TREE_T:[[12,14],[2,23],[6,23],[15,15],[49,24],[62,24]],
  SPEAKER_T:P.SPEAKER_T.map(p=>p[0]===31&&p[1]===24?[29,24]:p),GLOW_T:[],
  NOTE_SPOTS:[[10,36],[7,37],[3,36],[29,20],[52,28],[55,5],[22,31],[61,20],[10,5],[33,6],[14,22],[41,25],[58,25],[42,37],[17,2],[3,28]],
  TORCHES:[[4,1],[10,1],[20,1],[43,1],[48,1],[57,1],[5,10],[20,10],[40,10],[58,10],[21,13],[27,13],[36,13],[42,13],[10,27],[30,27],[50,27],[4,30],[9,30],[16,30],[28,30],[58,30],[36,30]],
  KING:{goblet:[3,37],throne:[31.5,22.5],winch:[35,31],princess:[5,4],torches:[[5,10],[40,10],[30,27],[21,13],[58,10]]}, // King-task spots (item 4)
  MOAT:{x0:32,x1:45,y0:33,y1:34,bx0:38,bx1:39},
 });
 C.GATE_DEF=P.GATE_DEF.map(g=>Object.assign({},g,{name:g.side<0?'Задние ворота':'Главные ворота'}));
 const kt=(x,y)=>C.KING.torches.some(p=>p[0]===x&&p[1]===y); // King-task torches start unlit (no light until a survivor lights them)
 C.LAMP_DEF=C.TORCHES.filter(([x,y])=>!kt(x,y)).map(([x,y])=>[x,y+0.35,150,.55,0,'#ffa860']).concat([
  [8,18,230,.33,0,'#8fa8d8'],[56,19,230,.33,0,'#8fa8d8'],[38,35,210,.33,0,'#8fa8d8'],[55,34,170,.3,0,'#8fa8d8'],   // moonlight on the open parts
  [31.5,22.6,150,.6,0,'#ffd090'],[17.5,19,100,.38,0,'#ffa860'],[45.5,19,100,.38,0,'#ffa860'],[31,4,150,.5,0,'#ff9a50']]); // throne candles, galleries, cells
})();
if(typeof MAP_OPTS!=='undefined'&&!MAP_OPTS.some(o=>o[0]==='castle'))MAP_OPTS.splice(MAP_OPTS.length-1,0,['castle','Замок']);
pickMap=function(ev){if(ev)return 'park';if(window.__forceMap)return window.__forceMap;const m=S.set.map;if(m==='pizza'||m==='park'||m==='winslow'||m==='aqua'||m==='castle')return m;if(m==='anime')return animeOn()?'anime':'park';
 const rot=animeOn()?['pizza','park','winslow','anime','aqua','castle']:['pizza','park','winslow','aqua','castle'];const i=rot.indexOf(S.lastMap);return rot[(i+1)%rot.length]};
if(typeof WW_SURF!=='undefined')Object.assign(WW_SURF,{cflag:'hard',ccell:'hard',cthrone:'hard',ccellar:'hard',ccobble:'hard',cwood:'wood',cmud:'mud',cstraw:'loose',cgrass:'grass'});
