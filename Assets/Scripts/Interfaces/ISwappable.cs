using System;

namespace Match3.Interfaces
{
    public interface ISwappable
    {
        int GridX { get; set; }
        int GridY { get; set; }
        void SwapWith(ISwappable other, Action onComplete);
    }
}
