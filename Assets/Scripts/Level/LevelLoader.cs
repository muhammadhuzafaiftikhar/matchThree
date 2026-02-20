using Match3.Audio;
using Match3.Board;
using Match3.Input;
using Match3.Matching;
using Match3.Scoring;
using Match3.ScriptableObjects;
using Match3.SpecialGems;
using Match3.StateMachine;
using Match3.UI;
using Match3.Visual;
using UnityEngine;

namespace Match3.Level
{
    public class LevelLoader : MonoBehaviour
    {
        [Header("Board")]
        [SerializeField] private Board.Board board;
        [SerializeField] private BoardInitializer boardInitializer;
        [SerializeField] private BoardGravity boardGravity;
        [SerializeField] private BoardShuffler boardShuffler;

        [Header("Gameplay")]
        [SerializeField] private GameStateMachine stateMachine;
        [SerializeField] private MatchDetector matchDetector;
        [SerializeField] private MatchResolver matchResolver;
        [SerializeField] private TouchInputHandler inputHandler;

        [Header("Special Gems")]
        [SerializeField] private SpecialGemFactory specialGemFactory;
        [SerializeField] private SpecialGemActivator specialGemActivator;
        [SerializeField] private SpecialGemComboResolver specialGemComboResolver;

        [Header("Scoring")]
        [SerializeField] private ScoreTracker scoreTracker;
        [SerializeField] private MoveTracker moveTracker;
        [SerializeField] private ObjectiveChecker objectiveChecker;

        [Header("Visual")]
        [SerializeField] private GemAnimator gemAnimator;
        [SerializeField] private CameraFramer cameraFramer;
        [SerializeField] private BoardBackground boardBackground;
        [SerializeField] private MatchEffectPlayer matchEffectPlayer;
        [SerializeField] private SpecialEffectPlayer specialEffectPlayer;

        [Header("Audio")]
        [SerializeField] private AudioPlayer audioPlayer;
        [SerializeField] private GameAudioEvents gameAudioEvents;

        [Header("UI")]
        [SerializeField] private GameHUD gameHUD;
        [SerializeField] private GameOverPanel gameOverPanel;
        [SerializeField] private LevelCompletePanel levelCompletePanel;

        [Header("Config")]
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private AudioConfig audioConfig;

        [Header("Prefabs")]
        [SerializeField] private GameObject gemPrefab;
        [SerializeField] private GameObject matchParticlePrefab;

        private LevelData _currentLevel;

        public LevelData CurrentLevel => _currentLevel;

        public void LoadLevel(LevelData levelData)
        {
            _currentLevel = levelData;
            var boardConfig = levelData.boardConfig;

            // Initialize board
            board.Initialize(boardConfig);
            boardInitializer.Initialize(board, gemPrefab);

            // Initialize visual
            if (gemAnimator != null && gameConfig != null)
            {
                gemAnimator.SetConfig(gameConfig.swapDuration, gameConfig.fallDurationPerCell,
                    gameConfig.spawnDropDuration, gameConfig.destroyDuration);
            }

            if (boardBackground != null)
            {
                boardBackground.Initialize(board);
                boardBackground.CreateBackground();
            }

            // Initialize gameplay systems
            matchDetector.Initialize(board);
            boardGravity.Initialize(board, boardInitializer, gemAnimator);
            boardShuffler.Initialize(board, matchDetector);
            matchResolver.Initialize(board, matchDetector, boardGravity, gemAnimator);
            inputHandler.Initialize(board);

            // Initialize special gems
            SpecialGemDefinition[] specialDefs = null; // Loaded from resources if available
            specialGemFactory.Initialize(board, boardInitializer, specialDefs);
            specialGemActivator.Initialize(board);
            specialGemComboResolver.Initialize(board);
            matchResolver.SetSpecialGemHandlers(specialGemFactory, specialGemActivator);

            // Initialize scoring
            scoreTracker.Initialize(gameConfig.baseGemScore, gameConfig.cascadeMultiplier);
            moveTracker.Initialize(levelData.totalMoves);
            objectiveChecker.Initialize(scoreTracker, levelData.targetScore);

            // Initialize audio
            if (audioPlayer != null)
                audioPlayer.Initialize(audioConfig);

            // Initialize effects
            if (matchEffectPlayer != null)
                matchEffectPlayer.Initialize(matchParticlePrefab);

            // Frame camera
            if (cameraFramer != null)
                cameraFramer.FrameBoard(boardConfig, board.Offset);

            // Initialize state machine
            stateMachine.Initialize(board, boardInitializer, boardGravity, boardShuffler,
                matchDetector, matchResolver, inputHandler, gemAnimator,
                scoreTracker, moveTracker, objectiveChecker,
                specialGemFactory, specialGemActivator, specialGemComboResolver,
                gameConfig);

            // Initialize UI
            if (gameHUD != null)
                gameHUD.Initialize(scoreTracker, moveTracker, levelData.targetScore);

            // Wire game over / level complete events
            if (gameOverPanel != null)
            {
                stateMachine.GameOverState.OnGameOver += () =>
                {
                    gameOverPanel.SetScore(scoreTracker.Score);
                    gameOverPanel.Show();
                };
            }

            if (levelCompletePanel != null)
            {
                stateMachine.LevelCompleteState.OnLevelComplete += () =>
                {
                    int stars = objectiveChecker.GetStarRating(
                        levelData.oneStarScore, levelData.twoStarScore, levelData.threeStarScore);
                    levelCompletePanel.SetResults(scoreTracker.Score, stars);
                    levelCompletePanel.Show();

                    // Save progress
                    var saver = FindFirstObjectByType<LevelProgressSaver>();
                    if (saver != null)
                        saver.SaveLevelComplete(levelData.levelNumber, scoreTracker.Score, stars);
                };
            }

            // Initialize audio events
            if (gameAudioEvents != null)
                gameAudioEvents.Initialize(audioPlayer, matchResolver, stateMachine);

            // Fill board and start
            boardInitializer.FillBoard();

            // Show HUD
            if (gameHUD != null)
                gameHUD.ShowImmediate();
            if (gameOverPanel != null)
                gameOverPanel.HideImmediate();
            if (levelCompletePanel != null)
                levelCompletePanel.HideImmediate();

            // Start game
            stateMachine.StartGame();
        }
    }
}
