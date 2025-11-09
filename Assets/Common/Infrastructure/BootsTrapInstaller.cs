using ProjectFiles.Scripts.GameCoreLibrary;
using ProjectFiles.Scripts.Mono;
using ProjectFiles.Scripts.Mono.CacheData;
using ProjectFiles.Scripts.Mono.GameEvents;
using ProjectFiles.Scripts.Services;
using Zenject;

namespace Common.Infrastructure
{
    public class BootsTrapInstaller:MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IInputControllable>().To<InputController>().AsSingle();
            Container.Bind<IColliderCache<IWeapon>>().To<WeaponColliderCacheData>().AsSingle();
            Container.Bind<ISlowMotionEvent>().To<SlowMotionGameEvent>().AsSingle();
            Container.Bind<IColliderCache<IDamageable>>().To<DamageableColliderCacheData>().AsSingle();
        }
    }
}