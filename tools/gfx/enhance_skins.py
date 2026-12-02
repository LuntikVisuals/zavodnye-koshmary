#!/usr/bin/env python3
"""Enhance baked skin sheets (id__skinId) like the 37 bases, write Unity metas.
usage: enhance_skins.py [count] [--jobs N]
Resumable: skips ids that already have Assets/Gfx/Resources/gfx/chars/<id>_c.png
"""
import os, sys, json, uuid, shutil, subprocess, time
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor, as_completed

R = Path(__file__).resolve().parents[2]
RAW = R / 'art/chars/raw'
OUT = R / 'Assets/Gfx/Resources/gfx/chars'
META_DIR = RAW
ENH = R / 'art/tools/enhance_chars.py'
CHAR_META = OUT  # templates live next to existing base sheets

def load_ids():
    meta = json.loads((RAW / 'frames.json').read_text())
    ids = []
    for cid in meta:
        if '__' not in cid:
            continue
        folder = RAW / cid
        if not folder.is_dir():
            continue
        if not any(folder.glob('*.png')):
            continue
        ids.append(cid)
    return ids

def pending(ids):
    return [i for i in ids if not (OUT / f'{i}_c.png').exists()]

def write_metas(cid):
    """Copy importer settings from the catdog base sheets, new GUIDs."""
    mapping = {
        f'{cid}.json': 'catdog.json.meta',
        f'{cid}_c.png': 'catdog_c.png.meta',
        f'{cid}_n.png': 'catdog_n.png.meta',
        f'{cid}_e.png': 'catdog_e.png.meta',
    }
    for name, tmpl in mapping.items():
        src_asset = OUT / name
        if not src_asset.exists():
            continue
        dest = OUT / (name + '.meta')
        if dest.exists():
            continue
        text = (OUT / tmpl).read_text()
        old = None
        lines = []
        for line in text.splitlines(True):
            if line.startswith('guid:'):
                line = 'guid: ' + uuid.uuid4().hex + ('\n' if line.endswith('\n') else '')
            lines.append(line)
        dest.write_text(''.join(lines))

def enhance_one(cid):
    t0 = time.time()
    r = subprocess.run(
        [sys.executable, str(ENH), cid],
        cwd=str(R),
        stdout=subprocess.PIPE,
        stderr=subprocess.STDOUT,
        text=True,
    )
    write_metas(cid)
    ok = r.returncode == 0 and (OUT / f'{cid}_c.png').exists()
    return cid, ok, time.time() - t0, (r.stdout or '').strip()[-200:]

def main():
    jobs = 5
    count = None
    argv = sys.argv[1:]
    i = 0
    while i < len(argv):
        if argv[i] in ('--jobs', '-j') and i + 1 < len(argv):
            jobs = int(argv[i + 1]); i += 2
            continue
        if count is None and argv[i].isdigit():
            count = int(argv[i])
        i += 1
    all_ids = load_ids()
    todo = pending(all_ids)
    limit = count if count is not None else len(todo)
    batch = todo[:limit]
    print(f'skins {len(all_ids)} done {len(all_ids)-len(todo)} todo {len(todo)} this {len(batch)} jobs {jobs}', flush=True)
    ok_n = fail_n = 0
    with ThreadPoolExecutor(max_workers=jobs) as ex:
        futs = [ex.submit(enhance_one, cid) for cid in batch]
        for fut in as_completed(futs):
            cid, ok, dt, tail = fut.result()
            if ok:
                ok_n += 1
                print(f'OK  {cid}  {dt:.1f}s', flush=True)
            else:
                fail_n += 1
                print(f'FAIL {cid}  {dt:.1f}s  {tail}', flush=True)
    print(f'done ok={ok_n} fail={fail_n} remaining={len(pending(all_ids))}', flush=True)
    return 0 if fail_n == 0 else 1

if __name__ == '__main__':
    sys.exit(main())
