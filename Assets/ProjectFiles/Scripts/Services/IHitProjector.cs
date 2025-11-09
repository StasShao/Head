using UnityEngine.Rendering.Universal;

namespace ProjectFiles.Scripts.Services
{
    public interface IHitProjector
    {
        HitProjectorType Type{ get; }
        DecalProjector DecalProjector { get; }
        void Initialize();

        enum HitProjectorType
        {
            BLOOD,
            STONE,
            SPRING
        }
    }
}