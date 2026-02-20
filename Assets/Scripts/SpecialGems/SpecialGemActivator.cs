using System;
using System.Collections;
using System.Collections.Generic;
using Match3.Abstract;
using Match3.Interfaces;
using UnityEngine;

namespace Match3.SpecialGems
{
    public class SpecialGemActivator : MonoBehaviour
    {
        [SerializeField] private Board.Board board;

        public void Initialize(Board.Board targetBoard)
        {
            board = targetBoard;
        }

        public void ActivateSpecial(BaseSpecialGem special, Action<List<Vector2Int>> onComplete)
        {
            if (special == null)
            {
                onComplete?.Invoke(new List<Vector2Int>());
                return;
            }

            var affected = special.GetAffectedPositions(board);
            special.Activate(board, () =>
            {
                onComplete?.Invoke(affected);
            });
        }

        public List<Vector2Int> GetAllAffectedPositions(ISpecialActivatable special)
        {
            if (special == null) return new List<Vector2Int>();
            return special.GetAffectedPositions(board);
        }
    }
}
