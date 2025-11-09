using System.Collections.Generic;
using ProjectFiles.Scripts.Base;
using ProjectFiles.Scripts.Mono;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class CharacterSpawnerInstaller:MonoInstaller
    {
        [SerializeField] private HeadCharacter headPrefab;
        [SerializeField] private PlayerCharacter playerPrefab;
        [SerializeField] private Transform spawnTransform;
        private void Init()
        {
            var player = Container.InstantiatePrefabForComponent<PlayerCharacter>(playerPrefab
                , spawnTransform.position, spawnTransform.rotation,null);
            var head = Container.InstantiatePrefabForComponent<HeadCharacter>(headPrefab,
                spawnTransform.position, spawnTransform.rotation,null);
            player.Init();
            head.SetPlayerCharacter(player);
            head.Init();
            Container.Bind<HeadCharacter>().FromInstance(head).AsSingle();
            Container.Bind<PlayerCharacter>().FromInstance(player).AsSingle();
            player.gameObject.SetActive(false);
            head.gameObject.SetActive(false);
        }
        public override void InstallBindings()
        {
            Init();
        }
    }
}