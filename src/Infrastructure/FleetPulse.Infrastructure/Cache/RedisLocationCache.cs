using StackExchange.Redis;
using FleetPulse.Shared.Models;
using System.Text.Json;

namespace FleetPulse.Infrastructure.Cache;

public class RedisLocationCache
{
    private readonly IConnectionMultiplexer _redis;
    private const string LocationKeyPrefix = "location:";

    public RedisLocationCache(IConnectionMultiplexer redis)
    {
        _redis = redis ?? throw new ArgumentNullException(nameof(redis));
    }

    public async Task SetLocationAsync(string vehicleId, double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        
        // Store location using GEO commands
        await db.GeoAddAsync("vehicle:locations", longitude, latitude, vehicleId);
        
        // Store additional metadata as JSON
        var metadata = new
        {
            VehicleId = vehicleId,
            Latitude = latitude,
            Longitude = longitude,
            UpdatedAt = DateTime.UtcNow
        };
        
        await db.StringSetAsync($"{LocationKeyPrefix}{vehicleId}", 
            JsonSerializer.Serialize(metadata), 
            TimeSpan.FromHours(24));
    }

    public async Task<(double Latitude, double Longitude)?> GetLocationAsync(string vehicleId, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var position = await db.GeoPositionAsync("vehicle:locations", vehicleId);
        
        if (position.HasValue)
        {
            return (position.Value.Latitude, position.Value.Longitude);
        }
        
        return null;
    }

    public async Task<IEnumerable<string>> GetNearbyVehiclesAsync(double latitude, double longitude, double radiusKm, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var results = await db.GeoRadiusAsync("vehicle:locations", longitude, latitude, radiusKm, GeoUnit.Kilometers);
        
        return results.Select(r => r.Member.ToString());
    }
}
