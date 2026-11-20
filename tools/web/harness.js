/* WW Unity autoplay test harness (evaluated in the player via the eval port; test-only, not shipped in game.js) */
(function(){
const Z=()=>window.ZK;
window.__T={
  errs:[],
  lists(){const K=Z().KILLERS.map(k=>k.id),H=Z().HUNTERS.map(h=>h.id);return {K,H}},
  start(o){
    const ZK=Z(),S=ZK.S;this.errs=[];
    window.__noIntro=1;window.__noVoice=1;window.__noStreak=1;window.__noLoad=1;
    window.__forceMap=o.map;window.__forceKiller=o.killer;window.__forcePartner=o.partner;window.__forceTeam=o.team||'1v4';
    if(o.surv){S.sel.h=o.surv;if(!S.unl.h.includes(o.surv))S.unl.h.push(o.surv)} if(o.pk){S.sel.k=o.pk;if(!S.unl.k.includes(o.pk))S.unl.k.push(o.pk)}
    S.set.diff=o.diff===undefined?1:o.diff; S.rank.mode=o.ranked?'ranked':'casual'; S.set.team=o.team||'1v4';
    if(ZK.mode!=='menu')ZK.setMode('menu');
    ZK.startNight(o.role,o.opt||{});
    const G=ZK.G;G.you.bot=true;ZK.setMode('game');
    const centre=G.gens.filter(g=>window.wwInCentre&&wwInCentre(g.tx,g.ty)).map(g=>[g.tx,g.ty]);
    return {map:G.map,role:G.role,duo:G.duo,ranked:G.ranked,ev:G.ev,diff:G.diff,you:G.you.ch.id,killers:G.killers.map(k=>k.ch.id),surv:G.surv.map(s=>s.ch.id),gens:G.gens.map(g=>[g.tx,g.ty]),centre,timer:G.timer};
  },
  step(n,renderEvery){
    const ZK=Z();let G=ZK.G,i=0;
    for(;i<n;i++){G=ZK.G;if(!G||G.over)break;
      try{ZK.updateGame(1/30)}catch(e){this.errs.push('update: '+(e&&e.stack||e));break}
      if(renderEvery&&i%renderEvery===0){try{ZK.renderGame(1/30)}catch(e){this.errs.push('render: '+(e&&e.stack||e));break}}
      G.you.bot=true;
    }
    G=ZK.G;
    return {i,over:!!(G&&G.over),t:G&&+G.t.toFixed(1),timer:G&&+G.timer.toFixed(1),gd:G&&G.gensDone,gn:G&&G.gensNeed,
      surv:G&&G.surv.map(s=>s.state),mode:ZK.mode,errs:this.errs.slice(0,3)};
  },
  finish(){const ZK=Z();try{if(ZK.G&&!ZK.G.over)ZK.forceEnd&&ZK.forceEnd()}catch(e){this.errs.push('forceEnd: '+e)}return {mode:ZK.mode,errs:this.errs.slice(0,3)}}
};
})();
