using System.Collections.Generic;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IWeapon
    {
        Rigidbody WeaponHandleBody { get; }
        List<Collider> AllWeaponColliders { get; }
        WeaponState  State { get; }
        WeaponType Type { get; }
        ICharacter WeaponOwner { get; }
        void SetWeaponOwner(ICharacter owner);
        void WeaponTick();
        void Initialize();
        enum WeaponType
        {
            MELEE,
            RANGE
        }
        enum WeaponState
        {
            GRAB,
            DROPED
        }
    }
}