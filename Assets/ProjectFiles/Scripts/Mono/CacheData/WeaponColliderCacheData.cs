using System.Collections.Generic;
using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Mono.CacheData
{
    public class WeaponColliderCacheData:IColliderCache<IWeapon>
    {
        public List<Collider> CachedColliders { get; private set; } = new();
        public List<IWeapon> CachedElements { get;private set; } = new();
    }
}