using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using CarRoutePuzzle.Gameplay;

namespace CarRoutePuzzle.EditorTools
{
    /// <summary>
    /// Builds the game's TextMeshPro font assets from the Nunito Sans TTFs in Art/Fonts.
    /// Main fonts are STATIC (every glyph the game uses is baked in, nothing grows at runtime);
    /// LiberationSans SDF stays as a dynamic fallback for any unexpected character.
    /// Sampling 90 / padding 9 (10% ratio, matching the fallback's TMP default).
    /// </summary>
    public static class FontAssetBuilder
    {
        public const string FontsDir = "Assets/_Game/Art/Fonts";
        public const string HeavyFontPath = FontsDir + "/NunitoSans-ExtraBold SDF.asset";
        public const string BodyFontPath = FontsDir + "/NunitoSans-SemiBold SDF.asset";
        private const string FallbackPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        /// <summary>Re-bakes both fonts in place (GUIDs, materials and scene references are kept).</summary>
        [MenuItem("Car Route Puzzle/Rebuild Font Assets")]
        public static void BuildAll()
        {
            string chars = CollectCharacters();
            Build($"{FontsDir}/NunitoSans-ExtraBold.ttf", HeavyFontPath, chars);
            Build($"{FontsDir}/NunitoSans-SemiBold.ttf", BodyFontPath, chars);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Builds the font assets only if they do not exist yet. Returns (heavy, body); null if the TTFs are missing.</summary>
        public static (TMP_FontAsset heavy, TMP_FontAsset body) EnsureBuilt()
        {
            var heavy = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(HeavyFontPath);
            var body = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BodyFontPath);
            if (heavy == null || body == null)
            {
                BuildAll();
                heavy = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(HeavyFontPath);
                body = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BodyFontPath);
            }
            return (heavy, body);
        }

        private static void Build(string ttfPath, string assetPath, string chars)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (font == null)
            {
                Debug.LogError($"[FontAssetBuilder] Missing font file {ttfPath}");
                return;
            }

            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null)
            {
                // In-place re-bake: same asset, same atlas/material sub-assets, fresh glyph set.
                existing.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                existing.ClearFontAssetData(true);
                existing.TryAddCharacters(chars, out string missingNow);
                if (!string.IsNullOrEmpty(missingNow)) Debug.LogWarning($"[FontAssetBuilder] {existing.name} has no glyphs for: {missingNow}");
                existing.atlasPopulationMode = AtlasPopulationMode.Static;
                EditorUtility.SetDirty(existing);
                if (existing.atlasTexture != null) EditorUtility.SetDirty(existing.atlasTexture);
                AssetDatabase.SaveAssets();
                Debug.Log($"[FontAssetBuilder] {assetPath}: {existing.characterTable.Count} glyphs (static, re-baked)");
                return;
            }

            var fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false);
            fa.name = Path.GetFileNameWithoutExtension(assetPath);
            fa.TryAddCharacters(chars, out string missing);
            if (!string.IsNullOrEmpty(missing)) Debug.LogWarning($"[FontAssetBuilder] {fa.name} has no glyphs for: {missing}");
            fa.atlasPopulationMode = AtlasPopulationMode.Static;

            var fallback = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FallbackPath);
            if (fallback != null) fa.fallbackFontAssetTable = new List<TMP_FontAsset> { fallback };

            AssetDatabase.CreateAsset(fa, assetPath);
            fa.atlasTexture.name = fa.name + " Atlas";
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            EditorUtility.SetDirty(fa);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(assetPath);
            Debug.Log($"[FontAssetBuilder] {assetPath}: {fa.characterTable.Count} glyphs (static)");
        }

        /// <summary>Printable ASCII plus every character that appears in game strings and level data.</summary>
        private static string CollectCharacters()
        {
            var set = new HashSet<char>();
            for (char c = (char)32; c < 127; c++) set.Add(c);
            foreach (char c in "•·–—’‘“”…×©") set.Add(c);

            var literal = new Regex("\"((?:\\\\.|[^\"\\\\])*)\"");
            foreach (string file in Directory.GetFiles("Assets/_Game/Scripts", "*.cs", SearchOption.AllDirectories))
            {
                foreach (Match m in literal.Matches(File.ReadAllText(file, Encoding.UTF8)))
                    foreach (char c in m.Groups[1].Value) if (c >= 32) set.Add(c);
            }

            var db = AssetDatabase.LoadAssetAtPath<LevelDatabase>("Assets/_Game/Resources/LevelDatabase.asset");
            if (db != null)
            {
                foreach (var lv in db.levels.Where(l => l != null))
                {
                    foreach (char c in (lv.levelTitle ?? "") + (lv.tutorialText ?? "")) if (c >= 32) set.Add(c);
                }
            }
            return new string(set.OrderBy(c => c).ToArray());
        }
    }
}
