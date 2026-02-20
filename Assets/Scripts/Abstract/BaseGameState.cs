namespace Match3.Abstract
{
    public abstract class BaseGameState
    {
        protected StateMachine.GameStateMachine StateMachine { get; private set; }

        public void SetStateMachine(StateMachine.GameStateMachine sm)
        {
            StateMachine = sm;
        }

        public void Enter()
        {
            OnEnter();
        }

        public void Execute()
        {
            OnExecute();
        }

        public void Exit()
        {
            OnExit();
        }

        protected abstract void OnEnter();
        protected abstract void OnExecute();
        protected abstract void OnExit();
    }
}
