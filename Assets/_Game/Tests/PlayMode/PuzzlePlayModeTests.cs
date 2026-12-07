using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Gameplay;
using CarRoutePuzzle.Save;
using CarRoutePuzzle.UI;

namespace CarRoutePuzzle.Tests.PlayMode
{
    public class PuzzlePlayModeTests
    {
        private string _tempSavePath;

        [SetUp]
        public void SetUp()
        {
            _tempSavePath = Path.Combine(Path.GetTempPath(), $"crp_playmode_{System.Guid.NewGuid():N}.json");
            SaveManager.SetCustomSavePathForTests(_tempSavePath);
            SaveManager.Initialize();
            SaveManager.MarkTutorialCompleted();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            SaveManager.SetCustomSavePathForTests(null);
            if (File.Exists(_tempSavePath)) File.Delete(_tempSavePath);
        }

        [UnityTest]
        public IEnumerator MainMenu_Loads_And_TransitionsToGameScene()
        {
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            Assert.IsNotNull(GameManager.Instance, "GameManager should exist in MainMenu.");
            Assert.IsNotNull(Object.FindFirstObjectByType<MainMenuUI>(), "MainMenuUI should be present.");

            GameManager.Instance.StartLevel(1);
            yield return null;
            yield return null;

            Assert.AreEqual(SceneLoader.GameSceneName, SceneManager.GetActiveScene().name);
            var levelMgr = Object.FindFirstObjectByType<LevelManager>();
            Assert.IsNotNull(levelMgr, "LevelManager should exist in GameScene.");
            Assert.IsNotNull(levelMgr.CurrentLevel, "Level 1 should be loaded.");
            Assert.AreEqual(1, levelMgr.CurrentLevel.levelId);
        }

        [UnityTest]
        public IEnumerator GameScene_CompleteLevel1_DrivesCarAndSavesProgress()
        {
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            GameManager.Instance.StartLevel(1);
            yield return null;
            yield return null;

            var levelMgr = Object.FindFirstObjectByType<LevelManager>();
            var gridMgr = Object.FindFirstObjectByType<GridManager>();
            var car = Object.FindFirstObjectByType<CarController>();
            Assert.IsNotNull(levelMgr);
            Assert.IsNotNull(gridMgr);
            Assert.IsNotNull(car);

            // Verify particle systems have valid URP materials (never pink/missing)
            var psRenderers = car.GetComponentsInChildren<ParticleSystemRenderer>(true);
            Assert.GreaterOrEqual(psRenderers.Length, 2);
            foreach (var pr in psRenderers)
            {
                Assert.IsNotNull(pr.sharedMaterial, $"ParticleSystemRenderer {pr.name} is missing a material.");
                Assert.IsNotNull(pr.sharedMaterial.shader, $"Material on {pr.name} is missing a shader.");
                Assert.AreNotEqual("Hidden/InternalErrorShader", pr.sharedMaterial.shader.name, $"Shader on {pr.name} failed (pink).");
                Assert.IsTrue(pr.sharedMaterial.shader.name.Contains("Universal Render Pipeline"), $"Expected URP shader on {pr.name}, got {pr.sharedMaterial.shader.name}");
            }

            // Use HintSystem to find optimal move on Level 1, then execute BlockMovement snap
            HintMove hint = HintSystem.FindNextBestMove(gridMgr.BoardState);
            Assert.IsTrue(hint.found, "Level 1 should have a valid hint move.");

            // Test Hint UI call
            Assert.IsTrue(levelMgr.ShowHint());

            // Simulate completing the move via BlockMovement -> LevelManager
            var bm = gridMgr.GetBlockMovementById(hint.blockId);
            Assert.IsNotNull(bm);
            Assert.IsTrue(bm.BeginDrag(gridMgr.GridToWorld(hint.fromPos)));
            bm.UpdateDrag(gridMgr.GridToWorld(hint.toPos));
            bm.EndDrag();

            // Wait for snap + car drive + level complete
            float timeout = 8f;
            bool completed = false;
            void OnDone(int id, int stars, bool bonus) => completed = true;
            EventManager.OnLevelCompleted += OnDone;

            try
            {
                while (!completed && timeout > 0f)
                {
                    timeout -= Time.deltaTime;
                    yield return null;
                }
            }
            finally
            {
                EventManager.OnLevelCompleted -= OnDone;
            }

            Assert.IsTrue(completed, "Car should drive along valid path and complete Level 1.");
            Assert.AreEqual(2, SaveManager.Data.highestUnlockedLevel, "Level 2 should be unlocked after completing Level 1.");
            Assert.AreEqual(3, SaveManager.Data.FindRecord(1).stars, "Optimal 1-move solve should award 3 stars.");
        }

        [UnityTest]
        public IEnumerator GameScene_UndoAndRestart_RestoreExactBoardAndMoveCount()
        {
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            GameManager.Instance.StartLevel(2);
            yield return null;
            yield return null;

            var levelMgr = Object.FindFirstObjectByType<LevelManager>();
            var gridMgr = Object.FindFirstObjectByType<GridManager>();
            HintMove hint = HintSystem.FindNextBestMove(gridMgr.BoardState);
            Assert.IsTrue(hint.found);

            var bm = gridMgr.GetBlockMovementById(hint.blockId);
            bm.BeginDrag(gridMgr.GridToWorld(hint.fromPos));
            bm.UpdateDrag(gridMgr.GridToWorld(hint.toPos));
            bm.EndDrag();

            // Wait for snap animation
            yield return new WaitForSeconds(0.25f);
            Assert.AreEqual(1, levelMgr.MoveCount);
            Assert.IsTrue(levelMgr.CanUndo);

            levelMgr.UndoLastMove();
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(0, levelMgr.MoveCount);
            int idx = gridMgr.BoardState.GetBlockIndexById(hint.blockId);
            Assert.AreEqual(hint.fromPos, gridMgr.BoardState.Blocks[idx].gridPos);

            // Redo move then Restart
            bm.BeginDrag(gridMgr.GridToWorld(hint.fromPos));
            bm.UpdateDrag(gridMgr.GridToWorld(hint.toPos));
            bm.EndDrag();
            yield return new WaitForSeconds(0.25f);
            Assert.AreEqual(1, levelMgr.MoveCount);

            levelMgr.RestartLevel();
            yield return null;
            Assert.AreEqual(0, levelMgr.MoveCount);
        }

        [UnityTest]
        public IEnumerator GameScene_DynamicGridSizes_And_LockedMechanic_WorkEndToEnd()
        {
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            GameManager.Instance.StartLevel(1);
            yield return null;
            yield return null;

            var levelMgr = Object.FindFirstObjectByType<LevelManager>();
            var gridMgr = Object.FindFirstObjectByType<GridManager>();

            int[] sampleLevels = { 1, 6, 16, 26, 36, 50 };
            int[] expectedSizes = { 4, 5, 5, 6, 7, 8 };
            for (int i = 0; i < sampleLevels.Length; i++)
            {
                levelMgr.StartLevel(sampleLevels[i]);
                yield return null;
                Assert.AreEqual(expectedSizes[i], gridMgr.BoardState.Width);
                Assert.AreEqual(expectedSizes[i], gridMgr.BoardState.Height);
            }

            // Solve Level 16 (Locked block + UnlockSwitch) step-by-step via HintSystem + BlockMovement
            levelMgr.StartLevel(16);
            yield return null;

            bool completed = false;
            void OnDone(int id, int stars, bool bonus) => completed = true;
            EventManager.OnLevelCompleted += OnDone;

            try
            {
                int safetySteps = 0;
                while (!completed && safetySteps < 10)
                {
                    var hint = HintSystem.FindNextBestMove(gridMgr.BoardState);
                    if (!hint.found) break;

                    var bm = gridMgr.GetBlockMovementById(hint.blockId);
                    Assert.IsNotNull(bm);
                    Assert.IsTrue(bm.BeginDrag(gridMgr.GridToWorld(hint.fromPos)));
                    bm.UpdateDrag(gridMgr.GridToWorld(hint.toPos));
                    bm.EndDrag();

                    yield return new WaitForSeconds(0.22f);
                    safetySteps++;
                }

                float timeout = 8f;
                while (!completed && timeout > 0f)
                {
                    timeout -= Time.deltaTime;
                    yield return null;
                }
            }
            finally
            {
                EventManager.OnLevelCompleted -= OnDone;
            }

            Assert.IsTrue(completed, "Level 16 (Locked + UnlockSwitch) should complete end-to-end.");
        }

        [UnityTest]
        public IEnumerator GameScene_BannerAdArea_DoesNotOverlapActionButtons()
        {
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            GameManager.Instance.StartLevel(1);
            yield return null;
            yield return null;

            var banner = GameObject.Find("AdMobBannerArea")?.GetComponent<RectTransform>();
            var undoBtn = GameObject.Find("UndoButton")?.GetComponent<RectTransform>();
            Assert.IsNotNull(banner, "AdMobBannerArea should exist in GameScene.");
            Assert.IsNotNull(undoBtn, "UndoButton should exist in GameScene.");

            Vector3[] bannerCorners = new Vector3[4];
            Vector3[] btnCorners = new Vector3[4];
            banner.GetWorldCorners(bannerCorners);
            undoBtn.GetWorldCorners(btnCorners);

            float bannerTopY = bannerCorners[1].y;
            float buttonBottomY = btnCorners[0].y;
            Assert.GreaterOrEqual(buttonBottomY, bannerTopY, "Gameplay action buttons must stay strictly above the AdMob banner area.");

            // Also verify 4x4, 6x6, and 8x8 boards project cleanly between TopHUD and ActionButtons
            var topHud = GameObject.Find("TopHUD")?.GetComponent<RectTransform>();
            Assert.IsNotNull(topHud);
            Vector3[] topCorners = new Vector3[4];
            topHud.GetWorldCorners(topCorners);
            float hudBottomY = topCorners[0].y;

            var gridMgr = Object.FindFirstObjectByType<GridManager>();
            var levelMgr = Object.FindFirstObjectByType<LevelManager>();
            var cam = Camera.main;

            foreach (int lvId in new[] { 1, 21, 50 })
            {
                levelMgr.StartLevel(lvId);
                yield return null;
                int w = gridMgr.BoardState.Width;
                int h = gridMgr.BoardState.Height;
                Vector3 bottomLeftCell = cam.WorldToScreenPoint(gridMgr.GridToWorld(new Vector2Int(0, 0)) - new Vector3(0.5f, 0.5f, 0f));
                Vector3 topRightCell = cam.WorldToScreenPoint(gridMgr.GridToWorld(new Vector2Int(w - 1, h - 1)) + new Vector3(0.5f, 0.5f, 0f));

                Assert.Greater(bottomLeftCell.x, 0f, $"Level {lvId} board left edge clipped.");
                Assert.Less(topRightCell.x, Screen.width, $"Level {lvId} board right edge clipped.");
                Assert.GreaterOrEqual(bottomLeftCell.y, btnCorners[1].y - 2f, $"Level {lvId} board overlaps bottom controls.");
                Assert.LessOrEqual(topRightCell.y, hudBottomY + 2f, $"Level {lvId} board overlaps TopHUD.");
            }
        }

        [UnityTest]
        public IEnumerator GameScene_OneWay_Bridge_Required_Bonus_And_Level50_CompleteEndToEnd()
        {
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            GameManager.Instance.StartLevel(21);
            yield return null;
            yield return null;

            var levelMgr = Object.FindFirstObjectByType<LevelManager>();
            var gridMgr = Object.FindFirstObjectByType<GridManager>();

            // Test Levels 21 (One-Way), 26 (Bridge), 36 (Required), 50 (8x8 Finale)
            foreach (int lvId in new[] { 21, 26, 36, 50 })
            {
                levelMgr.StartLevel(lvId);
                yield return null;

                bool completed = false;
                void OnDone(int id, int stars, bool bonus) { if (id == lvId) completed = true; }
                EventManager.OnLevelCompleted += OnDone;

                try
                {
                    int steps = 0;
                    while (!completed && steps < 12)
                    {
                        var hint = HintSystem.FindNextBestMove(gridMgr.BoardState);
                        if (!hint.found) break;

                        var bm = gridMgr.GetBlockMovementById(hint.blockId);
                        Assert.IsNotNull(bm);
                        Assert.IsTrue(bm.BeginDrag(gridMgr.GridToWorld(hint.fromPos)));
                        bm.UpdateDrag(gridMgr.GridToWorld(hint.toPos));
                        bm.EndDrag();
                        yield return new WaitForSeconds(0.22f);
                        steps++;
                    }

                    float timeout = 10f;
                    while (!completed && timeout > 0f)
                    {
                        timeout -= Time.deltaTime;
                        yield return null;
                    }
                }
                finally
                {
                    EventManager.OnLevelCompleted -= OnDone;
                }

                Assert.IsTrue(completed, $"Level {lvId} should complete end-to-end with car driving.");
            }
        }

        [UnityTest]
        public IEnumerator GameScene_LimitedMoves_OutOfMoves_And_GrantBonusMoves_Works()
        {
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            GameManager.Instance.StartLevel(31); // Level 31 has moveLimit = 5
            yield return null;
            yield return null;

            var levelMgr = Object.FindFirstObjectByType<LevelManager>();
            var gridMgr = Object.FindFirstObjectByType<GridManager>();
            Assert.Greater(levelMgr.CurrentLevel.moveLimit, 0);

            // Pick a movable block that doesn't solve the puzzle and slide it back and forth to exhaust moves
            int bounceBlockIdx = -1;
            int minS = 0, maxS = 0;
            for (int i = 0; i < gridMgr.BoardState.Blocks.Count; i++)
            {
                if (!gridMgr.BoardState.CanBlockMove(i)) continue;
                gridMgr.BoardState.GetSlideStepRange(i, out minS, out maxS);
                if (minS < 0 || maxS > 0)
                {
                    bounceBlockIdx = i;
                    break;
                }
            }
            Assert.GreaterOrEqual(bounceBlockIdx, 0);

            bool outOfMoves = false;
            void OnOom() => outOfMoves = true;
            EventManager.OnOutOfMoves += OnOom;

            try
            {
                var blk = gridMgr.BoardState.Blocks[bounceBlockIdx];
                Vector2Int posA = blk.gridPos;
                Vector2Int delta = blk.movementAxis == MovementAxis.Horizontal
                    ? new Vector2Int(maxS > 0 ? 1 : -1, 0)
                    : new Vector2Int(0, maxS > 0 ? 1 : -1);
                Vector2Int posB = posA + delta;

                for (int m = 0; m < levelMgr.CurrentLevel.moveLimit && !outOfMoves; m++)
                {
                    var bm = gridMgr.GetBlockMovementById(blk.id);
                    Vector2Int from = (m % 2 == 0) ? posA : posB;
                    Vector2Int to = (m % 2 == 0) ? posB : posA;
                    bm.BeginDrag(gridMgr.GridToWorld(from));
                    bm.UpdateDrag(gridMgr.GridToWorld(to));
                    bm.EndDrag();
                    yield return new WaitForSeconds(0.22f);
                }

                Assert.IsTrue(outOfMoves, "Exhausting moveLimit should trigger OutOfMoves.");
                levelMgr.GrantBonusMoves(3);
                yield return null;
                Assert.Less(levelMgr.MoveCount, levelMgr.CurrentLevel.moveLimit);
            }
            finally
            {
                EventManager.OnOutOfMoves -= OnOom;
            }
        }

        [UnityTest]
        public IEnumerator UI_PauseSettingsZOrder_And_LevelSelectPaginationAndStarBounds_WorkCorrectly()
        {
            // 1. Verify LevelSelection pagination (4 pages of 15) and star icons staying inside button bounds
            yield return SceneManager.LoadSceneAsync(SceneLoader.MainMenuSceneName);
            yield return null;

            var levelSelect = Object.FindFirstObjectByType<LevelSelectionUI>(FindObjectsInactive.Include);
            Assert.IsNotNull(levelSelect);
            levelSelect.Show();
            yield return null;

            var buttons = levelSelect.GetComponentsInChildren<LevelSelectButton>(false);
            Assert.AreEqual(15, buttons.Length, "Page 1 should display 15 level buttons.");

            // Check star icons sit strictly inside their button rect
            var firstBtnRt = buttons[0].GetComponent<RectTransform>();
            Vector3[] btnCorners = new Vector3[4];
            firstBtnRt.GetWorldCorners(btnCorners);
            foreach (var img in buttons[0].GetComponentsInChildren<UnityEngine.UI.Image>(true))
            {
                if (!img.name.StartsWith("Star_")) continue;
                Vector3[] sCorners = new Vector3[4];
                img.rectTransform.GetWorldCorners(sCorners);
                Assert.GreaterOrEqual(sCorners[0].x, btnCorners[0].x - 1f, "Star overflows left of button.");
                Assert.LessOrEqual(sCorners[2].x, btnCorners[2].x + 1f, "Star overflows right of button.");
            }

            // Last page (page 3 -> levels 46..50) should show 5 buttons
            levelSelect.SetPage(3);
            yield return null;
            Assert.AreEqual(5, levelSelect.GetComponentsInChildren<LevelSelectButton>(false).Length, "Page 4 should display levels 46-50.");

            // 2. Verify Settings opens IN FRONT OF PausePanel in GameScene
            GameManager.Instance.StartLevel(1);
            yield return null;
            yield return null;

            var pauseUI = Object.FindFirstObjectByType<PauseUI>(FindObjectsInactive.Include);
            var settingsUI = Object.FindFirstObjectByType<SettingsUI>(FindObjectsInactive.Include);
            Assert.IsNotNull(pauseUI);
            Assert.IsNotNull(settingsUI);

            pauseUI.Show();
            settingsUI.Show();
            yield return null;

            Assert.Greater(settingsUI.transform.GetSiblingIndex(), pauseUI.transform.GetSiblingIndex(),
                "SettingsPanel must render in front of PausePanel when opened from Pause.");
        }
    }
}
