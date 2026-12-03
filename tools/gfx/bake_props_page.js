/* Called on the original game page (plus patch 5.1 castle scripts) to bake prop sprites. */
window.__bakeProps = function (SC) {
  const out = {};
  const places = [];
  let seed = 7;
  const rnd0 = Math.random;
  const rseed = (s) => { seed = s || 7; return () => { seed = (seed * 16807) % 2147483647; return (seed - 1) / 2147483646; }; };
  const hook = (c) => {
    const fill0 = c.fill.bind(c), fr0 = c.fillRect.bind(c);
    const skip = () => {
      const f = String(c.fillStyle);
      return f === 'rgba(0, 0, 0, 0.4)' || f === 'rgba(0, 0, 0, 0.45)' || f === 'rgba(0, 0, 0, 0.3)' || f === 'rgba(0, 0, 0, 0.35)' || f === 'rgba(0, 0, 0, 0.55)' || f === 'rgba(8, 6, 4, 0.55)' || f === 'rgba(20, 14, 10, 0.55)';
    };
    c.fill = (...a) => { if (skip()) return; return fill0(...a); };
    c.fillRect = (...a) => { if (skip()) return; return fr0(...a); };
  };
  const shot = (name, W, H, fn, sd, sc) => {
    sc = sc || SC;
    const cv = document.createElement('canvas'); cv.width = Math.max(1, Math.round(W * sc)); cv.height = Math.max(1, Math.round(H * sc));
    const c = cv.getContext('2d'); hook(c);
    Math.random = rseed(sd || 7);
    c.setTransform(sc, 0, 0, sc, 0, 0);
    try { fn(c); } catch (e) { out[name] = 'ERR ' + e.message; Math.random = rnd0; return; }
    Math.random = rnd0;
    out[name] = { w: W, h: H, png: cv.toDataURL('image/png'), sc: sc };
  };
  const crop = (name, bx, by, bw, bh, fn, sd, sc, map, placesMore) => {
    sc = sc || 6;
    bx = Math.floor(bx); by = Math.floor(by); bw = Math.ceil(bw); bh = Math.ceil(bh);
    const cv = document.createElement('canvas'); cv.width = Math.max(1, Math.round(bw * sc)); cv.height = Math.max(1, Math.round(bh * sc));
    const c = cv.getContext('2d'); hook(c);
    Math.random = rseed(sd || 7);
    c.setTransform(sc, 0, 0, sc, -bx * sc, -by * sc);
    try { fn(c); } catch (e) { out[name] = 'ERR ' + e.message; Math.random = rnd0; return; }
    Math.random = rnd0;
    out[name] = { w: bw, h: bh, x: bx, y: by, png: cv.toDataURL('image/png'), sc: sc, map: map || '' };
    if (map) places.push({ name: name, map: map, x: bx, y: by, w: bw, h: bh });
    if (placesMore) placesMore.forEach((p) => places.push(p));
  };

  /* ---- v4.0.1 drawObj 13–42 (SHIP/BED are overlays) ---- */
  const tile = (name, typ, sd, pad) => {
    pad = pad || 8;
    const W = TS + pad * 2, H = TS + pad * 2;
    shot(name, W, H, (c) => { c.translate(-pad, -pad); drawObj(c, typ, 1, 1, rseed(sd)); }, sd);
  };
  tile('car', O.CAR, 20, 8);
  tile('booth', O.BOOTH, 21, 8);
  tile('stand', O.STAND, 22, 8);
  tile('tree', O.TREE, 23, 16);
  tile('water', O.WATER, 24, 8);
  tile('ramen', O.RAMEN, 25, 8);
  tile('post', O.POST, 26, 8);
  tile('sakura', O.SAKURA, 27, 16);
  tile('lantern', O.LANTERN, 28, 16);
  tile('hay', O.HAY, 29, 8);
  tile('fence', O.FENCE, 30, 8);
  tile('fire', O.FIRE, 31, 8);
  tile('rubble', O.RUBBLE, 32, 8);
  tile('banner', O.BANNER, 33, 16);
  tile('swords', O.SWORDS, 34, 8);
  tile('barrel', O.BARREL, 35, 8);
  tile('stool', O.STOOL, 36, 8);
  tile('shelf', O.SHELF, 37, 8);
  tile('firepl', O.FIREPL, 38, 8);
  tile('sofa', O.SOFA, 39, 8);
  tile('piano', O.PIANO, 40, 8);
  tile('bath', O.BATH, 41, 8);
  tile('dolls', O.DOLLS, 42, 8);
  tile('cover', O.COVER, 43, 8);
  tile('bench', O.BENCH, 44, 8);
  tile('lockd', O.LOCKD, 45, 8);
  tile('stove', O.STOVE, 46, 8);
  tile('clock', O.CLOCK, 47, 8);

  /* winslow beds (O.BED is empty in drawObj; whBed draws a 2-tile bed) */
  shot('bed_h', 72, 40, (c) => { c.translate(-4, -4); whBed(c, 0, 0, true); }, 50);
  shot('bed_v', 40, 72, (c) => { c.translate(-4, -4); whBed(c, 0, 0, false); }, 51);

  const ensureMap = (id) => {
    if (typeof loadMap === 'function') loadMap(id);
    else { MAPDEF = MAPS[id]; CUR_MAP = id; setMapGlobals(MAPDEF); if (typeof buildMap === 'function') buildMap(); }
  };

  /* ---- park overlays: decoratePark + decorateParkTop ---- */
  ensureMap('park');
  const T = TS;
  crop('ferris', 180, 8, 280, 280, (c) => decoratePark(c, rseed(60)), 60, 6, 'park');
  crop('park_sign', 21 * T - 4, 10 * T + 14, 6 * T + 8, 22, (c) => decoratePark(c, rseed(61)), 61, 8, 'park');
  crop('gallery', 34 * T - 8, 30 * T + 2, Math.ceil(5 * 2.2 * T) + 16, 28, (c) => decoratePark(c, rseed(62)), 62, 8, 'park');
  crop('rink_rail', 46 * T - 6, 1 * T - 6, 16 * T + 12, 9 * T + 12, (c) => decoratePark(c, rseed(63)), 63, 6, 'park');
  crop('park_pipes', 1 * T - 8, 30 * T - 4, 13 * T, 9 * T + 8, (c) => decoratePark(c, rseed(64)), 64, 6, 'park');
  crop('park_001', 38 * T - 8, 16 * T - 20, 48, 64, (c) => decoratePark(c, rseed(67)), 67, 8, 'park');
  crop('carousel', 32 * T - 96, 20 * T - 96, 192, 200, (c) => decorateParkTop(c, rseed(65)), 65, 6, 'park');
  GATE_DEF.forEach((g, i) => {
    const [x, y] = g.tiles[0];
    const px = x * T + (g.side < 0 ? T + 14 : -14), py = y * T - 26;
    const bx = Math.floor(px - 48), by = Math.floor(py - 10), bw = 96, bh = 20;
    crop(i === 0 ? 'park_gate_w' : 'park_gate_e', bx, by, bw, bh, (c) => decorateParkTop(c, rseed(66)), 66, 8, 'park');
  });

  /* ---- anime longship (O.SHIP is empty in drawObj; anDecor draws it) ---- */
  ensureMap('anime');
  crop('longship', 49 * T - 40, 2 * T - 24, 8 * T + 80, 2 * T + 48, (c) => anDecor(c), 70, 6, 'anime');

  /* ---- castle 5.1 unique art (c51Props + stall wall tiles) ---- */
  const castleOk = typeof c51Props === 'function' && MAPS.castle && MAPS.castle.castle;
  if (castleOk) {
    ensureMap('castle');
    const m = MAPDEF.MOAT;
    crop('moat', m.x0 * T - 8, m.y0 * T - 44, (m.x1 - m.x0 + 1) * T + 16, (m.y1 - m.y0 + 1) * T + 58, (c) => c51Props(c, rseed(80)), 80, 6, 'castle');
    crop('winch', 35 * T - 4, 31 * T - 4, 40, 40, (c) => c51Props(c, rseed(81)), 81, 8, 'castle');
    crop('throne', 31 * T - 18, 24 * T - 20, 2 * T + 36, T + 24, (c) => c51Props(c, rseed(82)), 82, 8, 'castle');
    const pOffX = -12, pOffY = -12, pW = 2 * T + 24, pH = 2 * T + 28;
    crop('pillar', 23 * T + pOffX, 16 * T + pOffY, pW, pH, (c) => c51Props(c, rseed(83)), 83, 8, 'castle',
      [[23, 16], [39, 16], [23, 21], [39, 21]].slice(1).map(([tx, ty]) => ({ name: 'pillar', map: 'castle', x: tx * T + pOffX, y: ty * T + pOffY, w: pW, h: pH })));
    crop('well', 60 * T - 40, 18 * T - 40, 80, 80, (c) => c51Props(c, rseed(84)), 84, 8, 'castle');
    crop('princess_bed', 2 * T - 6, 2 * T - 6, 2 * T + 12, 2 * T + 12, (c) => c51Props(c, rseed(85)), 85, 8, 'castle');
    crop('spiral_stair', 15 * T - 34, 6 * T - 34, 68, 68, (c) => c51Props(c, rseed(86)), 86, 8, 'castle');
    crop('armor', 51 * T - 4, 5 * T - 4, 2 * T + 8, 2 * T + 8, (c) => c51Props(c, rseed(87)), 87, 8, 'castle');
    crop('castle_hay', 48 * T - 8, 33 * T - 8, 48, 48, (c) => c51Props(c, rseed(88)), 88, 8, 'castle',
      [[61, 34], [57, 31]].map(([tx, ty]) => ({ name: 'castle_hay', map: 'castle', x: tx * T - 8, y: ty * T - 8, w: 48, h: 48 })));
    /* stall wall tiles: full 32×32, not a 15px face */
    crop('stall_h', 51 * T, 35 * T, T, T, (c) => drawWallTile(c, 51, 35, rseed(89)), 89, 12, '');
    crop('stall_v', 50 * T, 30 * T, T, T, (c) => drawWallTile(c, 50, 30, rseed(90)), 90, 12, '');
  } else {
    out._castle = 'ERR no c51Props / MAPS.castle';
  }

  /* winslow bed placements from EXTRA.BED (pairs of tiles) */
  if (MAPS.winslow && MAPS.winslow.EXTRA && MAPS.winslow.EXTRA.BED) {
    const B = MAPS.winslow.EXTRA.BED;
    for (let i = 0; i < B.length; i += 2) {
      const horiz = B[i + 1][1] === B[i][1];
      places.push({ name: horiz ? 'bed_h' : 'bed_v', map: 'winslow', x: B[i][0] * T - 4, y: B[i][1] * T - 4, w: horiz ? 72 : 40, h: horiz ? 40 : 72 });
    }
  }

  out._places = places;
  out._ok = Object.keys(out).filter((k) => k[0] !== '_' && typeof out[k] === 'object' && out[k].png).length;
  out._errs = Object.keys(out).filter((k) => typeof out[k] === 'string' && out[k].indexOf('ERR') === 0).map((k) => k + ': ' + out[k]);
  if (!castleOk) out._errs.push('castle missing');
  return out;
};
