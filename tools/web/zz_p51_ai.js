/* ===== Patch 5.1: killer bot target choice with commitment + hysteresis (human-like, not stronger).
   Called from botKiller (g_ai.js) instead of "closest seen survivor this frame". Sees exactly what the original sees
   (killerSees); only adds memory and decision time. ===== */
function wwKScore(k,s){return dist(k,s)-(s.hp<s.maxHp?WW51.AI.injured:0)}
function wwKTarget(k,dt){
 const ai=k.ai,C=WW51.AI;
 if(window.__ww51AIoff){ai.wwNoReact=false;let vis=null,vd=1e9;for(const s of G.surv){if(!killerSees(k,s))continue;const sc=dist(k,s)-(s===ai.tgt?80:0);if(sc<vd){vd=sc;vis=s}}if(vis&&ai.state==='chase'&&ai.tgt&&ai.tgt!==vis&&killerSees(k,ai.tgt))vis=ai.tgt;return vis} // A/B test only
 const seen=[];for(const s of G.surv)if(killerSees(k,s))seen.push(s);
 const cur=ai.tgt&&ai.tgt.state==='normal'&&!(ai.tgt.invis>0)?ai.tgt:null;
 const curVis=!!cur&&seen.indexOf(cur)>=0;
 if(curVis)ai.wwSeenT=G.t;
 ai.wwNoReact=false;
 if(cur&&ai.state==='chase'&&(curVis||G.t-(ai.wwSeenT||0)<=C.grace)){
  // committed: look for a clearly better rival, and only switch after it stays better for a moment
  let best=null,bs=1e9;for(const s of seen){if(s===cur)continue;const sc=wwKScore(k,s);if(sc<bs){bs=sc;best=s}}
  const cs=wwKScore(k,cur);
  if(best&&bs<cs-C.margin&&G.t-(ai.wwCommitT||0)>=C.minCommit){
   if(ai.wwRival!==best){ai.wwRival=best;ai.wwRivalT=G.t}
   if(G.t-ai.wwRivalT>=C.switchDelay){ai.wwRival=null;ai.wwCommitT=G.t;ai.wwSeenT=G.t;ai.seenT=Math.min(ai.seenT||G.t,G.t-G.diff.kReact+C.switchReact);return best}
  }else ai.wwRival=null;
  return cur;
 }
 ai.wwRival=null;
 if(!seen.length)return null;
 // fresh choice: closest / injured, a grudge for the last target (strong if just lost), sometimes the 2nd best
 const recent=G.t-(ai.wwSeenT||-99)<C.reacq;
 const sc=seen.map(s=>[wwKScore(k,s)-(s===ai.tgt?(recent?C.margin:80):0),s]).sort((a,b)=>a[0]-b[0]);
 if(recent&&sc[0][1]===ai.tgt){ai.wwNoReact=true;ai.wwSeenT=G.t;return ai.tgt}
 const pickI=sc.length>1&&Math.random()<C.mistake&&sc[1][0]-sc[0][0]<220?1:0;
 ai.wwCommitT=G.t;ai.wwSeenT=G.t;
 return sc[pickI][1];
}
