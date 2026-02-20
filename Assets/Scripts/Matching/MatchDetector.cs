using System.Collections.Generic;
using Match3.Gems;
using UnityEngine;

namespace Match3.Matching
{
    public class MatchDetector : MonoBehaviour
    {
        private Board.Board _board;

        public void Initialize(Board.Board board)
        {
            _board = board;
        }

        public List<MatchResult> DetectAllMatches()
        {
            var horizontalMatches = DetectHorizontalMatches();
            var verticalMatches = DetectVerticalMatches();
            var allMatches = MergeOverlappingMatches(horizontalMatches, verticalMatches);
            return allMatches;
        }

        public List<MatchResult> DetectMatchesAt(int x, int y)
        {
            var matches = new List<MatchResult>();
            var color = _board.GetColorAt(x, y);
            if (color == GemColor.None) return matches;

            var hMatch = GetHorizontalMatch(x, y, color);
            var vMatch = GetVerticalMatch(x, y, color);

            if (hMatch != null && vMatch != null && hMatch.Overlaps(vMatch))
            {
                hMatch.Merge(vMatch);
                matches.Add(hMatch);
            }
            else
            {
                if (hMatch != null) matches.Add(hMatch);
                if (vMatch != null) matches.Add(vMatch);
            }

            return matches;
        }

        public bool HasAnyMatch()
        {
            for (int y = 0; y < _board.Height; y++)
            {
                for (int x = 0; x < _board.Width; x++)
                {
                    if (!_board.IsCellPlayable(x, y)) continue;
                    var color = _board.GetColorAt(x, y);
                    if (color == GemColor.None) continue;

                    // Check horizontal
                    if (x + 2 < _board.Width &&
                        _board.IsCellPlayable(x + 1, y) &&
                        _board.IsCellPlayable(x + 2, y) &&
                        _board.GetColorAt(x + 1, y) == color &&
                        _board.GetColorAt(x + 2, y) == color)
                        return true;

                    // Check vertical
                    if (y + 2 < _board.Height &&
                        _board.IsCellPlayable(x, y + 1) &&
                        _board.IsCellPlayable(x, y + 2) &&
                        _board.GetColorAt(x, y + 1) == color &&
                        _board.GetColorAt(x, y + 2) == color)
                        return true;
                }
            }
            return false;
        }

        public bool HasPossibleMove()
        {
            for (int y = 0; y < _board.Height; y++)
            {
                for (int x = 0; x < _board.Width; x++)
                {
                    if (!_board.IsCellPlayable(x, y)) continue;

                    // Try swap right
                    if (x + 1 < _board.Width && _board.IsCellPlayable(x + 1, y))
                    {
                        _board.SwapGems(x, y, x + 1, y);
                        bool hasMatch = HasAnyMatch();
                        _board.SwapGems(x, y, x + 1, y);
                        if (hasMatch) return true;
                    }
                    // Try swap up
                    if (y + 1 < _board.Height && _board.IsCellPlayable(x, y + 1))
                    {
                        _board.SwapGems(x, y, x, y + 1);
                        bool hasMatch = HasAnyMatch();
                        _board.SwapGems(x, y, x, y + 1);
                        if (hasMatch) return true;
                    }
                }
            }
            return false;
        }

        public Vector2Int[] FindHintMove()
        {
            for (int y = 0; y < _board.Height; y++)
            {
                for (int x = 0; x < _board.Width; x++)
                {
                    if (!_board.IsCellPlayable(x, y)) continue;

                    if (x + 1 < _board.Width && _board.IsCellPlayable(x + 1, y))
                    {
                        _board.SwapGems(x, y, x + 1, y);
                        bool hasMatch = HasAnyMatch();
                        _board.SwapGems(x, y, x + 1, y);
                        if (hasMatch) return new[] { new Vector2Int(x, y), new Vector2Int(x + 1, y) };
                    }
                    if (y + 1 < _board.Height && _board.IsCellPlayable(x, y + 1))
                    {
                        _board.SwapGems(x, y, x, y + 1);
                        bool hasMatch = HasAnyMatch();
                        _board.SwapGems(x, y, x, y + 1);
                        if (hasMatch) return new[] { new Vector2Int(x, y), new Vector2Int(x, y + 1) };
                    }
                }
            }
            return null;
        }

        private List<MatchResult> DetectHorizontalMatches()
        {
            var matches = new List<MatchResult>();

            for (int y = 0; y < _board.Height; y++)
            {
                int x = 0;
                while (x < _board.Width)
                {
                    var color = _board.GetColorAt(x, y);
                    if (color == GemColor.None) { x++; continue; }

                    if (!_board.IsCellPlayable(x, y)) { x++; continue; }
                    var gem = _board.GetGem(x, y);
                    if (gem == null || !gem.IsMatchable) { x++; continue; }

                    int runStart = x;
                    while (x < _board.Width && _board.IsCellPlayable(x, y) && _board.GetColorAt(x, y) == color)
                    {
                        var g = _board.GetGem(x, y);
                        if (g == null || !g.IsMatchable) break;
                        x++;
                    }

                    int runLength = x - runStart;
                    if (runLength >= 3)
                    {
                        var positions = new List<Vector2Int>();
                        for (int i = runStart; i < x; i++)
                            positions.Add(new Vector2Int(i, y));
                        matches.Add(new MatchResult(positions, color));
                    }
                }
            }
            return matches;
        }

        private List<MatchResult> DetectVerticalMatches()
        {
            var matches = new List<MatchResult>();

            for (int x = 0; x < _board.Width; x++)
            {
                int y = 0;
                while (y < _board.Height)
                {
                    var color = _board.GetColorAt(x, y);
                    if (color == GemColor.None) { y++; continue; }

                    if (!_board.IsCellPlayable(x, y)) { y++; continue; }
                    var gem = _board.GetGem(x, y);
                    if (gem == null || !gem.IsMatchable) { y++; continue; }

                    int runStart = y;
                    while (y < _board.Height && _board.IsCellPlayable(x, y) && _board.GetColorAt(x, y) == color)
                    {
                        var g = _board.GetGem(x, y);
                        if (g == null || !g.IsMatchable) break;
                        y++;
                    }

                    int runLength = y - runStart;
                    if (runLength >= 3)
                    {
                        var positions = new List<Vector2Int>();
                        for (int i = runStart; i < y; i++)
                            positions.Add(new Vector2Int(x, i));
                        matches.Add(new MatchResult(positions, color));
                    }
                }
            }
            return matches;
        }

        private List<MatchResult> MergeOverlappingMatches(List<MatchResult> horizontal, List<MatchResult> vertical)
        {
            var all = new List<MatchResult>();
            var usedVertical = new HashSet<int>();

            foreach (var hMatch in horizontal)
            {
                bool merged = false;
                for (int i = 0; i < vertical.Count; i++)
                {
                    if (usedVertical.Contains(i)) continue;

                    if (hMatch.Color == vertical[i].Color && hMatch.Overlaps(vertical[i]))
                    {
                        hMatch.Merge(vertical[i]);
                        usedVertical.Add(i);
                        merged = true;
                    }
                }
                all.Add(hMatch);
            }

            for (int i = 0; i < vertical.Count; i++)
            {
                if (!usedVertical.Contains(i))
                    all.Add(vertical[i]);
            }

            return all;
        }

        private MatchResult GetHorizontalMatch(int startX, int y, GemColor color)
        {
            int left = startX;
            while (left > 0 && _board.IsCellPlayable(left - 1, y) && _board.GetColorAt(left - 1, y) == color)
            {
                var g = _board.GetGem(left - 1, y);
                if (g == null || !g.IsMatchable) break;
                left--;
            }

            int right = startX;
            while (right < _board.Width - 1 && _board.IsCellPlayable(right + 1, y) && _board.GetColorAt(right + 1, y) == color)
            {
                var g = _board.GetGem(right + 1, y);
                if (g == null || !g.IsMatchable) break;
                right++;
            }

            int length = right - left + 1;
            if (length < 3) return null;

            var positions = new List<Vector2Int>();
            for (int x = left; x <= right; x++)
                positions.Add(new Vector2Int(x, y));

            return new MatchResult(positions, color);
        }

        private MatchResult GetVerticalMatch(int x, int startY, GemColor color)
        {
            int bottom = startY;
            while (bottom > 0 && _board.IsCellPlayable(x, bottom - 1) && _board.GetColorAt(x, bottom - 1) == color)
            {
                var g = _board.GetGem(x, bottom - 1);
                if (g == null || !g.IsMatchable) break;
                bottom--;
            }

            int top = startY;
            while (top < _board.Height - 1 && _board.IsCellPlayable(x, top + 1) && _board.GetColorAt(x, top + 1) == color)
            {
                var g = _board.GetGem(x, top + 1);
                if (g == null || !g.IsMatchable) break;
                top++;
            }

            int length = top - bottom + 1;
            if (length < 3) return null;

            var positions = new List<Vector2Int>();
            for (int y = bottom; y <= top; y++)
                positions.Add(new Vector2Int(x, y));

            return new MatchResult(positions, color);
        }
    }
}
