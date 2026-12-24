using UnityEditor;
using UnityEngine;

public class BaldcraftTextureImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Baldcraft/Resources/")) return;
        var t = (TextureImporter)assetImporter;
        t.filterMode = FilterMode.Point;
        t.mipmapEnabled = false;
        t.npotScale = TextureImporterNPOTScale.None;
        t.textureCompression = TextureImporterCompression.Uncompressed;
        t.alphaIsTransparency = true;
        t.isReadable = true;
    }
}
