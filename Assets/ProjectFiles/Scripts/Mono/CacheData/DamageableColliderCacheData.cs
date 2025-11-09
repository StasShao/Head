using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Mono.CacheData
{
    public class DamageableColliderCacheData:IColliderCache<IDamageable>
    {
        public List<Collider> CachedColliders { get; private set; } = new();
        public List<IDamageable> CachedElements { get;private set; } = new();
    }
}