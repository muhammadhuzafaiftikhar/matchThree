using UnityEngine;

namespace Match3.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Match3/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Scoring")]
        public int baseGemScore = 50;
        [Range(1f, 3f)] public float cascadeMultiplier = 1.5f;

        [Header("Animation Speeds")]
        [Range(0.1f, 0.5f)] public float swapDuration = 0.2f;
        [Range(0.1f, 0.5f)] public float destroyDuration = 0.25f;
        [Range(0.05f, 0.2f)] public float fallDurationPerCell = 0.08f;
        [Range(0.1f, 0.5f)] public float spawnDropDuration = 0.3f;

        [Header("Hint")]
        [Range(2f, 10f)] public float hintDelay = 5f;
        [Range(0.5f, 2f)] public float hintPulseDuration = 0.8f;
    }
}
