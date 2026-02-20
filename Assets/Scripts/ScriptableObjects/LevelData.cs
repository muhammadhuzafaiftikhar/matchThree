using UnityEngine;

namespace Match3.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Match3/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Level Info")]
        public int levelNumber;
        public string levelName;

        [Header("Board")]
        public BoardConfig boardConfig;

        [Header("Objective")]
        [Range(5, 50)] public int totalMoves = 20;
        public int targetScore = 5000;

        [Header("Star Thresholds")]
        public int oneStarScore = 3000;
        public int twoStarScore = 6000;
        public int threeStarScore = 10000;
    }
}
