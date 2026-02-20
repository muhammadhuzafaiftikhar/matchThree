using UnityEngine;

namespace Match3.Visual
{
    public class MatchEffectPlayer : MonoBehaviour
    {
        [SerializeField] private GameObject matchParticlePrefab;
        [SerializeField] private Transform effectContainer;

        public void Initialize(GameObject particlePrefab)
        {
            matchParticlePrefab = particlePrefab;

            if (effectContainer == null)
            {
                effectContainer = new GameObject("EffectContainer").transform;
                effectContainer.SetParent(transform);
            }
        }

        public void PlayMatchEffect(Vector3 worldPos, Color color)
        {
            if (matchParticlePrefab == null) return;

            var effect = Instantiate(matchParticlePrefab, worldPos, Quaternion.identity, effectContainer);
            var ps = effect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = color;
                ps.Play();
                Destroy(effect, main.duration + main.startLifetime.constantMax);
            }
            else
            {
                Destroy(effect, 2f);
            }
        }

        public void PlayMatchEffectSimple(Vector3 worldPos, Color color)
        {
            // Fallback: create a simple scaling effect without prefab
            var go = new GameObject("MatchEffect");
            go.transform.position = worldPos;
            go.transform.SetParent(effectContainer);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = DefaultSpriteGenerator.GenerateCircleSprite(
                new Color32(
                    (byte)(color.r * 255),
                    (byte)(color.g * 255),
                    (byte)(color.b * 255),
                    255
                ));
            sr.color = new Color(color.r, color.g, color.b, 0.7f);
            sr.sortingOrder = 50;

            var anim = go.AddComponent<SimpleEffectAnimation>();
            anim.Play(0.4f);
        }
    }

    public class SimpleEffectAnimation : MonoBehaviour
    {
        public void Play(float duration)
        {
            StartCoroutine(Animate(duration));
        }

        private System.Collections.IEnumerator Animate(float duration)
        {
            float elapsed = 0f;
            var sr = GetComponent<SpriteRenderer>();
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.one * (1f + t * 2f);
                if (sr != null)
                {
                    var c = sr.color;
                    c.a = 0.7f * (1f - t);
                    sr.color = c;
                }
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
