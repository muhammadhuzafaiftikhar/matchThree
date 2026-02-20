using Match3.Gems;
using UnityEngine;

namespace Match3.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Match3/Gem Definition")]
    public class GemDefinition : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Unique color type for this gem")]
        public GemColor gemColor;

        [Header("Visuals")]
        [Tooltip("Sprite for this gem. Leave empty for auto-generated circle.")]
        public Sprite gemSprite;

        [Tooltip("Fallback color used when generating default sprite")]
        public Color32 defaultColor;

        [Header("Audio")]
        [Tooltip("Sound when this gem is matched. Leave empty for default.")]
        public AudioClip matchSound;
    }
}
