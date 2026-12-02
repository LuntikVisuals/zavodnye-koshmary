# Art sources and licences (engine render)

No brand assets, no third-party characters, no copyrighted material.

| What | Source | Licence |
|---|---|---|
| Floor / wall / metal surface textures (`Assets/Gfx/Resources/gfx/tex/*`) | ambientCG (ambientcg.com): Bricks097, Carpet008, Carpet012, Carpet016, Concrete042A, Concrete044A, Fabric030, Metal032, PaintedMetal009, PaintedPlaster010, PaintedPlaster017, Rust009, Tiles074, Tiles107, Wood051, WoodFloor041, WoodFloor043 — resized, tinted to the game palette, normal maps converted by `art/tools/prep_tex.py` | CC0 1.0 (public domain) |
| Character sheets (`gfx/chars/*`) | Baked from the game's own drawing code (`drawSurvTop` / `drawKillTop` / `drawNewKillTop`, WW 4.0.1, and `k51DrawTop` for the Knight in patch 5.1) by `tools/gfx/bake_chars.py`, detail/normal/emission added by `art/tools/enhance_chars.py`. Skin sheets use the game's own `skinnedCh` palettes. | Own work (Windup Wonderland) |
| Prop sprites (`gfx/props/*`) | Baked from the game's own `drawObj` / `drawLocker` / `drawDoor` / `drawGen` / gate / grate / speaker code by `tools/gfx/bake_props.py`, material detail by `art/tools/enhance_props.py`; generator lamp procedural | Own work |
| Blood, dust, light falloff, shadows | Procedural at runtime (`GfxFx.cs`, `GfxLight.cs`) | Own work |
| Shaders `WW/Lit2D`, `WW/Light`, `WW/TexLight` | Written for this project | Own work |

The ambientCG downloads themselves are kept out of git (`art/src/`, ignored).
