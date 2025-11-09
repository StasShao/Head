using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IPlayerCharacter:ICharacter

    {
    CharacterController PlayerCharacterController { get; }
    IGrabber Grabber { get; }
    Transform ViewTransform { get; }
    Transform HandWeaponHolder { get; }
    Camera PlayerCamera { get; }
    }
}