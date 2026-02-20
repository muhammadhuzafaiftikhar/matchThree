using System;
using System.Collections;
using System.Collections.Generic;
using Match3.Abstract;
using Match3.SpecialGems;
using Match3.Utility;
using UnityEngine;

namespace Match3.Gems
{
    public class ColorBombGem : BaseSpecialGem
    {
        private GemColor _targetColor = GemColor.None;

        public override SpecialGemType SpecialType => SpecialGemType.ColorBomb;

        public void SetTargetColor(GemColor color)
        {
            _targetColor = color;
        }

        public override void Initialize(ScriptableObjects.GemDefinition definition, int x, int y)
        {
            base.Initialize(definition, x, y);
            // Color bombs use the rainbow sprite
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = Visual.DefaultSpriteGenerator.GenerateColorBombSprite();
            }
        }

        public override List<Vector2Int> GetAffectedPositions(Board.Board board)
        {
            var positions = new List<Vector2Int>();

            if (_targetColor == GemColor.None) return positions;

            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    if (!board.IsCellPlayable(x, y)) continue;
                    var gem = board.GetGem(x, y);
                    if (gem != null && gem.Color == _targetColor)
                        positions.Add(new Vector2Int(x, y));
                }
            }

            return positions;
        }

        public override void Activate(Board.Board board, Action onComplete)
        {
            StartCoroutine(ActivateCoroutine(onComplete));
        }

        private IEnumerator ActivateCoroutine(Action onComplete)
        {
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(0.4f, t =>
            {
                float scale = 1f + t * 1.5f;
                transform.localScale = Vector3.one * scale;
                if (spriteRenderer != null)
                {
                    var c = spriteRenderer.color;
                    c.a = 1f - t;
                    spriteRenderer.color = c;
                }
            }));
            onComplete?.Invoke();
        }
    }
}
