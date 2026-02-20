using UnityEngine;

namespace Match3.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Match3/Audio Config")]
    public class AudioConfig : ScriptableObject
    {
        [Header("Gameplay")]
        public AudioClip swapSound;
        public AudioClip matchSound;
        public AudioClip cascadeSound;
        public AudioClip specialActivateSound;

        [Header("UI")]
        public AudioClip buttonClickSound;
        public AudioClip gameOverSound;
        public AudioClip levelCompleteSound;
    }
}
