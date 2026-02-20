using Match3.Abstract;

namespace Match3.StateMachine
{
    public class GameStateLevelComplete : BaseGameState
    {
        public event System.Action OnLevelComplete;

        protected override void OnEnter()
        {
            OnLevelComplete?.Invoke();
        }

        protected override void OnExecute() { }
        protected override void OnExit() { }
    }
}
