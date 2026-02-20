using UnityEngine;

namespace Match3.Interfaces
{
    public interface IInputReceiver
    {
        void OnGemSelected(Vector2Int gridPos);
        void OnSwipeDetected(Vector2Int from, Vector2Int to);
    }
}
