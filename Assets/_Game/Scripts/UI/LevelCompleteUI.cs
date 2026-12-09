using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Gameplay;
using CarRoutePuzzle.Ads;

namespace CarRoutePuzzle.UI
{
    public class LevelCompleteUI : MonoBehaviour
    {
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text subtitleText;
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private GameObject bonusBadge;
        [SerializeField] private Image[] starIcons;
        [SerializeField] private Sprite starFilledSprite;
        [SerializeField] private Sprite starEmptySprite;

        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button mainMenuButton;

        private int _completedLevelId;

        private void Awake()
        {
            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevelClicked);
            if (replayButton != null) replayButton.onClick.AddListener(OnReplayClicked);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        public void Show(int levelId, int stars, int movesUsed, bool bonusCollected)
        {
            _completedLevelId = levelId;
            GameObject target = panelRoot != null ? panelRoot : gameObject;
            target.SetActive(true);
            target.transform.SetAsLastSibling();

            if (titleText != null)
            {
                string headline = stars >= 3 ? "PERFECT!" : stars == 2 ? "GREAT JOB!" : "LEVEL CLEAR!";
                string sub = levelId >= 50 ? "ALL 50 LEVELS COMPLETE!" : $"LEVEL {levelId} COMPLETE";
                if (subtitleText != null)
                {
                    // Headline sits on the ribbon; the level line goes underneath it.
                    titleText.text = levelId >= 50 ? "CHAMPION!" : headline;
                    subtitleText.text = sub;
                }
                else
                {
                    titleText.text = levelId >= 50 ? sub : $"{headline}\n<size=55%><color=#6F8AA6>{sub}</color></size>";
                }
            }
            if (statsText != null)
            {
                statsText.text = $"<color=#6F8AA6>MOVES</color>  {movesUsed}";
            }
            if (bonusBadge != null)
            {
                bonusBadge.SetActive(bonusCollected);
            }
            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(levelId < 50);
            }

            StartCoroutine(AnimateStars(stars));
        }

        public void Hide()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            else gameObject.SetActive(false);
        }

        private IEnumerator AnimateStars(int stars)
        {
            if (starIcons == null) yield break;

            for (int i = 0; i < starIcons.Length; i++)
            {
                if (starIcons[i] != null)
                {
                    starIcons[i].sprite = starEmptySprite;
                    starIcons[i].transform.localScale = Vector3.one;
                }
            }

            yield return new WaitForSecondsRealtime(0.2f);

            for (int i = 0; i < starIcons.Length && i < stars; i++)
            {
                var icon = starIcons[i];
                if (icon == null) continue;
                icon.sprite = starFilledSprite;
                EventManager.RaisePlaySfx(SfxType.StarReward);

                float t = 0f;
                while (t < 0.22f)
                {
                    t += Time.unscaledDeltaTime;
                    float s = 1f + Mathf.Sin((t / 0.22f) * Mathf.PI) * 0.35f;
                    icon.transform.localScale = Vector3.one * s;
                    yield return null;
                }
                icon.transform.localScale = Vector3.one;
                yield return new WaitForSecondsRealtime(0.12f);
            }
        }

        private void OnNextLevelClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            int nextId = Mathf.Min(50, _completedLevelId + 1);
            if (AdManager.Instance != null)
            {
                AdManager.Instance.ShowInterstitialIfReady(() =>
                {
                    Hide();
                    levelManager?.StartLevel(nextId);
                });
            }
            else
            {
                Hide();
                levelManager?.StartLevel(nextId);
            }
        }

        private void OnReplayClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            Hide();
            levelManager?.RestartLevel();
        }

        private void OnMainMenuClicked()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            AdManager.Instance?.HideBannerAd();
            SceneLoader.LoadMainMenu();
        }
    }
}
