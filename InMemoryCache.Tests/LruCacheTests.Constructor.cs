using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void Constructor_WithValidCapacity_CreatesEmptyCache()
    {
        // Act
        var cache = new LruCache<string, int>(10);
        
        // Assert
        cache.Count.ShouldBe(0);
        cache.Capacity.ShouldBe(10);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithInvalidCapacity_ThrowsArgumentOutOfRangeException(int capacity)
    {
        // Act & Assert
        Should.Throw<ArgumentOutOfRangeException>(() => new LruCache<string, int>(capacity));
    }
}

