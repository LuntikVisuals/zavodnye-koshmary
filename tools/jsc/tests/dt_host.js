/* difftest host: deterministic stub __WWHost + deterministic Math/Date, identical in node and in the compiled C# */
(function(){
let vt=0; globalThis.__dt_vt=()=>vt; globalThis.__dt_adv=ms=>{vt+=ms};
let seed=12345; Math.random=function(){seed|=0;seed=seed+0x6D2B79F5|0;let t=Math.imul(seed^seed>>>15,1|seed);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296};
// deterministic transcendental functions (plain JS, so both engines compute bit-identical values)
const PI=3.141592653589793, TAU=6.283185307179586;
function red(x){if(!isFinite(x))return NaN;let k=Math.round(x/TAU);return x-k*TAU}
function sinp(x){/* x in [-pi,pi] */let s=1;if(x<0){x=-x;s=-1}if(x>PI/2)x=PI-x;const x2=x*x;return s*x*(1+x2*(-1/6+x2*(1/120+x2*(-1/5040+x2*(1/362880+x2*(-1/39916800+x2*(1/6227020800+x2*(-1/1307674368000))))))))}
Math.sin=x=>{x=+x;return sinp(red(x))}; Math.cos=x=>{x=+x;return sinp(red(x+PI/2))}; Math.tan=x=>Math.sin(x)/Math.cos(x);
function atanp(x){/* |x|<=1 */let r=0;if(x>0.4142135623730951){return PI/4+atanp((x-1)/(x+1))}if(x<-0.4142135623730951){return -PI/4+atanp((x+1)/(1-x))}const x2=x*x;let t=0;for(let k=25;k>=0;k--){t=1/(2*k+1)-x2*t}return x*t}
function atan(x){if(isNaN(x))return NaN;if(Math.abs(x)>1)return (x>0?PI/2:-PI/2)-atanp(1/x);return atanp(x)}
Math.atan2=(y,x)=>{y=+y;x=+x;if(isNaN(x)||isNaN(y))return NaN;if(x>0)return atan(y/x);if(x<0)return y>=0?atan(y/x)+PI:atan(y/x)-PI;return y>0?PI/2:y<0?-PI/2:0};
Math.exp=x=>{x=+x;if(!isFinite(x))return x>0?Infinity:x<0?0:NaN;let k=Math.round(x/0.6931471805599453);let r=x-k*0.6931471805599453;let t=1,s=1;for(let i=1;i<30;i++){t*=r/i;s+=t}return s*2**k};
function ln(x){if(x<=0)return x===0?-Infinity:NaN;if(!isFinite(x))return x;let k=0;while(x>2){x/=2;k++}while(x<1){x*=2;k--}const z=(x-1)/(x+1),z2=z*z;let s=0,t=z;for(let i=1;i<60;i+=2){s+=t/i;t*=z2}return 2*s+k*0.6931471805599453}
Math.log=x=>ln(+x);
Math.pow=(a,b)=>{a=+a;b=+b;if(b===0)return 1;if(isNaN(a)||isNaN(b))return NaN;if(Number.isInteger(b)&&Math.abs(b)<64){let r=1,p=a,n=Math.abs(b);while(n){if(n&1)r*=p;p*=p;n>>=1}return b<0?1/r:r}if(a<0)return NaN;if(a===0)return b>0?0:Infinity;return Math.exp(b*ln(a))};
Math.hypot=function(){let s=0;for(let i=0;i<arguments.length;i++){const v=+arguments[i];if(v===Infinity||v===-Infinity)return Infinity;s+=v*v}return Math.sqrt(s)};
const RD=Date; const EPOCH=1767225600000; /* 2026-01-01 */
class DD extends RD{constructor(...a){if(a.length===0)super(EPOCH+vt);else super(...a)}static now(){return EPOCH+Math.floor(vt)}}
DD.UTC=RD.UTC;DD.parse=RD.parse;globalThis.Date=DD;
let hash=0x811c9dc5|0,nexec=0;
function hs(s){for(let i=0;i<s.length;i++){hash=Math.imul(hash^s.charCodeAt(i),16777619)}}
globalThis.__dt_hash=()=>{const h=(hash>>>0).toString(16);hash=0x811c9dc5|0;return h+'/'+nexec};
const store={};
globalThis.__WWHost={
 log:(l,m)=>{__dt_log(['I','W','E'][l]+': '+m)}, now:()=>vt,
 exec:(buf,strs)=>{nexec++;if(globalThis.__dt_nohash)return;if(globalThis.__dt_verbose){let h2=0x811c9dc5|0;const u2=new Uint8Array(buf);for(let i=0;i<u2.length;i++)h2=Math.imul(h2^u2[i],16777619);__dt_log('X '+nexec+' '+u2.length+' '+(h2>>>0).toString(16)+' '+String(strs).slice(0,3000))}const u=new Uint8Array(buf);for(let i=0;i<u.length;i++)hash=Math.imul(hash^u[i],16777619);hs(String(strs))},
 measure:(font,text)=>{const m=/(\d*\.?\d+)px/.exec(font);const sz=m?+m[1]:10;let w=0;for(let i=0;i<text.length;i++){const c=text.charCodeAt(i);w+=c<128?(c===32?0.28:0.55):(c>=0xd800&&c<0xdc00?1.2:c>=0xdc00&&c<0xe000?0:0.62)}w*=sz;return [w,0.75*sz,0.2*sz,0,w,0.93*sz,0.24*sz,0].join(',')},
 getImageData:(id,x,y,w,h)=>new ArrayBuffer(w*h*4),putImageData:()=>{},toDataURL:()=>'data:image/png;base64,',
 showKeyboard:()=>{},hideKeyboard:()=>{},touchSupported:()=>true,vibrate:()=>{},clipboardSet:()=>{},clipboardGet:()=>'',
 storeLoad:()=>JSON.stringify(store),storeSet:(k,v)=>{store[k]=v},storeRemove:k=>{delete store[k]},
 randomBytes:n=>{let s='';for(let i=0;i<n;i++)s+=String.fromCharCode(Math.random()*256|0);return s},
 readFile:p=>__dt_read(String(p)), reload:()=>{},
 audio:s=>{hs('A'+s)},audioRate:()=>48000,audioTime:()=>vt/1000,audioBuffer:()=>{},decodeAudio:()=>'9999,1,1000,48000',mediaBytes:()=>{},audioPoll:()=>'{}',
 lanStartHost:()=>'{}',lanStopHost:()=>{},lanUpdateBeacon:()=>{},lanLocalIp:()=>'192.168.1.5',lanStartDiscovery:()=>{},lanStopDiscovery:()=>{},lanDiscovered:()=>'[]',
 lanStartPresence:()=>{},lanStopPresence:()=>{},lanPresence:()=>'[]',lanSendUdp:()=>true,lanInbox:()=>'[]',wsOpen:()=>1,wsSend:()=>{},wsClose:()=>{},wsPoll:()=>'[]'
};
})();
