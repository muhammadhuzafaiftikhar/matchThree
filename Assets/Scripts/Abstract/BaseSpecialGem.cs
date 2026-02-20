using System;
using System.Collections.Generic;
using Match3.Interfaces;
using Match3.ScriptableObjects;
using Match3.SpecialGems;
using UnityEngine;

namespace Match3.Abstract
{
    public abstract class BaseSpecialGem : BaseGem, ISpecialActivatable
    {
        [SerializeField] protected SpecialGemDefinition specialDefinition;

        public abstract SpecialGemType SpecialType { get; }

        public void SetSpecialDefinition(SpecialGemDefinition definition)
        {
            specialDefinition = definition;
            if (definition != null && definition.overlaySprite != null && overlayRenderer != null)
            {
                overlayRenderer.sprite = definition.overlaySprite;
                overlayRenderer.enabled = true;
            }
        }

        public abstract List<Vector2Int> GetAffectedPositions(Board.Board board);

        public abstract void Activate(Board.Board board, Action onComplete);
    }
}
