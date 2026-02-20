using System;
using Match3.Abstract;
using Match3.Level;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Match3.UI
{
    public class LevelSelectPanel : BaseUIPanel
    {
        [Header("Level Select Elements")]
        [SerializeField] private Transform levelButtonContainer;
        [SerializeField] private GameObject levelButtonPrefab;
        [SerializeField] private Button backButton;

        public Transform LevelButtonContainer => levelButtonContainer;
        public Button BackButton => backButton;

        public event Action<int> OnLevelSelected;
        public event Action OnBackClicked;

        protected override void Awake()
        {
            base.Awake();
            if (backButton != null)
                backButton.onClick.AddListener(HandleBackClicked);
        }

        private void Start()
        {
            // Auto-populate levels on scene load
            var bootstrapper = GameBootstrapper.Instance;
            var saver = FindFirstObjectByType<LevelProgressSaver>();
            int totalLevels = bootstrapper != null && bootstrapper.AllLevels != null ? bootstrapper.AllLevels.Length : 20;
            int unlocked = saver != null ? saver.GetUnlockedLevel() : 1;
            PopulateLevels(totalLevels, unlocked);
        }

        private void HandleBackClicked()
        {
            OnBackClicked?.Invoke();

            var bootstrapper = GameBootstrapper.Instance;
            if (bootstrapper != null)
                bootstrapper.GoToMainMenu();
        }

        private void HandleLevelSelected(int levelNumber)
        {
            OnLevelSelected?.Invoke(levelNumber);

            var bootstrapper = GameBootstrapper.Instance;
            if (bootstrapper != null)
                bootstrapper.GoToGame(levelNumber);
        }

        public void PopulateLevels(int totalLevels, int unlockedLevel)
        {
            if (levelButtonContainer == null) return;

            // Clear existing
            foreach (Transform child in levelButtonContainer)
                Destroy(child.gameObject);

            for (int i = 1; i <= totalLevels; i++)
            {
                int levelNum = i;
                GameObject btnObj;

                if (levelButtonPrefab != null)
                {
                    btnObj = Instantiate(levelButtonPrefab, levelButtonContainer);
                }
                else
                {
                    btnObj = new GameObject($"Level_{i}");
                    btnObj.transform.SetParent(levelButtonContainer);
                    var img = btnObj.AddComponent<Image>();
                    img.color = i <= unlockedLevel ? new Color(0.3f, 0.6f, 1f) : Color.gray;

                    var textObj = new GameObject("Text");
                    textObj.transform.SetParent(btnObj.transform);
                    var tmp = textObj.AddComponent<TextMeshProUGUI>();
                    tmp.text = i.ToString();
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.fontSize = 24;
                    tmp.color = Color.white;

                    var rt = textObj.GetComponent<RectTransform>();
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                }

                var button = btnObj.GetComponent<Button>();
                if (button == null) button = btnObj.AddComponent<Button>();

                button.interactable = i <= unlockedLevel;
                button.onClick.AddListener(() => HandleLevelSelected(levelNum));
            }
        }

        protected override void OnShow() { }
        protected override void OnHide() { }
    }
}
