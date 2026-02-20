using Match3.Abstract;
using Match3.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Match3.UI
{
    public class GameHUD : BaseUIPanel
    {
        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI movesText;
        [SerializeField] private TextMeshProUGUI targetText;
        [SerializeField] private Image progressBar;

        private ScoreTracker _scoreTracker;
        private MoveTracker _moveTracker;
        private int _targetScore;

        public TextMeshProUGUI ScoreText => scoreText;
        public TextMeshProUGUI MovesText => movesText;
        public TextMeshProUGUI TargetText => targetText;
        public Image ProgressBar => progressBar;

        public void Initialize(ScoreTracker scoreTracker, MoveTracker moveTracker, int targetScore)
        {
            _scoreTracker = scoreTracker;
            _moveTracker = moveTracker;
            _targetScore = targetScore;

            _scoreTracker.OnScoreChanged += UpdateScore;
            _moveTracker.OnMovesChanged += UpdateMoves;

            UpdateScore(0);
            UpdateMoves(moveTracker.MovesRemaining);
            UpdateTarget(targetScore);
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null)
                scoreText.text = score.ToString("N0");

            if (progressBar != null && _targetScore > 0)
                progressBar.fillAmount = Mathf.Clamp01((float)score / _targetScore);
        }

        private void UpdateMoves(int moves)
        {
            if (movesText != null)
                movesText.text = moves.ToString();
        }

        private void UpdateTarget(int target)
        {
            if (targetText != null)
                targetText.text = $"Target: {target:N0}";
        }

        protected override void OnShow() { }
        protected override void OnHide() { }

        private void OnDestroy()
        {
            if (_scoreTracker != null)
                _scoreTracker.OnScoreChanged -= UpdateScore;
            if (_moveTracker != null)
                _moveTracker.OnMovesChanged -= UpdateMoves;
        }
    }
}
