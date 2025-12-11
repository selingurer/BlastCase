using VContainer;
using VContainer.Unity;

namespace ObjectPool
{
    using System.Collections.Generic;
    using UnityEngine;

    public class ObjectPool<T> where T : Component
    {
        private readonly Queue<T> pool = new();
        private readonly T prefab;
        private readonly Transform parent;
        private readonly IObjectResolver resolver;

        public ObjectPool(T prefab, uint initialSize, IObjectResolver resolver)
        {
            this.resolver = resolver;
            this.prefab = prefab;

            var gameObject = new GameObject(prefab.name);
            parent = gameObject.transform;

            for (int i = 0; i < initialSize; i++)
            {
                var obj = resolver.Instantiate(prefab, parent);
                obj.gameObject.SetActive(false);
                pool.Enqueue(obj);
            }
        }

        public T Get()
        {
            if (pool.Count == 0)
            {
                var obj = resolver.Instantiate(prefab, parent);
                obj.gameObject.SetActive(false);
                pool.Enqueue(obj);
            }

            var item = pool.Dequeue();
            item.gameObject.SetActive(true);
            return item;
        }
        
        public void Return(T obj)
        {
            obj.gameObject.SetActive(false);
            obj.transform.SetParent(parent);
            pool.Enqueue(obj);
        }

    }

}