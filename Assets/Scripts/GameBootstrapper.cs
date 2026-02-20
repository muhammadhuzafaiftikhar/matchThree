using Match3.Level;
using Match3.ScriptableObjects;
using Match3.UI;
using Match3.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Match3
{
    public class GameBootstrapper : Singleton<GameBootstrapper>
    {
        [Header("Level Data")]
        [SerializeField] private LevelData[] allLevels;

        [Header("Configs")]
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private AudioConfig audioConfig;
        [SerializeField] private BoardConfig defaultBoardConfig;

        private int _selectedLevel = 1;

        public LevelData[] AllLevels => allLevels;
        public GameConfig GameConfigAsset => gameConfig;
        public AudioConfig AudioConfigAsset => audioConfig;
        public int SelectedLevel { get => _selectedLevel; set => _selectedLevel = value; }

        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            string sceneName = SceneManager.GetActiveScene().name;

            if (sceneName == "Game")
            {
                LoadSelectedLevel();
            }
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Game")
            {
                LoadSelectedLevel();
            }
        }

        public void GoToMainMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }

        public void GoToLevelSelect()
        {
            SceneManager.LoadScene("LevelSelect");
        }

        public void GoToGame(int levelNumber)
        {
            _selectedLevel = levelNumber;
            SceneManager.LoadScene("Game");
        }

        public void LoadSelectedLevel()
        {
            var levelLoader = FindFirstObjectByType<LevelLoader>();
            if (levelLoader == null)
            {
                Debug.LogError("GameBootstrapper: No LevelLoader found in scene!");
                return;
            }

            LevelData levelData = GetLevelData(_selectedLevel);
            if (levelData == null)
            {
                Debug.LogError($"GameBootstrapper: No LevelData found for level {_selectedLevel}!");
                return;
            }

            levelLoader.LoadLevel(levelData);
        }

        public LevelData GetLevelData(int levelNumber)
        {
            if (allLevels == null) return null;
            foreach (var level in allLevels)
            {
                if (level != null && level.levelNumber == levelNumber)
                    return level;
            }
            return null;
        }

        public void RetryCurrentLevel()
        {
            GoToGame(_selectedLevel);
        }

        public void NextLevel()
        {
            GoToGame(_selectedLevel + 1);
        }
    }
}
