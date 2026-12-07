using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CarRoutePuzzle.UI
{
    public class LevelSelectButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TMP_Text levelNumberText;
        [SerializeField] private GameObject lockIcon;
        [SerializeField] private Image[] starIcons;
        [SerializeField] private Sprite starFilledSprite;
        [SerializeField] private Sprite starEmptySprite;

        private int _levelId;
        private Action<int> _onClicked;

        public void Setup(int levelId, bool unlocked, int stars, Sprite filledStar, Sprite emptyStar, Action<int> onClicked)
        {
            _levelId = levelId;
            _onClicked = onClicked;
            if (filledStar != null) starFilledSprite = filledStar;
            if (emptyStar != null) starEmptySprite = emptyStar;

            if (levelNumberText != null)
            {
                levelNumberText.text = levelId.ToString();
                levelNumberText.gameObject.SetActive(unlocked);
            }

            if (lockIcon != null)
            {
                lockIcon.SetActive(!unlocked);
            }

            if (button != null)
            {
                button.interactable = unlocked;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => _onClicked?.Invoke(_levelId));
            }

            if (backgroundImage != null)
            {
                backgroundImage.color = unlocked
                    ? (stars > 0 ? new Color(0.28f, 0.78f, 0.45f, 1f) : new Color(0.24f, 0.62f, 0.94f, 1f))
                    : new Color(0.62f, 0.67f, 0.73f, 1f);
            }

            if (starIcons != null)
            {
                for (int i = 0; i < starIcons.Length; i++)
                {
                    if (starIcons[i] == null) continue;
                    starIcons[i].gameObject.SetActive(unlocked);
                    starIcons[i].sprite = (i < stars) ? starFilledSprite : starEmptySprite;
                }
            }
        }
    }
}
