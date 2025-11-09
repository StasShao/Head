using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Base
{
    public abstract class WeaponBase:MonoBehaviour,IWeapon
    {
        [SerializeField] private Rigidbody weaponHandleBody;
        [SerializeField] private IWeapon.WeaponType weaponType;
        public Rigidbody WeaponHandleBody { get;private set; }
        public List<Collider> AllWeaponColliders { get; private set; } = new();
        public IWeapon.WeaponState State { get;private set; }
        public IWeapon.WeaponType Type { get;private set; }
        public ICharacter WeaponOwner { get;private set; }
        protected abstract void Init();
        protected abstract void Tickable();
        public void SetWeaponOwner(ICharacter owner)
        {
           
            if (owner != null)
            {
                State = IWeapon.WeaponState.GRAB;
                for (int i = 0; i < AllWeaponColliders.Count; i++)
                {
                    var otherPrevious = AllWeaponColliders[i];
                    for (int j = 0; j < owner.AllColliders.Count; j++)
                    {
                        var otherNext = owner.AllColliders[j];
                        Physics.IgnoreCollision(otherPrevious,otherNext,true);
                    }
                }
            }
            else
            {
                State = IWeapon.WeaponState.DROPED;
                if (WeaponOwner != null)
                {
                    WeaponHandleBody.isKinematic = false;
                    for (int i = 0; i < AllWeaponColliders.Count; i++)
                    {
                        var otherPrevious = AllWeaponColliders[i];
                        for (int j = 0; j < WeaponOwner.AllColliders.Count; j++)
                        {
                            var otherNext = WeaponOwner.AllColliders[j];
                            Physics.IgnoreCollision(otherPrevious,otherNext,false);
                        }
                    }
                }
            }
            WeaponOwner  = owner;
            Debug.Log(WeaponOwner);
        }
        public void WeaponTick()
        {
            if(State==IWeapon.WeaponState.GRAB)
            {
                WeaponHandleBody.isKinematic = true;
                var player = (IPlayerCharacter)WeaponOwner;//When player owner
                if (player != null)
                {
                    WeaponHandleBody.position = player.HandWeaponHolder.position;
                    WeaponHandleBody.rotation = player.HandWeaponHolder.rotation;
                }
            }
            Tickable();
        }
        public void Initialize()
        {
            WeaponHandleBody = weaponHandleBody;
            Type = weaponType;
            var allColliders = GetComponentsInChildren<Collider>();
            for (int i = 0; i < allColliders.Length; i++)
            {
                var other = allColliders[i];
                AllWeaponColliders.Add(other);
            }
            Init();
        }

        private void Awake()
        {
            Initialize();
        }
    }
}