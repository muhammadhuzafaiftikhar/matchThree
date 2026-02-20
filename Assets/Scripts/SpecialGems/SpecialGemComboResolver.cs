using System;
using System.Collections;
using System.Collections.Generic;
using Match3.Abstract;
using Match3.Gems;
using Match3.Interfaces;
using UnityEngine;

namespace Match3.SpecialGems
{
    public class SpecialGemComboResolver : MonoBehaviour
    {
        [SerializeField] private Board.Board board;

        public void Initialize(Board.Board targetBoard)
        {
            board = targetBoard;
        }

        public void ResolveCombo(ISpecialActivatable specialA, ISpecialActivatable specialB,
            Board.Board targetBoard, Action onComplete)
        {
            StartCoroutine(ResolveComboCoroutine(specialA, specialB, targetBoard, onComplete));
        }

        private IEnumerator ResolveComboCoroutine(ISpecialActivatable specialA, ISpecialActivatable specialB,
            Board.Board targetBoard, Action onComplete)
        {
            var positions = GetComboAffectedPositions(specialA, specialB, targetBoard);

            // Destroy all affected positions
            int count = positions.Count;
            int destroyed = 0;
            foreach (var pos in positions)
            {
                var gem = targetBoard.GetGem(pos.x, pos.y);
                if (gem != null)
                {
                    targetBoard.ClearGem(pos.x, pos.y);
                    gem.Destroy(() =>
                    {
                        if (gem != null && gem.gameObject != null)
                            Destroy(gem.gameObject);
                        destroyed++;
                    });
                }
                else
                {
                    destroyed++;
                }
            }

            while (destroyed < count) yield return null;
            onComplete?.Invoke();
        }

        private List<Vector2Int> GetComboAffectedPositions(ISpecialActivatable a, ISpecialActivatable b,
            Board.Board targetBoard)
        {
            var positions = new HashSet<Vector2Int>();
            var typeA = a.SpecialType;
            var typeB = b.SpecialType;

            bool aIsStriped = typeA == SpecialGemType.StripedHorizontal || typeA == SpecialGemType.StripedVertical;
            bool bIsStriped = typeB == SpecialGemType.StripedHorizontal || typeB == SpecialGemType.StripedVertical;
            bool aIsWrapped = typeA == SpecialGemType.Wrapped;
            bool bIsWrapped = typeB == SpecialGemType.Wrapped;
            bool aIsBomb = typeA == SpecialGemType.ColorBomb;
            bool bIsBomb = typeB == SpecialGemType.ColorBomb;

            var gemA = a as BaseGem;
            var gemB = b as BaseGem;

            if (aIsStriped && bIsStriped)
            {
                // Cross: clear row + column at intersection
                int cx = gemA != null ? gemA.GridX : 0;
                int cy = gemA != null ? gemA.GridY : 0;
                for (int x = 0; x < targetBoard.Width; x++)
                    if (targetBoard.IsCellPlayable(x, cy))
                        positions.Add(new Vector2Int(x, cy));
                for (int y = 0; y < targetBoard.Height; y++)
                    if (targetBoard.IsCellPlayable(cx, y))
                        positions.Add(new Vector2Int(cx, y));
            }
            else if ((aIsStriped && bIsWrapped) || (aIsWrapped && bIsStriped))
            {
                // 3-row or 3-column clear
                int cx = gemA != null ? gemA.GridX : 0;
                int cy = gemA != null ? gemA.GridY : 0;
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int x = 0; x < targetBoard.Width; x++)
                    {
                        if (targetBoard.IsPlayableAndValid(x, cy + dy))
                            positions.Add(new Vector2Int(x, cy + dy));
                    }
                }
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int y = 0; y < targetBoard.Height; y++)
                    {
                        if (targetBoard.IsPlayableAndValid(cx + dx, y))
                            positions.Add(new Vector2Int(cx + dx, y));
                    }
                }
            }
            else if (aIsWrapped && bIsWrapped)
            {
                // 5x5 area
                int cx = gemA != null ? gemA.GridX : 0;
                int cy = gemA != null ? gemA.GridY : 0;
                for (int dx = -2; dx <= 2; dx++)
                {
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        if (targetBoard.IsPlayableAndValid(cx + dx, cy + dy))
                            positions.Add(new Vector2Int(cx + dx, cy + dy));
                    }
                }
            }
            else if (aIsBomb && bIsBomb)
            {
                // Clear entire board (only playable cells)
                for (int x = 0; x < targetBoard.Width; x++)
                    for (int y = 0; y < targetBoard.Height; y++)
                        if (targetBoard.IsCellPlayable(x, y))
                            positions.Add(new Vector2Int(x, y));
            }
            else if (aIsBomb || bIsBomb)
            {
                // Color bomb + colored: all of that color become striped
                var colorGem = aIsBomb ? gemB : gemA;
                if (colorGem != null)
                {
                    var targetColor = colorGem.Color;
                    for (int x = 0; x < targetBoard.Width; x++)
                    {
                        for (int y = 0; y < targetBoard.Height; y++)
                        {
                            if (!targetBoard.IsCellPlayable(x, y)) continue;
                            var gem = targetBoard.GetGem(x, y);
                            if (gem != null && gem.Color == targetColor)
                                positions.Add(new Vector2Int(x, y));
                        }
                    }
                }
            }
            else
            {
                // Default: combine both affected areas
                foreach (var pos in a.GetAffectedPositions(targetBoard))
                    positions.Add(pos);
                foreach (var pos in b.GetAffectedPositions(targetBoard))
                    positions.Add(pos);
            }

            return new List<Vector2Int>(positions);
        }
    }
}
