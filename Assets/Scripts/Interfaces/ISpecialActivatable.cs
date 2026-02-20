using System;
using System.Collections.Generic;
using Match3.Board;
using Match3.SpecialGems;
using UnityEngine;

namespace Match3.Interfaces
{
    public interface ISpecialActivatable
    {
        SpecialGemType SpecialType { get; }
        List<Vector2Int> GetAffectedPositions(Board.Board board);
        void Activate(Board.Board board, Action onComplete);
    }
}
