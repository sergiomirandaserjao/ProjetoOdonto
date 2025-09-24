// Services/RedisCacheService.cs
using StackExchange.Redis;
using Newtonsoft.Json;
using System;

public class RedisCacheService
{
    private readonly ConnectionMultiplexer _redis;
    private readonly IDatabase _db;

    public RedisCacheService(string connectionString)
    {
        _redis = ConnectionMultiplexer.Connect(connectionString);
        _db = _redis.GetDatabase();
    }

    public T Get<T>(string key) where T : class
    {
        var val = _db.StringGet(key);
        if (!val.HasValue) return null;
        return JsonConvert.DeserializeObject<T>(val);
    }

    public void Set<T>(string key, T value, TimeSpan? expiry = null)
    {
        var json = JsonConvert.SerializeObject(value);
        _db.StringSet(key, json, expiry);
    }

    public void Remove(string key) => _db.KeyDelete(key);
}
