using Match3.Abstract;
using Match3.Board;
using Match3.Input;
using Match3.Matching;
using Match3.Scoring;
using Match3.ScriptableObjects;
using Match3.SpecialGems;
using Match3.Visual;
using UnityEngine;

namespace Match3.StateMachine
{
    public class GameStateMachine : MonoBehaviour
    {
        private BaseGameState _currentState;

        // References shared across states
        public Board.Board Board { get; private set; }
        public BoardInitializer BoardInitializer { get; private set; }
        public BoardGravity BoardGravity { get; private set; }
        public BoardShuffler BoardShuffler { get; private set; }
        public MatchDetector MatchDetector { get; private set; }
        public MatchResolver MatchResolver { get; private set; }
        public TouchInputHandler InputHandler { get; private set; }
        public GemAnimator GemAnimator { get; private set; }
        public ScoreTracker ScoreTracker { get; private set; }
        public MoveTracker MoveTracker { get; private set; }
        public ObjectiveChecker ObjectiveChecker { get; private set; }
        public SpecialGemFactory SpecialGemFactory { get; private set; }
        public SpecialGemActivator SpecialGemActivator { get; private set; }
        public SpecialGemComboResolver SpecialComboResolver { get; private set; }
        public GameConfig GameConfig { get; private set; }

        // State instances
        public GameStateIdle IdleState { get; private set; }
        public GameStateSwapping SwappingState { get; private set; }
        public GameStateMatching MatchingState { get; private set; }
        public GameStateFalling FallingState { get; private set; }
        public GameStateChecking CheckingState { get; private set; }
        public GameStateGameOver GameOverState { get; private set; }
        public GameStateLevelComplete LevelCompleteState { get; private set; }

        public BaseGameState CurrentState => _currentState;

        public void Initialize(Board.Board board, BoardInitializer boardInit, BoardGravity gravity,
            BoardShuffler shuffler, MatchDetector detector, MatchResolver resolver,
            TouchInputHandler input, GemAnimator animator, ScoreTracker score,
            MoveTracker moves, ObjectiveChecker objective, SpecialGemFactory specialFactory,
            SpecialGemActivator specialActivator, SpecialGemComboResolver specialCombo,
            GameConfig config)
        {
            Board = board;
            BoardInitializer = boardInit;
            BoardGravity = gravity;
            BoardShuffler = shuffler;
            MatchDetector = detector;
            MatchResolver = resolver;
            InputHandler = input;
            GemAnimator = animator;
            ScoreTracker = score;
            MoveTracker = moves;
            ObjectiveChecker = objective;
            SpecialGemFactory = specialFactory;
            SpecialGemActivator = specialActivator;
            SpecialComboResolver = specialCombo;
            GameConfig = config;

            // Create state instances
            IdleState = new GameStateIdle();
            SwappingState = new GameStateSwapping();
            MatchingState = new GameStateMatching();
            FallingState = new GameStateFalling();
            CheckingState = new GameStateChecking();
            GameOverState = new GameStateGameOver();
            LevelCompleteState = new GameStateLevelComplete();

            // Wire state machine reference
            IdleState.SetStateMachine(this);
            SwappingState.SetStateMachine(this);
            MatchingState.SetStateMachine(this);
            FallingState.SetStateMachine(this);
            CheckingState.SetStateMachine(this);
            GameOverState.SetStateMachine(this);
            LevelCompleteState.SetStateMachine(this);
        }

        public void ChangeState(BaseGameState newState)
        {
            _currentState?.Exit();
            _currentState = newState;
            _currentState?.Enter();
        }

        public void StartGame()
        {
            ChangeState(IdleState);
        }

        private void Update()
        {
            _currentState?.Execute();
        }
    }
}
