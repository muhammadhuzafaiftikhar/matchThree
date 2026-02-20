using Match3.Abstract;
using Match3.Gems;
using Match3.ScriptableObjects;
using Match3.Utility;
using UnityEngine;

namespace Match3.Board
{
    public class Board : MonoBehaviour
    {
        private BaseGem[,] _grid;
        private bool[,] _cellPlayable;
        private int _width;
        private int _height;
        private float _cellSize;
        private Vector3 _offset;
        private BoardConfig _config;

        public int Width => _width;
        public int Height => _height;
        public float CellSize => _cellSize;
        public Vector3 Offset => _offset;
        public BoardConfig Config => _config;

        public void Initialize(BoardConfig config)
        {
            _config = config;
            _width = config.width;
            _height = config.height;
            _cellSize = config.cellSize;

            _offset = new Vector3(
                -(_width - 1) * _cellSize * 0.5f,
                -(_height - 1) * _cellSize * 0.5f,
                0f
            );

            _grid = new BaseGem[_width, _height];
            _cellPlayable = new bool[_width, _height];

            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    _cellPlayable[x, y] = config.IsCellPlayable(x, y);
                }
            }
        }

        public bool IsCellPlayable(int x, int y)
        {
            if (!GridHelper.IsValidPosition(x, y, _width, _height)) return false;
            return _cellPlayable[x, y];
        }

        public BaseGem GetGem(int x, int y)
        {
            if (!GridHelper.IsValidPosition(x, y, _width, _height)) return null;
            return _grid[x, y];
        }

        public void SetGem(int x, int y, BaseGem gem)
        {
            if (!GridHelper.IsValidPosition(x, y, _width, _height)) return;
            _grid[x, y] = gem;
            if (gem != null)
            {
                gem.GridX = x;
                gem.GridY = y;
            }
        }

        public void ClearGem(int x, int y)
        {
            if (!GridHelper.IsValidPosition(x, y, _width, _height)) return;
            _grid[x, y] = null;
        }

        public Vector3 GridToWorld(int x, int y)
        {
            return GridHelper.GridToWorld(x, y, _cellSize, _offset);
        }

        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            return GridHelper.WorldToGrid(worldPos, _cellSize, _offset);
        }

        public bool IsValidPosition(int x, int y)
        {
            return GridHelper.IsValidPosition(x, y, _width, _height);
        }

        public bool IsPlayableAndValid(int x, int y)
        {
            return IsValidPosition(x, y) && IsCellPlayable(x, y);
        }

        public bool IsEmpty(int x, int y)
        {
            return IsPlayableAndValid(x, y) && _grid[x, y] == null;
        }

        public GemColor GetColorAt(int x, int y)
        {
            if (!IsCellPlayable(x, y)) return GemColor.None;
            var gem = GetGem(x, y);
            return gem != null ? gem.Color : GemColor.None;
        }

        public void SwapGems(int x1, int y1, int x2, int y2)
        {
            var gemA = GetGem(x1, y1);
            var gemB = GetGem(x2, y2);
            _grid[x1, y1] = gemB;
            _grid[x2, y2] = gemA;

            if (gemA != null) { gemA.GridX = x2; gemA.GridY = y2; }
            if (gemB != null) { gemB.GridX = x1; gemB.GridY = y1; }
        }

        public void ClearBoard()
        {
            if (_grid == null) return;

            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    if (_grid[x, y] != null)
                    {
                        Destroy(_grid[x, y].gameObject);
                        _grid[x, y] = null;
                    }
                }
            }
        }
    }
}
