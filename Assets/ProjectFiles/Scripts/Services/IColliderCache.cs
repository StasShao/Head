using System.Collections.Generic;
using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface IColliderCache<T>
    {
        List<Collider> CachedColliders { get; }
        List<T> CachedElements { get; }
    }
}