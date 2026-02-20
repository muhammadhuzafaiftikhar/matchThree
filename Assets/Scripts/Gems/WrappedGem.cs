using System;
using System.Collections;
using System.Collections.Generic;
using Match3.Abstract;
using Match3.SpecialGems;
using Match3.Utility;
using UnityEngine;

namespace Match3.Gems
{
    public class WrappedGem : BaseSpecialGem
    {
        public override SpecialGemType SpecialType => SpecialGemType.Wrapped;

        public override List<Vector2Int> GetAffectedPositions(Board.Board board)
        {
            var positions = new List<Vector2Int>();

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int nx = GridX + dx;
                    int ny = GridY + dy;
                    if (board.IsPlayableAndValid(nx, ny))
                        positions.Add(new Vector2Int(nx, ny));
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
            yield return StartCoroutine(AnimationHelper.PunchScale(transform, 0.5f, 0.3f));
            onComplete?.Invoke();
        }

        protected override IEnumerator OnDestroyEffect()
        {
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(0.25f, t =>
            {
                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.5f;
                transform.localScale = Vector3.one * scale * (1f - t);
                if (spriteRenderer != null)
                {
                    var c = spriteRenderer.color;
                    c.a = 1f - t;
                    spriteRenderer.color = c;
                }
            }));
        }
    }
}
