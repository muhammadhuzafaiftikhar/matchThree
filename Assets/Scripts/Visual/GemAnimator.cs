using System;
using System.Collections;
using Match3.Abstract;
using Match3.Utility;
using UnityEngine;

namespace Match3.Visual
{
    public class GemAnimator : MonoBehaviour
    {
        [SerializeField] private float swapDuration = 0.2f;
        [SerializeField] private float fallDurationPerCell = 0.08f;
        [SerializeField] private float spawnDropDuration = 0.3f;
        [SerializeField] private float destroyDuration = 0.25f;

        public void SetConfig(float swap, float fall, float spawn, float destroy)
        {
            swapDuration = swap;
            fallDurationPerCell = fall;
            spawnDropDuration = spawn;
            destroyDuration = destroy;
        }

        public void AnimateSwap(BaseGem gemA, BaseGem gemB, Vector3 posA, Vector3 posB, Action onComplete)
        {
            int completed = 0;
            void CheckDone()
            {
                completed++;
                if (completed >= 2) onComplete?.Invoke();
            }

            gemA.AnimateMove(posB, swapDuration, CheckDone);
            gemB.AnimateMove(posA, swapDuration, CheckDone);
        }

        public void AnimateFall(BaseGem gem, Vector3 targetPos, int cellDistance, Action onComplete)
        {
            float duration = fallDurationPerCell * cellDistance;
            gem.AnimateMove(targetPos, duration, onComplete);
        }

        public void AnimateSpawnDrop(BaseGem gem, Vector3 startPos, Vector3 targetPos, Action onComplete)
        {
            gem.transform.position = startPos;
            gem.AnimateMove(targetPos, spawnDropDuration, onComplete);
        }

        public void AnimateDestroy(BaseGem gem, Action onComplete)
        {
            gem.Destroy(onComplete);
        }

        public void AnimateHintPulse(BaseGem gem, float duration)
        {
            StartCoroutine(HintPulseCoroutine(gem, duration));
        }

        private IEnumerator HintPulseCoroutine(BaseGem gem, float duration)
        {
            while (true)
            {
                yield return StartCoroutine(AnimationHelper.PunchScale(gem.transform, 0.2f, duration));
                yield return new WaitForSeconds(0.2f);
            }
        }

        public void StopAllAnimations()
        {
            StopAllCoroutines();
        }
    }
}
