using System.Collections.Generic;
using Match3.Matching;
using Match3.Scoring;
using Match3.StateMachine;
using UnityEngine;

namespace Match3.Audio
{
    public class GameAudioEvents : MonoBehaviour
    {
        private AudioPlayer _audioPlayer;
        private MatchResolver _matchResolver;
        private GameStateMachine _stateMachine;

        public void Initialize(AudioPlayer audioPlayer, MatchResolver resolver, GameStateMachine stateMachine)
        {
            _audioPlayer = audioPlayer;
            _matchResolver = resolver;
            _stateMachine = stateMachine;

            if (_matchResolver != null)
            {
                _matchResolver.OnMatchesResolved += HandleMatchesResolved;
                _matchResolver.OnCascadeComplete += HandleCascadeComplete;
            }

            if (_stateMachine != null)
            {
                _stateMachine.GameOverState.OnGameOver += HandleGameOver;
                _stateMachine.LevelCompleteState.OnLevelComplete += HandleLevelComplete;
            }
        }

        private void HandleMatchesResolved(List<MatchResult> matches, int cascadeLevel)
        {
            if (_audioPlayer == null) return;

            if (cascadeLevel > 1)
                _audioPlayer.PlayCascade();
            else
                _audioPlayer.PlayMatch();
        }

        private void HandleCascadeComplete()
        {
            // Optional: play a settling sound
        }

        private void HandleGameOver()
        {
            if (_audioPlayer != null)
                _audioPlayer.PlayGameOver();
        }

        private void HandleLevelComplete()
        {
            if (_audioPlayer != null)
                _audioPlayer.PlayLevelComplete();
        }

        private void OnDestroy()
        {
            if (_matchResolver != null)
            {
                _matchResolver.OnMatchesResolved -= HandleMatchesResolved;
                _matchResolver.OnCascadeComplete -= HandleCascadeComplete;
            }

            if (_stateMachine != null)
            {
                if (_stateMachine.GameOverState != null)
                    _stateMachine.GameOverState.OnGameOver -= HandleGameOver;
                if (_stateMachine.LevelCompleteState != null)
                    _stateMachine.LevelCompleteState.OnLevelComplete -= HandleLevelComplete;
            }
        }
    }
}
