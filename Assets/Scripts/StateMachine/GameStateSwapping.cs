using Match3.Abstract;
using Match3.Input;
using Match3.Interfaces;
using UnityEngine;

namespace Match3.StateMachine
{
    public class GameStateSwapping : BaseGameState
    {
        private SwapCommand _command;
        private bool _animating;

        public void SetSwapCommand(SwapCommand command)
        {
            _command = command;
        }

        protected override void OnEnter()
        {
            _animating = true;

            var gemA = StateMachine.Board.GetGem(_command.FromX, _command.FromY);
            var gemB = StateMachine.Board.GetGem(_command.ToX, _command.ToY);

            if (gemA == null || gemB == null)
            {
                StateMachine.ChangeState(StateMachine.IdleState);
                return;
            }

            // Check for special combo
            bool isSpecialCombo = false;
            if (StateMachine.SpecialComboResolver != null)
            {
                isSpecialCombo = gemA is ISpecialActivatable || gemB is ISpecialActivatable;
            }

            Vector3 posA = gemA.transform.position;
            Vector3 posB = gemB.transform.position;

            // Swap in grid
            StateMachine.Board.SwapGems(_command.FromX, _command.FromY, _command.ToX, _command.ToY);

            // Animate
            StateMachine.GemAnimator.AnimateSwap(gemA, gemB, posA, posB, () =>
            {
                // Check if the swap creates a match
                var matchesA = StateMachine.MatchDetector.DetectMatchesAt(gemA.GridX, gemA.GridY);
                var matchesB = StateMachine.MatchDetector.DetectMatchesAt(gemB.GridX, gemB.GridY);

                bool hasMatch = matchesA.Count > 0 || matchesB.Count > 0;

                // Handle special combos
                if (!hasMatch && isSpecialCombo)
                {
                    var specialA = gemA as ISpecialActivatable;
                    var specialB = gemB as ISpecialActivatable;
                    if (specialA != null && specialB != null && StateMachine.SpecialComboResolver != null)
                    {
                        StateMachine.MoveTracker.UseMove();
                        StateMachine.SpecialComboResolver.ResolveCombo(specialA, specialB, StateMachine.Board, () =>
                        {
                            StateMachine.ChangeState(StateMachine.FallingState);
                        });
                        return;
                    }
                }

                if (hasMatch)
                {
                    StateMachine.MoveTracker.UseMove();
                    StateMachine.ChangeState(StateMachine.MatchingState);
                }
                else
                {
                    // Revert swap
                    StateMachine.Board.SwapGems(gemA.GridX, gemA.GridY, gemB.GridX, gemB.GridY);
                    StateMachine.GemAnimator.AnimateSwap(gemA, gemB, gemA.transform.position, gemB.transform.position, () =>
                    {
                        StateMachine.ChangeState(StateMachine.IdleState);
                    });
                }
            });
        }

        protected override void OnExecute() { }
        protected override void OnExit() { _animating = false; }
    }
}
