using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void Clear_RemovesAllItems()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        cache.AddOrUpdate("a", 1);
        cache.AddOrUpdate("b", 2);
        cache.AddOrUpdate("c", 3);
        
        // Act
        cache.Clear();
        
        // Assert
        cache.Count.ShouldBe(0);
        cache.ContainsKey("a").ShouldBeFalse();
        cache.ContainsKey("b").ShouldBeFalse();
        cache.ContainsKey("c").ShouldBeFalse();
    }
    
    [Fact]
    public void Clear_OnEmptyCache_DoesNotThrow()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        
        // Act & Assert
        Should.NotThrow(() => cache.Clear());
    }
}

