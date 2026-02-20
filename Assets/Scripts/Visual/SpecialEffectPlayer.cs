using System.Collections;
using UnityEngine;

namespace Match3.Visual
{
    public class SpecialEffectPlayer : MonoBehaviour
    {
        [SerializeField] private Transform effectContainer;

        private void Awake()
        {
            if (effectContainer == null)
            {
                effectContainer = new GameObject("SpecialEffectContainer").transform;
                effectContainer.SetParent(transform);
            }
        }

        public void PlayLineEffect(Vector3 position, bool horizontal, float boardSize, Color color)
        {
            StartCoroutine(LineEffectCoroutine(position, horizontal, boardSize, color));
        }

        public void PlayAreaEffect(Vector3 position, float radius, Color color)
        {
            StartCoroutine(AreaEffectCoroutine(position, radius, color));
        }

        public void PlayRainbowBurst(Vector3 position)
        {
            StartCoroutine(RainbowBurstCoroutine(position));
        }

        private IEnumerator LineEffectCoroutine(Vector3 position, bool horizontal, float boardSize, Color color)
        {
            var go = new GameObject("LineEffect");
            go.transform.position = position;
            go.transform.SetParent(effectContainer);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = DefaultSpriteGenerator.GenerateSquareSprite(
                new Color32((byte)(color.r * 255), (byte)(color.g * 255), (byte)(color.b * 255), 255));
            sr.color = new Color(color.r, color.g, color.b, 0.8f);
            sr.sortingOrder = 40;

            float duration = 0.3f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                if (horizontal)
                    go.transform.localScale = new Vector3(boardSize * t * 2f, 0.3f * (1f - t * 0.5f), 1f);
                else
                    go.transform.localScale = new Vector3(0.3f * (1f - t * 0.5f), boardSize * t * 2f, 1f);

                sr.color = new Color(color.r, color.g, color.b, 0.8f * (1f - t));
                yield return null;
            }

            Destroy(go);
        }

        private IEnumerator AreaEffectCoroutine(Vector3 position, float radius, Color color)
        {
            var go = new GameObject("AreaEffect");
            go.transform.position = position;
            go.transform.SetParent(effectContainer);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = DefaultSpriteGenerator.GenerateCircleSprite(
                new Color32((byte)(color.r * 255), (byte)(color.g * 255), (byte)(color.b * 255), 255));
            sr.color = new Color(color.r, color.g, color.b, 0.6f);
            sr.sortingOrder = 40;

            float duration = 0.4f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = radius * 2f * t;
                go.transform.localScale = Vector3.one * scale;
                sr.color = new Color(color.r, color.g, color.b, 0.6f * (1f - t));
                yield return null;
            }

            Destroy(go);
        }

        private IEnumerator RainbowBurstCoroutine(Vector3 position)
        {
            Color[] colors = { Color.red, new Color(1f, 0.65f, 0f), Color.yellow, Color.green, Color.blue, new Color(0.5f, 0f, 0.5f) };
            float duration = 0.5f;

            for (int i = 0; i < colors.Length; i++)
            {
                var go = new GameObject($"RainbowRing_{i}");
                go.transform.position = position;
                go.transform.SetParent(effectContainer);

                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = DefaultSpriteGenerator.GenerateCircleSprite(
                    new Color32((byte)(colors[i].r * 255), (byte)(colors[i].g * 255), (byte)(colors[i].b * 255), 255));
                sr.color = new Color(colors[i].r, colors[i].g, colors[i].b, 0.5f);
                sr.sortingOrder = 40 + i;

                StartCoroutine(ExpandAndFade(go, duration, i * 0.05f));
            }

            yield return new WaitForSeconds(duration + 0.3f);
        }

        private IEnumerator ExpandAndFade(GameObject go, float duration, float delay)
        {
            yield return new WaitForSeconds(delay);

            var sr = go.GetComponent<SpriteRenderer>();
            float elapsed = 0f;
            Color startColor = sr.color;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                go.transform.localScale = Vector3.one * (3f * t);
                sr.color = new Color(startColor.r, startColor.g, startColor.b, 0.5f * (1f - t));
                yield return null;
            }

            Destroy(go);
        }
    }
}
