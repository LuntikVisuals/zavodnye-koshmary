// Validate a map: everything reachable, objects on floor and reachable, spawns/stage/notes/grates free. Usage: MAP=castle node sim.js map_check.js
module.exports=(env)=>{const map=process.env.MAP||'castle';env.start({map,role:'s',killer:'chorist'});
 const r=env.ev(`(function(){const out=[];const seen=new Uint8Array(NT);const q=[];const s0=SURV_SPAWN[0];q.push(I(s0[0],s0[1]));seen[q[0]]=1;
  while(q.length){const i=q.pop();const x=i%MW,y=(i/MW)|0;for(const [dx,dy] of [[1,0],[-1,0],[0,1],[0,-1]]){const xx=x+dx,yy=y+dy;if(!inB(xx,yy))continue;const j=I(xx,yy);if(seen[j])continue;if(!walkT(xx,yy)&&tiles[j]!==3)continue;seen[j]=1;q.push(j)}}
  let un=[];for(let i=0;i<NT;i++){if(tiles[i]!==1&&!seen[i]&&SOLIDO[objAt[i]]!==1&&tiles[i]!==3)un.push([i%MW,(i/MW)|0])}
  out.push('unreachable floor: '+un.length+' '+JSON.stringify(un.slice(0,20)));
  const adj=(x,y)=>[[1,0],[-1,0],[0,1],[0,-1]].some(([dx,dy])=>inB(x+dx,y+dy)&&seen[I(x+dx,y+dy)]);
  const chk=(name,L,needFree)=>{const bad=[];for(const [x,y] of L){const i=I(Math.floor(x),Math.floor(y));if(tiles[i]===1)bad.push([x,y,'wall']);else if(needFree&&objAt[i]&&!(name==='VENT'))bad.push([x,y,'obj'+objAt[i]]);else if(!seen[i]&&!adj(Math.floor(x),Math.floor(y)))bad.push([x,y,'unreach'])}out.push(name+': '+L.length+' bad '+JSON.stringify(bad))};
  chk('GEN',GEN_T);chk('LOCKER',LOCKER_T);chk('TABLE',TABLE_T);chk('VENT',[].concat(...VENT_PAIRS),1);chk('NOTE',NOTE_SPOTS,1);chk('GRATE',GRATE_T,1);chk('SPEAKER',SPEAKER_T,1);
  chk('SURV_SPAWN',SURV_SPAWN,1);chk('KILL_SPAWN',[KILL_SPAWN],1);chk('STAGE_SLOTS',STAGE_SLOTS,1);
  if(MAPDEF.TORCHES)chk('TORCHES',MAPDEF.TORCHES,1);if(MAPDEF.KING){const K=MAPDEF.KING;chk('KING',[K.goblet,K.throne,K.winch,K.princess].concat(K.torches),1)}
  out.push('gens in game '+G.gens.length+', hides '+G.hides.length+', loops '+(typeof wwLoops==='function'?wwLoops().length:'?'));
  // ascii
  let s='';for(let y=0;y<MH;y++){for(let x=0;x<MW;x++){const i=I(x,y),t=tiles[i],o=objAt[i];s+=t===1?'#':t===2?'D':t===3?'G':o===O.GEN?'g':o===O.LOCKER?'L':o?'o':seen[i]?'.':'?'}s+='\\n'}out.push(s);
  return out.join('\\n')})()`);console.log(r);console.log(env.logs.filter(l=>/warn|obj on/i.test(l)).slice(0,10).join('\n'));env.ev('__T.finish()')};
