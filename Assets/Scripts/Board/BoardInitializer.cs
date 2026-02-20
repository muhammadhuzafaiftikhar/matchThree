using Match3.Abstract;
using Match3.Gems;
using Match3.ScriptableObjects;
using UnityEngine;

namespace Match3.Board
{
    public class BoardInitializer : MonoBehaviour
    {
        [SerializeField] private Board board;
        [SerializeField] private GameObject gemPrefab;

        private Transform _gemContainer;

        public void Initialize(Board targetBoard, GameObject prefab)
        {
            board = targetBoard;
            gemPrefab = prefab;

            _gemContainer = new GameObject("GemContainer").transform;
            _gemContainer.SetParent(board.transform);
        }

        public void FillBoard()
        {
            var config = board.Config;
            if (config.activeGems == null || config.activeGems.Length == 0)
            {
                Debug.LogError("BoardInitializer: No active gems configured!");
                return;
            }

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    if (!board.IsCellPlayable(x, y)) continue;
                    GemDefinition definition = GetSafeGemDefinition(x, y, config);
                    SpawnGem(definition, x, y);
                }
            }
        }

        private GemDefinition GetSafeGemDefinition(int x, int y, BoardConfig config)
        {
            // Avoid pre-matches by excluding colors that would form 3-in-a-row
            var available = new System.Collections.Generic.List<GemDefinition>(config.activeGems);

            // Check horizontal (left-2)
            if (x >= 2)
            {
                var color1 = board.GetColorAt(x - 1, y);
                var color2 = board.GetColorAt(x - 2, y);
                if (color1 != GemColor.None && color1 == color2)
                {
                    available.RemoveAll(g => g.gemColor == color1);
                }
            }

            // Check vertical (below-2)
            if (y >= 2)
            {
                var color1 = board.GetColorAt(x, y - 1);
                var color2 = board.GetColorAt(x, y - 2);
                if (color1 != GemColor.None && color1 == color2)
                {
                    available.RemoveAll(g => g.gemColor == color1);
                }
            }

            if (available.Count == 0)
                available.AddRange(config.activeGems);

            return available[Random.Range(0, available.Count)];
        }

        public BaseGem SpawnGem(GemDefinition definition, int x, int y)
        {
            var go = Instantiate(gemPrefab, _gemContainer);
            go.name = $"Gem_{x}_{y}";
            go.transform.position = board.GridToWorld(x, y);

            var gem = go.GetComponent<BaseGem>();
            if (gem == null)
                gem = go.AddComponent<NormalGem>();

            gem.Initialize(definition, x, y);
            board.SetGem(x, y, gem);
            return gem;
        }

        public BaseGem SpawnGemAtWorldPos(GemDefinition definition, int x, int y, Vector3 worldPos)
        {
            var go = Instantiate(gemPrefab, _gemContainer);
            go.name = $"Gem_{x}_{y}";
            go.transform.position = worldPos;

            var gem = go.GetComponent<BaseGem>();
            if (gem == null)
                gem = go.AddComponent<NormalGem>();

            gem.Initialize(definition, x, y);
            board.SetGem(x, y, gem);
            return gem;
        }

        public GemDefinition GetRandomGemDefinition()
        {
            var config = board.Config;
            return config.activeGems[Random.Range(0, config.activeGems.Length)];
        }

        public Transform GemContainer => _gemContainer;
    }
}
