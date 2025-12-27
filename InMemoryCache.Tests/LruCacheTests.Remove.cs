using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void Remove_ExistingKey_RemovesItemAndReturnsTrue()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        cache.AddOrUpdate("key", 100);
        
        // Act
        var result = cache.Remove("key");
        
        // Assert
        result.ShouldBeTrue();
        cache.Count.ShouldBe(0);
        cache.ContainsKey("key").ShouldBeFalse();
    }
    
    [Fact]
    public void Remove_NonExistingKey_ReturnsFalse()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        
        // Act
        var result = cache.Remove("nonexistent");
        
        // Assert
        result.ShouldBeFalse();
    }
    
    [Fact]
    public void Remove_FromMiddleOfCache_PreservesOtherItems()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        cache.AddOrUpdate("a", 1);
        cache.AddOrUpdate("b", 2);
        cache.AddOrUpdate("c", 3);
        
        // Act
        cache.Remove("b");
        
        // Assert
        cache.Count.ShouldBe(2);
        cache.ContainsKey("a").ShouldBeTrue();
        cache.ContainsKey("b").ShouldBeFalse();
        cache.ContainsKey("c").ShouldBeTrue();
    }
}

