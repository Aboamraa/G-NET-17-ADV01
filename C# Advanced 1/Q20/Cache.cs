using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced_1.Q20
{
    internal class Cache<TKey, TValue>
    {
        private Dictionary<TKey, TValue> _cache;
        public Cache() => _cache = new Dictionary<TKey, TValue>();

        public void Add(TKey key, TValue value)
        {
            if (_cache.Count() == 10)
                _cache.Remove(_cache.Keys.First());

            _cache[key] = value;

        }

        public bool Get(TKey key, out TValue value) => _cache.TryGetValue(key, out value);

        public void Remove(TKey key) => _cache.Remove(key);

        public bool Contains(TKey key) => _cache.ContainsKey(key);



    }
}
