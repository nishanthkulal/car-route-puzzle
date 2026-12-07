// [UNITY-SKILL:SPRITEATLAS]
// [TYPE:PREBUILD]
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace CarRoutePuzzle.EditorTools
{
    /// <summary>
    /// Generates the project's SpriteAtlas V2 assets before every player build (built-in delivery, includeInBuild = true):
    ///   UI_Atlas       - Assets/_Game/Art/UI      (uGUI Images: buttons, panels, stars, frame)
    ///   Gameplay_Atlas - Assets/_Game/Art/Sprites (SpriteRenderers: road tiles, badges, car, cells)
    /// Each sprite lives in exactly one atlas. Also called by ProjectBuilder.BuildAll.
    /// </summary>
    public class SpriteAtlasPrebuildGenerator : IPreprocessBuildWithReport
    {
        public const string AtlasDir = "Assets/_Game/Art/Atlases";
        public const string UIAtlasPath = AtlasDir + "/UI_Atlas.spriteatlasv2";
        public const string GameplayAtlasPath = AtlasDir + "/Gameplay_Atlas.spriteatlasv2";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            GenerateAll();
        }

        public static void GenerateAll()
        {
            EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2;

            // UI sprites have hard, high-contrast rounded edges: ASTC 4x4 keeps them clean.
            GenerateAtlasByFolder("Assets/_Game/Art/UI", UIAtlasPath, TextureImporterFormat.ASTC_4x4);
            // Gameplay tiles are larger, softer art: ASTC 6x6 halves memory with no visible loss.
            GenerateAtlasByFolder("Assets/_Game/Art/Sprites", GameplayAtlasPath, TextureImporterFormat.ASTC_6x6);
            // Optional atlases for new art (see UI_UX_AUDIT_REPORT.md); generated only once their folders exist.
            if (AssetDatabase.IsValidFolder("Assets/_Game/Art/Icons"))
                GenerateAtlasByFolder("Assets/_Game/Art/Icons", AtlasDir + "/Icons_Atlas.spriteatlasv2", TextureImporterFormat.ASTC_4x4);
            if (AssetDatabase.IsValidFolder("Assets/_Game/Art/Effects"))
                GenerateAtlasByFolder("Assets/_Game/Art/Effects", AtlasDir + "/Effects_Atlas.spriteatlasv2", TextureImporterFormat.ASTC_6x6);

            AssetDatabase.SaveAssets();
        }

        private static void GenerateAtlasByFolder(string spriteFolder, string atlasPath, TextureImporterFormat mobileFormat)
        {
            Object[] sprites = AssetDatabase.FindAssets("t:Sprite", new[] { spriteFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.StartsWith("Assets/"))
                .Distinct()
                .Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p))
                .Where(s => s != null)
                .Cast<Object>()
                .ToArray();

            if (sprites.Length == 0)
            {
                Debug.LogWarning($"[SpriteAtlas] No sprites found in {spriteFolder}");
                return;
            }

            SpriteAtlasAsset atlasAsset;
            if (File.Exists(atlasPath))
            {
                atlasAsset = SpriteAtlasAsset.Load(atlasPath);
                var runtimeAtlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
                if (runtimeAtlas != null) atlasAsset.Remove(runtimeAtlas.GetPackables());
            }
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(atlasPath));
                atlasAsset = new SpriteAtlasAsset();
            }

            atlasAsset.Add(sprites);
            SpriteAtlasAsset.Save(atlasAsset, atlasPath);
            AssetDatabase.ImportAsset(atlasPath);

            var importer = AssetImporter.GetAtPath(atlasPath) as SpriteAtlasImporter;
            if (importer == null) return;

            var tex = importer.textureSettings;
            tex.filterMode = FilterMode.Bilinear;
            tex.generateMipMaps = false;
            tex.sRGB = true;
            tex.readable = false;
            importer.textureSettings = tex;

            var pack = importer.packingSettings;
            pack.padding = 4;               // room for bilinear sampling + 9-slice edges
            pack.enableRotation = false;    // UI Images and sliced sprites must not rotate
            pack.enableTightPacking = false; // sliced (9-slice) sprites need FullRect packing
            pack.enableAlphaDilation = true; // avoids dark fringes at transparent edges
            importer.packingSettings = pack;

            importer.includeInBuild = true;

            SetPlatform(importer, "DefaultTexturePlatform", TextureImporterFormat.Automatic, 2048, false);
            SetPlatform(importer, "Standalone", TextureImporterFormat.Automatic, 2048, false);
            SetPlatform(importer, "Android", mobileFormat, 2048, true);
            SetPlatform(importer, "iOS",mobileFormat, 2048, true);
            SetPlatform(importer, "WebGL", TextureImporterFormat.Automatic, 2048, false);

            importer.SaveAndReimport();
            Debug.Log($"[SpriteAtlas] {atlasPath}: {sprites.Length} sprites (built-in delivery)");
        }

        private static void SetPlatform(SpriteAtlasImporter importer, string platform, TextureImporterFormat format, int maxSize, bool overridden)
        {
            var s = importer.GetPlatformSettings(platform);
            s.name = platform;
            s.overridden = overridden;
            s.maxTextureSize = maxSize;
            s.textureCompression = TextureImporterCompression.Compressed;
            s.crunchedCompression = false; // crunch does not apply to ASTC and is not worth the build time for two small atlases
            if (overridden) s.format = format;
            importer.SetPlatformSettings(s);
        }
    }
}
