using System;
using System.Collections;
using UnityEngine;

namespace Match3.Utility
{
    public static class AnimationHelper
    {
        public static IEnumerator LerpCoroutine(float duration, Action<float> onUpdate,
            Func<float, float> easing = null, Action onComplete = null)
        {
            if (easing == null) easing = EaseInOut;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                onUpdate?.Invoke(easing(t));
                yield return null;
            }
            onUpdate?.Invoke(1f);
            onComplete?.Invoke();
        }

        public static float EaseInOut(float t)
        {
            return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
        }

        public static float EaseIn(float t)
        {
            return t * t;
        }

        public static float EaseOut(float t)
        {
            return 1f - (1f - t) * (1f - t);
        }

        public static float BounceEase(float t)
        {
            if (t < 1f / 2.75f)
                return 7.5625f * t * t;
            if (t < 2f / 2.75f)
                return 7.5625f * (t -= 1.5f / 2.75f) * t + 0.75f;
            if (t < 2.5f / 2.75f)
                return 7.5625f * (t -= 2.25f / 2.75f) * t + 0.9375f;
            return 7.5625f * (t -= 2.625f / 2.75f) * t + 0.984375f;
        }

        public static IEnumerator PunchScale(Transform target, float intensity, float duration)
        {
            Vector3 original = target.localScale;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = 1f + intensity * Mathf.Sin(t * Mathf.PI) * (1f - t);
                target.localScale = original * scale;
                yield return null;
            }

            target.localScale = original;
        }
    }
}
