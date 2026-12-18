using UnityEditor;
using UnityEngine;

namespace UnwrittenMemories.EditorTools
{
    /// Import settings for everything under Assets/Art and Assets/Audio, decided from file names and folders.
    public class ImportRules : AssetPostprocessor
    {
        public override uint GetVersion() => 7;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var t = (TextureImporter)assetImporter; if (assetPath.EndsWith(".hdr"))
            { t.textureShape = TextureImporterShape.TextureCube; t.maxTextureSize = 2048; t.textureCompression = TextureImporterCompression.CompressedHQ; return; }
            t.anisoLevel = 8; t.mipmapEnabled = true; t.streamingMipmaps = true; t.maxTextureSize = 2048;
            string n = System.IO.Path.GetFileNameWithoutExtension(assetPath).ToLowerInvariant();
            bool normal = n.EndsWith("_normal"), mask = n.EndsWith("_mask") || n.EndsWith("_rough");
            if (normal) t.textureType = TextureImporterType.NormalMap;
            else { t.textureType = TextureImporterType.Default; t.sRGBTexture = !mask; }
            t.alphaIsTransparency = !normal && !mask && assetPath.EndsWith(".png");
            bool foliage = n.Contains("_cards") || n.Contains("_billboard") || n.StartsWith("fern") || n.StartsWith("grass") || n.StartsWith("shrub") || n.StartsWith("nettle") || n.StartsWith("weed");
            if (foliage && n.EndsWith("_basecolor")) { t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .5f; }
            if (n.Contains("decal")) { t.wrapMode = TextureWrapMode.Clamp; t.maxTextureSize = 1024; }
            t.textureCompression = TextureImporterCompression.CompressedHQ;
        }

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var m = (ModelImporter)assetImporter;
            m.importCameras = m.importLights = m.importAnimation = false; m.animationType = ModelImporterAnimationType.None;
            m.isReadable = true; m.meshCompression = ModelImporterMeshCompression.Low; m.generateSecondaryUV = false;
            m.importTangents = ModelImporterTangents.CalculateMikk; m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            bool foliage = assetPath.Contains("/Conifers/"); if (assetPath.Contains("/Kit/")) m.importNormals = ModelImporterNormals.Import;
            m.generateMeshLods = !foliage;
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Audio/")) return;
            var a = (AudioImporter)assetImporter; var s = a.defaultSampleSettings; long size = new System.IO.FileInfo(assetPath).Length;
            string n = System.IO.Path.GetFileName(assetPath).ToLowerInvariant();
            bool music = assetPath.Contains("/Music/"), prepared = !assetPath.Contains("/Legacy/"), bed = n.StartsWith("bed_") || n.Contains("_loop");
            // lake_lap_loop is a stereo take played as a positioned Steam Audio source: keep it mono like the other world sounds
            bool spatialStereo = n == "lake_lap_loop.ogg";
            a.forceToMono = !music && (!prepared || spatialStereo); a.loadInBackground = music;      // prepared clips already have the channels and level they need
            s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .75f;
            s.loadType = music ? AudioClipLoadType.Streaming : bed || size > 900000 ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            if (assetPath.Contains("/Staging/")) s.loadType = AudioClipLoadType.DecompressOnLoad;   // AudioPrep reads the samples
            a.defaultSampleSettings = s;
        }
    }
}
