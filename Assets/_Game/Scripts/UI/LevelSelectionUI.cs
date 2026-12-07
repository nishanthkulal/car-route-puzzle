using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Save;

namespace CarRoutePuzzle.UI
{
    public class LevelSelectionUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Transform gridContainer;
        [SerializeField] private LevelSelectButton buttonPrefab;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button prevPageButton;
        [SerializeField] private Button nextPageButton;
        [SerializeField] private TMP_Text pageIndicatorText;
        [SerializeField] private TMP_Text totalStarsText;
        [SerializeField] private Sprite starFilledSprite;
        [SerializeField] private Sprite starEmptySprite;
        [SerializeField] private int totalLevels = 50;
        [SerializeField] private int levelsPerPage = 15;

        private readonly List<LevelSelectButton> _pageButtons = new List<LevelSelectButton>();
        private int _currentPage;
        private int TotalPages => Mathf.Max(1, Mathf.CeilToInt((float)totalLevels / Mathf.Max(1, levelsPerPage)));

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(() =>
                {
                    EventManager.RaisePlaySfx(SfxType.ButtonClick);
                    Hide();
                });
            }

            if (prevPageButton != null)
            {
                prevPageButton.onClick.AddListener(() =>
                {
                    if (_currentPage > 0)
                    {
                        EventManager.RaisePlaySfx(SfxType.ButtonClick);
                        _currentPage--;
                        Populate();
                    }
                });
            }

            if (nextPageButton != null)
            {
                nextPageButton.onClick.AddListener(() =>
                {
                    if (_currentPage < TotalPages - 1)
                    {
                        EventManager.RaisePlaySfx(SfxType.ButtonClick);
                        _currentPage++;
                        Populate();
                    }
                });
            }
        }

        public void Show()
        {
            GameObject target = panelRoot != null ? panelRoot : gameObject;
            target.SetActive(true);
            target.transform.SetAsLastSibling();

            // Open directly on the page containing the player's latest unlocked level
            int unlockedLv = Mathf.Clamp(SaveManager.Data.highestUnlockedLevel, 1, totalLevels);
            _currentPage = Mathf.Clamp((unlockedLv - 1) / Mathf.Max(1, levelsPerPage), 0, TotalPages - 1);
            Populate();
        }

        public void Hide()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            else gameObject.SetActive(false);
        }

        public void SetPage(int pageIndex)
        {
            _currentPage = Mathf.Clamp(pageIndex, 0, TotalPages - 1);
            Populate();
        }

        public void Populate()
        {
            if (gridContainer == null || buttonPrefab == null) return;

            while (_pageButtons.Count < levelsPerPage)
            {
                var btn = Instantiate(buttonPrefab, gridContainer);
                _pageButtons.Add(btn);
            }

            // Compute total stars across all 50 levels
            int totalStars = 0;
            for (int lv = 1; lv <= totalLevels; lv++)
            {
                var rec = SaveManager.Data.FindRecord(lv);
                if (rec != null) totalStars += rec.stars;
            }

            FitGridCells();
            int highestUnlocked = SaveManager.Data.highestUnlockedLevel;

            int startLevel = _currentPage * levelsPerPage + 1;
            int endLevel = Mathf.Min(totalLevels, startLevel + levelsPerPage - 1);

            for (int i = 0; i < levelsPerPage; i++)
            {
                int levelId = startLevel + i;
                if (levelId > totalLevels)
                {
                    _pageButtons[i].gameObject.SetActive(false);
                    continue;
                }

                bool unlocked = SaveManager.IsLevelUnlocked(levelId);
                var rec = SaveManager.Data.FindRecord(levelId);
                int stars = rec != null ? rec.stars : 0;

                _pageButtons[i].gameObject.SetActive(true);
                bool isCurrent = unlocked && stars == 0 && levelId == highestUnlocked;
                _pageButtons[i].Setup(levelId, unlocked, stars, isCurrent, starFilledSprite, starEmptySprite, OnLevelButtonClicked);
            }

            if (totalStarsText != null)
            {
                totalStarsText.text = $"STARS  <b>{totalStars}</b> / {totalLevels * 3}";
            }

            if (pageIndicatorText != null)
            {
                pageIndicatorText.text = $"LEVELS {startLevel}-{endLevel}\n<size=75%><color=#8A9BB0>PAGE {_currentPage + 1} OF {TotalPages}</color></size>";
            }

            if (prevPageButton != null) prevPageButton.interactable = _currentPage > 0;
            if (nextPageButton != null) nextPageButton.interactable = _currentPage < TotalPages - 1;
        }

        /// <summary>
        /// Sizes the grid cells to fill the container (3 columns x 5 rows at 15 per page),
        /// so the page never shows a large empty area on tall or wide screens.
        /// </summary>
        private void FitGridCells()
        {
            var grid = gridContainer.GetComponent<GridLayoutGroup>();
            var rt = gridContainer as RectTransform;
            if (grid == null || rt == null || rt.rect.width <= 0f) return;

            int cols = grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount ? Mathf.Max(1, grid.constraintCount) : 3;
            int rows = Mathf.Max(1, Mathf.CeilToInt((float)levelsPerPage / cols));
            float availW = rt.rect.width - grid.padding.horizontal - grid.spacing.x * (cols - 1);
            float availH = rt.rect.height - grid.padding.vertical - grid.spacing.y * (rows - 1);
            float cellW = availW / cols;
            float cellH = Mathf.Min(availH / rows, cellW * 0.92f);
            if (cellW > 0f && cellH > 0f) grid.cellSize = new Vector2(Mathf.Floor(cellW), Mathf.Floor(cellH));
        }

        private void OnLevelButtonClicked(int levelId)
        {
            if (!SaveManager.IsLevelUnlocked(levelId)) return;
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.StartLevel(levelId);
            }
            else
            {
                SceneLoader.LoadGameScene();
            }
        }
    }
}
