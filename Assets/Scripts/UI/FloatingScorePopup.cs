using System.Collections;
using TMPro;
using UnityEngine;

namespace Match3.UI
{
    public class FloatingScorePopup : MonoBehaviour
    {
        [SerializeField] private TextMeshPro scoreText;
        [SerializeField] private float floatSpeed = 2f;
        [SerializeField] private float fadeDuration = 0.8f;

        public TextMeshPro ScoreTextElement => scoreText;

        public void Initialize(Vector3 worldPos, int score, Color color)
        {
            transform.position = worldPos;

            if (scoreText == null)
                scoreText = GetComponent<TextMeshPro>();

            if (scoreText != null)
            {
                scoreText.text = $"+{score}";
                scoreText.color = color;
                scoreText.fontSize = 5f;
                scoreText.alignment = TextAlignmentOptions.Center;
                scoreText.sortingOrder = 100;
            }

            StartCoroutine(AnimateAndDestroy());
        }

        private IEnumerator AnimateAndDestroy()
        {
            float elapsed = 0f;
            Vector3 startPos = transform.position;
            Color startColor = scoreText != null ? scoreText.color : Color.white;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeDuration;

                transform.position = startPos + Vector3.up * (floatSpeed * t);

                if (scoreText != null)
                {
                    Color c = startColor;
                    c.a = 1f - t;
                    scoreText.color = c;
                }

                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.3f;
                transform.localScale = Vector3.one * scale;

                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
