using Match3.ScriptableObjects;
using UnityEngine;

namespace Match3.Visual
{
    public class BoardBackground : MonoBehaviour
    {
        [SerializeField] private Board.Board board;

        public void Initialize(Board.Board targetBoard)
        {
            board = targetBoard;
        }

        public void CreateBackground()
        {
            var config = board.Config;
            if (config == null) return;

            // Apply theme colors
            var themeColors = BoardConfig.GetThemeColors(config.theme);
            Color cellA = themeColors[0];
            Color cellB = themeColors[1];
            Color bgColor = themeColors[2];

            // Override with custom colors if they differ from Classic defaults
            if (config.cellColorA != new Color(0.15f, 0.15f, 0.25f))
                cellA = config.cellColorA;
            if (config.cellColorB != new Color(0.12f, 0.12f, 0.22f))
                cellB = config.cellColorB;

            var bgContainer = new GameObject("BoardBackground");
            bgContainer.transform.SetParent(transform);
            bgContainer.transform.position = Vector3.zero;

            // Create cell tiles only for playable cells
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    if (!board.IsCellPlayable(x, y)) continue;

                    var cellGo = new GameObject($"Cell_{x}_{y}");
                    cellGo.transform.SetParent(bgContainer.transform);
                    cellGo.transform.position = board.GridToWorld(x, y);

                    var sr = cellGo.AddComponent<SpriteRenderer>();
                    bool isLight = (x + y) % 2 == 0;
                    Color cellColor = isLight ? cellA : cellB;

                    sr.sprite = DefaultSpriteGenerator.GenerateSquareSprite(
                        new Color32(
                            (byte)(cellColor.r * 255),
                            (byte)(cellColor.g * 255),
                            (byte)(cellColor.b * 255),
                            255
                        ));
                    sr.color = cellColor;
                    sr.sortingOrder = -10;

                    float scale = config.cellSize * 0.95f;
                    cellGo.transform.localScale = new Vector3(scale, scale, 1f);
                }
            }

            // Create outer border that fits the playable area
            var borderGo = new GameObject("BoardBorder");
            borderGo.transform.SetParent(bgContainer.transform);

            float centerX = board.Offset.x + (board.Width - 1) * config.cellSize * 0.5f;
            float centerY = board.Offset.y + (board.Height - 1) * config.cellSize * 0.5f;
            borderGo.transform.position = new Vector3(centerX, centerY, 0.1f);

            var borderSr = borderGo.AddComponent<SpriteRenderer>();
            borderSr.sprite = DefaultSpriteGenerator.GenerateSquareSprite(
                new Color32((byte)(bgColor.r * 255), (byte)(bgColor.g * 255), (byte)(bgColor.b * 255), 255));
            borderSr.color = bgColor;
            borderSr.sortingOrder = -20;

            float borderWidth = board.Width * config.cellSize + 0.3f;
            float borderHeight = board.Height * config.cellSize + 0.3f;
            borderGo.transform.localScale = new Vector3(borderWidth, borderHeight, 1f);
        }
    }
}
