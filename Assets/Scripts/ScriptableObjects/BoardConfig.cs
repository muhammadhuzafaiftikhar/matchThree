using UnityEngine;

namespace Match3.ScriptableObjects
{
    public enum BoardTheme
    {
        Classic,
        Forest,
        Ocean,
        Candy,
        Night,
        Desert
    }

    [CreateAssetMenu(menuName = "Match3/Board Config")]
    public class BoardConfig : ScriptableObject
    {
        [Header("Grid")]
        [Range(5, 12)] public int width = 8;
        [Range(5, 12)] public int height = 8;
        [Range(0.5f, 2f)] public float cellSize = 1.0f;

        [Header("Gem Types")]
        [Tooltip("Which gem definitions are active on this board")]
        public GemDefinition[] activeGems;

        [Header("Board Shape")]
        [Tooltip("Cell mask: true = playable, false = blocked. Leave empty for full rectangle.")]
        public bool[] cellMask;

        [Header("Theme")]
        public BoardTheme theme = BoardTheme.Classic;

        [Header("Background")]
        [Tooltip("Board background sprite. Leave empty for default.")]
        public Sprite backgroundSprite;
        public Color cellColorA = new Color(0.15f, 0.15f, 0.25f);
        public Color cellColorB = new Color(0.12f, 0.12f, 0.22f);
        public Color backgroundColor = new Color(0.08f, 0.06f, 0.12f);

        public bool IsCellPlayable(int x, int y)
        {
            if (cellMask == null || cellMask.Length == 0) return true;
            int index = y * width + x;
            if (index < 0 || index >= cellMask.Length) return false;
            return cellMask[index];
        }

        public void SetFullRectangle()
        {
            cellMask = new bool[width * height];
            for (int i = 0; i < cellMask.Length; i++)
                cellMask[i] = true;
        }

        public void SetDiamondShape()
        {
            cellMask = new bool[width * height];
            float cx = (width - 1) / 2f;
            float cy = (height - 1) / 2f;
            float maxDist = Mathf.Min(cx, cy);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float dist = Mathf.Abs(x - cx) + Mathf.Abs(y - cy);
                    cellMask[y * width + x] = dist <= maxDist;
                }
            }
        }

        public void SetCrossShape()
        {
            cellMask = new bool[width * height];
            int armWidth = Mathf.Max(2, width / 3);
            int armHeight = Mathf.Max(2, height / 3);
            int startX = (width - armWidth) / 2;
            int startY = (height - armHeight) / 2;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool inVertical = x >= startX && x < startX + armWidth;
                    bool inHorizontal = y >= startY && y < startY + armHeight;
                    cellMask[y * width + x] = inVertical || inHorizontal;
                }
            }
        }

        public static Color[] GetThemeColors(BoardTheme theme)
        {
            switch (theme)
            {
                case BoardTheme.Forest:
                    return new[] { new Color(0.12f, 0.25f, 0.12f), new Color(0.1f, 0.2f, 0.1f), new Color(0.05f, 0.1f, 0.05f) };
                case BoardTheme.Ocean:
                    return new[] { new Color(0.1f, 0.18f, 0.3f), new Color(0.08f, 0.15f, 0.25f), new Color(0.04f, 0.08f, 0.15f) };
                case BoardTheme.Candy:
                    return new[] { new Color(0.3f, 0.15f, 0.25f), new Color(0.25f, 0.12f, 0.22f), new Color(0.15f, 0.06f, 0.12f) };
                case BoardTheme.Night:
                    return new[] { new Color(0.1f, 0.1f, 0.2f), new Color(0.08f, 0.08f, 0.18f), new Color(0.04f, 0.04f, 0.1f) };
                case BoardTheme.Desert:
                    return new[] { new Color(0.3f, 0.22f, 0.12f), new Color(0.25f, 0.18f, 0.1f), new Color(0.15f, 0.1f, 0.05f) };
                default: // Classic
                    return new[] { new Color(0.15f, 0.15f, 0.25f), new Color(0.12f, 0.12f, 0.22f), new Color(0.08f, 0.06f, 0.12f) };
            }
        }
    }
}
