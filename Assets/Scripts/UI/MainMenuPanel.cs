using System;
using Match3.Abstract;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Match3.UI
{
    public class MainMenuPanel : BaseUIPanel
    {
        [Header("Menu Elements")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Button playButton;

        public TextMeshProUGUI TitleTextElement => titleText;
        public Button PlayButton => playButton;

        public event Action OnPlayClicked;

        protected override void Awake()
        {
            base.Awake();
            if (playButton != null)
                playButton.onClick.AddListener(HandlePlayClicked);
        }

        private void HandlePlayClicked()
        {
            OnPlayClicked?.Invoke();

            // Navigate to level select (or directly to game if no level select)
            var bootstrapper = GameBootstrapper.Instance;
            if (bootstrapper != null)
            {
                bootstrapper.GoToLevelSelect();
            }
            else
            {
                // Fallback: try loading Game scene directly
                UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
            }
        }

        protected override void OnShow()
        {
            if (titleText != null)
                titleText.text = "Match 3";
        }

        protected override void OnHide() { }
    }
}
