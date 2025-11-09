using UnityEngine;
using UnityEngine.VFX;

namespace ProjectFiles.Scripts.Services
{
    public interface IVFXEffect
    {
        VFXType Type { get; }
        VisualEffect VisualEffect { get; }
        void Initialize();
        void PlayEffectFromPositionToPointRotation(Vector3 position, Vector3 directionLook);
        enum VFXType
        {
            BLOOD,
            HIT,
            DEATH
        }
    }
}