using System.Collections;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using UnityEngine.VFX;

namespace ProjectFiles.Scripts.Mono.VFXEffects
{
    public class VFXPrefab:MonoBehaviour,IVFXEffect
    {
        [SerializeField]private IVFXEffect.VFXType vfxType;
        [SerializeField]private float lifetime;
        public IVFXEffect.VFXType Type { get;private set; }
        public VisualEffect VisualEffect { get;private set; }

        private void OnEnable()
        {
            StartCoroutine(LifeTimerDelay());
        }
        public void Initialize()
        {
            Type = vfxType;
            VisualEffect = GetComponentInChildren<VisualEffect>();
        }
        public void PlayEffectFromPositionToPointRotation(Vector3 position, Vector3 directionLook)
        {
            VisualEffect.transform.position = position;
            var direction = directionLook - position;
            var lookRotation = Quaternion.LookRotation(direction);
            VisualEffect.transform.rotation = lookRotation;
            VisualEffect.Play();
        }
        private IEnumerator LifeTimerDelay()
        {
            yield return new WaitForSeconds(lifetime);
            gameObject.SetActive(false);
        }
    }
}