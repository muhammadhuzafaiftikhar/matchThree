using System.Collections.Generic;
using Match3.Gems;
using UnityEngine;

namespace Match3.Matching
{
    public enum MatchShape
    {
        Line3,
        Line4,
        Line5,
        LShape,
        TShape
    }

    public class MatchResult
    {
        public List<Vector2Int> Positions { get; private set; }
        public MatchShape Shape { get; set; }
        public Vector2Int Pivot { get; set; }
        public GemColor Color { get; set; }
        public bool IsHorizontal { get; set; }

        public MatchResult()
        {
            Positions = new List<Vector2Int>();
        }

        public MatchResult(List<Vector2Int> positions, GemColor color)
        {
            Positions = new List<Vector2Int>(positions);
            Color = color;
            ClassifyShape();
        }

        public void AddPosition(Vector2Int pos)
        {
            if (!Positions.Contains(pos))
                Positions.Add(pos);
        }

        public void Merge(MatchResult other)
        {
            foreach (var pos in other.Positions)
            {
                if (!Positions.Contains(pos))
                    Positions.Add(pos);
            }
            ClassifyShape();
        }

        public bool Overlaps(MatchResult other)
        {
            foreach (var pos in Positions)
            {
                if (other.Positions.Contains(pos))
                    return true;
            }
            return false;
        }

        public void ClassifyShape()
        {
            if (Positions.Count >= 5)
            {
                // Check if all positions are in a line
                bool allSameRow = true;
                bool allSameCol = true;
                for (int i = 1; i < Positions.Count; i++)
                {
                    if (Positions[i].y != Positions[0].y) allSameRow = false;
                    if (Positions[i].x != Positions[0].x) allSameCol = false;
                }
                Shape = (allSameRow || allSameCol) ? MatchShape.Line5 : MatchShape.TShape;
                IsHorizontal = allSameRow;
            }
            else if (Positions.Count == 4)
            {
                bool allSameRow = true;
                bool allSameCol = true;
                for (int i = 1; i < Positions.Count; i++)
                {
                    if (Positions[i].y != Positions[0].y) allSameRow = false;
                    if (Positions[i].x != Positions[0].x) allSameCol = false;
                }

                if (allSameRow || allSameCol)
                {
                    Shape = MatchShape.Line4;
                    IsHorizontal = allSameRow;
                }
                else
                {
                    Shape = MatchShape.LShape;
                }
            }
            else
            {
                Shape = MatchShape.Line3;
                bool allSameRow = true;
                for (int i = 1; i < Positions.Count; i++)
                {
                    if (Positions[i].y != Positions[0].y) { allSameRow = false; break; }
                }
                IsHorizontal = allSameRow;
            }

            // Set pivot to center of positions
            if (Positions.Count > 0)
            {
                Pivot = Positions[Positions.Count / 2];
            }
        }
    }
}
