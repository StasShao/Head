using System.Collections.Generic;
using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Mono;
using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.GameCoreLibrary
{
    public class GameCoreLibrary
    {
        #region Character 
        public class CharacterBehaviour
        {
            private readonly List<ICharacter> _characters = new();
            public CharacterBehaviour(List<ICharacter> characters,bool isAllCollide)
            {
                _characters = characters;
                foreach (var character in _characters)
                {
                    character.SetCollisionsWithAllColliders(isAllCollide);
                }
            }
            public void Tick()
            {
                foreach (var character in _characters)
                {
                    character.CharacterTick();
                }
            }

            public void FixedTick()
            {
                foreach (var character in _characters)
                {
                    character.CharacterFixedTick();
                }
            }
        }
        public class HeadCharacterBehaviour
        {
            private IHeadCharacter _headCharacter;
            private readonly PlayerCharacter _player;

            public HeadCharacterBehaviour(IHeadCharacter headCharacter,PlayerCharacter player)
            {
                _headCharacter = headCharacter;
                _player =  player;
            }

            private float DistanceBetweanCharacters()
            {
                var distance = Vector3.Distance(
                    _player.transform.position,
                    _headCharacter.CharacterTransform.position);
                return distance;
            }

            private void lookToPlayer()
            {
                if(_player ==  null)return;
                var eyesTransforms = _headCharacter.EyesTransforms;
                for (int i = 0; i < eyesTransforms.Length; i++)
                {
                    var eyeTransform = eyesTransforms[i];
                    var direction = _player.transform.position - eyeTransform.position;
                    var directionXZ = new Vector3(direction.x, 0, direction.z);
                    var inverseDirectionXZ = -directionXZ; 
                    var lookRotation = Quaternion.LookRotation(inverseDirectionXZ);
                    var yRotation = Mathf.Clamp(lookRotation.eulerAngles.y,
                        _headCharacter.Settings.MinEyesRotationY,
                        _headCharacter.Settings.MaxEyesRotationY);
                    eyeTransform.transform.rotation = Quaternion.Euler(lookRotation.eulerAngles.x, yRotation, lookRotation.eulerAngles.z);
                }
            }
            public void Tick()
            {
                lookToPlayer();
            }
        }
        public class PlayerCharacterMotion
        {
            private readonly IPlayerCharacter _playerCharacter;
            private readonly IInputControllable _inputControllable;
            private const float Gravity = -9.81f;
            private float _weaponHolderPositionX,_weaponHolderPositionY,_weaponHolderPositionZ;

            public PlayerCharacterMotion(IPlayerCharacter playerCharacter,IInputControllable inputControllable)
            {
                _inputControllable = inputControllable;
                _playerCharacter = playerCharacter;
                _playerCharacter.PlayerCamera.transform.parent = _playerCharacter.ViewTransform;
                _playerCharacter.PlayerCamera.transform.position = _playerCharacter.ViewTransform.position;
                _playerCharacter.PlayerCamera.transform.rotation = _playerCharacter.ViewTransform.rotation;
            }

            public void Tick()
            {
                Motion();
                TurningHandleWeaponHolderFromPosition();
            }
            private void Motion()//Configure player settings and add values o settings
            {
                _playerCharacter.PlayerCharacterController.Move(_playerCharacter.PlayerCharacterController.transform.forward * _inputControllable.Vertical*0.02f);
                _playerCharacter.PlayerCharacterController.Move(_playerCharacter.PlayerCharacterController.transform.right *  _inputControllable.Horizontal*0.02f);
                if (!_inputControllable.IsWeaponAim)
                {
                    _playerCharacter.ViewTransform.Rotate(-_inputControllable.MouseY, 0, 0);
                    _playerCharacter.PlayerCharacterController.transform.Rotate(0, _inputControllable.MouseX, 0);
                }
                else
                {
                    _weaponHolderPositionX = Mathf.Clamp(_weaponHolderPositionX + _inputControllable.MouseX * Time.deltaTime * 10, -2, 2);
                    _weaponHolderPositionY = Mathf.Clamp(_weaponHolderPositionY + _inputControllable.MouseY* Time.deltaTime * 10, -2, 2);
                    _playerCharacter.HandWeaponHolder.localPosition = new Vector3(
                        _weaponHolderPositionX,
                        _weaponHolderPositionY,
                        2);
                }
                if (!_playerCharacter.PlayerCharacterController.isGrounded)
                {
                    _playerCharacter.PlayerCharacterController.Move(Vector3.up * Gravity * Time.deltaTime);
                }
            }

            private void TurningHandleWeaponHolderFromPosition()//Configure player settings and add values o settings
            {
                if (_playerCharacter.HandWeaponHolder.localPosition.x >= 1)
                {
                    var rotation = Quaternion.Euler(_playerCharacter.HandWeaponHolder.localRotation.x,
                       60,
                        _playerCharacter.HandWeaponHolder.localRotation.z);
                    _playerCharacter.HandWeaponHolder.localRotation = Quaternion.Lerp(
                        _playerCharacter.HandWeaponHolder.localRotation,
                        rotation,
                        10 * Time.deltaTime );
                }
                if (_playerCharacter.HandWeaponHolder.localPosition.x <= -1)
                {
                    var rotation = Quaternion.Euler(_playerCharacter.HandWeaponHolder.localRotation.x,
                        -60,
                        _playerCharacter.HandWeaponHolder.localRotation.z);
                    _playerCharacter.HandWeaponHolder.localRotation = Quaternion.Lerp(
                        _playerCharacter.HandWeaponHolder.localRotation,
                        rotation,
                        10 * Time.deltaTime);
                }

                if (_playerCharacter.HandWeaponHolder.localPosition.x < 1 &&
                    _playerCharacter.HandWeaponHolder.localPosition.x > -1)
                {
                    var rotation = Quaternion.Euler(_playerCharacter.HandWeaponHolder.localRotation.x,
                        0,
                        _playerCharacter.HandWeaponHolder.localRotation.z);
                    _playerCharacter.HandWeaponHolder.localRotation = Quaternion.Lerp(
                        _playerCharacter.HandWeaponHolder.localRotation,
                        rotation,
                        10 * Time.deltaTime);
                }
            }
        }
        #endregion

        #region Grabber

        public class Grabber
        {
            private readonly IInputControllable _inputControllable;
            private readonly IColliderCache<IWeapon> _weaponColliderCache;
            private readonly IGrabber _grabber;

            public Grabber(IInputControllable inputControllable,IColliderCache<IWeapon> weaponColliderCache,IGrabber grabber)
            {
                _inputControllable = inputControllable;
                _weaponColliderCache = weaponColliderCache;
                _grabber = grabber;
            }
            public void OnGrabStay(Collider other)
            {
                var cachedElements = _weaponColliderCache.CachedElements;
                var cachedColliders = _weaponColliderCache.CachedColliders;
                if(_inputControllable.Grab&&ColliderCache.TryGetCachedElement<IWeapon>(ref cachedElements,ref cachedColliders,other,out IWeapon weapon))
                {
                    if (_grabber.EquippedWeapon != null)
                    {
                        _grabber.EquippedWeapon.SetWeaponOwner(null);
                        _grabber.EquipWeapon(null);
                    }
                    weapon.SetWeaponOwner(_grabber.Owner);
                    _grabber.EquipWeapon(weapon);
                }
            }

            public void Tick()
            {
                if (_grabber.EquippedWeapon != null)
                {
                    _grabber.EquippedWeapon.WeaponTick();
                    if (_inputControllable.Drop)
                    {
                        _grabber.DropWeapon();
                        _grabber.EquipWeapon(null);
                    }
                }
            }
        }
        #endregion
        
        #region Input
        public class InputManager
        {
            private readonly IInputControllable _inputControllable;

            public InputManager(IInputControllable inputControllable)
            {
                _inputControllable = inputControllable;
            }
            public void InputUpdate()
            {
                OnPcInput();
            }
            private void OnPcInput()
            {
                _inputControllable.SetDirection(Input.GetAxis("Vertical"), Input.GetAxis("Horizontal"));
                _inputControllable.SetMouseDirection(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
                _inputControllable.DropInput(Input.GetKey(KeyCode.C));
                _inputControllable.GrabInput(Input.GetKey(KeyCode.E));
                _inputControllable.WeaponAim(Input.GetMouseButton(0));
            }
        }
        #endregion
        
        #region Cache
        public static class ColliderCache
        {
            public static bool TryGetCachedElement<T>(ref List<T> cachedElements, ref List<Collider> cachedColliders, Collider other, out T outElement)
            {
                for (int i = 0; i < cachedElements.Count; i++)
                {
                    var element = cachedElements[i];
                    var collider = cachedColliders[i];
                    if (collider == other)
                    {
                        outElement = element;
                        Debug.Log("Use cache");
                        return true;
                    }
                }
                if (!cachedColliders.Contains(other) && other.TryGetComponent<T>(out T newElement))
                {
                    cachedColliders.Add(other);
                    cachedElements.Add(newElement);
                    outElement = newElement;
                    Debug.Log("New cache");
                    return true;
                }
                outElement = default;
                return false;
            }
        }
        #endregion
        
        #region Spawner

        public class CharacterSpawner
        {
            public List<CharacterBase> Characters = new();

            public CharacterSpawner(CharacterBase prefab,Transform spawnTransform)
            {
                var inst = MonoBehaviour.Instantiate(prefab, spawnTransform.position, spawnTransform.rotation, null);
                inst.Init();
                Characters.Add(inst);
            }
        }
        #endregion

        #region Sound player

        public class SoundPlayer
        {
            private readonly ISoundPlayer _soundPlayer;

            public SoundPlayer(ISoundPlayer soundPlayer)
            {
                _soundPlayer = soundPlayer;
            }

            public void PlayRandomSound()
            {
                var randomSound = GetRandomClip();
                _soundPlayer.AudioPlayerSource.clip = randomSound;
                _soundPlayer.AudioPlayerSource.PlayOneShot(randomSound);
            }

            private AudioClip GetRandomClip()
            {
                var randomIndex = Random.Range(0, _soundPlayer.SoundSettings.AudioClips.Length);
                return _soundPlayer.SoundSettings.AudioClips[randomIndex];
            }
        }
        #endregion
    }
}

