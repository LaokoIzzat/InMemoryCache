using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public async Task ThreadSafety_ConcurrentOperations_DoNotCorruptCache()
    {
        // Arrange
        var cache = new LruCache<int, int>(100);
        var tasks = new List<Task>();
        
        // Act - Multiple writers
        for (var t = 0; t < 10; t++)
        {
            var taskId = t;
            tasks.Add(Task.Run(() =>
            {
                for (var i = 0; i < 100; i++)
                {
                    cache.AddOrUpdate(taskId * 100 + i, i);
                }
            }));
        }
        
        // Act - Multiple readers
        for (var t = 0; t < 10; t++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (var i = 0; i < 100; i++)
                {
                    cache.TryGetValue(i, out _);
                    cache.ContainsKey(i);
                }
            }));
        }
        
        await Task.WhenAll(tasks);

        // Assert
        cache.Count.ShouldBeLessThanOrEqualTo(100);
        cache.Count.ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task ThreadSafety_ConcurrentReadsAndWrites_NoExceptions()
    {
        // Arrange
        var cache = new LruCache<string, int>(50);
        var exceptions = new List<Exception>();
        var tasks = new List<Task>();

        // Act
        for (var i = 0; i < 20; i++)
        {
            var id = i;
            tasks.Add(Task.Run(() =>
            {
                try
                {
                    for (var j = 0; j < 100; j++)
                    {
                        cache.AddOrUpdate($"key{id}_{j}", j);
                        cache.TryGetValue($"key{id}_{j}", out _);
                        cache.Remove($"key{id}_{j - 1}");
                    }
                }
                catch (Exception ex)
                {
                    lock (exceptions)
                    {
                        exceptions.Add(ex);
                    }
                }
            }));
        }
        
        await Task.WhenAll(tasks);
        
        // Assert
        exceptions.ShouldBeEmpty();
    }
}

