/* ===== Patch 5.1: test/capture helpers (called only by the test tools through the eval port; no effect on play) ===== */
function p51NoKillers(){for(const k of G.killers){k.x=60*32;k.y=2*32;k.gone=true}return true}
function p51AtGen(i,prog){const g=G.gens[i];const sp=repairSpot(g,G.you);G.you.x=sp.x;G.you.y=sp.y;g.prog=prog;for(const o of G.gens)o.wwNextMg=0.99;return [g.tx,g.ty]}
function p51Hold(){const y=G.you;IN.btn.act=true;if(!y.act)doInteractS(y,findInteractS(y));return y.act&&y.act.type}
function p51Release(){IN.btn.act=false;return true}
function p51MgSoon(i){const g=G.gens[i];g.wwNextMg=g.prog+0.002;return g.prog}
function p51KillerAt(i,dx,dy){const k=G.killers[0];k.gone=false;const g=G.gens[i];k.x=g.x+dx;k.y=g.y+dy;k.atkCd=0;return true}
function p51Kick(i){const k=G.killers[0];k.atkCd=0;return wwBreakGen(k,G.gens[i])}
function p51LanP(p){return {nick:p.nick,pref:p.pref,as:p.as,ch:p.ch,why:p.why}}
function p51LanK(k){return {id:k.ch.id,human:!k.bot||k===G.you,net:k.netHuman||0,you:k===G.you}}
