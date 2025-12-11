using System;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;
using VContainer.Unity;

namespace ObjectPool
{
    public class PanelPool
    {
        private const string CANVAS_POOL_NAME = "PanelPool";
        private readonly Dictionary<Type, BasePanel> _instances = new();
        private readonly IObjectResolver _resolver;
        private Transform _canvasParent;
        private Transform _parent;

        [Inject]
        public PanelPool(IObjectResolver resolver, Transform canvasParent)
        {
            _resolver = resolver;
            _canvasParent = canvasParent;
            
            var gameObject = new GameObject(CANVAS_POOL_NAME, typeof(RectTransform));
            var rect = gameObject.GetComponent<RectTransform>();

            rect.SetParent(canvasParent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = Vector2.zero;

            _parent = rect;
        }

        public void Register(BasePanel prefab)
        {
            if (_instances.ContainsKey(prefab.GetType()))
                return;
            
            var instance = _resolver.Instantiate(prefab);
            instance.gameObject.SetActive(false);
            instance.transform.SetParent(_parent,false);
            _instances.Add(prefab.GetType(), instance);
        }

        public T Get<T>() where T : BasePanel
        {
            var type = typeof(T);
            if (_instances.TryGetValue(type, out var panel))
            {
                panel.transform.SetParent(_canvasParent,false);
                panel.gameObject.SetActive(true);
                return (T)panel;
            }

            Debug.LogError("Panel bulunamadı: " + type);
            return null;
        }

        public void Return<T>(T panels) where T : BasePanel
        {
            var type = typeof(T);
            if (_instances.TryGetValue(type, out var panel))
            {
                panel.gameObject.SetActive(false);
                panel.transform.SetParent(_parent,false);
            }
        }
        
        
    }

}