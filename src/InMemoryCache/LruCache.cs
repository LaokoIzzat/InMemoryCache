namespace InMemoryCacheComponent;

public class LruCache<TKey, TValue> : ICache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, LinkedListNode<CacheItem>> _cacheDict;
    private readonly LinkedList<CacheItem> _lruList;
    private readonly Lock _lock = new();

    public int Capacity { get; }
    
    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _cacheDict.Count;
            }
        }
    }

    public event Action<TKey, TValue>? OnItemEvicted;

    public LruCache(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(capacity, 0);
        
        Capacity = capacity;
        _cacheDict = new Dictionary<TKey, LinkedListNode<CacheItem>>(capacity);
        _lruList = [];
    }

    public void AddOrUpdate(TKey key, TValue value)
    {
        lock (_lock)
        {
            if (_cacheDict.TryGetValue(key, out var existingNode))
            {
                existingNode.Value.Value = value;
                MoveToFront(existingNode);
            }
            else
            {
                AddNewItem(key, value);
            }
        }
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        lock (_lock)
        {
            if (_cacheDict.TryGetValue(key, out var node))
            {
                value = node.Value.Value;
                MoveToFront(node);
                return true;
            }

            value = default!;
            return false;
        }
    }

    public bool ContainsKey(TKey key)
    {
        lock (_lock)
        {
            return _cacheDict.ContainsKey(key);
        }
    }

    public bool Remove(TKey key)
    {
        lock (_lock)
        {
            if (!_cacheDict.TryGetValue(key, out var node))
                return false;

            _lruList.Remove(node);
            _cacheDict.Remove(key);
            return true;
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _cacheDict.Clear();
            _lruList.Clear();
        }
    }

    private void AddNewItem(TKey key, TValue value)
    {
        if (_cacheDict.Count >= Capacity)
            EvictLeastRecentlyUsed();

        var newNode = new LinkedListNode<CacheItem>(new CacheItem(key, value));
        _lruList.AddFirst(newNode);
        _cacheDict[key] = newNode;
    }

    private void EvictLeastRecentlyUsed()
    {
        var lruNode = _lruList.Last;
        if (lruNode is null)
            return;

        var cacheItem = lruNode.Value;
        _cacheDict.Remove(cacheItem.Key);
        _lruList.RemoveLast();
        
        OnItemEvicted?.Invoke(cacheItem.Key, cacheItem.Value);
    }

    private void MoveToFront(LinkedListNode<CacheItem> node)
    {
        if (node == _lruList.First)
            return;

        _lruList.Remove(node);
        _lruList.AddFirst(node);
    }
    
    private sealed class CacheItem(TKey key, TValue value)
    {
        public TKey Key { get; } = key;
        public TValue Value { get; set; } = value;
    }
}