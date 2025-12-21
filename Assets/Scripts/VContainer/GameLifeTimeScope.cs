using Controller;
using Event;
using Game;
using ObjectPool;
using ScriptableObject;
using Service;
using UI;
using UnityEngine;

namespace VContainer
{
    using Unity;

    public class GameLifeTimeScope : LifetimeScope
    {
        [SerializeField] private GridConfig gridConfig;
        [SerializeField] private LevelDatabase levelDatabase;
        [SerializeField] private GridPlaceable gridPlaceable;
        [SerializeField] private GameObject gridPrefab;
        [SerializeField] private GamePanel gamePanel;
        [SerializeField] private PanelLibrary panelLibrary;
        [SerializeField] private Canvas canvas;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(gridConfig);
            builder.RegisterInstance(levelDatabase);
            builder.RegisterInstance(gridPlaceable);

            builder.Register<EventMap>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<UIService>(Lifetime.Singleton).AsImplementedInterfaces().WithParameter(gamePanel).WithParameter(canvas);
            builder.Register<UserService>(Lifetime.Singleton).AsSelf();
            builder.Register<PanelPool>(Lifetime.Singleton).AsSelf().WithParameter(canvas.transform);
            builder.Register<LeanTouchInputService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<ObjectPoolFactory>(Lifetime.Singleton);
            builder.Register<PoolService>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces()
                .WithParameter(gridPrefab).WithParameter(panelLibrary);
            builder.Register<LevelService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<GoalService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<CubeFactory>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.RegisterEntryPoint<GridService>().WithParameter(gridPrefab);
            builder.RegisterEntryPoint<GameService>();
            
        }
    }
}