/* ===== Patch 5.1: 30-day timer for festive (carnival) shop skins (Максим t751)
   Carnival skins in the shop get a «скоро уберут» badge and a countdown.
   The timer starts on the first launch of this version (S.festShopStart in the save).
   After 30 days they leave the shop; anyone who already bought them keeps them. */
(function(){
const FEST_MS=30*24*60*60*1000;
function festSkin(s){return !!(s&&s.src==='shop'&&s.fx==='carn')}
function festNow(){return (typeof wwNow==='function')?wwNow():Date.now()}
function festEnsure(){
 if(typeof S==="undefined"||!S)return 0;
 let v=+S.festShopStart||0;
 if(!(v>0)){
  try{const raw=window.__ZK_RAW;if(raw&&+raw.festShopStart>0)v=+raw.festShopStart}catch(e){}
 }
 if(!(v>0))v=festNow();
 let ch=false;
 if(S.festShopStart!==v){S.festShopStart=v;ch=true}
 if(!(+S.storeStart>0)){S.storeStart=v;ch=true}
 if(ch)try{save()}catch(e){}
 return v;
}
function festLeft(){const st=festEnsure();if(!st)return FEST_MS;return Math.max(0,st+FEST_MS-festNow())}
function festOpen(){return festLeft()>0}
function festFmt(ms){
 if(ms<=0)return '0 мин.';
 if(ms>=86400000){const days=Math.ceil(ms/86400000);return days+' дн.'}
 const h=Math.floor(ms/3600000),m=Math.floor(ms%3600000/60000);
 if(h>=1)return h+' ч.';
 return Math.max(1,m)+' мин.';
}
function festOwned(id){return !!(S&&S.own&&S.own.skins&&S.own.skins.includes(id))}
function festOffered(s){return festSkin(s)&&(festOpen()||festOwned(s.id))}

{const st=document.createElement('style');st.textContent=
'.it .tag.festGone{left:auto;right:3px;background:#4a1810;border-color:#e09040;color:#ffd9a0;max-width:76px;line-height:1.2;text-align:center;z-index:2}'+
'.it .festTimer{font-size:9px;color:#e8b86a}'+
'.festBanner{font-size:12px;color:#e8c090;padding:4px 2px 6px}';
(document.head||document.documentElement).appendChild(st)}

{const _sp=shopPool;shopPool=function(){const a=_sp.apply(this,arguments);if(festOpen())return a;return a.filter(o=>!(o.sk&&festSkin(SKINS[o.sk])))}}

{const _si=shopItem;shopItem=function(r,price,old,onBuy){
 const d=_si.apply(this,arguments);
 try{
  const s=r&&r.sk&&SKINS[r.sk];
  if(s&&festSkin(s)){
   d.dataset.fest='1';d.dataset.sk=s.id;
   if(!festOpen()){d.style.display='none';return d}
   d.appendChild(el('div','tag festGone','скоро уберут'));
   d.appendChild(el('div','festTimer','ещё '+festFmt(festLeft())));
  }
 }catch(e){}
 return d;
}}

{const _rs=renderShop;renderShop=function(){
 const r=_rs.apply(this,arguments);
 try{
  const g=$('shopGrid');if(!g)return r;
  if(!festOpen()){g.querySelectorAll('.it[data-fest]').forEach(d=>d.remove())}
  else if(shopTab==='skins'){
   const b=el('div','festBanner','Карнавальные скины в магазине ещё '+festFmt(festLeft())+'. Потом их уберут; купленные останутся.');
   b.style.gridColumn='1/-1';
   g.insertBefore(b,g.firstChild);
  }
 }catch(e){}
 return r;
}}

{const _b=buyCoins;buyCoins=function(r,price,onBuy){
 const s=r&&r.sk&&SKINS[r.sk];
 if(s&&festSkin(s)&&!festOpen()){try{toast('Этот скин уже убрали из магазина')}catch(e){}return}
 return _b.apply(this,arguments);
}}

{const _fs=fillSkinRow;fillSkinRow=function(id,side){
 if(festOpen())return _fs.apply(this,arguments);
 const hid=[];
 for(const s of Object.values(SKINS)){
  if(festSkin(s)&&s.ch===id&&!festOwned(s.id)){hid.push([s,s.ch]);s.ch='__fest_hidden__'}
 }
 try{return _fs.apply(this,arguments)}
 finally{for(const x of hid)x[0].ch=x[1]}
}}

{const _ls=loadSave;loadSave=function(){const r=_ls.apply(this,arguments);try{festEnsure()}catch(e){}return r}}
if(typeof S!=="undefined"&&S)try{festEnsure()}catch(e){}

window.WWFest={skin:festSkin,ensure:festEnsure,left:festLeft,open:festOpen,fmt:festFmt,offered:festOffered,MS:FEST_MS};
})();
