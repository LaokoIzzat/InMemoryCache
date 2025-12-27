using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void TryGetValue_ExistingKey_ReturnsTrueAndValue()
    {
        // Arrange
        var cache = new LruCache<string, string>(5);
        cache.AddOrUpdate("greeting", "hello");
        
        // Act
        var result = cache.TryGetValue("greeting", out var value);
        
        // Assert
        result.ShouldBeTrue();
        value.ShouldBe("hello");
    }
    
    [Fact]
    public void TryGetValue_NonExistingKey_ReturnsFalse()
    {
        // Arrange
        var cache = new LruCache<string, string>(5);
        
        // Act
        var result = cache.TryGetValue("nonexistent", out var value);
        
        // Assert
        result.ShouldBeFalse();
        value.ShouldBeNull();
    }
}

