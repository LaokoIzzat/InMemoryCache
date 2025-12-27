using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void Eviction_WhenCapacityReached_EvictsLeastRecentlyUsed()
    {
        // Arrange
        var cache = new LruCache<string, int>(3);
        cache.AddOrUpdate("first", 1);
        cache.AddOrUpdate("second", 2);
        cache.AddOrUpdate("third", 3);
        
        // Act
        cache.AddOrUpdate("fourth", 4);
        
        // Assert
        cache.Count.ShouldBe(3);
        cache.ContainsKey("first").ShouldBeFalse();
        cache.ContainsKey("second").ShouldBeTrue();
        cache.ContainsKey("third").ShouldBeTrue();
        cache.ContainsKey("fourth").ShouldBeTrue();
    }
    
    [Fact]
    public void Eviction_AfterAccess_EvictsCorrectItem()
    {
        // Arrange
        var cache = new LruCache<string, int>(3);
        cache.AddOrUpdate("a", 1);
        cache.AddOrUpdate("b", 2);
        cache.AddOrUpdate("c", 3);
        
        // Act - Access "a" to make it recently used, then add new item
        cache.TryGetValue("a", out _);
        cache.AddOrUpdate("d", 4);
        
        // Assert - "b" should be evicted (now LRU)
        cache.ContainsKey("a").ShouldBeTrue();
        cache.ContainsKey("b").ShouldBeFalse();
        cache.ContainsKey("c").ShouldBeTrue();
        cache.ContainsKey("d").ShouldBeTrue();
    }
}

