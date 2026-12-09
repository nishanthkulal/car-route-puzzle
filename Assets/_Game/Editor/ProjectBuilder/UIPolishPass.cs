using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.UI;

namespace CarRoutePuzzle.EditorTools
{
    /// <summary>
    /// Idempotent visual polish applied on top of the scenes ProjectBuilder generates:
    /// consistent button states, popup open animations, typography scale and contrast,
    /// level-select state sprites, ON/OFF settings toggles and a pill-backed toast.
    /// Runs automatically at the end of ProjectBuilder.BuildAll and can be re-run from the menu.
    /// Only restyles existing objects by name; never removes objects or rewires gameplay references.
    /// </summary>
    public static class UIPolishPass
    {
        private const string ArtUIDir = "Assets/_Game/Art/UI";
        private const string ArtSpritesDir = "Assets/_Game/Art/Sprites";
        private const string ArtIconsDir = "Assets/_Game/Art/Icons";
        private const string ArtEffectsDir = "Assets/_Game/Art/Effects";
        private const string ArtParticlesDir = "Assets/_Game/Art/Particles";
        private const string ArtBrandingDir = "Assets/_Game/Art/Branding";
        private const string ArtBgDir = "Assets/_Game/Art/Backgrounds";
        private const string CarPrefab = "Assets/_Game/Prefabs/Vehicle/CarVehicle.prefab";
        private const string LiberationPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        private static TMP_FontAsset _heavyFont;
        private static TMP_FontAsset _bodyFont;

        private enum IconLayout { Inline, Stacked }
        private const string MaterialsDir = "Assets/_Game/Art/Materials";
        private const string ScenesDir = "Assets/_Game/Scenes";
        private const string LevelButtonPrefab = "Assets/_Game/Prefabs/UI/LevelSelectButton.prefab";

        // Art bible palette (matches the existing sprites): navy ink on sky blue, saturated action colours.
        private static readonly Color Ink = new Color(0.137f, 0.220f, 0.325f, 1f);        // #233853 headings
        private static readonly Color InkSoft = new Color(0.290f, 0.400f, 0.530f, 1f);    // #4A6687 body text
        private static readonly Color InkMuted = new Color(0.435f, 0.541f, 0.651f, 1f);   // #6F8AA6 secondary
        private static readonly Color Danger = new Color(0.820f, 0.235f, 0.220f, 1f);     // #D13C38
        private static readonly Color Gem = new Color(0.580f, 0.255f, 0.820f, 1f);        // #9441D1
        private static readonly Color Backdrop = new Color(0.055f, 0.090f, 0.160f, 0.72f);

        private static readonly string[] OverlayNames =
            { "LevelSelectionPanel", "SettingsPanel", "TutorialPanel", "PausePanel", "LevelCompletePanel", "OutOfMovesPanel" };

        [MenuItem("Car Route Puzzle/Apply UI Polish")]
        public static void ApplyFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previous = SceneManager.GetActiveScene().path;
            ApplyAll();
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
        }

        public static void ApplyAll()
        {
            var (heavy, body) = FontAssetBuilder.EnsureBuilt();
            var fallback = Load<TMP_FontAsset>(LiberationPath);
            _heavyFont = heavy != null ? heavy : fallback;
            _bodyFont = body != null ? body : _heavyFont;

            var labelMat = GetOrCreateFontMaterial(_heavyFont, "Label Shadow", new Color(0.05f, 0.12f, 0.2f, 0.32f), -0.9f, 0.25f);
            var titleMat = GetOrCreateFontMaterial(_heavyFont, "Title Shadow", new Color(0.05f, 0.12f, 0.2f, 0.30f), -1.1f, 0.35f);

            PolishLevelButtonPrefab(labelMat);
            PolishCarPrefab();

            var menu = EditorSceneManager.OpenScene($"{ScenesDir}/MainMenu.unity", OpenSceneMode.Single);
            PolishCommon(menu, labelMat, titleMat);
            PolishMainMenu(menu, titleMat);
            EditorSceneManager.MarkSceneDirty(menu);
            EditorSceneManager.SaveScene(menu);

            var game = EditorSceneManager.OpenScene($"{ScenesDir}/GameScene.unity", OpenSceneMode.Single);
            PolishCommon(game, labelMat, titleMat);
            PolishGameScene(game, labelMat);
            EditorSceneManager.MarkSceneDirty(game);
            EditorSceneManager.SaveScene(game);

            ProjectBuilder.ApplyAppIcon();
            AssetDatabase.SaveAssets();
            Debug.Log("[UIPolishPass] UI polish applied to MainMenu, GameScene, LevelSelectButton and CarVehicle prefabs.");
        }

        // ---------------------------------------------------------------- typography

        /// <summary>
        /// Heavy (Nunito Sans ExtraBold) for headings, buttons and HUD; body (SemiBold) for running text.
        /// Faux bold is cleared because the ExtraBold face is already heavy. Stable across re-runs.
        /// </summary>
        private static void ApplyFonts(System.Collections.Generic.IEnumerable<TMP_Text> texts)
        {
            foreach (var t in texts)
            {
                bool heavy = t.font == _heavyFont || (t.font != _bodyFont && (t.fontStyle & FontStyles.Bold) != 0);
                var target = heavy ? _heavyFont : _bodyFont;
                if (t.font != target) t.font = target;
                t.fontSharedMaterial = target.material;
                t.fontStyle &= ~FontStyles.Bold;
            }
        }

        // ---------------------------------------------------------------- shared

        private static void PolishCommon(Scene scene, Material labelMat, Material titleMat)
        {
            ApplyFonts(AllInScene<TMP_Text>(scene));
            foreach (var btn in AllInScene<Button>(scene)) StyleButton(btn, labelMat);
            foreach (var tog in AllInScene<Toggle>(scene)) StyleSelectable(tog);
            foreach (var slider in AllInScene<Slider>(scene)) StyleSelectable(slider);

            foreach (string overlayName in OverlayNames)
            {
                var overlay = FindInScene(scene, overlayName);
                if (overlay == null) continue;

                var backdrop = overlay.GetComponent<Image>();
                if (backdrop != null) backdrop.color = Backdrop;

                var anim = GetOrAdd<UIPanelAnimator>(overlay.gameObject);
                var card = overlay.Find("Card") as RectTransform;
                var so = new SerializedObject(anim);
                so.FindProperty("card").objectReferenceValue = card;
                so.FindProperty("backdrop").objectReferenceValue = backdrop;
                so.ApplyModifiedPropertiesWithoutUndo();

                var title = card != null ? card.Find("Title") ?? card.Find("StepTitle") : null;
                if (title != null && title.TryGetComponent<TMP_Text>(out var titleText))
                {
                    // Amber ribbon behind every popup title (red-orange for the fail state).
                    Color tint = overlayName == "OutOfMovesPanel" ? new Color(1f, 0.56f, 0.52f, 1f) : Color.white;
                    float? center = overlayName == "LevelCompletePanel" ? 0.895f : (float?)null;
                    AddTitleRibbon(card, (RectTransform)title, tint, center);
                    titleText.fontSize = 50f;
                    titleText.fontSizeMax = 50f;
                    titleText.fontSizeMin = 28f;
                    titleText.enableAutoSizing = true;
                    titleText.characterSpacing = 2f;
                    titleText.color = Color.white;
                    titleText.fontSharedMaterial = titleMat;
                }
            }

            // Settings exists in both scenes.
            var settings = AllInScene<SettingsUI>(scene).FirstOrDefault();
            if (settings != null) PolishSettings(settings);

            var levelSelect = AllInScene<LevelSelectionUI>(scene).FirstOrDefault();
            if (levelSelect != null) PolishLevelSelect(levelSelect);
        }

        private static void StyleSelectable(Selectable s)
        {
            var c = s.colors;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(0.96f, 0.97f, 1f, 1f);
            c.pressedColor = new Color(0.84f, 0.86f, 0.90f, 1f);
            c.selectedColor = Color.white;
            c.disabledColor = new Color(0.80f, 0.83f, 0.87f, 0.55f);
            c.colorMultiplier = 1f;
            c.fadeDuration = 0.08f;
            s.colors = c;
            s.transition = Selectable.Transition.ColorTint;
            // No keyboard/gamepad navigation in a touch-first puzzle: avoids buttons sticking in a "selected" tint.
            var nav = s.navigation;
            nav.mode = Navigation.Mode.None;
            s.navigation = nav;
        }

        private static void StyleButton(Button btn, Material labelMat)
        {
            StyleSelectable(btn);
            GetOrAdd<ButtonPressEffect>(btn.gameObject);
            GetOrAdd<DisabledStateFader>(btn.gameObject);

            var label = btn.transform.Find("Label");
            if (label == null || !label.TryGetComponent<TMP_Text>(out var tmp)) return;

            tmp.characterSpacing = 3f;
            // Bump small labels for legibility; keep autosize as a safety net for long localised strings.
            tmp.fontSizeMax = Mathf.Max(tmp.fontSizeMax, 32f);
            tmp.fontSize = tmp.fontSizeMax;
            tmp.fontSizeMin = Mathf.Max(20f, tmp.fontSizeMin);

            bool whiteLabel = tmp.color.r > 0.9f && tmp.color.g > 0.9f && tmp.color.b > 0.9f;
            if (whiteLabel) tmp.fontSharedMaterial = labelMat;
            else if (tmp.color.r < 0.5f) tmp.color = Ink; // dark labels on neutral buttons
        }

        private static void PolishSettings(SettingsUI settings)
        {
            var so = new SerializedObject(settings);
            so.FindProperty("toggleOnSprite").objectReferenceValue = Load<Sprite>($"{ArtUIDir}/ui_button_primary.png");
            so.FindProperty("toggleOffSprite").objectReferenceValue = Load<Sprite>($"{ArtUIDir}/ui_button_neutral.png");
            so.ApplyModifiedPropertiesWithoutUndo();

            foreach (var tog in settings.GetComponentsInChildren<Toggle>(true))
            {
                // The toggle used its "ON" text as the checkmark graphic, so switching off left an empty green box.
                // SettingsUI now drives the ON/OFF label and background itself.
                tog.graphic = null;
                var label = tog.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    label.fontSize = label.fontSizeMax = 30f;
                    label.characterSpacing = 3f;
                }
            }

            AddIcon(settings.transform.Find("Card/CloseButton"), "icon_close", IconLayout.Inline);
            AddIcon(settings.transform.Find("Card/ResetProgressButton"), "icon_restart", IconLayout.Inline);

            foreach (var row in new[] { "MusicRow", "SfxRow" })
            {
                var lbl = settings.transform.Find($"Card/{row}/Label");
                if (lbl != null && lbl.TryGetComponent<TMP_Text>(out var t))
                {
                    t.fontSize = t.fontSizeMax = 34f;
                    t.color = Ink;
                    t.characterSpacing = 3f;
                }
            }
        }

        private static void PolishLevelSelect(LevelSelectionUI ui)
        {
            var grid = ui.transform.Find("Card/LevelsGrid");
            if (grid != null && grid.TryGetComponent<GridLayoutGroup>(out var g))
            {
                g.spacing = new Vector2(22f, 22f);
                g.padding = new RectOffset(10, 10, 10, 10);
                g.childAlignment = TextAnchor.UpperCenter;
            }

            SetText(ui.transform, "Card/TotalStars", 34f, new Color(0.85f, 0.52f, 0.06f, 1f));
            SetText(ui.transform, "Card/PageIndicator", 30f, InkSoft);
            AddIcon(ui.transform.Find("Card/CloseButton"), "icon_close", IconLayout.Inline);
        }

        private static void PolishLevelButtonPrefab(Material labelMat)
        {
            var root = PrefabUtility.LoadPrefabContents(LevelButtonPrefab);
            try
            {
                var comp = root.GetComponent<LevelSelectButton>();
                var so = new SerializedObject(comp);
                so.FindProperty("completedSprite").objectReferenceValue = Load<Sprite>($"{ArtUIDir}/ui_button_primary.png");
                so.FindProperty("openSprite").objectReferenceValue = Load<Sprite>($"{ArtUIDir}/ui_button_blue.png");
                so.FindProperty("currentSprite").objectReferenceValue = Load<Sprite>($"{ArtUIDir}/ui_button_amber.png");
                so.FindProperty("lockedSprite").objectReferenceValue = Load<Sprite>($"{ArtUIDir}/ui_button_neutral.png");
                so.ApplyModifiedPropertiesWithoutUndo();

                ApplyFonts(root.GetComponentsInChildren<TMP_Text>(true));
                if (root.TryGetComponent<Button>(out var btn)) StyleSelectable(btn);

                var number = root.transform.Find("LevelNumber");
                if (number != null && number.TryGetComponent<TMP_Text>(out var t))
                {
                    t.fontSize = t.fontSizeMax = 56f;
                    t.enableAutoSizing = true;
                    t.fontSizeMin = 28f;
                    t.fontSharedMaterial = labelMat;
                }

                var lockIcon = root.transform.Find("LockIcon");
                if (lockIcon != null && lockIcon.TryGetComponent<Image>(out var lockImg))
                {
                    lockImg.color = new Color(0.55f, 0.62f, 0.72f, 1f);
                }

                var pulse = GetOrAdd<UIIdleMotion>(root);
                var pso = new SerializedObject(pulse);
                pso.FindProperty("mode").enumValueIndex = (int)UIIdleMotion.Mode.Pulse;
                pso.FindProperty("amplitude").floatValue = 0.05f;
                pso.FindProperty("period").floatValue = 1.4f;
                pso.ApplyModifiedPropertiesWithoutUndo();
                pulse.enabled = false; // LevelSelectButton enables it only for the current level

                PrefabUtility.SaveAsPrefabAsset(root, LevelButtonPrefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // ---------------------------------------------------------------- main menu

        private static void PolishMainMenu(Scene scene, Material titleMat)
        {
            var safe = FindInScene(scene, "SafeAreaContainer");
            if (safe == null) return;

            // Illustrated sky + skyline, scaled to cover any aspect without stretching.
            var bg = safe.parent.Find("Background");
            if (bg != null && bg.TryGetComponent<Image>(out var bgImg))
            {
                var sky = Load<Sprite>($"{ArtBgDir}/bg_menu_skyline.png");
                if (sky != null)
                {
                    bgImg.sprite = sky;
                    bgImg.color = Color.white;
                    var fit = GetOrAdd<AspectRatioFitter>(bg.gameObject);
                    fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                    fit.aspectRatio = sky.rect.width / sky.rect.height;
                }
            }

            // Logo emblem above the wordmark, with a slow float.
            var logoSprite = Load<Sprite>($"{ArtBrandingDir}/logo_emblem.png");
            if (logoSprite != null)
            {
                var logo = safe.Find("LogoEmblem") as RectTransform;
                if (logo == null)
                {
                    logo = new GameObject("LogoEmblem", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                    logo.SetParent(safe, false);
                }
                var titleBoxT = safe.Find("TitleBox");
                if (titleBoxT != null) logo.SetSiblingIndex(titleBoxT.GetSiblingIndex());
                logo.anchorMin = logo.anchorMax = new Vector2(0.5f, 0.885f);
                logo.pivot = new Vector2(0.5f, 0.5f);
                logo.sizeDelta = new Vector2(290f, 290f);
                logo.anchoredPosition = Vector2.zero;
                var li = logo.GetComponent<Image>();
                li.sprite = logoSprite;
                li.preserveAspect = true;
                li.raycastTarget = false;
                IsolateCanvas(logo.gameObject, false);
                var bob = GetOrAdd<UIIdleMotion>(logo.gameObject);
                var bso = new SerializedObject(bob);
                bso.FindProperty("mode").enumValueIndex = (int)UIIdleMotion.Mode.Bob;
                bso.FindProperty("amplitude").floatValue = 7f;
                bso.FindProperty("period").floatValue = 2.8f;
                bso.ApplyModifiedPropertiesWithoutUndo();
            }

            var titleBox = safe.Find("TitleBox") as RectTransform;
            if (titleBox != null)
            {
                titleBox.anchorMin = new Vector2(0.06f, 0.635f);
                titleBox.anchorMax = new Vector2(0.94f, 0.80f);
                titleBox.offsetMin = titleBox.offsetMax = Vector2.zero;
            }

            var title = safe.Find("TitleBox/Title");
            if (title != null && title.TryGetComponent<TMP_Text>(out var tt))
            {
                var r = tt.rectTransform;
                r.anchorMin = new Vector2(0f, 0.26f);
                r.anchorMax = Vector2.one;
                r.offsetMin = r.offsetMax = Vector2.zero;
                tt.fontSize = tt.fontSizeMax = 104f;
                tt.color = Ink;
                tt.characterSpacing = 2f;
                tt.lineSpacing = -22f;
                tt.fontSharedMaterial = titleMat;
            }
            var sub = safe.Find("TitleBox/Subtitle");
            if (sub != null && sub.TryGetComponent<TMP_Text>(out var st))
            {
                st.fontSize = st.fontSizeMax = 32f;
                st.color = InkSoft;
                st.characterSpacing = 10f;
            }

            AddIcon(safe.Find("PlayButton"), "icon_play", IconLayout.Inline);
            AddIcon(safe.Find("LevelSelectButton"), "icon_levels", IconLayout.Inline);
            AddIcon(safe.Find("SettingsButton"), "icon_settings", IconLayout.Inline);
            var sfxIcon = AddIcon(safe.Find("SoundToggle"), "icon_sound_on", IconLayout.Inline);
            var musicIcon = AddIcon(safe.Find("MusicToggle"), "icon_music_on", IconLayout.Inline);
            AddIcon(safe.Find("ExitButton"), "icon_close", IconLayout.Inline, Danger);

            var menuUI = AllInScene<MainMenuUI>(scene).FirstOrDefault();
            if (menuUI != null)
            {
                var mso = new SerializedObject(menuUI);
                mso.FindProperty("soundToggleIcon").objectReferenceValue = sfxIcon;
                mso.FindProperty("soundOnSprite").objectReferenceValue = Load<Sprite>($"{ArtIconsDir}/icon_sound_on.png");
                mso.FindProperty("soundOffSprite").objectReferenceValue = Load<Sprite>($"{ArtIconsDir}/icon_sound_off.png");
                mso.FindProperty("musicToggleIcon").objectReferenceValue = musicIcon;
                mso.FindProperty("musicOnSprite").objectReferenceValue = Load<Sprite>($"{ArtIconsDir}/icon_music_on.png");
                mso.FindProperty("musicOffSprite").objectReferenceValue = Load<Sprite>($"{ArtIconsDir}/icon_music_off.png");
                mso.ApplyModifiedPropertiesWithoutUndo();
            }

            var hero = safe.Find("HeroCar") as RectTransform;
            if (hero != null)
            {
                // A road strip built from the in-game road tile gives the hero car a place to sit
                // and ties the title screen to the board art.
                var road = safe.Find("HeroRoad") as RectTransform;
                if (road == null)
                {
                    var go = new GameObject("HeroRoad", typeof(RectTransform), typeof(Image));
                    road = go.GetComponent<RectTransform>();
                    road.SetParent(safe, false);
                }
                // Road directly under the car (stable on re-runs).
                road.SetSiblingIndex(hero.GetSiblingIndex());
                hero.SetSiblingIndex(road.GetSiblingIndex() + 1);
                road.anchorMin = new Vector2(-0.02f, 0.515f);
                road.anchorMax = new Vector2(1.02f, 0.625f);
                road.offsetMin = road.offsetMax = Vector2.zero;
                var roadImg = road.GetComponent<Image>();
                roadImg.sprite = Load<Sprite>($"{ArtSpritesDir}/road_straight_h.png");
                roadImg.type = Image.Type.Tiled;
                roadImg.pixelsPerUnitMultiplier = 0.48f;
                roadImg.raycastTarget = false;

                hero.anchorMin = new Vector2(0.36f, 0.515f);
                hero.anchorMax = new Vector2(0.64f, 0.625f);
                hero.offsetMin = hero.offsetMax = Vector2.zero;
                IsolateCanvas(hero.gameObject, false);
                var bob = GetOrAdd<UIIdleMotion>(hero.gameObject);
                var so = new SerializedObject(bob);
                so.FindProperty("mode").enumValueIndex = (int)UIIdleMotion.Mode.Drive;
                so.FindProperty("amplitude").floatValue = 2f;   // engine rumble while driving
                so.FindProperty("period").floatValue = 0.3f;
                so.FindProperty("driveSpeed").floatValue = 260f; // crosses the screen in ~5 s, then loops
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var play = safe.Find("PlayButton");
            if (play != null)
            {
                AddPulse(play.gameObject, 0.025f, 1.8f);
                var lbl = play.Find("Label");
                if (lbl != null && lbl.TryGetComponent<TMP_Text>(out var pl))
                {
                    pl.fontSize = pl.fontSizeMax = 60f;
                    pl.lineSpacing = -18f;
                    pl.characterSpacing = 6f;
                }
            }

            foreach (string n in new[] { "SoundToggle", "MusicToggle", "ExitButton" })
            {
                var lbl = safe.Find($"{n}/Label");
                if (lbl != null && lbl.TryGetComponent<TMP_Text>(out var t))
                {
                    t.fontSize = t.fontSizeMax = 28f;
                    t.color = n == "ExitButton" ? Danger : Ink;
                }
            }
        }

        // ---------------------------------------------------------------- game scene

        private static void PolishGameScene(Scene scene, Material labelMat)
        {
            var safe = FindInScene(scene, "SafeAreaContainer");
            if (safe == null) return;

            AddWorldBackground(scene);

            // Bottom action bar: icon over a short label.
            AddIcon(safe.Find("UndoButton"), "icon_undo", IconLayout.Stacked);
            AddIcon(safe.Find("HintButton"), "icon_hint", IconLayout.Stacked);
            AddIcon(safe.Find("RestartButton"), "icon_restart", IconLayout.Stacked);
            AddIcon(safe.Find("PauseButton"), "icon_pause", IconLayout.Stacked);

            var pause = FindInScene(scene, "PausePanel");
            if (pause != null)
            {
                AddIcon(pause.Find("Card/ResumeButton"), "icon_play", IconLayout.Inline);
                AddIcon(pause.Find("Card/RestartButton"), "icon_restart", IconLayout.Inline);
                AddIcon(pause.Find("Card/SettingsButton"), "icon_settings", IconLayout.Inline);
                AddIcon(pause.Find("Card/MainMenuButton"), "icon_home", IconLayout.Inline);
            }

            var tut = FindInScene(scene, "TutorialPanel");
            if (tut != null) AddIcon(tut.Find("Card/NextButton"), "icon_next", IconLayout.Inline);

            var oomPanel = FindInScene(scene, "OutOfMovesPanel");
            if (oomPanel != null)
            {
                AddIcon(oomPanel.Find("Card/RewardExtraMovesButton"), "icon_video_ad", IconLayout.Inline);
                AddIcon(oomPanel.Find("Card/UndoButton"), "icon_undo", IconLayout.Inline);
                AddIcon(oomPanel.Find("Card/RetryButton"), "icon_restart", IconLayout.Inline);
            }

            var completePanel = FindInScene(scene, "LevelCompletePanel");
            if (completePanel != null) PolishLevelCompleteFx(completePanel);

            SetText(safe, "TopHUD/LevelTitle", 40f, Ink);
            SetText(safe, "TopHUD/MoveCounter", 32f, null);
            var tip = SetText(safe, "TipBanner/TipText", 28f, InkSoft);
            if (tip != null) tip.fontSizeMin = 20f;

            // Toast: wrap the text in a navy pill with a CanvasGroup so it reads over the sky background and can fade.
            var toastText = safe.Find("ToastText") ?? safe.Find("ToastPill/ToastText");
            if (toastText != null && toastText.TryGetComponent<TMP_Text>(out var toastTmp))
            {
                var pill = safe.Find("ToastPill") as RectTransform;
                if (pill == null)
                {
                    var go = new GameObject("ToastPill", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
                    pill = go.GetComponent<RectTransform>();
                    pill.SetParent(safe, false);
                    pill.SetSiblingIndex(toastText.GetSiblingIndex());
                    toastText.SetParent(pill, false);
                }
                pill.anchorMin = new Vector2(0.14f, 0.178f);
                pill.anchorMax = new Vector2(0.86f, 0.232f);
                pill.offsetMin = pill.offsetMax = Vector2.zero;
                var pillImg = pill.GetComponent<Image>();
                pillImg.sprite = Load<Sprite>($"{ArtUIDir}/ui_button_neutral.png");
                pillImg.type = Image.Type.Sliced;
                pillImg.color = new Color(0.16f, 0.24f, 0.36f, 0.94f);
                pillImg.raycastTarget = false;
                var cg = pill.GetComponent<CanvasGroup>();
                cg.blocksRaycasts = false;
                cg.interactable = false;

                var trt = toastTmp.rectTransform;
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.offsetMin = new Vector2(20f, 4f);
                trt.offsetMax = new Vector2(-20f, -4f);
                toastTmp.color = Color.white;
                toastTmp.fontSize = toastTmp.fontSizeMax = 30f;
                toastTmp.raycastTarget = false;
                toastText.gameObject.SetActive(true);
                pill.gameObject.SetActive(false);

                var gameplayUI = AllInScene<GameplayUI>(scene).FirstOrDefault();
                if (gameplayUI != null)
                {
                    var so = new SerializedObject(gameplayUI);
                    so.FindProperty("statusToastGroup").objectReferenceValue = cg;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            // Banner strip: quieter tone so it does not compete with the action buttons.
            var banner = safe.Find("AdMobBannerArea");
            if (banner != null && banner.TryGetComponent<Image>(out var bannerImg))
            {
                bannerImg.color = new Color(0.20f, 0.27f, 0.36f, 0.9f);
                SetText(banner, "BannerLabel", 22f, new Color(0.72f, 0.79f, 0.87f, 1f));
            }

            // Popups
            var complete = FindInScene(scene, "LevelCompletePanel");
            if (complete != null)
            {
                var title = complete.Find("Card/Title");
                if (title != null && title.TryGetComponent<TMP_Text>(out var t))
                {
                    t.fontSize = t.fontSizeMax = 58f;
                }
                SetText(complete, "Card/Stats", 34f, Ink);
                SetText(complete, "Card/BonusBadge", 30f, Gem);
                var next = complete.Find("Card/NextLevelButton");
                if (next != null) AddPulse(next.gameObject, 0.03f, 1.5f);
                AddIcon(next, "icon_next", IconLayout.Inline);
                AddIcon(complete.Find("Card/ReplayButton"), "icon_restart", IconLayout.Inline);
                AddIcon(complete.Find("Card/MainMenuButton"), "icon_home", IconLayout.Inline);
            }

            var tutorial = FindInScene(scene, "TutorialPanel");
            if (tutorial != null) SetText(tutorial, "Card/StepBody", 34f, InkSoft);
        }

        // ---------------------------------------------------------------- art integration

        /// <summary>
        /// Adds (or updates) an "Icon" child on a button. Inline: icon on the left of the label.
        /// Stacked: icon above a small label (compact HUD buttons). White glyphs are tinted ink on light buttons.
        /// </summary>
        private static Image AddIcon(Transform button, string iconName, IconLayout layout, Color? tint = null)
        {
            if (button == null) return null;
            var sprite = Load<Sprite>($"{ArtIconsDir}/{iconName}.png");
            if (sprite == null) return null;

            var label = button.Find("Label") as RectTransform;
            var labelText = label != null ? label.GetComponent<TMP_Text>() : null;
            bool darkLabel = labelText != null && labelText.color.r < 0.5f;

            var icon = button.Find("Icon") as RectTransform;
            if (icon == null)
            {
                icon = new GameObject("Icon", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                icon.SetParent(button, false);
            }
            icon.SetAsFirstSibling();
            var img = icon.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = tint ?? (darkLabel ? Ink : Color.white);

            Vector2 size = RefSize((RectTransform)button);
            float h = size.y, w = size.x;

            if (layout == IconLayout.Stacked)
            {
                float s = Mathf.Round(h * 0.5f);
                icon.anchorMin = icon.anchorMax = new Vector2(0.5f, 1f);
                icon.pivot = new Vector2(0.5f, 1f);
                icon.sizeDelta = new Vector2(s, s);
                icon.anchoredPosition = new Vector2(0f, -h * 0.1f);
                if (label != null)
                {
                    label.anchorMin = Vector2.zero;
                    label.anchorMax = new Vector2(1f, 0.38f);
                    label.offsetMin = new Vector2(6f, 6f);
                    label.offsetMax = new Vector2(-6f, 0f);
                    labelText.fontSize = labelText.fontSizeMax = 24f;
                    labelText.fontSizeMin = 16f;
                    labelText.characterSpacing = 2f;
                }
            }
            else
            {
                float s = Mathf.Round(Mathf.Clamp(h * 0.48f, 40f, 84f));
                bool wide = w / h > 3.2f;
                float pad = Mathf.Round(wide ? h * 0.32f : h * 0.2f);
                icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f);
                icon.pivot = new Vector2(0f, 0.5f);
                icon.sizeDelta = new Vector2(s, s);
                icon.anchoredPosition = new Vector2(pad, 0f);
                if (label != null)
                {
                    float left = pad + s + 8f;
                    label.anchorMin = Vector2.zero;
                    label.anchorMax = Vector2.one;
                    // Wide buttons keep the label centred on the button; narrow ones use the space right of the icon.
                    label.offsetMin = new Vector2(left, 6f);
                    label.offsetMax = new Vector2(wide ? -left : -12f, -6f);
                }
            }
            return img;
        }

        /// <summary>Puts the amber ribbon behind a popup title and fits the title onto its band.</summary>
        private static void AddTitleRibbon(Transform card, RectTransform title, Color tint, float? centerOverride)
        {
            var sprite = Load<Sprite>($"{ArtUIDir}/ui_popup_ribbon.png");
            if (sprite == null) return;
            const float H = 184f; // band (the opaque middle ~47%) is ~86 units tall

            float c = centerOverride ?? (title.anchorMin.y + title.anchorMax.y) * 0.5f;
            var ribbon = card.Find("TitleRibbon") as RectTransform;
            if (ribbon == null)
            {
                ribbon = new GameObject("TitleRibbon", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                ribbon.SetParent(card, false);
            }
            // Ribbon directly behind the title (stable on re-runs).
            ribbon.SetSiblingIndex(title.GetSiblingIndex());
            title.SetSiblingIndex(ribbon.GetSiblingIndex() + 1);
            ribbon.anchorMin = new Vector2(-0.045f, c);
            ribbon.anchorMax = new Vector2(1.045f, c);
            ribbon.pivot = new Vector2(0.5f, 0.5f);
            ribbon.sizeDelta = new Vector2(0f, H);
            ribbon.anchoredPosition = Vector2.zero;
            var img = ribbon.GetComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.fillCenter = true;
            img.pixelsPerUnitMultiplier = 100f / H; // keeps the folded tails in proportion with the band height
            img.color = tint;
            img.raycastTarget = false;

            title.anchorMin = new Vector2(0.1f, c);
            title.anchorMax = new Vector2(0.9f, c);
            title.pivot = new Vector2(0.5f, 0.5f);
            title.sizeDelta = new Vector2(0f, H * 0.5f);
            title.anchoredPosition = new Vector2(0f, H * 0.02f);
        }

        private static void PolishLevelCompleteFx(Transform panel)
        {
            var card = panel.Find("Card");
            if (card == null) return;

            // Level line under the ribbon headline.
            var subT = card.Find("Subtitle") as RectTransform;
            if (subT == null)
            {
                var go = new GameObject("Subtitle", typeof(RectTransform));
                subT = go.GetComponent<RectTransform>();
                subT.SetParent(card, false);
                go.AddComponent<TextMeshProUGUI>();
            }
            subT.anchorMin = new Vector2(0.1f, 0.78f);
            subT.anchorMax = new Vector2(0.9f, 0.832f);
            subT.offsetMin = subT.offsetMax = Vector2.zero;
            var sub = subT.GetComponent<TMP_Text>();
            sub.font = _heavyFont;
            sub.fontSharedMaterial = _heavyFont.material;
            sub.text = "LEVEL 1 COMPLETE";
            sub.alignment = TextAlignmentOptions.Center;
            sub.enableAutoSizing = true;
            sub.fontSizeMin = 20f;
            sub.fontSize = sub.fontSizeMax = 30f;
            sub.characterSpacing = 4f;
            sub.color = InkMuted;
            sub.raycastTarget = false;
            var ui = panel.GetComponent<LevelCompleteUI>();
            if (ui != null)
            {
                var so = new SerializedObject(ui);
                so.FindProperty("subtitleText").objectReferenceValue = sub;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            // Slowly turning star burst behind the earned stars.
            var stars = card.Find("Stars") as RectTransform;
            var burstSprite = Load<Sprite>($"{ArtEffectsDir}/fx_star_burst.png");
            if (stars != null && burstSprite != null)
            {
                var burst = card.Find("StarBurst") as RectTransform;
                if (burst == null)
                {
                    burst = new GameObject("StarBurst", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                    burst.SetParent(card, false);
                }
                burst.SetSiblingIndex(stars.GetSiblingIndex());
                stars.SetSiblingIndex(burst.GetSiblingIndex() + 1);
                float cy = (stars.anchorMin.y + stars.anchorMax.y) * 0.5f;
                burst.anchorMin = burst.anchorMax = new Vector2(0.5f, cy);
                burst.pivot = new Vector2(0.5f, 0.5f);
                burst.sizeDelta = new Vector2(440f, 440f);
                burst.anchoredPosition = Vector2.zero;
                var bi = burst.GetComponent<Image>();
                bi.sprite = burstSprite;
                bi.preserveAspect = true;
                bi.raycastTarget = false;
                bi.color = new Color(1f, 1f, 1f, 0.85f);
                IsolateCanvas(burst.gameObject, false);
                var spin = GetOrAdd<UIIdleMotion>(burst.gameObject);
                var sso = new SerializedObject(spin);
                sso.FindProperty("mode").enumValueIndex = (int)UIIdleMotion.Mode.Spin;
                sso.FindProperty("amplitude").floatValue = 16f; // degrees per second
                sso.ApplyModifiedPropertiesWithoutUndo();
            }

            // Confetti shower over the popup each time it opens.
            var pieces = new[] { "strip", "dot", "curl", "star" }
                .Select(n => Load<Sprite>($"{ArtEffectsDir}/fx_confetti_{n}.png")).Where(s => s != null).ToArray();
            if (pieces.Length > 0)
            {
                var conf = panel.Find("Confetti") as RectTransform;
                if (conf == null)
                {
                    conf = new GameObject("Confetti", typeof(RectTransform)).GetComponent<RectTransform>();
                    conf.SetParent(panel, false);
                }
                conf.SetAsLastSibling();
                conf.anchorMin = Vector2.zero;
                conf.anchorMax = Vector2.one;
                conf.offsetMin = conf.offsetMax = Vector2.zero;
                IsolateCanvas(conf.gameObject, false);
                var burstComp = GetOrAdd<UIConfettiBurst>(conf.gameObject);
                var cso = new SerializedObject(burstComp);
                var arr = cso.FindProperty("pieces");
                arr.arraySize = pieces.Length;
                for (int i = 0; i < pieces.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = pieces[i];
                cso.FindProperty("pieceSize").floatValue = 70f; // sprites have ~30% margin around the shape
                cso.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        /// <summary>Soft tiled-road backdrop behind the board: a camera-child sprite that always covers the view.</summary>
        private static void AddWorldBackground(Scene scene)
        {
            var sprite = Load<Sprite>($"{ArtBgDir}/bg_gameplay_soft.png");
            var camT = FindInScene(scene, "Main Camera");
            if (sprite == null || camT == null || !camT.TryGetComponent<Camera>(out var cam)) return;

            var bgT = camT.Find("WorldBackground");
            if (bgT == null)
            {
                bgT = new GameObject("WorldBackground", typeof(SpriteRenderer)).transform;
                bgT.SetParent(camT, false);
            }
            bgT.localPosition = new Vector3(0f, 0f, 20f);
            var sr = bgT.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = -100;
            var fitter = GetOrAdd<Gameplay.CameraBackgroundFitter>(bgT.gameObject);
            var so = new SerializedObject(fitter);
            so.FindProperty("targetCamera").objectReferenceValue = cam;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Car particles use the generated soft glow (drive trail) and four-point sparkle (arrival).</summary>
        private static void PolishCarPrefab()
        {
            var baseMat = Load<Material>($"{MaterialsDir}/CarParticleMat.mat");
            var glowTex = Load<Texture2D>($"{ArtParticlesDir}/fx_glow_soft.png");
            var sparkleTex = Load<Texture2D>($"{ArtParticlesDir}/fx_sparkle.png");
            if (baseMat == null || glowTex == null || sparkleTex == null) return;

            var glowMat = GetOrCreateParticleMaterial(baseMat, "FxGlowMat", glowTex);
            var sparkleMat = GetOrCreateParticleMaterial(baseMat, "FxSparkleMat", sparkleTex);

            var root = PrefabUtility.LoadPrefabContents(CarPrefab);
            try
            {
                var dust = root.transform.Find("DriveDust");
                if (dust != null && dust.TryGetComponent<ParticleSystem>(out var dps))
                {
                    dps.GetComponent<ParticleSystemRenderer>().sharedMaterial = glowMat;
                    var m = dps.main;
                    m.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.28f);
                    m.startColor = new Color(1f, 1f, 1f, 0.6f);
                }
                var arrive = root.transform.Find("ArrivalSparkle");
                if (arrive != null && arrive.TryGetComponent<ParticleSystem>(out var aps))
                {
                    aps.GetComponent<ParticleSystemRenderer>().sharedMaterial = sparkleMat;
                    var m = aps.main;
                    m.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.42f);
                    m.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                    m.startLifetime = 0.6f;
                    var em = aps.emission;
                    em.SetBursts(new[] { new ParticleSystem.Burst(0f, 22) });
                    var sol = aps.sizeOverLifetime;
                    sol.enabled = true;
                    sol.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                        new Keyframe(0f, 0.4f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0.2f)));
                }
                PrefabUtility.SaveAsPrefabAsset(root, CarPrefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static Material GetOrCreateParticleMaterial(Material source, string name, Texture2D tex)
        {
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = Load<Material>(path);
            if (mat == null)
            {
                mat = new Material(source) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Size of a RectTransform in reference canvas units (1080x1920), computed from anchors only.</summary>
        private static Vector2 RefSize(RectTransform rt)
        {
            if (rt == null) return Vector2.zero;
            if (rt.GetComponent<CanvasScaler>() != null) return new Vector2(1080f, 1920f);
            var parent = rt.parent as RectTransform;
            Vector2 p = parent != null ? RefSize(parent) : new Vector2(1080f, 1920f);
            return Vector2.Scale(p, rt.anchorMax - rt.anchorMin) + rt.sizeDelta;
        }

        // ---------------------------------------------------------------- helpers

        /// <summary>
        /// Continuously animated elements get their own nested Canvas so their per-frame transform changes
        /// re-batch only that small canvas instead of the whole screen. Buttons keep receiving clicks via
        /// the nested GraphicRaycaster.
        /// </summary>
        private static void IsolateCanvas(GameObject go, bool interactive)
        {
            var c = GetOrAdd<Canvas>(go);
            c.overrideSorting = false;
            if (interactive) GetOrAdd<GraphicRaycaster>(go);
        }

        private static void AddPulse(GameObject go, float amplitude, float period)
        {
            IsolateCanvas(go, go.GetComponent<Selectable>() != null);
            var pulse = GetOrAdd<UIIdleMotion>(go);
            var so = new SerializedObject(pulse);
            so.FindProperty("mode").enumValueIndex = (int)UIIdleMotion.Mode.Pulse;
            so.FindProperty("amplitude").floatValue = amplitude;
            so.FindProperty("period").floatValue = period;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static TMP_Text SetText(Transform root, string path, float size, Color? color)
        {
            var tr = root.Find(path);
            if (tr == null || !tr.TryGetComponent<TMP_Text>(out var t)) return null;
            t.fontSize = size;
            t.fontSizeMax = size;
            if (color.HasValue) t.color = color.Value;
            return t;
        }

        /// <summary>Underlay (drop shadow) preset for a font. Re-synced from the font's own material on every run,
        /// so it always points at the current atlas and SDF parameters.</summary>
        private static Material GetOrCreateFontMaterial(TMP_FontAsset font, string preset, Color shadow, float offsetY, float softness)
        {
            string name = $"{font.name} - {preset}";
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(font.material) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.shader = font.material.shader;
            mat.CopyPropertiesFromMaterial(font.material);
            mat.shaderKeywords = font.material.shaderKeywords;
            mat.EnableKeyword("UNDERLAY_ON");
            mat.SetColor("_UnderlayColor", shadow);
            mat.SetFloat("_UnderlayOffsetX", 0f);
            mat.SetFloat("_UnderlayOffsetY", offsetY);
            mat.SetFloat("_UnderlayDilate", 0.1f);
            mat.SetFloat("_UnderlaySoftness", softness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        private static T[] AllInScene<T>(Scene scene) where T : Component
        {
            return scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();
        }

        private static Transform FindInScene(Scene scene, string name)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == name) return t;
                }
            }
            return null;
        }
    }
}
