using System;
using Match3.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Match3.UI
{
    public class GameOverPanel : BaseUIPanel
    {
        [Header("Game Over Elements")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button menuButton;

        public TextMeshProUGUI TitleText => titleText;
        public TextMeshProUGUI FinalScoreText => finalScoreText;
        public Button RetryButton => retryButton;
        public Button MenuButton => menuButton;

        public event Action OnRetryClicked;
        public event Action OnMenuClicked;

        protected override void Awake()
        {
            base.Awake();
            if (retryButton != null)
                retryButton.onClick.AddListener(HandleRetry);
            if (menuButton != null)
                menuButton.onClick.AddListener(HandleMenu);
        }

        private void HandleRetry()
        {
            OnRetryClicked?.Invoke();
            var bootstrapper = GameBootstrapper.Instance;
            if (bootstrapper != null)
                bootstrapper.RetryCurrentLevel();
        }

        private void HandleMenu()
        {
            OnMenuClicked?.Invoke();
            var bootstrapper = GameBootstrapper.Instance;
            if (bootstrapper != null)
                bootstrapper.GoToMainMenu();
        }

        public void SetScore(int score)
        {
            if (finalScoreText != null)
                finalScoreText.text = $"Score: {score:N0}";
        }

        protected override void OnShow()
        {
            if (titleText != null)
                titleText.text = "Game Over";
        }

        protected override void OnHide() { }
    }
}
