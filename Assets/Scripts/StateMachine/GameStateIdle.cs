using Match3.Abstract;
using Match3.Input;
using UnityEngine;

namespace Match3.StateMachine
{
    public class GameStateIdle : BaseGameState
    {
        private float _hintTimer;
        private bool _hintShowing;
        private Coroutine _hintCoroutine;

        protected override void OnEnter()
        {
            StateMachine.InputHandler.SetInputEnabled(true);
            StateMachine.InputHandler.OnSwapRequested += HandleSwapRequested;
            _hintTimer = 0f;
            _hintShowing = false;
        }

        protected override void OnExecute()
        {
            if (!_hintShowing && StateMachine.GameConfig != null)
            {
                _hintTimer += Time.deltaTime;
                if (_hintTimer >= StateMachine.GameConfig.hintDelay)
                {
                    ShowHint();
                }
            }
        }

        protected override void OnExit()
        {
            StateMachine.InputHandler.SetInputEnabled(false);
            StateMachine.InputHandler.OnSwapRequested -= HandleSwapRequested;
            _hintShowing = false;
            StateMachine.GemAnimator.StopAllAnimations();
        }

        private void HandleSwapRequested(SwapCommand command)
        {
            StateMachine.SwappingState.SetSwapCommand(command);
            StateMachine.ChangeState(StateMachine.SwappingState);
        }

        private void ShowHint()
        {
            _hintShowing = true;
            var hint = StateMachine.MatchDetector.FindHintMove();
            if (hint != null && StateMachine.GameConfig != null)
            {
                var gem1 = StateMachine.Board.GetGem(hint[0].x, hint[0].y);
                var gem2 = StateMachine.Board.GetGem(hint[1].x, hint[1].y);
                if (gem1 != null) StateMachine.GemAnimator.AnimateHintPulse(gem1, StateMachine.GameConfig.hintPulseDuration);
                if (gem2 != null) StateMachine.GemAnimator.AnimateHintPulse(gem2, StateMachine.GameConfig.hintPulseDuration);
            }
        }
    }
}
