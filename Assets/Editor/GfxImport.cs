// WW graphics: import settings for engine-render textures (Assets/Gfx).
// Android: ASTC 8x8 for skin sheets (id__skinId), ASTC 4x4 for base chars, props, floors and UI.
// Skin _n/_e are capped at 512 so the APK stays under ~250 MB; color stays full-res (visually equal at game zoom).
// Skin sheets have no mipmaps (on-screen size is roughly constant) and stay lazy at runtime (GfxChars skips __ at Preload).
// Slash overlays stay clamp, no mip, uncompressed, max 512 — do not treat them as tiling world textures.
using System.IO;
using UnityEditor;
using UnityEngine;
namespace WW.EditorTools
{
    public class GfxImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Gfx/")) return;
            var ti = (TextureImporter)assetImporter;
            string n = Path.GetFileNameWithoutExtension(assetPath);
            bool isSlash = n.StartsWith("slash_") || assetPath.Replace('\\', '/').Contains("/slash");
            bool isChar = assetPath.Replace('\\', '/').Contains("/chars/");
            bool isProp = assetPath.Replace('\\', '/').Contains("/props/");
            bool isFx = assetPath.Replace('\\', '/').Contains("/fx/");
            bool isSkin = isChar && n.IndexOf("__") >= 0;
            bool isNormal = n.EndsWith("_n");
            bool isEmis = n.EndsWith("_e");

            ti.textureType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            ti.sRGBTexture = !isNormal;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.anisoLevel = 0;

            if (isSlash)
            {
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.maxTextureSize = 512;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                Platform(ti, "Standalone", 512, TextureImporterFormat.RGBA32, false);
                Platform(ti, "Android", 512, TextureImporterFormat.RGBA32, false);
                return;
            }

            ti.alphaIsTransparency = !isNormal && (isChar || isProp || isFx) && (n.EndsWith("_c") || isFx);
            ti.wrapMode = (isChar || isProp || isFx) ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;

            if (isSkin)
            {
                // half-res normals/emission: enough at phone zoom, cuts skin APK weight by ~2/3 of those maps
                int max = (isNormal || isEmis) ? 512 : 2048;
                ti.mipmapEnabled = false;
                ti.filterMode = FilterMode.Bilinear;
                ti.maxTextureSize = max;
                ti.textureCompression = TextureImporterCompression.Compressed;
                Platform(ti, "Standalone", max, TextureImporterFormat.DXT5, true);
                Platform(ti, "Android", max, TextureImporterFormat.ASTC_8x8, true);
                return;
            }

            // base characters, props, floors, UI
            bool sheet = isChar || isProp || isFx;
            ti.mipmapEnabled = !isChar; // chars are constant on-screen size; floors need mips
            ti.filterMode = ti.mipmapEnabled ? FilterMode.Trilinear : FilterMode.Bilinear;
            int bmax = sheet ? 2048 : 1024;
            ti.maxTextureSize = bmax;
            ti.textureCompression = TextureImporterCompression.Compressed;
            Platform(ti, "Standalone", bmax, TextureImporterFormat.DXT5, true);
            Platform(ti, "Android", bmax, TextureImporterFormat.ASTC_4x4, true);
        }

        public static void ReimportAllGfx()
        {
            Debug.Log("WW_TEX fmt ASTC_4x4="+(int)TextureImporterFormat.ASTC_4x4
                +" ASTC_6x6="+(int)TextureImporterFormat.ASTC_6x6
                +" ASTC_8x8="+(int)TextureImporterFormat.ASTC_8x8
                +" DXT5="+(int)TextureImporterFormat.DXT5
                +" BC7="+(int)TextureImporterFormat.BC7
                +" RGBA32="+(int)TextureImporterFormat.RGBA32);
            var guids = AssetDatabase.FindAssets("t:Texture", new[] { "Assets/Gfx" });
            Debug.Log("WW_TEX reimport " + guids.Length);
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                if ((i + 1) % 100 == 0) Debug.Log("WW_TEX reimport " + (i + 1) + "/" + guids.Length);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("WW_TEX reimport done " + guids.Length);
        }

        static void Platform(TextureImporter ti, string name, int max, TextureImporterFormat fmt, bool compressed)
        {
            var s = ti.GetPlatformTextureSettings(name);
            s.overridden = true;
            s.maxTextureSize = max;
            s.format = fmt;
            s.textureCompression = compressed ? TextureImporterCompression.Compressed : TextureImporterCompression.Uncompressed;
            s.compressionQuality = 50;
            s.crunchedCompression = false;
            ti.SetPlatformTextureSettings(s);
        }
    }
}
