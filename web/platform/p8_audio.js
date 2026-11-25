/* WW Unity platform: WebAudio subset + HTMLAudioElement, mirrored to the native (C#) audio engine via command batches. */
'use strict';
let __aq=[];let __audioSeq=1;
function __aflush(){if(!__aq.length)return;const s=JSON.stringify(__aq);__aq=[];__H.audio(s)}
function __acmd(...a){__aq.push(a);if(__aq.length>400)__aflush()}
class AudioParam{constructor(node,name,def,min,max){this._n=node;this._name=name;this._v=def;this.defaultValue=def;this.minValue=min??-3.4e38;this.maxValue=max??3.4e38;this._ev=[]}
  get value(){return this._eval(this._n.context.currentTime)}
  set value(v){v=+v;if(!isFinite(v))return;this._v=v;/* per spec: setting value = setValueAtTime(v, currentTime) */const t=this._n.context.currentTime;this._ins({k:0,v,t});__acmd('pv',this._n._id,this._name,v)}
  _ins(e){const ev=this._ev;let i=ev.length;while(i>0&&ev[i-1].t>e.t)i--;ev.splice(i,0,e);if(ev.length>64){/* drop old fully-elapsed events, keep latest as base */const now=this._n.context.currentTime;let k=0;while(k<ev.length-2&&ev[k+1].t<=now)k++;if(k>0){const base=this._eval(ev[k].t);ev.splice(0,k);ev[0]={k:0,v:base,t:ev[0].t}}}}
  _eval(t){const ev=this._ev;if(!ev.length)return this._v;let v=this._v,pt=0,pv=this._v;for(let i=0;i<ev.length;i++){const e=ev[i];if(e.k===1||e.k===2){if(t<e.t){if(t<pt)return pv;const f=(t-pt)/Math.max(1e-9,e.t-pt);if(e.k===1)return pv+(e.v-pv)*f;if(pv<=0||e.v<=0)return pv;return pv*Math.pow(e.v/pv,f)}pv=e.v;pt=e.t;continue}
      if(e.t>t)return pv;if(e.k===0){pv=e.v;pt=e.t}else if(e.k===3){const nx=ev[i+1];const end=nx&&nx.t<=t?nx.t:t;const vv=e.v+(pv-e.v)*Math.exp(-(end-e.t)/Math.max(1e-6,e.tc));if(nx&&nx.t<=t){pv=vv;pt=nx.t;continue}return vv}}return pv}
  setValueAtTime(v,t){v=+v;t=Math.max(0,+t);if(!isFinite(v)||!isFinite(t))throw new TypeError('non-finite');this._ins({k:0,v,t});__acmd('pa',this._n._id,this._name,0,v,t,0);return this}
  linearRampToValueAtTime(v,t){v=+v;t=Math.max(0,+t);this._ins({k:1,v,t});__acmd('pa',this._n._id,this._name,1,v,t,0);return this}
  exponentialRampToValueAtTime(v,t){v=+v;t=Math.max(0,+t);if(v===0)throw new RangeError('exponential ramp to 0');this._ins({k:2,v,t});__acmd('pa',this._n._id,this._name,2,v,t,0);return this}
  setTargetAtTime(v,t,tc){v=+v;t=Math.max(0,+t);tc=+tc;this._ins({k:3,v,t,tc});__acmd('pa',this._n._id,this._name,3,v,t,tc);return this}
  setValueCurveAtTime(curve,t,d){const n=curve.length;for(let i=0;i<n;i++)this.linearRampToValueAtTime(curve[i],t+d*i/Math.max(1,n-1));return this}
  cancelScheduledValues(t){t=+t;const base=this._eval(t);this._ev=this._ev.filter(e=>e.t<t);if(!this._ev.length)this._v=base;__acmd('pa',this._n._id,this._name,4,0,t,0);return this}
  cancelAndHoldAtTime(t){const v=this._eval(t);this.cancelScheduledValues(t);this.setValueAtTime(v,t);return this}
  connect(){}}
/* like WebAudio: once the JS object is unreachable the native node may be dropped when nothing feeds it any more */
const __audioFin=typeof FinalizationRegistry==='function'?new FinalizationRegistry(id=>__acmd('gc',id)):null;
class AudioNode extends EventTarget{constructor(ctx,kind,args){super();this.context=ctx;this._id=__audioSeq++;this._kind=kind;this.numberOfInputs=1;this.numberOfOutputs=1;this.channelCount=2;__acmd('new',this._id,kind,args||null);if(__audioFin)__audioFin.register(this,this._id)}
  connect(dst,out,inp){if(dst instanceof AudioParam){__acmd('con',this._id,dst._n._id,dst._name);return}if(!dst||dst._id===undefined)throw new TypeError('connect target');__acmd('con',this._id,dst._id,null);return dst}
  disconnect(dst){if(dst===undefined||typeof dst==='number')__acmd('dis',this._id,null,null);else if(dst instanceof AudioParam)__acmd('dis',this._id,dst._n._id,dst._name);else __acmd('dis',this._id,dst._id,null)}}
class GainNode extends AudioNode{constructor(ctx){super(ctx,'gain');this.gain=new AudioParam(this,'gain',1)}}
class OscillatorNode extends AudioNode{constructor(ctx){super(ctx,'osc');this.frequency=new AudioParam(this,'frequency',440);this.detune=new AudioParam(this,'detune',0);this._type='sine';this.onended=null}
  get type(){return this._type}set type(v){if(!/^(sine|square|sawtooth|triangle)$/.test(v))return;this._type=v;__acmd('prop',this._id,'type',v)}
  setPeriodicWave(){}
  start(t){if(this._st)throw new DOMException('already started','InvalidStateError');this._st=true;__acmd('start',this._id,+t||0,0,-1);__audioEnd.set(this._id,this)}
  stop(t){if(!this._st)throw new DOMException('not started','InvalidStateError');__acmd('stop',this._id,+t||0)}}
class BiquadFilterNode extends AudioNode{constructor(ctx){super(ctx,'biquad');this.frequency=new AudioParam(this,'frequency',350);this.Q=new AudioParam(this,'Q',1);this.gain=new AudioParam(this,'gain',0);this.detune=new AudioParam(this,'detune',0);this._type='lowpass'}
  get type(){return this._type}set type(v){this._type=v;__acmd('prop',this._id,'type',v)}getFrequencyResponse(){}}
class DynamicsCompressorNode extends AudioNode{constructor(ctx){super(ctx,'comp');this.threshold=new AudioParam(this,'threshold',-24);this.knee=new AudioParam(this,'knee',30);this.ratio=new AudioParam(this,'ratio',12);this.attack=new AudioParam(this,'attack',0.003);this.release=new AudioParam(this,'release',0.25);this.reduction=0}}
class StereoPannerNode extends AudioNode{constructor(ctx){super(ctx,'pan');this.pan=new AudioParam(this,'pan',0)}}
class DelayNode extends AudioNode{constructor(ctx,max){super(ctx,'delay',[max||1]);this.delayTime=new AudioParam(this,'delayTime',0)}}
class WaveShaperNode extends AudioNode{constructor(ctx){super(ctx,'shaper');this._curve=null;this.oversample='none'}get curve(){return this._curve}set curve(c){this._curve=c;__acmd('prop',this._id,'curve',c?Array.from(c):null)}}
class ConvolverNode extends AudioNode{constructor(ctx){super(ctx,'gain');this.buffer=null;this.normalize=true}}
class AnalyserNode extends AudioNode{constructor(ctx){super(ctx,'gain');this.fftSize=2048;this.frequencyBinCount=1024}getByteFrequencyData(a){a.fill(0)}getFloatTimeDomainData(a){a.fill(0)}getByteTimeDomainData(a){a.fill(128)}}
class AudioBuffer{constructor(o){this.numberOfChannels=o.numberOfChannels||1;this.length=o.length|0;this.sampleRate=o.sampleRate||48000;this.duration=this.length/this.sampleRate;this._ch=[];for(let i=0;i<this.numberOfChannels;i++)this._ch.push(new Float32Array(this.length));this._id=0;this._dirty=true}
  getChannelData(i){this._dirty=true;return this._ch[i]}copyToChannel(src,i,o){this._ch[i].set(src,o||0);this._dirty=true}copyFromChannel(dst,i,o){dst.set(this._ch[i].subarray(o||0,(o||0)+dst.length))}
  _upload(){if(this._native){return this._id}if(!this._id)this._id=__audioSeq++;if(this._dirty){this._dirty=false;__aflush();const all=new Float32Array(this.length*this.numberOfChannels);for(let c=0;c<this.numberOfChannels;c++)all.set(this._ch[c],c*this.length);__H.audioBuffer(this._id,this.numberOfChannels,this.length,this.sampleRate,all.buffer)}return this._id}}
class AudioBufferSourceNode extends AudioNode{constructor(ctx){super(ctx,'src');this.playbackRate=new AudioParam(this,'playbackRate',1);this.detune=new AudioParam(this,'detune',0);this._buf=null;this._loop=false;this.loopStart=0;this.loopEnd=0;this.onended=null}
  get buffer(){return this._buf}set buffer(b){this._buf=b}
  get loop(){return this._loop}set loop(v){this._loop=!!v;__acmd('prop',this._id,'loop',this._loop)}
  start(t,off,dur){if(this._st)throw new DOMException('already started','InvalidStateError');this._st=true;if(this._buf){const id=this._buf._upload();__acmd('prop',this._id,'buffer',id)}__acmd('prop',this._id,'loopRange',[this.loopStart,this.loopEnd]);__acmd('start',this._id,+t||0,+off||0,dur===undefined?-1:+dur);__audioEnd.set(this._id,this)}
  stop(t){if(!this._st)throw new DOMException('not started','InvalidStateError');__acmd('stop',this._id,+t||0)}}
class MediaElementAudioSourceNode extends AudioNode{constructor(ctx,o){const el=o.mediaElement;if(el._srcNode)throw new DOMException('already connected','InvalidStateError');super(ctx,'media',[el._mid]);this.mediaElement=el;el._srcNode=this}}
const __audioEnd=new Map();
class BaseAudioContext extends EventTarget{}
let __actx=null;
class AudioContext extends BaseAudioContext{constructor(){super();this._state='suspended';this.sampleRate=__H.audioRate();this.destination={_id:0,context:this,maxChannelCount:2,channelCount:2};this.listener={};this.baseLatency=0.01;this.outputLatency=0.02;this.onstatechange=null;__actx=this;__acmd('ctx',1);
    /* Android WebView with mediaPlaybackRequiresUserGesture=false: contexts start running */this._setState('running')}
  get state(){return this._state}_setState(s){if(this._state===s)return;this._state=s;__acmd('state',s);try{this.dispatchEvent(new Event('statechange'));if(this.onstatechange)this.onstatechange()}catch(e){}}
  get currentTime(){return __H.audioTime()}
  resume(){if(this._state!=='closed')this._setState('running');return Promise.resolve()}suspend(){if(this._state!=='closed')this._setState('suspended');return Promise.resolve()}close(){this._setState('closed');return Promise.resolve()}
  createGain(){return new GainNode(this)}createOscillator(){return new OscillatorNode(this)}createBiquadFilter(){return new BiquadFilterNode(this)}createDynamicsCompressor(){return new DynamicsCompressorNode(this)}createStereoPanner(){return new StereoPannerNode(this)}createDelay(m){return new DelayNode(this,m)}createWaveShaper(){return new WaveShaperNode(this)}createConvolver(){return new ConvolverNode(this)}createAnalyser(){return new AnalyserNode(this)}
  createBufferSource(){return new AudioBufferSourceNode(this)}createBuffer(ch,len,sr){return new AudioBuffer({numberOfChannels:ch,length:len,sampleRate:sr})}createMediaElementSource(el){return new MediaElementAudioSourceNode(this,{mediaElement:el})}
  createPeriodicWave(){return{}}
  getOutputTimestamp(){return{contextTime:this.currentTime,performanceTime:performance.now()}}
  decodeAudioData(ab,ok,err){return new Promise((res,rej)=>{setTimeout(()=>{let meta=null;try{__aflush();const u=ab instanceof ArrayBuffer?ab:ab.buffer;meta=__H.decodeAudio(u)}catch(e){meta=null}
      if(!meta){const ex=new DOMException('Unable to decode audio data','EncodingError');if(err)err(ex);rej(ex);return}const p=meta.split(',');const b=new AudioBuffer({numberOfChannels:+p[1],length:+p[2],sampleRate:+p[3]});b._id=+p[0];b._native=true;b._dirty=false;if(ok)ok(b);res(b)},0)})}}
globalThis.AudioContext=AudioContext;globalThis.webkitAudioContext=AudioContext;globalThis.AudioParam=AudioParam;globalThis.AudioNode=AudioNode;globalThis.GainNode=GainNode;globalThis.AudioBuffer=AudioBuffer;globalThis.OscillatorNode=OscillatorNode;globalThis.AudioBufferSourceNode=AudioBufferSourceNode;globalThis.BiquadFilterNode=BiquadFilterNode;
globalThis.OfflineAudioContext=undefined;
/* ---- HTMLMediaElement ---- */
const __media=new Map();let __mediaSeq=1;
class HTMLMediaElement extends HTMLElement{constructor(tag){super(tag);this._mid=__mediaSeq++;__media.set(this._mid,new WeakRef(this));this._paused=true;this._ended=false;this._ct=0;this._dur=NaN;this._vol=1;this._loop=false;this._muted=false;this._rate=1;this.readyState=0;this.preload='auto';this.autoplay=false;this.crossOrigin=null;this._src='';__acmd('mnew',this._mid)}
  get src(){return this._src}set src(v){v=String(v);this._src=v;this.setAttribute('src',v);this._load()}
  _load(){const v=this._src;this._ended=false;this._ct=0;this._dur=NaN;this.readyState=0;if(!v){__acmd('mload',this._mid,'');return}
    if(v.startsWith('blob:')){const b=__blobUrls.get(v);if(!b){setTimeout(()=>this._fireErr(),0);return}__aflush();__H.mediaBytes(this._mid,b._u.buffer.byteLength===b._u.length?b._u.buffer:b._u.slice().buffer,b.type||'')}
    else if(v.startsWith('data:')){const m=/^data:([^;,]*)(;base64)?,(.*)$/s.exec(v);if(!m){setTimeout(()=>this._fireErr(),0);return}const by=m[2]?__b64bytes(m[3]):new TextEncoder().encode(decodeURIComponent(m[3]));__aflush();__H.mediaBytes(this._mid,by.slice().buffer,m[1])}
    else __acmd('mload',this._mid,v)}
  load(){this._load()}
  _fireErr(){this.error={code:4,message:'MEDIA_ERR_SRC_NOT_SUPPORTED'};this.dispatchEvent(new Event('error'))}
  get currentTime(){return this._ct}set currentTime(v){v=+v;if(!isFinite(v))return;this._ct=Math.max(0,v);this._ended=false;__acmd('mseek',this._mid,this._ct)}
  get duration(){return this._dur}get paused(){return this._paused}get ended(){return this._ended}
  get volume(){return this._vol}set volume(v){v=+v;if(!(v>=0&&v<=1))throw new DOMException('volume out of range','IndexSizeError');this._vol=v;__acmd('mvol',this._mid,this._muted?0:v)}
  get muted(){return this._muted}set muted(v){this._muted=!!v;__acmd('mvol',this._mid,this._muted?0:this._vol)}
  get loop(){return this._loop}set loop(v){this._loop=!!v;__acmd('mloop',this._mid,this._loop)}
  get playbackRate(){return this._rate}set playbackRate(v){this._rate=+v||1}
  play(){if(!this._src)return Promise.reject(new DOMException('no source','NotSupportedError'));if(this._ended&&!this._loop){this._ct=0;this._ended=false;__acmd('mseek',this._mid,0)}this._paused=false;__acmd('mplay',this._mid);__mediaLive.add(this);return new Promise((res,rej)=>{this._playP={res,rej};})}
  pause(){if(this._paused)return;this._paused=true;__acmd('mpause',this._mid);this.dispatchEvent(new Event('pause'))}
  canPlayType(t){return/audio\/(mpeg|mp3|ogg|wav)/.test(t)?'probably':''}
  get buffered(){return{length:0,start:()=>0,end:()=>0}}
}
class HTMLAudioElement extends HTMLMediaElement{constructor(src){super('audio');if(src!==undefined)this.src=src}}
globalThis.HTMLMediaElement=HTMLMediaElement;globalThis.HTMLAudioElement=HTMLAudioElement;
globalThis.Audio=function Audio(src){return new HTMLAudioElement(src)};globalThis.Audio.prototype=HTMLAudioElement.prototype;
const __mediaLive=new Set();
/* per-frame poll: native returns JSON {mid:[ct,dur,state,events]} ; state flags: 1=playing 2=ended ; events: 'm'=metadata 'e'=ended 'x'=error 'p'=playing */
function __audioPoll(){__aflush();let s;try{s=__H.audioPoll()}catch(e){return}if(!s||s==='{}')return;let o;try{o=JSON.parse(s)}catch(e){return}
  for(const k in o){if(k==='ended'){for(const id of o.ended){const n=__audioEnd.get(id);if(n){__audioEnd.delete(id);try{n.dispatchEvent(new Event('ended'));if(typeof n.onended==='function')n.onended(new Event('ended'))}catch(e){__reportError(e)}}}continue}
    const r=__media.get(+k);const el=r&&r.deref();if(!el)continue;const v=o[k];el._ct=v[0];if(v[1]>0)el._dur=v[1];const ev=v[3]||'';
    for(const c of ev){if(c==='m'){el.readyState=4;el.dispatchEvent(new Event('loadedmetadata'));el.dispatchEvent(new Event('loadeddata'));el.dispatchEvent(new Event('canplay'));el.dispatchEvent(new Event('canplaythrough'))}
      else if(c==='p'){if(el._playP){el._playP.res();el._playP=null}el.dispatchEvent(new Event('play'));el.dispatchEvent(new Event('playing'))}
      else if(c==='e'){el._ended=true;el._paused=true;el.dispatchEvent(new Event('pause'));el.dispatchEvent(new Event('ended'))}
      else if(c==='x'){if(el._playP){el._playP.rej(new DOMException('failed to load','NotSupportedError'));el._playP=null}el._paused=true;el._fireErr()}}
    el.dispatchEvent(new Event('timeupdate'))}}
