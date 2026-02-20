using System;
using UnityEngine;

namespace Match3.Scoring
{
    public class MoveTracker : MonoBehaviour
    {
        private int _movesRemaining;

        public int MovesRemaining => _movesRemaining;

        public event Action<int> OnMovesChanged;
        public event Action OnOutOfMoves;

        public void Initialize(int totalMoves)
        {
            _movesRemaining = totalMoves;
            OnMovesChanged?.Invoke(_movesRemaining);
        }

        public void UseMove()
        {
            _movesRemaining--;
            OnMovesChanged?.Invoke(_movesRemaining);

            if (_movesRemaining <= 0)
            {
                OnOutOfMoves?.Invoke();
            }
        }

        public void AddMoves(int count)
        {
            _movesRemaining += count;
            OnMovesChanged?.Invoke(_movesRemaining);
        }
    }
}
