/* ===== Unity 5.0: generators never stand in the middle of the map (Максим's request).
   Every map keeps its own hand-placed generator spots; a spot inside the central zone is moved to the best free floor tile
   outside it (a room that has no generator yet, as far as possible from the other generators and from the survivor spawn,
   not next to a door/gate, not in water, map stays fully connected). Deterministic, so all players get the same layout. ===== */
const WW_GEN_ZONE={x0:21,x1:43,y0:13,y1:27}; // central third of the 64×40 map (tiles)
const wwInCentre=(x,y)=>x>=WW_GEN_ZONE.x0&&x<WW_GEN_ZONE.x1&&y>=WW_GEN_ZONE.y0&&y<WW_GEN_ZONE.y1;
window.__wwGenMoves={};
(function(){
 const prev=CUR_MAP,prevH=CUR_HALLO;
 const comps=()=>{const seen=new Uint8Array(NT);let c=0;for(let s0=0;s0<NT;s0++){if(seen[s0]||tiles[s0]===1||SOLIDO[objAt[s0]])continue;c++;const st=[s0];seen[s0]=1;
  while(st.length){const i=st.pop();const x=i%MW,y=(i/MW)|0;for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const X=x+dx,Y=y+dy;if(!inB(X,Y))continue;const j=I(X,Y);if(seen[j]||tiles[j]===1||SOLIDO[objAt[j]])continue;seen[j]=1;st.push(j)}}}return c};
 for(const id of Object.keys(MAPS)){
  const M=MAPS[id];if(!M||!Array.isArray(M.GEN_T)||!M.GEN_T.some(([x,y])=>wwInCentre(x,y)))continue;
  CUR_MAP='';loadMap(id,false);
  const water=M.WATER||[];const inW=(x,y)=>water.some(r=>x>=r[0]&&x<r[0]+r[2]&&y>=r[1]&&y<r[1]+r[3]);
  const gens=M.GEN_T.map(p=>p.slice());const moves=[];
  const KS=M.KILL_SPAWN;const spawns=(M.SURV_SPAWN||[]).concat(Array.isArray(KS)&&typeof KS[0]==='number'?[KS]:(KS||[]));
  const vents=[];(M.VENT_PAIRS||[]).forEach(p=>p.forEach(v=>vents.push(v)));
  for(let gi=0;gi<gens.length;gi++){const [gx,gy]=gens[gi];if(!wwInCentre(gx,gy))continue;
   objAt[I(gx,gy)]=O.NONE;const base=comps();
   const others=gens.filter((g,k)=>k!==gi);const genRooms=new Set(others.map(([x,y])=>roomOf[I(x,y)]));
   let best=null,bs=-1e9;
   for(let y=1;y<MH-1;y++)for(let x=1;x<MW-1;x++){const i=I(x,y);
    if(wwInCentre(x,y)||tiles[i]!==0||objAt[i]||inW(x,y))continue;
    const r=ROOMS[roomOf[i]];if(!r)continue;
    let nearDoor=false,free=0;for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1],[1,1],[1,-1],[-1,1],[-1,-1]]){const j=I(x+dx,y+dy);if(tiles[j]===2||tiles[j]===3)nearDoor=true;if(tiles[j]===0&&!SOLIDO[objAt[j]])free++}
    if(nearDoor||free<5)continue;
    if(vents.some(([vx,vy])=>Math.abs(vx-x)+Math.abs(vy-y)<3))continue;
    const dSp=spawns.length?Math.min(...spawns.map(([sx,sy])=>Math.hypot(sx-x,sy-y))):99;if(dSp<5)continue;
    const dG=others.length?Math.min(...others.map(([ox,oy])=>Math.hypot(ox-x,oy-y))):99;
    const cor=r.id.indexOf('cor')>=0;
    // prefer a room without a generator, far from the others, not a corridor, not hugging the outer edge
    const s=Math.min(dG,18)*2+(genRooms.has(roomOf[i])?-12:0)+(cor?-20:0)+Math.min(dSp,10)-(x<3||x>MW-4||y<3||y>MH-4?6:0)-Math.abs((x-r.x)-(r.w-1)/2)*0.15-Math.abs((y-r.y)-(r.h-1)/2)*0.15;
    if(s>bs){objAt[i]=O.GEN;const ok=comps()<=base;objAt[i]=O.NONE;if(ok){bs=s;best=[x,y]}}
   }
   if(best){moves.push([gx,gy,best[0],best[1]]);gens[gi]=best;objAt[I(best[0],best[1])]=O.GEN}else objAt[I(gx,gy)]=O.GEN;
  }
  M.GEN_T=gens;window.__wwGenMoves[id]=moves;
 }
 CUR_MAP='';if(prev)loadMap(prev,prevH);else{CUR_MAP='';}
})();
