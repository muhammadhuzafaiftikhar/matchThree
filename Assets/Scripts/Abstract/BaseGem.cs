using System;
using System.Collections;
using Match3.Gems;
using Match3.Interfaces;
using Match3.ScriptableObjects;
using Match3.Utility;
using Match3.Visual;
using UnityEngine;

namespace Match3.Abstract
{
    public abstract class BaseGem : MonoBehaviour, IMatchable, ISwappable, IDestructible, IAnimatable
    {
        [SerializeField] protected SpriteRenderer spriteRenderer;
        [SerializeField] protected SpriteRenderer overlayRenderer;

        protected GemDefinition gemDefinition;
        private int _gridX;
        private int _gridY;
        private bool _isDestroying;
        private bool _isMatchable = true;

        public GemColor Color => gemDefinition != null ? gemDefinition.gemColor : GemColor.None;
        public bool IsMatchable => _isMatchable && !_isDestroying;
        public bool IsDestroying => _isDestroying;

        public int GridX
        {
            get => _gridX;
            set => _gridX = value;
        }

        public int GridY
        {
            get => _gridY;
            set => _gridY = value;
        }

        public GemDefinition Definition => gemDefinition;

        public virtual void Initialize(GemDefinition definition, int x, int y)
        {
            gemDefinition = definition;
            _gridX = x;
            _gridY = y;
            _isDestroying = false;
            _isMatchable = true;

            UpdateVisual();
        }

        public void UpdateVisual()
        {
            if (spriteRenderer == null) return;

            if (gemDefinition.gemSprite != null)
            {
                spriteRenderer.sprite = gemDefinition.gemSprite;
            }
            else
            {
                spriteRenderer.sprite = DefaultSpriteGenerator.GenerateCircleSprite(gemDefinition.defaultColor);
            }
        }

        public void SetMatchable(bool matchable)
        {
            _isMatchable = matchable;
        }

        public void SwapWith(ISwappable other, Action onComplete)
        {
            int tempX = _gridX;
            int tempY = _gridY;
            _gridX = other.GridX;
            _gridY = other.GridY;
            other.GridX = tempX;
            other.GridY = tempY;
            onComplete?.Invoke();
        }

        public void Destroy(Action onComplete)
        {
            if (_isDestroying) return;
            _isDestroying = true;
            StartCoroutine(DestroySequence(onComplete));
        }

        private IEnumerator DestroySequence(Action onComplete)
        {
            yield return StartCoroutine(OnDestroyEffect());
            onComplete?.Invoke();
        }

        protected virtual IEnumerator OnDestroyEffect()
        {
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(0.25f, t =>
            {
                transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, t);
                if (spriteRenderer != null)
                {
                    var c = spriteRenderer.color;
                    c.a = 1f - t;
                    spriteRenderer.color = c;
                }
            }));
        }

        public void AnimateMove(Vector3 target, float duration, Action onComplete)
        {
            StartCoroutine(AnimateMoveCoroutine(target, duration, onComplete));
        }

        private IEnumerator AnimateMoveCoroutine(Vector3 target, float duration, Action onComplete)
        {
            Vector3 start = transform.position;
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(duration, t =>
            {
                transform.position = Vector3.Lerp(start, target, t);
            }, AnimationHelper.EaseOut));
            onComplete?.Invoke();
        }

        public void AnimateScale(Vector3 target, float duration, Action onComplete)
        {
            StartCoroutine(AnimateScaleCoroutine(target, duration, onComplete));
        }

        private IEnumerator AnimateScaleCoroutine(Vector3 target, float duration, Action onComplete)
        {
            Vector3 start = transform.localScale;
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(duration, t =>
            {
                transform.localScale = Vector3.Lerp(start, target, t);
            }));
            onComplete?.Invoke();
        }

        public void AnimateFade(float alpha, float duration, Action onComplete)
        {
            StartCoroutine(AnimateFadeCoroutine(alpha, duration, onComplete));
        }

        private IEnumerator AnimateFadeCoroutine(float targetAlpha, float duration, Action onComplete)
        {
            float startAlpha = spriteRenderer != null ? spriteRenderer.color.a : 1f;
            yield return StartCoroutine(AnimationHelper.LerpCoroutine(duration, t =>
            {
                if (spriteRenderer != null)
                {
                    var c = spriteRenderer.color;
                    c.a = Mathf.Lerp(startAlpha, targetAlpha, t);
                    spriteRenderer.color = c;
                }
            }));
            onComplete?.Invoke();
        }

        public void ResetVisual()
        {
            transform.localScale = Vector3.one;
            if (spriteRenderer != null)
            {
                var c = spriteRenderer.color;
                c.a = 1f;
                spriteRenderer.color = c;
            }
            _isDestroying = false;
        }
    }
}
