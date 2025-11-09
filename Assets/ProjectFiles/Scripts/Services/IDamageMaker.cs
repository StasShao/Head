using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IDamageMaker
    {
        void Damage(Collision other);
    }
}