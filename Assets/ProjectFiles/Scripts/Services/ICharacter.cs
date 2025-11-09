using System.Collections.Generic;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface ICharacter
    {
        Transform CharacterTransform { get; }
        List<Collider> AllColliders { get; }
        void Init();
        void SetCollisionsWithAllColliders(bool defaultCollision);
        void CharacterTick();
        void CharacterFixedTick();
    }
}