using Controller;
using Game;
using ScriptableObject;
using Service;
using UnityEngine;

namespace VContainer
{
    using Unity;

    public class GameLifeTimeScope : LifetimeScope
    {
        [SerializeField] private GridConfig gridConfig;
        [SerializeField] private LevelDatabase levelDatabase;
        [SerializeField] private GridPlaceable gridPlaceable;

        private GameObject grid;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(gridConfig);
            builder.RegisterInstance(levelDatabase);
            builder.RegisterInstance(gridPlaceable);
            
            grid = GameObject.Find("Grid");

            builder.Register<UserService>(Lifetime.Singleton).AsSelf();
            builder.Register<LeanTouchService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterEntryPoint<GridService>(Lifetime.Singleton).WithParameter(grid);
            builder.Register<TilePool>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();

            builder.Register<CubeFactory>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<LevelService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterEntryPoint<GameService>(Lifetime.Singleton);
        }
    }
}