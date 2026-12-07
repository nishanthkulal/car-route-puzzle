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
        [Tooltip("Optional pill background around the toast text. Shown/hidden and faded together with the text.")]
        [SerializeField] private CanvasGroup statusToastGroup;

        [Header("Move Counter Feedback")]
        [SerializeField] private Color moveCountNormalColor = new Color(0.24f, 0.42f, 0.62f, 1f);
        [SerializeField] private Color moveCountWarningColor = new Color(0.86f, 0.25f, 0.22f, 1f);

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
        private Coroutine _punchRoutine;
        private int _lastMoves = -1;

        private GameObject ToastRoot => statusToastGroup != null ? statusToastGroup.gameObject
            : (statusToastText != null ? statusToastText.gameObject : null);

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
            if (ToastRoot != null) ToastRoot.SetActive(false);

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
                levelTitleText.text = $"LEVEL {levelId}<color=#6F8AA6><size=72%>   {title}</size></color>";
            }
            _lastMoves = -1;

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
                    ? $"MOVES  <b>{moves}</b><size=80%> / {moveLimit}</size>"
                    : $"MOVES  <b>{moves}</b>";

                bool nearLimit = moveLimit > 0 && moveLimit - moves <= 1;
                moveCountText.color = nearLimit ? moveCountWarningColor : moveCountNormalColor;

                if (_lastMoves >= 0 && moves != _lastMoves && isActiveAndEnabled)
                {
                    if (_punchRoutine != null) StopCoroutine(_punchRoutine);
                    _punchRoutine = StartCoroutine(PunchRoutine(moveCountText.transform));
                }
                _lastMoves = moves;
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
            var root = ToastRoot;
            root.SetActive(true);
            var rt = root.transform as RectTransform;

            // Slide up + fade in, hold, fade out. Unscaled so it also works while paused.
            const float inTime = 0.18f, hold = 1.9f, outTime = 0.25f;
            for (float t = 0f; t < inTime; t += Time.unscaledDeltaTime)
            {
                SetToastVisual(rt, t / inTime);
                yield return null;
            }
            SetToastVisual(rt, 1f);
            yield return new WaitForSecondsRealtime(hold);
            for (float t = 0f; t < outTime; t += Time.unscaledDeltaTime)
            {
                SetToastAlpha(1f - t / outTime);
                yield return null;
            }
            root.SetActive(false);
            SetToastAlpha(1f);
            if (rt != null) rt.localScale = Vector3.one;
            _toastRoutine = null;
        }

        private void SetToastVisual(RectTransform rt, float p)
        {
            p = Mathf.Clamp01(p);
            SetToastAlpha(p);
            if (rt != null)
            {
                float s = Mathf.Lerp(0.9f, 1f, 1f - (1f - p) * (1f - p));
                rt.localScale = new Vector3(s, s, 1f);
            }
        }

        private void SetToastAlpha(float a)
        {
            if (statusToastGroup != null) statusToastGroup.alpha = a;
            else if (statusToastText != null) statusToastText.alpha = a;
        }

        private IEnumerator PunchRoutine(Transform target)
        {
            const float dur = 0.22f;
            for (float t = 0f; t < dur; t += Time.unscaledDeltaTime)
            {
                float s = 1f + Mathf.Sin(t / dur * Mathf.PI) * 0.14f;
                target.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            target.localScale = Vector3.one;
            _punchRoutine = null;
        }
    }
}
