using Match3.Abstract;

namespace Match3.StateMachine
{
    public class GameStateGameOver : BaseGameState
    {
        public event System.Action OnGameOver;

        protected override void OnEnter()
        {
            OnGameOver?.Invoke();
        }

        protected override void OnExecute() { }
        protected override void OnExit() { }
    }
}
