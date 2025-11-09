using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Mono
{
    public class CharacterGrabber:MonoBehaviour,IGrabber
    {
        private GameCoreLibrary.GameCoreLibrary.Grabber _grabber;
        [Inject]
        private void Construct(IInputControllable inputControllable,IColliderCache<IWeapon> weaponCacheData)
        {
            _grabber = new GameCoreLibrary.GameCoreLibrary.Grabber(inputControllable,weaponCacheData,this);
        }
        public ICharacter Owner { get;private set; }
        public IWeapon EquippedWeapon { get;private set; }
        public void SetOwner(ICharacter owner)
        {
            Owner = owner;
        }
        public void EquipWeapon(IWeapon weapon)
        {
            EquippedWeapon = weapon;
        }

        public void DropWeapon()
        {
            if (EquippedWeapon != null)
            {
                EquippedWeapon.SetWeaponOwner(null);
            }
            EquipWeapon(null);
        }

        private void OnTriggerStay(Collider other)
        {
            _grabber.OnGrabStay(other);
        }

        private void Update()
        {
            _grabber.Tick();
        }
    }
}