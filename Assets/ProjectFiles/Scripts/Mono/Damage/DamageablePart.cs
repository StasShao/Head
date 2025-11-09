using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.Sounds;
using UnityEngine;

namespace ProjectFiles.Scripts.Mono.Damage
{
    [RequireComponent(typeof(AudioSource))]
    public class DamageablePart:MonoBehaviour,IDamageable,ISoundPlayer
    {
        [SerializeField]private SoundsSettings soundSettings;
        private GameCoreLibrary.GameCoreLibrary.SoundPlayer _soundPlayer;
        public void TakeDamage()
        {
            _soundPlayer.PlayRandomSound();
        }
        public void Initialize()
        {
            AudioPlayerSource = GetComponent<AudioSource>();
            SoundSettings = soundSettings;
            _soundPlayer = new GameCoreLibrary.GameCoreLibrary.SoundPlayer(this);
        }

        public AudioSource AudioPlayerSource { get; private set; }
        public SoundsSettings SoundSettings { get; private set; }
    }
}