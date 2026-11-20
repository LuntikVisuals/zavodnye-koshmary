/* WW Unity platform: window.WWLan (native LAN bridge, same API as the Android app's @JavascriptInterface) and WebSocket. */
'use strict';
globalThis.WWLan={startHost:(n,m)=>__H.lanStartHost(String(n),m|0),stopHost:()=>__H.lanStopHost(),updateBeacon:j=>__H.lanUpdateBeacon(String(j)),localIp:()=>__H.lanLocalIp(),
  startDiscovery:()=>__H.lanStartDiscovery(),stopDiscovery:()=>__H.lanStopDiscovery(),discovered:()=>__H.lanDiscovered(),startPresence:j=>__H.lanStartPresence(String(j)),stopPresence:()=>__H.lanStopPresence(),
  presence:()=>__H.lanPresence(),sendUdp:(ip,j)=>__H.lanSendUdp(String(ip),String(j)),inbox:()=>__H.lanInbox()};
const __ws=new Map();
class WebSocket extends EventTarget{constructor(url,proto){super();url=String(url);if(!/^wss?:\/\//.test(url))throw new DOMException('bad url','SyntaxError');this.url=url;this.protocol='';this.extensions='';this.binaryType='blob';this.bufferedAmount=0;this.readyState=0;this.onopen=this.onmessage=this.onerror=this.onclose=null;this._id=__H.wsOpen(url);__ws.set(this._id,this)}
  send(d){if(this.readyState===0)throw new DOMException('not open','InvalidStateError');if(this.readyState!==1)return;__H.wsSend(this._id,String(d))}
  close(){if(this.readyState>=2)return;this.readyState=2;__H.wsClose(this._id)}
  _ev(e){const k=e[0];if(k==='o'){this.readyState=1;this._emit('open',new Event('open'))}else if(k==='m'){if(this.readyState!==1)return;const ev=new Event('message');ev.data=e.slice(1);ev.origin='';this._emit('message',ev)}else if(k==='e'){this._emit('error',new Event('error'))}else if(k==='c'){const b=e.indexOf('|');const code=+e.slice(1,b)||1005;this.readyState=3;__ws.delete(this._id);this._emit('close',new CloseEvent('close',{code,reason:e.slice(b+1),wasClean:code!==1006}))}}
  _emit(t,ev){try{this.dispatchEvent(ev);const h=this['on'+t];if(typeof h==='function')h.call(this,ev)}catch(x){__reportError(x)}}}
WebSocket.CONNECTING=0;WebSocket.OPEN=1;WebSocket.CLOSING=2;WebSocket.CLOSED=3;
function __wsPoll(){if(!__ws.size)return;let a;try{a=JSON.parse(__H.wsPoll())}catch(e){return}for(const [id,e] of a){const w=__ws.get(id);if(w)w._ev(e)}}
