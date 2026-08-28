using System;
using System.Collections.Generic;

namespace LegacyOfWar.Core
{
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> Handlers = new Dictionary<Type, Delegate>();

        public static void Subscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (Handlers.TryGetValue(type, out var existing))
            {
                Handlers[type] = Delegate.Combine(existing, handler);
            }
            else
            {
                Handlers[type] = handler;
            }
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            var type = typeof(T);
            if (!Handlers.TryGetValue(type, out var existing))
            {
                return;
            }

            var remaining = Delegate.Remove(existing, handler);
            if (remaining == null)
            {
                Handlers.Remove(type);
            }
            else
            {
                Handlers[type] = remaining;
            }
        }

        public static void Publish<T>(T evt)
        {
            if (Handlers.TryGetValue(typeof(T), out var existing))
            {
                (existing as Action<T>)?.Invoke(evt);
            }
        }

        public static void Clear()
        {
            Handlers.Clear();
        }
    }
}
