using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void Capacity_WithCapacityOne_WorksCorrectly()
    {
        // Arrange
        var cache = new LruCache<string, int>(1);
        
        // Act
        cache.AddOrUpdate("a", 1);
        
        // Assert
        cache.Count.ShouldBe(1);
        cache.ContainsKey("a").ShouldBeTrue();
        
        cache.AddOrUpdate("b", 2);
        
        cache.Count.ShouldBe(1);
        cache.ContainsKey("a").ShouldBeFalse();
        cache.ContainsKey("b").ShouldBeTrue();
    }
}

