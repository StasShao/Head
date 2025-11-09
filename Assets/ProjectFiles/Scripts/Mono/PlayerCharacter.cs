using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Mono
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerCharacter:CharacterBase,IPlayerCharacter
    {
        [SerializeField]private Transform viewTransform,weaponHolderTransform;
        private GameCoreLibrary.GameCoreLibrary.PlayerCharacterMotion _playerCharacterMotion;
        public CharacterController PlayerCharacterController { get;private set; }
        public IGrabber Grabber { get;private set; }
        public Transform ViewTransform { get;private set; }
        public Transform HandWeaponHolder { get;private set; }
        public Camera PlayerCamera { get;private set; }
        private IInputControllable _input;
        [Inject]
        private void Construct(IInputControllable inputControllable)
        {
            _input = inputControllable;
        }
        protected override void CharacterUpdate()
        {
            _playerCharacterMotion.Tick();
        }
        protected override void CharacterFixedUpdate()
        {
            
        }
        protected override void CharacterInitialize()
        {
            ViewTransform = viewTransform;
            HandWeaponHolder = weaponHolderTransform;
            PlayerCamera = Camera.main;
            PlayerCharacterController = GetComponent<CharacterController>();
            Grabber = GetComponentInChildren<IGrabber>();
            Grabber.SetOwner(this);
            _playerCharacterMotion = new GameCoreLibrary.GameCoreLibrary.PlayerCharacterMotion(this,_input);
        }
    }
}