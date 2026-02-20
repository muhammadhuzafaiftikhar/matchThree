using System.Collections;
using UnityEngine;

namespace Match3.Abstract
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class BaseUIPanel : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup canvasGroup;
        [SerializeField] protected GameObject panelRoot;
        [SerializeField] protected float fadeDuration = 0.3f;

        protected virtual void Awake()
        {
            EnsureReferences();
        }

        private void EnsureReferences()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (panelRoot == null)
                panelRoot = gameObject;
        }

        public virtual void Show()
        {
            EnsureReferences();
            panelRoot.SetActive(true);
            StartCoroutine(FadeIn());
            OnShow();
        }

        public virtual void Hide()
        {
            EnsureReferences();
            StartCoroutine(FadeOut());
            OnHide();
        }

        public void ShowImmediate()
        {
            EnsureReferences();
            panelRoot.SetActive(true);
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            OnShow();
        }

        public void HideImmediate()
        {
            EnsureReferences();
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            panelRoot.SetActive(false);
            OnHide();
        }

        private IEnumerator FadeIn()
        {
            canvasGroup.interactable = false;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        private IEnumerator FadeOut()
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            float elapsed = 0f;
            float startAlpha = canvasGroup.alpha;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
                yield return null;
            }
            canvasGroup.alpha = 0f;
            panelRoot.SetActive(false);
        }

        protected abstract void OnShow();
        protected abstract void OnHide();
    }
}
