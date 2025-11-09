using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Base
{
    public abstract class CharacterBase:MonoBehaviour,ICharacter
    {
        public Transform CharacterTransform { get;private set; }
        public List<Collider> AllColliders { get; private set; } = new();
        protected abstract void  CharacterUpdate();
        protected abstract void  CharacterFixedUpdate();
        protected abstract void  CharacterInitialize();
        public void Init()
        {
           CharacterTransform = transform;
           var colliders = GetComponentsInChildren<Collider>();
           for (int i = 0; i < colliders.Length; i++)
           {
               var other = colliders[i];
               AllColliders.Add(other);
           }
           CharacterInitialize();
        }
        public void SetCollisionsWithAllColliders(bool defaultCollision)
        {
            for (int i = 0; i < AllColliders.Count; i++)
            {
                var other = AllColliders[i];
                for (int j = 0; j < AllColliders.Count; j++)
                {
                    var nextOther = AllColliders[j];
                    if (other == nextOther)continue;
                    Physics.IgnoreCollision(other, nextOther, defaultCollision);
                }
            }
        }
        public void CharacterTick()
        {
            CharacterUpdate();
        }

        public void CharacterFixedTick()
        {
            CharacterFixedUpdate();
        }
    }
}