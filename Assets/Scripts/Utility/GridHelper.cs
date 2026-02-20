using UnityEngine;

namespace Match3.Utility
{
    public static class GridHelper
    {
        public static bool IsValidPosition(int x, int y, int width, int height)
        {
            return x >= 0 && x < width && y >= 0 && y < height;
        }

        public static bool AreAdjacent(int x1, int y1, int x2, int y2)
        {
            return (Mathf.Abs(x1 - x2) + Mathf.Abs(y1 - y2)) == 1;
        }

        public static Vector3 GridToWorld(int x, int y, float cellSize, Vector3 offset)
        {
            return new Vector3(x * cellSize + offset.x, y * cellSize + offset.y, 0f);
        }

        public static Vector2Int WorldToGrid(Vector3 worldPos, float cellSize, Vector3 offset)
        {
            int x = Mathf.RoundToInt((worldPos.x - offset.x) / cellSize);
            int y = Mathf.RoundToInt((worldPos.y - offset.y) / cellSize);
            return new Vector2Int(x, y);
        }

        public static Vector2Int[] GetNeighbors(int x, int y, int width, int height)
        {
            var neighbors = new System.Collections.Generic.List<Vector2Int>(4);
            if (x > 0) neighbors.Add(new Vector2Int(x - 1, y));
            if (x < width - 1) neighbors.Add(new Vector2Int(x + 1, y));
            if (y > 0) neighbors.Add(new Vector2Int(x, y - 1));
            if (y < height - 1) neighbors.Add(new Vector2Int(x, y + 1));
            return neighbors.ToArray();
        }
    }
}
