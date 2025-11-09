using UnityEngine;

namespace ProjectFiles.Scripts.Settings.Sounds
{
    [CreateAssetMenu(menuName = "Sounds Settings")]
    public class SoundsSettings:ScriptableObject
    {
        [SerializeField]private AudioClip[] audioClips;
        public AudioClip[] AudioClips {get{return audioClips;}}
    }
}