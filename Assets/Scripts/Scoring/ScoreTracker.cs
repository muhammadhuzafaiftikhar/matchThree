using System;
using UnityEngine;

namespace Match3.Scoring
{
    public class ScoreTracker : MonoBehaviour
    {
        private int _score;
        private int _cascadeLevel;
        private int _baseGemScore = 50;
        private float _cascadeMultiplier = 1.5f;

        public int Score => _score;
        public int CascadeLevel => _cascadeLevel;

        public event Action<int> OnScoreChanged;

        public void Initialize(int baseScore, float cascadeMult)
        {
            _baseGemScore = baseScore;
            _cascadeMultiplier = cascadeMult;
            _score = 0;
            _cascadeLevel = 0;
        }

        public void AddMatchScore(int gemCount)
        {
            float multiplier = Mathf.Pow(_cascadeMultiplier, _cascadeLevel);
            int points = Mathf.RoundToInt(gemCount * _baseGemScore * multiplier);
            _score += points;
            OnScoreChanged?.Invoke(_score);
        }

        public void AddBonusScore(int points)
        {
            _score += points;
            OnScoreChanged?.Invoke(_score);
        }

        public void IncrementCascade()
        {
            _cascadeLevel++;
        }

        public void ResetCascade()
        {
            _cascadeLevel = 0;
        }

        public void ResetScore()
        {
            _score = 0;
            _cascadeLevel = 0;
            OnScoreChanged?.Invoke(_score);
        }
    }
}
