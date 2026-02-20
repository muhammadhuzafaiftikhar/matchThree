using Match3.Abstract;

namespace Match3.StateMachine
{
    public class GameStateChecking : BaseGameState
    {
        protected override void OnEnter()
        {
            // Check for more matches (cascade)
            if (StateMachine.MatchDetector.HasAnyMatch())
            {
                StateMachine.ScoreTracker.IncrementCascade();
                StateMachine.ChangeState(StateMachine.MatchingState);
                return;
            }

            // Reset cascade multiplier
            StateMachine.ScoreTracker.ResetCascade();

            // Check win condition
            if (StateMachine.ObjectiveChecker.IsObjectiveMet())
            {
                StateMachine.ChangeState(StateMachine.LevelCompleteState);
                return;
            }

            // Check lose condition
            if (StateMachine.MoveTracker.MovesRemaining <= 0)
            {
                StateMachine.ChangeState(StateMachine.GameOverState);
                return;
            }

            // Check deadlock
            if (StateMachine.BoardShuffler.IsDeadlocked())
            {
                StateMachine.BoardShuffler.Shuffle();
            }

            StateMachine.ChangeState(StateMachine.IdleState);
        }

        protected override void OnExecute() { }
        protected override void OnExit() { }
    }
}
