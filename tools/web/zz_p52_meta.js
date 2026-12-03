/* ===== Patch 5.2: «Золотые клетки» (a new top currency, own save field S.v52), chapters («Главы») in the shop,
   the Храм тайн screen with its one-time gift, collection cards of the chapter characters. Numbers: WW52. ===== */
(function(){let raw=null;try{raw=rawSave()}catch(e){}S.v52=raw&&isObj(raw.v52)?raw.v52:{}})();
function V52(){if(!S.v52||!isObj(S.v52))S.v52={};const V=S.v52;const n=x=>typeof x==='number'&&isFinite(x)&&x>0?Math.floor(Math.min(x,1e7)):0;
 V.cells=n(V.cells);if(!Array.isArray(V.chap))V.chap=[];V.chap=V.chap.filter(id=>WW52.CHAPTERS.some(c=>c.id===id));V.temple=V.temple?1:0;
 if(!isObj(V.passAw))V.passAw={};if(typeof V.qSeen!=='number'){V.qSeen=+((S.stats&&S.stats.questsDone)||0)}
 return V}
function c52Cells(){return V52().cells}
function c52AddCells(n,why){if(!(n>0))return;const V=V52();V.cells=Math.min(1e7,V.cells+Math.floor(n));save();c52UpdCells();try{toast('+'+n+' '+c52CellWord(n)+(why?' · '+why:''),1700)}catch(e){}}
function c52CellWord(n){n=Math.abs(n)%100;const d=n%10;if(n>10&&n<20)return 'золотых клеток';if(d===1)return 'золотая клетка';if(d>=2&&d<=4)return 'золотые клетки';return 'золотых клеток'}
// event quests: no event quest exists in the game yet; an event that adds one calls this (+10 клеток)
function c52EventQuest(){c52AddCells(WW52.CELLS.event,'ивентовое задание')}
/* ---------- earning ---------- */
function c52PassCheck(){try{const V=V52();const se=String(S.pass&&S.pass.season);const n=Math.floor(passTier()/10);
 if(typeof V.passAw[se]!=='number'){V.passAw[se]=V.init?0:n}
 if(n>V.passAw[se]){const d=n-V.passAw[se];V.passAw[se]=n;V.cells+=d*WW52.CELLS.pass10;return d*WW52.CELLS.pass10}}catch(e){}return 0}
function c52QuestCheck(){const V=V52();const q=+((S.stats&&S.stats.questsDone)||0);if(q>V.qSeen){const d=q-V.qSeen;V.qSeen=q;V.cells+=d*WW52.CELLS.daily;return d*WW52.CELLS.daily}if(q<V.qSeen)V.qSeen=q;return 0}
// first launch of 5.2: start counting from now (no back-pay for quests and pass levels done before the patch)
(function(){const V=V52();c52PassCheck();V.init=1;try{save()}catch(e){}})();
{const _sv=save;save=function(){let got=0;try{if(S&&S.v52){got+=c52QuestCheck();got+=c52PassCheck()}}catch(e){}_sv.apply(this,arguments);
 if(got>0){try{toast('+'+got+' '+c52CellWord(got)+' за задания и пропуск',1800);c52UpdCells()}catch(e){}}}}
function c52RoundWon(){if(!G||G.surrender||!G.you)return false;
 if(G.role==='s')return G.you.state==='escaped';const NS=G.surv.length,WD=NS>=6?4:3;return G.surv.filter(s=>s.state==='dead').length>=WD}
{const _er=endRound;endRound=function(){let won=false;try{won=c52RoundWon()}catch(e){}const r=_er.apply(this,arguments);
 if(won){try{c52AddCells(WW52.CELLS.win,'победа в матче')}catch(e){}}return r}}
/* ---------- the cell icon (a small golden cage) and balance chips ---------- */
function c52DrawCell(c,x,y,s,t){c.save();c.translate(x,y);c.scale(s/32,s/32);
 const g=c.createLinearGradient(0,4,0,30);g.addColorStop(0,'#fff2a8');g.addColorStop(0.45,'#f0b82a');g.addColorStop(1,'#7a4a06');
 c.shadowColor='rgba(255,190,40,.7)';c.shadowBlur=6;c.strokeStyle=g;c.lineWidth=2.6;c.lineCap='round';
 c.beginPath();c.moveTo(6,27);c.lineTo(6,13);c.quadraticCurveTo(6,4,16,4);c.quadraticCurveTo(26,4,26,13);c.lineTo(26,27);c.stroke();c.shadowBlur=0;
 c.lineWidth=1.7;for(const bx of [11,16,21]){c.beginPath();c.moveTo(bx,bx===16?4.5:6);c.lineTo(bx,27);c.stroke()}
 c.lineWidth=2.4;c.beginPath();c.moveTo(4,27.5);c.lineTo(28,27.5);c.stroke();c.beginPath();c.moveTo(5,15);c.lineTo(27,15);c.stroke();
 c.fillStyle=g;c.beginPath();c.arc(16,2.6,2.4,0,TAU);c.fill();
 const sp=0.5+0.5*Math.sin((t||0)*3);c.fillStyle='rgba(255,255,230,'+(0.5+0.5*sp).toFixed(3)+')';c.beginPath();c.arc(10,8,1.3,0,TAU);c.fill();c.restore()}
function c52CellChip(){const s=el('span','c52cell','<canvas width="40" height="40"></canvas><span class="c52val">'+c52Cells()+'</span>');const cv=s.querySelector('canvas');c52DrawCell(cv.getContext('2d'),4,4,32,0);return s}
function c52UpdCells(){try{const v=c52Cells();document.querySelectorAll('.c52val').forEach(e=>e.textContent=v)}catch(e){}}
{const _uc=updCoins;updCoins=function(){const r=_uc.apply(this,arguments);c52UpdCells();return r}}
(function(){const st=document.createElement('style');st.textContent=
 '.c52cell{display:inline-flex;align-items:center;gap:3px;margin-left:8px;color:#ffe27a;font-weight:bold;text-shadow:0 0 8px rgba(255,190,40,.55)}.c52cell canvas{width:18px;height:18px}'+
 '.c52chap{grid-column:1/-1;display:flex;gap:10px;align-items:center;background:linear-gradient(90deg,#1c1408,#0e0b08);border:2px solid #6a4a14;border-radius:12px;padding:8px 10px;text-align:left}'+
 '.c52chap.own{border-color:#3a6a3a;opacity:.85}.c52chap .ttl{font-weight:bold;font-size:15px;color:#ffe9b0}.c52chap .its{display:flex;flex-wrap:wrap;gap:6px;margin-top:4px}'+
 '.c52chap .ci{display:flex;flex-direction:column;align-items:center;width:66px;font-size:10px;color:#d8c8a8;line-height:1.15;text-align:center}.c52chap .ci canvas{width:56px;height:56px;border-radius:8px;background:#050406;border:1px solid #3a2a14}'+
 '.c52chap .ci.has{color:#7fff9a}.c52chap .ci.has canvas{opacity:.55}.c52chap .buy{margin-left:auto;display:flex;flex-direction:column;align-items:flex-end;gap:4px;min-width:118px}'+
 '.c52chap .pr{display:flex;align-items:center;gap:4px;font-weight:bold;font-size:16px;color:#ffe27a}.c52chap .pr canvas{width:22px;height:22px}'+
 '.c52tag{display:inline-block;margin-left:5px;padding:0 4px;border-radius:4px;background:#3a2a6a;color:#d8ccff;font-size:9px;vertical-align:1px}'+
 '#temple52{align-items:flex-end;justify-content:center;pointer-events:auto}#temple52 .t52{background:linear-gradient(rgba(20,14,8,.86),rgba(8,6,4,.92));border:2px solid #8a6a2a;border-radius:14px;box-shadow:0 0 30px rgba(0,0,0,.9),0 0 18px rgba(255,190,60,.18);padding:8px 16px;max-width:560px;width:100%;text-align:center;color:#e8d8b8;margin-bottom:4px}'+
 '#temple52 h2{font-family:Impact,"Arial Black",sans-serif;letter-spacing:3px;color:#ffd27a;margin:0;font-size:22px;text-shadow:0 0 12px rgba(255,190,60,.6)}#temple52 .tx{font-size:12px;color:#c8b898;margin:3px 0}#temple52 .gf{font-size:12px;color:#9fffb0;margin:3px 0}'+
 '#mTemple52{background:linear-gradient(#3a2a0c,#140c02);border-color:#c89a3a;color:#ffe9b0}';document.head.appendChild(st)})();
/* ---------- chapters ---------- */
function c52ItemOwned(r){if(r.kch)return S.unl.k.includes(r.kch);if(r.ch)return S.unl.h.includes(r.ch);if(r.sk)return S.own.skins.includes(r.sk);return false}
function c52ItemName(r){if(r.kch)return KMAP[r.kch].name;if(r.ch)return HMAP[r.ch].full||HMAP[r.ch].name;if(r.sk)return SKINS[r.sk].name;return ''}
function c52GrantItem(r){if(c52ItemOwned(r))return false;if(r.kch)S.unl.k.push(r.kch);else if(r.ch)S.unl.h.push(r.ch);else if(r.sk)S.own.skins.push(r.sk);else return false;return true}
// returns {ok, why, got:[rewards]}; used by the shop button and by the tests
function c52BuyChapter(id){const C=WW52.CHAPTERS.find(c=>c.id===id);if(!C)return {ok:false,why:'nochap'};const V=V52();
 if(V.chap.includes(id))return {ok:false,why:'owned'};if(V.cells<C.price)return {ok:false,why:'cells',need:C.price,have:V.cells};
 V.cells-=C.price;V.chap.push(id);const got=[];for(const r of C.items)if(c52GrantItem(r))got.push(r);if(C.coins>0){grant({c:C.coins});got.push({c:C.coins})}
 save();try{updCoins()}catch(e){}return {ok:true,got}}
function c52ChapterUI(C){const V=V52();const own=V.chap.includes(C.id);const d=el('div','c52chap'+(own?' own':''));
 const left=el('div','');left.appendChild(el('div','ttl',esc('Глава «'+C.name+'»')));const its=el('div','its');
 for(const r of C.items){const has=c52ItemOwned(r);const ci=el('div','ci'+(has?' has':''));const cv=mkCv(112);
  if(r.kch)portrait(cv,'k',r.kch,{noTag:1});else if(r.ch)portrait(cv,'s',r.ch,{noTag:1});else{try{drawRewardIcon(cv,{sk:r.sk},0)}catch(e){}}
  ci.appendChild(cv);ci.appendChild(el('div','',esc(c52ItemName(r))+(has?'<br>✓ уже есть':'')+(r.kch&&KMAP[r.kch].beta?' <span class="c52tag">BETA</span>':'')));its.appendChild(ci)}
 if(C.coins){const ci=el('div','ci');const cv=mkCv(112);drawRewardIcon(cv,{c:C.coins},0);ci.appendChild(cv);ci.appendChild(el('div','','+'+C.coins+' монет'));its.appendChild(ci)}
 left.appendChild(its);d.appendChild(left);
 const b=el('div','buy');const pr=el('div','pr','<canvas width="44" height="44"></canvas><span>'+C.price+'</span>');c52DrawCell(pr.querySelector('canvas').getContext('2d'),4,4,36,0);b.appendChild(pr);
 if(own)b.appendChild(el('div','','<b style="color:#7fff9a">Куплено</b>'));
 else{const bt=el('button','btn gold small'+(V.cells<C.price?' dis':''),'Купить');bt.onclick=e=>{e.stopPropagation();AU.click();c52ChapterBuyUI(C)};b.appendChild(bt);
  if(V.cells<C.price)b.appendChild(el('div','','<span style="font-size:10px;color:#c8a070">нужно ещё '+(C.price-V.cells)+'</span>'))}
 d.appendChild(b);return d}
function c52ChapterBuyUI(C){const V=V52();if(V.cells<C.price){toast('Не хватает золотых клеток: нужно '+C.price+', у тебя '+V.cells,1700);return}
 const owned=C.items.filter(c52ItemOwned).map(c52ItemName);
 confirmBox('Купить главу «'+C.name+'» за '+C.price+' золотых клеток?'+(owned.length?' Уже есть: '+owned.join(', ')+' — за них ничего не добавится.':''),()=>{const r=c52BuyChapter(C.id);
  if(!r.ok){if(r.why==='cells')toast('Не хватает золотых клеток',1400);renderShop();return}
  try{AU.chime()}catch(e){}c52UpdCells();
  const show=r.got.map(x=>x.kch?{kch:x.kch}:x);if(show.length){const items=show.filter(x=>!x.kch);rewardPopup('ГЛАВА ОТКРЫТА','«'+C.name+'»'+(r.got.some(x=>x.kch)?' · новые аниматроники: '+r.got.filter(x=>x.kch).map(x=>KMAP[x.kch].name).join(', '):''),items.length?items:[{c:0}].slice(1))}
  toast('Глава «'+C.name+'» — твоя!',1600);renderShop()})}
(function(){const tabs=document.querySelector('#shop .tabs');if(!tabs||$('stChap52'))return;const t=document.createElement('div');t.className='tab';t.id='stChap52';t.textContent='Главы';tabs.insertBefore(t,tabs.firstChild);
 t.addEventListener('click',()=>{shopTab='chap52';AU.click();renderShop()});
 const row=document.querySelector('#shop .row');const co=row&&row.querySelector('.coins');if(co&&!row.querySelector('.c52cell'))co.appendChild(c52CellChip())})();
{const _rs=renderShop;renderShop=function(){c52UpdCells();const t=$('stChap52');if(shopTab!=='chap52'){if(t)t.classList.remove('on');return _rs.apply(this,arguments)}
 document.querySelectorAll('#shop .tab').forEach(x=>x.classList.remove('on'));if(t)t.classList.add('on');const g=$('shopGrid');g.innerHTML='';
 const C=WW52.CELLS;const h=el('div','','<div style="font-size:12px;color:#e8d0a0">Главы покупаются за <b style="color:#ffe27a">золотые клетки</b> — самую ценную валюту. Если персонаж из главы у тебя уже есть, за него ничего не добавится.<br><span style="color:#b8a070">Клетки: победа в матче +'+C.win+', ежедневное задание +'+C.daily+', каждые 10 уровней пропуска +'+C.pass10+', ивентовое задание +'+C.event+'.</span></div>');h.style.gridColumn='1/-1';g.appendChild(h);
 for(const ch of WW52.CHAPTERS)g.appendChild(c52ChapterUI(ch))}}
/* ---------- collection: chapter characters ---------- */
{const _rc=renderColl;renderColl=function(){_rc.apply(this,arguments);try{if(collSide!=='k')return;const list=KILLERS.filter(c=>chVisible(c.id));const grid=$('collGrid');
 list.forEach((ch,i)=>{const card=grid.children[i];if(!card)return;
  if(ch.chapter&&!S.unl.k.includes(ch.id)){const l=card.querySelector('.lock');if(l)l.textContent='📖 Глава'}});
 const ch=KMAP[collSel];if(!ch||!ch.chapter)return;const det=$('collDet');if(!det)return;
 const b=$('detBuy');if(b&&!S.unl.k.includes(ch.id)){b.outerHTML='<button class="btn gold small" id="c52goChap">Глава в магазине</button>';$('c52goChap').onclick=()=>{AU.click();shopTab='chap52';setMode('shop');renderShop()}}
 if(ch.pow4&&!det.querySelector('.c52p4')){const ab=Array.from(det.querySelectorAll('.abil'));const p3=ab.find(a=>a.textContent.indexOf(ch.pow3.name)===0);const d=el('div','abil c52p4','<b>'+ch.pow4.name+'</b> (перезарядка '+ch.pow4.cd+' с): '+ch.pow4.desc);
  if(p3&&p3.nextSibling)det.insertBefore(d,p3.nextSibling);else det.appendChild(d)}}catch(e){console.error(e)}}}
/* ---------- Храм тайн: screen + one-time gift ---------- */
addBadge('b_c52keeper',{name:'Хранитель тайн',desc:'Первым спустился в Храм тайн.',icon:'eye',col:'#ffd27a'});
function c52TempleGift(){const V=V52();if(V.temple)return false;V.temple=1;grant({c:WW52.TEMPLE.giftCoins});if(!S.own.badges.includes('b_c52keeper'))S.own.badges.push('b_c52keeper');save();try{updCoins()}catch(e){}
 try{AU.chime();rewardPopup('ПОДАРОК ХРАМА','Ты первым спустился в Храм тайн',[{c:WW52.TEMPLE.giftCoins},{bd:'b_c52keeper'}])}catch(e){}return true}
function c52TempleText(){const V=V52();$('t52gift').innerHTML=V.temple?'✓ Подарок Храма получен: '+WW52.TEMPLE.giftCoins+' монет и значок «Хранитель тайн»':'Подарок ждёт тебя у алтаря…'}
(function(){if($('temple52'))return;const d=document.createElement('div');d.id='temple52';d.className='screen hidden';
 d.innerHTML='<div class="t52"><h2>ХРАМ ТАЙН</h2><div class="tx">Глубоко под парком. Пока здесь тихо: тайны Храма откроются позже.</div><div class="gf" id="t52gift"></div><div class="row" style="justify-content:center;gap:8px;align-items:center;margin-top:4px"><span class="coins"><span class="coin-ico"></span><span class="cval">0</span></span><button class="btn alt small" id="t52back">Наверх</button></div></div>';
 document.body.appendChild(d);SCREENS.push('temple52');const co=d.querySelector('.coins');if(co)co.appendChild(c52CellChip());
 $('t52back').addEventListener('click',()=>{AU.click();c52TempleLeave()});
 const mb=document.querySelector('#menu .mbtns');if(mb&&!$('mTemple52')){const b=document.createElement('button');b.className='btn alt';b.id='mTemple52';b.textContent='Храм тайн';b.style.gridColumn='1/-1';mb.appendChild(b);
  b.addEventListener('click',()=>{AU.click();c52TempleEnter()})}})();
