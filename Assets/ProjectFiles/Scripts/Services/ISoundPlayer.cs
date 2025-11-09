using ProjectFiles.Scripts.Settings.Sounds;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface ISoundPlayer
    {
        AudioSource AudioPlayerSource { get; }
        SoundsSettings SoundSettings { get; }
    }
}