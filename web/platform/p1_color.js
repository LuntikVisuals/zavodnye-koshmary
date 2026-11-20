/* WW Unity platform: CSS color parsing (shared by canvas + CSS engine). */
'use strict';
const __NAMED={aliceblue:'f0f8ff',antiquewhite:'faebd7',aqua:'00ffff',aquamarine:'7fffd4',azure:'f0ffff',beige:'f5f5dc',bisque:'ffe4c4',black:'000000',blanchedalmond:'ffebcd',blue:'0000ff',blueviolet:'8a2be2',brown:'a52a2a',burlywood:'deb887',cadetblue:'5f9ea0',chartreuse:'7fff00',chocolate:'d2691e',coral:'ff7f50',cornflowerblue:'6495ed',cornsilk:'fff8dc',crimson:'dc143c',cyan:'00ffff',darkblue:'00008b',darkcyan:'008b8b',darkgoldenrod:'b8860b',darkgray:'a9a9a9',darkgreen:'006400',darkgrey:'a9a9a9',darkkhaki:'bdb76b',darkmagenta:'8b008b',darkolivegreen:'556b2f',darkorange:'ff8c00',darkorchid:'9932cc',darkred:'8b0000',darksalmon:'e9967a',darkseagreen:'8fbc8f',darkslateblue:'483d8b',darkslategray:'2f4f4f',darkslategrey:'2f4f4f',darkturquoise:'00ced1',darkviolet:'9400d3',deeppink:'ff1493',deepskyblue:'00bfff',dimgray:'696969',dimgrey:'696969',dodgerblue:'1e90ff',firebrick:'b22222',floralwhite:'fffaf0',forestgreen:'228b22',fuchsia:'ff00ff',gainsboro:'dcdcdc',ghostwhite:'f8f8ff',gold:'ffd700',goldenrod:'daa520',gray:'808080',green:'008000',greenyellow:'adff2f',grey:'808080',honeydew:'f0fff0',hotpink:'ff69b4',indianred:'cd5c5c',indigo:'4b0082',ivory:'fffff0',khaki:'f0e68c',lavender:'e6e6fa',lavenderblush:'fff0f5',lawngreen:'7cfc00',lemonchiffon:'fffacd',lightblue:'add8e6',lightcoral:'f08080',lightcyan:'e0ffff',lightgoldenrodyellow:'fafad2',lightgray:'d3d3d3',lightgreen:'90ee90',lightgrey:'d3d3d3',lightpink:'ffb6c1',lightsalmon:'ffa07a',lightseagreen:'20b2aa',lightskyblue:'87cefa',lightslategray:'778899',lightslategrey:'778899',lightsteelblue:'b0c4de',lightyellow:'ffffe0',lime:'00ff00',limegreen:'32cd32',linen:'faf0e6',magenta:'ff00ff',maroon:'800000',mediumaquamarine:'66cdaa',mediumblue:'0000cd',mediumorchid:'ba55d3',mediumpurple:'9370db',mediumseagreen:'3cb371',mediumslateblue:'7b68ee',mediumspringgreen:'00fa9a',mediumturquoise:'48d1cc',mediumvioletred:'c71585',midnightblue:'191970',mintcream:'f5fffa',mistyrose:'ffe4e1',moccasin:'ffe4b5',navajowhite:'ffdead',navy:'000080',oldlace:'fdf5e6',olive:'808000',olivedrab:'6b8e23',orange:'ffa500',orangered:'ff4500',orchid:'da70d6',palegoldenrod:'eee8aa',palegreen:'98fb98',paleturquoise:'afeeee',palevioletred:'db7093',papayawhip:'ffefd5',peachpuff:'ffdab9',peru:'cd853f',pink:'ffc0cb',plum:'dda0dd',powderblue:'b0e0e6',purple:'800080',rebeccapurple:'663399',red:'ff0000',rosybrown:'bc8f8f',royalblue:'4169e1',saddlebrown:'8b4513',salmon:'fa8072',sandybrown:'f4a460',seagreen:'2e8b57',seashell:'fff5ee',sienna:'a0522d',silver:'c0c0c0',skyblue:'87ceeb',slateblue:'6a5acd',slategray:'708090',slategrey:'708090',snow:'fffafa',springgreen:'00ff7f',steelblue:'4682b4',tan:'d2b48c',teal:'008080',thistle:'d8bfd8',tomato:'ff6347',turquoise:'40e0d0',violet:'ee82ee',wheat:'f5deb3',white:'ffffff',whitesmoke:'f5f5f5',yellow:'ffff00',yellowgreen:'9acd32'};
const __colCache=new Map();
function __hue2rgb(p,q,t){if(t<0)t+=1;if(t>1)t-=1;if(t<1/6)return p+(q-p)*6*t;if(t<1/2)return q;if(t<2/3)return p+(q-p)*(2/3-t)*6;return p}
function __num(s,pctScale){s=s.trim();if(s.endsWith('%'))return parseFloat(s)*pctScale/100;return parseFloat(s)}
/* returns [r,g,b,a] with r,g,b in 0..255 (float) and a in 0..1, or null if invalid */
function __parseColor(str){
  if(typeof str!=='string'){if(str==null)return null;str=String(str)}
  let c=__colCache.get(str);if(c!==undefined)return c;
  c=__parseColor0(str.trim().toLowerCase());
  if(__colCache.size>4000)__colCache.clear();
  __colCache.set(str,c);return c;
}
function __parseColor0(s){
  if(!s)return null;
  if(s[0]==='#'){
    const h=s.slice(1);if(!/^[0-9a-f]+$/.test(h))return null;
    if(h.length===3||h.length===4){const r=parseInt(h[0]+h[0],16),g=parseInt(h[1]+h[1],16),b=parseInt(h[2]+h[2],16),a=h.length===4?parseInt(h[3]+h[3],16)/255:1;return[r,g,b,a]}
    if(h.length===6||h.length===8){const r=parseInt(h.slice(0,2),16),g=parseInt(h.slice(2,4),16),b=parseInt(h.slice(4,6),16),a=h.length===8?parseInt(h.slice(6,8),16)/255:1;return[r,g,b,a]}
    return null;
  }
  if(s==='transparent')return[0,0,0,0];
  if(__NAMED[s]){const h=__NAMED[s];return[parseInt(h.slice(0,2),16),parseInt(h.slice(2,4),16),parseInt(h.slice(4,6),16),1]}
  const m=/^(rgba?|hsla?)\((.*)\)$/.exec(s);if(!m)return null;
  let body=m[2].trim(),parts;
  if(body.indexOf(',')>=0)parts=body.split(',').map(x=>x.trim());
  else{const sl=body.split('/');parts=sl[0].trim().split(/\s+/);if(sl[1]!==undefined)parts.push(sl[1].trim())}
  if(parts.length<3||parts.length>4)return null;
  let a=1;if(parts.length===4){a=__num(parts[3],1);if(isNaN(a))return null;a=a<0?0:a>1?1:a}
  if(m[1][0]==='r'){
    const v=parts.slice(0,3).map(p=>__num(p,255));if(v.some(isNaN))return null;
    return[Math.max(0,Math.min(255,Math.round(v[0]))),Math.max(0,Math.min(255,Math.round(v[1]))),Math.max(0,Math.min(255,Math.round(v[2]))),a];
  }
  let hh=parseFloat(parts[0]);if(parts[0].endsWith('turn'))hh*=360;else if(parts[0].endsWith('rad'))hh*=180/Math.PI;
  const ss=parseFloat(parts[1])/100,ll=parseFloat(parts[2])/100;if([hh,ss,ll].some(isNaN))return null;
  const H=(((hh%360)+360)%360)/360,S=Math.max(0,Math.min(1,ss)),L=Math.max(0,Math.min(1,ll));
  let r,g,b;if(S===0){r=g=b=L}else{const q=L<.5?L*(1+S):L+S-L*S,p=2*L-q;r=__hue2rgb(p,q,H+1/3);g=__hue2rgb(p,q,H);b=__hue2rgb(p,q,H-1/3)}
  return[Math.round(r*255),Math.round(g*255),Math.round(b*255),a];
}
function __colorToString(c){if(!c)return'#000000';if(c[3]>=1){return'#'+[c[0],c[1],c[2]].map(v=>Math.round(v).toString(16).padStart(2,'0')).join('')}return'rgba('+Math.round(c[0])+', '+Math.round(c[1])+', '+Math.round(c[2])+', '+(+c[3].toFixed(3))+')'}
