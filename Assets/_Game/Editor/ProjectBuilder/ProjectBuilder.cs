using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Gameplay;
using CarRoutePuzzle.UI;
using CarRoutePuzzle.Audio;
using CarRoutePuzzle.Ads;
using CarRoutePuzzle.Utilities;

namespace CarRoutePuzzle.EditorTools
{
    /// <summary>
    /// Automates texture optimization, SpriteAtlas packing, audio import settings,
    /// ScriptableObject generation (50 levels, LevelDatabase, AudioLibrary, AdConfig),
    /// prefab assembly, and building MainMenu & GameScene.
    /// </summary>
    public static class ProjectBuilder
    {
        private const string ArtSpritesDir = "Assets/_Game/Art/Sprites";
        private const string ArtUIDir = "Assets/_Game/Art/UI";
        private const string ArtBgDir = "Assets/_Game/Art/Backgrounds";
        private const string AtlasDir = "Assets/_Game/Art/Atlases";
        private const string MaterialsDir = "Assets/_Game/Art/Materials";
        private const string LevelsDir = "Assets/_Game/ScriptableObjects/Levels";
        private const string ConfigsDir = "Assets/_Game/ScriptableObjects/Configurations";
        private const string ResourcesDir = "Assets/_Game/Resources";
        private const string PrefabsRoadDir = "Assets/_Game/Prefabs/RoadTiles";
        private const string PrefabsVehDir = "Assets/_Game/Prefabs/Vehicle";
        private const string PrefabsUIDir = "Assets/_Game/Prefabs/UI";
        private const string ScenesDir = "Assets/_Game/Scenes";

        [MenuItem("Car Route Puzzle/Build Complete Project")]
        public static void BuildAll()
        {
            EnsureDirectories();
            ConfigureMobilePlayerSettings();
            OptimizeTexturesAndAudio();
            var font = CreateOrLoadMainFont();
            var levelDb = GenerateAll50Levels();
            var audioLib = CreateAudioLibrary();
            var adConfig = CreateAdConfig();
            CreateSpriteAtlas();

            var gridCellPrefab = CreateGridCellPrefab();
            var roadTilePrefab = CreateRoadTilePrefab();
            var carPrefab = CreateCarPrefab();
            var levelBtnPrefab = CreateLevelSelectButtonPrefab(font);

            BuildMainMenuScene(font, audioLib, adConfig, levelBtnPrefab);
            BuildGameScene(font, levelDb, audioLib, adConfig, gridCellPrefab, roadTilePrefab, carPrefab);
            UIPolishPass.ApplyAll();

            ConfigureBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!Application.isBatchMode)
            {
                EditorSceneManager.OpenScene($"{ScenesDir}/MainMenu.unity");
            }

            if (LevelValidatorWindow.ValidateAllLevelsSilent(out string summary))
            {
                Debug.Log("[ProjectBuilder] Build Complete!\n" + summary);
            }
            else
            {
                Debug.LogError("[ProjectBuilder] Level validation reported issues:\n" + summary);
            }
        }

        private static void EnsureDirectories()
        {
            string[] dirs =
            {
                AtlasDir, MaterialsDir, LevelsDir, ConfigsDir, ResourcesDir,
                PrefabsRoadDir, PrefabsVehDir, PrefabsUIDir, ScenesDir,
                "Assets/_Game/Prefabs/Effects"
            };
            foreach (string d in dirs)
            {
                if (!AssetDatabase.IsValidFolder(d))
                {
                    Directory.CreateDirectory(d);
                }
            }
            AssetDatabase.Refresh();
        }

        private static void ConfigureMobilePlayerSettings()
        {
            PlayerSettings.companyName = "PuzzleCraft";
            PlayerSettings.productName = "Car Route Puzzle";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.puzzlecraft.carroutepuzzle");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.puzzlecraft.carroutepuzzle");
            ApplyAppIcon();
        }

        /// <summary>Default app icon (all platforms derive their sizes from it) from Art/Branding/app_icon_1024.png.</summary>
        [MenuItem("Car Route Puzzle/Apply App Icon")]
        public static void ApplyAppIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Game/Art/Branding/app_icon_1024.png");
            if (icon == null) return;
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        }

        public static void OptimizeTexturesAndAudio()
        {
            OptimizeTextures();
            OptimizeAudio();
        }

        /// <summary>
        /// Texture import policy.
        ///  - Atlased sprites (Art/Sprites, Art/UI, Art/Icons, Art/Effects): uncompressed sources; their SpriteAtlas
        ///    does the single platform compression (ASTC), so nothing is compressed twice.
        ///  - Particle textures (Art/Particles): used by materials, not atlased; tiny, kept uncompressed.
        ///  - Backgrounds and Branding (logo): not atlased; compressed with ASTC on Android/iOS, no crunch (crunch bands gradients).
        ///  - App icon (Art/Branding/app_icon*): Default texture for Player Settings, uncompressed.
        /// Max Size always equals the source's power-of-two size (capped at 2048) so nothing is silently downscaled.
        /// </summary>
        [MenuItem("Car Route Puzzle/Re-apply Texture Import Settings")]
        public static void OptimizeTextures()
        {
            string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_Game/Art" });
            foreach (string guid in texGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                string file = Path.GetFileName(path);
                bool isRoadOrCar = path.Contains("/Sprites/") && (file.StartsWith("road_") || file.StartsWith("car_"));
                bool isBg = path.Contains("/Backgrounds/");
                bool isBranding = path.Contains("/Branding/");
                bool isAppIcon = isBranding && file.StartsWith("app_icon");
                bool isParticle = path.Contains("/Particles/");
                bool isRibbon = file.StartsWith("ui_popup_ribbon");
                bool isNineSlice = file.StartsWith("ui_board_frame") || file.StartsWith("ui_panel") || file.StartsWith("ui_button_") || isRibbon;
                bool isBoardFrame = file.StartsWith("ui_board_frame");
                bool compressSelf = isBg || (isBranding && !isAppIcon);

                importer.GetSourceTextureWidthAndHeight(out int srcW, out int srcH);
                int maxSize = Mathf.Clamp(Mathf.NextPowerOfTwo(Mathf.Max(srcW, srcH)), 32, 2048);

                importer.textureType = isAppIcon ? TextureImporterType.Default : TextureImporterType.Sprite;
                if (!isAppIcon)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = isRoadOrCar ? 256f : 128f;
                }
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.maxTextureSize = maxSize;
                importer.alphaIsTransparency = !isBg;
                importer.alphaSource = isBg ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput;
                importer.textureCompression = compressSelf ? TextureImporterCompression.Compressed : TextureImporterCompression.Uncompressed;
                importer.crunchedCompression = false;
                importer.compressionQuality = 75;

                if (isNineSlice)
                {
                    var tis = new TextureImporterSettings();
                    importer.ReadTextureSettings(tis);
                    // Ribbon: only its folded tails are fixed (left/right); the band stretches.
                    tis.spriteBorder = isRibbon ? new Vector4(64f, 0f, 64f, 0f)
                        : Vector4.one * (isBoardFrame ? 44f : 28f);
                    tis.spriteMeshType = SpriteMeshType.FullRect;
                    importer.SetTextureSettings(tis);
                }

                // Only textures that are not packed into an atlas get their own mobile format.
                foreach (string platform in new[] { "Android", "iOS" })
                {
                    var ps = importer.GetPlatformTextureSettings(platform);
                    ps.name = platform;
                    ps.overridden = compressSelf;
                    ps.maxTextureSize = maxSize;
                    ps.format = isBranding ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;
                    ps.crunchedCompression = false;
                    ps.compressionQuality = 75;
                    importer.SetPlatformTextureSettings(ps);
                }

                importer.SaveAndReimport();
            }
        }

        private static void OptimizeAudio()
        {
            // Optimize Audio (MP3)
            string[] audioGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/_Game/Audio" });
            foreach (string guid in audioGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as AudioImporter;
                if (importer == null) continue;

                bool isMusic = path.Contains("/Music/");
                var settings = importer.defaultSampleSettings;
                settings.loadType = isMusic ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = isMusic ? 0.65f : 0.75f;
                settings.preloadAudioData = !isMusic;
                importer.defaultSampleSettings = settings;
                importer.forceToMono = true;
                importer.SaveAndReimport();
            }
        }

        private static TMP_FontAsset CreateOrLoadMainFont()
        {
            const string liberationPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
            // Game font: Nunito Sans (Art/Fonts). LiberationSans (TMP Essentials) stays as its fallback.
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(liberationPath) != null)
            {
                var (heavy, _) = FontAssetBuilder.EnsureBuilt();
                if (heavy != null) return heavy;
            }

            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(liberationPath);
            if (existing != null) return existing;

            string[] pkgs = Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories);
            if (pkgs.Length > 0)
            {
                AssetDatabase.ImportPackage(pkgs[0], false);
                AssetDatabase.Refresh();
                existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(liberationPath);
                if (existing != null) return existing;
            }

            if (TMP_Settings.defaultFontAsset != null) return TMP_Settings.defaultFontAsset;
            throw new Exception("Could not import or locate LiberationSans SDF TMP_FontAsset.");
        }

        private static LevelDatabase GenerateAll50Levels()
        {
            var specs = BuiltinLevelCatalog.GetAllLevels();
            var dbPath = $"{ResourcesDir}/LevelDatabase.asset";
            var db = AssetDatabase.LoadAssetAtPath<LevelDatabase>(dbPath);
            if (db == null)
            {
                db = ScriptableObject.CreateInstance<LevelDatabase>();
                AssetDatabase.CreateAsset(db, dbPath);
            }
            db.levels.Clear();

            foreach (var spec in specs)
            {
                string assetPath = $"{LevelsDir}/Level_{spec.id:D2}.asset";
                var lv = AssetDatabase.LoadAssetAtPath<LevelData>(assetPath);
                if (lv == null)
                {
                    lv = ScriptableObject.CreateInstance<LevelData>();
                    AssetDatabase.CreateAsset(lv, assetPath);
                }

                lv.levelId = spec.id;
                lv.levelTitle = spec.title;
                lv.gridWidth = spec.width;
                lv.gridHeight = spec.height;
                lv.startPos = spec.startPos;
                lv.startExitDirection = spec.startDir;
                lv.endPos = spec.endPos;
                lv.endEntryDirection = spec.endDir;
                lv.moveLimit = spec.moveLimit;
                lv.star3Moves = spec.star3;
                lv.star2Moves = spec.star2;
                lv.star1Moves = spec.star1;
                lv.tutorialText = spec.tip;
                lv.waterCells = new List<Vector2Int>(spec.waterCells ?? Array.Empty<Vector2Int>());
                lv.blocks = new List<BlockDefinition>();
                if (spec.blocks != null)
                {
                    foreach (var b in spec.blocks) lv.blocks.Add(b.Clone());
                }

                EditorUtility.SetDirty(lv);
                db.levels.Add(lv);
            }

            EditorUtility.SetDirty(db);
            return db;
        }

        private static AudioLibrary CreateAudioLibrary()
        {
            string path = $"{ConfigsDir}/AudioLibrary.asset";
            var lib = AssetDatabase.LoadAssetAtPath<AudioLibrary>(path);
            if (lib == null)
            {
                lib = ScriptableObject.CreateInstance<AudioLibrary>();
                AssetDatabase.CreateAsset(lib, path);
            }

            lib.bgmPuzzleTheme = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/Music/bgm_puzzle_theme.mp3");
            lib.blockMove = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_block_move.mp3");
            lib.blockSnap = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_block_snap.mp3");
            lib.roadConnect = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_road_connect.mp3");
            lib.invalidMove = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_invalid_move.mp3");
            lib.carEngine = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_car_engine.mp3");
            lib.carDrive = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_car_drive.mp3");
            lib.levelComplete = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_level_complete.mp3");
            lib.starReward = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_star_reward.mp3");
            lib.buttonClick = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_button_click.mp3");
            lib.hint = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_hint.mp3");
            lib.unlock = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Game/Audio/SFX/sfx_unlock.mp3");

            EditorUtility.SetDirty(lib);
            return lib;
        }

        private static AdConfig CreateAdConfig()
        {
            string path = $"{ResourcesDir}/AdConfig.asset";
            var cfg = AssetDatabase.LoadAssetAtPath<AdConfig>(path);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<AdConfig>();
                AssetDatabase.CreateAsset(cfg, path);
            }
            cfg.useTestAds = true;
            cfg.levelsBetweenInterstitials = 3;
            EditorUtility.SetDirty(cfg);
            return cfg;
        }

        private static void CreateSpriteAtlas()
        {
            // SpriteAtlas V2: UI_Atlas (Art/UI) + Gameplay_Atlas (Art/Sprites), regenerated before every build too.
            SpriteAtlasPrebuildGenerator.GenerateAll();
        }

        private static Sprite LoadSprite(string relPath)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(relPath);
        }

        private static GridCell CreateGridCellPrefab()
        {
            string path = $"{PrefabsRoadDir}/GridCell.prefab";
            var go = new GameObject("GridCell");
            var bgGo = new GameObject("Background");
            bgGo.transform.SetParent(go.transform, false);
            var bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = LoadSprite($"{ArtSpritesDir}/grid_cell.png");
            bgSr.sortingOrder = 0;

            var markerGo = new GameObject("Marker");
            markerGo.transform.SetParent(go.transform, false);
            markerGo.transform.localScale = Vector3.one * 0.85f;
            var markerSr = markerGo.AddComponent<SpriteRenderer>();
            markerSr.sortingOrder = 1;
            markerSr.enabled = false;

            var hintGo = new GameObject("HintTarget");
            hintGo.transform.SetParent(go.transform, false);
            var hintSr = hintGo.AddComponent<SpriteRenderer>();
            hintSr.sprite = LoadSprite($"{ArtSpritesDir}/tile_highlight.png");
            hintSr.color = new Color(1f, 0.85f, 0.2f, 0.9f);
            hintSr.sortingOrder = 6;
            hintSr.enabled = false;

            var cell = go.AddComponent<GridCell>();
            SetPrivateField(cell, "backgroundRenderer", bgSr);
            SetPrivateField(cell, "markerRenderer", markerSr);
            SetPrivateField(cell, "hintTargetRenderer", hintSr);

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return prefab.GetComponent<GridCell>();
        }

        private static RoadTile CreateRoadTilePrefab()
        {
            string path = $"{PrefabsRoadDir}/RoadTile.prefab";
            var go = new GameObject("RoadTile");

            var roadGo = new GameObject("RoadSprite");
            roadGo.transform.SetParent(go.transform, false);
            var roadSr = roadGo.AddComponent<SpriteRenderer>();
            roadSr.sortingOrder = 2;

            var badgeGo = new GameObject("OverlayBadge");
            badgeGo.transform.SetParent(go.transform, false);
            badgeGo.transform.localScale = Vector3.one * 0.65f;
            var badgeSr = badgeGo.AddComponent<SpriteRenderer>();
            badgeSr.sortingOrder = 3;
            badgeSr.enabled = false;

            var axisGo = new GameObject("AxisIndicator");
            axisGo.transform.SetParent(go.transform, false);
            axisGo.transform.localPosition = new Vector3(0.30f, -0.30f, 0f);
            axisGo.transform.localScale = Vector3.one * 0.34f;
            var axisSr = axisGo.AddComponent<SpriteRenderer>();
            axisSr.sortingOrder = 4;

            var hlGo = new GameObject("HighlightFrame");
            hlGo.transform.SetParent(go.transform, false);
            var hlSr = hlGo.AddComponent<SpriteRenderer>();
            hlSr.sprite = LoadSprite($"{ArtSpritesDir}/tile_highlight.png");
            hlSr.sortingOrder = 5;
            hlSr.enabled = false;

            var tile = go.AddComponent<RoadTile>();
            SetPrivateField(tile, "roadRenderer", roadSr);
            SetPrivateField(tile, "overlayBadgeRenderer", badgeSr);
            SetPrivateField(tile, "axisIndicatorRenderer", axisSr);
            SetPrivateField(tile, "highlightRenderer", hlSr);

            go.AddComponent<BlockMovement>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return prefab.GetComponent<RoadTile>();
        }

        private static CarController CreateCarPrefab()
        {
            string path = $"{PrefabsVehDir}/CarVehicle.prefab";
            var go = new GameObject("CarVehicle");

            var srGo = new GameObject("CarBody");
            srGo.transform.SetParent(go.transform, false);
            srGo.transform.localScale = Vector3.one * 0.72f;
            var sr = srGo.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite($"{ArtSpritesDir}/car_vehicle.png");
            sr.sortingOrder = 10;

            var drivePs = CreateSimpleParticleSystem(go.transform, "DriveDust", new Color(1f, 1f, 1f, 0.55f), true, 12f);
            var celebPs = CreateSimpleParticleSystem(go.transform, "ArrivalSparkle", new Color(1f, 0.86f, 0.25f, 1f), false, 30f);

            var car = go.AddComponent<CarController>();
            SetPrivateField(car, "carRenderer", sr);
            SetPrivateField(car, "driveParticles", drivePs);
            SetPrivateField(car, "celebrationParticles", celebPs);

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return prefab.GetComponent<CarController>();
        }

        private static Material GetOrCreateUrpParticleMaterial()
        {
            string matPath = $"{MaterialsDir}/CarParticleMat.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (existing != null && existing.shader != null && existing.shader.name != "Hidden/InternalErrorShader")
            {
                return existing;
            }

            var urpMat = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat");
            Material mat;
            if (urpMat != null)
            {
                mat = new Material(urpMat);
            }
            else
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                mat = new Material(shader);
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetFloat("_ZWrite", 0f);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = 3000;
            }

            mat.name = "CarParticleMat";
            if (existing != null) AssetDatabase.DeleteAsset(matPath);
            AssetDatabase.CreateAsset(mat, matPath);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<Material>(matPath);
        }

        private static ParticleSystem CreateSimpleParticleSystem(Transform parent, string name, Color color, bool looping, float rate)
        {
            var psGo = new GameObject(name);
            psGo.transform.SetParent(parent, false);
            var ps = psGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = looping;
            main.playOnAwake = false;
            main.duration = 0.6f;
            main.startLifetime = 0.45f;
            main.startSpeed = looping ? 0.45f : 2.0f;
            main.startSize = looping ? 0.16f : 0.18f;
            main.startColor = color;
            var emission = ps.emission;
            emission.rateOverTime = looping ? rate : 0f;
            if (!looping)
            {
                emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });
            }
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.10f;

            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            colOverLife.color = grad;

            var renderer = psGo.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = GetOrCreateUrpParticleMaterial();
            renderer.sortingOrder = 12;
            return ps;
        }

        private static LevelSelectButton CreateLevelSelectButtonPrefab(TMP_FontAsset font)
        {
            string path = $"{PrefabsUIDir}/LevelSelectButton.prefab";
            var root = new GameObject("LevelSelectButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(ButtonPressEffect));
            var img = root.GetComponent<Image>();
            img.sprite = LoadSprite($"{ArtUIDir}/ui_button_blue.png");
            img.type = Image.Type.Sliced;

            var labelGo = new GameObject("LevelNumber", typeof(RectTransform));
            labelGo.transform.SetParent(root.transform, false);
            var labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin = new Vector2(0.1f, 0.34f);
            labelRt.anchorMax = new Vector2(0.9f, 0.90f);
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            var label = labelGo.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.fontSize = 42;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.text = "1";

            var lockGo = new GameObject("LockIcon", typeof(RectTransform), typeof(Image));
            lockGo.transform.SetParent(root.transform, false);
            var lockRt = lockGo.GetComponent<RectTransform>();
            lockRt.anchorMin = new Vector2(0.28f, 0.32f);
            lockRt.anchorMax = new Vector2(0.72f, 0.78f);
            lockRt.offsetMin = Vector2.zero;
            lockRt.offsetMax = Vector2.zero;
            lockGo.GetComponent<Image>().sprite = LoadSprite($"{ArtSpritesDir}/badge_lock.png");
            lockGo.GetComponent<Image>().preserveAspect = true;

            var starsRow = new GameObject("StarsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            starsRow.transform.SetParent(root.transform, false);
            var srRt = starsRow.GetComponent<RectTransform>();
            srRt.anchorMin = new Vector2(0.14f, 0.08f);
            srRt.anchorMax = new Vector2(0.86f, 0.34f);
            srRt.offsetMin = Vector2.zero;
            srRt.offsetMax = Vector2.zero;
            var hlg = starsRow.GetComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            var starImgs = new Image[3];
            Sprite emptyStar = LoadSprite($"{ArtUIDir}/ui_star_empty.png");
            for (int i = 0; i < 3; i++)
            {
                var sGo = new GameObject($"Star_{i}", typeof(RectTransform), typeof(Image));
                sGo.transform.SetParent(starsRow.transform, false);
                var sImg = sGo.GetComponent<Image>();
                sImg.sprite = emptyStar;
                sImg.preserveAspect = true;
                starImgs[i] = sImg;
            }

            var comp = root.AddComponent<LevelSelectButton>();
            SetPrivateField(comp, "button", root.GetComponent<Button>());
            SetPrivateField(comp, "backgroundImage", img);
            SetPrivateField(comp, "levelNumberText", label);
            SetPrivateField(comp, "lockIcon", lockGo);
            SetPrivateField(comp, "starIcons", starImgs);
            SetPrivateField(comp, "starFilledSprite", LoadSprite($"{ArtUIDir}/ui_star_filled.png"));
            SetPrivateField(comp, "starEmptySprite", emptyStar);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab.GetComponent<LevelSelectButton>();
        }

        private static void BuildMainMenuScene(TMP_FontAsset font, AudioLibrary audioLib, AdConfig adConfig, LevelSelectButton levelBtnPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.76f, 0.90f, 0.98f, 1f));
            CreateEventSystem();

            // Persistent Core Services
            var services = new GameObject("GameServices");
            services.AddComponent<GameManager>();
            var audioMgr = services.AddComponent<AudioManager>();
            SetPrivateField(audioMgr, "library", audioLib);
            var adMgr = services.AddComponent<AdManager>();
            SetPrivateField(adMgr, "config", adConfig);

            var canvasGo = CreatePortraitCanvas("MainMenuCanvas");
            AddBackgroundImage(canvasGo.transform);
            var safeArea = CreateSafeAreaContainer(canvasGo.transform);

            // Title Card
            var titleBox = CreateUIRect("TitleBox", safeArea, new Vector2(0.08f, 0.66f), new Vector2(0.92f, 0.92f));
            var titleText = CreateTMPText("Title", titleBox, font, "CAR ROUTE\nPUZZLE", 82, FontStyles.Bold, new Color(0.14f, 0.22f, 0.34f, 1f));
            StretchFull(titleText.rectTransform, 0, 40, 0, 0);

            var subText = CreateTMPText("Subtitle", titleBox, font, "SLIDE • CONNECT • DRIVE", 30, FontStyles.Bold, new Color(0.24f, 0.45f, 0.62f, 1f));
            subText.rectTransform.anchorMin = new Vector2(0, 0);
            subText.rectTransform.anchorMax = new Vector2(1, 0.25f);
            subText.rectTransform.offsetMin = Vector2.zero;
            subText.rectTransform.offsetMax = Vector2.zero;

            // Hero car icon
            var heroIcon = new GameObject("HeroCar", typeof(RectTransform), typeof(Image));
            heroIcon.transform.SetParent(safeArea, false);
            var heroRt = heroIcon.GetComponent<RectTransform>();
            heroRt.anchorMin = new Vector2(0.34f, 0.50f);
            heroRt.anchorMax = new Vector2(0.66f, 0.65f);
            heroRt.offsetMin = Vector2.zero;
            heroRt.offsetMax = Vector2.zero;
            var heroImg = heroIcon.GetComponent<Image>();
            heroImg.sprite = LoadSprite($"{ArtSpritesDir}/car_vehicle.png");
            heroImg.preserveAspect = true;

            // Main Buttons
            var playBtn = CreateRoundedButton("PlayButton", safeArea, font, "PLAY", 46, $"{ArtUIDir}/ui_button_primary.png",
                new Vector2(0.14f, 0.37f), new Vector2(0.86f, 0.47f), out var playLabel);
            var levelsBtn = CreateRoundedButton("LevelSelectButton", safeArea, font, "LEVELS (50)", 38, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.14f, 0.25f), new Vector2(0.86f, 0.345f), out _);
            var settingsBtn = CreateRoundedButton("SettingsButton", safeArea, font, "SETTINGS", 36, $"{ArtUIDir}/ui_button_amber.png",
                new Vector2(0.14f, 0.14f), new Vector2(0.86f, 0.225f), out _);

            // Bottom quick toggles + Exit
            var sfxBtn = CreateRoundedButton("SoundToggle", safeArea, font, "SFX: ON", 26, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.08f, 0.04f), new Vector2(0.36f, 0.11f), out var sfxLabel, new Color(0.16f, 0.24f, 0.34f, 1f));
            var musicBtn = CreateRoundedButton("MusicToggle", safeArea, font, "MUSIC: ON", 26, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.38f, 0.04f), new Vector2(0.66f, 0.11f), out var musicLabel, new Color(0.16f, 0.24f, 0.34f, 1f));
            var exitBtn = CreateRoundedButton("ExitButton", safeArea, font, "EXIT", 26, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.68f, 0.04f), new Vector2(0.92f, 0.11f), out _, new Color(0.65f, 0.20f, 0.20f, 1f));

            // Overlays
            var levelSelectUI = CreateLevelSelectionPanel(safeArea, font, levelBtnPrefab);
            var settingsUI = CreateSettingsPanel(safeArea, font);

            var menuUI = canvasGo.AddComponent<MainMenuUI>();
            SetPrivateField(menuUI, "playButton", playBtn);
            SetPrivateField(menuUI, "playButtonLabel", playLabel);
            SetPrivateField(menuUI, "levelSelectButton", levelsBtn);
            SetPrivateField(menuUI, "settingsButton", settingsBtn);
            SetPrivateField(menuUI, "soundToggleButton", sfxBtn);
            SetPrivateField(menuUI, "soundToggleLabel", sfxLabel);
            SetPrivateField(menuUI, "musicToggleButton", musicBtn);
            SetPrivateField(menuUI, "musicToggleLabel", musicLabel);
            SetPrivateField(menuUI, "exitButton", exitBtn);
            SetPrivateField(menuUI, "levelSelectionPanel", levelSelectUI);
            SetPrivateField(menuUI, "settingsPanel", settingsUI);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/MainMenu.unity");
        }

        private static void BuildGameScene(TMP_FontAsset font, LevelDatabase levelDb, AudioLibrary audioLib, AdConfig adConfig,
            GridCell cellPrefab, RoadTile tilePrefab, CarController carPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = CreateCamera(new Color(0.82f, 0.93f, 0.99f, 1f));
            var fitter = cam.gameObject.AddComponent<CameraBoardFitter>();
            SetPrivateField(fitter, "targetCamera", cam);
            SetPrivateField(fitter, "topReservedRatio", 0.165f);
            SetPrivateField(fitter, "bottomReservedRatio", 0.23f);

            CreateEventSystem();

            // Fallback services if launched directly in GameScene from Editor
            var services = new GameObject("GameServices");
            services.AddComponent<GameManager>();
            var audioMgr = services.AddComponent<AudioManager>();
            SetPrivateField(audioMgr, "library", audioLib);
            var adMgr = services.AddComponent<AdManager>();
            SetPrivateField(adMgr, "config", adConfig);

            // Board Root
            var boardRoot = new GameObject("BoardRoot");
            var frameGo = new GameObject("BoardFrame");
            frameGo.transform.SetParent(boardRoot.transform, false);
            var frameSr = frameGo.AddComponent<SpriteRenderer>();
            frameSr.sprite = LoadSprite($"{ArtUIDir}/ui_board_frame.png");
            frameSr.drawMode = SpriteDrawMode.Sliced;
            frameSr.sortingOrder = -1;

            var cellsRoot = new GameObject("CellsRoot");
            cellsRoot.transform.SetParent(boardRoot.transform, false);
            var blocksRoot = new GameObject("BlocksRoot");
            blocksRoot.transform.SetParent(boardRoot.transform, false);

            var gridMgr = boardRoot.AddComponent<GridManager>();
            SetPrivateField(gridMgr, "cellPrefab", cellPrefab);
            SetPrivateField(gridMgr, "roadTilePrefab", tilePrefab);
            SetPrivateField(gridMgr, "cellsRoot", cellsRoot.transform);
            SetPrivateField(gridMgr, "blocksRoot", blocksRoot.transform);
            SetPrivateField(gridMgr, "boardFrameRenderer", frameSr);
            SetPrivateField(gridMgr, "cameraFitter", fitter);
            SetPrivateField(gridMgr, "normalCellSprite", LoadSprite($"{ArtSpritesDir}/grid_cell.png"));
            SetPrivateField(gridMgr, "waterCellSprite", LoadSprite($"{ArtSpritesDir}/water_cell.png"));
            SetPrivateField(gridMgr, "startBadgeSprite", LoadSprite($"{ArtSpritesDir}/badge_start.png"));
            SetPrivateField(gridMgr, "endBadgeSprite", LoadSprite($"{ArtSpritesDir}/badge_end.png"));

            var visuals = new RoadVisualSet
            {
                emptyBlock = LoadSprite($"{ArtSpritesDir}/road_empty_block.png"),
                fixedBlock = LoadSprite($"{ArtSpritesDir}/road_fixed_block.png"),
                straightH = LoadSprite($"{ArtSpritesDir}/road_straight_h.png"),
                straightV = LoadSprite($"{ArtSpritesDir}/road_straight_v.png"),
                cornerUR = LoadSprite($"{ArtSpritesDir}/road_corner_ur.png"),
                tJuncULR = LoadSprite($"{ArtSpritesDir}/road_t_ulr.png"),
                cross = LoadSprite($"{ArtSpritesDir}/road_cross.png"),
                fixedStraightH = LoadSprite($"{ArtSpritesDir}/road_fixed_straight_h.png"),
                fixedStraightV = LoadSprite($"{ArtSpritesDir}/road_fixed_straight_v.png"),
                fixedCornerUR = LoadSprite($"{ArtSpritesDir}/road_fixed_corner_ur.png"),
                bridgeH = LoadSprite($"{ArtSpritesDir}/road_bridge_h.png"),
                bridgeV = LoadSprite($"{ArtSpritesDir}/road_bridge_v.png"),
                lockBadge = LoadSprite($"{ArtSpritesDir}/badge_lock.png"),
                keyBadge = LoadSprite($"{ArtSpritesDir}/badge_key.png"),
                requiredBadge = LoadSprite($"{ArtSpritesDir}/badge_required.png"),
                bonusBadge = LoadSprite($"{ArtSpritesDir}/badge_bonus.png"),
                oneWayArrow = LoadSprite($"{ArtSpritesDir}/badge_oneway_arrow.png"),
                highlightFrame = LoadSprite($"{ArtSpritesDir}/tile_highlight.png"),
                axisHBadge = LoadSprite($"{ArtSpritesDir}/axis_h.png"),
                axisVBadge = LoadSprite($"{ArtSpritesDir}/axis_v.png"),
            };
            SetPrivateField(gridMgr, "roadVisuals", visuals);

            // Car Instance (load fresh from AssetDatabase so NewScene never invalidates reference)
            var carPrefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsVehDir}/CarVehicle.prefab");
            var carGo = PrefabUtility.InstantiatePrefab(carPrefabAsset) as GameObject;
            var carObj = carGo != null ? carGo.GetComponent<CarController>() : null;

            // Gameplay Managers
            var gameplayRoot = new GameObject("GameplaySystems");
            var inputCtrl = gameplayRoot.AddComponent<InputController>();
            SetPrivateField(inputCtrl, "gameplayCamera", cam);
            SetPrivateField(inputCtrl, "gridManager", gridMgr);

            var levelLoader = gameplayRoot.AddComponent<LevelLoader>();
            SetPrivateField(levelLoader, "levelDatabase", levelDb);

            var levelMgr = gameplayRoot.AddComponent<LevelManager>();
            SetPrivateField(levelMgr, "levelLoader", levelLoader);
            SetPrivateField(levelMgr, "gridManager", gridMgr);
            SetPrivateField(levelMgr, "inputController", inputCtrl);
            SetPrivateField(levelMgr, "carController", carObj);

            // UI Canvas
            var canvasGo = CreatePortraitCanvas("GameCanvas");
            var safeArea = CreateSafeAreaContainer(canvasGo.transform);

            // Top HUD Bar
            var topHud = CreatePanelBox("TopHUD", safeArea, $"{ArtUIDir}/ui_panel.png",
                new Vector2(0.03f, 0.875f), new Vector2(0.97f, 0.985f));
            var lvTitle = CreateTMPText("LevelTitle", topHud, font, "LV. 1  -  First Drive", 34, FontStyles.Bold, new Color(0.14f, 0.22f, 0.34f, 1f));
            lvTitle.alignment = TextAlignmentOptions.Left;
            lvTitle.rectTransform.anchorMin = new Vector2(0.04f, 0.48f);
            lvTitle.rectTransform.anchorMax = new Vector2(0.70f, 0.94f);
            lvTitle.rectTransform.offsetMin = Vector2.zero;
            lvTitle.rectTransform.offsetMax = Vector2.zero;

            var moveTxt = CreateTMPText("MoveCounter", topHud, font, "MOVES: 0", 30, FontStyles.Bold, new Color(0.24f, 0.42f, 0.62f, 1f));
            moveTxt.alignment = TextAlignmentOptions.Left;
            moveTxt.rectTransform.anchorMin = new Vector2(0.04f, 0.06f);
            moveTxt.rectTransform.anchorMax = new Vector2(0.65f, 0.48f);
            moveTxt.rectTransform.offsetMin = Vector2.zero;
            moveTxt.rectTransform.offsetMax = Vector2.zero;

            var hudStars = CreateStarRow("HudStars", topHud, new Vector2(0.68f, 0.16f), new Vector2(0.96f, 0.84f));

            // Inline Tip Banner below TopHUD
            var tipBanner = CreatePanelBox("TipBanner", safeArea, $"{ArtUIDir}/ui_panel.png",
                new Vector2(0.06f, 0.815f), new Vector2(0.94f, 0.868f));
            var tipTxt = CreateTMPText("TipText", tipBanner, font, "", 24, FontStyles.Normal, new Color(0.18f, 0.28f, 0.40f, 1f));
            StretchFull(tipTxt.rectTransform, 14, 14, 4, 4);
            tipBanner.gameObject.SetActive(false);

            // Toast Status Text
            var toastTxt = CreateTMPText("ToastText", safeArea, font, "", 32, FontStyles.Bold, new Color(0.12f, 0.56f, 0.28f, 1f));
            toastTxt.rectTransform.anchorMin = new Vector2(0.08f, 0.175f);
            toastTxt.rectTransform.anchorMax = new Vector2(0.92f, 0.225f);
            toastTxt.rectTransform.offsetMin = Vector2.zero;
            toastTxt.rectTransform.offsetMax = Vector2.zero;
            toastTxt.gameObject.SetActive(false);

            // Bottom Action Buttons (strictly above AdMob banner!)
            var undoBtn = CreateRoundedButton("UndoButton", safeArea, font, "UNDO", 28, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.03f, 0.095f), new Vector2(0.255f, 0.168f), out _);
            var hintBtn = CreateRoundedButton("HintButton", safeArea, font, "HINT", 28, $"{ArtUIDir}/ui_button_amber.png",
                new Vector2(0.27f, 0.095f), new Vector2(0.495f, 0.168f), out _);
            var restartBtn = CreateRoundedButton("RestartButton", safeArea, font, "RETRY", 28, $"{ArtUIDir}/ui_button_primary.png",
                new Vector2(0.505f, 0.095f), new Vector2(0.73f, 0.168f), out _);
            var pauseBtn = CreateRoundedButton("PauseButton", safeArea, font, "PAUSE", 28, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.745f, 0.095f), new Vector2(0.97f, 0.168f), out _, new Color(0.16f, 0.24f, 0.34f, 1f));

            // Reserved AdMob Banner Area (anchored at very bottom of SafeArea)
            var bannerStrip = CreatePanelBox("AdMobBannerArea", safeArea, $"{ArtUIDir}/ui_panel.png",
                new Vector2(0.0f, 0.0f), new Vector2(1.0f, 0.082f));
            bannerStrip.GetComponent<Image>().color = new Color(0.15f, 0.20f, 0.27f, 0.94f);
            var bannerLabel = CreateTMPText("BannerLabel", bannerStrip, font, "ADMOB BANNER RESERVED AREA (TEST MODE)", 22, FontStyles.Bold, new Color(0.85f, 0.90f, 0.96f, 1f));
            StretchFull(bannerLabel.rectTransform, 10, 10, 4, 4);
            var bannerUI = bannerStrip.gameObject.AddComponent<BannerAdPlaceholderUI>();
            SetPrivateField(bannerUI, "placeholderVisual", bannerStrip.gameObject);
            SetPrivateField(bannerUI, "bannerLabel", bannerLabel);

            // Overlays: Tutorial, Pause, Settings, Out of Moves, Level Complete
            var tutorialUI = CreateTutorialPanel(safeArea, font, tipBanner.gameObject, tipTxt);
            var pauseUI = CreatePausePanel(safeArea, font, levelMgr, null);
            var settingsUI = CreateSettingsPanel(safeArea, font);
            SetPrivateField(pauseUI, "settingsUI", settingsUI);
            var completeUI = CreateLevelCompletePanel(safeArea, font, levelMgr);
            var oomPanel = CreateOutOfMovesPanel(safeArea, font, out var oomRetry, out var oomUndo, out var oomReward);

            var gameplayUI = canvasGo.AddComponent<GameplayUI>();
            SetPrivateField(gameplayUI, "levelManager", levelMgr);
            SetPrivateField(gameplayUI, "levelCompleteUI", completeUI);
            SetPrivateField(gameplayUI, "pauseUI", pauseUI);
            SetPrivateField(gameplayUI, "tutorialUI", tutorialUI);
            SetPrivateField(gameplayUI, "levelTitleText", lvTitle);
            SetPrivateField(gameplayUI, "moveCountText", moveTxt);
            SetPrivateField(gameplayUI, "hudStarIcons", hudStars);
            SetPrivateField(gameplayUI, "starFilledSprite", LoadSprite($"{ArtUIDir}/ui_star_filled.png"));
            SetPrivateField(gameplayUI, "starEmptySprite", LoadSprite($"{ArtUIDir}/ui_star_empty.png"));
            SetPrivateField(gameplayUI, "statusToastText", toastTxt);
            SetPrivateField(gameplayUI, "undoButton", undoBtn);
            SetPrivateField(gameplayUI, "hintButton", hintBtn);
            SetPrivateField(gameplayUI, "restartButton", restartBtn);
            SetPrivateField(gameplayUI, "pauseButton", pauseBtn);
            SetPrivateField(gameplayUI, "outOfMovesPanel", oomPanel);
            SetPrivateField(gameplayUI, "outOfMovesRetryButton", oomRetry);
            SetPrivateField(gameplayUI, "outOfMovesUndoButton", oomUndo);
            SetPrivateField(gameplayUI, "outOfMovesRewardAdButton", oomReward);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/GameScene.unity");
        }

        private static Camera CreateCamera(Color bgColor)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();
            return cam;
        }

        private static void CreateEventSystem()
        {
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        private static GameObject CreatePortraitCanvas(string name)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return go;
        }

        private static void AddBackgroundImage(Transform canvas)
        {
            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(canvas, false);
            var rt = bg.GetComponent<RectTransform>();
            StretchFull(rt, 0, 0, 0, 0);
            var img = bg.GetComponent<Image>();
            img.sprite = LoadSprite($"{ArtBgDir}/bg_sky_gradient.png");
            img.raycastTarget = false;
        }

        private static RectTransform CreateSafeAreaContainer(Transform parent)
        {
            var go = new GameObject("SafeAreaContainer", typeof(RectTransform), typeof(SafeAreaHandler));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            StretchFull(rt, 0, 0, 0, 0);
            return rt;
        }

        private static RectTransform CreateUIRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private static RectTransform CreatePanelBox(string name, Transform parent, string spritePath, Vector2 anchorMin, Vector2 anchorMax)
        {
            var rt = CreateUIRect(name, parent, anchorMin, anchorMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = LoadSprite(spritePath);
            img.type = Image.Type.Sliced;
            return rt;
        }

        private static TMP_Text CreateTMPText(string name, Transform parent, TMP_FontAsset font, string text, float size, FontStyles style, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = Mathf.Max(14f, size * 0.5f);
            tmp.fontSizeMax = size;
            return tmp;
        }

        private static Button CreateRoundedButton(string name, Transform parent, TMP_FontAsset font, string labelText, float fontSize,
            string spritePath, Vector2 anchorMin, Vector2 anchorMax, out TMP_Text outLabel, Color? textColor = null)
        {
            var rt = CreatePanelBox(name, parent, spritePath, anchorMin, anchorMax);
            var btn = rt.gameObject.AddComponent<Button>();
            rt.gameObject.AddComponent<ButtonPressEffect>();
            outLabel = CreateTMPText("Label", rt, font, labelText, fontSize, FontStyles.Bold, textColor ?? Color.white);
            StretchFull(outLabel.rectTransform, 12, 12, 6, 6);
            return btn;
        }

        private static Image[] CreateStarRow(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
        {
            var rt = CreateUIRect(name, parent, anchorMin, anchorMax);
            var hlg = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.spacing = 8f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            var imgs = new Image[3];
            Sprite empty = LoadSprite($"{ArtUIDir}/ui_star_empty.png");
            for (int i = 0; i < 3; i++)
            {
                var sGo = new GameObject($"Star_{i}", typeof(RectTransform), typeof(Image));
                sGo.transform.SetParent(rt, false);
                var img = sGo.GetComponent<Image>();
                img.sprite = empty;
                img.preserveAspect = true;
                imgs[i] = img;
            }
            return imgs;
        }

        private static LevelSelectionUI CreateLevelSelectionPanel(Transform safeArea, TMP_FontAsset font, LevelSelectButton btnPrefab)
        {
            var overlay = CreateOverlayBackdrop("LevelSelectionPanel", safeArea);
            var card = CreatePanelBox("Card", overlay, $"{ArtUIDir}/ui_panel.png", new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.94f));

            var title = CreateTMPText("Title", card, font, "SELECT LEVEL", 44, FontStyles.Bold, new Color(0.14f, 0.22f, 0.34f, 1f));
            title.rectTransform.anchorMin = new Vector2(0.05f, 0.90f);
            title.rectTransform.anchorMax = new Vector2(0.95f, 0.97f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            var starsText = CreateTMPText("TotalStars", card, font, "STARS: 0 / 150", 28, FontStyles.Bold, new Color(0.85f, 0.56f, 0.08f, 1f));
            starsText.rectTransform.anchorMin = new Vector2(0.05f, 0.84f);
            starsText.rectTransform.anchorMax = new Vector2(0.95f, 0.90f);
            starsText.rectTransform.offsetMin = Vector2.zero;
            starsText.rectTransform.offsetMax = Vector2.zero;

            // Paginated 3x5 Grid Container (15 levels per screen for clear readability)
            var gridGo = CreateUIRect("LevelsGrid", card, new Vector2(0.04f, 0.21f), new Vector2(0.96f, 0.83f));
            var grid = gridGo.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(215f, 175f);
            grid.spacing = new Vector2(26f, 20f);
            grid.padding = new RectOffset(12, 12, 12, 12);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.childAlignment = TextAnchor.UpperCenter;

            // Pagination Bar (< PREV | LEVELS 1-15 (1/4) | NEXT >)
            var prevBtn = CreateRoundedButton("PrevPageButton", card, font, "< PREV", 28, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.06f, 0.115f), new Vector2(0.28f, 0.19f), out _);
            var pageText = CreateTMPText("PageIndicator", card, font, "LEVELS 1-15  (1/4)", 26, FontStyles.Bold, new Color(0.18f, 0.28f, 0.40f, 1f));
            pageText.rectTransform.anchorMin = new Vector2(0.29f, 0.115f);
            pageText.rectTransform.anchorMax = new Vector2(0.71f, 0.19f);
            pageText.rectTransform.offsetMin = Vector2.zero;
            pageText.rectTransform.offsetMax = Vector2.zero;
            var nextBtn = CreateRoundedButton("NextPageButton", card, font, "NEXT >", 28, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.72f, 0.115f), new Vector2(0.94f, 0.19f), out _);

            var closeBtn = CreateRoundedButton("CloseButton", card, font, "BACK", 34, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.25f, 0.025f), new Vector2(0.75f, 0.095f), out _, new Color(0.16f, 0.24f, 0.34f, 1f));

            var ui = overlay.gameObject.AddComponent<LevelSelectionUI>();
            SetPrivateField(ui, "panelRoot", overlay.gameObject);
            SetPrivateField(ui, "gridContainer", gridGo);
            SetPrivateField(ui, "buttonPrefab", btnPrefab);
            SetPrivateField(ui, "closeButton", closeBtn);
            SetPrivateField(ui, "prevPageButton", prevBtn);
            SetPrivateField(ui, "nextPageButton", nextBtn);
            SetPrivateField(ui, "pageIndicatorText", pageText);
            SetPrivateField(ui, "totalStarsText", starsText);
            SetPrivateField(ui, "starFilledSprite", LoadSprite($"{ArtUIDir}/ui_star_filled.png"));
            SetPrivateField(ui, "starEmptySprite", LoadSprite($"{ArtUIDir}/ui_star_empty.png"));
            SetPrivateField(ui, "totalLevels", 50);
            SetPrivateField(ui, "levelsPerPage", 15);
            overlay.gameObject.SetActive(false);
            return ui;
        }

        private static SettingsUI CreateSettingsPanel(Transform safeArea, TMP_FontAsset font)
        {
            var overlay = CreateOverlayBackdrop("SettingsPanel", safeArea);
            var card = CreatePanelBox("Card", overlay, $"{ArtUIDir}/ui_panel.png", new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.78f));

            var title = CreateTMPText("Title", card, font, "SETTINGS", 46, FontStyles.Bold, new Color(0.14f, 0.22f, 0.34f, 1f));
            title.rectTransform.anchorMin = new Vector2(0.08f, 0.84f);
            title.rectTransform.anchorMax = new Vector2(0.92f, 0.96f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            var musicSlider = CreateLabeledSlider("MusicRow", card, font, "MUSIC", new Vector2(0.08f, 0.64f), new Vector2(0.92f, 0.80f), out var musicToggle);
            var sfxSlider = CreateLabeledSlider("SfxRow", card, font, "SOUND FX", new Vector2(0.08f, 0.44f), new Vector2(0.92f, 0.60f), out var sfxToggle);

            var resetBtn = CreateRoundedButton("ResetProgressButton", card, font, "RESET PROGRESS", 30, $"{ArtUIDir}/ui_button_amber.png",
                new Vector2(0.14f, 0.23f), new Vector2(0.86f, 0.35f), out var resetTxt);
            var closeBtn = CreateRoundedButton("CloseButton", card, font, "CLOSE", 34, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.24f, 0.06f), new Vector2(0.76f, 0.18f), out _);

            var ui = overlay.gameObject.AddComponent<SettingsUI>();
            SetPrivateField(ui, "panelRoot", overlay.gameObject);
            SetPrivateField(ui, "musicSlider", musicSlider);
            SetPrivateField(ui, "musicMuteToggle", musicToggle);
            SetPrivateField(ui, "sfxSlider", sfxSlider);
            SetPrivateField(ui, "sfxMuteToggle", sfxToggle);
            SetPrivateField(ui, "resetProgressButton", resetBtn);
            SetPrivateField(ui, "resetStatusText", resetTxt);
            SetPrivateField(ui, "closeButton", closeBtn);
            overlay.gameObject.SetActive(false);
            return ui;
        }

        private static Slider CreateLabeledSlider(string name, Transform parent, TMP_FontAsset font, string title,
            Vector2 anchorMin, Vector2 anchorMax, out Toggle outToggle)
        {
            var row = CreateUIRect(name, parent, anchorMin, anchorMax);
            var lbl = CreateTMPText("Label", row, font, title, 30, FontStyles.Bold, new Color(0.18f, 0.26f, 0.36f, 1f));
            lbl.alignment = TextAlignmentOptions.Left;
            lbl.rectTransform.anchorMin = new Vector2(0f, 0.55f);
            lbl.rectTransform.anchorMax = new Vector2(0.65f, 1f);
            lbl.rectTransform.offsetMin = Vector2.zero;
            lbl.rectTransform.offsetMax = Vector2.zero;

            // Simple Toggle button
            var togGo = CreatePanelBox("EnabledToggle", row, $"{ArtUIDir}/ui_button_primary.png", new Vector2(0.72f, 0.54f), new Vector2(1f, 0.98f));
            outToggle = togGo.gameObject.AddComponent<Toggle>();
            var checkMark = CreateTMPText("CheckText", togGo, font, "ON", 24, FontStyles.Bold, Color.white);
            StretchFull(checkMark.rectTransform, 0, 0, 0, 0);
            outToggle.targetGraphic = togGo.GetComponent<Image>();
            outToggle.graphic = checkMark;
            outToggle.isOn = true;

            // Slider
            var sliderGo = CreateUIRect("Slider", row, new Vector2(0f, 0.08f), new Vector2(1f, 0.44f));
            var slider = sliderGo.gameObject.AddComponent<Slider>();
            var bg = CreatePanelBox("Background", sliderGo, $"{ArtUIDir}/ui_button_neutral.png", new Vector2(0f, 0.25f), new Vector2(1f, 0.75f));
            var fillArea = CreateUIRect("Fill Area", sliderGo, new Vector2(0f, 0.25f), new Vector2(1f, 0.75f));
            var fill = CreatePanelBox("Fill", fillArea, $"{ArtUIDir}/ui_button_blue.png", Vector2.zero, Vector2.one);
            var handleArea = CreateUIRect("Handle Slide Area", sliderGo, Vector2.zero, Vector2.one);
            var handle = CreatePanelBox("Handle", handleArea, $"{ArtUIDir}/ui_button_amber.png", new Vector2(0.5f, 0f), new Vector2(0.5f, 1f));
            handle.sizeDelta = new Vector2(44f, 0f);

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;
            return slider;
        }

        private static TutorialUI CreateTutorialPanel(Transform safeArea, TMP_FontAsset font, GameObject tipBanner, TMP_Text tipText)
        {
            var overlay = CreateOverlayBackdrop("TutorialPanel", safeArea);
            var card = CreatePanelBox("Card", overlay, $"{ArtUIDir}/ui_panel.png", new Vector2(0.08f, 0.28f), new Vector2(0.92f, 0.72f));

            var title = CreateTMPText("StepTitle", card, font, "How to Play", 42, FontStyles.Bold, new Color(0.14f, 0.24f, 0.36f, 1f));
            title.rectTransform.anchorMin = new Vector2(0.08f, 0.72f);
            title.rectTransform.anchorMax = new Vector2(0.92f, 0.92f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            var body = CreateTMPText("StepBody", card, font, "", 32, FontStyles.Normal, new Color(0.22f, 0.32f, 0.44f, 1f));
            body.rectTransform.anchorMin = new Vector2(0.08f, 0.30f);
            body.rectTransform.anchorMax = new Vector2(0.92f, 0.70f);
            body.rectTransform.offsetMin = Vector2.zero;
            body.rectTransform.offsetMax = Vector2.zero;

            var skipBtn = CreateRoundedButton("SkipButton", card, font, "SKIP", 30, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.08f, 0.08f), new Vector2(0.45f, 0.23f), out _, new Color(0.16f, 0.24f, 0.34f, 1f));
            var nextBtn = CreateRoundedButton("NextButton", card, font, "NEXT", 32, $"{ArtUIDir}/ui_button_primary.png",
                new Vector2(0.50f, 0.08f), new Vector2(0.92f, 0.23f), out var nextLabel);

            var ui = overlay.gameObject.AddComponent<TutorialUI>();
            SetPrivateField(ui, "fullTutorialPanel", overlay.gameObject);
            SetPrivateField(ui, "stepTitleText", title);
            SetPrivateField(ui, "stepBodyText", body);
            SetPrivateField(ui, "nextStepButton", nextBtn);
            SetPrivateField(ui, "nextStepButtonLabel", nextLabel);
            SetPrivateField(ui, "skipButton", skipBtn);
            SetPrivateField(ui, "inlineTipBanner", tipBanner);
            SetPrivateField(ui, "inlineTipText", tipText);
            overlay.gameObject.SetActive(false);
            return ui;
        }

        private static PauseUI CreatePausePanel(Transform safeArea, TMP_FontAsset font, LevelManager levelMgr, SettingsUI settingsUI)
        {
            var overlay = CreateOverlayBackdrop("PausePanel", safeArea);
            var card = CreatePanelBox("Card", overlay, $"{ArtUIDir}/ui_panel.png", new Vector2(0.12f, 0.24f), new Vector2(0.88f, 0.76f));

            var title = CreateTMPText("Title", card, font, "PAUSED", 48, FontStyles.Bold, new Color(0.14f, 0.24f, 0.36f, 1f));
            title.rectTransform.anchorMin = new Vector2(0.1f, 0.80f);
            title.rectTransform.anchorMax = new Vector2(0.9f, 0.94f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            var resume = CreateRoundedButton("ResumeButton", card, font, "RESUME", 34, $"{ArtUIDir}/ui_button_primary.png",
                new Vector2(0.14f, 0.60f), new Vector2(0.86f, 0.75f), out _);
            var restart = CreateRoundedButton("RestartButton", card, font, "RESTART", 34, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.14f, 0.42f), new Vector2(0.86f, 0.57f), out _);
            var settings = CreateRoundedButton("SettingsButton", card, font, "SETTINGS", 34, $"{ArtUIDir}/ui_button_amber.png",
                new Vector2(0.14f, 0.24f), new Vector2(0.86f, 0.39f), out _);
            var menu = CreateRoundedButton("MainMenuButton", card, font, "MAIN MENU", 32, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.14f, 0.06f), new Vector2(0.86f, 0.21f), out _, new Color(0.16f, 0.24f, 0.34f, 1f));

            var ui = overlay.gameObject.AddComponent<PauseUI>();
            SetPrivateField(ui, "levelManager", levelMgr);
            SetPrivateField(ui, "panelRoot", overlay.gameObject);
            SetPrivateField(ui, "settingsUI", settingsUI);
            SetPrivateField(ui, "resumeButton", resume);
            SetPrivateField(ui, "restartButton", restart);
            SetPrivateField(ui, "settingsButton", settings);
            SetPrivateField(ui, "mainMenuButton", menu);
            overlay.gameObject.SetActive(false);
            return ui;
        }

        private static LevelCompleteUI CreateLevelCompletePanel(Transform safeArea, TMP_FontAsset font, LevelManager levelMgr)
        {
            var overlay = CreateOverlayBackdrop("LevelCompletePanel", safeArea);
            var card = CreatePanelBox("Card", overlay, $"{ArtUIDir}/ui_panel.png", new Vector2(0.08f, 0.20f), new Vector2(0.92f, 0.80f));

            var title = CreateTMPText("Title", card, font, "LEVEL COMPLETE!", 44, FontStyles.Bold, new Color(0.14f, 0.24f, 0.36f, 1f));
            title.rectTransform.anchorMin = new Vector2(0.08f, 0.80f);
            title.rectTransform.anchorMax = new Vector2(0.92f, 0.94f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            var stars = CreateStarRow("Stars", card, new Vector2(0.16f, 0.56f), new Vector2(0.84f, 0.77f));

            var stats = CreateTMPText("Stats", card, font, "Moves Used: 0", 32, FontStyles.Bold, new Color(0.24f, 0.42f, 0.62f, 1f));
            stats.rectTransform.anchorMin = new Vector2(0.10f, 0.44f);
            stats.rectTransform.anchorMax = new Vector2(0.90f, 0.54f);
            stats.rectTransform.offsetMin = Vector2.zero;
            stats.rectTransform.offsetMax = Vector2.zero;

            var bonusBadge = CreateTMPText("BonusBadge", card, font, "BONUS GEM COLLECTED!", 26, FontStyles.Bold, new Color(0.62f, 0.24f, 0.86f, 1f));
            bonusBadge.rectTransform.anchorMin = new Vector2(0.10f, 0.36f);
            bonusBadge.rectTransform.anchorMax = new Vector2(0.90f, 0.44f);
            bonusBadge.rectTransform.offsetMin = Vector2.zero;
            bonusBadge.rectTransform.offsetMax = Vector2.zero;

            var nextBtn = CreateRoundedButton("NextLevelButton", card, font, "NEXT LEVEL", 38, $"{ArtUIDir}/ui_button_primary.png",
                new Vector2(0.12f, 0.20f), new Vector2(0.88f, 0.34f), out _);
            var replayBtn = CreateRoundedButton("ReplayButton", card, font, "REPLAY", 30, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.12f, 0.05f), new Vector2(0.48f, 0.17f), out _);
            var menuBtn = CreateRoundedButton("MainMenuButton", card, font, "MENU", 30, $"{ArtUIDir}/ui_button_neutral.png",
                new Vector2(0.52f, 0.05f), new Vector2(0.88f, 0.17f), out _, new Color(0.16f, 0.24f, 0.34f, 1f));

            var ui = overlay.gameObject.AddComponent<LevelCompleteUI>();
            SetPrivateField(ui, "levelManager", levelMgr);
            SetPrivateField(ui, "panelRoot", overlay.gameObject);
            SetPrivateField(ui, "titleText", title);
            SetPrivateField(ui, "statsText", stats);
            SetPrivateField(ui, "bonusBadge", bonusBadge.gameObject);
            SetPrivateField(ui, "starIcons", stars);
            SetPrivateField(ui, "starFilledSprite", LoadSprite($"{ArtUIDir}/ui_star_filled.png"));
            SetPrivateField(ui, "starEmptySprite", LoadSprite($"{ArtUIDir}/ui_star_empty.png"));
            SetPrivateField(ui, "nextLevelButton", nextBtn);
            SetPrivateField(ui, "replayButton", replayBtn);
            SetPrivateField(ui, "mainMenuButton", menuBtn);
            overlay.gameObject.SetActive(false);
            return ui;
        }

        private static GameObject CreateOutOfMovesPanel(Transform safeArea, TMP_FontAsset font,
            out Button retryBtn, out Button undoBtn, out Button rewardBtn)
        {
            var overlay = CreateOverlayBackdrop("OutOfMovesPanel", safeArea);
            var card = CreatePanelBox("Card", overlay, $"{ArtUIDir}/ui_panel.png", new Vector2(0.10f, 0.26f), new Vector2(0.90f, 0.74f));

            var title = CreateTMPText("Title", card, font, "OUT OF MOVES!", 44, FontStyles.Bold, new Color(0.82f, 0.22f, 0.20f, 1f));
            title.rectTransform.anchorMin = new Vector2(0.08f, 0.74f);
            title.rectTransform.anchorMax = new Vector2(0.92f, 0.92f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            rewardBtn = CreateRoundedButton("RewardExtraMovesButton", card, font, "WATCH AD: +3 MOVES", 30, $"{ArtUIDir}/ui_button_amber.png",
                new Vector2(0.12f, 0.50f), new Vector2(0.88f, 0.68f), out _);
            undoBtn = CreateRoundedButton("UndoButton", card, font, "UNDO LAST MOVE", 30, $"{ArtUIDir}/ui_button_blue.png",
                new Vector2(0.12f, 0.29f), new Vector2(0.88f, 0.45f), out _);
            retryBtn = CreateRoundedButton("RetryButton", card, font, "RESTART LEVEL", 30, $"{ArtUIDir}/ui_button_primary.png",
                new Vector2(0.12f, 0.08f), new Vector2(0.88f, 0.24f), out _);

            overlay.gameObject.SetActive(false);
            return overlay.gameObject;
        }

        private static RectTransform CreateOverlayBackdrop(string name, Transform parent)
        {
            var rt = CreateUIRect(name, parent, Vector2.zero, Vector2.one);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0.05f, 0.09f, 0.16f, 0.65f);
            return rt;
        }

        private static void StretchFull(RectTransform rt, float left, float right, float bottom, float top)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{ScenesDir}/MainMenu.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/GameScene.unity", true)
            };
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(target, value);
            }
            else
            {
                Debug.LogWarning($"Field '{fieldName}' not found on {target.GetType().Name}");
            }
        }
    }
}
