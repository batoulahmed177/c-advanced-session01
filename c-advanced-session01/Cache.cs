using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime Expiration { get; set; }

            public CacheItem(TValue value, DateTime expiration)
            {
                Value = value;
                Expiration = expiration;
            }
        }

        private Dictionary<TKey, CacheItem> items =
            new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            items[key] = new CacheItem(value, DateTime.UtcNow.Add(duration));
        }

        public TValue Get(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem item))
                return default(TValue);

            if (DateTime.UtcNow >= item.Expiration)
            {
                items.Remove(key);
                return default(TValue);
            }

            return item.Value;
        }

        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem item))
                return false;

            if (DateTime.UtcNow >= item.Expiration)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
}