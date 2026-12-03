#!/usr/bin/env python3
"""Bakes prop sprites from the ORIGINAL canvas drawings:
  - v4.0.1 drawObj / drawLocker / drawDoor / drawGen / drawGate (types 1–11 plus doors/gen/gate)
  - v4.0.1 drawObj ids 13–42 (park CAR/BOOTH/STAND/TREE, anime 17–30, winslow 31–42)
  - v4.0.1 decoratePark / decorateParkTop (ferris, carousel, rails, signs, pipes, gates)
  - v4.0.1 anDecor longship and whBed
  - patch 5.1 c51Props + stall wall tiles (throne, pillars, armor, princess bed, moat, drawbridge, well, winch, hay, spiral stair)
without the hard drop shadows (the engine adds soft ones).
Output: art/props/raw/<name>.png, art/props/raw/props.json, Assets/Gfx/Resources/gfx/props/overlays.json.
No invented art — every sprite is a crop or window of the original drawing functions."""
import os, json, base64
from playwright.sync_api import sync_playwright
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = R + '/art/props/raw'
os.makedirs(OUT, exist_ok=True)
SC = 12
ORIG = 'file:///workspace/ww-unity/web/orig/game.html'
CASTLE = R + '/tools/web/zz_p51_castle.js'
CASTLEART = R + '/tools/web/zz_p51_castleart.js'
PAGEJS = os.path.dirname(os.path.abspath(__file__)) + '/bake_props_page.js'
OVERLAYS = R + '/Assets/Gfx/Resources/gfx/props/overlays.json'

def main():
    with sync_playwright() as p:
        br = p.chromium.launch(
            executable_path='/usr/bin/google-chrome',
            args=['--allow-file-access-from-files', '--disable-web-security', '--no-sandbox', '--disable-gpu'])
        pg = br.new_page(viewport={'width': 400, 'height': 400})
        pg.goto(ORIG, wait_until='domcontentloaded', timeout=120000)
        pg.wait_for_function('typeof drawObj==="function" && typeof MAPS==="object" && MAPS.pizza', timeout=60000)
        # Patch 5.1 castle map + overlay art (not in the v4.0.1 bundle).
        for path in (CASTLE, CASTLEART, PAGEJS):
            pg.add_script_tag(path=path)
        pg.wait_for_function('typeof window.__bakeProps==="function"', timeout=15000)
        raw = pg.evaluate('sc => window.__bakeProps(sc)', SC)
        br.close()

    places = raw.pop('_places', []) if isinstance(raw, dict) else []
    errs = raw.pop('_errs', []) if isinstance(raw, dict) else []
    okc = raw.pop('_ok', 0) if isinstance(raw, dict) else 0
    castle = raw.pop('_castle', None) if isinstance(raw, dict) else None
    if castle:
        print(castle)
    meta = {}
    failed = []
    for k, v in raw.items():
        if k.startswith('_'):
            continue
        if not isinstance(v, dict) or 'png' not in v:
            failed.append(f'{k}: {v}')
            print('FAIL', k, v)
            continue
        png = base64.b64decode(v['png'].split(',', 1)[1])
        open(f'{OUT}/{k}.png', 'wb').write(png)
        rec = {kk: v[kk] for kk in ('w', 'h', 'x', 'y', 'sc', 'map') if kk in v}
        meta[k] = rec
        print(k, rec.get('w'), rec.get('h'), len(png), rec.get('map', ''))
    prev = {}
    if os.path.exists(OUT + '/props.json'):
        prev = json.load(open(OUT + '/props.json'))
    prev.update(meta)
    json.dump(prev, open(OUT + '/props.json', 'w'), indent=2)
    meta = prev
    os.makedirs(os.path.dirname(OVERLAYS), exist_ok=True)
    json.dump({"places": places}, open(OVERLAYS, 'w'), indent=2)
    print('baked', len(meta), 'props, places', len(places), 'ok', okc)
    if errs:
        print('errs', errs)
    if failed:
        raise SystemExit('bake failed: ' + '; '.join(failed[:8]))
    need = ['car', 'booth', 'stand', 'tree', 'water', 'ramen', 'sakura', 'longship',
            'shelf', 'sofa', 'piano', 'bed_v', 'ferris', 'carousel', 'rink_rail',
            'park_sign', 'park_001', 'park_gate_w', 'throne', 'pillar', 'armor',
            'princess_bed', 'moat', 'well', 'castle_hay', 'stall_h', 'stall_v']
    missing = [n for n in need if n not in meta]
    if missing:
        raise SystemExit('missing required props: ' + ', '.join(missing))

if __name__ == '__main__':
    main()
