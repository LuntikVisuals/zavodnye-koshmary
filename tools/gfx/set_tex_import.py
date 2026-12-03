#!/usr/bin/env python3
"""Set Unity TextureImporter platform overrides to match Assets/Editor/GfxImport.cs.
   Android: ASTC 8x8 skins (id__skinId), 512 cap on skin _n/_e, ASTC 4x4 for base/UI/floors/props.
   Standalone: DXT5 (RGBA32 uncompressed for slash). Skin sheets: no mips. Slash: clamp, no mip, max 512.
   Does not change GUIDs. Re-run after adding textures."""
from pathlib import Path
import re, sys

ROOT = Path(__file__).resolve().parents[2] / "Assets" / "Gfx"
# Unity TextureImporterFormat
ASTC_4x4, ASTC_8x8, DXT5, RGBA32 = 48, 51, 12, 4

PLAT_RE = re.compile(
    r"(  - serializedVersion: 4\n    buildTarget: )(Android|Standalone|DefaultTexturePlatform)\n"
    r"(?:    .*\n)*?    forceMaximumCompressionQuality_BC6H_BC7: 0\n"
)

def plat(target, maxsz, fmt, compressed, overridden=True):
    return (
        f"  - serializedVersion: 4\n"
        f"    buildTarget: {target}\n"
        f"    maxTextureSize: {maxsz}\n"
        f"    resizeAlgorithm: 0\n"
        f"    textureFormat: {fmt}\n"
        f"    textureCompression: {1 if compressed else 0}\n"
        f"    compressionQuality: 50\n"
        f"    crunchedCompression: 0\n"
        f"    allowsAlphaSplitting: 0\n"
        f"    overridden: {1 if overridden else 0}\n"
        f"    ignorePlatformSupport: 0\n"
        f"    androidETC2FallbackOverride: 0\n"
        f"    forceMaximumCompressionQuality_BC6H_BC7: 0\n"
    )

def set_field(text, key, val, under=None):
    # replace first occurrence of "  key: ..." at typical indent, optionally only inside a section
    return re.sub(rf"^({re.escape(key)}: ).*$", rf"\g<1>{val}", text, count=1, flags=re.M)

def classify(path: Path):
    rel = str(path.relative_to(ROOT)).replace("\\", "/")
    # path is *.png.meta — Path.stem would leave a trailing ".png"
    name = path.name
    n = name[:-len(".png.meta")] if name.endswith(".png.meta") else path.stem
    is_slash = n.startswith("slash_") or "/slash" in ("/" + rel)
    is_char = "/chars/" in ("/" + rel) or rel.startswith("Resources/gfx/chars/")
    # path is under Assets/Gfx/.../chars/
    is_char = "chars/" in rel
    is_prop = "props/" in rel
    is_fx = "/fx/" in rel or rel.startswith("Resources/gfx/fx/")
    is_skin = is_char and "__" in n
    is_n = n.endswith("_n")
    is_e = n.endswith("_e")
    return is_slash, is_char, is_prop, is_fx, is_skin, is_n, is_e, n

def patch(path: Path) -> bool:
    text = path.read_text()
    if "TextureImporter:" not in text:
        return False
    is_slash, is_char, is_prop, is_fx, is_skin, is_n, is_e, n = classify(path)
    orig = text

    if is_slash:
        mip, filt, wrap, alpha, maxsz = 0, 1, 1, 1, 512
        stand = plat("Standalone", 512, RGBA32, False)
        andr = plat("Android", 512, RGBA32, False)
        default_max = 512
        default_comp = 0
    elif is_skin:
        maxsz = 512 if (is_n or is_e) else 2048
        mip, filt, wrap = 0, 1, 1
        alpha = 1 if n.endswith("_c") else 0
        stand = plat("Standalone", maxsz, DXT5, True)
        andr = plat("Android", maxsz, ASTC_8x8, True)
        default_max, default_comp = maxsz, 1
    else:
        sheet = is_char or is_prop or is_fx
        mip = 0 if is_char else 1
        filt = 2 if mip else 1
        wrap = 1 if sheet else 0  # clamp sheets, repeat floors
        alpha = 0 if is_n else (1 if (is_char or is_prop or is_fx) and (n.endswith("_c") or is_fx) else 0)
        maxsz = 2048 if sheet else 1024
        stand = plat("Standalone", maxsz, DXT5, True)
        andr = plat("Android", maxsz, ASTC_4x4, True)
        default_max, default_comp = maxsz, 1

    # top-level importer fields (first hits)
    text = re.sub(r"(enableMipMap: )\d+", rf"\g<1>{mip}", text, count=1)
    text = re.sub(r"(    filterMode: )\d+", rf"\g<1>{filt}", text, count=1)
    text = re.sub(r"(    wrapU: )\d+", rf"\g<1>{wrap}", text, count=1)
    text = re.sub(r"(    wrapV: )\d+", rf"\g<1>{wrap}", text, count=1)
    text = re.sub(r"(    wrapW: )\d+", rf"\g<1>{wrap}", text, count=1)
    text = re.sub(r"(  alphaIsTransparency: )\d+", rf"\g<1>{alpha}", text, count=1)
    text = re.sub(r"(  maxTextureSize: )\d+", rf"\g<1>{maxsz}", text, count=1)
    text = re.sub(r"(  textureCompression: )\d+", rf"\g<1>{default_comp}", text, count=1)

    # replace Standalone + Android platform blocks; leave DefaultTexturePlatform but shrink its max
    def repl(m):
        tgt = m.group(2)
        if tgt == "Standalone":
            return stand
        if tgt == "Android":
            return andr
        # DefaultTexturePlatform: not overridden, but cap size so the editor doesn't keep 4096 raw sheets
        return plat("DefaultTexturePlatform", default_max, -1, default_comp == 1, overridden=False)

    new, nsub = PLAT_RE.subn(repl, text)
    if nsub < 2:
        print("WARN few platform blocks", path, nsub)
        return False
    if new != orig:
        path.write_text(new)
        return True
    return False

def main():
    metas = list(ROOT.rglob("*.png.meta"))
    changed = 0
    kinds = {"slash":0,"skin":0,"other":0}
    for p in metas:
        is_slash, is_char, is_prop, is_fx, is_skin, is_n, is_e, n = classify(p)
        if patch(p):
            changed += 1
        if is_slash: kinds["slash"] += 1
        elif is_skin: kinds["skin"] += 1
        else: kinds["other"] += 1
    print(f"patched {changed}/{len(metas)} metas  slash={kinds['slash']} skin={kinds['skin']} other={kinds['other']}")

if __name__ == "__main__":
    main()
