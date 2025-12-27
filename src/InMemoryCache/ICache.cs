namespace InMemoryCacheComponent;

public interface ICache<TKey, TValue>
{
    int Count { get; }
    int Capacity { get; }
    
    event Action<TKey, TValue>? OnItemEvicted;
    
    void AddOrUpdate(TKey key, TValue value);
    bool TryGetValue(TKey key, out TValue value);
    bool ContainsKey(TKey key);
    bool Remove(TKey key);
    void Clear();
}