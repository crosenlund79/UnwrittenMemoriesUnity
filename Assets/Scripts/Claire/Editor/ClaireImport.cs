using UnityEditor;
using UnityEngine;

namespace UnwrittenMemories.EditorTools
{
    /// Import settings for Claire's local content and her clips. Settings after Naughty's Daz importer (FrogBox Games).
    class ClaireImport : AssetPostprocessor
    {
        public const string Local = "Assets/DazLocal/Claire", Clips = "Assets/Animation/Claire"; public override uint GetVersion() => 2;
        void OnPreprocessModel()
        {
            var mi = (ModelImporter)assetImporter;
            if (assetPath.StartsWith(Clips + "/")) { mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importAnimation = true; mi.importBlendShapes = false; return; }
            if (!assetPath.StartsWith(Local + "/Models/")) return;
            mi.globalScale = 1; mi.useFileScale = true; mi.importBlendShapes = true; mi.importNormals = mi.importBlendShapeNormals = ModelImporterNormals.Calculate; mi.normalCalculationMode = ModelImporterNormalCalculationMode.AreaAndAngleWeighted; mi.normalSmoothingSource = ModelImporterNormalSmoothingSource.FromAngle; mi.normalSmoothingAngle = 180; mi.importTangents = ModelImporterTangents.CalculateMikk;
            mi.isReadable = true; mi.meshCompression = ModelImporterMeshCompression.Off; mi.optimizeMeshVertices = false; mi.weldVertices = false; mi.importCameras = mi.importLights = mi.importVisibility = mi.importAnimation = false; mi.optimizeGameObjects = false; mi.skinWeights = ModelImporterSkinWeights.Standard;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; mi.materialLocation = ModelImporterMaterialLocation.InPrefab;     // only for the names of the surfaces
            if (assetPath.EndsWith("Claire_Body.fbx")) { mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; if (mi.userData != ClaireBuilder.Stamp(assetPath)) mi.humanDescription = ClaireBuilder.Description(new SkeletonBone[0]); }
            else { mi.animationType = ModelImporterAnimationType.Generic; mi.avatarSetup = ModelImporterAvatarSetup.NoAvatar; }
        }
        void OnPreprocessAnimation()
        {
            if (!assetPath.StartsWith(Clips + "/")) return; var mi = (ModelImporter)assetImporter; var c = mi.defaultClipAnimations;
            foreach (var x in c) { x.loopTime = x.name.EndsWith("_Loop"); x.lockRootRotation = x.keepOriginalOrientation = x.lockRootHeightY = x.keepOriginalPositionY = x.keepOriginalPositionXZ = true; x.heightFromFeet = false; x.lockRootPositionXZ = false; x.rotationOffset = 180; /* the library was made facing the other way */ } mi.clipAnimations = c;
        }
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Local + "/Textures/")) return; var ti = (TextureImporter)assetImporter; string n = System.IO.Path.GetFileNameWithoutExtension(assetPath); bool normal = n.EndsWith("_normal"), mask = n.EndsWith("_mask"), cut = n is "hair_cards" or "hair_cap_base" or "lashes_base" or "brows_base" or "brows2_base";
            ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = !normal && !mask; ti.maxTextureSize = 4096; ti.mipmapEnabled = true; ti.streamingMipmaps = true; ti.anisoLevel = 8; ti.alphaSource = mask || cut ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None; ti.alphaIsTransparency = cut; ti.wrapMode = TextureWrapMode.Repeat;
            if (n == "hair_cards") { ti.mipMapsPreserveCoverage = true; ti.alphaTestReferenceValue = .35f; } ti.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}
