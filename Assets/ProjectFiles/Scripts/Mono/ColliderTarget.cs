using ProjectFiles.Scripts.Services;
using UnityEngine;

namespace ProjectFiles.Scripts.Mono
{
    public class ColliderTarget : MonoBehaviour, ITarget
    {
        public GameObject TargetObject { get; private set; }

        public void Init()
        {
            TargetObject = gameObject;
        }
        private void Awake()
        {
            Init();
        }
    }
}