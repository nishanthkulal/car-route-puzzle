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
            var labelMat = GetOrCreateFontMaterial("LiberationSans SDF - Label Shadow", new Color(0.05f, 0.12f, 0.2f, 0.32f), -0.9f, 0.25f);
            var titleMat = GetOrCreateFontMaterial("LiberationSans SDF - Title Shadow", new Color(0.05f, 0.12f, 0.2f, 0.22f), -1.2f, 0.35f);

            PolishLevelButtonPrefab(labelMat);

            var menu = EditorSceneManager.OpenScene($"{ScenesDir}/MainMenu.unity", OpenSceneMode.Single);
            PolishCommon(menu, labelMat, titleMat);
            PolishMainMenu(menu, titleMat);
            EditorSceneManager.MarkSceneDirty(menu);
            EditorSceneManager.SaveScene(menu);

            var game = EditorSceneManager.OpenScene($"{ScenesDir}/GameScene.unity", OpenSceneMode.Single);
            PolishCommon(game, labelMat, titleMat);
            PolishGameScene(game);
            EditorSceneManager.MarkSceneDirty(game);
            EditorSceneManager.SaveScene(game);

            AssetDatabase.SaveAssets();
            Debug.Log("[UIPolishPass] UI polish applied to MainMenu, GameScene and LevelSelectButton prefab.");
        }

        // ---------------------------------------------------------------- shared

        private static void PolishCommon(Scene scene, Material labelMat, Material titleMat)
        {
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
                    titleText.fontSize = 56f;
                    titleText.fontSizeMax = 56f;
                    titleText.characterSpacing = 2f;
                    if (overlayName != "OutOfMovesPanel") titleText.color = Ink;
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

            var title = safe.Find("TitleBox/Title");
            if (title != null && title.TryGetComponent<TMP_Text>(out var tt))
            {
                tt.fontSize = tt.fontSizeMax = 112f;
                tt.color = Ink;
                tt.characterSpacing = 4f;
                tt.lineSpacing = -12f;
                tt.fontSharedMaterial = titleMat;
            }
            var sub = safe.Find("TitleBox/Subtitle");
            if (sub != null && sub.TryGetComponent<TMP_Text>(out var st))
            {
                st.fontSize = st.fontSizeMax = 34f;
                st.color = InkMuted;
                st.characterSpacing = 10f;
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
                road.SetSiblingIndex(hero.GetSiblingIndex());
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
                so.FindProperty("mode").enumValueIndex = (int)UIIdleMotion.Mode.Bob;
                so.FindProperty("amplitude").floatValue = 3f;   // engine-idle rumble
                so.FindProperty("period").floatValue = 0.35f;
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

        private static void PolishGameScene(Scene scene)
        {
            var safe = FindInScene(scene, "SafeAreaContainer");
            if (safe == null) return;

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
                    t.fontSize = t.fontSizeMax = 64f;
                    t.lineSpacing = -10f;
                }
                SetText(complete, "Card/Stats", 34f, Ink);
                SetText(complete, "Card/BonusBadge", 30f, Gem);
                var next = complete.Find("Card/NextLevelButton");
                if (next != null) AddPulse(next.gameObject, 0.03f, 1.5f);
            }

            var oom = FindInScene(scene, "OutOfMovesPanel");
            if (oom != null)
            {
                var title = oom.Find("Card/Title");
                if (title != null && title.TryGetComponent<TMP_Text>(out var t)) t.color = Danger;
            }

            var tutorial = FindInScene(scene, "TutorialPanel");
            if (tutorial != null) SetText(tutorial, "Card/StepBody", 34f, InkSoft);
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

        private static Material GetOrCreateFontMaterial(string name, Color shadow, float offsetY, float softness)
        {
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
                if (font == null) font = TMP_Settings.defaultFontAsset;
                mat = new Material(font.material) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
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
