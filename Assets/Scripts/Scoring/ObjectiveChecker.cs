using UnityEngine;

namespace Match3.Scoring
{
    public class ObjectiveChecker : MonoBehaviour
    {
        [SerializeField] private ScoreTracker scoreTracker;

        private int _targetScore;

        public int TargetScore => _targetScore;

        public void Initialize(ScoreTracker tracker, int targetScore)
        {
            scoreTracker = tracker;
            _targetScore = targetScore;
        }

        public bool IsObjectiveMet()
        {
            return scoreTracker.Score >= _targetScore;
        }

        public float GetProgress()
        {
            if (_targetScore <= 0) return 1f;
            return Mathf.Clamp01((float)scoreTracker.Score / _targetScore);
        }

        public int GetStarRating(int oneStar, int twoStar, int threeStar)
        {
            int score = scoreTracker.Score;
            if (score >= threeStar) return 3;
            if (score >= twoStar) return 2;
            if (score >= oneStar) return 1;
            return 0;
        }
    }
}
