using Match3.Abstract;

namespace Match3.StateMachine
{
    public class GameStateFalling : BaseGameState
    {
        protected override void OnEnter()
        {
            StateMachine.BoardGravity.CollapseAndRefill(() =>
            {
                StateMachine.ChangeState(StateMachine.CheckingState);
            });
        }

        protected override void OnExecute() { }
        protected override void OnExit() { }
    }
}
