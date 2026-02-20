using Match3.Gems;

namespace Match3.Interfaces
{
    public interface IMatchable
    {
        GemColor Color { get; }
        bool IsMatchable { get; }
    }
}
