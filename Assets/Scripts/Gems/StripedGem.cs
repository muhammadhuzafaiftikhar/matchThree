using System;
using System.Collections;
using System.Collections.Generic;
using Match3.Abstract;
using Match3.SpecialGems;
using Match3.Utility;
using UnityEngine;

namespace Match3.Gems
{
    public class StripedGem : BaseSpecialGem
    {
        private bool _isHorizontal;

        public override SpecialGemType SpecialType =>
            _isHorizontal ? SpecialGemType.StripedHorizontal : SpecialGemType.StripedVertical;

        public void SetDirection(bool horizontal)
        {
            _isHorizontal = horizontal;
        }

        public override List<Vector2Int> GetAffectedPositions(Board.Board board)
        {
            var positions = new List<Vector2Int>();

            if (_isHorizontal)
            {
                for (int x = 0; x < board.Width; x++)
                    if (board.IsCellPlayable(x, GridY))
                        positions.Add(new Vector2Int(x, GridY));
            }
            else
            {
                for (int y = 0; y < board.Height; y++)
                    if (board.IsCellPlayable(GridX, y))
                        positions.Add(new Vector2Int(GridX, y));
            }

            return positions;
        }

        public override void Activate(Board.Board board, Action onComplete)
        {
            StartCoroutine(ActivateCoroutine(board, onComplete));
        }

        private IEnumerator ActivateCoroutine(Board.Board board, Action onComplete)
        {
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(0.3f, t =>
            {
                transform.localScale = Vector3.one * (1f + t * 0.5f);
            }));
            onComplete?.Invoke();
        }

        protected override IEnumerator OnDestroyEffect()
        {
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(0.2f, t =>
            {
                float scaleX = _isHorizontal ? 1f + t * 2f : 1f - t;
                float scaleY = _isHorizontal ? 1f - t : 1f + t * 2f;
                transform.localScale = new Vector3(scaleX, scaleY, 1f);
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
