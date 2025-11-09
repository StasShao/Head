using System.Collections;
using ProjectFiles.Scripts.Installers;
using ProjectFiles.Scripts.Services;
using ProjectFiles.Scripts.Settings.Sounds;
using UnityEngine;
using Zenject;

namespace ProjectFiles.Scripts.Mono.Damage
{
    [RequireComponent(typeof(AudioSource))]
    public class DamageMaker:MonoBehaviour,IDamageMaker,ISoundPlayer
    {
        [SerializeField] private SoundsSettings soundSettings;
        private IColliderCache<IDamageable> _damageableCacheData;
        private ISlowMotionEvent _slowMotionEvent;
        private VFXSpawnPoolInstaller _vfxSpawnPoolInstaller;
        private HitProjectorSpawnPoolInstaller _hitProjectorSpawnPoolInstaller;
        private GameCoreLibrary.GameCoreLibrary.SoundPlayer _soundPlayer;
        [Inject]
        private void Construct(IColliderCache<IDamageable> damageableData)
        {
            _damageableCacheData = damageableData;
            AudioPlayerSource = GetComponent<AudioSource>();
            SoundSettings = soundSettings;
            _soundPlayer = new GameCoreLibrary.GameCoreLibrary.SoundPlayer(this);
        }
        [Inject]
        private void HitProjectorConstruct(HitProjectorSpawnPoolInstaller hitProjectorSpawnPoolInstaller)
        {
            _hitProjectorSpawnPoolInstaller = hitProjectorSpawnPoolInstaller;
        }
        [Inject]
        private void GameEventConstruct(ISlowMotionEvent slowMotionEvent)
        {
            _slowMotionEvent = slowMotionEvent;
        }
        [Inject]
        private void VfxEffectPoolConstruct(VFXSpawnPoolInstaller vfxSpawnPoolInstaller)
        {
            _vfxSpawnPoolInstaller = vfxSpawnPoolInstaller;
        }
        public void Damage(Collision other)
        {
            var cachedElements = _damageableCacheData.CachedElements;
            var cachedColliders = _damageableCacheData.CachedColliders;
            if(GameCoreLibrary.GameCoreLibrary.ColliderCache.TryGetCachedElement<IDamageable>(
                ref cachedElements,
                ref cachedColliders,
                other.collider,
                out IDamageable damageable)&&other.impulse.magnitude>5)
            {
                _soundPlayer.PlayRandomSound();
                damageable.TakeDamage();
                StartCoroutine(SlowMotionDelay());
                var dir = other.contacts[0].point - transform.position;
                var lookRotation = Quaternion.LookRotation(dir);
                _vfxSpawnPoolInstaller.SpawnVFX(IVFXEffect.VFXType.BLOOD,
                    other.contacts[0].point, 
                    lookRotation);
                _hitProjectorSpawnPoolInstaller.SpawnHitProjeCtor(IHitProjector.HitProjectorType.BLOOD,
                    other.contacts[0].point, 
                    lookRotation,
                    other.collider.transform);
                Debug.Log("Damageable collided with " + other.collider.gameObject.name);
            }
        }

        private void OnCollisionEnter(Collision other)
        {
            Damage(other);
        }

        private IEnumerator SlowMotionDelay()
        {
            _slowMotionEvent.ChangeGameState(ISlowMotionEvent.EventGameState.SLOWMOTION);
            yield return new WaitForSeconds(1.5f);
            _slowMotionEvent.ChangeGameState(ISlowMotionEvent.EventGameState.RESUME);
        }

        public AudioSource AudioPlayerSource { get; private set; }
        public SoundsSettings SoundSettings { get; private set; }
    }
}