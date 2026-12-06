using UnityEditor;
using UnityEngine;

namespace DontPass.EditorTools
{
    /// <summary>
    /// Import defaults for game art and audio. Applied only the first time an asset is imported,
    /// so manual changes made later in the Inspector are kept.
    /// </summary>
    public class DontPassAssetImport : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/") || !assetImporter.importSettingsMissing) return;

            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.maxTextureSize = 2048;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.spritePixelsPerUnit = 100f;
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Audio/") || !assetImporter.importSettingsMissing) return;

            var ai = (AudioImporter)assetImporter;
            var s = ai.defaultSampleSettings;
            bool isBgm = assetPath.Contains("/BGM/");
            s.loadType = isBgm ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = isBgm ? 0.6f : 0.8f;
            ai.defaultSampleSettings = s;
            ai.loadInBackground = isBgm;
        }
    }
}
