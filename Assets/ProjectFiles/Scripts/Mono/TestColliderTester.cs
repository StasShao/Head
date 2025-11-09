using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using static ProjectFiles.Scripts.GameCoreLibrary.GameCoreLibrary;

namespace ProjectFiles.Scripts.Mono
{
    public class TestColliderTester : MonoBehaviour
    {
        private List<ITarget> _cachedTargets = new();
        private List<Collider> _cachedColliders = new();

        private void OnCollisionEnter(Collision collision)
        {
            if(ColliderCache.TryGetCachedElement(ref _cachedTargets, ref _cachedColliders,collision.collider,out ITarget target))
            {
                target.TargetObject.SetActive(false);
            }
        }
    }
}