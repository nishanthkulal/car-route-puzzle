using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CarRoutePuzzle.Core;
using CarRoutePuzzle.Gameplay;
using CarRoutePuzzle.Save;

namespace CarRoutePuzzle.UI
{
    public class TutorialUI : MonoBehaviour
    {
        [SerializeField] private GameObject fullTutorialPanel;
        [SerializeField] private TMP_Text stepTitleText;
        [SerializeField] private TMP_Text stepBodyText;
        [SerializeField] private Button nextStepButton;
        [SerializeField] private TMP_Text nextStepButtonLabel;
        [SerializeField] private Button skipButton;

        [SerializeField] private GameObject inlineTipBanner;
        [SerializeField] private TMP_Text inlineTipText;

        private int _stepIndex;

        private static readonly (string title, string body)[] Steps =
        {
            ("1. Slide Road Blocks", "Drag movable road tiles along their arrow axis (Horizontal or Vertical)."),
            ("2. Match Road Joints", "Line up the road openings so neighboring tiles connect seamlessly."),
            ("3. Build Start to Finish", "Create a continuous road from the Green Start marker to the Checkered Goal."),
            ("4. Automatic Drive!", "Once the path is complete, your car drives automatically to the finish!")
        };

        private void Awake()
        {
            if (nextStepButton != null) nextStepButton.onClick.AddListener(OnNextStep);
            if (skipButton != null) skipButton.onClick.AddListener(OnSkip);
        }

        public void ShowForLevel(LevelData level)
        {
            if (level == null) return;

            if (level.levelId == 1 && !SaveManager.Data.tutorialCompleted)
            {
                _stepIndex = 0;
                if (fullTutorialPanel != null) fullTutorialPanel.SetActive(true);
                if (inlineTipBanner != null) inlineTipBanner.SetActive(false);
                RefreshStep();
                return;
            }

            if (fullTutorialPanel != null) fullTutorialPanel.SetActive(false);

            bool hasTip = !string.IsNullOrEmpty(level.tutorialText);
            if (inlineTipBanner != null)
            {
                inlineTipBanner.SetActive(hasTip);
                if (hasTip && inlineTipText != null) inlineTipText.text = level.tutorialText;
            }
        }

        private void RefreshStep()
        {
            if (_stepIndex >= Steps.Length)
            {
                CompleteTutorial();
                return;
            }
            if (stepTitleText != null) stepTitleText.text = Steps[_stepIndex].title;
            if (stepBodyText != null) stepBodyText.text = Steps[_stepIndex].body;
            if (nextStepButtonLabel != null)
            {
                nextStepButtonLabel.text = _stepIndex == Steps.Length - 1 ? "GOT IT!" : "NEXT";
            }
        }

        private void OnNextStep()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            _stepIndex++;
            RefreshStep();
        }

        private void OnSkip()
        {
            EventManager.RaisePlaySfx(SfxType.ButtonClick);
            CompleteTutorial();
        }

        private void CompleteTutorial()
        {
            SaveManager.MarkTutorialCompleted();
            if (fullTutorialPanel != null) fullTutorialPanel.SetActive(false);
        }
    }
}
