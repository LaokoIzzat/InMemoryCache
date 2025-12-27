using InMemoryCacheComponent;
using Shouldly;

namespace InMemoryCache.Tests;

public partial class LruCacheTests
{
    [Fact]
    public void OnItemEvicted_WhenItemEvicted_RaisesEvent()
    {
        // Arrange
        var cache = new LruCache<string, int>(2);
        var evictedItems = new List<(string Key, int Value)>();
        
        cache.OnItemEvicted += (key, value) =>
        {
            evictedItems.Add((key, value));
        };
        
        cache.AddOrUpdate("a", 1);
        cache.AddOrUpdate("b", 2);
        
        // Act
        cache.AddOrUpdate("c", 3);
        
        // Assert
        evictedItems.ShouldContain(("a", 1));
    }
    
    [Fact]
    public void OnItemEvicted_WhenNoEviction_DoesNotRaiseEvent()
    {
        // Arrange
        var cache = new LruCache<string, int>(5);
        var eventRaised = false;
        cache.OnItemEvicted += (_, _) => eventRaised = true;
        
        // Act
        cache.AddOrUpdate("a", 1);
        cache.AddOrUpdate("b", 2);
        
        // Assert
        eventRaised.ShouldBeFalse();
    }
    
    [Fact]
    public void OnItemEvicted_MultipleEvictions_RaisesEventForEach()
    {
        // Arrange
        var cache = new LruCache<int, string>(2);
        var evictedItems = new List<(int Key, string Value)>();
        
        cache.OnItemEvicted += (key, value) =>
        {
            evictedItems.Add((key, value));
        };
        
        // Act
        for (var i = 0; i < 5; i++)
        {
            cache.AddOrUpdate(i, $"value{i}");
        }
        
        // Assert
        evictedItems.Count.ShouldBe(3);
        evictedItems.ShouldContain((0, "value0"));
        evictedItems.ShouldContain((1, "value1"));
        evictedItems.ShouldContain((2, "value2"));
    }
}

