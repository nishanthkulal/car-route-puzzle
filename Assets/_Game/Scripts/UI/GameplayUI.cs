using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Gameplay;
using CarRoutePuzzle.Ads;

namespace CarRoutePuzzle.UI
{
    public class GameplayUI : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private LevelCompleteUI levelCompleteUI;
        [SerializeField] private PauseUI pauseUI;
        [SerializeField] private TutorialUI tutorialUI;

        [Header("Top HUD")]
        [SerializeField] private TMP_Text levelTitleText;
        [SerializeField] private TMP_Text moveCountText;
        [SerializeField] private Image[] hudStarIcons;
        [SerializeField] private Sprite starFilledSprite;
        [SerializeField] private Sprite starEmptySprite;
        [SerializeField] private TMP_Text statusToastText;

        [Header("Bottom Controls")]
        [SerializeField] private Button undoButton;
        [SerializeField] private Button hintButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseButton;

        [Header("Out of Moves Panel")]
        [SerializeField] private GameObject outOfMovesPanel;
        [SerializeField] private Button outOfMovesRetryButton;
        [SerializeField] private Button outOfMovesUndoButton;
        [SerializeField] private Button outOfMovesRewardAdButton;

        private Coroutine _toastRoutine;

        private void OnEnable()
        {
            EventManager.OnLevelLoaded += HandleLevelLoaded;
            EventManager.OnMoveCountChanged += HandleMoveCountChanged;
            EventManager.OnLevelCompleted += HandleLevelCompleted;
            EventManager.OnOutOfMoves += HandleOutOfMoves;
            EventManager.OnBlocksUnlocked += HandleBlocksUnlocked;
            EventManager.OnStatusMessage += ShowToast;
        }

        private void OnDisable()
        {
            EventManager.OnLevelLoaded -= HandleLevelLoaded;
            EventManager.OnMoveCountChanged -= HandleMoveCountChanged;
            EventManager.OnLevelCompleted -= HandleLevelCompleted;
            EventManager.OnOutOfMoves -= HandleOutOfMoves;
            EventManager.OnBlocksUnlocked -= HandleBlocksUnlocked;
            EventManager.OnStatusMessage -= ShowToast;
        }

        private void Start()
        {
            if (undoButton != null) undoButton.onClick.AddListener(OnUndoClicked);
            if (hintButton != null) hintButton.onClick.AddListener(OnHintClicked);
            if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
            if (pauseButton != null) pauseButton.onClick.AddListener(OnPauseClicked);

            if (outOfMovesRetryButton != null) outOfMovesRetryButton.onClick.AddListener(() =>
            {
                if (outOfMovesPanel != null) outOfMovesPanel.SetActive(false);
                levelManager.RestartLevel();
            });
            if (outOfMovesUndoButton != null) outOfMovesUndoButton.onClick.AddListener(() =>
            {
                if (outOfMovesPanel != null) outOfMovesPanel.SetActive(false);
                levelManager.UndoLastMove();
            });
            if (outOfMovesRewardAdButton != null) outOfMovesRewardAdButton.onClick.AddListener(OnExtraMovesAdClicked);

            if (outOfMovesPanel != null) outOfMovesPanel.SetActive(false);
            if (statusToastText != null) statusToastText.gameObject.SetActive(false);

            if (AdManager.Instance != null)
            {
                AdManager.Instance.LoadBannerAd();
            }
        }

        private void HandleLevelLoaded(int levelId)
        {
            var lv = levelManager != null ? levelManager.CurrentLevel : null;
            if (levelTitleText != null)
            {
                string title = lv != null && !string.IsNullOrEmpty(lv.levelTitle) ? lv.levelTitle : $"Level {levelId}";
                levelTitleText.text = $"LV. {levelId}  -  {title}";
            }

            if (outOfMovesPanel != null) outOfMovesPanel.SetActive(false);
            if (levelCompleteUI != null) levelCompleteUI.Hide();
            if (pauseUI != null) pauseUI.Hide();

            if (tutorialUI != null && lv != null)
            {
                tutorialUI.ShowForLevel(lv);
            }
        }

        private void HandleMoveCountChanged(int moves, int moveLimit)
        {
            if (moveCountText != null)
            {
                moveCountText.text = moveLimit > 0
                    ? $"MOVES: {moves} / {moveLimit}"
                    : $"MOVES: {moves}";
            }

            if (undoButton != null && levelManager != null)
            {
                undoButton.interactable = levelManager.CanUndo;
            }

            var lv = levelManager != null ? levelManager.CurrentLevel : null;
            int projectedStars = StarRatingSystem.CalculateStars(moves, lv);
            if (hudStarIcons != null)
            {
                for (int i = 0; i < hudStarIcons.Length; i++)
                {
                    if (hudStarIcons[i] == null) continue;
                    hudStarIcons[i].sprite = (i < projectedStars) ? starFilledSprite : starEmptySprite;
                }
            }
        }

        private void HandleLevelCompleted(int levelId, int stars, bool bonusCollected)
        {
            if (levelCompleteUI != null)
            {
                levelCompleteUI.Show(levelId, stars, levelManager.MoveCount, bonusCollected);
            }
        }

        private void HandleOutOfMoves()
        {
            if (outOfMovesPanel != null) outOfMovesPanel.SetActive(true);
            EventManager.RaisePlaySfx(SfxType.InvalidMove);
        }

        private void HandleBlocksUnlocked(int groupId)
        {
            ShowToast("Road Block Unlocked!");
        }

        private void OnUndoClicked()
        {
            levelManager?.UndoLastMove();
        }

        private void OnHintClicked()
        {
            if (levelManager == null) return;
            if (AdManager.Instance != null && AdManager.Instance.IsRewardedAdReady() && levelManager.CurrentLevel != null && levelManager.CurrentLevel.levelId > 5)
            {
                AdManager.Instance.ShowRewardedAd(
                    onRewardConfirmed: () => levelManager.ShowHint(),
                    onFailedOrClosed: () => levelManager.ShowHint() // keep game helpful if ad unavailable
                );
            }
            else
            {
                levelManager.ShowHint();
            }
        }

        private void OnRestartClicked()
        {
            levelManager?.RestartLevel();
        }

        private void OnPauseClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            if (pauseUI != null) pauseUI.Show();
        }

        private void OnExtraMovesAdClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowRewardedAd(
                    onRewardConfirmed: () =>
                    {
                        if (outOfMovesPanel != null) outOfMovesPanel.SetActive(false);
                        levelManager.GrantBonusMoves(3);
                        ShowToast("+3 Moves Granted!");
                    },
                    onFailedOrClosed: () =>
                    {
                        ShowToast("Ad unavailable. Try Undo or Restart!");
                    });
            }
        }

        public void ShowToast(string message)
        {
            if (statusToastText == null) return;
            if (_toastRoutine != null) StopCoroutine(_toastRoutine);
            _toastRoutine = StartCoroutine(ToastRoutine(message));
        }

        private IEnumerator ToastRoutine(string message)
        {
            statusToastText.text = message;
            statusToastText.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(2.2f);
            statusToastText.gameObject.SetActive(false);
            _toastRoutine = null;
        }
    }
}
