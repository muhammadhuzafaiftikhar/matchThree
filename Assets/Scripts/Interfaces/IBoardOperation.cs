using System;

namespace Match3.Interfaces
{
    public interface IBoardOperation
    {
        void Execute(Action onComplete);
    }
}
