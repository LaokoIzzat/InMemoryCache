using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void EdgeCase_NullValue_IsAllowed()
    {
        // Arrange
        var cache = new LruCache<string, string?>(5);
        
        // Act
        cache.AddOrUpdate("nullValue", null);
        
        // Assert
        cache.TryGetValue("nullValue", out var value).ShouldBeTrue();
        value.ShouldBeNull();
    }
}

