using System.Collections.Generic;
using ProjectFiles.Scripts.Mono.VFXEffects;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Installers
{
    public class VFXSpawnPoolInstaller:MonoInstaller
    {
        [SerializeField]private VFXPrefab vfxPrefab;
        [SerializeField] private int poolCount,maxPoolCount;
        [HideInInspector]public List<VFXPrefab>  vfxPrefabs = new();
        [SerializeField] private bool isAutoExpand;

        private void CreatePool()
        {
            for (int i = 0; i < poolCount; i++)
            {
                var instance = Instantiate(vfxPrefab,Vector3.zero,Quaternion.identity,null);
                instance.Initialize();
                vfxPrefabs.Add(instance);
                instance.gameObject.SetActive(false);
            }
        }

        private VFXPrefab CreateNewEffect()
        {
            var instance = Instantiate(vfxPrefab,Vector3.zero,Quaternion.identity,null);
            instance.Initialize();
            vfxPrefabs.Add(instance);
            instance.gameObject.SetActive(false);
            return instance;
        }
        public override void InstallBindings()
        {
            CreatePool();
            Container.Bind<VFXSpawnPoolInstaller>().FromComponentInNewPrefab(this).AsSingle();
        }
        private VFXPrefab GetVFXPrefab()
        {
            foreach (var vfx in vfxPrefabs)
            {
                if (!vfx.gameObject.activeInHierarchy)
                {
                    return vfx;
                }
            }
            return null;
        }
        private bool TryGetVFXPrefab(IVFXEffect.VFXType vfxType,out VFXPrefab vfxPrefab)
        {
            var prefab =  GetVFXPrefab();
            if (prefab != null && prefab.Type == vfxType)
            {
                prefab.gameObject.SetActive(true);
                vfxPrefab = prefab;
                return true;
            }
            if (isAutoExpand && vfxPrefabs.Count < maxPoolCount)
            {
                var vfx = CreateNewEffect();
                vfxPrefab = vfx;
                vfx.gameObject.SetActive(true);
                return true;
            }
            vfxPrefab = null;
            return false;
        }

        public void SpawnVFX(IVFXEffect.VFXType vfxType,Vector3 position, Quaternion rotation)
        {
            if (TryGetVFXPrefab(vfxType, out VFXPrefab vfx))
            {
                vfx.transform.position = position;
                vfx.transform.rotation = rotation;
            }
            else
            {
                Debug.LogError($"VFX Prefab {vfxType} not found");
            }
        }
    }
}