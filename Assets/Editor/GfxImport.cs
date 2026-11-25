// WW graphics: import settings for engine-render textures (Assets/Gfx). *_n = normal map, *_e = emission, sheets keep full size.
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
            string n = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            bool sheet = assetPath.Contains("/chars/") || assetPath.Contains("/props/") || assetPath.Contains("/fx/");
            ti.textureType = n.EndsWith("_n") ? TextureImporterType.NormalMap : TextureImporterType.Default;
            ti.sRGBTexture = !n.EndsWith("_n");
            ti.alphaIsTransparency = sheet && n.EndsWith("_c");
            ti.mipmapEnabled = true; ti.wrapMode = sheet ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            ti.filterMode = FilterMode.Trilinear; ti.anisoLevel = sheet ? 0 : 2;
            ti.maxTextureSize = sheet ? 4096 : 1024; ti.textureCompression = TextureImporterCompression.Compressed;
            ti.npotScale = TextureImporterNPOTScale.None;
        }
    }
}
