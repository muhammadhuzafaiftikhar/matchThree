using Match3.SpecialGems;
using UnityEngine;

namespace Match3.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Match3/Special Gem Definition")]
    public class SpecialGemDefinition : ScriptableObject
    {
        [Header("Identity")]
        public SpecialGemType specialType;

        [Header("Visuals")]
        [Tooltip("Overlay sprite. Leave empty for auto-generated.")]
        public Sprite overlaySprite;

        [Header("Audio")]
        public AudioClip activationSound;
    }
}
