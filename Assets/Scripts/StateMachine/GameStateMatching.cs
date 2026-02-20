using Match3.Abstract;

namespace Match3.StateMachine
{
    public class GameStateMatching : BaseGameState
    {
        protected override void OnEnter()
        {
            var matches = StateMachine.MatchDetector.DetectAllMatches();
            if (matches.Count == 0)
            {
                StateMachine.ChangeState(StateMachine.CheckingState);
                return;
            }

            // Score the matches
            foreach (var match in matches)
            {
                StateMachine.ScoreTracker.AddMatchScore(match.Positions.Count);
            }

            // Resolve matches (destroy, create specials)
            StateMachine.MatchResolver.ResolveMatches(matches, () =>
            {
                StateMachine.ChangeState(StateMachine.FallingState);
            });
        }

        protected override void OnExecute() { }
        protected override void OnExit() { }
    }
}
