namespace Event
{
    using System;
    using System.Collections.Generic;

    public class EventMap : IEventMap
    {
        private readonly Dictionary<Type, List<Delegate>> listeners = new();

        public void Subscribe<T>(Action<T> callback)
        {
            var type = typeof(T);

            if (!listeners.ContainsKey(type))
                listeners[type] = new List<Delegate>();

            listeners[type].Add(callback);
        }

        public void UnSubscribe<T>(Action<T> callback)
        {
            var type = typeof(T);

            if (!listeners.ContainsKey(type))
                return;

            listeners[type].Remove(callback);
        }

        public void Publish<T>(T data)
        {
            var type = typeof(T);

            if (!listeners.ContainsKey(type))
                return;

            foreach (var del in listeners[type])
                (del as Action<T>)?.Invoke(data);
        }
    }

    public interface IEventMap
    {
        public void Subscribe<T>(Action<T> callback);
        public void UnSubscribe<T>(Action<T> callback);
        public void Publish<T>(T data);
    }
}