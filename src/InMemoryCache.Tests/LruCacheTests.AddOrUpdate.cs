using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void AddOrUpdate_NewKey_AddsItemToCache()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        
        // Act
        cache.AddOrUpdate("key1", 100);
        
        // Assert
        cache.Count.ShouldBe(1);
        cache.TryGetValue("key1", out var value).ShouldBeTrue();
        value.ShouldBe(100);
    }
    
    [Fact]
    public void AddOrUpdate_ExistingKey_UpdatesValue()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        cache.AddOrUpdate("key1", 100);
        
        // Act
        cache.AddOrUpdate("key1", 200);
        
        // Assert
        cache.Count.ShouldBe(1);
        cache.TryGetValue("key1", out var value).ShouldBeTrue();
        value.ShouldBe(200);
    }
    
    [Fact]
    public void AddOrUpdate_MultipleItems_AllItemsAccessible()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        
        // Act
        cache.AddOrUpdate("a", 1);
        cache.AddOrUpdate("b", 2);
        cache.AddOrUpdate("c", 3);
        
        // Assert
        cache.Count.ShouldBe(3);
        
        cache.TryGetValue("a", out var val1).ShouldBeTrue();
        val1.ShouldBe(1);
        
        cache.TryGetValue("b", out var val2).ShouldBeTrue();
        val2.ShouldBe(2);
        
        cache.TryGetValue("c", out var val3).ShouldBeTrue();
        val3.ShouldBe(3);
    }
}

