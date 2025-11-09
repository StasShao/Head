using System.Collections;
using ProjectFiles.Scripts.Services;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ProjectFiles.Scripts.Mono.HitProjector
{
    public class HitProjectorPrefab:MonoBehaviour,IHitProjector
    {
        [SerializeField]private IHitProjector.HitProjectorType hitProjectorType;
        public IHitProjector.HitProjectorType Type { get;private set; }
        public DecalProjector DecalProjector { get;private set; }

        private void OnEnable()
        {
            StartCoroutine(LifeTimerDelay());
        }
        

        public void Initialize()
        {
            DecalProjector = GetComponent<DecalProjector>();
            Type = hitProjectorType;
        }

        private IEnumerator LifeTimerDelay()
        {
            yield return new WaitForSeconds(2.0f);
            transform.parent = null;
            gameObject.SetActive(false);
        }
    }
}