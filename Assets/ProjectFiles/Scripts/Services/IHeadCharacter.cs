using System.Collections.Generic;
using ProjectFiles.Scripts.Mono;
using ProjectFiles.Scripts.Settings.HeadCharacterSettings;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IHeadCharacter:ICharacter
    {
        PlayerCharacter PlayerCharacter { get; }
        HeadCharacterSettings  Settings { get; }
        List<ConfigurableJoint> AllJoins { get; }
        Transform[] EyesTransforms { get; }
        void SetPlayerCharacter(PlayerCharacter playerCharacter);
    }
}