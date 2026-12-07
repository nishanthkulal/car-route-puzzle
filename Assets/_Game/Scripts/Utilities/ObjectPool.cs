using System.Collections.Generic;
using UnityEngine;

namespace CarRoutePuzzle.Utilities
{
    /// <summary>
    /// Reusable component object pool to avoid repeated Instantiate/Destroy allocations across level loads and restarts.
    /// </summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Stack<T> _inactive = new Stack<T>();
        private readonly List<T> _active = new List<T>();

        public IReadOnlyList<T> ActiveItems => _active;

        public ObjectPool(T prefab, Transform parent, int prewarmCount = 0)
        {
            _prefab = prefab;
            _parent = parent;
            for (int i = 0; i < prewarmCount; i++)
            {
                var item = Object.Instantiate(_prefab, _parent);
                item.gameObject.SetActive(false);
                _inactive.Push(item);
            }
        }

        public T Get()
        {
            T item = _inactive.Count > 0 ? _inactive.Pop() : Object.Instantiate(_prefab, _parent);
            item.gameObject.SetActive(true);
            _active.Add(item);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;
            if (_active.Remove(item))
            {
                item.gameObject.SetActive(false);
                _inactive.Push(item);
            }
        }

        public void ReleaseAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] != null)
                {
                    _active[i].gameObject.SetActive(false);
                    _inactive.Push(_active[i]);
                }
            }
            _active.Clear();
        }
    }
}
