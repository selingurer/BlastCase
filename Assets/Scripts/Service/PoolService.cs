using System;
using System.Collections.Generic;
using Game;
using ScriptableObject;
using VContainer;
using VContainer.Unity;
using ObjectPool;
using UI;
using UnityEngine;

namespace Service
{
    public class PoolService : IStartable, IPoolService
    {
        private const int INITIAL_SIZE = 10;
        private Dictionary<Type, object> _pools = new();
        private readonly GridPlaceable _gridPlaceable;
        private ObjectPoolFactory _factory;
        private PanelPool _panelPool;
        private PanelLibrary _panelLibrary;

        [Inject]
        public PoolService(GridPlaceable gridPlaceable, PanelPool panelPool, ObjectPoolFactory factory,
            PanelLibrary panelLibrary)
        {
            _gridPlaceable = gridPlaceable;
            _factory = factory;
            _panelPool = panelPool;
            _panelLibrary = panelLibrary;
        }

        public void Start()
        {
            foreach (var gridObject in _gridPlaceable.GridObjects)
            {
                Component comp = gridObject.prefab.GetComponent<IGridPlaceable>() as Component;

                var pool = _factory.Create(comp, INITIAL_SIZE);

                _pools.Add(comp.GetType(), pool);
            }

            foreach (var panel in _panelLibrary.Panels)
            {
                _panelPool.Register(panel);
            }
        }

        public IGridPlaceable Get(Type type)
        {
            if (!_pools.TryGetValue(type, out var pool))
            {
                Debug.LogError("Pool bulunamadı: " + type);
                return null;
            }

            var method = pool.GetType().GetMethod("Get");
            var result = method.Invoke(pool, null);

            return result as IGridPlaceable;
        }

        public void Return<T>(T obj)
        {
            Return(obj as Component);
        }

        public void Return(Component obj)
        {
            Type type = obj.GetType();

            if (!_pools.TryGetValue(type, out var pool))
            {
                Debug.LogError("Pool bulunamadı: " + type);
                return;
            }

            var method = pool.GetType().GetMethod("Return");
            method.Invoke(pool, new object[] { obj });
        }

        public T GetPanel<T>() where T : BasePanel => _panelPool.Get<T>();
        public void ReturnPanel<T>(T panel) where T : BasePanel => _panelPool.Return<T>(panel);
    }

    public class ObjectPoolFactory
    {
        private const int DEFAULT_INITAL_SIZE = 10;

        private readonly IObjectResolver _resolver;

        [Inject]
        public ObjectPoolFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public ObjectPool<T> Create<T>(T prefab, uint initialSize = 0) where T : Component
        {
            return new ObjectPool<T>(prefab, initialSize > 0 ? initialSize : DEFAULT_INITAL_SIZE, _resolver);
        }
    }

    public interface IPoolService
    {
        public IGridPlaceable Get(Type type);
        public void Return(Component obj);
        public void Return<T>(T obj);
        public T GetPanel<T>() where T : BasePanel;
        public void ReturnPanel<T>(T panel) where T : BasePanel;
    }
}