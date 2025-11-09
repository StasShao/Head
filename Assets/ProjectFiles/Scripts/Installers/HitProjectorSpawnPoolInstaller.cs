using System.Collections.Generic;
using ProjectFiles.Scripts.Mono.HitProjector;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class HitProjectorSpawnPoolInstaller:MonoInstaller
    {
        [SerializeField]private HitProjectorPrefab hitProjectorPrefab;
        [SerializeField] private int poolCount,maxPoolCount;
        [HideInInspector]public List<HitProjectorPrefab>  hitProjectorPrefabs = new();
        [SerializeField] private bool isAutoExpand;

        private void CreatePool()
        {
            for (int i = 0; i < poolCount; i++)
            {
                var instance = Instantiate(hitProjectorPrefab,Vector3.zero,Quaternion.identity,null);
                instance.Initialize();
                hitProjectorPrefabs.Add(instance);
                instance.gameObject.SetActive(false);
            }
        }

        private HitProjectorPrefab CreateNewHipProjeCtor()
        {
            var instance = Instantiate(hitProjectorPrefab,Vector3.zero,Quaternion.identity,null);
            instance.Initialize();
            hitProjectorPrefabs.Add(instance);
            instance.gameObject.SetActive(false);
            return instance;
        }
        public override void InstallBindings()
        {
            CreatePool();
            Container.Bind<HitProjectorSpawnPoolInstaller>().FromComponentInNewPrefab(this).AsSingle();
        }
        private HitProjectorPrefab GetHitPrefab()
        {
            foreach (var hitPrefab in hitProjectorPrefabs)
            {
                if (!hitPrefab.gameObject.activeInHierarchy)
                {
                    return hitPrefab;
                }
            }
            return null;
        }
        private bool TryGetHitPrefab(IHitProjector.HitProjectorType hitProjectorType,out HitProjectorPrefab hitProjetorPrefab)
        {
            var prefab =  GetHitPrefab();
            if (prefab != null && prefab.Type == hitProjectorType)
            {
                prefab.gameObject.SetActive(true);
                hitProjetorPrefab = prefab;
                return true;
            }
            if (isAutoExpand && hitProjectorPrefabs.Count < maxPoolCount)
            {
                var projetorPrefab = CreateNewHipProjeCtor();
                hitProjetorPrefab = projetorPrefab;
                projetorPrefab.gameObject.SetActive(true);
                return true;
            }
            hitProjetorPrefab = null;
            return false;
        }

        public void SpawnHitProjeCtor(IHitProjector.HitProjectorType hitProjectorType,Vector3 position, Quaternion rotation,Transform parent)
        {
            if (TryGetHitPrefab(hitProjectorType, out HitProjectorPrefab hitProjetorPrefab))
            {
                hitProjetorPrefab.transform.position = position;
                hitProjetorPrefab.transform.rotation = rotation;
                hitProjetorPrefab.transform.parent = parent;
            }
            else
            {
                Debug.LogError($"Hit Prefab {hitProjectorType} not found");
            }
        }
    }
}