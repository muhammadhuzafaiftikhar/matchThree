using System;
using Match3.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Match3.UI
{
    public class LevelCompletePanel : BaseUIPanel
    {
        [Header("Level Complete Elements")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private Image[] starImages;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button menuButton;

        public TextMeshProUGUI TitleText => titleText;
        public TextMeshProUGUI ScoreTextElement => scoreText;
        public Image[] StarImages => starImages;
        public Button NextLevelButton => nextLevelButton;
        public Button MenuButtonElement => menuButton;

        public event Action OnNextLevelClicked;
        public event Action OnMenuClicked;

        protected override void Awake()
        {
            base.Awake();
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(HandleNextLevel);
            if (menuButton != null)
                menuButton.onClick.AddListener(HandleMenu);
        }

        private void HandleNextLevel()
        {
            OnNextLevelClicked?.Invoke();
            var bootstrapper = GameBootstrapper.Instance;
            if (bootstrapper != null)
                bootstrapper.NextLevel();
        }

        private void HandleMenu()
        {
            OnMenuClicked?.Invoke();
            var bootstrapper = GameBootstrapper.Instance;
            if (bootstrapper != null)
                bootstrapper.GoToMainMenu();
        }

        public void SetResults(int score, int stars)
        {
            if (scoreText != null)
                scoreText.text = $"Score: {score:N0}";

            if (starImages != null)
            {
                for (int i = 0; i < starImages.Length; i++)
                {
                    if (starImages[i] != null)
                        starImages[i].color = i < stars ? Color.yellow : Color.gray;
                }
            }
        }

        protected override void OnShow()
        {
            if (titleText != null)
                titleText.text = "Level Complete!";
        }

        protected override void OnHide() { }
    }
}
