/* ===== Patch 5.1: survivor bots loop ("мансят") around small obstacles (pillars, tables, wall blocks) during a chase,
   keeping the obstacle between themselves and the killer, like a human player. Movement only; no new abilities. ===== */
let _wwLoopKey=null,_wwLoops=[];
function wwLoops(){
 if(_wwLoopKey===G)return _wwLoops;_wwLoopKey=G;_wwLoops=[];const C=WW51.LOOP;
 const blk=(x,y)=>{if(x<0||y<0||x>=MW||y>=MH)return true;const t=tiles[I(x,y)];return t===1||(t===0&&SOLIDO[objAt[I(x,y)]]===1)};
 const seen=new Uint8Array(NT);
 for(let y0=1;y0<MH-1;y0++)for(let x0=1;x0<MW-1;x0++){const i0=I(x0,y0);if(seen[i0]||!blk(x0,y0))continue;
  const st=[[x0,y0]],cells=[];seen[i0]=1;let edge=false,x1=x0,x2=x0,y1=y0,y2=y0;
  while(st.length){const [x,y]=st.pop();cells.push([x,y]);if(x<=0||y<=0||x>=MW-1||y>=MH-1)edge=true;x1=Math.min(x1,x);x2=Math.max(x2,x);y1=Math.min(y1,y);y2=Math.max(y2,y);
   if(cells.length>C.maxTiles+1)edge=true;
   for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const X=x+dx,Y=y+dy;if(X<0||Y<0||X>=MW||Y>=MH)continue;const j=I(X,Y);if(seen[j]||!blk(X,Y))continue;seen[j]=1;st.push([X,Y])}}
  if(edge||cells.length>C.maxTiles||x2-x1>=C.maxSpan||y2-y1>=C.maxSpan)continue;
  let ring=0,ok=0;for(let y=y1-1;y<=y2+1;y++)for(let x=x1-1;x<=x2+1;x++){if(x>=x1&&x<=x2&&y>=y1&&y<=y2)continue;ring++;if(walkT(x,y)&&tiles[I(x,y)]===0)ok++}
  if(ok<ring*C.ringFree)continue;
  const cx=(x1+x2+1)/2*TS,cy=(y1+y2+1)/2*TS;
  _wwLoops.push({cx,cy,r:Math.max(x2-x1+1,y2-y1+1)*TS*0.5*1.15+20,n:cells.length});
 }
 return _wwLoops;
}
function wwSurvLoop(s,dt){
 const ai=s.ai,C=WW51.LOOP;if(!ai)return;
 const k=nearestKiller(s);if(!k||k.gone){ai.wwLoop=null;return}
 const dk=dist(s,k);
 if(s.state!=='normal'||s.act||s.hide||ai.hideTgt||ai.repairGen||!(ai.fear>0)||k.stun>0||G.power&&G.gates.some(g=>g.open)){ai.wwLoop=null;return}
 let L=ai.wwLoop;
 const chasingMe=k.bot?(k.ai&&k.ai.state==='chase'&&k.ai.tgt===s):(killerVisibleTo(s,k)&&Math.abs(angDiff(k.face,Math.atan2(s.y-k.y,s.x-k.x)))<0.9);
 if(L){const sepNow=Math.abs(angDiff(Math.atan2(k.y-L.o.cy,k.x-L.o.cx),Math.atan2(s.y-L.o.cy,s.x-L.o.cx)));
  // leave: killer gone far / lost interest, or loop time over AND the killer is on the far side (a clean break, like a player)
  if(dk>C.exit||dk<C.tooClose||(!chasingMe&&G.t>L.t0+C.cooldown)||(G.t>L.until&&sepNow>2.5)){ai.wwLoop=null;ai.wwLoopCd=G.t+C.cooldown;ai.flee=null;return}}
 if(!L){
  if(G.t<(ai.wwLoopCd||0)||dk>C.enter||!chasingMe||!killerVisibleTo(s,k))return;
  if(ai.wwLoopRoll!==ai.lastKt){ai.wwLoopRoll=ai.lastKt;ai.wwLoopUse=Math.random()<C.skill0+C.skill1*G.diff.sSmart}
  if(!ai.wwLoopUse)return;
  let best=null,bd=C.find;for(const o of wwLoops()){const d=dxy(s.x,s.y,o.cx,o.cy);if(d<bd&&o.n>=C.minTiles&&dxy(k.x,k.y,o.cx,o.cy)>d*0.8&&!G.surv.some(q=>q!==s&&q.ai&&q.ai.wwLoop&&q.ai.wwLoop.o===o)){bd=d;best=o}}
  if(!best)return;
  L=ai.wwLoop={o:best,t0:G.t,until:G.t+C.maxTime,dir:0};
 }
 const o=L.o;const as=Math.atan2(s.y-o.cy,s.x-o.cx),ak=Math.atan2(k.y-o.cy,k.x-o.cx);const sep=angDiff(ak,as);
 if(!L.dir||Math.abs(sep)<2.4)L.dir=sep>=0?1:-1;
 let tx=0,ty=0,found=false;
 for(const st of [0.85,0.6,0.4]){const a=as+L.dir*st;tx=o.cx+Math.cos(a)*o.r;ty=o.cy+Math.sin(a)*o.r;if(walkT(Math.floor(tx/TS),Math.floor(ty/TS))){found=true;break}}
 if(!found){ai.wwLoop=null;ai.wwLoopCd=G.t+C.cooldown;return}
 s.sprint=dk<300;aiGo(s,tx,ty,dt);
}
{const _bsL=botSurv;botSurv=function(s,dt){const r=_bsL.apply(this,arguments);try{if(s&&s.bot&&G&&!window.__ww51AIoff)wwSurvLoop(s,dt)}catch(e){console.error('p51 loop',e)}return r}}
