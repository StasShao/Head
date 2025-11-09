using System.Collections.Generic;
using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.HeadCharacterSettings;
using UnityEngine;

namespace ProjectFiles.Scripts.Mono
{
    public class HeadCharacter:CharacterBase,IHeadCharacter
    {
        [SerializeField] private Transform[] eyesTransforms;
        [SerializeField] private HeadCharacterSettings headCharacterSettings;
        private GameCoreLibrary.GameCoreLibrary.HeadCharacterBehaviour _characterBehaviour;
        public PlayerCharacter PlayerCharacter { get; private set; }
        public HeadCharacterSettings Settings { get;private set; }
        public List<ConfigurableJoint> AllJoins { get; private set; } = new();
        public Transform[] EyesTransforms { get;private set; }
        public void SetPlayerCharacter(PlayerCharacter playerCharacter)
        {
            PlayerCharacter = playerCharacter;
        }
        protected override void CharacterUpdate()
        {
            _characterBehaviour.Tick();
        }
        protected override void CharacterFixedUpdate()
        {
            
        }
        protected override void CharacterInitialize()
        {
            Settings = headCharacterSettings;
            EyesTransforms = eyesTransforms;
            var damageables = GetComponentsInChildren<IDamageable>();
            foreach (var damageable in damageables)
            {
                damageable.Initialize();
            }
            var joints = GetComponentsInChildren<ConfigurableJoint>();
            for (int i = 0; i < joints.Length; i++)
            {
                var joint = joints[i];
                AllJoins.Add(joint);
            }
            _characterBehaviour = new GameCoreLibrary.GameCoreLibrary.HeadCharacterBehaviour(this, PlayerCharacter);
        }
    }
}