using UnityEngine;

namespace ProjectFiles.Scripts.Services
{
    public interface ITarget
    {
        GameObject TargetObject { get; }
        void Init();
    }
}