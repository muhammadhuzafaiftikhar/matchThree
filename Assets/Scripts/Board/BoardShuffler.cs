using System.Collections.Generic;
using Match3.Gems;
using Match3.ScriptableObjects;
using UnityEngine;

namespace Match3.Board
{
    public class BoardShuffler : MonoBehaviour
    {
        [SerializeField] private Board board;
        [SerializeField] private Matching.MatchDetector matchDetector;

        public void Initialize(Board targetBoard, Matching.MatchDetector detector)
        {
            board = targetBoard;
            matchDetector = detector;
        }

        public bool IsDeadlocked()
        {
            return !matchDetector.HasPossibleMove();
        }

        public void Shuffle()
        {
            var config = board.Config;
            if (config.activeGems == null || config.activeGems.Length == 0) return;

            int maxAttempts = 100;
            int attempt = 0;

            do
            {
                ShuffleColors(config);
                attempt++;
            }
            while (attempt < maxAttempts && (matchDetector.HasAnyMatch() || !matchDetector.HasPossibleMove()));

            // Update visuals
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var gem = board.GetGem(x, y);
                    if (gem != null)
                        gem.UpdateVisual();
                }
            }
        }

        private void ShuffleColors(BoardConfig config)
        {
            // Collect all gem references
            var gems = new List<Abstract.BaseGem>();
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var gem = board.GetGem(x, y);
                    if (gem != null) gems.Add(gem);
                }
            }

            // Fisher-Yates shuffle of definitions
            var definitions = new List<GemDefinition>();
            foreach (var gem in gems)
                definitions.Add(gem.Definition);

            for (int i = definitions.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (definitions[i], definitions[j]) = (definitions[j], definitions[i]);
            }

            // Reassign
            for (int i = 0; i < gems.Count; i++)
            {
                gems[i].Initialize(definitions[i], gems[i].GridX, gems[i].GridY);
            }
        }
    }
}
