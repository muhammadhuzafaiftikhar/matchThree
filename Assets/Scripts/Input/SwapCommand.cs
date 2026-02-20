using UnityEngine;

namespace Match3.Input
{
    public struct SwapCommand
    {
        public int FromX;
        public int FromY;
        public int ToX;
        public int ToY;

        public SwapCommand(int fromX, int fromY, int toX, int toY)
        {
            FromX = fromX;
            FromY = fromY;
            ToX = toX;
            ToY = toY;
        }

        public SwapCommand(Vector2Int from, Vector2Int to)
        {
            FromX = from.x;
            FromY = from.y;
            ToX = to.x;
            ToY = to.y;
        }

        public bool IsValid => FromX != ToX || FromY != ToY;
    }
}
