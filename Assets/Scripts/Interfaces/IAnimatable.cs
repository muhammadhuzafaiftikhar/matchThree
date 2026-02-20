using System;
using UnityEngine;

namespace Match3.Interfaces
{
    public interface IAnimatable
    {
        void AnimateMove(Vector3 target, float duration, Action onComplete);
        void AnimateScale(Vector3 target, float duration, Action onComplete);
        void AnimateFade(float alpha, float duration, Action onComplete);
    }
}
