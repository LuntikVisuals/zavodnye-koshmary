const fs=require('fs');
module.exports=(env)=>{const out=require('path').resolve(__dirname,'../../shots/patch/steps');fs.mkdirSync(out,{recursive:true});
 const sr=48000;let all=[];
 for(const surf of ['hard','wood','soft','loose','grass','mud'])for(const run of [0,1]){
  let seq=[];for(let k=0;k<6;k++){const d=env.ev(`Array.from(wwStepSynth(${JSON.stringify(surf)},${run},${sr}))`);const gap=Math.floor(sr*(run?0.27:0.42));const buf=new Float32Array(gap);buf.set(d.slice(0,gap).map(x=>x*(run?1:0.8)));seq=seq.concat(Array.from(buf))}
  all=all.concat(seq,Array.from(new Float32Array(sr*0.4)));
  wav(out+`/${surf}_${run?'run':'walk'}.wav`,seq,sr)}
 wav(out+'/all_surfaces.wav',all,sr);console.log('ok',out)
 function wav(f,d,sr){const b=Buffer.alloc(44+d.length*2);b.write('RIFF',0);b.writeUInt32LE(36+d.length*2,4);b.write('WAVEfmt ',8);b.writeUInt32LE(16,16);b.writeUInt16LE(1,20);b.writeUInt16LE(1,22);b.writeUInt32LE(sr,24);b.writeUInt32LE(sr*2,28);b.writeUInt16LE(2,32);b.writeUInt16LE(16,34);b.write('data',36);b.writeUInt32LE(d.length*2,40);for(let i=0;i<d.length;i++)b.writeInt16LE(Math.max(-32767,Math.min(32767,Math.round(d[i]*32767))),44+i*2);fs.writeFileSync(f,b)}
};
