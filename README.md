# InMemoryCache Component

A generic, thread-safe, LRU (Least Recently Used) in-memory cache implementation for .NET.

## Features

- **Generic key-value storage** — Store any type with any key type
- **LRU eviction policy** — Automatically evicts least recently used items when capacity is reached
- **Thread-safe** — All operations are protected with locks for concurrent access
- **Eviction notifications** — Subscribe to `OnItemEvicted` event to react when items are evicted
- **Zero external dependencies** — Pure .NET implementation

## Usage

### Basic Usage

```csharp
using InMemoryCacheComponent;

// Create a cache with capacity of 100 items
var cache = new LruCache<string, MyData>(100);

// Add or update items
cache.AddOrUpdate("user:123", userData);

// Retrieve items
if (cache.TryGetValue("user:123", out var data))
{
    // Use data
}

// Check if key exists
bool exists = cache.ContainsKey("user:123");

// Remove specific item
cache.Remove("user:123");

// Clear all items
cache.Clear();
```

### Singleton Registration (Recommended)

The cache is designed to be used as a **singleton** — one instance shared across your application. Register it with your dependency injection container:

```csharp
// ASP.NET Core / Microsoft.Extensions.DependencyInjection
services.AddSingleton<ICache<string, MyData>>(new LruCache<string, MyData>(1000));

// Or with a factory if you need additional configuration
services.AddSingleton<ICache<string, MyData>>(sp => 
{
    var cache = new LruCache<string, MyData>(1000);
    cache.OnItemEvicted += (key, value) => 
    {
        // Handle eviction (e.g., cleanup disposable resources)
    };
    return cache;
});
```

Then inject where needed:

```csharp
public class MyService
{
    private readonly ICache<string, MyData> _cache;

    public MyService(ICache<string, MyData> cache)
    {
        _cache = cache;
    }
}
```

### Eviction Events

Subscribe to be notified when items are evicted:

```csharp
var cache = new LruCache<string, ExpensiveResource>(50);

cache.OnItemEvicted += (key, value) =>
{
    Console.WriteLine($"Evicted: {key}");
    
    // Dispose if needed
    if (value is IDisposable disposable)
    {
        disposable.Dispose();
    }
};
```

## API Reference

### `ICache<TKey, TValue>`

| Member | Description |
|--------|-------------|
| `int Count` | Number of items currently in the cache |
| `int Capacity` | Maximum number of items the cache can hold |
| `event Action<TKey, TValue>? OnItemEvicted` | Raised when an item is evicted due to capacity |
| `void AddOrUpdate(TKey key, TValue value)` | Adds a new item or updates an existing item |
| `bool TryGetValue(TKey key, out TValue value)` | Attempts to get a value; returns true if found |
| `bool ContainsKey(TKey key)` | Checks if a key exists in the cache |
| `bool Remove(TKey key)` | Removes an item; returns true if removed |
| `void Clear()` | Removes all items from the cache |

## How LRU Works

1. When an item is **added or accessed**, it moves to the "front" (most recently used)
2. When capacity is reached and a new item is added, the item at the "back" (least recently used) is evicted
3. Updates to existing keys also mark them as recently used

```
[MRU] ←→ [item] ←→ [item] ←→ [LRU]
  ↑                            ↑
Most Recently Used      Evicted first
```

## Thread Safety

All public operations are thread-safe. The implementation uses `lock` to ensure consistency during concurrent access. This makes it safe to use from multiple threads simultaneously.

## Requirements

- .NET 10.0 or later

## Time Taken

A few hours to implement, test the basic functionality and refactor, plus additional time for research on LRU algorithms, thread safety, and event handling patterns for item eviction notification.
I would say approximately half a day in total.

Some resources used: 
- [LRU Cache NeetCode Python Solution](https://www.youtube.com/watch?v=7ABFKPK2hD4)
- [LRU Cache Design GeeksForGeeks](https://www.geeksforgeeks.org/system-design/lru-cache-implementation/)
- [Thread Safety in .NET](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)

## AI Usage

Utilized Claude Sonnet 4.5 within Copilot for unit test generation after I wrote the initial tests for the basic functioning of the cache.
Also used Copilot to draft up this README.