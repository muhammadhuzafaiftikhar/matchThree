using System;

namespace Match3.Interfaces
{
    public interface IDestructible
    {
        bool IsDestroying { get; }
        void Destroy(Action onComplete);
    }
}
